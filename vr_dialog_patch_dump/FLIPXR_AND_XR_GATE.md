# How the game's XR gets enabled — FlipXR + ExtraPatch_XR gate

Authoritative mechanics for `GameDataStore.ExtraPatch_XR`, verified against
`dump.cs` (TypeDefIndex 1767) and live logs (2026-12-27/28). Read this before
touching anything XR-related — two independent layers force the flag.

## 1. The gate (game side)
- `GameDataStore` (MonoBehaviour, dump.cs ~L161686) holds the extra-patch flags:
  `ExtraPatchChecked` 0x40, `ExtraPatch_Debug` 0x41, `ExtraPatch_FreeCamera` 0x42,
  … **`ExtraPatch_XR` 0x48**, `ExtraPatch_Custom` 0x4E — all `public static bool`.
  `ExtraPatch_XR` is ALSO exposed as a property (`FlipXR member PROP Boolean
  ExtraPatch_XR`) — the il2cpp interop wrapper may surface only the property, so
  reflection code must try field AND property (plain `GetField` missed it once:
  `[xr] ExtraPatch_XR field not found`, 01:00 log line 1269).
- XR init lives in the coroutine `GameDataStore.<LateStart>d__46` (TypeDefIndex 1766):
  fields `XRManagerSettings <manager>5__2`, `initTimeout`, `initRoutine`,
  `initStartTime`. It checks `ExtraPatch_XR` and logs one of THREE desktop-fallback
  exits (all present in `stringliteral.json`):
  1. `XR initialization skipped because ExtraPatch_XR is disabled. Launching in desktop mode.`
  2. `XR initialization timed out. Launching in desktop mode.`
  3. `XR manager is not available. Launching in desktop mode.`
  Plus `XR Initialization failed, will try to restart xr periodically.` (retry path).
- Normal setter: the optional **`extrapatch_xr` content bundle** (DLC-style; same
  family as `extrapatch_freecamera` … `extrapatch_custom`). That bundle is **NOT
  present** in this install: `StreamingAssets/StandaloneWindows64` holds exactly
  7 hashed files = `common`(-1441731759), `commonr18`(-1651898362),
  `sceneresourcesvol1`(-1190432565), `sceneresourcestitle`(66086011),
  `extrapatch_freecamera`(-1211565434) + 2 small non-bundle files
  (-1488405969, 1582260102 — do not decrypt to "Unity" with any captured
  password). Name→hash mapping: `lunar_i18n/tools/reconstruct_raws.py`.
  Bundles are AES-encrypted (IKA9nt EncrypterCore); passwords in
  `lunar_i18n/work/keydump/keydump.txt` (+ DLC additional-map).

## 2. Layer 1 — LunarDump.dll `FlipXR` (PRIMARY, proven)
`Lunar/BepInEx/plugins/LunarDump.dll` → `Plugin.EnsureExtraPatches()`:
- Sweeps `IKA9nt.Encrypter.EncrypterCore` Load/LoadAsync sites to force-load extra
  patch bundles at boot. Several sweep targets throw benign Harmony IL errors
  (stale param names: `labelName` not found on `LoadScene/LoadSceneAsync`,
  `__method does not contain a valid index` on the async/Android variants) —
  logged as `ERR: sweep …` but harmless; the sweep continues.
- Then `FlipXR`: enumerates GameDataStore members (log shows
  `NativeFieldInfoPtr_ExtraPatch_XR static=True`, `PROP Boolean ExtraPatch_XR`,
  plus `XR`, `XRChecked`, `XR_INIT_TIMEOUT_SECONDS`, `XRSubsystemsStarted`,
  `XRShutdownInProgress`, `ShutdownXR`) and sets the flag:
  `[Info: LunarDump] FlipXR: ExtraPatch_XR False -> True`
  (00:34 log line 1082 — BEFORE dialog hooks at 1396, BEFORE XR init).
- Result: the game's LateStart gate sees true → OpenXR initializes → real stereo
  VR (user plays in VR; SteamVR is the registered OpenXR runtime).

## 3. Layer 2 — LunarI18n `EnsureXrFlag` (SECONDARY, belt-and-suspenders)
`Plugin.TryPatchXrGate()` (Load + every-10th-set_text retry):
- Harmony prefix on `GameDataStore.AwakeBase/Awake/Start/LateStart` → `XrGatePrefix`.
- `EnsureXrFlag()` (also called from `DialogFollowBinder.PollStatic` every poll):
  cached lookup of `ExtraPatch_XR` — field first (`GetField` Public|NonPublic|Static,
  then `AccessTools.Field`), property fallback (`GetProperty`/`AccessTools.Property`,
  also used to WRITE when only the property resolves). Idempotent: writes only
  while the flag reads false. Logs `[xr] GameDataStore.ExtraPatch_XR (prop) forced
  true` or a one-shot warning if neither field nor property exists.
- Purpose: cover the case where LunarDump is absent/disabled, or the game's own
  bundle-presence check resets the flag after FlipXR.

## 4. Why the mod's XR DETECTION needed its own fix (separate from the flag)
Even with the flag true and real OpenXR stereo running, `IsXrActive()` was blind:
- `Camera.stereoEnabled` — not reporting at gate-check time in this stack.
- `CameraType.VR` — EDITOR-only flag; a player build renders `CameraType.Game`.
- `RuntimeUtilities.isVREnabled` (URP internal, dump TypeDefIndex 11059) —
  `AccessTools.TypeByName("RuntimeUtilities")` FAILS here: Harmony's fallback
  assembly scan enumerates `UnityEngine.CoreModule`, whose type list is poisoned
  by `LightProbesQueryDisposeJob … format is invalid` (TypeLoadException walls
  spamming LogOutput). One-shot guard now prevents ×77 repeat scans.
- FIX (deployed): `IsXrActive()` additionally reads the game's OWN state —
  `GameDataStore.XRSubsystemsStarted` / `GameDataStore.XR` (static bool props,
  same member sweep FlipXR enumerated). Game-type `TypeByName` resolves fine
  (proven: ConversationUIRectXController + ScenarioController hooks install).
  Evidence it works: 01:00 log `sync hook fired … xr=True` ×13.

## Gotchas that bit us (do not re-learn the hard way)
1. `new ManualLogSource("LunarI18n")` is an ORPHAN in BepInEx 6 — never attached
   to the log manager; every line void. Use `Logger.CreateLogSource`.
2. `Time.deltaTime/unscaledTime/frameCount` do not advance inside the DMD
   trampoline context — all follow clocks are `Stopwatch.GetTimestamp()` based.
3. Injected MonoBehaviours' `Update()` is NOT pumped by Unity in this domain —
   carrier ticks come from the `set_text` prefix and the Sync* prefixes only.
4. il2cpp interop types can hide private static fields/properties from plain
   `GetField`/`GetProperty` — always fall back to `AccessTools.Field/Property`.
5. The game's dialog controllers are named `Popup Notification 1..3` (that is the
   `ConversationUIRectXController` instance name in `sync hook fired` lines).
6. **il2cpp interop wrapper types do NOT expose private instance fields as
   `FieldInfo`** — 01:12-run proof: `GetField("conversationRect")` and
   `AccessTools.Field` BOTH null (`rf=False rectVal=FIELD-NOT-FOUND`) on
   `ConversationUIRectXController`, while dump.cs shows the field at 0x20.
   Wrappers surface fields as properties (`prop:<name>`) +
   `NativeFieldInfoPtr_<name>` IntPtr metadata (see the 01:00 identity member
   dump). Resolution order in code: FieldInfo → AccessTools.Field →
   PropertyInfo → AccessTools.Property (`Plugin.ResolveFieldOrProp`);
   fallback of last resort = raw IL2CPP offset read at 0x20.