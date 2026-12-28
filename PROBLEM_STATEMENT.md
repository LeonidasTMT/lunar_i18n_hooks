# Lunar VR dialog head-follow — PROBLEM STATEMENT (11:24 build, 2026-12-28)

Read this FIRST. Everything below is the live issue set the expert is asked to
attack. Evidence trail: `vr_dialog_patch_dump/runtime_dialog_log_excerpt*.log`
(01:12 → 11:20), screenshot timeline 09:51 → 11:17 (owner desktop), dump.cs refs
from `Lunar_VR_Work/dump_full/dump.cs`.

Stack facts that constrain every fix:
- IL2CPP + Il2CppInterop: private fields surface as PROPERTIES on wrapper types
  (`ResolveFieldOrProp` chain); `Canvas.root` does not exist (parent-walk
  `RootName` helper used); injected MonoBehaviours may never receive
  `OnEnable` (Active list filled at attach, never lifecycle).
- `UnityEngine.Time.*` does not advance inside Harmony DMD trampoline contexts →
  ALL throttles use wall clock (`Stopwatch.GetTimestamp`, `Ms()`).
- Execution mechanisms (expert-audited 11:30 — do NOT assume all pump tracking):
  | Mechanism | What it does |
  | `SyncToCharacter*` prefix | pumps followers + polls controllers |
  | `TMP_Text.set_text` prefix | pumps followers + polls controllers |
  | `EncrypterCore.Update` postfix | free-cam tick + throttled text scan |
  | `DialogFollowBinder.Update()` | maintenance poll (injected Update NOT proven) |
  | `PollMaintenance()` | invoked from the text setter, not independently |
  | `KeepAliveTick()` | InvokeRepeating; movement path no longer recurses into vanilla |
  Wall-clock throttles everywhere (Time.* dead in DMD trampolines).
- Conversation UI = stacked `NotificationManager` items: three
  `ConversationUIRectXController` instances ("Popup Notification 1/2/3"),
  rect children = Shadow / Background(pink box) / Icon / Title / Description(text).
  Box and text are siblings UNDER one rect → rigid drive welds them; desync is
  inter-instance, not intra-instance.

---

## P1 — Box vs text desync (stacked instances)  [FIX SHIPPED, VR VERIFY PENDING]
Symptom: pink box and text render at different poses/rotations (one mirrored,
offset a few cm) — screenshots 09:51, 10:31, 10:40, 11:01.
Cause: each of the 3 instances ran its own follower with independent lazy-cone
`_anchorFwd` damping + per-frame snap ordering → visible box (instance A) and
visible text (instance B) landed at slightly different poses.
Fix: shared static pose weld — expert 11:30 replaced the 50 ms window (it
imposed a ~20 Hz update ceiling) with PER-PUMP-CYCLE authorship: `Pump()`
increments `_pumpCycle`; first follower publishes `_sharedPos/_sharedRot` for
the cycle, rest copy verbatim. ActiveInHierarchy gate + re-snap on re-activation.
Stacking offsets: deliberately NOT preserved — only one instance is visible at
a time (active gate), so a single welded pose is the correct visual; if the
game ever shows two stacked items simultaneously, revisit with base-pose +
per-instance offsets.
Open questions:
- Is the 50 ms time-window the right authorship model, or should the FIRST
  Active-list member be authoritative per frame? (micro-jitter if two publish
  within the window)
- Two simultaneously-active stacked items: weld makes them occupy one pose —
  desired (single dialog) or should stacking offsets be preserved?

## P2 — Mirrored / inverted text in world space  [FIX SHIPPED, VERIFY]
Symptom: text reads from its back face (mirrored/180° flipped) while box reads
fine — box quad is symmetric, single-sided TMP is not.
Cause: world-space conversion exposes authored local rotations; text plane
normal opposed the box front.
Fix: at snap, any TMP child whose world forward opposes the camera gets a 180°
Y localRotation flip; PLUS 2 Hz `FixFacingRecheck` from Step (expert: the fix
must survive notification animations / hide-reactivate / next line, so it can
no longer be snap-time-only). Test matrix: after attach, after animation
completes, after reactivation, after next line.
Open questions:
- Nested per-popup canvases may carry their own rotations that harmonize does
  NOT normalize (it flattens scale/mode only). Should `HarmonizeCanvases` also
  zero nested localRotations, or is per-TMP facing check sufficient?
- Flip is one-shot at snap; if the game re-parents or re-poses later, does the
  flip stick? (re-snap re-runs it, so probably yes)

## P3 — Performance hit  [MITIGATED, MEASURE]
Symptom: frame-time regression reported after 10:54 patch.
Causes (all fixed in 11:21/11:24):
- per-frame `InitializeAndSnap` ×3 instances (prefix + AttachDialogFollower)
- log flood: 15,059 `snap OK` + 10,965 `hierarchy rect` + 5,484 attach lines
  through BepInEx's synchronous writer
- `HarmonizeCanvases`/`DumpCanvases` (`FindObjectsOfTypeAll<Canvas>`) reachable
  per-frame before one-shot HashSets.
Fix: hard snap removed (Pump/Step lazy-cone owns placement); snap/LogHierarchy
throttled to >5 mm/0.5° change else 1 Hz; harmonize/dump HashSet one-shot;
redundant second InitializeAndSnap in the poll attach path removed (expert P3).
NOT yet claimed recovered: on-device frame-time measurement still required.
Open questions:
- Confirm FPS recovery on-device; if still heavy, profile `CollectMoves`
  (2-level ancestor GetComponentsInChildren) and the 1 Hz dossier volume
  (consider a second flag to gate dossier in release).

## P4 — Desktop ≠ VR parity  [OWNER DECISION 11:30: UNNECESSARY — DROPPED]
Symptom: on flat display the conversation canvas is ScreenSpaceOverlay; world
placement is a no-op, so desktop testing lied about VR behavior.
Fix: `dialogWorldSpaceForce` flips Conv canvas → WorldSpace + rescales
pixel-authored root to ~0.7 m; `HarmonizeCanvases` flattens nested canvases
(scale=1, overlay→WorldSpace, conv-named foreign roots welded under driven root).
NOTE: game itself already flips WorldSpace in some runs (0 "forced" logs at 11:01)
— ForceWorldCanvas early-returns then; harmonize still runs one-shot.
Decision: owner ruled desktop parity UNNECESSARY (11:30). The WorldSpace force
+ harmonize code stays behind `dialogWorldSpaceForce` (default false, cfg now
false) as dead-weight debug; expert effort should NOT target parity. Desktop
visuals will diverge from VR by design; judge VR-only.

Open questions (VR-only):
- Should VR path also run harmonize (nested canvas scale may differ in VR)?
- Desktop free-cam: legacy Input Manager is disabled in this build; test cam
  uses `UnityEngine.InputSystem.Keyboard/Mouse.current` direct reads. Keep?

## P5 — Scene props (bed) riding the follower  [FIXED]
Cause: P4 sibling/OverlapSphere capture grabbed bed Renderers (~2–3 m bounds
passed an early 4 m cap).
Fix: `IsSceneProp` = Renderer with NO Canvas ancestor is a scene prop (dialog
visuals live under Canvas); applied in ancestor scan + collider walk.

## P6 — Follow feel / cone width  [TUNED, VERIFY]
`dialogConeDeg` is a HALF-angle (`Vector3.Angle(anchor, camFwd) > ConeDeg`
recenters). Was 35 (too narrow for ~110° H-FOV headsets); now 55 = 110° total.
FollowK=6 exponential ease after cone exit. Verify in headset: no oscillation,
no visible glide-start lag at cone edge.

## P9 — Recursive vanilla-placement invocation  [FIXED 11:30, expert find]
`StepBodyReal` called `TryVanillaPlacement()` which reflects-invokes the
HARMONY-PATCHED `SyncToCharacter*`; the prefix returns false (original body
skipped) yet `Invoke()` returns normally → follower believed vanilla succeeded
and skipped its own movement math (silent no-follow frames whenever
ConvController was set).
Fix: removed from the continuous path; follower now owns placement unconditionally
(method kept for one-shot reference use only).

## P10 — GetField-only camera resolution  [FIXED 11:30, expert find]
`CamFromController()` used `GetField` exclusively for xrCamera/worldCamera;
il2cpp wrappers expose those as PROPERTIES (same trap as conversationRect),
falling back to "first stereo camera" which is not guaranteed to be the HMD.
Fix: `Plugin.ResolveFieldOrProp` (field→property chain) reused here.

## P7 — Game-side writers that can fight us  [MONITOR]
- `NotificationManager.StartNotification` coroutine + `notificationAnimator`
  write LOCAL poses on the active item after our world writes → potential
  slide-back/jitter. Expert directive: do NOT blanket-disable the Animator yet
  — first establish which channels it animates (scale/alpha/visibility = keep;
  position/rotation = isolate or disable conflicting writer).
- Vanilla `SyncToCharacter*` is suppressed (prefix `return false`) only while
  `IsXrActive()` (ForceFollow short-circuits on desktop). If suppression ever
  lapses mid-dialog, the rect snaps back to the character anchor.

## P8 — Test/infra notes for the expert
- Offline math suite: `vr_dialog_patch_dump/offline_follow_tests.py` (ALL PASS,
  cone constant 55).
- On-device matrix (fresh launch each): VR (all desktop flags OFF) / desktop
  (flags ON + `` fly cam) / scene-select cursor free until `` pressed.
- Config: `BepInEx/config/lunar.i18n.cfg` `[dialog]` — dialogDistance 0.9,
  dialogHeightBias 0.05, dialogFollowK 6, dialogConeDeg 55, dialogPitchBlend
  0.15, dialogDebug true, dialogForceFollow/dialogWorldSpaceForce/debugFreeCam
  (MUST be false for VR/real gameplay).
- The expert's highest-value reviews: P1 authorship model, P2 nested-canvas
  rotation, P3 residual profile, P7 writer suppression guarantees.
## P11 — Per-line spawned text escapes one-shot capture  [FIXED 11:58]
NotificationManager SPAWNS a fresh Description TMP per notification line;
CollectMoves ran once at attach (before the line's text existed) → the text
never entered _moves and stayed at the game anchor while the box followed
(screenshot 11:56). Fix: RefreshMoves() 1 Hz ancestor TMP scan adds unseen
text to _moves; FixFacingRecheck extended to _moves entries (spawned text is
a sibling of the rect, not a child).

## P12 — Overlay canvas discards world writes  [FIXED 12:35, log-proven]
12:29 run log: rectPos pinned at the layout anchor while cone swept 5→54°,
dist≈2.0 (layout distance, not 0.9) despite Step computing a valid
cam+anchor*0.9 target every keepalive tick. Root cause: with
dialogWorldSpaceForce=false the conv canvas stayed ScreenSpaceOverlay; an
overlay canvas recomputes child world poses from its layout each frame and
silently overwrites SetPositionAndRotation. The 11:24 "followed the head"
behavior only existed because the flip was ON then; VR is unaffected because
the game flips its own canvas (ForceWorldCanvas early-returns).
Fix: ForceWorldCanvas + rigid retarget + harmonize now UNCONDITIONAL at
attach; the flag only gates debug extras (DumpCanvases/forced log).
