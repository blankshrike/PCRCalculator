using System;
using System.Collections.Generic;
using System.Linq;

namespace Elements.Battle
{
    // Optional natural SET/Auto rules. Actor and target lanes refer ONLY to the original
    // engine-sorted original player roster, never dynamically summoned UnitList entries.
    public sealed class NativeControlChange
    {
        public int? Lane { get; set; }
        public bool? Enabled { get; set; }
        public NativeControlChange DeepClone() => new NativeControlChange { Lane = Lane, Enabled = Enabled };
    }

    public sealed class NativeControlRule
    {
        public string RuleId { get; set; }
        public int? ActorLane { get; set; }
        public int? UbOrdinal { get; set; }
        public List<NativeControlChange> SetChanges { get; set; }
        public bool? AutoEnabled { get; set; }
        public NativeControlRule DeepClone() => new NativeControlRule
        {
            RuleId = RuleId, ActorLane = ActorLane, UbOrdinal = UbOrdinal,
            SetChanges = SetChanges?.Select(c => c?.DeepClone()).ToList() ?? new List<NativeControlChange>(), AutoEnabled = AutoEnabled
        };
    }

    public sealed class NativeControlSnapshot
    {
        public bool[] Set { get; set; }
        public bool Auto { get; set; }
    }

    public sealed class NativeControlAudit
    {
        public string RuleId { get; set; }
        public int ActorLane { get; set; }
        public int UbOrdinal { get; set; }
        public string Status { get; set; }
        public int? ActorUnitId { get; set; }
        public int? Frame { get; set; }
        public int? RealFrame { get; set; }
        public int? Sequence { get; set; }
        public int? TriggerFrame { get; set; }
        public int? TriggerRealFrame { get; set; }
        public int? TriggerSequence { get; set; }
        public NativeControlSnapshot Before { get; set; }
        public NativeControlSnapshot After { get; set; }
        public List<string> ChangedKeys { get; set; }
    }

    public sealed class NativeControlUbEvent
    {
        public string Phase { get; set; }
        public int ActorLane { get; set; }
        public int ActorUnitId { get; set; }
        public int UbOrdinal { get; set; }
        public int Frame { get; set; }
        public int RealFrame { get; set; }
        public int Sequence { get; set; }
        public int Attempt { get; set; }
    }

    internal sealed class NativeControlState
    {
        private readonly List<NativeControlRule> rules;
        private readonly List<NativeControlAudit> audit = new List<NativeControlAudit>();
        private readonly List<NativeControlUbEvent> lifecycle = new List<NativeControlUbEvent>();
        private readonly HashSet<string> applied = new HashSet<string>(StringComparer.Ordinal);
        private UnitCtrl[] slots = Array.Empty<UnitCtrl>();
        private int[] counts = Array.Empty<int>();
        private int[] attempts = Array.Empty<int>();
        private bool[] ordinalUncertain = Array.Empty<bool>();
        private int sequence;
        // The only start witness accepted is StartAction returning success within
        // OnCutInEnd's successful ConsumeEnergy -> SetState(SKILL_1) call.
        private UnitCtrl activeCommit;
        private bool successfulStart;

        public NativeControlState(IEnumerable<NativeControlRule> rules)
        {
            this.rules = rules.Select(r => r.DeepClone()).ToList();
        }

        private static string ObservationError(BattleSimulationRequest request)
        {
            if (request.RepeatCount != 1) return "ControlEvents requires RepeatCount=1.";
            if (!request.IsGuildBattle || request.PlayerList == null || request.PlayerList.Count != 5
                || request.PlayerList.Any(p => p == null)
                || request.PlayerList.Select(p => p.unitId).Distinct().Count() != 5)
                return "ControlEvents currently requires a five-player guild battle.";
            if (request.IsSemanMode || request.UseSequenceUB ||
                (request.UBExecTimeList?.Any(x => x != null && x.Count > 0) ?? false) ||
                (request.SemanUBExecTimeList?.Any(x => x != null && x.Count > 0) ?? false) ||
                (request.SemanUBSequenceData?.Count > 0))
                return "ControlEvents cannot be combined with fixed/semantic/sequence UB.";
            return null;
        }

        public static bool CanObserve(BattleSimulationRequest request) =>
            request.ControlEvents != null && ObservationError(request) == null;

        public static string Validate(BattleSimulationRequest request)
        {
            if (request.ControlEvents == null || request.ControlEvents.Count == 0) return null;
            var error = ObservationError(request);
            if (error != null) return error;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rule in request.ControlEvents)
            {
                if (rule == null || string.IsNullOrWhiteSpace(rule.RuleId) || !ids.Add(rule.RuleId))
                    return "ControlEvents requires unique nonempty RuleId.";
                if (!rule.ActorLane.HasValue || rule.ActorLane.Value < 0 || rule.ActorLane.Value >= 5 ||
                    !rule.UbOrdinal.HasValue || rule.UbOrdinal.Value < 1)
                    return "ControlEvents has invalid actor lane or UB ordinal.";
                if ((rule.SetChanges == null || rule.SetChanges.Count == 0) && !rule.AutoEnabled.HasValue)
                    return "ControlEvents requires an explicit SET or Auto change.";
                var lanes = new HashSet<int>();
                foreach (var change in rule.SetChanges ?? new List<NativeControlChange>())
                    if (change == null || !change.Lane.HasValue || change.Lane.Value < 0 ||
                        change.Lane.Value >= 5 || !change.Enabled.HasValue || !lanes.Add(change.Lane.Value))
                        return "ControlEvents has invalid or duplicate target lane/change.";
            }
            return null;
        }

        public void CaptureSlots(List<UnitCtrl> players)
        {
            if (players == null || players.Count != 5 || players.Any(u => u == null || u.IsOther || u.IsSummonOrPhantom))
                throw new InvalidOperationException("ControlEvents could not identify five original player slots.");
            slots = players.ToArray(); // UnitList may be appended with summon objects.
            counts = new int[slots.Length];
            attempts = new int[slots.Length];
            ordinalUncertain = new bool[slots.Length];
        }

        private int Lane(UnitCtrl actor)
        {
            if (actor == null || actor.IsOther || actor.IsSummonOrPhantom) return -1;
            for (int i = 0; i < slots.Length; i++)
                if (ReferenceEquals(slots[i], actor)) return i;
            return -1;
        }

        private NativeControlUbEvent Record(string phase, int lane, UnitCtrl actor, int ordinal)
        {
            var ev = new NativeControlUbEvent
            {
                Phase = phase, ActorLane = lane, ActorUnitId = actor.UnitId, UbOrdinal = ordinal,
                Frame = BattleHeaderController.CurrentFrameCount, RealFrame = actor.battleManager.FrameCount,
                Sequence = ++sequence, Attempt = attempts[lane]
            };
            lifecycle.Add(ev);
            return ev;
        }

        public void Selected(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane < 0) return;
            ++attempts[lane];
            Record("Selected", lane, actor, counts[lane] + 1);
        }

        public void Committed(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane < 0) return;
            activeCommit = actor;
            successfulStart = false;
            Record("Committed", lane, actor, counts[lane] + 1);
        }

        public void ObserveSuccessfulStart(UnitCtrl actor)
        {
            if (ReferenceEquals(activeCommit, actor)) successfulStart = true;
        }

        public void Complete(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane < 0 || !ReferenceEquals(activeCommit, actor)) return;
            activeCommit = null;
            if (!successfulStart || actor.CurrentState != UnitCtrl.ActionState.SKILL_1 ||
                actor.CurrentSkillId != actor.UnionBurstSkillId)
            {
                Record("StartUnconfirmed", lane, actor, counts[lane] + 1);
                ordinalUncertain[lane] = true;
                return; // No control can fire on an unconfirmed or asynchronous skill start.
            }
            successfulStart = false;
            int ordinal = ++counts[lane];
            var start = Record(ordinalUncertain[lane] ? "StartedOrdinalUncertain" : "Started", lane, actor, ordinal);
            // Once an earlier committed UB lacks a start witness, later successful-start
            // ordinals cannot safely be associated with the requested natural UB ordinal.
            if (ordinalUncertain[lane]) return;
            // Multiple rules on the same confirmed event execute in request order.
            foreach (var rule in rules)
            {
                if (rule.ActorLane != lane || rule.UbOrdinal != ordinal || !applied.Add(rule.RuleId)) continue;
                var before = Snapshot();
                foreach (var change in rule.SetChanges)
                    slots[change.Lane.Value].pressing = change.Enabled.Value;
                if (rule.AutoEnabled.HasValue)
                    MyGameCtrl.Instance.IsAutoMode = rule.AutoEnabled.Value;
                var after = Snapshot();
                var changed = new List<string>();
                for (int i = 0; i < slots.Length; i++)
                    if (before.Set[i] != after.Set[i]) changed.Add($"Set[{i}]");
                if (before.Auto != after.Auto) changed.Add("Auto");
                audit.Add(new NativeControlAudit
                {
                    RuleId = rule.RuleId, ActorLane = lane, UbOrdinal = ordinal, Status = "Reached",
                    ActorUnitId = actor.UnitId, Frame = BattleHeaderController.CurrentFrameCount,
                    RealFrame = actor.battleManager.FrameCount, Sequence = ++sequence,
                    TriggerFrame = start.Frame, TriggerRealFrame = start.RealFrame,
                    TriggerSequence = start.Sequence, Before = before, After = after, ChangedKeys = changed
                });
            }
        }

        private NativeControlSnapshot Snapshot() => new NativeControlSnapshot
        {
            Set = slots.Select(s => s.pressing).ToArray(), Auto = MyGameCtrl.Instance.IsAutoMode
        };

        public List<NativeControlAudit> GetAudit()
        {
            var result = audit.ToList();
            foreach (var rule in rules.Where(r => !applied.Contains(r.RuleId)))
                result.Add(new NativeControlAudit
                {
                    RuleId = rule.RuleId, ActorLane = rule.ActorLane.Value, UbOrdinal = rule.UbOrdinal.Value,
                    Status = "Unreached", ChangedKeys = new List<string>()
                });
            return result;
        }
        public List<NativeControlUbEvent> GetLifecycle() => lifecycle.ToList();
    }
}
