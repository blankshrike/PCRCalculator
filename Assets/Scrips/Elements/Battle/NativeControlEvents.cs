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

    // Opt-in natural SET/Auto rules anchored on a confirmed original Boss UB Started event.
    public sealed class BossControlRule
    {
        public string RuleId { get; set; }
        public string ActorKind { get; set; }
        public int? BossUnitId { get; set; }
        public int? UbOrdinal { get; set; }
        public List<NativeControlChange> SetChanges { get; set; }
        public bool? AutoEnabled { get; set; }
        public BossControlRule DeepClone() => new BossControlRule
        {
            RuleId = RuleId, ActorKind = ActorKind, BossUnitId = BossUnitId, UbOrdinal = UbOrdinal,
            SetChanges = SetChanges?.Select(c => c?.DeepClone()).ToList() ?? new List<NativeControlChange>(),
            AutoEnabled = AutoEnabled
        };
    }

    public sealed class BossControlAudit
    {
        public string RuleId { get; set; }
        public string ActorKind { get; set; }
        public int? RequestedBossUnitId { get; set; }
        public int UbOrdinal { get; set; }
        public string Status { get; set; }
        public int? ActorUnitId { get; set; }
        public int? ActorEnemyId { get; set; }
        public int? ActorInstanceId { get; set; }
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

    public sealed class BossControlUbEvent
    {
        public string Phase { get; set; }
        public string ActorKind { get; set; }
        public int ActorUnitId { get; set; }
        public int ActorEnemyId { get; set; }
        public int ActorInstanceId { get; set; }
        public int UbOrdinal { get; set; }
        public int Frame { get; set; }
        public int RealFrame { get; set; }
        public int Sequence { get; set; }
        public int Attempt { get; set; }
    }

    // Opt-in player-visible skill cast/hit aim rule triggering either persistent SET ON
    // or a direct one-shot manual UB tap (IsUbExecTrying) after OffsetFrames logical frames.
    public sealed class VisibleAimRule
    {
        public string RequestId { get; set; }
        public string Mode { get; set; }
        public string Phase { get; set; }
        public int? TriggerActorLane { get; set; }
        public int? SkillId { get; set; }
        public string TriggerKind { get; set; }
        public int? CastOrdinal { get; set; }
        public int? HitIndex { get; set; }
        public int? OffsetFrames { get; set; }
        public int? TargetLane { get; set; }
        public string ActionKind { get; set; }
        public VisibleAimRule DeepClone() => new VisibleAimRule
        {
            RequestId = RequestId, Mode = Mode, Phase = Phase,
            TriggerActorLane = TriggerActorLane, SkillId = SkillId, TriggerKind = TriggerKind,
            CastOrdinal = CastOrdinal, HitIndex = HitIndex, OffsetFrames = OffsetFrames,
            TargetLane = TargetLane, ActionKind = ActionKind
        };
    }

    public sealed class VisibleAimAudit
    {
        public string RequestId { get; set; }
        public string Mode { get; set; }
        public string Phase { get; set; }
        public int TriggerActorLane { get; set; }
        public int? TriggerActorUnitId { get; set; }
        public int SkillId { get; set; }
        public string TriggerKind { get; set; }
        public int CastOrdinal { get; set; }
        public int? HitIndex { get; set; }
        public int OffsetFrames { get; set; }
        public int TargetLane { get; set; }
        public int? TargetActorUnitId { get; set; }
        public string ActionKind { get; set; }
        public string Status { get; set; }
        public int? WitnessFrame { get; set; }
        public int? WitnessRealFrame { get; set; }
        public int? WitnessActionId { get; set; }
        public int? WitnessTargetPartsIndex { get; set; }
        public long? WitnessDamage { get; set; }
        public int? TargetFrame { get; set; }
        public int? Frame { get; set; }
        public int? RealFrame { get; set; }
        public int? Sequence { get; set; }
        public int? ExpectedUbOrdinal { get; set; }
        public double? TpBefore { get; set; }
        public NativeControlSnapshot Before { get; set; }
        public NativeControlSnapshot After { get; set; }
        public List<string> ChangedKeys { get; set; } = new List<string>();
        public bool? PermissionContinuity { get; set; }
        public bool? ConsumedInSameFrame { get; set; }
        public PrecisionSetCheck FirstCheck { get; set; }
        public PrecisionSetCheck LastCheck { get; set; }
        public PrecisionSetCheck LastRecheck { get; set; }
        public int? LinkedAttempt { get; set; }
        public int? SelectedSequence { get; set; }
        public int? CommittedSequence { get; set; }
        public int? StartedSequence { get; set; }
        public int? UnconfirmedSequence { get; set; }
        public NativeControlSnapshot SelectionPermission { get; set; }
    }

    // This research fixture is not a player-visible hit/cast trigger or direct UB tap.
    public sealed class PrecisionSetEvent
    {
        public string RequestId { get; set; }
        public string Mode { get; set; }
        public string Phase { get; set; }
        public int? Lane { get; set; }
        public int? Frame { get; set; }
        public bool? Enabled { get; set; }
        public PrecisionSetEvent DeepClone() => new PrecisionSetEvent
        { RequestId = RequestId, Mode = Mode, Phase = Phase, Lane = Lane, Frame = Frame, Enabled = Enabled };
    }

    public sealed class PrecisionSetCheck
    {
        public int Frame { get; set; }
        public int RealFrame { get; set; }
        public bool Ready { get; set; }
        public bool Permission { get; set; }
        public bool PermissionEvaluated { get; set; }
        public bool Recheck { get; set; }
    }

    public sealed class PrecisionSetAudit
    {
        public string RequestId { get; set; }
        public string Mode { get; set; }
        public string Phase { get; set; }
        public int Lane { get; set; }
        public int TargetFrame { get; set; }
        public string Status { get; set; }
        public int? Frame { get; set; }
        public int? RealFrame { get; set; }
        public int? Sequence { get; set; }
        public int? ActorUnitId { get; set; }
        public int? ExpectedUbOrdinal { get; set; }
        public double? TpBefore { get; set; }
        public NativeControlSnapshot Before { get; set; }
        public NativeControlSnapshot After { get; set; }
        public List<string> ChangedKeys { get; set; } = new List<string>();
        public bool? PermissionContinuity { get; set; }
        public PrecisionSetCheck FirstCheck { get; set; }
        public PrecisionSetCheck LastCheck { get; set; }
        public PrecisionSetCheck LastRecheck { get; set; }
        public int? LinkedAttempt { get; set; }
        public int? SelectedSequence { get; set; }
        public int? CommittedSequence { get; set; }
        public int? StartedSequence { get; set; }
        public int? UnconfirmedSequence { get; set; }
        public NativeControlSnapshot SelectionPermission { get; set; }
    }

    internal sealed class NativeControlState
    {
        private sealed class VisibleAimRuntime
        {
            public VisibleAimRule Rule;
            public bool Witnessed;
            public int WitnessFrame;
            public int WitnessRealFrame;
            public int WitnessUnitId;
            public int WitnessActionId;
            public int? WitnessTargetPartsIndex;
            public long? WitnessDamage;
            public int TargetFrame;
            public VisibleAimAudit Audit;
        }

        private readonly List<NativeControlRule> rules;
        private readonly PrecisionSetEvent precision;
        private readonly bool observeBoss;
        private readonly List<BossControlRule> bossRules;
        private readonly bool observeVisibleAim;
        private readonly List<VisibleAimRuntime> visibleAims;
        private readonly Dictionary<(int lane, int skillId), int> skillCastCounts = new Dictionary<(int, int), int>();
        private readonly Dictionary<(int lane, int skillId, int castOrdinal), int> skillHitCounts = new Dictionary<(int, int, int), int>();
        private readonly List<int> tappedLanesThisFrame = new List<int>();
        private PrecisionSetAudit precisionAudit;
        private readonly List<NativeControlAudit> audit = new List<NativeControlAudit>();
        private readonly List<NativeControlUbEvent> lifecycle = new List<NativeControlUbEvent>();
        private readonly HashSet<string> applied = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<BossControlAudit> bossAudit = new List<BossControlAudit>();
        private readonly List<BossControlUbEvent> bossLifecycle = new List<BossControlUbEvent>();
        private readonly HashSet<string> appliedBoss = new HashSet<string>(StringComparer.Ordinal);
        private UnitCtrl[] slots = Array.Empty<UnitCtrl>();
        private int[] counts = Array.Empty<int>();
        private int[] attempts = Array.Empty<int>();
        private bool[] ordinalUncertain = Array.Empty<bool>();
        private UnitCtrl bossSlot;
        private int bossInstanceId;
        private bool bossAmbiguous;
        private int bossCount;
        private int bossAttempt;
        private bool bossOrdinalUncertain;
        private int sequence;
        // The only start witness accepted is StartAction returning success within
        // OnCutInEnd's successful ConsumeEnergy -> SetState(SKILL_1) call.
        private UnitCtrl activeCommit;
        private bool successfulStart;

        public NativeControlState(IEnumerable<NativeControlRule> rules, IEnumerable<PrecisionSetEvent> precisionEvents = null, IEnumerable<BossControlRule> bossRules = null, IEnumerable<VisibleAimRule> visibleAimRules = null)
        {
            this.rules = (rules ?? Enumerable.Empty<NativeControlRule>()).Select(r => r.DeepClone()).ToList();
            precision = precisionEvents?.SingleOrDefault()?.DeepClone();
            observeBoss = bossRules != null;
            this.bossRules = (bossRules ?? Enumerable.Empty<BossControlRule>()).Select(r => r.DeepClone()).ToList();
            observeVisibleAim = visibleAimRules != null;
            visibleAims = (visibleAimRules ?? Enumerable.Empty<VisibleAimRule>())
                .Select(r => new VisibleAimRuntime { Rule = r.DeepClone() })
                .ToList();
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
            (request.ControlEvents != null || request.PrecisionSetEvents?.Count > 0 || request.BossControlEvents != null || request.VisibleAimEvents != null) && ObservationError(request) == null;

        public static string Validate(BattleSimulationRequest request)
        {
            bool precise = request.PrecisionSetEvents?.Count > 0;
            bool hasBoss = request.BossControlEvents != null;
            bool hasAim = request.VisibleAimEvents != null;
            if ((request.ControlEvents == null || request.ControlEvents.Count == 0) && !precise && !hasBoss && !hasAim) return null;
            var error = ObservationError(request);
            if (error != null) return error;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rule in request.ControlEvents ?? new List<NativeControlRule>())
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
            if (precise)
            {
                if (request.PrecisionSetEvents.Count != 1) return "PrecisionSetEvents requires exactly one event.";
                var p = request.PrecisionSetEvents[0];
                if (p == null || string.IsNullOrWhiteSpace(p.RequestId) || !ids.Add(p.RequestId) ||
                    p.Mode != "logical-frame-fixture-v1" || p.Phase != "AfterUpdatesBeforeUBSelection" ||
                    p.Lane == null || p.Lane.Value < 0 || p.Lane.Value >= 5 || p.Frame == null ||
                    p.Frame.Value < 1 || p.Frame.Value >= (long)request.BattleTime * 60 || p.Enabled != true ||
                    request.SetToggles?.Count != 5)
                    return "PrecisionSetEvents has invalid fixture ID, mode, phase, lane, frame, SET value, or initial toggles.";
            }
            if (hasBoss)
            {
                foreach (var rule in request.BossControlEvents)
                {
                    if (rule == null || string.IsNullOrWhiteSpace(rule.RuleId) || !ids.Add(rule.RuleId))
                        return "BossControlEvents requires unique nonempty RuleId.";
                    if (rule.ActorKind != "boss")
                        return "BossControlEvents requires ActorKind='boss'.";
                    if (!rule.UbOrdinal.HasValue || rule.UbOrdinal.Value < 1)
                        return "BossControlEvents has invalid UB ordinal.";
                    if (rule.BossUnitId.HasValue && rule.BossUnitId.Value < 1)
                        return "BossControlEvents has invalid BossUnitId.";
                    if ((rule.SetChanges == null || rule.SetChanges.Count == 0) && !rule.AutoEnabled.HasValue)
                        return "BossControlEvents requires an explicit SET or Auto change.";
                    var lanes = new HashSet<int>();
                    foreach (var change in rule.SetChanges ?? new List<NativeControlChange>())
                        if (change == null || !change.Lane.HasValue || change.Lane.Value < 0 ||
                            change.Lane.Value >= 5 || !change.Enabled.HasValue || !lanes.Add(change.Lane.Value))
                            return "BossControlEvents has invalid or duplicate target lane/change.";
                }
            }
            if (hasAim)
            {
                if (request.VisibleAimEvents.Count > 0 && request.SetToggles?.Count != 5)
                    return "VisibleAimEvents requires five initial SetToggles.";
                long limitFrames = (long)request.BattleTime * 60;
                foreach (var rule in request.VisibleAimEvents)
                {
                    if (rule == null || string.IsNullOrWhiteSpace(rule.RequestId) || !ids.Add(rule.RequestId))
                        return "VisibleAimEvents requires unique nonempty RequestId.";
                    if (rule.Mode != "visible-aim-v1" || rule.Phase != "AfterUpdatesBeforeUBSelection")
                        return "VisibleAimEvents has invalid Mode or Phase.";
                    if (!rule.TriggerActorLane.HasValue || rule.TriggerActorLane.Value < 0 || rule.TriggerActorLane.Value >= 5)
                        return "VisibleAimEvents has invalid TriggerActorLane.";
                    if (!rule.SkillId.HasValue || rule.SkillId.Value < 1)
                        return "VisibleAimEvents has invalid SkillId.";
                    if (rule.TriggerKind != "cast" && rule.TriggerKind != "hit")
                        return "VisibleAimEvents requires TriggerKind 'cast' or 'hit'.";
                    if (!rule.CastOrdinal.HasValue || rule.CastOrdinal.Value < 1)
                        return "VisibleAimEvents has invalid CastOrdinal.";
                    if (rule.TriggerKind == "cast" && rule.HitIndex.HasValue)
                        return "VisibleAimEvents HitIndex must be null for TriggerKind 'cast'.";
                    if (rule.TriggerKind == "hit" && (!rule.HitIndex.HasValue || rule.HitIndex.Value < 1))
                        return "VisibleAimEvents HitIndex must be >= 1 for TriggerKind 'hit'.";
                    if (!rule.OffsetFrames.HasValue || rule.OffsetFrames.Value < 0 || rule.OffsetFrames.Value >= limitFrames)
                        return "VisibleAimEvents has invalid OffsetFrames.";
                    if (!rule.TargetLane.HasValue || rule.TargetLane.Value < 0 || rule.TargetLane.Value >= 5)
                        return "VisibleAimEvents has invalid TargetLane.";
                    if (rule.ActionKind != "set_on" && rule.ActionKind != "tap_ub")
                        return "VisibleAimEvents requires ActionKind 'set_on' or 'tap_ub'.";
                }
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
            skillCastCounts.Clear();
            skillHitCounts.Clear();
            tappedLanesThisFrame.Clear();
        }

        public void CaptureBoss(UnitCtrl bossUnit, List<UnitCtrl> enemyList)
        {
            if (!observeBoss) return;
            bossSlot = null;
            bossInstanceId = 0;
            bossAmbiguous = false;
            bossCount = 0;
            bossAttempt = 0;
            bossOrdinalUncertain = false;
            var bosses = (enemyList ?? new List<UnitCtrl>())
                .Where(e => e != null && e.IsOther && !e.IsSummonOrPhantom && e.IsBoss)
                .ToList();
            if (bosses.Count > 1)
            {
                bossAmbiguous = true;
                return;
            }
            if (bossUnit != null && bossUnit.IsOther && !bossUnit.IsSummonOrPhantom && bossUnit.IsBoss
                && bosses.Any(e => ReferenceEquals(e, bossUnit)))
            {
                bossSlot = bossUnit;
                bossInstanceId = 1;
            }
            else if (bosses.Count == 1)
            {
                bossSlot = bosses[0];
                bossInstanceId = 1;
            }
        }

        private bool IsBossSlot(UnitCtrl actor) =>
            observeBoss && !bossAmbiguous && bossSlot != null && ReferenceEquals(bossSlot, actor);

        private BossControlUbEvent RecordBoss(string phase, UnitCtrl actor, int ordinal)
        {
            var ev = new BossControlUbEvent
            {
                Phase = phase, ActorKind = "boss", ActorUnitId = actor.UnitId,
                ActorEnemyId = actor.enemyId, ActorInstanceId = bossInstanceId,
                UbOrdinal = ordinal, Frame = BattleHeaderController.CurrentFrameCount,
                RealFrame = actor.battleManager.FrameCount, Sequence = ++sequence, Attempt = bossAttempt
            };
            bossLifecycle.Add(ev);
            return ev;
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
            // Link observations only. Permission may also have come from Auto, an ordinary rule,
            // or a later state change; this is not causal proof of an actual player's operation.
            if (precisionAudit?.Status == "Accepted" && precisionAudit.Lane == lane &&
                precisionAudit.ExpectedUbOrdinal == ordinal)
            {
                if (phase == "Selected" && precisionAudit.SelectedSequence == null)
                {
                    precisionAudit.LinkedAttempt = ev.Attempt;
                    precisionAudit.SelectedSequence = ev.Sequence;
                    precisionAudit.SelectionPermission = Snapshot();
                }
                if (precisionAudit.LinkedAttempt == ev.Attempt)
                {
                    if (phase == "Committed") precisionAudit.CommittedSequence = ev.Sequence;
                    if (phase == "Started") precisionAudit.StartedSequence = ev.Sequence;
                    if (phase == "StartUnconfirmed" || phase == "StartedOrdinalUncertain")
                        precisionAudit.UnconfirmedSequence = ev.Sequence;
                }
            }
            if (observeVisibleAim)
            {
                foreach (var va in visibleAims)
                {
                    var a = va.Audit;
                    if (a == null || a.Status != "Accepted" || a.TargetLane != lane) continue;
                    if (a.ActionKind == "set_on")
                    {
                        if (a.ExpectedUbOrdinal != ordinal) continue;
                        if (phase == "Selected" && a.SelectedSequence == null)
                        {
                            a.LinkedAttempt = ev.Attempt;
                            a.SelectedSequence = ev.Sequence;
                            a.SelectionPermission = Snapshot();
                        }
                        if (a.LinkedAttempt == ev.Attempt)
                        {
                            if (phase == "Committed") a.CommittedSequence = ev.Sequence;
                            if (phase == "Started") a.StartedSequence = ev.Sequence;
                            if (phase == "StartUnconfirmed" || phase == "StartedOrdinalUncertain")
                                a.UnconfirmedSequence = ev.Sequence;
                        }
                    }
                    else if (a.ActionKind == "tap_ub")
                    {
                        if (phase == "Selected" && a.SelectedSequence == null &&
                            ev.Frame == a.Frame && ev.RealFrame == a.RealFrame)
                        {
                            a.LinkedAttempt = ev.Attempt;
                            a.SelectedSequence = ev.Sequence;
                            a.SelectionPermission = Snapshot();
                            a.ConsumedInSameFrame = true;
                        }
                        if (a.LinkedAttempt == ev.Attempt)
                        {
                            if (phase == "Committed") a.CommittedSequence = ev.Sequence;
                            if (phase == "Started") a.StartedSequence = ev.Sequence;
                            if (phase == "StartUnconfirmed" || phase == "StartedOrdinalUncertain")
                                a.UnconfirmedSequence = ev.Sequence;
                        }
                    }
                }
            }
            return ev;
        }

        private void UpdateVisibleAimContinuity(NativeControlSnapshot after)
        {
            if (!observeVisibleAim) return;
            foreach (var va in visibleAims)
            {
                var a = va.Audit;
                if (a?.Status == "Accepted" && a.ActionKind == "set_on" && a.SelectedSequence == null && !after.Set[a.TargetLane])
                    a.PermissionContinuity = false;
            }
        }

        // Player-visible skill cast witness (hooked directly at UnitActionController.StartAction,
        // independent of CalcStats so CalcStats=0 runs still observe casts).
        public void ObserveSkillCast(UnitCtrl actor, int skillId, int actionId)
        {
            if (!observeVisibleAim || skillId <= 0) return;
            int lane = Lane(actor);
            if (lane < 0) return;
            var key = (lane, skillId);
            skillCastCounts.TryGetValue(key, out int prev);
            int castOrd = prev + 1;
            skillCastCounts[key] = castOrd;
            int frame = BattleHeaderController.CurrentFrameCount;
            int realFrame = actor.battleManager != null ? actor.battleManager.FrameCount : 0;
            foreach (var va in visibleAims)
            {
                if (va.Witnessed || va.Rule.TriggerKind != "cast") continue;
                if (va.Rule.TriggerActorLane != lane || va.Rule.SkillId != skillId || va.Rule.CastOrdinal != castOrd) continue;
                va.Witnessed = true;
                va.WitnessFrame = frame;
                va.WitnessRealFrame = realFrame;
                va.WitnessUnitId = actor.UnitId;
                va.WitnessActionId = actionId;
                va.TargetFrame = frame + va.Rule.OffsetFrames.Value;
            }
        }

        // Player-visible skill hit witness (hooked directly at UnitCtrl.SetDamageImpl,
        // independent of CalcStats). Slip damage and non-positive damage are ignored.
        public void ObserveSkillHit(UnitCtrl target, UnitCtrl source, int skillId, int actionId, long damage, int targetPartsIndex, bool isSlipDamage)
        {
            if (!observeVisibleAim || isSlipDamage || damage <= 0 || skillId <= 0 || target == null) return;
            int lane = Lane(source);
            if (lane < 0) return;
            if (!skillCastCounts.TryGetValue((lane, skillId), out int castOrd) || castOrd < 1) return;
            var key = (lane, skillId, castOrd);
            skillHitCounts.TryGetValue(key, out int prev);
            int hitIdx = prev + 1;
            skillHitCounts[key] = hitIdx;
            int frame = BattleHeaderController.CurrentFrameCount;
            int realFrame = source.battleManager != null ? source.battleManager.FrameCount : 0;
            foreach (var va in visibleAims)
            {
                if (va.Witnessed || va.Rule.TriggerKind != "hit") continue;
                if (va.Rule.TriggerActorLane != lane || va.Rule.SkillId != skillId ||
                    va.Rule.CastOrdinal != castOrd || va.Rule.HitIndex != hitIdx) continue;
                va.Witnessed = true;
                va.WitnessFrame = frame;
                va.WitnessRealFrame = realFrame;
                va.WitnessUnitId = source.UnitId;
                va.WitnessActionId = actionId;
                va.WitnessTargetPartsIndex = targetPartsIndex;
                va.WitnessDamage = damage;
                va.TargetFrame = frame + va.Rule.OffsetFrames.Value;
            }
        }

        public void Selected(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane >= 0)
            {
                ++attempts[lane];
                Record("Selected", lane, actor, counts[lane] + 1);
                return;
            }
            if (IsBossSlot(actor))
            {
                ++bossAttempt;
                RecordBoss("Selected", actor, bossCount + 1);
            }
        }

        public void Committed(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane >= 0)
            {
                activeCommit = actor;
                successfulStart = false;
                Record("Committed", lane, actor, counts[lane] + 1);
                return;
            }
            if (IsBossSlot(actor))
            {
                activeCommit = actor;
                successfulStart = false;
                RecordBoss("Committed", actor, bossCount + 1);
            }
        }

        public void ObserveSuccessfulStart(UnitCtrl actor)
        {
            if (ReferenceEquals(activeCommit, actor)) successfulStart = true;
        }

        public void Complete(UnitCtrl actor)
        {
            int lane = Lane(actor);
            if (lane >= 0)
            {
                if (!ReferenceEquals(activeCommit, actor)) return;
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
                    if (precisionAudit?.Status == "Accepted" && precisionAudit.SelectedSequence == null &&
                        !after.Set[precisionAudit.Lane]) precisionAudit.PermissionContinuity = false;
                    UpdateVisibleAimContinuity(after);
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
                return;
            }
            if (!IsBossSlot(actor) || !ReferenceEquals(activeCommit, actor)) return;
            activeCommit = null;
            if (!successfulStart || actor.CurrentState != UnitCtrl.ActionState.SKILL_1 ||
                actor.CurrentSkillId != actor.UnionBurstSkillId)
            {
                RecordBoss("StartUnconfirmed", actor, bossCount + 1);
                bossOrdinalUncertain = true;
                return;
            }
            successfulStart = false;
            int bossOrdinal = ++bossCount;
            var bossStart = RecordBoss(bossOrdinalUncertain ? "StartedOrdinalUncertain" : "Started", actor, bossOrdinal);
            if (bossOrdinalUncertain) return;
            foreach (var rule in bossRules)
            {
                if (rule.UbOrdinal != bossOrdinal ||
                    (rule.BossUnitId.HasValue && rule.BossUnitId.Value != actor.UnitId) ||
                    !appliedBoss.Add(rule.RuleId)) continue;
                var before = Snapshot();
                foreach (var change in rule.SetChanges)
                    slots[change.Lane.Value].pressing = change.Enabled.Value;
                if (rule.AutoEnabled.HasValue)
                    MyGameCtrl.Instance.IsAutoMode = rule.AutoEnabled.Value;
                var after = Snapshot();
                if (precisionAudit?.Status == "Accepted" && precisionAudit.SelectedSequence == null &&
                    !after.Set[precisionAudit.Lane]) precisionAudit.PermissionContinuity = false;
                UpdateVisibleAimContinuity(after);
                var changed = new List<string>();
                for (int i = 0; i < slots.Length; i++)
                    if (before.Set[i] != after.Set[i]) changed.Add($"Set[{i}]");
                if (before.Auto != after.Auto) changed.Add("Auto");
                bossAudit.Add(new BossControlAudit
                {
                    RuleId = rule.RuleId, ActorKind = "boss", RequestedBossUnitId = rule.BossUnitId,
                    UbOrdinal = bossOrdinal, Status = "Reached",
                    ActorUnitId = actor.UnitId, ActorEnemyId = actor.enemyId, ActorInstanceId = bossInstanceId,
                    Frame = BattleHeaderController.CurrentFrameCount, RealFrame = actor.battleManager.FrameCount,
                    Sequence = ++sequence, TriggerFrame = bossStart.Frame,
                    TriggerRealFrame = bossStart.RealFrame, TriggerSequence = bossStart.Sequence,
                    Before = before, After = after, ChangedKeys = changed
                });
            }
        }

        // Called exactly once per update phase at the original UB selection boundary.
        // A logical frame can span multiple real frames during animation; latch once only.
        public void BeforeUbSelection(int frame, int realFrame, bool skipVisibleAim = false)
        {
            if (precision != null && precisionAudit == null && frame >= precision.Frame.Value)
            {
                var a = new PrecisionSetAudit
                {
                    RequestId = precision.RequestId, Mode = precision.Mode, Phase = precision.Phase,
                    Lane = precision.Lane.Value, TargetFrame = precision.Frame.Value,
                    Frame = frame, RealFrame = realFrame, Sequence = ++sequence
                };
                precisionAudit = a;
                if (frame != a.TargetFrame) { a.Status = "Expired"; }
                else if (slots.Length != 5 || Lane(slots[a.Lane]) != a.Lane)
                { a.Status = "RejectedSlotUnavailable"; }
                else
                {
                    var actor = slots[a.Lane];
                    a.ActorUnitId = actor.UnitId;
                    a.ExpectedUbOrdinal = counts[a.Lane] + 1;
                    a.Before = Snapshot();
                    a.After = Snapshot();
                    a.TpBefore = (double)actor.Energy;
                    var last = lifecycle.LastOrDefault(e => e.ActorLane == a.Lane);
                    if (actor.IsDead || ordinalUncertain[a.Lane] || last?.Phase == "Selected" || last?.Phase == "Committed")
                    { a.Status = "RejectedActorUnavailableOrPending"; }
                    else if (actor.pressing) { a.Status = "NoOpAlreadySet"; }
                    else
                    {
                        // SET is persistent permission, not a forced StartCutIn, a TP write, or one-shot tap.
                        actor.pressing = true;
                        a.After = Snapshot();
                        a.Status = "Accepted";
                        a.PermissionContinuity = true;
                        a.ChangedKeys.Add($"Set[{a.Lane}]");
                    }
                }
            }

            if (!observeVisibleAim || skipVisibleAim) return;
            foreach (var va in visibleAims)
            {
                if (!va.Witnessed || va.Audit != null || frame < va.TargetFrame) continue;
                var r = va.Rule;
                int targetLane = r.TargetLane.Value;
                var a = new VisibleAimAudit
                {
                    RequestId = r.RequestId, Mode = r.Mode, Phase = r.Phase,
                    TriggerActorLane = r.TriggerActorLane.Value, TriggerActorUnitId = va.WitnessUnitId,
                    SkillId = r.SkillId.Value, TriggerKind = r.TriggerKind,
                    CastOrdinal = r.CastOrdinal.Value, HitIndex = r.HitIndex, OffsetFrames = r.OffsetFrames.Value,
                    TargetLane = targetLane, ActionKind = r.ActionKind,
                    WitnessFrame = va.WitnessFrame, WitnessRealFrame = va.WitnessRealFrame,
                    WitnessActionId = va.WitnessActionId,
                    WitnessTargetPartsIndex = va.WitnessTargetPartsIndex, WitnessDamage = va.WitnessDamage,
                    TargetFrame = va.TargetFrame, Frame = frame, RealFrame = realFrame, Sequence = ++sequence
                };
                va.Audit = a;
                if (frame != va.TargetFrame) { a.Status = "Expired"; continue; }
                if (slots.Length != 5 || Lane(slots[targetLane]) != targetLane)
                { a.Status = "RejectedSlotUnavailable"; continue; }
                var actor = slots[targetLane];
                a.TargetActorUnitId = actor.UnitId;
                a.ExpectedUbOrdinal = counts[targetLane] + 1;
                a.Before = Snapshot();
                a.After = Snapshot();
                a.TpBefore = (double)actor.Energy;
                var last = lifecycle.LastOrDefault(e => e.ActorLane == targetLane);
                if (actor.IsDead || ordinalUncertain[targetLane] || last?.Phase == "Selected" || last?.Phase == "Committed")
                { a.Status = "RejectedActorUnavailableOrPending"; continue; }
                if (actor.pressing) { a.Status = "NoOpAlreadySet"; continue; }
                if (r.ActionKind == "set_on")
                {
                    actor.pressing = true;
                    a.After = Snapshot();
                    a.Status = "Accepted";
                    a.PermissionContinuity = true;
                    a.ChangedKeys.Add($"Set[{targetLane}]");
                }
                else
                {
                    // One-shot native manual tap flag; cleared immediately in AfterUbSelection().
                    actor.IsUbExecTrying = true;
                    tappedLanesThisFrame.Add(targetLane);
                    a.After = Snapshot();
                    a.Status = "Accepted";
                    a.ConsumedInSameFrame = false;
                    a.ChangedKeys.Add($"TapUb[{targetLane}]");
                }
            }
        }

        // Unconditionally clears any one-shot manual UB tap set by BeforeUbSelection on this frame,
        // including when TryExecUnionBurst returned early during cut-in/next-wave.
        public void AfterUbSelection()
        {
            if (tappedLanesThisFrame.Count == 0) return;
            foreach (int lane in tappedLanesThisFrame)
                if (lane >= 0 && lane < slots.Length && slots[lane] != null)
                    slots[lane].IsUbExecTrying = false;
            tappedLanesThisFrame.Clear();
        }

        // Log the return values from the two existing natural readiness/permission checks;
        // never call readiness or target refresh again merely to obtain evidence.
        public void ObservePrecisionCheck(UnitCtrl actor, bool ready, bool permission, bool recheck)
        {
            var a = precisionAudit;
            if (a?.Status != "Accepted" || a.SelectedSequence != null || Lane(actor) != a.Lane) return;
            var c = new PrecisionSetCheck { Frame = BattleHeaderController.CurrentFrameCount,
                RealFrame = actor.battleManager.FrameCount, Ready = ready,
                Permission = permission, PermissionEvaluated = ready, Recheck = recheck };
            if (a.FirstCheck == null) a.FirstCheck = c;
            if (recheck) a.LastRecheck = c;
            else a.LastCheck = c;
        }

        public void ObserveVisibleAimCheck(UnitCtrl actor, bool ready, bool permission, bool recheck)
        {
            if (!observeVisibleAim) return;
            int lane = Lane(actor);
            if (lane < 0) return;
            int frame = BattleHeaderController.CurrentFrameCount;
            int realFrame = actor.battleManager != null ? actor.battleManager.FrameCount : 0;
            foreach (var va in visibleAims)
            {
                var a = va.Audit;
                if (a?.Status != "Accepted" || a.SelectedSequence != null || a.TargetLane != lane) continue;
                if (a.ActionKind == "tap_ub" && (a.Frame != frame || a.RealFrame != realFrame)) continue;
                var c = new PrecisionSetCheck { Frame = frame, RealFrame = realFrame,
                    Ready = ready, Permission = permission, PermissionEvaluated = ready, Recheck = recheck };
                if (a.FirstCheck == null) a.FirstCheck = c;
                if (recheck) a.LastRecheck = c;
                else a.LastCheck = c;
            }
        }

        public List<VisibleAimAudit> GetVisibleAimAudit()
        {
            if (!observeVisibleAim) return null;
            var result = new List<VisibleAimAudit>(visibleAims.Count);
            foreach (var va in visibleAims)
            {
                if (va.Audit != null) { result.Add(va.Audit); continue; }
                var r = va.Rule;
                result.Add(new VisibleAimAudit
                {
                    RequestId = r.RequestId, Mode = r.Mode, Phase = r.Phase,
                    TriggerActorLane = r.TriggerActorLane.Value,
                    TriggerActorUnitId = va.Witnessed ? (int?)va.WitnessUnitId : null,
                    SkillId = r.SkillId.Value, TriggerKind = r.TriggerKind,
                    CastOrdinal = r.CastOrdinal.Value, HitIndex = r.HitIndex, OffsetFrames = r.OffsetFrames.Value,
                    TargetLane = r.TargetLane.Value, ActionKind = r.ActionKind,
                    Status = "Unreached",
                    WitnessFrame = va.Witnessed ? (int?)va.WitnessFrame : null,
                    WitnessRealFrame = va.Witnessed ? (int?)va.WitnessRealFrame : null,
                    WitnessActionId = va.Witnessed ? (int?)va.WitnessActionId : null,
                    WitnessTargetPartsIndex = va.Witnessed ? va.WitnessTargetPartsIndex : null,
                    WitnessDamage = va.Witnessed ? va.WitnessDamage : null,
                    TargetFrame = va.Witnessed ? (int?)va.TargetFrame : null,
                    ChangedKeys = new List<string>()
                });
            }
            return result;
        }

        public List<PrecisionSetAudit> GetPrecisionAudit()
        {
            if (precision == null) return null;
            return new List<PrecisionSetAudit> { precisionAudit ?? new PrecisionSetAudit
            { RequestId = precision.RequestId, Mode = precision.Mode, Phase = precision.Phase,
              Lane = precision.Lane.Value, TargetFrame = precision.Frame.Value, Status = "Unreached" } };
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

        public List<BossControlAudit> GetBossAudit()
        {
            if (!observeBoss) return null;
            var result = bossAudit.ToList();
            foreach (var rule in bossRules.Where(r => !appliedBoss.Contains(r.RuleId)))
            {
                string status = (bossSlot == null || bossAmbiguous)
                    ? "BossSlotUnavailable"
                    : (rule.BossUnitId.HasValue && rule.BossUnitId.Value != bossSlot.UnitId)
                        ? "BossUnitIdMismatch"
                        : "Unreached";
                result.Add(new BossControlAudit
                {
                    RuleId = rule.RuleId, ActorKind = "boss", RequestedBossUnitId = rule.BossUnitId,
                    UbOrdinal = rule.UbOrdinal.Value, Status = status, ChangedKeys = new List<string>()
                });
            }
            return result;
        }

        public List<BossControlUbEvent> GetBossLifecycle() => observeBoss ? bossLifecycle.ToList() : null;
    }
}
