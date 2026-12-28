# Lunar VR dialog head-follow — expert repo (VR-only content)

Problem: conversation UI (pink frame + text) is placed ONCE by vanilla and stays
fixed in VR; patch must smoothly camera-follow (damped, lazy cone, no snap, no
clipping). Read `vr_dialog_patch_dump/README_EXPERT.md` for suspect ranks and
`vr_dialog_patch_dump/FLIPXR_AND_XR_GATE.md` for how the game's XR flag is forced.

**EXPERT ENTRY POINT: read `PROBLEM_STATEMENT.md` first** — the numbered issue
set (P1–P8) with symptoms, causes, shipped fixes, and open questions.

## LIVE STATUS (2026-12-28, post-11:24 build) — read this second

Head-follow WORKS in VR and desktop-test mode. Current architecture + open
issues live in `vr_dialog_patch_dump/README_EXPERT.md` § "Current status & open
issues". Headline state:
- Carriers: SyncToCharacter* prefix (vanilla suppressed), EncrypterCore.Update
  postfix, 300 ms binder poll; wall-clock throttles only.
- 3 stacked NotificationManager instances weld via shared static pose
  (50 ms publish window); attach gated on activeInHierarchy + re-snap.
- Lazy cone half-angle now 55° (110° total, VR H-FOV parity); FollowK=6 ease.
- Desktop test flags: dialogForceFollow / dialogWorldSpaceForce / debugFreeCam
  (free-cam = InputSystem devices, ` toggle, default-inactive).
- Facing fix: TMP children opposing camera get 180° Y flip at snap.
- Perf: per-frame hard snap removed; snap/LogHierarchy throttled to change-or-1Hz;
  harmonize/dump one-shot HashSets.
- KNOWN RESIDUALS: notificationAnimator local-pose writes (jitter → disable
  Animator on driven rect), 50 ms window authorship micro-jitter, dialogDebug
  1 Hz line volume.

## Historical (2026-12-28, post-01:12 run)

### 01:12 run — FIRST fully-visible telemetry run. Verdict + expert ask:
```
poll hb xr=True cams=4 insts=0..3 :: [Main Camera stereo=True type=Game active=True] …
poll exit: conversationRect field null
sync prefix: inst=Popup Notification 1 type=ConversationUIRectXController rf=False rectVal=FIELD-NOT-FOUND
```
- XR gate: **SOLVED** — `Main Camera stereo=True` (SafeStereo works once VR is up);
  `insts` climbs 0→3 (Start-postfix registration works); `xr=False` only on the
  pre-VR title-screen heartbeat (expected).
- **Remaining blocker, now named:** `conversationRect` is NOT resolvable as a
  `FieldInfo` on the il2cpp interop wrapper — plain `GetField` AND
  `AccessTools.Field` both return null, while `dump.cs` proves the field exists
  (`private RectTransform conversationRect; // 0x20`, TypeDefIndex 1694).
- **Hypothesis (high confidence):** Il2CppInterop wrapper types expose private
  instance fields as **properties** (`prop:<name>` accessors) plus
  `NativeFieldInfoPtr_<name>` IntPtr metadata pointers — our own 01:00 identity
  dump shows exactly this shape on EventStateBehaviour
  (`NativeFieldInfoPtr_Conv … prop:Conv prop:ConvRoute2`). So
  `GetProperty("conversationRect")` / `AccessTools.Property` should resolve it;
  worst case a raw IL2CPP offset read at 0x20 via the object pointer.
- **Fix shipped in the deployed dll (awaiting expert review):**
  `Plugin.ResolveFieldOrProp(type, inst, name)` — FieldInfo → AccessTools.Field →
  PropertyInfo → AccessTools.Property — now used by `DialogXrPrefix`,
  `PollStatic._f2` (now `MemberInfo` + `MemberGet` helper), binder `_rectF`, and
  the dossier `rootCanvas` read. Diagnosis line upgraded to
  `sync prefix: … access=field|prop|NONE rectVal=…`.
- **Expert ask:** confirm the property-route assumption against Il2CppInterop
  wrapper generation (or vet the raw-0x20 fallback design) BEFORE the next run,
  or advise an alternative (e.g. `Il2CppInterop.Runtime` native field access).
  If `access=prop` appears and `rectVal` is a RectTransform name → attach proceeds
  and the dossier/follow lines take over; if `access=NONE` persists → go straight
  to raw offset 0x20 read (don't iterate reflection flags).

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

RESOLVED SINCE 01:00 (kept for the record):
- All `DialogHeadFollow` telemetry was VOID until the 01:00 build: `_log` was
  `new ManualLogSource(...)` (orphan in BepInEx 6 — never attached to the log
  manager). Fixed to `Logger.CreateLogSource("LunarI18n")`. Every heartbeat /
  exit / attach / snap / follow line from DialogHeadFollow.cs is now visible
  (01:12 run proves it: `poll hb` / `poll exit` / `sync prefix` all print).
- XR gate blindness fixed via `GameDataStore.XRSubsystemsStarted/.XR` props +
  working `stereoEnabled` in-VR; RuntimeUtilities lookup one-shot (1 warning/run).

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
  (01:00 run: xr=True sync fires, RuntimeUtilities ×1, orphan-log evidence) +
  `runtime_dialog_log_excerpt_2026-12-28_0112.log` (01:12 run: FULL telemetry —
  gate solved, `FIELD-NOT-FOUND` verdict, insts 0→3)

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

## i18n side-fix (01:26 build, same dll): the 解放条件 case
Scene-select header 解放条件 stayed JP on first display and only registered after a
few UI switches. Two mechanisms, both fixed in `Plugin.cs`:
1. **Stale identity gate:** `FreshTranslate`'s ExpectedJp fragment-gate runs BEFORE
   exact lookup; `ExpectedJp` is never cleared outside conversations. Any UI frame
   that is a strict prefix of the last node line got silently returned-as-JP (no
   LogMiss — the gate returns before TranslateOne). match_log proof: single
   `IN: 解放条件 / OUT: 解放条件`, zero `IN→OUT: Unlock Conditions` entries ever.
   Fix: gate condition now requires `!Map.ContainsKey(stripped)` — a complete
   catalog key always wins over the stale-node gate.
2. **Baked-label sweep gap:** serialized `m_text` never trips `set_text`; the
   ScanTexts sweep only ran every 120 setter calls (rare on static screens).
   Fix: throttled (~5 s) ScanTexts rider on `EncrypterCore.Update` postfix.
   (`SceneManager.sceneLoaded` is an interop UnityAction<> field — += fails to
   compile; the rider covers first-display instead.) Also fixed: `_pairsLoaded`
   was never initialized → spurious "pairs reloaded" on first sweep.
Expert ask: confirm no regression on the vertical-text `<rotate>` append path —
the exact-key bypass only fires when the frame IS a whole key, so proportional
fragments still route through the gate.

## Doctrine
On IL2CPP, never ship a new carrier (MonoBehaviour, prefix tick, reflection field)
without a heartbeat log at creation + first success/failure. "Silence" is not
evidence of absence. Gates that can fail silently (stereoEnabled, GetField,
TypeByName lazy wrappers, orphan ManualLogSource) must each log their exit
reason, throttled.