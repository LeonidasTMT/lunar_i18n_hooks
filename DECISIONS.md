# DECISIONS (append-only)

## 2026-12-30 — Reverse-engineer pre-test audit: candidate 14 (2dd546a3) cleared for owner test, no edits applied
Rationale: 17:15 zero-follow-lines crash traced to locked-snapshot `foreach (Transform ch in own)`
(snapshot_lock_ec766463/DialogHeadFollow.cs:176) — il2cpp Transform enumerator yields boxed
Il2CppSystem.Object, uncastable to UnityEngine.Transform; throw at InitializeAndSnap killed every
snap + per-frame LateUpdate throw at StepBodyReal. Candidate-14 index loop (GetChild) closes the
only observed site; exhaustive scan of both live files found no remaining hard cast from
Il2CppSystem.Object nor Unity-type-casting foreach over il2cpp enumerators (Plugin IEnumerable
foreach safe — no Unity cast). Gate mechanism guards PASS; lineage-vs-lock FAILs expected pre-
verification (lock remains ec766463).
Residuals logged, NOT applied: (MED) attach-path asymmetry — prefix attach never sets
ConvController, pump behavior differs by path; patch deferred until after this test because it
changes which pump drives the box. (LOW) parked yield: stale _parkDirWorld latch + missing
rig-root exclusion in parked probe. (LOW) telemetry: chars= prints _parkHits, _occChars unlogged.
(DOC) CHANGELOG $MD literals filled; ledger/telemetry-dictionary stale rows pending.
Decision: test before further mutation; re-audit only if follow lines absent or churn persists post-run.
