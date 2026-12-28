# Lunar VR dialog head-follow — expert README (overview; LIVE truth = DIALOG_BEHAVIOR_LEDGER.md)

Orientation doc. LIVE knobs/rules/decision table: `DIALOG_BEHAVIOR_LEDGER.md`;
build/deploy/verify: `BUILD_AND_DEPLOY.md`; telemetry formats:
`TELEMETRY_DICTIONARY.md`. Code (authoritative): `lunar_i18n/work/i18nmod/`,
mirrored in `vr_dialog_patch_dump/` and `next_candidate/`; deployed DLL md5
`1eaebe07…` (all three copies + live verified identical).
Historical suspect ranks: `archive/docs/README_EXPERT.md`.
Detailed build-by-build table: `CHANGELOG.md`.

---

## 0. File map — game code vs patch code

| File | Side | Contents |
|---|---|---|
| `vr_dialog_patch_dump/game_ConversationUIRectXController.cs` | GAME | il2cpp class dump: fields (conversationRect 0x20, characterAnchor 0x28), Sync*/Validate/RVA list |
| `archive/game_stubs/game_NotificationManager.cs` | GAME | `DisableNotification>d__41` stub ONLY (bodies native); fields in `_full` slice; `StartNotification>d__6` lives in `game_NotificationStacking.cs` |
| `vr_dialog_patch_dump/game_NotificationStacking.cs` | GAME | stacking/animation flags (useStacking, notificationAnimator) |
| `vr_dialog_patch_dump/game_EncrypterCore.cs` | GAME | Update() carrier we postfix |
| `vr_dialog_patch_dump/ConversationUIRectXController_full.cs` | GAME | earlier fuller extract (same class, wider slice) |
| `vr_dialog_patch_dump/Plugin.cs` | PATCH | Harmony hooks, ResolveFieldOrProp, harmonize, freecam, canvas dump |
| `vr_dialog_patch_dump/DialogHeadFollow.cs` | PATCH | follower drive math, weld, facing, refresh, probes |
| `vr_dialog_patch_dump/i18nmod.csproj` | PATCH | build refs (incl. AnimationModule, InputSystem, InputLegacy) |
| `vr_dialog_patch_dump/LunarI18n_deployed.dll` + `MD5SUMS.txt` | PATCH | compiled binary, md5 == live plugin |
| `vr_dialog_patch_dump/tests/offline_follow_tests.py` | PATCH | offline math/logic suite |
| `runtime_dialog_log_excerpt_*.log` | EVIDENCE | per-run telemetry extracts |
| `vr_dialog_patch_dump/next_candidate/` | PATCH (new) | 13:4x centralised rebuild: `PumpFromGameUpdate()` sole carrier (EncrypterCore.Update postfix), 10 Hz collision cache, stereo-cam-first resolver + `[camcensus]`, 2 s ScanInstances cooldown, `[camcheck]` 1 Hz telemetry; `offline_central_tests.py` PASS x3; deployed DLL md5 in its MD5SUMS.txt |
| `MASTER_OVERRIDE_MAP.md` | PATCH (doc) | COMPLETE hook/override inventory: Harmony table, canvas/camera overrides, object handling, collider policy, knobs, telemetry |
| `BUILD_AND_DEPLOY.md` | PATCH (doc) | toolchain, HintPath caveat, deploy+restart, sibling plugins (LunarDump/LunarKeyDump), certutil verify, offline test usage, VR profile |
| `TELEMETRY_DICTIONARY.md` | PATCH (doc) | every emitted line + current field formats + legacy-format note |
| `LIFECYCLE_AND_RESETS.md` | PATCH (doc) | scene-reload/patch persistence, registry fake-null self-heal, per-dialog lifecycle, freecam/VR toggles |
| `DEAD_CODE.md` | PATCH (doc) | dead/inert symbol register (ForceWorldSpace knob, EnsureVrPads, TryVanillaPlacement, ResolveCam divergence, binder Update…) |
| `archive/` | ARCHIVE | logs (≤13:05), old docs (README_EXPERT, VR_DIALOG_PATCH), game stubs, work dupes — retention purposes in relevance audit |
| `GAME_PLACEMENT_SPEC.md` | GAME (doc) | Field/RVA dump of vanilla placement + no-animator proof + predefined-vs-relative spec |
| `WELD_REFERENCE.md` | PATCH (doc) | Verbatim weld/consumer/AddMove revert blocks |
| `archive/snapshot_goodtrack_badminperf/` | PATCH (old) | commit 63af698: per-frame `InitializeAndSnap()` in prefix+attach = the GOOD head tracking / HORRIBLE perf build (15k-line log flood + snap every frame). Diff against current for the tracking delta |

Compare GAME (original placement/validate logic) against PATCH (suppression +
drive) to audit ownership conflicts; the RVAs in the game dumps locate the
original method bodies if they want native-level diffing.

## 1. What the patch does

The conversation UI is a stacked `NotificationManager` system: three
`ConversationUIRectXController` instances ("Popup Notification 1/2/3"); each
rect has children `Shadow / Background(pink box) / Icon / Title /
Description(text)`. Per-line, the manager SPAWNS a fresh `Description` TMP.
Vanilla places the rect once (`SyncToCharacterScreenX` flat /
`SyncToCharacterWorldXR` XR) and re-pins it every frame via `Validate()`.

The mod:
1. **Suppresses/overrides vanilla placement**: Harmony prefix on both Sync
   methods returns `false` while a follower owns the rect (vanilla body
   skipped); `Validate()` gets a **postfix** that re-asserts the follower pose
   after the body's write (last writer in frame wins).
2. **WorldSpace prerequisite**: overlay canvases recompute child world poses
   from layout every frame and DISCARD world writes (P12). `ForceWorldCanvas`
   flips the Conv canvas (and rescales pixel-authored roots to ~0.7 m) at
   attach; VR early-returns (game flips its own). `HarmonizeCanvases` one-shot
   flattens nested canvases (localScale=1, overlay→WorldSpace, conv-named
   foreign roots welded under the driven root).
3. **Drives** the conversation rect (or the root canvas under
   `RigidRoot`) with snapshot lazy-cone follow: position = cam + anchorFwd*0.9
   + heightBias; anchor Slerps ONLY past ConeDeg (deadband inside; no in-cone pull)
   (FollowK=6); SphereCast + 2-pass OverlapSphere push-out prevents clipping;
   `RefreshMoves` 1 Hz captures per-line spawned sibling text into `_moves`
   (welded via TransformPoint offsets); `FixFacingRecheck` 2 Hz flips single-
   sided TMP children whose forward opposes the camera.
4. **Welds the 3 stacked instances** via per-pump-cycle shared pose: `Pump()`
   increments `_pumpCycle`; first follower publishes `_sharedPos/_sharedRot`,
   rest consume verbatim (no 20 Hz ceiling, no per-instance drift).
5. **Gates**: attach + Step on `activeInHierarchy`; re-snap on re-activation;
   hidden stacked popups never driven; `notificationAnimator`s disabled on the
   dialog hierarchy (they held local poses per-frame — suspect #1 for pin,
   ultimately Validate was the writer).

## 2. Execution mechanisms (audited — do not assume all pump tracking)

| Mechanism | What it does |
|---|---|
| `SyncToCharacter*` prefix | pumps followers, polls controllers, suppresses vanilla body |
| `TMP_Text.set_text` prefix | pumps followers + polls |
| `EncrypterCore.Update` postfix | free-cam tick + throttled text scan |
| `DialogFollowBinder.Update()` | maintenance poll (injected Update NOT proven pumped) |
| `PollMaintenance()` | invoked from text setter |
| `KeepAliveTick()` | InvokeRepeating 16 ms per follower |
| `Validate()` postfix | re-asserts follower pose after vanilla per-frame pin |

Constraints: IL2CPP wrappers expose private fields as PROPERTIES
(`ResolveFieldOrProp`); `Canvas.root` absent (parent-walk `RootName`);
injected MonoBehaviours may never get `OnEnable` (Active list filled at
attach); `UnityEngine.Time.*` dead in DMD trampolines → wall-clock `Ms()`.

## 3. Closed issues (with the discriminator that proved each)

- **P5 bed rode the follower** — sibling/OverlapSphere capture grabbed scene
  meshes. Fix: `IsSceneProp` = Renderer with NO Canvas ancestor (bounds-size
  caps failed: bed is ~2–3 m).
- **P1 inter-instance desync** — 3 followers, independent lazy anchors.
  Fix: shared-pose weld (cycle authorship) + active gate + re-snap.
- **P2 mirrored text** — single-sided TMP in world space. Fix: 180°Y flip
  (snap-time + 2 Hz recheck over rect children AND `_moves`).
- **P3 perf** — per-frame hard snap ×3 + 15k-line `snap OK`/`hierarchy` log
  flood + per-frame `FindObjectsOfTypeAll`. Fix: snap removed from prefix,
  change-or-1 Hz log throttle, one-shot HashSets. FPS confirmed recovered.
- **P9 recursive vanilla invoke** — `TryVanillaPlacement()` reflected into the
  PATCHED Sync method; prefix returned false (body skipped) yet Invoke()
  "succeeded" → follower skipped its own math. Fix: removed from continuous
  path.
- **P10 GetField-only camera** — xrCamera/worldCamera are properties on
  wrappers; fell back to "first stereo camera". Fix: ResolveFieldOrProp.
- **P11 per-line text escape** — Description spawned AFTER one-shot
  CollectMoves. Fix: RefreshMoves 1 Hz ancestor scan.
- **P12 overlay discards world writes** — overlay layout recomputes child
  world poses every frame; rectPos pinned, dist≈layout. Proven by dist going
  2.0→0.9 after unconditional flip. Fix: flip unconditionally at attach.
- **P13 animator local-pose hold** — disabled at attach (1 animator found).
- **Invisibility regression (13:05)** — Validate PREFIX-skip returned default
  `false` → game hid the dialog. Fix: postfix instead (13:07).

## 3b. Expert rebuild (14:10 candidate) — acceptance checklist

Single authoritative driver (`PumpFromGameUpdate` in EncrypterCore.Update postfix,
before scan throttle); ONE camera read / ONE anchor filter / ONE collision eval
(10 Hz cache, 15 deg re-trigger) / ONE pose publish per update; three
NotificationManager instances apply verbatim via `ApplyCentralPose` (weld).
Camera selection validated: `[camcensus]` one-shot table (stereo / controller /
main) + `[camcheck]` 1 Hz HMD-correlation line. Op counters in `[telemetry]`:
expect cam=1/update, coll<=10/s, writes=3*instances. `LateUpdate` deleted;
`InvokeRepeating` = 1 Hz stall watchdog only. Offline suite: PASS (weld variance
0.00; snapshot desync 0.016 m; ops 3x down). Residual risks: stereo probe null
-> stereo-root fallback; cached collision offset up to 100 ms.

## 3c. Game placement spec (short form — full dump in GAME_PLACEMENT_SPEC.md)

The game places the dialog **procedurally** (no Animator on the Conv controller):
- FLAT (`SyncToCharacterScreenX` RVA 0x5F03B0): screen X = characterAnchor screen X
  + `screenOffsetX` (px, negative=left, the authored left/right), scaled by
  `flatBaseWidth/Height`, clamped by `uiWidthScreenPixels`.
- XR (`SyncToCharacterWorldXR` RVA 0x5EF230): forward per `xrPlacementForwardMode`
  (AnchorToXrCamera | ParentLocal), `xrForwardDistance` + `xrHeightOffset`,
  `xrYawSign` anti-mirror compensation, then `ResolveXrPenetrationPosition`
  (binary-search escape, layer/thickness/step/padding knobs).
- It assumes a FIXED standing position around `characterAnchor`.

**Our spec disregards the predefined pose**: while any follower is controlled the
Sync prefix returns false; position is relative to the player
(`camPos + anchorFwd*0.9 + up*0.05`), rotation view-plane (PitchBlend 0.15),
avoidance = park + 2-pass push-out + 0.6 m lateral reject around characterAnchor,
and every `Canvas - Conv*` root of every instance chain welded to one pose.

### Current issues
1. 16:41 escaped-instance "hallway text" (watch `[weld] uiCaches=`).
2. Collider-free 0.6 m anchor reject added — verify clipping in headset.
3. Mirror locked: yaw-base + Y180 latch (det>0).
4. TMP rotation authority must stay AlignFacing-only (position-only `_moves` replay).

### Debug log map
`[camcheck]` 1 Hz camera+op rates · `[weld]` coverage · `[facetext]` facing proof ·
`[dialog] follow` pose write-back (wr≈0) · `[canvas] attach` canvas map.
All under `dialogDebug=true`.

## 4. Bug history since 13:07 (HISTORICAL — superseded by ledger 16:4x/17:2x state) (theory + evidence) and CURRENT state (13:22)

**13:15 mirror fix**: billboard used `LookRotation(cam.forward)` — panel +Z
pointed AWAY from the player, so the symmetric box read fine but single-sided
TMP showed its mirrored back face. Now `LookRotation(toCam)` faces the viewer.

**13:20 freeze proof (tp/wr/dt probe)**: `wr=0.00` (writes stick), `dt` normal,
`tp≈0.36` (computed target MOVES) yet `rectPos` pinned → the shared-pose
CONSUME branch overwrote the moving target with a stale published pose.
Root cause: `_pumpCycle` only advances inside `Pump()`; if `Pump` doesn't fire
on a run, `_sharedCycle == _pumpCycle` stays true forever and every follower
consumes the FIRST published (spawn) pose → "spawns where you look, then
freezes" + mirrored/rolled old rotation.

**13:22 fix**: authorship moved off `_pumpCycle` onto an 8 ms wall-clock window
(`Ms() - _sharedFrameMs < 8` → consume, else publish). Pump-independent,
~125 Hz ceiling (no 20 Hz artefact), stacked instances still weld.

**CURRENT (13:22, awaiting headset test)**: expected visible + facing viewer +
`rectPos` chasing `camPos` at dist≈0.9 + `wr=0.00` + `tp≈0` after settle.
Residual suspects if mirrored persists: nested-canvas rotation (harmonize
flattens scale/mode only), or the facing-flip heuristic double-flipping a now
correct panel (threshold `< -0.2` should prevent; verify via `ay`/`cy`).

OLD 13:07 section (Validate postfix) superseded: visibility restored, weld
restored; freeze was the shared-pose cycle, fixed 13:22.

The per-frame writer is `Validate()` (proven: `wr=` same-tick readback probe
showed pinned readbacks before suppression and `wr=0.00` after the 13:03
prefix-skip, at which point writes stuck but the dialog hid). The 13:07 build
runs the body (visibility intact) and re-asserts the pose in the postfix.

**Awaiting headset verification.** Expected: visible + `rectPos` chasing
`camPos` at `dist≈0.9`, `wr=0.00`, `ay`→`cy` on turns.
If `wr` still nonzero with the postfix in place, remaining writer candidates,
in order: `WaitXRCheckedThenRefreshXrCamera` coroutine (re-places on XR
ready), a nested-canvas CanvasScaler/layout rebuild, or the text sibling's own
layout. Next probe would extend `wr=` to read back after one frame
(`wr1=`) to separate same-tick from next-tick overwrites.

## 5. Telemetry legend (`[dialog] follow rect=` line)

Current format: `rect= rectPos= camPos= dist= snap= wr=`
- `snap` = InitializeAndSnap count (≈1 per dialog; per-frame growth = bug)
- `wr` = |written pose − readback pose| same tick (0.00 = sticks)
- Legacy fields `cone/blocked/cy/ay/tp/dt/carrier` exist ONLY in ≤13:2x excerpts.
Full per-line dictionary (incl. `[weld]`, `[facetext]`, `[camcensus]`, `[vrdbg]`):
**TELEMETRY_DICTIONARY.md**.

Other lines: `[dialog] attach inst=… rect=…` (one-shot per instance),
`[canvas] attach …` (full canvas map: mode/sort/root/chain/wpos/wscale),
`[dialog] animators disabled on rect (n)`, `snap OK` (throttled), `poll hb`.

## 6. Config (`BepInEx/config/lunar.i18n.cfg`, section `[dialog]`)

| key | value | purpose |
|---|---|---|
| dialogDistance | 0.9 | reading distance (m) |
| dialogHeightBias | 0.05 | lift above eye line |
| dialogFollowK | 6 | damping rate (1/s) |
| dialogConeDeg | 20 | half-angle; soft-pull inside, full-k ease outside |
| dialogPitchBlend | 0.15 | 0=yaw-only billboard |
| dialogDebug | true | verbose telemetry |
| dialogForceFollow | true (desktop) | IsXrActive short-circuit |
| dialogWorldSpaceForce | false | gates debug extras only (flip is unconditional) |
| debugFreeCam | true | test fly-cam (InputSystem Keyboard/Mouse; `` ` `` backquoteKey toggle, no ESC unlock; default-inactive) |

VR/real gameplay: ForceFollow/WorldSpaceForce/FreeCam all false.

## 7. Test matrix (fresh launch each)

1. VR: turn 360°, strafe L/R → box visible, welded text, dist≈0.9, wr=0.00.
2. Multi-line conv: each new line captured ≤1 s, oriented correctly.
3. Hide→reactivate: re-snap, no stale pose.
4. Scene-select: cursor free until `` pressed (freecam default-inactive).
5. Perf: no per-frame snap lines; log ≤ few Hz.

## 8. Expert asks (highest-value reviews)

1. Harmony **postfix ordering guarantee** on IL2CPP for `Validate()` — is the
   postfix guaranteed after the body within the same call? (Assumed yes.)
2. If pin returns: design the `wr1=` next-tick probe vs patching
   `WaitXRCheckedThenRefreshXrCamera` directly.
3. Shared-pose authorship under multi-carrier (keepalive vs sync prefix):
   first-authoritative-per-cycle is assumed; any race if carriers interleave?
4. `_moves` welding of spawned sibling text under nested-canvas scale
   flattening: offset math assumes uniform scale — verify vs wscale dump.
5. Whether disabling Animators globally on the Conv hierarchy regresses any
   presentation the studio ships (slide-in), or whether channels should be
   isolated instead.