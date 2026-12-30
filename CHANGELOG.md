# Build timeline 09:51 → 17:2x (2026-12-28) — live truth: DIALOG_BEHAVIOR_LEDGER.md

Each line = deployed build (dll mtime) + the defect it targeted. Log excerpts in
`vr_dialog_patch_dump/runtime_dialog_log_excerpt_*.log` are the evidence trail.

| Time | Build | Change / finding |
|------|-------|------------------|
| 09:51 | — | bed rode `_moves`: scene props captured → `IsSceneProp` (no Canvas ancestor ⇒ prop) |
| 10:06 | v+ | freecam opt-in (`` toggle, InputSystem devices); legacy Input dead in build |
| 10:22 | v+ | `dialogWorldSpaceForce`: overlay→WorldSpace flip + 0.7 m rescale |
| 10:37 | v+ | rigid root-canvas drive (`RigidRoot`) under force flag |
| 10:50 | v+ | `HarmonizeCanvases` (nested scale=1, overlay flip, foreign conv roots welded) + `DumpCanvases` |
| 10:54 | v+ | activeInHierarchy attach gate + re-snap (3 stacked NotificationManagers) |
| 11:11 | v+ | shared-pose weld (50 ms window) + snap-log throttle (15k-line flood was perf hit) |
| 11:21 | v+ | per-frame hard snap REMOVED (lazy-cone damped follow); TMP facing 180°Y fix; LogHierarchy throttled |
| 11:24 | v+ | cone 35→55 half-angle (expert); carrier table corrected |
| 11:30 | v+ | expert batch1: per-pump-cycle pose authorship (kills 20 Hz ceiling); `TryVanillaPlacement` recursion removed from Step; `CamFromController` via ResolveFieldOrProp; ConvController refresh on attach; 2 Hz `FixFacingRecheck`; redundant second snap gone |
| 11:47 | v+ | `RefreshMoves` 1 Hz (per-line spawned Description TMP escaped one-shot collect) + facing recheck over `_moves` |
| 12:01 | v+ | cone deadband 55→20 (deadband felt static) |
| 12:42 | v+ | **P12**: overlay canvas recomputes child world poses every frame and DISCARDS `SetPositionAndRotation` → WorldSpace flip made UNCONDITIONAL (flag demoted to debug extras) |
| 12:47 | v+ | continuous soft-pull inside cone (k*0.35) — small turns track, big turns full-k |
| 12:56 | v+ | `notificationAnimator` kill on dialog hierarchy (suspect #2 for per-frame pin) |
| 13:03 | v+ | **P14**: `Validate()` proven the per-frame writer via `wr=` same-tick readback probe (wr=0.00 with prefix suppression, pinned before); ValidatePrefix added |
| 13:05 | v+ | REGRESSION: prefix-skip made Validate return default `false` → game hid the dialog (textbox invisible) |
| 13:07 | v+ | **CURRENT**: ValidatePrefix→Postfix; body runs (visibility intact), `ReapplyPose()` re-asserts follower pose AFTER the body — last writer in frame wins. Awaiting headset verification. |

| 13:15 | v+ | billboard faces TOWARD viewer (mirror back-face fix) |
| 13:20 | v+ | tp/dt probe proved shared-pose freeze (_pumpCycle never advances when Pump idle) |
| 13:22 | v+ | 8 ms wall-clock authorship window replaces pump-cycle (freeze fix) |
| 13:40 | v+ | CENTRALISED rebuild: single carrier/anchor/collision/publish; consumers copy verbatim; watchdog 1Hz; stereo-first cam + census; scan cooldown 2s; offline tests PASS |
| 14:10 | v+ | EXPERT REBUILD: PumpFromGameUpdate sole driver (SweepTickPost-first); snapshot lazy-cone restored (Slerp past cone, in-cone pull removed); collision cached 10 Hz/15 deg; ResolveCentralCam stereo-first + camcensus/camcheck HMD validation; followers = ApplyCentralPose consumers; LateUpdate deleted; watchdog 1 Hz; ScanInstances 2 s cooldown; op counters (3x fewer cam/coll/writes) |
| 14:33 | v+ | 3D pitch-aware anchor (vertical FOV); lateral+vertical dodge candidates (sides>up/down>combos) replacing park-at-hit; AlignFacing snaps text world rot to rect (kills mirror heuristic) |
| 14:47 | v+ | canvas-scoped _moves capture |
| 15:0x | v+ | review P1/P2 (predicate product, rot seed, gates, freecam-before-pump, re-snap) |
| 15:5x | v+ | snapshot placement (horizontal anchor, view-plane rot) + Y180 latch |
| 16:0x | v+ | camera-yaw text base (root-flip inversion fix) |
| 16:2x | v+ | snapshot park+2-pass push-out migrated |
| 16:4x | v+ | AnyControlled vanilla suppression + multi-root weld + 0.6 m anchor reject |
| 17:2x | v+ | docs completeness: BUILD_AND_DEPLOY, TELEMETRY_DICTIONARY, LIFECYCLE, DEAD_CODE, RVA fix, archive/ |

- 62eaadfbd4ee74c53b8174b6f5c2d8c9 — mid-line love un-pin flip (appended>=3 proves love prefix, base excluded) + [loveflag] am/love one-shot diag
- 3905ceeddb06809f0e99f809be0654de — GOOD v3.1: love detection via CharacterInfoManager.Hate + Monotonic-bypass flip + pin-cap/ek divergence fixes; truncation fully fixed (user verified 2026-12-30)
- route2/love config toggles shipped in mod (forceRoute2/forceLove); see lunar work/route2_audit.md §C addendum
- route2/love config toggles shipped in mod (forceRoute2/forceLove); see lunar work/route2_audit.md C-addendum

## 2026-12-30 (perf) — sync-hook carrier de-churned; MD5 89a0c755…
- 12:44 log audit: 19,468 GetTypesFromAssembly ReflectionTypeLoadException
  scans + 6,698 field-miss warnings + per-tick attach/snap log lines — the
  sync prefix ran unthrottled reflection + Poll() every frame (P6 era).
- Fix: ResolveFieldOrProp caches per (type,name) incl. not-found sentinel;
  prefix no longer duplicates the binder's 300 ms Poll; attach log once per
  instance; InitializeAndSnap gated on !_snapped. Pump stays per-frame
  (follow carrier, cheap). Locked VR mechanisms untouched.

## 2026-12-30 (vr weld) — triad + CLAMP WELD re-ported; MD5 1a80b203…
- Post-lock refactor had dropped AlignFacing/NeutralizeInnerRot/ApplyMoves/
  _tmpMoveIds and the Validate last-writer postfix; raw foreach move loops
  froze TMP rotation → split authorities → weld read as broken.
- Ported verbatim from snapshot_94_opt: triad methods, TMP-ness cache,
  ReapplyPose, ValidatePostfix + patch site. Perf fixes from e779dc6 kept.

## 2026-12-30 (vr) — DialogHeadFollow restored verbatim from a66a275; MD5 ec766463…
- Post-lock drift had stripped hysteresis fields, MinCamClear clamp, guarded
  front-park and the triad from work/i18nmod. a66a275 (hooks repo, the
  12:43AM VR-verified base) recovered from hooks history and restored whole.
- Plugin.cs perf fixes (e779dc6) + Validate last-writer hook kept on top.

## 2026-12-30 (vr candidate) — FOV fixed/follow model; MD5 8a6fe9c7…
- Owner spec: box FIXED in 3D space inside the view cone (<=35 deg), re-follow
  (hard re-snap) once it leaves; per-tick pin returned on the follow path.
- Clamp lateral sign = live lateral only (committed-side fallback removed:
  log-proven stale-side fling, 37 opposed pairs p90 13x, median 1.85x).
- vr_gate gains --candidate mode (lock-identity deferred until re-lock).

## 2026-12-30 (vr candidate2) — fixed = pure hold; MD5 8acd29e9…
- 13:59 log: parked box shoved 1.17 m median (max 1.61) by walking NPC while
  camera still; 36 big-step pairs vs 2 small, 14 direction flips (judder);
  vertical rect-cam max 1.41 m. Dodge stack was acting on the parked box.
- Fix: probe/push/park/clamp/latch are FOLLOW-MODE ONLY; in the view cone the
  box holds its world pose untouched. Follow path = 5625e66a/e9095bcb spec.
- Telemetry: follow line now logs fov=/park=/clamp= (1 Hz) to prove mode+layer.

## 2026-12-30 (vr candidate3) — parked contract complete; MD5 85b25e99…
- Parked (in 35 cone): XZ latch + height-lock to view (crouch/stand ride);
  keep-away hysteresis (enter 0.60 / exit 0.60+0.15 band, live release);
  NPC one-shot latched yield (0.25 margin bubble, 0.30/step, 0.6 cap);
  recede guard: >1.5 m from park anchor releases latch -> re-follow to 0.9
  -> re-latch inside 1.35 (band hysteresis on both edges).
- Telemetry: follow line logs fov/park/clamp/push/keep.

## 2026-12-30 (vr candidate4) — 15:14 log remediation; MD5 763846b7…
- Log said: push=0 (girl passed BEHIND parked box = occlusion, not contact),
  dist p10 0.36 (keep-away nudge too weak), 7 flips + fov flicker (35 deg
  cone boundary chatter).
- Fixes: cone hysteresis 35/42 deg; keep-away drifts the latched anchor
  (capped 0.6 total) instead of nudging target; character occlusion dodge
  (Animator scan, segment-distance overlap + 0.25 margin, damped lateral
  offset, both modes); occ= telemetry flag.

## 2026-12-30 (vr candidate5) — smooth follow + scan diagnostics; MD5 6e223f69…
- 15:32 log: fov=0 all 139 (lateral push parks box >35 deg off-axis -> never
  parks), blocked=1 134/139, occ=0 all (scan saw no character colliders).
- Smooth follow: continuous _anchorFwd Slerp (deadzone removed -> move-move-move
  steps gone); dialogFollowK 6 -> 3 (longer softer take, owner ask).
- Diagnostics on 1 Hz follow line: hit= (probe collider name), chars= (occlusion
  scan character count incl. CharacterController), occm= (desired offset mag),
  ph= (parked bubble hit count) — next log proves what scans see.

## 2026-12-30 (vr candidate6) — exact dodge restored; MD5 f9c16644…
- Historical note decoded: correctness came from unthrottled per-tick probe
  (bed crutch) + single-writer ApplyMoves; the approximate layers (throttle,
  boundary gate, lateral bias, commit hysteresis) traded exactness for
  forgiveness and regressed clipping once the crutch was whitelisted out.
- Restored 94d3923 dodge verbatim for follow mode: per-tick SphereCast,
  unconditional front-park, 2-pass radial push (Radius+0.05), live-sign
  nose-bubble clamp. Smoothness delegated to FollowK=3 lerp (exact target +
  damped application = correct AND smooth). Parked mode untouched.
- Gate expectations updated deliberately: _commitDir/_lastBlocked tokens out,
  radial-push marker in.

## 2026-12-30 (vr candidate7) — real collision diffs from 3-way era diff; MD5 $MD
- 3-way diff (94d3923 / a66a275 / current) found the real differences, not the
  old notes' bed/triad story: (1) push-out exclusion widened in 94d3923 to the
  WHOLE rig root; a66a275+ narrowed to cam children -> rig-mounted colliders
  phantom-push the box. (2) STRUCTURAL: endorsement eras had no park mode, so
  avoidance always ran; current park mode gated the dodge behind !fovHold ->
  avoidance off exactly when the box is visible. (3) clamp addition (kept).
- Fix: wide rig-root exclusion restored in push-out; parked mode now runs a
  camera->box blocker probe and flanks around it (capped 0.6, holds the flank).

## 2026-12-30 (vr candidate8) — identity-driven speaker clearance; MD5 $MD
- cand7 log verdict: hit=Bed 4Stand, chars=0 ALL RUN, ph=1 — the physics scans
  NEVER see the girl (collider not probe-visible / filter miss). Physics-only
  avoidance can never protect her; this is the remaining "collision" gap.
- New ground truth: the conversation controller owns the speaker Transform
  (SyncToCharacterWorldXR syncs TO a character). CacheSpeakerTransform caches
  its first Transform field/prop once; SpeakerT exposed to the follower.
- Clearance rule (both modes, damped): speaker head (pos+1.35) within 0.4-5m
  forward -> box silhouette must clear hers by box-half+her-half+margin on the
  same side beyond her. Telemetry spk= adds speaker distance per tick.

## 2026-12-30 (vr candidate9) — dodge unconditional, mode-aware; MD5 $MD
- Why old eras avoided her reliably: unfiltered push path + dodge never
  mode-gated. chars=0 was my occlusion scan's Animator/CC filter missing her
  hierarchy, NOT a colliderless girl; the raw probe path never had that filter.
- Now: dodge runs in BOTH poses. Follow: base=follow anchor, dir=anchor fwd.
  Parked: base=latched park target, dir=cam->box, cast len Distance+0.6.
  Front-park/nose-bubble clamp use probeDir. Redundant parked flank probe
  removed (subsumed). Occlusion+identity clearance stays top-level both modes.

## 2026-12-30 (vr candidate10) — trigger colliders now probe-visible; MD5 $MD
- chars=0 + hit=bed-only across every new build fits a trigger-collider girl:
  default physics queries SKIP triggers, so SphereCast/OverlapSphere never saw
  her no matter the filters. All four probe calls now pass
  QueryTriggerInteraction.Collide (follow cast, push sphere, parked NPC
  sphere, occlusion scan). Strictly increases sight; nothing removed.

## 2026-12-30 (vr candidate11) — characters as one unit; MD5 $MD
- cand10 log: hit=Head/Chest/UpperArm_L/Hand_L, deltas to 1.79 m — the
  unconditional dodge reacted PER LIMB: every arm swing flipped the push,
  front-park aimed at head hits => "box has a mind of its own".
- Now: character roots (GetComponentInChildren<Animator>) aggregate part
  colliders to ONE center; yield = one-shot lateral drift (0.02/tick, 0.8 cap,
  encounter-latched, glides home 2 s after clear). Push loop skips character
  roots (they are yield-latched, not per-limb pushed). Props/walls keep exact
  front-park + radial push. Parked NPC yield untouched.

## 2026-12-30 (vr candidate12) — dodge directions latched per encounter; MD5 $MD
- User report: box movement inverted. Log proof: cam/box correlation -1.0 at
  fov=1 push=0 occ=1 — the PARKED box re-derived its clearance/yield lateral
  from live camera geometry EVERY tick, so moving slid it opposite to you.
- Now all three avoidance vectors latch their world direction at encounter
  start (_charDirWorld, _occLatDir/_occLat, _parkDirWorld), hold it while the
  encounter lasts, release on clear (2 s char / 1.5 s occlusion / park
  re-entry). Box dodges once per encounter and holds; no continuous counter-
  sliding against camera motion.

## 2026-12-30 (vr candidate13) — clearance dodges OPPOSITE side, capped; MD5 $MD
- Owner: box "insistent on staying to the left of my FOV". Log: occ=1 40/42,
  occm to 1.63 m. Identity clearance dodged SAME SIDE BEYOND her — she frames
  left, box pinned far left; cand12's per-encounter latch then held it forever
  (desired never fell to zero).
- Now: opposite side (minimum displacement clearing her silhouette), clearance
  capped at 0.8 m, and signed lat= telemetry (lateral offset m, +right) so the
  bias is readable straight from the log next run.

## 2026-12-30 (vr candidate14) — Il2CppInterop enumerator cast fix; MD5 $MD
- 17:15 run had ZERO follow lines: InvalidCastException every LateUpdate at
  NeutralizeInnerRot — foreach (Transform ch in own) yields boxed
  Il2CppSystem.Object under interop, uncastable to UnityEngine.Transform.
  Follower dead every frame; the 7,172 GetTypesFromAssembly warnings were the
  exception-retry side effect. Replaced with index loop over own.childCount /
  GetChild(i) (returns Transform directly). Gate pins own.childCount.

## 2026-12-30 (vr candidate15) — _selfDriving blocks vanilla hijack; MD5 $MD
- 17:44 run: attach path set ConvController (ctrl= in log) -> TryVanillaPlacement
  returned true EVERY frame -> vanilla SyncToCharacterWorldXR placed the box,
  our stack never ran (zero follow lines), 7916 interop type-scan warnings from
  per-frame vanilla invoke. "Completely different" = vanilla placement.
- Attach-path race explains era variance: prefix attach leaves ConvController
  null (our stack ran); binder attach sets it (vanilla hijack). Now: once the
  follower snaps (_selfDriving), vanilla is fallback-only (pre-snap). Gate pins
  _selfDriving.

## 2026-12-30 (RESTORE) — VR implementation reset to locked baseline; MD5 $MD
- Owner directive after candidate-15 regressions: restore the e9095bcb-era VR
  implementation verbatim, not surgical. Source of truth = archive/
  snapshot_lock_ec766463/ (DHF 013a9624, Plugin 2a752b61) which carries the
  directional safety step (Safety = Radius+0.25 wide; latW>0.7 ? Radius+0.10
  tight) exactly as the e9095bcb deploy note describes, plus weld triad and
  TL route/identity mechanisms.
- 5c563a3 mirror (same commit message, different hash) LACKS the Safety code —
  rejected as restore source; archives win over mirrors (mirror lag history).
- Gate re-pointed to locked baseline tokens (Safety, directional step, triad,
  loop count 2, ValidatePostfix, _mfCache/_mfMiss, _forceRoute2, TryLazyIdentity).
- Rebuilt dll md5 $MD (source byte-identical to lock snapshot; toolchain delta
  vs original ec766463 dll).

## 2026-12-30 (restore+hardening) — enumerator fix on locked baseline; MD5 $MD
- Sole deviation from snapshot_lock_ec766463 source: NeutralizeInnerRot
  foreach-over-Transform -> GetChild index loop. Behavior-identical; the foreach
  is the Il2CppInterop crash site (17:15 InvalidCastException); index loop
  verified in vivo 17:44 (zero throws). Everything else byte-identical to lock.
