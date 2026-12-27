# Lunar VR dialog head-follow — expert repo (VR-only content)

Problem: conversation UI (pink frame + text) is placed ONCE by vanilla and stays
fixed in VR; patch must smoothly camera-follow (damped, lazy cone, no snap, no
clipping). Current state: hooks fire, instances register, but the follower has
never been observed attaching — the carrier/telemetry stack itself was broken in
stages; all now instrumented on a wall clock. Read `vr_dialog_patch_dump/README_EXPERT.md`
for suspect ranks; this README carries the attempt timeline.

## Attempt timeline (what was tried, what failed, evidence)
- **v2.9** prefix→false on `SyncToCharacterWorldXR/ScreenX`, follower on controller
  GameObject. FAILED: prefix never fired in VR (placement runs via coroutine/Start
  path) and follower moved the controller transform, not `conversationRect`.
- **v3.0** follower drives private `conversationRect` via reflection. FAILED silent:
  `TypeByName` null at Load (lazy IL2CPP wrapper) ⇒ whole dialog hook block skipped.
- **v3.1** scene-walk binder for instances. FAILED silent: Start-postfix never
  installed (same lazy-type issue).
- **v3.2/3.3** `TryPatchConvHooks` lazy retry on identity-patch cadence. Hooks then
  FIRE (evidence: `conv hooks installed via lazy retry`, `controller instance
  registered` ×3) but still no attach.
- **v3.4** attach log via `Debug.Log` — INVISIBLE in IL2CPP LogOutput (0 lines).
- **v3.5** expert round 1: `ClassInjector.RegisterTypeInIl2Cpp` (log had shown
  `TypeInitializationException: MethodInfoStoreGeneric_AddComponent_Public_T_0`1`
  killing `AddComponent<T>`), unified rect-only `AttachDialogFollower`,
  `stereoEnabled` XR gate, `ResolveCam` stereo-first. Registration ✓ hooks ✓
  instances ✓ — but injected MonoBehaviours' `Update()` NOT pumped (no binder ticks).
- **v3.6** telemetry into binder `Update()` — DEAD CODE (not pumped).
- **v3.7** carrier-independent: static `Poll` + frame-guarded `Pump` driven from the
  proven TranslateText setter tick. Still silent.
- **v3.8** NRE hardening: 21:17 log proved `NullReferenceException at PollStatic()`
  thrown through the prefix → truncated EN lines (53 trampoline errors). try/catch
  + guarded GetField/GetValue. Translation regression FIXED; attach still silent.
- **v3.9** exit telemetry + one-shot camera census (`stereo=…,type=…`).
- **v3.10** 21:33 run: dll strings present yet census/exit/dossier ALL absent ⇒
  Poll/Pump throwing into the blanket catch (swallowed).
- **v3.11** `SafeStereo` per-field try; `DiagErr` names swallowed throws; no-rect tick.
- **v3.12** gate += `RuntimeUtilities.isVREnabled` (dump TypeDefIndex 11059) +
  `CameraType.VR` fallback.
- **v3.13 (current)** 21:42 run: tick block AFTER Poll/Pump prints (LogConvState,
  instance registration) while Poll/Pump stay silent ⇒ `Time.deltaTime/
  unscaledTime/frameCount` DO NOT ADVANCE inside the DMD trampoline; all
  accumulators/gates frozen at 0. ALL clocks now `Stopwatch.GetTimestamp()`;
  Step re-guard 8 ms; dt from wall clock.

## Next-run expected lines (no silence by construction)
1 `cam census: <cam>(stereo=…,type=…)`  (unthrottled, >3 s wall clock)
2 `poll exit: <gate>` OR `dossier rect=… renderMode=… children=…`
3 `poll attached follower…` + 1 Hz `follow rect=… rectPos=… camPos=… dist=…`
If census prints and then a named exit: apply the one-line gate/interop fix.
If follow prints and visual stays static: renderMode/children decide
`WorldSpace` force vs visual-root widen.

## File map
- `ConversationUIRectXController_full.cs` — vanilla class (field offsets, rotation
  helpers, coroutine d__27)
- `Plugin.cs` — Harmony wiring, prefixes, `AttachDialogFollower`, `IsXrActive`
  (stereo | VR-type | isVREnabled), `DiagErr`, setter tick carrier
- `DialogHeadFollow.cs` — follower `Step/Pump` (wall clock), `DialogFollowBinder`
  (static `Poll` + Update), `SafeStereo`, dossier/exit/census telemetry
- `NOTES.md`, `VR_DIALOG_PATCH.md`, `README_EXPERT.md` — doctrine + design + suspects
- `runtime_dialog_log_excerpt.log` — latest run (21:42) filtered evidence
- `i18nmod.csproj` — build refs (UIModule added)
