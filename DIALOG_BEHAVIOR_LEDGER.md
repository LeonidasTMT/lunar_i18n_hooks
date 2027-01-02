# Dialog Head-Follow — Variables & Behaviour Ledger

Single source of truth for every knob, writer and rule in the VR dialog follower,
what it changed, and what to touch next time. Cross-ref: `CHANGELOG.md` (timeline),
`README.md` §3b (architecture), `vr_dialog_patch_dump/` (game + patch source).

## 1. Placement variables (snapshot-migrated known-good)

| Var | Value | Where | Notes / observed behaviour |
|---|---|---|---|
| `Distance` | 0.9 m | `DialogHeadFollow.cs:16`, cfg `dialogDistance` | Metres in front of camera along anchor. Perceived ~0.95 m incl. panel pivot + HeightBias. |
| `HeightBias` | 0.05 m | `:17`, cfg `dialogHeightBias` | Lift above eye line; also the cast origin lift. |
| `FollowK` | 6 /s | `:18`, cfg `dialogFollowK` | Exponential damping `k=1-exp(-K*dt)`. Higher = stiffer. |
| `ConeDeg` | 35 (cfg default 20) | `:19`, cfg `dialogConeDeg` | Lazy cone: anchor Slerps ONLY past this half-angle (snapshot behaviour). Below = deadband. |
| `PitchBlend` | 0.15 | `:20`, cfg `dialogPitchBlend` | 0 = yaw-only billboard, 1 = full look-at. Rotation = Slerp(flat, full, this). |
| `Radius` | 0.22 m | EvalCollision | SphereCast/Overlap probe radius. |
| park margin | `Radius+0.02` | EvalCollision | Park depth at cast hit surface. |
| push-out margin | `Radius+0.10`, 2 passes | EvalCollision; code DHF:1016 `magnitude + 0.22f + 0.1f`, DLL:4577 | Snapshot iterative push-out from collider centres (never embeds). NOTE 2026-12-31 RE review: this row previously said Radius+0.05 - stale doc, code and DLL both carry +0.10 (matches §8 anti-clip). |
| collision gate | 100 ms or >15° anchor swing | PumpFromGameUpdate | One eval per gate; offset rides moving base between evals (10 Hz ceiling). |

## 2. Execution architecture

| Mechanism | Current | Introduced | Why |
|---|---|---|---|
| Sole driver | `PumpFromGameUpdate()` in `EncrypterCore.Update` postfix, BEFORE 60-tick scan throttle | 14:10 | Game-owned carrier; one cam read / one collision / one pose per frame. |
| Freecam | `TestFreeCamTick()` BEFORE pump | review P2-b | Pump must consume post-look camera (was 1-frame lag). |
| Watchdog | `InvokeRepeating` 1 Hz, fires only if `_lastPumpMs` >250 ms stale | 14:10 | Recovery only; cannot double-advance filter (dt floor). |
| LateUpdate | DELETED | 14:10 | Injected Unity message pumps unreliable in IL2CPP trampoline. |
| Consumers | `ApplyCentralPose` gated `_snapped && activeInHierarchy`; re-snap on reactivation | review P2-c | Hidden popups never driven; re-shown popups re-snap. |
| Weld | every `Canvas - Conv*` child of ALL cached UI parents (one per `LilyAsset(Clone)` instance chain) posed to `_sharedPos/_sharedRot`; cache 2 s refresh; `[weld] uiCaches=N` | 14:47, multi-root 16:4x | Per-instance UI roots; single-cache weld missed sibling clones (hallway-parked text). |
| Vanilla suppression | `DialogXrPrefix` returns true ONLY when `!IsXrActive() && !AnyControlled()`; once a follower attaches, predefined character-anchor / `screenOffsetX` / `flatBaseWidth` placement is disregarded entirely | 16:4x | Was leaking the developer-intended left/right + character-head poses on flat display (box embedded in character, 16:40). |

## 3. Facing rules (the mirror war — locked)

| Rule | Current | Evidence that pinned it |
|---|---|---|
| Text base rotation | `LookRotation(yaw toward camera)` — root-convention-INDEPENDENT | 15:48–15:50 inversion appeared only after root flipped to view-plane facing while latch rode `alignTo.rotation`. |
| Latch | `det>0 ⇒ *Y180` constant (content authored local −Z) | Plain-root branch mirrored in every 14:38–40 shot; det<0 cancels (negative scale impossible per review: ForceWorldCanvas rescale strictly positive). |
| Deadband | 5° world-angle threshold, 1 Hz recheck + on snap | Prevents per-frame write flood. |
| Text rotation replay in `_moves` | REMOVED (position-only) | Stale `Item3` replay fought AlignFacing at 1 Hz → oscillation/flicker (`[facetext]` localRot 0,180↔0,0,0). |
| Box rotation | view-plane: Slerp(LookRotation(anchorYaw), LookRotation(cam.forward), PitchBlend) | Snapshot known-good; stable height, no sink. |

## 4. Capture scope (who may be dragged by offsets)

| Filter | Rule | Why |
|---|---|---|
| Descendants of own | skip (parenting welds) | Double-transform otherwise. |
| Foreign canvas (`GetComponentInParent<Canvas>()` differs) | skip | Cross-instance dragging = floating/mirrored text. |
| Descendants of welded Conv root | skip | Sideways/head-clip offset replay under rotated rect (14:40:57). |
| Scene props (no Canvas ancestor) | skip | Bed rode the box (10:14). |
| `RefreshMoves` | early-return under RigidRoot | Prevents `_moves` re-growth (~519 entries/follower flood in old build). |

## 5. Version ledger (behaviour-defining commits)

| Time (12-28) | md5 tail | Change | Behaviour delta |
|---|---|---|---|
| 13:07 | — | Validate PREFIX→POSTFIX | Visibility restored; rect pinned again |
| 13:15 | — | Billboard faces TOWARD viewer | Mirror back-face first fix |
| 13:22 | — | 8 ms authorship window | Freeze (pump-cycle stall) fixed |
| 14:10 | — | Centralised pump + cam validation | Single trajectory; 3× fewer ops |
| 14:33 | — | 3D anchor + sides/vert dodge | Vertical FOV; lateral avoidance |
| 14:47 | — | Canvas-scoped `_moves` | No foreign drag |
| ~14:5x | — | Weld ALL Conv roots | Halves never separate |
| fba2f2 | — | Review P1/P2 (predicate product, rot seed, gates, freecam order) | Transient misface cells closed |
| bbbfb3 | — | Snapshot placement + constant latch | Stable height; flicker killed |
| dca536 | — | Camera-yaw text base | Root-flip inversion regression fixed |
| (this) | see MD5SUMS | Snapshot push-out migrated | Park+2-pass push-out replaces candidate list |

## 6. Next-time decision table

| Symptom | Touch |
|---|---|
| Box at character / predefined left-right | `AnyControlled()` suppression gate in `DialogXrPrefix` |
| Halves in different rooms | `[weld] uiCaches` count vs instance count; `_uiCaches` refresh |
| Text mirrored | §3 base/latch (yaw base + Y180 rule) |
| Text rolled 180° | `_moves` rotation replay re-entry, or root local roll |
| Box under/behind props | push-out margins / pass count; park depth |
| Dialog off-screen when looking down | PitchBlend ↑ or blend pitch into anchor (2-line) |
| Lag on turns | `FollowK` ↑ or ConeDeg ↓ (cfg) |
| Halves far apart | Weld prefix list / `_uiCache` refresh |
| Perf drop | `[telemetry]` writes rate; `_moves` size; scan cooldowns |
| Flicker on dialogue advance | Validate postfix order; freecam-before-pump order |
| Wrong camera on headset | `ResolveCentralCam` order (stereo→xr→world→main) + `[camcheck]` |

Telemetry lines: `[camcheck]` 1 Hz, `[weld]` on cache refresh, `[facetext]` proof window,
`[dialog] follow` per pose change. All gated by `dialogDebug`.
## 7. v3.2.0 baseline — owner-best verdict (walk 2026-12-30)

Verdict quote: "really is the best version that we have had throughout the
entire testing, it welds correctly, it does not clip, it has proper FOV both
horizontal and vertical"; single ask: never land directly in front of the NPC.

Rows verified against the decompiled original (not prose):

| Mechanism | Value / rule | Evidence |
|---|---|---|
| Commit hysteresis | keep `_commitDir` while `Dot(new, _commitDir) > 0.25`; zero on clear | decompiled: `_commitDir = (sqrMag > 1e-6 && Dot(...) > 0.25f) ? _commitDir : new` |
| Dodge step multiplier | ×0.32 on the committed/decided direction | same expression tail `* 0.32f` |
| Vertical weighting | ×0.35 present in source | constant scan |
| Hits scoping | dodge hits limited to the active Conv | ff579fb fix, present in 3.2.0 |
| Absent in 3.2.0 | MinCamClear clamp · 0.32/0.47 directional split · character-unit avoidance · FOV hold-in-cone | token/constant scan: MinCamClear 0 hits, 0.47 0 hits |

Provenance: true original dll pinned (`vr_dialog_patch_dump/archive/
LunarI18n_30f11853_original.dll`); decompiled-source reconstruction pinned
(`archive/snapshot_recon_320_bd1a0551/`, md5 `bd1a0551…`, equivalence-audited:
106/106 method signatures, identical float-constant multiset, mechanism-token
counts match; NOT byte-identical — impossible across compilers). The
front-avoidance version builds on the reconstruction.

## 8. Why 3.3–3.5 lost body push-out (guarded front-park, IL-verified)

The colliders were never un-seen. What was lost is the UNCONDITIONAL push-out
response (IL diff 3.2.0 `single.cs:4086-4094` vs 3.3.0 `vr330dec.cs:4123-4146`):

- **3.2.0:** every SphereCast hit sets the park point unconditionally
  (`val5 = hit.point - _anchorFwd * 0.24f`), then the 2-pass OverlapSphere
  push-out always runs → box stays out of bodies.
- **3.3.0 (a66a275, MinCamClear):** the park point is gated by two minima —
  `Distance(park, current) >= 0.6f` AND `magnitude >= bounds.extents + 0.22 + 0.1`.
  When the box is inside/near a body the gates fail, `val5` never updates, the
  push-out is skipped → embedding. The guard added to stop nose-bubble clipping
  disabled body push-out.
- **3.4 / 3.5:** inherit the same guarded code (3.5 base = a66a275 restore),
  so the loss persisted across both.
- Underlying factor: the girl's collider is a TRIGGER; default physics queries
  ignore triggers (chars=0; fixed only in candidate10 via
  QueryTriggerInteraction.Collide). 3.2.0's unconditional radial push masked
  the partial probe visibility; the guarded variants unmasked it.
- Corroboration: candidate6 later restored "exact 94d3923 dodge (per-tick
  probe, unconditional front-park, radial push)" — independent confirmation
  that the guarded park was the regression.
- Rule for future versions: keep push-out UNCONDITIONAL; add front-avoidance as
  a bias on top, never as a gate on the push-out.

## 9. Tight side-hug placement (3.7.1-3.8.x iteration, 2026-12-30)

Owner constraint chain: box must keep distance from BOTH camera and NPC;
when sandwiched between them it moves to the side; side-hug must be TIGHT
(right next to her); the lateral margin applies ONLY in her front/reverse
facing cones; side choice deterministic (no springing, no left/right bias).

Mechanism as built (3.8.2):
- Target anchored to the game's own `ConversationUIRectXController.characterAnchor`
  (public Transform property) + `TightShift` (0.22) laterally, not on the
  camera-forward line. Fallback to camera-forward placement when unresolved.
- Margin loop steps further aside only while the target stays inside the
  front/reverse cone (`FrontConeDeg` 60 around her facing axis); side sector
  stays tight. Camera-min-distance loop preserved (`CamMinDist` 0.45).
- Side = toward camera, COMMITTED with deadband (`toward * committed < -0.15`
  to flip) so it never springs frame-to-frame; exact behaviour symmetric, no
  inherent left/right preference; reset per attach.
- Sandwich detection probe MUST be trigger-aware
  (`QueryTriggerInteraction.Collide`): the girl's collider is a trigger and
  default queries ignore it (ledger S8 blindness). Non-trigger probes make
  the escape never fire in the exact case it exists for.
- Escape/hug shifts val5 BEFORE the unconditional 2-pass push-out; push-out
  always runs on the shifted point (S8 rule: bias on top, never a gate).

Pitfalls hit (all fixed, all recorded):
1. 3.8.0 searched the rect's ANCESTOR CHAIN for the controller - the component
   does not live in that chain; silent null -> fallback -> "behavior unchanged".
   Fix 3.8.1: DialogXrPrefix passes its own `__instance` controller to attach.
2. 3.8.1 still anchor=NULL: DialogHeadFollow's internal `carrier=late` path
   (DHF lines ~1263/1369) re-attaches every poll through the 1-ARG overload
   and clobbered CharAnchor back to null. Fix 3.8.2: 1-arg attach preserves an
   existing anchor (`follower.CharAnchor ?? ResolveCharAnchor(rect)`).
   RULE: any per-poll re-attach path must never clear resolved references.
3. Repair-script path split (bash /tmp vs C:/tmp) made 3.7.1 ship without its
   own code. RULE: one repair.sh path, cp to the exec path, verify md5 of the
   built dll changes between iterations.

4. PORT DISCIPLINE (love/hate, 3 rounds): a feature port is the FEATURE-SCOPED
   DELTA from the decompiled pair PLUS its full dependency closure (identity
   capture -> evidence store -> reader -> selection), applied to the base and
   proven by decompile round-trip BEFORE any in-game test. Re-implementing a
   feature from understanding of a decompile is not a port: it loses incidental
   compiled semantics (interop call shapes, capture ordering) and fails in-game.
   Whole-file verbatim copy is a shipping stopgap under owner directive, never
   the method, and must never stand in for the delta in reasoning or docs.
5. GAME-SIDE FACTS COME FROM THE DUMP (characterAnchor, 3.8.0): any question
   about the game's object graph or type shapes is answered by reading
   vr_dialog_patch_dump/game_surface_3.2.0/ (or ilspycmd the dll fresh) BEFORE
   designing. "Topology unknown" is never acceptable while the decompile sits
   in-repo; designing from assumption cost two dead iterations.

Verification hooks: attach log prints `anchor=<name>|NULL`; ReadCharAnchor
logs a `charAnchor probe ctrl=... prop=y/n field=y/n val=...` line per attach.

## Weld triad + isolation + anti-clip (locked 2026-12-28 ~23:5x, base 94d3923)

Do not re-troubleshoot; these are the locked mechanisms (verbatim from the 913e300-era known-good):

1. **Unified rotation authority** — `AlignFacing(tt, own, cam)`: yaw-only `LookRotation(ProjectOnPlane(toCam,up),up)`; `ScaleDetSign` product of localScale determinants up to `own`; `det > 0` ⇒ `* Y180` (content authored on −Z; negative chain mirrors once and cancels). Non-TMP visuals keep frozen `own.rotation * Item3`. Applied in `ApplyMoves` for snap, per-frame and `ReapplyPose`.
2. **NeutralizeInnerRot** — inner `Conv*`/`Popup*` children get `localRotation = identity` (positions survive) before the root drive; kills the bed-lying **parallelogram** (vanilla-baked inner tilt composites on top otherwise).
3. **Clamp weld** — `Validate` postfix (`ValidatePostfix`, cached `conversationRect` MemberInfo + follower dict — no per-call reflection) calls `ReapplyPose()` = `ApplyMoves` as last writer of the frame.
4. **Bed isolation** — `IsDialogVisual` whitelist: first `Canvas` ancestor must contain "Conv"; room/bed/HUD stay static in BOTH capture paths.
5. **Anti-clip** — push-out skips only direct camera children (rig-parented NPCs push); re-probe every tick while `_lastBlocked`; margin Radius+0.10; probes 10 Hz + motion-gated otherwise; `[probe]` 1 Hz trace logs blocked/hit-name/adj.
6. **Perf** — vanilla reflective invoke 5 Hz; LogHierarchy 1 Hz/5 cm; these are the two costs the bed build paid per-frame.

Revert reference: `archive/snapshot_94_opt/` holds the exact sources; `next_candidate/MD5SUMS.txt` the DLL hash.

## Anti-reversion rule (learned the hard way 2026-12-28)

The triad was ALWAYS in the repo; we lost it because compaction summaries preserved the *prose* of fixes ("unified authority", "det flip") but not the *code*, and every session re-implemented from prose — each rewrite drifts (yaw vs full, det>0 vs det<0, frozen vs live probe). Rules:
1. Port weld math VERBATIM from `archive/snapshot_94_opt/` (or the 913-era commits), never from prose.
2. When a symptom returns, DIFF the live source against the pinned good source first; do not add parameters (Hz/margins/gates) before checking structure.
3. Physical symptom → physical cause map: parallelogram/roll = inner local rotations or look-axis authority; clip = probe exclusion/freeze; desync = two writers; lag = per-frame reflection/hierarchy walks.

## Why THIS build worked when earlier audits didn't (verdict)

Not luck alone — it was the first build where ALL THREE layers were simultaneously verbatim:
- **Structure**: 94d3923 base kept per-frame rigid writes + unthrottled probes (the later central-pose/shared-pose architecture required carrier rewiring; ports into it kept approximating).
- **Rotation**: 913-era AlignFacing/ScaleDetSign/NeutralizeInnerRot copied byte-exact; its `det>0` Y180 default transferred because this game's canvas hierarchy (Canvas - Conv / Conv* / Popup* names, −Z authored content, positive scale chain) is identical to the 913-era runtime.
- **Isolation/clip**: whitelist + rig-NPC push + latched re-probe matched the physical failure modes instead of parameter guesses.

Earlier audits failed because they compared DOCS/telemetry, not bytes: the working DLLs were never archived beside their sources (mirror lag), so each round re-derived one layer verbatim and left the others approximated. The bed's brute-force probe had masked approximations until whitelisting exposed them. Luck contributed only the name/hierarchy alignments above; the completeness did not.

## 10. RE review findings + occlusion-test plan (2026-12-31, read-only review)

Full report: `vr_dialog_patch_dump/REVIEW_sidehug_occlusion_2026-12-31.md`.

- **Trigger-blindness status (C5):** the candidate10 `QueryTriggerInteraction.Collide`
  fix (commit 0bcbf71) was dropped by the 3.7.0 verbatim-baseline restore and never
  re-applied. Shipping v3.8.2 (ad080357) has ZERO Collide args at all three physics
  sites (scan DHF:632, SphereCast DHF:988, push-out DHF:997) and never sets
  Physics.queriesHitTriggers - verified in the DEPLOYED dll decompile, not just mirror.
  This equals 3.2.0-original behaviour: trigger-blind probes MASKED by the
  unconditional radial push (§8). §9's "MUST be trigger-aware" line therefore
  contradicts the shipping binary; the contradiction is recorded here, the
  amendment/decision is the OWNER's (re-apply Collide = behaviour change to the
  verified baseline, needs its own VR-verified candidate; or amend §9 to
  "trigger-aware probes required for any NEW mechanism; push-out stays
  3.2.0-equivalent unless owner approves").
- **vr_gate.py gap:** no Collide token guard exists, so the gate could not catch the
  restore dropping it. Adding one now would FAIL the verified-shipping baseline, so
  it waits for the owner decision above.
- **§1 stale margin fixed** (Radius+0.05 -> Radius+0.10, doc-only).
- **C6 occlusion test ADOPTED AS PLAN (pending owner go-ahead, no code yet):**
  analytical ray-vs-rect (local-space containment: rotation/scale/negative-scale
  safe; gate on canvas renderMode == WorldSpace - owner's own dossier log already
  prints renderMode=WorldSpace); 5-9 whole-body sample points -> occlusion score;
  committed side with deadband in a THIRD committed state (separate from
  _escapeSide/_commitDir, one writer per quantity); hooked after SideHug (DHF:993)
  and before the unconditional push-out (DHF:995), inside the existing 100 ms gate;
  push-out always last and never gated (§8); global queriesHitTriggers NOT
  recommended (mutates game-wide state; per-call Collide is the surgical pattern if
  ever needed).
- Owner open questions answered from evidence: canvas renderMode = WorldSpace
  (dossier log line); 3.8.x line remains VR-unverified (lock is f2e0f7f9/v3.7.0);
  xrIncludeTriggerColliders default unknowable from wrapper dump (runtime probe
  candidate).
- **Archaeology of the Collide drop (2026-12-31, complete):** no Collide-specific
  justification exists anywhere in either repo. The drop was collateral of the
  ERA-LEVEL rejection: candidate10 (0bcbf71, "strictly increases sight; nothing
  removed") lived in the candidate 10-15 lineage whose binaries (3.5/3.6-era)
  took your FAIL walk verdict; candidates 11-15 then patched that era's feel
  (per-limb dodge flips, left-pinning, inverted feel, interop kill, hijack
  regression). The verbatim restore (519c9ef! / 7177bce / 8efb86e, owner
  directive "stop straying from working impl") replaced the DHF wholesale with
  the 3.2.0 decompile, and Collide left with the era. NOTE: the era is not
  innocent of Collide - the candidate11 row records cand10 logs (WITH Collide)
  showing the unconditional dodge reacting PER LIMB (hits Head/Chest/UpperArm_L/
  Hand_L, deltas to 1.79 m, "every arm swing flipped the push"). There is NO
  evidence Collide alone is bad under 3.2.0's radial unconditional push model -
  only that Collide + that era's dodge model felt wrong. Re-applying Collide is
  therefore an unverified feel change to the verified baseline, not a restore.

### 10.1 Game-code check + hitbox-extension assessment (owner ask, 2026-12-31)

Game-code facts (acsharp managed decompile + Lunar_VR_Work/dump_full/dump.cs
il2cpp metadata, 713k lines):
- ZERO managed code sets `isTrigger` or adds colliders anywhere in acsharp
  (0 grep hits for `isTrigger =`, 0 for AddComponent<*Collider>). The girl's
  trigger flag and all collider setup are native/prefab-side: NOT verifiable
  from any decompile (consistent with review C2). Runtime evidence remains the
  only proof of trigger status (§8 chars=0 logs) plus the game's own
  xrIncludeTriggerColliders policy knob as corroboration.
- The penetration resolver (HasBlockingOverlapAt / TryFindEscapeDistance /
  ResolveXrPenetrationPosition / GetConversationHalfExtentsWorld) has ZERO
  external managed callers - defined only inside ConversationUIRectXController,
  called from native (CallerCount(5) internal). Combined with DialogXrPrefix
  suppressing SyncToCharacterWorldXR/ScreenX, the mod-side probes are the ONLY
  collision handling in the VR path. Owner's earlier collision-boundary
  explanation re-confirmed against code, not prose.
- dump.cs metadata carries types/fields/methods and knob TYPES (xrCollisionLayers
  LayerMask etc.) but no runtime VALUES (trigger flags, knob defaults).

Hitbox-extension options for occlusion (owner: "extend the collider hitbox
further until occlusion stops as well"):
- A) Collider on the dialog panel + Collide raycast (headset -> body samples):
  WORKS mechanically but adds a physical object to the world and REQUIRES a
  layer-mask change on the verified SphereCast park (panel would otherwise be
  hit by the park cast and drag the box toward the camera - runaway). New
  collider also enters every other physics surface (game probes, player
  lasers). Broadest blast radius.
- B) Extended mod-side trigger volume on the NPC (head+torso): reuses
  trigger-aware Collide + verified radial push-out, BUT radial push from the
  volume centre ejects a front-zone panel FURTHER FRONT, not sideways - does
  not produce side placement; directional logic still needed.
- C) Analytical ray-vs-rectangle (review C6): the panel's own rect IS the
  hitbox, evaluated analytically against whole-body sample rays; no new
  colliders, no verified probe touched, no game-side side effects; occlusion
  score drives the committed side; push-out stays the physical safety net.
RECOMMENDATION: C. It is the hitbox extension the owner asked for, expressed
without putting a new collider into the world. A remains viable as a separate
VR-tested candidate if the owner prefers collider machinery.

## 11. Collider-driven occlusion avoidance - SHIPPED (3.9.15, 2027-01-01)

Implements the section-10 recommendation-C hitbox extension, collider variant.
The 3.9.14 log proved the anchor-gated occlusion was INERT (blocked=1 hit=Head/
Chest but zero [occ]/charAnchor/SideHug lines: BodyOcclusion early-returns 0 when
CharAnchor==null, so the 3.9.4 lateral sweep never committed -> box stayed
sandwiched camera<->NPC). 3.9.13 had already shown the naive sweep oscillates
(commits a side but not its 0.18*tries offset -> snaps back to the occluded base).

Mechanism (DialogHeadFollow.cs):
- Step hands the centre-SphereCast's collider to SideHug as NpcCollider (the cast
  already found the NPC; no new physics object - section-10 option C, nothing
  added to the world).
- NpcCoverage(panelPos, camPos): samples the collider's world bounds (centre + 6
  face offsets) and runs the SAME analytic ray-vs-rect test as BodyOcclusion;
  returns the fraction of the NPC footprint the panel covers (0 = clear).
- OccScore: CharAnchor body samples when the anchor resolves (3.9.0 path), else
  NpcCoverage; 0 when neither reference exists.
- Persisted offset + hysteresis: the winning lateral offset is committed to
  _pushExtra (not recomputed from base); both-sides bounded sweep
  (extra = _pushExtra + 0.16*tries, <=6 tries, cap 1.0 m); committed-side
  tie-break. The box settles beside the NPC and STAYS.

New constants: step 0.16 m/try, max 6 tries, cap 1.0 m (vs 3.9.4's 0.18*tries,
4 tries, no persistence). Placement stays CAMERA-RELATIVE - the 3.9.13
reference-frame flip is NOT repeated. Gating: with no NPC collider in view the
committed push clears and behaviour is byte-identical to 3.9.4/3.9.14 (worst
case = no-op, cannot regress the verified baseline).

Verdict pending owner VR test: [occ] ref=collider lines fire when covered; box
steps fully to her side and holds (no snap-back); NPC not in view => == 3.9.14.

## 12. Sticky NPC-collider latch — 3.9.16 oscillation fix (2027-01-01)

3.9.15 owner test: the box jittered aside<->center and flip-flopped sides
([occ] side 1/-1 flip, extra 0.16..0.96 jump; _pushExtra cycling
0->0.48->0->0.64). Root cause: the park SphereCast intermittently MISSES the
small Head/Chest collider at the 0.9 m range edge (VR head motion), and 3.9.15
nulled NpcCollider on every miss -> hasOccRef false -> _pushExtra reset -> box
re-centered -> re-push (often the opposite side).

Fix (one line in StepBodyReal): NpcCollider is now a STICKY latch - captured on
the first hit and HELD for the dialog (InitializeAndSnap still resets it per
attach). The stable NpcCoverage (samples the latched collider's bounds; does not
depend on the flaky per-frame cast) now drives the avoidance, so the box settles
beside the NPC once and stays. A destroyed collider yields 0 via the Unity
null-checks in OccScore/NpcCoverage. No placement / reference-frame / constant
change vs 3.9.15 - latch semantics only.

## 13. Geometric hug - 3.9.17 minimum-distance side-hug (2027-01-01)

Owner spec after 3.9.16: the side-hug must use the MINIMUM distance from the
NPC (0.22 gap from the panel inner PLANE EDGE, not centre), keep the WHOLE npc
visible (face/body/hands/legs), and be dead-stable - no too-close judder, no
left-right bounce. The "large distance" complaint traced to the 3.9.15/3.9.16
sweep demanding OccScore==0 (zero coverage of all 7 collider-BOUND sample
points) - a conservative proxy that over-reached to ~1.2 m lateral even when
the NPC was clearly visible much nearer.

Fix: replace the sweep stop-test with a geometric hug. Project the NPC collider
AABB extent (npcReach) and the panel rect 4 corners (nearEdge) onto the camera
side axis; commit the smallest extra putting the panel inner edge HugGap (0.22)
past the NPC near silhouette. Sticky committed side (no left-right flip) + 0.02
deadband hysteresis (no boundary judder). CharAnchor screen-space sweep preserved
in else branch. 0.22 push-out untouched. New constant HugGap=0.22. [occ] hug
telemetry logs npcRel/npcReach/nearEdge/gap for verification.
## 14. De-gate + charAnchor reliability + world units - 3.9.18 (2027-01-01)

Owner test of 3.9.17 failed at conversation range: the box still parked head-on
and occluded the NPC. Log diagnosis (blocked=0 lines -> dist~0.9, the front park
point) pinpointed two compounding defects plus a latent third.

(1) GATE. The SideHug lateral sidestep was committed only `if (_lastBlocked)` -
the 0.9 m park SphereCast. At 1-3 m the cast cannot reach the NPC, so the
sidestep was computed into _lastAdjPos then discarded and val3 stayed the front
park. This inverts Ledger S8 ("front-avoidance may only ever be a bias on top,
never a gate on it"). Fix: commit _lastAdjPos unconditionally (de-gate); the
0.9 m cast now serves ONLY the very-near push-out, exactly as the owner
specified (occlusion at far AND near, push-out for very-near).

(2) UNITS. The 3.9.17 hug computed nearEdge from rr.rect.width/height (canvas
units, ~250) and mixed them with world-metre npcRel/npcReach/HugGap, so
rawExtra ~+/-250 pinned Clamp(0,1) to extra=1 on 1182/1182 lines - a constant
1.22 m shove, not the intended minimum hug. BodyOcclusion and NpcCoverage
carried the same bug (world lx/ly projections tested against a canvas-unit rect
-> the test never rejects -> OccScore pinned ~1 -> the CharAnchor sweep was
inert). Fix: scale rect.width/height by lossyScale (world metres) in all three.

(3) CHARANCHOR. The binder attaches via the 1-arg overload (ctrl=null) and
assigns ConvController only afterwards, while the sync-prefix 2-arg path bails
on the inactive-rect guard before ReadCharAnchor - so CharAnchor resolved null
all session (zero probe lines). Fix: SideHug resolves CharAnchor from
LastCtrl ?? ConvController, making ReadCharAnchor reachable; the probe line
returns to LogOutput.log so resolution is verifiable.

InitializeAndSnap now resets _lastProbeMs/_lastBlocked so the de-gated val3
reads a freshly computed _lastAdjPos on the first post-attach frame (no snap to
the previous dialog's position). Push-out (0.22 OverlapSphere) and Distance=0.9
retained unchanged as the very-near safety net.
## 15. Controller-chain unblock + vanilla per-line side + true billboard - 3.9.19 (2027-01-02)

Owner test 3.9.18 verdict: "behavior seems quite correct ... a very valid build which can be built
upon". Four refinements requested: (1) per-line L/R side like vanilla (mod was deterministically
right - log: sign=1 x1361 vs sign=-1 x150); (2) box front always faces the player including pitch
("the more right it is the more the box needs to turn on the Y axis ... roll should not be needed
just yaw and pitch"); (3) close-up position back to the 3.9.4-era profile (<=0.5 m no occlusion /
~0.9 m partial / >1 m full - 3.9.18 shoved the box to dist 1.51, out of FOV); (4) box moves along
the vertical plane following the headset look direction.

### Root cause (log-proven): NeutralizeInnerRot interop cast
3.9.18 log: 18,760 "Neutralize" exception lines, 0 charAnchor probes, 0 poll-attached, 3 attach-inst,
38 head-follow-attached (all anchor=NULL). The decompiled enumerator loop in NeutralizeInnerRot
hard-cast enumerator.Current (Il2CppSystem.Object) to Transform -> InvalidCastException on the first
child under Il2CppInterop. That one throw killed: (a) ApplyMoves every frame (call sits after it in
StepBodyReal), (b) InitializeAndSnap's SetPositionAndRotation, (c) EVERY AttachDialogFollower return
(the snap is its last statement) -> callers lost the follower -> ConvController/LastCtrl never set ->
SideHug retry had nothing to probe -> CharAnchor null all session -> permanent camera-relative
fallback. The 3.9.13 CHANGELOG row documented this exact death ("InitializeAndSnap->NeutralizeInnerRot
throw killed its ConvController line"); deferred as unrelated, it was the root blocker. Fix:
childCount/GetChild loop (same semantics - flatten Conv*/Popup child localRotation - no enumerator,
no cast). Defense in depth: try/catch around the AttachDialogFollower snap (DiagErr "attachSnap") so
a snap failure can never cost the caller the follower again.

### Controller resolution chain (SideHug)
vCtrl = LastCtrl ?? ConvController ?? Plugin.LastConvInstance (ConvStartPost registry; log-verified
"controller instance registered"). One controller now feeds BOTH ReadCharAnchor and ReadVanillaSide.

### Vanilla per-line side (new primary placement source)
dump.cs ConversationUIRectXController: screenOffsetX (0x38) = "conv UI screen X - character screen X,
px, negative = LEFT of character"; xrMetersPerScreenPixel (0x68) = px -> world metres. Read every step
via cached FieldInfo; each value change logs [dialog] vanilla-side sx=... mppx=... (that log IS the
per-line-flip proof). When mppx > 0 and |px| > 0.5: vanilla side WINS - sign(px) = side, px*mppx
(clamp 1.5 m) = offset, placed at head + screenRight*offset with screenRight = Cross(up, horizontal
gaze) (camera-derived, NOT the NPC-facing `side`; the px convention is screen-space). FrontCone/
CamMinDist safety steps kept. The hug/sweep block demoted to else-if (skipped when vanilla active):
3.9.18's extra~0.98 existed to clear the ~1.2 m-wide conversation trigger (Collider4ConvUI) completely
and threw the box out of FOV. Fallback (fields unset / px~0) = 3.9.18 hug unchanged. SyncToCharacter-
WorldXR itself untouched (private; TryVanillaPlacement's Public-only reflection never finds it - stays
dormant by design).

### True billboard (rotation)
val17 = LookRotation(boxPos - camPos, Vector3.up) with boxPos = the lerped position (val14): yaw grows
with lateral offset (the further right, the more it turns on Y to face the player), pitch follows the
headset, world-up kills roll. On-axis it reduces to the old orientation; the readable-face convention
(+Z away from camera) is preserved. Old PitchBlend 0.15 blend kept as the degenerate-direction
fallback (toEye/snapEye magnitude <= 1E-04). Same rule in InitializeAndSnap.

### Gaze-follow park (position)
Park uses the FULL camera forward (pitch included): val5/val2 = camPos + gazeFull*Distance +
up*HeightBias. _anchorFwd stays horizontal (side/cone/SphereCast math unchanged). Owner: "the text box
can also move along the vertical plane following the headset camera looking direction".

### Close-range severity ramp (fallback hug only)
CharAnchor == null: ramp = clamp((npcDist - 0.55)/0.45, 0, 1), npcDist = cam -> NpcCollider.bounds.
center; extra *= ramp. Encodes the owner 3.9.4 profile: <=0.55 m the 0.9 m park sits behind the NPC's
depth (no occlusion possible -> no push), ~0.9 m partial, >=1.0 m full push. With CharAnchor resolved
the head seats beside the NPC by construction -> no ramp. [occ] hug log now carries npcDist=/ramp=.

### New constants / unchanged
New: ramp band 0.55->1.0 m; vanilla offset clamp 1.5 m; vanilla px threshold 0.5; billboard degenerate
guard 1E-04. Unchanged: Distance 0.9, HugGap 0.22, TightShift 0.22, StepShift 0.12, FrontConeDeg 60,
CamMinDist 0.45, PitchBlend 0.15 (now fallback-only), push-out 0.22, every frozen gate token.

### Revival note (watch test #53)
ApplyMoves (weld move replay), the snap SetPositionAndRotation and NeutralizeInnerRot's actual
neutralization were ALL dead at runtime under 3.9.18 (killed by the cast throw). 3.9.19 revives them -
designed 3.2.0-era mechanisms, gate-frozen, but never exercised in an owner session. If pose/
animation behavior shifts, the interop fix is the first suspect (reverting it re-introduces the throw).

## 16. One-shot snap regression fix - 3.9.20 (2027-01-02)

Owner verdict on 3.9.19 (test #55): "collision is dead, weld is dead, the text box is anchored directly in front of the players face".

### Root cause (log-proven)
The 3.9.19 session log shows the chain ALIVE (charAnchor read val=Transform -> bound to Chest; 0 InvalidCastException; poll attached=3)
BUT head-follow attached fired 2609x (vs 38 in 3.9.18): DialogXrPrefix re-enters AttachDialogFollower EVERY frame while the rect is
alive, and with the NeutralizeInnerRot throw gone the snap now COMPLETES. The snap never calls SideHug - it hard
SetPositionAndRotation's the CENTER park - so every frame two snaps overwrote the side-hug pose. All 8 follow lines: dist=0.90,
cone=0.0 - including a blocked=1 hit=Hand_L line (push-out fired, then was overwritten). One mechanism, all three symptoms:
box pinned front-center (in front of face), collision dead visually (push-out overwritten a frame later), weld/follow dead
(hard snaps fighting the damped Step). In 3.9.18 the same throw that killed the chain accidentally disabled EVERY snap -
fixing it exposed the latent design flaw (snap was attach-time-only; the binder already gates !component._snapped, but two
unguarded call sites bypassed it).

### Secondary: triad revival correlation
The per-frame triad (NeutralizeInnerRot + ApplyMoves) was dead in EVERY owner-blessed build (3.2.0 "weld correct", 3.9.18
"quite correct" - the same cast threw) and alive only in the rejected 3.9.19; the owner's "weld is dead" correlates with the
triad being alive. Note ApplyMoves is a no-op on the live path anyway (ForceWorldSpace -> RigidRoot=true -> CollectMoves
early-returns -> _moves empty; the rigid weld IS the canvas hierarchy) - only NeutralizeInnerRot's per-frame Conv*/Popup
localRotation freeze was ever actually active.

### Vanilla-side probe miss
"vanilla-side probe fields sx=n mppx=n" (GetField) while characterAnchor bound via PROPERTY (prop=y field=n): IL2CPP interop
surfaces il2cpp fields as properties. The field-only probe missed both vanilla fields -> the per-line side path never armed.

### Fixes (3.9.20)
1. One-shot snap guards: `!follower._snapped` (AttachDialogFollower) + `!comp._snapped` (DialogXrPrefix). The _wasActive
   activation snap (DHF Step) stays unguarded - one-shot per line activation, resets side state per line (by design).
2. Per-frame + snap triad calls back to dormant (commented; method bodies + gate-frozen foreach loops untouched). Triad
   revival deferred to a separate owner-blessed experiment.
3. "snap OK" log marker at the end of InitializeAndSnap (gate log-audit: attach logs bounded by snap count).
4. Attach log deduped (change-triggered; _lastAttachDiag).
5. ReadVanillaSide: Property probe first, Field fallback (probe log sx=prop y/n/field y/n mppx=...).
6. Vanilla min-offset floor: offset clamped [0.25, 1.5] m keeping the game's side sign (a tiny px would park the box AT the
   head; FrontCone cannot catch a lateral offset - always ~90 deg off gaze).

### Kept from 3.9.19
Interop fix (J), controller chain (K/L/M + LastConvInstance), true billboard (H/I), gaze-follow park (F/G), close-range ramp
(E), vanilla-wins structure (C/D - now with floor + property probe).

### What test #56 must show
Box lands beside the NPC and STAYS (SideHug last writer, no per-frame re-snap); "[dialog] snap OK" per attach (few lines per
session); head-follow attached deduped; vanilla-side probe shows prop hits if the game exposes them (per-line [side] vanilla
sign flips); 3.9.18 side-hug feel restored; blocked=1 lines show lateral rectPos (push-out visible); 0 Neutralize exception lines.

## 17. Camera-relative frame restored + hug-logic doctrine - 3.9.21 (2027-01-02)

Owner verdict on 3.9.20 (test #57): "Relative positioning to camera is dead, the very basic dependence".

### Log evidence (3.9.20 session)
- vanilla-side probe HIT: `sx=propy/fieldn mppx=propy/fieldn` (the property probe works - IL2CPP interop surfaces il2cpp fields as properties).
- Vanilla side ARMED: px=+/-200, m/px 0.0015-0.002 -> off +/-0.3-0.4 m, per-line sign flips (112 sx changes, 3 distinct combos). Owner request #1 (per-line L/R side) is live.
- BUT CharAnchor bound (Chest) -> SideHug anchor branch: head = CharAnchor.position -> box seated AT the NPC, offset camera-right; it orbited the NPC as the view rotated. Follow dist 0.89-1.64 = NPC distance, not park. [occ]=0 / blocked=0 (vanilla wins, hug/sweep dormant) - as designed.

### Root cause
The 3.9.19 chain unblock bound CharAnchor for the first time, reviving SideHug's anchor branch - dead code in every owner-blessed
build because the chain never bound the anchor there. This is the exact reference-frame flip 3.9.14 REVERTed; the 3.9.15-3.9.18
invariant was explicit: "Placement stays CAMERA-RELATIVE (no reference-frame flip)".

### Owner hug-logic clarification (DOCTRINE, 2027-01-02)
1. Collision/clip (box would physically intersect the NPC) -> world-space side-hug NEXT to the NPC (geometric hug, inner edge
   0.22 past the silhouette + 0.22 OverlapSphere 3D net).
2. Occlusion (box would cover the NPC as seen from the camera) -> SCREEN-space only: the box must "appear" on the NPC's
   left/right from the FOV angle; it may stay MUCH closer to the camera than the NPC (park depth) and does NOT need to sit
   next to them in depth. "The box can be much further in front of the npc, but still to their left or right."
Occlusion is angular, not positional. Corollary: the 3.9.18 world-space ejection to 1.51 m (out of FOV) was wrong in kind;
the game's own screenOffsetX (~+/-200 px ~ +/-0.3-0.4 m at 0.9 m depth ~ 19-24 deg of screen offset - enough to clear the
NPC's angular width) is the right occlusion-mode mechanism, and the vanilla branch implements it.

### Fixes (3.9.21)
1. (E1) SideHug frame ALWAYS camera-relative: head = camForwardTarget + up*HeightBias (the gaze-follow park), fwd = horizontal
   gaze, side = Cross(up, fwd). The anchor branch is deleted. CharAnchor stays bound ONLY as the controller for the vanilla
   side read (ReadVanillaSide) - it never seats the box again.
2. (E2) Close-range ramp UNCONDITIONAL: the v3.9.19 gate `CharAnchor == null` died the moment the anchor bound while placement
   stayed camera-relative. The geometric-hug branch guarantees NpcCollider != null, so npcDist/ramp always compute: <=0.55 m no
   push, ~0.9 m partial, >=1 m full (owner 3.9.4 profile).
3. (E3) OccScore anchor body path DORMANT: BodyOcclusion samples around `head` - in the camera frame that is the park point,
   i.e. phantom body samples in front of the camera - and OccSamples' y-band (0.72-0.98 x height) assumes a feet-level
   reference that a chest-level CharAnchor never provided (chest + 0.98*1.7 m lands ~2.9 m up). It never ran in an owner
   session; 3.9.18-verified avoidance = collider coverage only (hug + NpcCoverage). Method + signature kept (not a gate
   token; no silent mechanism removal).

### Known edge (deferred, candidate 3.9.22)
Vanilla unarmed (px=0) AND NpcCollider null AND long range -> box sits at park + TightShift (0.22 m ~ 14 deg), which may still
partially cover the NPC on screen (needed ~25+ deg). Not seen in owner sessions (the game holds px=+/-200). Candidate fix:
screen-clearance check with an anchor-referenced NPC proxy (project the anchor, extend the lateral offset until the panel's
screen silhouette clears the NPC's) - re-enable only with a valid sample frame, per doctrine 2.

### What test #58 must show
Box seats relative to the VIEW again (park + lateral, follows the gaze; dist ~0.9-1.1 at conversation range, NOT glued to /
orbiting the NPC); vanilla per-line side still flips L/R; close range (<=0.55 m) no shove; [occ] hug only when the cast latches
(close); "snap OK" per attach; 0 exception lines from mod code.
## 18. Continuous follow driver: EncrypterCore tick pump + no OnDisable unregister - 3.9.22 (2027-01-02)

Owner re-tested 3.9.21: "performance seems bad, the text box only positions once, then stays parked rather than following the camera." Session log (77 s): vanilla side ARMED again (sx=propy, px=+/-200, off=+/-0.3-0.4 m, per-line sign flips - request #1 works) and the camera-relative frame is restored - but FOLLOW is dead. Evidence: 15 throttled follow lines in the whole session, no same-rect consecutive pairs = Step runs in sparse bursts, not continuously; 23 sync-hook heartbeats in the same window; ZERO carrier=keepalive lines across THREE consecutive sessions - the InvokeRepeating("KeepAliveTick") safety net never fires under IL2CPP (string-name invoke unresolved for injected MonoBehaviours; InitializeAndSnap's Invoke("InitializeAndSnap") equally dead). Since 3.9.19 made the snap COMPLETE, continuous follow rode solely on the event-driven sync hooks; when the game's sync goes quiet or a popup re-shows, Step stops -> the box snaps once ("positioned once") and stays ("parked"). Second gap: OnDisable removed the follower from Active and IL2CPP may never re-fire OnEnable -> a hidden-then-reshown popup stays out of the pump until a hook attach re-adds it.

Fix (2 edits): F1 - SweepTickPost pumps DialogHeadFollow.Pump(0.016f, "tick") on every EncrypterCore.Update tick: a PROVEN per-frame carrier (the translation sweep rides it every frame and translation works). Step's internal 8 ms throttle + camera-stillness skip keep per-frame cost identical to the 3.9.18 hook-driven path; carrier="tick" identifies these frames in follow lines. F2 - OnDisable no longer unregisters (Pump null-checks destroyed refs; Step early-returns for inactive/null Owned; Active stays bounded by the rect pool - GetComponent reuses the follower per rect). Follow is now structurally continuous regardless of sync-hook frequency. Build: 0 errors / 41 warnings, md5 a30d6be3d56e046f19b2ab99bada2128. vr_gate freeze list untouched: triad/loops/snap/AlignFacing signatures unchanged.
## 19. 3.9.23 - dialog-follow carrier on AnimatorManager FixedUpdate - version 3.9.23 (2027-01-02)

Owner re-tested 3.9.22: "it is still parked and does not continuously follow." Two findings. (1) The 3.9.22 EncrypterCore.Update tick carrier was INERT - EncrypterCore.Update is an empty `private void Update() { }` on a GameObject that does not tick during dialog (0 `carrier=tick` lines in the 3.9.22 session), so 3.9.22 behaved identically to 3.9.21. (2) ROOT CAUSE of "parked", proven from the 7 syncXR follow lines: the box seats CORRECTLY (dist=0.90) on every sync-hook fire, but SyncToCharacterWorldXR/ScreenX fire only on dialog/character events - NOT while the owner moves their head - so during head movement the box lags (dist climbs to 1.46-1.67) and snaps back to 0.90 when sync resumes. It is a CARRIER-FREQUENCY problem, not a placement problem.

Compile-safe per-frame carriers are EXHAUSTED on this Il2CppInterop surface (all verified by compiler/runtime, not assumed): coroutines impossible (Il2CppSystem.Collections.IEnumerator is an opaque IntPtr struct - CS7036; GameObject.StartCoroutine not exposed - CS1061); Camera.onPreRender is a CameraCallback delegate, not a UnityEvent (no AddListener - CS1061; same trap the sceneLoaded comment documents); the injected follower's Update/LateUpdate/InvokeRepeating never fire (0 lines across 3 sessions - Il2CppInterop fires lifecycle/physics on scene-loaded components, not on runtime AddComponent'd ones). Fix: patch the game's AnimatorManager.FixedUpdate (50 Hz physics tick) as a new carrier (carrier="anim"). AnimatorManager hosts the game's own animation coroutines (WaitLoopHeadAndCrossFade), proving its GameObject is active+ticking whenever characters/popups animate (= during dialog); FixedUpdate is independent of dialog-event frequency, so it fires while the head moves. Same il2cpp patch pattern as the EncrypterCore rider (TypeByName + GetMethod NonPublic|Instance, try/catch); null-type/method logged; AnimTickPost logs a FIRST FIRE marker so the next session's log is a definitive verdict on whether the carrier lives. Build: 0 errors / 41 warnings, md5 a40c76e947f79693b8aec93f461e359c.

## 20. 3.9.25 revert + 3.9.26 side freshness & margin - versions 3.9.25/3.9.26 (2027-01-02)

3.9.25 (L@69f2f3e, md5 3dce3d16): revert to the 3.9.18 blessed regime after the 3.9.24
failure. Six restorations on the 3.9.21 refinement base: NeutralizeInnerRot enumerator
throw (LOAD-BEARING: kills the snap before SetPositionAndRotation + the per-frame weld;
StepBodyReal placement commits BEFORE it), snap-site + per-frame triad calls live,
SideHug charAnchor bind in 3.9.18 form, bare attach snap + bare prefix tail (no
try/catch/guards/dedupe - the throw must abort DialogXrPrefix before `return false`).
Owner verdict: "VERY PROMISING" - regime log-proven: 18,980 exception lines (~3.9.18's
18,760), follow alive (dist 0.47-1.0 while the head moves; carrier=late x149 + setter
x17 - LateUpdate DOES fire under this regime), 36 attaches all anchor=NULL.

Constant change (owner directive 2027-01-02; 3.9.26 L@a8b0caf, md5 2cd5a4a7): push-out
safety margin HALVED 0.22 -> 0.11 (OverlapSphere radius + threshold term
`magnitude + 0.11f + 0.1f`) - "margin of safety from the inner edge to the NPC ... even
closer to the npc". Rationale: 3.9.25 log blocked=1 hit=Head x95; the extents+0.32
threshold pushed the box 0.32 m off the NPC per iteration (x2 max). vr_gate token
updated deliberately in the same change. SphereCast DETECTION radius stays 0.22 (it is
detection, not margin - pull-in toward the NPC is wanted). HugGap/TightShift unchanged
(hug never ran in the 3.9.25 session - vanilla side mode dominated, [occ] hug = 0 lines).

Side-mechanism facts (3.9.26): screenOffsetX/xrMetersPerScreenPixel are SERIALIZED
PREFAB VALUES - the dump shows zero write sites (class method bodies not reconstructed);
the game never writes them per line. The 3.9.20 "per-line flips" (112 sx changes, mppx
0.0015<->0.002 ping-pong) were prefab-config ping-pong under a live chain that refreshed
comp.LastCtrl every fire. Under the throw regime LastCtrl froze -> stale reads -> stuck
side. Fix: LastCtrl refreshed every sync fire (before the throwing snap). If the next
session shows the game feeds a constant side per conversation, the next candidate =
explicit per-line alternation rule (owner input on the rule first).

## 21. Native collision-resolver port - PARKED for v4 (owner directive 2027-01-02)

The game's native collision-avoidance system (ConversationUIRectXController:
xrAvoidColliderPenetration / xrCollisionThickness / xrEscapeProbeStep / xrMaxEscapeDistance /
xrEscapePadding / xrEscapeBinaryIterations / xrOverlapBuffer + ResolveXrPenetrationPosition /
TryFindEscapeDistance / HasBlockingOverlapAt / MovesTowardAnchor / GetConversationHalfExtentsWorld)
was re-surfaced in session as a "major discovery". IT IS NOT NEW - already fully RE'd and on file:
GAME_PLACEMENT_SPEC.md (complete field/offset/RVA/tooltip spec), REVIEW_sidehug_occlusion_2026-12-31.md,
RE_AUDIT_wiring_vs_game_source.md, NOTES.md, and this ledger S~278.

State of the records (re-verified 2027-01-02 against dump.cs:159753+):
- ResolveXrPenetrationPosition is a pure IL2CPP.il2cpp_runtime_invoke wrapper - NO managed logic
  (REVIEW:18); body is native black box. "Nothing camera-relative or face-relative anywhere"
  (REVIEW:36) - fully CHARACTER-anchored.
- The resolver has ZERO external managed callers; called only from native inside
  SyncToCharacterWorldXR (vanilla ONE-SHOT escape, NOTES.md:7) - which DialogXrPrefix SUPPRESSES.
  => "the mod-side probes are the ONLY collision handling in the VR path" (this ledger S~278).
- characterAnchor (the resolver's anchorPos) is NULL on 36/36 attaches under the throw regime
  (3.9.25 log) - the native resolver would receive an invalid anchor.
- No full native port was ever implemented; the mod-side push-out IS the chosen VR collision handler.

DECISION (owner): porting the native resolver into the working camera-relative build is PARKED
for v4. Do NOT re-propose or re-implement without explicit owner approval. Rationale: the native
system is character-anchored (fights the camera-relative frame = the 3.9.20 failure mode), a pure
interop wrapper to native state, NULL-anchored in this regime, and suppressed by our own prefix -
while the mod-side push-out already handles collision and occlusion is in the ACCEPTABLE range
(owner 3.9.25 test). Porting risks the working build for zero gain. The side-axis harmonisation
(Option A) and full-3D NPC-position suggestion (Option B) that mirror the native structure are
parked WITH it. 3.9.26 stands as-is pending owner test; no further placement/push-out changes.
DOX lesson: check GAME_PLACEMENT_SPEC.md / this ledger BEFORE proposing a "discovery".

## 22. 3.9.27 - 2-D bias L/R placement (x+y toward sides/corners, FOV clamp) - version 3.9.27 (2027-01-02)

Owner request after 3.9.26: the L/R placement should BIAS the box toward the
sides/corners of the screen using the game's own config - both x and y - staying
camera-relative, within FOV, and yielding when infeasible (not a fixed seat).
This demotes the 3.9.20 static screenOffsetX hard override to a bias.

**y-axis source (dump-verified):** xrHeightOffset (ConversationUIRectXController,
dump.cs offset 0x5C). Tooltip: 'AnchorToXrCamera: world up direction /
ParentLocal: parent local +Y' = world-up metres in the XR placement mode.
`[SerializeField] private float`, ZERO managed write sites - a serialized prefab
value, same nature as screenOffsetX (0x38) / xrMetersPerScreenPixel (0x68):
static per conversation/prefab, not per line. Read via the same proven
property-probe + field-fallback as screenOffsetX (IL2CPP surfaces il2cpp fields
as properties - the 3.9.19 field-only probe was proven inert sx=n).

**Mechanism (SideHug vanilla branch; camera-relative frame preserved):**
- vOffX = (abs(screenOffsetX)>0.5) ? clamp(abs(screenOffsetX)*xrMetersPerScreenPixel,
  0.25, 1.5)*sign : 0 - lateral, along screenRight=Cross(up, horizontal gaze).
  The 0.25 floor stays (3.9.20: a tiny px would seat the box AT the head).
- vOffY = xrHeightOffset - vertical, world up.
- FOV clamp (new): maxLat = dPark*tan(hHalf*0.8), maxVert = dPark*tan(vHalf*0.8),
  hHalf=atan(tan(fovV/2)*aspect), vHalf=fovV/2, dPark=max(0.3,
  abs(camForwardTarget-camPos)). The 0.8 margin leaves ~20% of the half-FOV for
  the panel's own width/height. Offsets clamp to +/-max - the box stays within
  view (owner: "should still stay within FOV").
- target = head + screenRight*vOffX + up*vOffY (head = the gaze-follow park point).
- Bias branch arms on x OR a meaningful y (ReadVanillaSide returns
  (mppx>0 && abs(px)>0.5) || abs(xrHeightOffset)>0.01) so a y-only prefab config
  is not dropped.
- Bias is NOT fixed: the push-out (OverlapSphere 0.11, 3.9.26) + occlusion run
  downstream and overrule the biased target when infeasible (owner: "no room ->
  pushout wins"). FrontCone/CamMinDist safety steps kept (near-no-ops for a
  lateral bias - a lateral offset is ~90 deg off gaze, never < FrontConeDeg).

**Owner priority rules implemented:** (1) NPC centred in the FOV, bias wins;
(2) NPC off-screen, bias wins (camera-relative, NPC-independent); (3) NPC at the
far edge with no room, push-out/occlusion wins.

**Untouched:** throw regime (NeutralizeInnerRot interop throw load-bearing; prefix
aborts before `return false`; CharAnchor NULL), camera-relative frame invariant
(E1, anti-orbit), push-out margin 0.11 (3.9.26), gate tokens, true billboard,
gaze park, close-range ramp.

**Telemetry:** [side] vanilla lines now carry h= (xrHeightOffset metres), offX,
offY, maxLat, maxVert - the next session log reveals the real prefab y value
(~0 => the vertical bias is a graceful no-op = sides only) + the FOV clamp bounds.

**Constants added:** FOV margin factor 0.8; dPark floor 0.3 m; y-arm threshold
0.01 m. All conservative safety-nets - the game's typical lateral bias (~0.4 m)
is well inside maxLat (~0.75 m at the 0.9 m park), so the clamp rarely binds on
real values; it only prevents extreme prefab configs from pushing the box out of
view.

## 23. 3.9.27r1 - VR/CoreModule reflection log-spam kill (noise-only, behavior-identical) - version 3.9.27r1 (2027-01-02)

Owner directive: "should not break anything and is purely about the debug lines printing or not." A quiet revision off the locked 3.9.27 baseline (dll md5 864b494c, the owner-verified regression lock): identical behavior, but LogOutput.log no longer drowns in the poisoned-UnityEngine.CoreModule reflection wall.

**Root cause (log-forensics: 1386x LightProbesQueryDisposeJob/GetTypesFromAssembly + 669x "Could not find field ... ExtraPatch_XR"):** every DialogFollowBinder.Update()/PollStatic() tick re-resolved ConversationUIRectXController via AccessTools.TypeByName, and Plugin.EnsureXrFlag() re-ran TypeByName("GameDataStore") + AccessTools.Field("ExtraPatch_XR") on every sync fire. ExtraPatch_XR is absent in this il2cpp domain, so AccessTools.Field logged its warning each time AND never cached the property fallback -> re-resolve every call. Each TypeByName re-enumerates the poisoned CoreModule -> the TypeLoadException/ReflectionTypeLoadException wall.

**Fix (behavior-identical):**
- New Plugin.ConvType() caches the ConversationUIRectXController Type on first non-null resolve (retry-until-found preserved); Update()/PollStatic()/TryPatchConvHooks() read the cache.
- EnsureXrFlag() caches whichever member it binds (field OR property: _xrFlagF/_xrFlagP) behind a one-shot _xrFlagLookupDone guard, using silent Type.GetMember/GetProperty reflection (no AccessTools warning path). ExtraPatch_XR is still forced true identically - the XR gate behavior is unchanged.
- The Load-time blanket AccessTools.GetTypesFromAssembly(MonoBehaviour.Assembly) diagnostic tap is gated behind DialogHeadFollow.DebugOn (was ungated -> one poisoned enumeration per Load even with verbose logging off).

**Unchanged:** every placement/follow/regime mechanism, the XR force, throw regime, camera-relative frame, gate tokens. The 3.9.27 lock (864b494c) remains the owner-verified baseline; r1 only reduces which debug/reflection lines print, so behavior to verify against 3.9.27 is identical by construction.
