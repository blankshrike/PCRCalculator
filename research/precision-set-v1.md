# Optional native SET frame fixture (research v1)

This separate, experimental source branch adds a narrowly scoped simulator event. It is **not** a game-client automation interface, direct UB tap, hit/cast trigger, verified player-visible timing window, or damage optimization feature. Keep the parent `research/native-control-events-v1` source and binary separately reproducible.

## Opt in

Within one otherwise valid `/simulate` request row, add the following field (example values are illustrative, not a battle configuration):

```json
"PrecisionSetEvents": [
  {"RequestId":"fixture-1","Mode":"logical-frame-fixture-v1","Phase":"AfterUpdatesBeforeUBSelection","Lane":2,"Frame":1000,"Enabled":true}
]
```

One event, one original engine-sorted player lane `[0,4]`, one persistent SET ON. A logical frame integer must be at least 1 and less than `BattleTime*60`. The row must have exactly five distinct original guild-battle players, five explicit `SetToggles`, RepeatCount=1, and no fixed/semantic/sequence UB schedule. Ordinary native `ControlEvents` may coexist, with a nonempty unique ID across both types; use their normal semantics. The early JSON shape gate checks an opted-in row's top-level DTO field names/duplicates, and the precise event's exact field names, duplicates, count, and primitive types. Existing nested legacy DTO formats are not redefined by the gate. Semantic errors are rejected by existing per-row validation before dispatch. Unknown legacy fields in wholly non-opted-in requests retain existing behavior; this is not a general strict replacement API. Absent, null, and empty precision lists carry no precision event and produce no new response field.

## Ordering and evidence

`BattleManager` invokes the fixture after ordinary per-frame unit, coroutine, spine and script updates, just before the original natural UB selection. It applies at most once at the first reached phase matching the exact **logical** frame; repeated real frames cannot replay it. It does not modify selection/commit order, TP, or action execution directly. An already SET lane is a no-op, a dead/uncertain/pending lane is rejected, a skipped logical frame expires, and a battle that ends before the event leaves it unreached. Readiness is not a precondition of changing a SET toggle; a legal accepted SET may wait until later TP/readiness. The same original native readiness/permission checks are observed (no duplicate side-effectful queries). An accepted event may be followed by natural selection only much later or not at all. An ordinary rule that disables the same SET before selection breaks recorded permission continuity. Auto or other state changes may independently enable UB; no unique cause is asserted.

`PrecisionSetAudit` is a separate, optional response array. Its one row includes requested mode/phase/lane/target frame, status, actual logical/real frame and sequence (if observed), actor, expected ordinal, TP before, permissions before/after, keys changed, permission-continuity indicator, and first/last native readiness/permission checks plus last recheck. The linked attempt and Selected/Committed/Started/Unconfirmed sequences refer to the existing `ControlUbLifecycle` stream, not to other stat streams. Sequence gaps in the ordinary output can reflect the separate precision audit. Inspect all competing actors in the existing lifecycle; a linked Started is evidence of a normal engine action, **not** proof of a visible player's precise click. No new cast/hit observer or verified UI reaction model is supplied.

## Verification specification (not a report of executed tests)

Perform only after publication of corresponding source; use locally authorized compatible simulator inputs and assets that are not distributed with this source. Keep the parent binary/reference output for comparison. Build using `dotnet build PCRCalculatorServer/PCRCalculatorServer.csproj -c Release` with the repository's pinned prerequisites. Run isolated localhost instances with the same immutable DB/resources/seed; archive SHA and request/response data privately.

1. Offline shape/semantic checks: missing or unknown event field, duplicated event property (including case variants), duplicated root property, noninteger lane/frame, null item, malformed array, false SET, invalid mode/phase, lane outside range, frame outside battle, extra events, ID collision with ordinary rule, invalid player count/toggles, repeat, fixed/semantic/sequence mixes. Denial must precede dispatch. Absent/null/empty precision lists do not change old response schema.
2. Baseline/no-opt-in and empty precision list: compare complete battle fields and all pre-existing native audit/lifecycle to the original trace at the same seed and scope. Do not ignore unproven differences.
3. Observe a fixture on an already-SET player (`NoOpAlreadySet`, no changed keys), and one on an off player at a phase where normal selection is possible (`Accepted`, exactly `Set[lane]`, other keys unchanged). Do not force an action to obtain positive evidence. Record native attempted/committed/started sequences if naturally present. In a fixture with TP not ready, expected legal SET ON but no immediate UB requirement.
4. Try predetermined neighboring logical frames (before, during, after a known simulation event), including one where another actor is naturally eligible. Verify at most one latch even with repeated logical frames; maintain shared sequence. A same-frame pending/uncertain actor rejection or no selection is not a failed simulation result if logged truthfully.
5. Use a naturally early-ended battle or known skipped logical frame to check Unreached/Expired without synthetic TP/damage changes. Verify request and battle reset on repeated independent requests; no audit leaks into subsequent legacy runs. A normal ordinary rule after an accepted state change must still execute in native order, including no-op audit.
6. Stop on old baseline regression, strict shape failure, or ambiguous links. Treat positive output only as model-fixture state/selection semantics. No true-aim removal or player-window claim follows. A future visible cast/hit trigger needs separate confirmed source, cast/instance/ordinal and phase observations, human-executable cues and independent real-game validation.
