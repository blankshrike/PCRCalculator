# Experimental TP state trace (v3.0.0 research branch)

Baseline: `137956c28521d6f70938a3fda531805c1ffde175`. This patch changes observation only; it is not yet established that gameplay results are unchanged.

- Request `CalcStats` bit 512 (`1 << 9`) to include `Stats.TpStateChanges`. For a previous full trace request with mask 511, use 1023. The existing normalization and `TpChangeEvents` remain unchanged. With bit 512 off the new field is omitted.
- The independent stream records every assignment via the clamped Energy setter and the raw internal energy setter, including no-op, consumption, drain, init and mode changes. The initial backing-field default is not an assignment event. The raw path deliberately retains its existing uncapped semantics. Before/request/after are observations; a null value is not zero.
- Sequence is strictly increasing within this TP stream, resets per battle, and orders repeated assignments within a frame. It is not a cross-stream sequence. Logical and engine frame counters may reset during setup; sequence is the ordering authority.
- TraceInstanceId identifies a UnitCtrl reference within a battle, allocated on its first observation as target or source. ObservedEngineInstanceId is the raw engine value and can be unassigned at initialization. Other/summon flags and UnitId reflect their values at capture time. LaneIndex uses roster UnitId lookup for nonsummon player units; -1 means unavailable/not a roster lane. Duplicate roster IDs would require independent disambiguation. Source may be null; its current skill is observed context, not a guaranteed causal action ID. Readiness uses the pinned engine's >= cap convention.
- A runtime source scan found the raw start-TP write in BattleManager and the direct Energy increment in UnitCtrl_add, both covered. No changes to those callers or to legacy positive+UB filtering.
- No game assets, databases, account data, or binaries are included in this change.

## Required validation before research use

1. Build unmodified pinned source and compare with original release using identical request, database, assets, seed, runtime configuration. Build the published patch only after publication.
2. Compare pristine versus patched OFF and ON; old statistics, damage, completed frame, skill, hit, buff, TP, UB streams and control decisions must match. Normalize only the new field and the opt-in bit in teacher-payload metadata. No gameplay differences permitted.
3. Validate sequence/instance continuity and signed deltas with documented precision, cap/raw distinction, start-TP initialization, same-frame multiple changes, resets, positive+UB legacy projection, zero gains and negative effects; never claim exact cross-stream causation from a frame alone.
4. Run identical frozen JP D2 roots and fixed prefixes including TP losses; separately reproduce calibrated TW tests when their pinned resources are available. Check repeated and concurrent requests, including nonzero initial TP and summon instances. Any missing mutation or mismatch blocks use for optimization. Only then run the frozen P118 experiments.
