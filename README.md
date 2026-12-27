# Lunar VR dialog head-follow — expert repo (VR-only content)

Problem: conversation UI (pink frame + text) is placed ONCE by vanilla and stays
fixed in VR; patch must smoothly camera-follow (damped, lazy cone, no snap, no
clipping). Read `vr_dialog_patch_dump/README_EXPERT.md` for suspect ranks and
`vr_dialog_patch_dump/FLIPXR_AND_XR_GATE.md` for how the game's XR flag is forced.

## LIVE STATUS (2026-12-28, post-01:00 run) — read this first

Deployed dll: `Lunar/BepInEx/plugins/LunarI18n.dll` (build source:
`lunar_i18n/work/i18nmod/`, kept byte-synced with `vr_dialog_patch_dump/`).

Confirmed working in the 01:00 VR run (LogOutput.log):
- XR gate PASSES: `[dialog] sync hook fired inst=Popup Notification N xr=True` (×13).
  The gate now resolves via the game's own state (`GameDataStore.XRSubsystemsStarted`
  / `.XR` static props) after `Camera.stereoEnabled`/`CameraType.VR`/
  `RuntimeUtilities.isVREnabled` all proved blind (see Attempt timeline, Dec 28).
- LunarDump's `FlipXR` forces `GameDataStore.ExtraPatch_XR = true` at boot
  (line ~1082 of the 00:34 log) — the game's XR init then runs (OpenXR + SteamVR).
  Full mechanics: `vr_dialog_patch_dump/FLIPXR_AND_XR_GATE.md`.

STILL BROKEN (the remaining unknown, now fully instrumented):
- No `head-follow attached` line ever → the follower has never been observed
  attaching. The only silent exit left is `DialogXrPrefix`'s
  `conversationRect` read (`rf==null` or `rect==null` → `return true`, vanilla
  placement). The 01:00 build adds a throttled diagnosis line:
  `[dialog] sync prefix: inst=… type=… rf=True/False rectVal=…`
- All `DialogHeadFollow` telemetry was VOID until the 01:00 build: `_log` was
  `new ManualLogSource(...)` (orphan in BepInEx 6 — never attached to the log
  manager). Fixed to `Logger.CreateLogSource("LunarI18n")`. Every heartbeat /
  exit / attach / snap / follow line from DialogHeadFollow.cs is now visible.

## Expected lines on the NEXT VR run (no silence by construction)
1. `[dialog] poll hb xr=True cams=[name stereo=… type=… active=…] insts=N` (2 s throttle)
2. `[dialog] sync prefix: inst=… rf=… rectVal=…`  — ONLY if the rect read fails
3. `[dialog] poll exit: <gate>` OR `[dialog] dossier rect=… renderMode=… children=…`
4. `[dialog] poll attached follower…` / `[dialog] head-follow attached -> conversationRect …`
5. 1 Hz `[dialog] follow rect=… rectPos=… camPos=… dist=… cone=… blocked=…`

Decision tree after the next run:
- (1)+(3) but no (4) and no (2): PollStatic's instance loop finds no rect →
  instance registration or field-read issue; dossier line says which.
- (2) with `rf=False`: il2cpp interop hides the private field → switch to raw
  offset read (`conversationRect` @ 0x20 on TypeDefIndex 1694).
- (2) with `rectVal=null`: rect not assigned at sync time → attach from the
  Start-postfix/instance path instead (PollStatic already does; check its exit).
- (4)+(5) but box visually static: `renderMode` in dossier decides —
  ScreenSpace-Camera canvas needs a WorldSpace force, or widen the visual root.

## Attempt timeline (what was tried, what failed, evidence)
- **v2.9** prefix→false on `SyncToCharacterWorldXR/ScreenX`, follower on controller
  GameObject. FAILED: prefix never fired in VR and follower moved the controller
  transform, not `conversationRect`.
- **v3.0** follower drives private `conversationRect` via reflection. FAILED silent:
  `TypeByName` null at Load (lazy IL2CPP wrapper) ⇒ whole dialog hook block skipped.
- **v3.1** scene-walk binder. FAILED silent: Start-postfix never installed (same issue).
- **v3.2/3.3** `TryPatchConvHooks` lazy retry. Hooks FIRE, instances register ×3 —
  still no attach (all diagnostics were `Debug.Log`, invisible under IL2CPP).
- **v3.5** `ClassInjector.RegisterTypeInIl2Cpp` (fixes `AddComponent<T>`
  TypeInitializationException), unified `AttachDialogFollower`, stereo gate.
  Registration ✓ hooks ✓ instances ✓ — injected MonoBehaviours' `Update()` NOT pumped.
- **v3.6/3.7** binder `Update()` telemetry = dead code; moved to static `Poll`/`Pump`
  driven from the proven `TranslateText` setter tick. Still silent.
- **v3.8** NRE hardening in `PollStatic` (21:17 log proved the throw truncated EN lines).
- **v3.10–3.12** `SafeStereo` per-field try, `DiagErr` names swallowed throws,
  `RuntimeUtilities.isVREnabled` gate added (dump TypeDefIndex 11059).
- **v3.13** `Time.deltaTime/frameCount` DO NOT ADVANCE inside the DMD trampoline →
  all accumulators frozen; every clock switched to `Stopwatch.GetTimestamp()`.
- **Dec 28, 23:42 run** (pre-heartbeat build): hooks ✓ instances ✓, then total silence.
- **Dec 28, 00:34 run** (v4.x build): `TypeByName("RuntimeUtilities")` FAILED ×77 —
  Harmony's assembly scan is poisoned by `LightProbesQueryDisposeJob … format is
  invalid` TypeLoadException walls from `UnityEngine.CoreModule`. `CameraType.VR` is
  editor-only; `stereoEnabled` not reporting at gate time ⇒ **all three XR gates
  blind while the game ran real OpenXR stereo** ⇒ `IsXrActive()=false` ⇒ vanilla
  placement every frame ⇒ box fixed in 3D. THE root cause of the visual symptom.
- **Dec 28, 01:00 run** (XR-prop gate build): gate passes (`xr=True` ×13) but zero
  attach. Two discoveries: (a) `DialogHeadFollow._log` was an ORPHAN
  `ManualLogSource` — every [dialog] line from that class void in EVERY run;
  (b) `DialogXrPrefix`'s `conversationRect` read is the last silent exit.
  Fixes shipped: `Logger.CreateLogSource`, `AccessTools.Field` fallbacks on both
  rect lookups, throttled `sync prefix` rect diagnosis, `EnsureXrFlag` property
  fallback (interop exposes `ExtraPatch_XR` as property; plain `GetField` missed it
  — the `[xr] ExtraPatch_XR field not found` warning at 01:00 line 1269).

## File map
- `ConversationUIRectXController_full.cs` — vanilla class (field offsets, rotation
  helpers, coroutine d__27)
- `Plugin.cs` — Harmony wiring, prefixes, `AttachDialogFollower`, `IsXrActive`
  (stereo | VR-type | GameDataStore.XR props | one-shot isVREnabled), `DiagErr`,
  setter tick carrier, `TryPatchXrGate`/`EnsureXrFlag` (ExtraPatch_XR force)
- `DialogHeadFollow.cs` — follower `Step/Pump` (wall clock), `DialogFollowBinder`
  (static `Poll` + Update), `SafeStereo`, dossier/exit/census telemetry,
  `EnsureXrFlag` call from PollStatic, rect-read fallbacks
- `NOTES.md`, `VR_DIALOG_PATCH.md`, `README_EXPERT.md` — doctrine + design + suspects
- `FLIPXR_AND_XR_GATE.md` — LunarDump FlipXR mechanics + game XR gate + bundle facts
- `runtime_dialog_log_excerpt.log` (21:42) + `runtime_dialog_log_excerpt_2026-12-28.log`
  (01:00 run: xr=True sync fires, RuntimeUtilities ×1, orphan-log evidence)

## Resource map (expert access)
- Game: `C:\Users\User\Desktop\Docker_Containers\Lunar` (IL2CPP; BepInEx 6 be.697)
- Live log: `Lunar/BepInEx/LogOutput.log` (overwritten each run; archive excerpts here)
- IL2CPP dump: `Lunar_VR_Work/dump_full/dump.cs` (+ `il2cpp.h`, `stringliteral.json`)
- Config: `Lunar/BepInEx/config/lunar.i18n.cfg` (`dialogDebug=true` already on)
- Build: `cd lunar_i18n/work/i18nmod && dotnet build -c Release`
  → deploy `bin/Release/netstandard2.1/LunarI18n.dll` → `Lunar/BepInEx/plugins/`
- Bundle facts (encrypted, hashed names): mapping in
  `lunar_i18n/tools/reconstruct_raws.py`; `extrapatch_xr` bundle is NOT on disk
  (7 files = common, commonr18, vol1, title, freecamera + 2 non-bundle)
- Crypto/keydump: `lunar_i18n/work/keydump/` (passwords incl. DLC map)

## Doctrine
On IL2CPP, never ship a new carrier (MonoBehaviour, prefix tick, reflection field)
without a heartbeat log at creation + first success/failure. "Silence" is not
evidence of absence. Gates that can fail silently (stereoEnabled, GetField,
TypeByName lazy wrappers, orphan ManualLogSource) must each log their exit
reason, throttled.