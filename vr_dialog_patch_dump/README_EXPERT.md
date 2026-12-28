# VR Dialog Head-Follow — Expert Brief (self-contained)

> **UPDATE 2026-12-28 — this brief is historical (v2.9→v3.13). Live status, the
> Dec-28 root-cause chain, and the next-run decision tree live in the repo-root
> `README.md`; XR flag mechanics in `FLIPXR_AND_XR_GATE.md`. The "Current problem
> statement" and suspect-4 below are SUPERSEDED — attach was never reached because
> (a) all three `IsXrActive()` gates were blind while the game ran real OpenXR
> stereo (fixed: game's own `GameDataStore.XRSubsystemsStarted/.XR` props), and
> (b) every `DialogHeadFollow` telemetry line was void (`new ManualLogSource` is an
> orphan in BepInEx 6 — fixed: `Logger.CreateLogSource`). The last silent exit is
> the `conversationRect` read in `DialogXrPrefix`, now logged via `sync prefix: …`.

## Problem statement
In VR, the conversation UI (pink frame mesh + text panel) is placed **once** in world
space by vanilla and stays fixed; turning the head shows it at a third-person angle.
Our patch (`LunarI18n.dll`, BepInEx + Harmony, IL2CPP) must make the box **smoothly
follow the VR camera** (damped, lazy cone, no snap) and avoid clipping into scene
geometry. After v3.3 the hooks demonstrably fire and instances register, but the box
still renders fixed. We need the final mechanical cause + minimal fix.

## File map (this folder)
- `ConversationUIRectXController_full.cs` — vanilla class dump (signatures/fields).
  Fields: `conversationRect` 0x20, `characterAnchor`, `worldCamera`, `xrCamera` 0x50,
  `xrPlacementForwardMode` (AnchorToXrCamera | ParentLocal), `xrPlacementParent` 0x60,
  `rootCanvas` 0x90. Methods: `SyncToCharacterScreenX`, `SyncToCharacterWorldXR`,
  `WaitXRCheckedThenRefreshXrCamera` (coroutine d__27), rotation helpers
  `OrthonormalRightTowardCamera`, `ApplyXrYawSignFromCurrentRotation`,
  `GetVisualForwardForEscape`, penetration `ResolveXrPenetrationPosition`.
- `Plugin.cs` — patch: `TranslateText` prefixes on `Text.set_text`/`TMP_Text.set_text`;
  `DialogXrPrefix` (prefix→false on both Sync*, attaches follower);
  `TryPatchConvHooks` (lazy retry, every 10th scan pass, same cadence as
  `TryPatchIdentity`); `ConvStartPost` (registers instances); `DialogFollowBinder`
  wiring in Load; scan tick at ~line 467.
- `DialogHeadFollow.cs` — the follower (LateUpdate overwrite of `Target` rect),
  `DialogFollowBinder` (0.3 s poll + scene-walk), config statics.
- `VR_DIALOG_PATCH.md` — original design doc.
- `runtime_LogOutput_*.log` — latest in-game log with `[dialog]` evidence.

## Runtime evidence (20:41 run, v3.3)
```
LunarI18n v3.0 loaded: 1470 pairs            (banner; version string lags)
[dialog] conv hooks installed via lazy retry (xr=True, screen=True, start=True)
[dialog] controller instance registered      (×3 — Start postfix fired)
```
**No attach / no follow lines** — because they were `Debug.Log`, which does not reach
`LogOutput.log` under IL2CPP. v3.4 (current dll) switches them to
`ManualLogSource("LunarI18n")`, so a fresh run will show whether the follower
attaches and whether it is moving the rect (`[dialog] follow rect=… dist=…`).

## What has been tried (timeline, v2.9 → v3.9)
1. **v2.9** — prefix→false on `Sync*`, follower on controller GameObject. Failed:
   prefix never fired in VR (type null at Load; placement happens elsewhere) and the
   follower moved the controller transform, not the rect.
2. **v3.0** — follower drives `Target` = private `conversationRect` (reflection);
   flat mode keeps vanilla projection. Failed silently (type null at Load ⇒ no hooks).
3. **v3.1** — `DialogFollowBinder` scene-walks roots for instances (no FindObjectOfType,
   IL2CPP Type interop friction). Still silent: Start-postfix never installed.
4. **v3.2/3.3** — `TryPatchConvHooks` lazy retry on the identity-patch cadence.
   **Hooks now fire** (evidence above); instances register; box still visually fixed.

### v3.5 — expert round 1 fixes
- `ClassInjector.RegisterTypeInIl2Cpp<DialogHeadFollow/DialogFollowBinder>()` at top of
  Load (the 20:41 log proved `AddComponent<T>` threw
  `TypeInitializationException: MethodInfoStoreGeneric_AddComponent_Public_T_0`1`).
- Unified attach helper `Plugin.AttachDialogFollower(rect)` — rect is sole host.
- XR detection switched from editor-only `CameraType.VR` to `cam.stereoEnabled`.
- Result (21:08 log): registration ✓, conv hooks ✓, 3 instances registered ✓,
  but ZERO binder ticks → Unity does not pump injected MonoBehaviours' Update.

### v3.6 — binder telemetry (alive / 1Hz tick / rect dossier)

### v3.7 — carrier-independent execution
- `DialogHeadFollow.Step/Pump` (frame-guarded) + static `DialogFollowBinder.Poll`
  (0.3s, XR-gated) driven from the PROVEN TranslateText setter tick.
- Result: no attach, no follow lines.

### v3.8 — NRE hardening (translation regression fix)
- 21:17 log: `NullReferenceException at DialogFollowBinder.PollStatic()` thrown
  through the setter prefix → truncated EN on affected lines (53 trampoline errors).
- Poll now try/catch'd end-to-end; `_f2` cached + null-guarded; per-instance
  GetValue guarded. Translation regression fixed (user-confirmed).
- BUT still no attach: PollStatic exits SILENTLY at one gate. v3.9 adds exit
  telemetry (`poll exit: IsXrActive=false | convType null | conversationRect
  field null`) + one-shot camera census (`name(stereo=…,type=…)`).

## Current problem statement (v3.9 pending run) — SUPERSEDED, see update banner
Hooks fire, instances register, carrier runs, translation safe — yet no attach.
Either (a) `IsXrActive()` false because `stereoEnabled` is not set on this game's
XR camera (census will show), (b) `conversationRect` GetField null on the wrapped
type, or (c) attach succeeds but `Step` never runs (Pump/Active registry issue).
The v3.9 exit line + census disambiguate in one run.
**Resolution (Dec 28):** (a) was real — all three gates blind (XR-prop fix shipped,
`xr=True` proven at 01:00). The census/exit lines never printed because of the
orphan-log bug, not because Poll didn't run. (b) is now the prime suspect and is
instrumented (`sync prefix: … rf=… rectVal=…` + `AccessTools.Field` fallback).

## Suspects to confirm from dump.cs / live state (in priority order)
1. **Canvas render mode.** If `rootCanvas` is `ScreenSpaceCamera`/`ScreenSpaceOverlay`,
   writing `conversationRect`'s world transform is **visually inert** (the canvas
   renderer owns layout). Fix would be: force `rootCanvas.renderMode = WorldSpace` at
   attach, or move `rootCanvas.transform` instead of the rect. Check how rootCanvas is
   created/configured (field init site, prefab, `SetupTemplate`/`CreateBlocker` at
   dump ~625325/625348, `rootCanvasRect` ~628497+).
2. **Visual root separation.** Pink frame/text may be separate world roots (not rect
   children). `_moves` collects siblings within 1.4 m at attach; if the pink box is a
   distinct root >1.4 m away it never rides along. Verify hierarchy in live state or
   prefab assets.
3. **Per-frame vanilla rewrite.** Some system (layout group, canvas rebuild,
   `MotionInfoDetail` swap, or `ParentLocal` parenting under `xrPlacementParent`)
   rewrites rect transform after our LateUpdate. Script execution order matters:
   our LateUpdate vs theirs. If ParentLocal parents the rect, consider detaching or
   writing `localPosition` consistently.
4. **Attach never happens** (rect field null while we poll / GetComponent check).
   v3.4 logs will now prove attach + per-frame motion explicitly.
   **UPDATE Dec 28:** CONFIRMED as the live failure mode — gate blindness kept
   `DialogXrPrefix`/`PollStatic` off the attach path entirely (fixed), and the
   rect read is the remaining silent exit (now diagnosed + fallback-hardened).

## Config knobs (BepInEx cfg, section `[dialog]`)
- `dialogWorldSpaceForce=true` → flips the conversation canvas ScreenSpaceOverlay→WorldSpace
  (VR-parity for desktop; rescales pixel-authored canvas to ~0.7 m wide). DISABLE for real gameplay.
`dialogDebug=true` (default on), `dialogDistance=0.9`, `dialogHeightBias=0.05`,
`dialogFollowK=6`, `dialogConeDeg=35`, `dialogPitchBlend=0.15`.

### Bed-follow fix (10:06 build)
The P4 sibling scan captured EVERY Renderer in the rect's two ancestor levels +
the 1.4 m collider sphere → scene furniture sharing the dialog container (the
bed) rode along. Fix: `DialogHeadFollow.IsSceneProp(Renderer)` — bounds.size
magnitude > 4 m ⇒ scene prop, never added to `_moves` (dialog frame/text are
small). Applied in both the ancestor scan and the OverlapSphere walk.

### Desktop test mode (10:06 build)
- `dialogForceFollow=true` → `IsXrActive()` short-circuits true: follower
  attaches on the monitor and follows `Camera.main` (ResolveCam fallback).
- `debugFreeCam=true` → self-contained test camera driven from the
  `EncrypterCore.Update` postfix (wall-clock dt — Time.* dead in trampolines):
  WASD+QE, mouse look, Shift turbo, ESC unlock. Uses legacy `UnityEngine.Input`
  (InputLegacyModule reference added to csproj). Init log reports
  `mousePresent=` — if the build disabled the legacy input manager the camera
  will be inert and the expert should switch to MainInputActions wiring instead.
  NOTE: keep false in VR sessions (it would fight headset tracking).

## What we need from you
- Verdict on suspects 1–4 with dump.cs line numbers.
- Minimal verbatim code fix (file + method + snippet) we can apply to
  `DialogHeadFollow.cs` / `Plugin.cs` unchanged.
- If a live-state probe is needed (canvas renderMode, rect parent, child list), give
  us a one-liner to append to the `dialogDebug` block that logs it.

## Repro
Launch game (VR), trigger any dialog (ch1 intro). Expect within ~1 s of the line:
`binder attached follower to conversationRect <name>` + 1 Hz
`follow rect=… dist=… cone=… blocked=…`. If `follow` shows dist≈0.9 and rect position
changing but the visual is static ⇒ suspect 1 or 2 confirmed.
## Deviations from expert round-1 advice (deliberate, documented)
1. Canvas dossier + heartbeats live on the LIVE carrier (`PollStatic`/`Pump`, setter
   tick), NOT in `DialogFollowBinder.Update()`: runtime evidence (21:08 log) proved
   injected MonoBehaviours' Update is not pumped in this build, so Update-placed
   telemetry would be dead code. Same content, live carrier.
2. `IsXrActive` keeps `stereoEnabled` as primary but the poll also emits exit
   telemetry so a false-negative gate is visible, not silent (census printed once).
3. Follower `Step` is frame-guarded so both carriers (LateUpdate if pumped, setter
   tick always) can run without double-stepping.

### v3.10–v3.11b (final telemetry pass, pre-handoff)
- 21:33 run proved v3.10 strings present in dll yet census/exit/dossier all absent
  ⇒ Poll/Pump were throwing and the blanket try/catch swallowed it.
- v3.11: `SafeStereo()` exception-safe camera probes; `DiagErr` names any swallowed
  throw (`[dialog] Poll: <Type>: <msg>`); census per-field try.
- v3.11b: `poll exit: no rect on N instance(s) yet` closes the last silent branch.
- Exhaustive branch matrix now in NOTES.md; ONE run discriminates every path.

### v3.13 — Time.* unreliable in DMD prefix trampoline
- 21:42 run: tick block AFTER the Poll/Pump lines executes (LogConvState, instance
  registration) yet Poll/Pump emit NOTHING — not even the unthrottled census.
  ⇒ Time.deltaTime/unscaledTime/frameCount do not advance inside the Harmony DMD
  trampoline; every accumulator/gate stayed at zero.
- Fix: all throttles/clocks now use Stopwatch.GetTimestamp (wall clock), Step
  re-guarded at 8ms, dt derived from wall clock. Unity Time only used where pumped
  (LateUpdate path, harmless).

### v4.0 — full expert batch (single consolidated candidate)
- P1 trace: every transition now logs (snap OK / hierarchy / carrier-tagged steps).
- P2 throttle: `Poll()` = unthrottled attach check on EVERY setter call; maintenance
  (scene-walk/dossier/exit logs) throttled 300 ms. A textbox created 150 ms after a
  poll can no longer be missed (offline test T1/T2).
- P3 initial positioning: `InitializeAndSnap()` on BOTH attach paths (PollStatic +
  DialogXrPrefix) + re-snap if attached-but-never-snapped; snaps rect AND collected
  visuals immediately; logs from→to + camera id/name.
- P4 visual root: `LogHierarchy` prints parent chain, canvas renderMode, child names;
  _moves rigid copy retained; expert can widen to common-root once hierarchy prints.
- P5 camera: snap/follow lines carry selected camera id+name; IsXrActive three-layer.
- P6 continuous: `InvokeRepeating` keepalive (realtime-paced) on the injected
  component + setter-tick Pump + LateUpdate (if pumped); carrier tag in every step.
- Wall-clock everywhere (Ms()); offline harness tests/ ALL PASS.
- Build id: commit "v4.0: expert batch…", dll md5 82bd76576e8bb5f83494df750759f398.

## Consolidated VR acceptance session (one launch)
1. Trigger dialog while LOOKING AWAY from vanilla position → panel must snap in front.
2. Turn head ±90° → smooth recenter after cone; no snap/oscillation.
3. Let text finish typing, stay still → follow lines keep printing (keepalive carrier).
4. Multi-line conversation → each new line attached+snapped.
5. Pink frame + text move together (hierarchy children list).
6. Close/reopen dialog, scene transition → no stale followers, flat mode unchanged.

### 3-instance stacking (oracle 10:56)
Popup Notification 1/2/3 are stacked NotificationManager items
(descriptionObj/notificationAnimator/useStacking). Box="Background",
text="Description" are SIBLINGS under one rect -> rigid drive welds them;
desync was inter-instance (separate lazy-cone anchors per follower).
Gate: attach+Step on activeInHierarchy, re-snap on re-activation.
Residual: two-active desync -> shared static target pose; animator jitter ->
disable Animator on driven rect.

## Current status & open issues (11:25 build, expert review requested)

### Implementation summary (as shipped)
- Carriers: `SyncToCharacterWorldXR/ScreenX` prefix (vanilla suppressed via
  `return false` when `IsXrActive()`), `EncrypterCore.Update` postfix, binder
  300 ms poll. All wall-clock (`Ms()`), Time.* dead in DMD trampolines.
- `DialogXrPrefix`: no per-frame hard snap anymore (11:21 removed);
  `Pump`→`Step` (8 ms throttle) owns placement = lazy-cone + damped ease.
- Attach gate: `activeInHierarchy` (hidden stacked popups never driven);
  re-snap on re-activation. One-shot `[dialog] attach inst=` log.
- Shared-pose weld: static `_sharedPos/_sharedRot`, 50 ms publish window;
  stacked NotificationManager instances land identical (inter-instance drift
  was the box-vs-text desync).
- `ForceWorldSpace` (desktop test only): flip Conv canvas → WorldSpace +
  rescale pixel-authored root to ~0.7 m; `HarmonizeCanvases` one-shot per root
  (nested canvas localScale=1, overlay→WorldSpace, conv-named foreign roots
  welded under driven root). VR: game flips its own WorldSpace; none of this
  needs to run.
- Facing fix: TMP children whose world forward opposes the camera get 180° Y
  flip at snap (world-space single-sided text read mirrored).
- Follow feel: cone half-angle default raised 35→55 (VR H-FOV ≈110°);
  FollowK=6 ease; box stays put while view inside cone.
- Perf: snap-OK + LogHierarchy throttled (change >5 mm/0.5° else 1 Hz);
  harmonize/dump HashSet one-shot; per-frame path = transform writes only.

### Open issues / optimisation targets
1. `dialogDebug=true` still prints 1 Hz dossier/poll lines; consider gating
   dossier behind a second flag in release.
2. `NotificationManager`/`notificationAnimator` coroutines write LOCAL poses
   on the active item after our world writes → potential slide-back/jitter;
   if seen, disable Animator on driven rect (one-liner).
3. Shared-pose window is time-based (50 ms); two instances publishing within
   the window alternate authorship → micro-jitter possible; could make the
   FIRST Active list member authoritative per frame instead.
4. `CollectMoves` (VR rect path) scans 2 ancestor levels each attach; fine at
   dialog open but would bite if attach re-fired per frame (it must not).
5. `FindObjectsOfTypeAll<Canvas>` in harmonize/dump is heavy but one-shot;
   keep guards on any future call sites.
6. IL2CPP: `Canvas.root` unavailable (parent-walk helper `RootName` used);
   injected MonoBehaviours may never get OnEnable → Active list filled at
   attach, never rely on lifecycle.
7. Desktop test flags (`dialogForceFollow`, `dialogWorldSpaceForce`,
   `debugFreeCam`) MUST be false in VR/real gameplay; free-cam would fight
   headset tracking.

### Test matrix (fresh launch each)
- VR: force/follow/worldspace OFF → box+text welded, lazy cone, no jitter.
- Desktop: all three ON → same + fly cam (` toggle, WASD/QE/Shift).
- Scene-select: cursor must stay free until ` pressed.
