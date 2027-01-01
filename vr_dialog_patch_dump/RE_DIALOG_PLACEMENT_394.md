# RE_DIALOG_PLACEMENT_394 — dialog placement + occlusion behavior, build 3.9.4 (owner-approved baseline)

Date: 2027-01-01 (static-analysis pass; game NOT running)
Mode: DOCUMENTATION + PROPOSAL. No mod source, no dll, no log was modified.
Owner-approved baseline: **v3.9.4**, dll md5 `a796432f2f1a57dad78a7ae491ed684e`
(deployed `Lunar/BepInEx/plugins/LunarI18n.dll`, md5 verified this pass;
CHANGELOG.md "Baseline revert decision (2027-01-01, owner)").

Artifacts of record (all read-only):
- Mod source (3.9.4): `lunar_i18n/work/i18nmod/DialogHeadFollow.cs` (1483 ln),
  `.../Plugin.cs` (2193 ln). Mirror identity verified: both files are
  byte-identical (modulo CRLF) to `vr_dialog_patch_dump/` mirrors AND to the
  git tree at hooks commit `2187426` (the commit that shipped the 3.9.4 dll)
  — `diff --strip-trailing-cr` empty for both files.
- Deployed binary: `Lunar/BepInEx/plugins/LunarI18n.dll` md5 `a796432f…`,
  decompiled this pass with `ilspycmd 9.1.0` → `DialogXrPrefix`,
  `AttachDialogFollower`, `ReadCharAnchor`, `NeutralizeInnerRot` all match the
  source exactly (call order included). Source == binary for every method cited.
- Game dump: `Lunar_VR_Work/dump_full/dump.cs` (713,771 ln, Cpp2IL-style).
  `ConversationUIRectXController` at dump.cs:159753-159888.
- Prior forensics (facts, loaded per method order):
  `RE_AUDIT_wiring_vs_game_source.md` (Q1-Q7), `REVIEW_sidehug_occlusion_2026-12-31.md`
  (C1-C6, against 3.8.2 — mechanism-identical for the cited methods),
  `CHANGELOG.md` rows 3.9.0-3.9.11 + baseline-revert decision, `DIALOG_BEHAVIOR_LEDGER.md`.
- Game log: `Lunar/BepInEx/LogOutput.log` (17,515 ln), the 3.9.4 session.

---

## 1. Overview

The dialog rect ("Popup Notification N", a WorldSpace canvas rect under a shared
"Canvas - Conv" root, parent "Conv") is placed by an injected managed
`DialogHeadFollow` MonoBehaviour. Vanilla XR placement
(`ConversationUIRectXController.SyncToCharacterWorldXR`, dump.cs:159855) is
**suppressed**: the Harmony prefix `Plugin.DialogXrPrefix` (Plugin.cs:2152-2178,
applied to both `SyncToCharacterWorldXR` and `SyncToCharacterScreenX` via
`TryPatchConvHooks`, Plugin.cs:2117-2137) pumps the follower and returns
`false`, so the native body never runs in XR (log-proven: 4 ×
"[dialog] sync hook fired … xr=True").

The follower's per-frame pipeline (StepBodyReal, DialogHeadFollow.cs:901-1181)
is: camera resolve → smoothed forward anchor → camera-forward park point →
SphereCast "gate" → park-before-hit → **SideHug** (lateral commit + dead occlusion
sweep) → 2-pass OverlapSphere push-out → damped lerp → SetPositionAndRotation →
debug log → **NeutralizeInnerRot** (throws every frame under IL2CPP, 2035×/session)
→ **ApplyMoves** (weld tail — starved by the throw).

State of the four systems in this session (all log-verified, §3):
1. Box positioning + side-hug: **WORKING** (owner-confirmed visible behavior).
2. Occlusion avoidance (BodyOcclusion sweep): **DEAD NO-OP** — CharAnchor null
   all session (§4). 0 `[occ]` lines is the signature.
3. Inner-rotation neutralization + weld tail: **DEAD** — InvalidCastException
   2035× (§5). Box still positions because SetPositionAndRotation precedes the
   throw; ApplyMoves never runs.
4. characterAnchor resolution: **NEVER RAN TO COMPLETION** — probe log sits
   after a throwing reflection read, and the only error sink (DiagErr) has an
   inverted throttle that can never fire after boot (§6). 0 probe lines.

---

## 2. Placement pipeline, step-by-step (source map)

Carrier/pump: `Plugin` setter-pump (Plugin.cs:588 `DialogHeadFollow.Pump(0.016f,"setter")`),
`DialogHeadFollow.LateUpdate` (DHF:896-899 `Step(0.016f,"late")`), prefix pump
(Plugin.cs:2166, carrier "syncXR"), `KeepAliveTick` InvokeRepeating (never starts
in this session — see §5 blast radius). Step is throttled to 125 Hz per instance
(DHF:323-345 Step; throttle `num - _lastStepMs >= 8`).

| # | Stage | Source (DialogHeadFollow.cs unless noted) | Mechanism |
|---|-------|-------------------------------------------|-----------|
| 0 | Attach | Plugin.cs:2068-2104 `AttachDialogFollower(rect, ctrl)`; called from prefix (2172, ctrl=__instance) and binder PollStatic/Update (DHF:1367/1473, 1-arg, ctrl=null) | Adds injected component; `CharAnchor = ctrl != null ? ReadCharAnchor(ctrl) : (CharAnchor ?? ResolveCharAnchor(rect))` (2078); snap; Active-list registration |
| 1 | Camera | DHF `ResolveCam` (799-835) / `CamFromController` (~860-895) | stereo camera → controller `xrCamera`/`worldCamera` fields → Camera.main → any active |
| 2 | Forward anchor | StepBodyReal 1054-1063: `_anchorFwd` Slerps toward cam-forward only past `ConeDeg=35°` (DHF:48) | hysteresis on facing |
| 3 | Park target | 1064 (recomputed 1078): `val3 = camPos + _anchorFwd*Distance(0.9) + up*HeightBias(0.05)` | camera-forward point |
| 4 | Gate (SphereCast) | **1081**: `Physics.SphereCast(camPos+up*0.05, 0.22, _anchorFwd, out hit, 0.9, -1)`, excluding self/camera-child hits; **1082-1086**: CharAnchor-subtree exclusion (**dead — CharAnchor null**) | physics sweep; this is the `blocked=`/`hit=` telemetry source (§4.2) |
| 5 | Park-before-hit | **1089**: `val5 = hit.point - _anchorFwd*0.24` | 0.24 = radius+margin (ledger §1) |
| 6 | SideHug | **1091** → SideHug body **70-148**: anchor or view-relative side axis; camera-side commit with 0.15 deadband; FrontConeDeg=60 escape loop; CamMinDist=0.45 loop; **occlusion sweep 119-147 (dead, §4)** | lateral placement |
| 7 | Push-out | **1093-1131** (loop at 1093): 2× `Physics.OverlapSphereNonAlloc(val5, 0.22, HitBuffer[4])`; lateral-weighted (right×2, up×0.35) 0.32 m steps with `_commitDir` hysteresis (dot>0.25) | collider clearance |
| 8 | Smoothing/commit | **1157-1169** (`IL_04bc` label 1157; Lerp 1164; SetPositionAndRotation 1169): blocked→`val3=_lastAdjPos`; `Lerp(pos, target, 1-exp(-6dt))`; `Slerp(rot, LookRotation(_anchorFwd)→cam-forward @PitchBlend 0.15)`; `SetPositionAndRotation` | damped follow |
| 9 | Telemetry | **1171-1174**: `[dialog] follow … blocked=… hit=…` 1 Hz, DebugOn | log |
| 10 | NeutralizeInnerRot | **1179** → body **479-511**: foreach-enumerator over `own`, zeroes localRotation of "Conv"/"Popup" children | **throws every frame (§5)** |
| 11 | ApplyMoves (weld) | **1180** → body 514-535: repositions `_moves` visuals (TMP text/renderers OUTSIDE the rect, collected by CollectMoves 685-780 incl. 1.4 m OverlapSphere scan) | **starved by §5** |

Vanilla relationship: `TryVanillaPlacement` (DHF:837-871) reflectively re-invokes
`SyncToCharacterWorldXR` only when `ConvController != null && !SuppressVanilla`;
the prefix sets `SuppressVanilla=true` around its own pump and returns `false`
after attach, so vanilla placement is fully suppressed in XR (log: follower owns
the rect; 0 vanilla-placement artifacts in the log).

---

## 3. Log evidence — the 3.9.4 session (LogOutput.log, 17,515 lines)

All counts re-verified this pass (grep):

| Signal | Count | Lines / notes |
|---|---|---|
| Banner `Loading [Lunar I18n 3.9.4]` | **1** | line 29 — running-build proof (BepInPlugin attribute; 3.9.4 predates the BuildInfo banner added in 3.9.9) |
| `System.InvalidCastException … 'Il2CppSystem.Object' to 'UnityEngine.Transform'` | **2035** | 8729-17512; stack: `NeutralizeInnerRot(Transform)` ← `StepBodyReal` (2034 frames) / `InitializeAndSnap` (1) ← `Step` ← `Trampoline_VoidThisLunarI18n.DialogHeadFollowLateUpdate`. Log ENDS on this stack (session died still throwing) |
| `[dialog] follow …` | **33** | 8728…17451; `dist` range **0.47-1.10 m**; `blocked=1` ×23, `blocked=0` ×10; `hit=Head` ×19, `hit=Chest` ×4, `hit=-` ×10; carriers `setter`/`late` |
| `[gate] blocked by …` | **16** | ALL `Head layer=9 parent=Chest`, dist 0.6216-0.8639 m — the park SphereCast hitting the NPC's own head/chest colliders at close range |
| `[dialog] sync hook fired … xr=True` | **4** | 8649, 9428, 14141, 15217 — prefix fired, XR active |
| `[dialog] head-follow attached … anchor=` | **5** | ALL **anchor=NULL** (8664, 9445, 9764, 14158, 15234) |
| `[dialog] attach inst=` | **3** | 8694, 9791, 9992 (binder-path attaches; `_attachLogged` dedup) |
| `[occ]` | **0** | occlusion sweep never committed a candidate (§4) |
| `charAnchor probe` / `charAnchor` (any case) | **0** | anchor read never reached its log line (§6) |
| `AccessTools.Field: Could not find field … conversationRect` / `rootCanvas` | 6 / 5 | HarmonyX warnings proving `Type.GetField(name)` fails on the runtime interop type and the `AccessTools.Field` fallback is reached (ResolveFieldOrProp, Plugin.cs:1892-1905; DHF:1328/1432) — i.e. the runtime interop surface exposes these members as **property wrappers**, not fields (matches game_surface_3.2.0 audit: public property wrappers over native fields) |
| `AccessTools.Property … could not find` warnings | **0** | no property lookup ever warned — consistent with the property paths FINDING their members (see §6 mechanism analysis) |

Dossier facts (8693): `rect=Popup Notification 1 parent=Conv canvas=Canvas - Conv
renderMode=WorldSpace children=5 inst=ConversationUIRectXController` — the rect
has 5 children, which is why the NeutralizeInnerRot foreach reaches `.Current`
and throws every frame (§5).

---

## 4. Occlusion analysis

### 4.1 Hypothesis 1 — occlusion is a NO-OP because CharAnchor is null: **CONFIRMED**

Chain, with exact lines (DialogHeadFollow.cs):

1. `CharAnchor` is assigned ONLY at Plugin.cs:2078 (attach) and the in-place
   retry DHF:72 (`if (CharAnchor == null && LastCtrl != null) CharAnchor =
   Plugin.ReadCharAnchor(LastCtrl);`). `LastCtrl` is set ONLY at Plugin.cs:2173
   (prefix path, and only when `comp != null`).
2. This session every read attempt failed silently (§6): all 5 attach log lines
   read `anchor=NULL`; the DHF:72 retry calls the same broken `ReadCharAnchor`,
   which returns null (and never logs). **CharAnchor == null all session.**
3. `BodyOcclusion` (DHF:150-183) opens with:
   `if (rr == null || CharAnchor == null) return 0f;` (DHF:153) → **sc = 0 always**.
   The very next line `float h = CharAnchor.lossyScale.y > 0.1f ? … : 1.7f;`
   (DHF:154) — the 1.7f fallback is **dead code**: unreachable, because the
   gate returns before it whenever CharAnchor is null (and would NRE if reached
   with null — the ternary's true-branch deref is guarded only by the line-153 gate).
4. SideHug (DHF:119-147): `float sc = BodyOcclusion(...)` (121) → `best = sc = 0`;
   sweep loop `for (int tries = 1; tries <= 4 && best > 0f; tries++)` (128) —
   **condition false on entry, loop body never runs** → `bestTries = 0` →
   `if (bestTries > 0)` (139) false → **no `[occ]` log (141-144), no side flip,
   `target` stays the pre-occlusion hug point**. Exactly matches 0 `[occ]` lines.

So the v3.9.4 "occlusion lateral sweep" feature shipped in this baseline is
**inert**: it can never engage while CharAnchor is null, and CharAnchor is null
whenever the anchor read fails — which is every session to date (0 probe lines
ever recorded, 3.9.2→3.9.4).

### 4.2 Hypothesis 2 — the `blocked=`/`hit=` check is a DIFFERENT mechanism: **CONFIRMED**

`blocked=`/`hit=` come from the **park SphereCast gate** (DHF:1081-1089,
telemetry stored 1149-1155, logged 1173) — a physics sphere sweep
(r=0.22, len=Distance=0.9, layerMask=-1) from the headset. It is completely
independent of `BodyOcclusion`'s **analytic ray-vs-rect** test (DHF:155-182:
6 body samples `OccSamples` (head/eyes/chest/shoulders, DHF:185-190) projected
through the camera, local-space containment in the panel rect).

Why the gate detects "occlusion" (hit=Head/Chest) but drives no corrective
action beyond parking:
- The gate hit at 0.62-0.86 m IS the NPC's own body (layer 9, parent=Chest —
  16 `[gate]` lines). The CharAnchor-subtree exclusion meant to filter exactly
  this case (DHF:1082-1086, added 3.9.2) is **dead while CharAnchor is null**,
  so the follower "self-blocks" on its own NPC every close-range frame.
- The gate's only corrective actions: park 0.24 m before the hit (1089) and
  `_lastBlocked` state; then SideHug's *generic* lateral commit (camera-side
  deadband) and the push-out loop (1093+) still run — which is why the owner
  sees a correctly-placed box beside the NPC **without any occlusion logic
  contributing**. The occlusion-specific side-flip is the dead part (4.1).
- Net: detection exists (physics), avoidance-by-occlusion-score does not
  (analytic, starved of its body reference).

---

## 5. NeutralizeInnerRot exception analysis (hypothesis 3): CONFIRMED

**The method** (DHF:479-511; decompiled dll identical):
```csharp
IEnumerator enumerator = own.GetEnumerator();          // DHF:493
try {
    while (enumerator.MoveNext()) {
        Transform val = (Transform)enumerator.Current; // DHF:498  <-- THROWS
        ...
    }
} finally { if (enumerator is IDisposable d) d.Dispose(); }
```
`own` = the driven rect ("Popup Notification N", **5 children** — log dossier
8693). Under Il2CppInterop, `Transform`'s non-generic enumerator yields
`Il2CppSystem.Object` for `.Current`; the direct `(Transform)` cast cannot
unwrap it → `System.InvalidCastException: Unable to cast object of type
'Il2CppSystem.Object' to type 'UnityEngine.Transform'` on the **first** child.

**Log proof:** 2035 exceptions, first at line 8729 (one line after the first
follow line, 8728), last at 17512 (the log's final lines). Stacks:
`NeutralizeInnerRot` ← `StepBodyReal` (2034 frames) / `InitializeAndSnap` (1)
← `Step` ← `Trampoline_VoidThisLunarI18n.DialogHeadFollowLateUpdate`.
The throw is logged by Il2CppInterop ("not passing it to il2cpp") and does NOT
reach native; it aborts the managed frame.

**Blast radius (per call site):**
- `StepBodyReal` (the hot path, every ≤8 ms): order is
  `SetPositionAndRotation` (1169) → debug log (1173) → `NeutralizeInnerRot`
  (1179, **throws here**) → `ApplyMoves` (1180, **never runs**).
  ⇒ The box IS positioned and rotated every frame (owner-confirmed visible
  behavior), the follow telemetry IS emitted (that's why 33 follow lines exist),
  but: (a) child rotation neutralization ("Conv"/"Popup" children → identity)
  never happens; (b) the weld tail `ApplyMoves` — repositioning `_moves`
  visuals that live OUTSIDE the rect (TMP text / sibling popups under the shared
  "Canvas - Conv" root, collected by CollectMoves 685-780) — is **starved every
  frame**. In this session the visible result was still correct (owner), i.e.
  either `_moves` was empty/harmless or the un-repositioned visuals were
  already parented to the rect; the 3.9.10 session (changelog) showed the same
  throw "killing the weld tail → box unrotated" when _moves content mattered.
- `InitializeAndSnap` (347-...): `NeutralizeInnerRot` (before SetPositionAndRotation)
  throws → snap pose never applied, `_snapped` stays false, `ApplyMoves` skipped,
  and **`InvokeRepeating("KeepAliveTick")` never starts** (it is after the throw
  point). Pumping survives via LateUpdate + setter pump + prefix pump. One
  InitializeAndSnap stack frame is in the log (10001); exceptions caught by
  managed try/catch (e.g. Poll's) are never logged at all, so the true count of
  snap throws is unbounded but invisible.
- **Caller collateral (decisive in this session):** because the throw escapes
  `AttachDialogFollower` itself, every statement after the `InitializeAndSnap()`
  call in the attachers is skipped: PollStatic's `ConvController = convInstance`
  (DHF:1370) and its "poll attached" log; the prefix's `return false` at
  Plugin.cs:2176 (→ on prefix-path attaches the exception escapes the Harmony
  prefix instead of suppressing vanilla for that frame). The throw at line 1179
  is therefore not merely cosmetic — it cascaded into the dead TryVanillaPlacement
  path (§7.3) and the missing binder confirmations (§6.2).
- Carrier effect: the exception fires on whichever carrier wins the 8 ms throttle
  (log shows `setter` and `late`); the prefix's `syncXR` pump is also affected
  (its Step throws inside the prefix's try → caught by `DiagErr("syncPump")` —
  which never logs, §6).

**Known fix:** index-based child loop (CHANGELOG 3.9.10 row: "NeutralizeInnerRot
rewritten index-based"; candidate14 "interop enumerator cast fix"). Priority:
LOW per owner (cosmetic while the box still positions) — see §9.

---

## 6. charAnchor probe — why 0 probe lines (hypothesis 4): RESOLVED

### 6.1 What the game declares (dump-proven)

`dump.cs:159760`:
```csharp
[Tooltip("ワールド座標をスクリーンに投影する基準（キャラの頭など）")]  // "reference for
[SerializeField]                                                        //  projecting world
private Transform characterAnchor; // 0x28                               //  coords to screen
                                                                         //  (character's head etc.)
```
on `ConversationUIRectXController : MonoBehaviour` (dump.cs:159753). Two facts:
- It is a **`[SerializeField] private` field** → its value comes from
  **prefab/scene serialization (Inspector-set)**, not from any IL2CPP method
  body. The dump is metadata-only; there is no "native assignment" question here.
- The tooltip says it references the character's **head** — relevant to occlusion
  sample calibration (§8.4).

Whether the shipped prefab actually sets it is a **data question, decidable**:
fix the read path (6.3) and the probe reports `val=null` (never assigned in data)
vs `val=<Transform>` (assigned; read was the only problem). This replaces the
older "undecidable from the dump" framing, which was wrong: the dump decides the
member kind; only the scene data was (and still is) unknown — and the fixed
probe decides that too.

### 6.2 The mod's read path (source == deployed dll, decompile-verified)

`Plugin.ReadCharAnchor` (Plugin.cs:2033-2045):
```csharp
var m = AccessTools.Property(ctrl.GetType(), "characterAnchor");            // :2037
var f = ctrl.GetType().GetField("characterAnchor", Public|Instance);        // :2038  <-- Bug A
object v = m != null ? m.GetValue(ctrl, null) : (f != null ? f.GetValue(ctrl) : null); // :2039
Log.LogInfo("[dialog] charAnchor probe ...");                               // :2040  <-- AFTER the read
return v as Transform;
// catch (Exception e) { DiagErr("charAnchor", e); }                        // :2043  <-- dead sink (§6.4)
```
Callers: attach (Plugin.cs:2078) and the SideHug retry (DHF:72, gated on
`LastCtrl != null`; LastCtrl set only at Plugin.cs:2173).

**Bug A (structural, binding flags):** the field is PRIVATE (dump-proven) and
the field binding is `Public|Instance` — the field path can **never** bind it.
The property path is the only hope; the runtime interop surface does expose
property wrappers (log proof: `AccessTools.Field: Could not find field for type
ConversationUIRectXController and name conversationRect/rootCanvas` ×6/×5 —
`Type.GetField` fails at runtime and the AccessTools/property fallback is the
surviving path; the 3.2.0 game-surface audit shows `characterAnchor` as a public
property wrapper over the native field). Same bug class as `TryVanillaPlacement`
(DHF:846 `GetMethod("SyncToCharacterWorldXR", Instance|Public)` — the method is
private per dump.cs:159855; that lookup could never bind either — see §7.3).

**Bug B (observability): the probe log sits AFTER the reflection read.**
Evidence the read RAN (prefix path) yet never logged:
- Prefix fired with non-null ctrl: `sync hook fired inst=Popup Notification 1
  xr=True` (8649, 9428, 14141, 15217).
- The rect was active at 14141-15234 (follow lines 14123 and 14186 bracket the
  14158 attach line) → `AttachDialogFollower` passed its early-outs → line 2078
  evaluated `ReadCharAnchor(__instance)` (dll decompile confirms the exact order).
- `head-follow attached … anchor=NULL` (14158) was logged AFTER the attach
  returned → `ReadCharAnchor` completed (returned null) without ever reaching
  :2040 → **it threw inside :2037-:2039** (caught at :2043).
- The throw was invisible because `DiagErr` never logs (§6.4), and no
  `AccessTools.Property/Field could not find` warning exists for
  characterAnchor — i.e. the member lookup itself did not warn (member present
  on the interop surface), pointing at **`m.GetValue(ctrl, null)` (or the
  AccessTools property resolution) throwing** as the most probable throw site.
  Second candidate: the AccessTools/GetField call itself throwing on the interop
  type. Static analysis cannot separate these two — but the fix below covers
  both and the next session's probe-first log separates them definitively.

Binder-path note (corrected after decompile cross-check): the 8694/9791/9992
`attach inst=` lines carry **no** "poll attached"/"binder attached" confirmation
(0 occurrences). The 8694 attach WAS the PollStatic path (dossier line 8693
directly above it; dll binder attach sites at decompiled binder:224-229).
`AttachDialogFollower` logged `attach inst=` (Plugin.cs:2074), then ran
`ReadCharAnchor`-equivalent resolve via `ResolveCharAnchor(rect)` (ctrl=null
1-arg path, Plugin.cs:2078 → 2047-2066) — which produced no probe line either
(either the exact-type walk at :2058 never matched the controller component,
or `GetComponents<Component>()` threw; both swallowed silently) — then
`InitializeAndSnap()` **threw at NeutralizeInnerRot (§5) inside
AttachDialogFollower**, so PollStatic's `ConvController = convInstance`
assignment (DHF:1370) and its "poll attached" log were never reached. The
exception was swallowed by `Poll()`'s catch → `DiagErr("Poll")` → dead sink
(§6.4). Consequence: `ConvController` stayed null all session (§7.3), and the
prefix-path attaches (14158/15234) set `LastCtrl` but their own
`InitializeAndSnap()` calls threw out of the prefix (one such stack, line
10001).

### 6.3 Consequence chain (why everything stayed anchor-less)

`ReadCharAnchor` throws → returns null → `CharAnchor` null at every attach
(5× `anchor=NULL`) → `LastCtrl` IS set (prefix path, comp non-null) → SideHug:72
retries the same throwing read every step → same null → BodyOcclusion gate
(§4.1) dead, gate exclusion (DHF:1082-1086) dead, 0 probe lines forever.

### 6.4 The dead error sink (why the exception was never visible)

`Plugin.DiagErr` (Plugin.cs:1928-1937):
```csharp
if (nowMs - _diagErrT < 10000) { _diagErrT = nowMs; Log.LogWarning(...); }
```
`_diagErrT` initializes to 0; after the first 10 s of boot `nowMs - 0 >= 10000`
always, the condition is **never true**, and `_diagErrT` is never updated on the
skip path — so DiagErr logs **nothing, ever** (post-boot). Every swallowed
exception in this plugin (charAnchor, syncPump, Poll, Pump, ...) is therefore
invisible by construction. This is a telemetry bug in its own right and part of
why the anchor failure went undiagnosed for three versions.

---

## 7. Game-method mapping (dump.cs ↔ mod)

### 7.1 The game's placement surface (dump.cs:159753-159888, metadata-only)

`ConversationUIRectXController` (TypeDefIndex 1694), full member inventory:

| Member | dump.cs line | Kind | Mod usage |
|---|---|---|---|
| `conversationRect` (RectTransform) | 159757 | private [SerializeField] | READ via ResolveFieldOrProp (Plugin.cs:2170) — works via property fallback |
| `characterAnchor` (Transform, "head etc.") | 159760 | private [SerializeField] | attempted via ReadCharAnchor (Plugin.cs:2033) — broken (§6) |
| `worldCamera` / `xrCamera` (Camera) | 159763 / 159775 | private [SerializeField] | READ via CamFromController (DHF:~870, NonPublic-inclusive flags) — works |
| `SyncToCharacterScreenX()` | 159840 | public | Harmony prefix target (Plugin.cs:2127) |
| `Validate()` | ~159852 | private | unused |
| `SyncToCharacterWorldXR()` | 159855 | **private** | Harmony prefix target (Plugin.cs:2125); reflective re-invoke attempted by TryVanillaPlacement (DHF:846) with **Public-only flags → can never bind** (§7.3) |
| `UsesXrCameraForPlacement()` | 159858 | private | unused |
| `GetXrPlacementParent()` | 159861 | private | unused |
| `OrthonormalRightTowardCamera(Vector3, Transform)` | 159864 | private static | unused |
| `ApplyXrYawSignFromCurrentRotation(int)` | 159867 | private | unused |
| `ResolveXrPenetrationPosition(Vector3, Vector3)` | 159870 | private | unused |
| `GetVisualForwardForEscape()` | 159873 | private | unused |
| `TryFindEscapeDistance(Vector3, Vector3, out float)` | 159876 | private | unused |
| `HasBlockingOverlapAt(Vector3)` | 159879 | private | unused |
| `GetConversationHalfExtentsWorld()` | 159882 | private | unused |
| `MovesTowardAnchor(Vector3, Vector3, Vector3)` | 159885 | private | unused |
| XR knob fields (`xrPlacementForwardMode`, `xrForwardDistance`, `xrHeightOffset`, `xrPlacementParent`, `xrYawSign`, `xrAvoidColliderPenetration`, `xrCollisionLayers`, `xrIncludeTriggerColliders`, `xrCollisionThickness`, `xrEscapeProbeStep`, `xrMaxEscapeDistance`, `xrEscapePadding`, `xrEscapeBinaryIterations`, `xrOverlapBuffer`) | 159778-159809 | private [SerializeField] | ALL unused |

All method bodies in the dump are empty (`{ }`) — native IL2CPP code; semantics
below are **inference from names + knob fields**, consistent with the RE-audit
stub-limits rule.

### 7.2 Vanilla pipeline (inferred) vs mod pipeline

Vanilla XR placement (native body of `SyncToCharacterWorldXR`, inferred):
`Validate()` precondition → `UsesXrCameraForPlacement()` camera choice →
desired position from `characterAnchor` + `xrPlacementForwardMode`
(AnchorToXrCamera vs ParentLocal) + `xrForwardDistance`/`xrHeightOffset`/
`xrPlacementParent`/`xrYawSign` → if `xrAvoidColliderPenetration`:
`ResolveXrPenetrationPosition(desiredPos, anchorPos)` →
`TryFindEscapeDistance(origin, direction, out dist)` (stepped probe +
binary search over `xrEscapeProbeStep`/`xrMaxEscapeDistance`/
`xrEscapeBinaryIterations`, padding `xrEscapePadding`) with
`HasBlockingOverlapAt(worldPos)` overlap tests built from
`GetConversationHalfExtentsWorld()` + `xrOverlapBuffer` +
`xrCollisionLayers`/`xrIncludeTriggerColliders`/`xrCollisionThickness`,
lateral axis via `OrthonormalRightTowardCamera(faceForward, cameraTransform)`
→ `MovesTowardAnchor` commit.

**This is collider-penetration avoidance, not camera-occlusion avoidance.**
The RE-audit C3 grep proved the game surface contains **zero** visibility/
occlusion members (`occlu|visib|obscure|screen-space|ScreenPoint|WorldToScreen|
WorldToViewport` → 0 matches). The mod's analytic ray-vs-rect `BodyOcclusion`
has **no game-side counterpart to delegate to**; the closest game analog is the
penetration resolver family above.

Mod relationship: the mod **replaces** vanilla placement wholesale —
`DialogXrPrefix` returns `false` (suppress) whenever XR is active and a rect is
attached (Plugin.cs:2176), so `SyncToCharacterWorldXR`'s native body never runs
in XR (log: 4 sync fires, follower-owned rect, 0 vanilla artifacts). The mod's
`_anchorFwd` park + SphereCast gate + SideHug + OverlapSphere push-out
(§2) is a from-scratch reimplementation of the same *space* (camera-relative
park, lateral escape, collider clearance) using Unity physics directly instead
of the game's knob-driven resolver.

### 7.3 Untried game helpers — and one dead mod path of the same bug class

Untried-by-mod game avoidance helpers: `ResolveXrPenetrationPosition`,
`TryFindEscapeDistance`, `HasBlockingOverlapAt`, `GetConversationHalfExtentsWorld`,
`OrthonormalRightTowardCamera`, `MovesTowardAnchor`, `GetXrPlacementParent`,
`Validate`, `UsesXrCameraForPlacement`. All are **private**; all are
reflectively reachable (the mod already reflects into this type). Adopting one
(e.g. `HasBlockingOverlapAt` as an occluder query) is a viable future option —
but note it answers "does a collider overlap here", not "is the NPC's body
between camera and panel", so it would not replace `BodyOcclusion`'s job.

**Same-bug-class ledger row (this pass):** `TryVanillaPlacement`
(DHF:837-871) looks up `SyncToCharacterWorldXR` with
`BindingFlags.Instance | BindingFlags.Public` (DHF:846) — the method is
**private** (dump.cs:159855) → even with a live ConvController the lookup
could never bind (would log "method not found"; 0 such lines — the lookup
never ran). In this session the path is doubly dead: `ConvController` is
**never set** — the binder attach that would set it (DHF:1370) was interrupted
by the InitializeAndSnap throw (§6.2 binder-path note), and the prefix path
never sets it at all — so `TryVanillaPlacement` early-returns at DHF:839
(`ConvController == null`) before the lookup, on all ~2000 StepBodyReal calls.
Two independent nulls hide each other.

---

## 8. Occlusion fix proposal

### 8.1 Root cause — two independent gaps (recap of §4 + §6)

1. **The analytic occlusion sweep (`BodyOcclusion`, DHF:150-183) is dead in every
   session.** It opens `if (rr == null || CharAnchor == null) return 0f;` (DHF:153).
   `CharAnchor` is null because `ReadCharAnchor` throws before returning (§6: Bug A
   field-binding `Public|Instance` on a *private* field; Bug B the `GetValue`/
   property-resolution throws inside the read; Bug C `DiagErr`'s inverted throttle
   hides the throw). `sc=0` ⇒ SideHug's sweep condition `best > 0f` (DHF:128) is
   false on entry ⇒ no `[occ]`, no flip. The `1.7f` height fallback (DHF:154) is
   unreachable dead code (and would NRE on the ternary's true-branch if reached).
2. **The physics gate only reaches 0.9 m.** The park SphereCast (DHF:1081,
   `Distance=0.9`) is the only NPC-aware mechanism that actually runs. It parks the
   box 0.24 m before the hit (DHF:1089) — *this* is the "occlusion worked well up
   close" the owner observed — but it is blind beyond 0.9 m, so at distance the box
   is placed with no NPC awareness ("insufficient at distance").

Net: the close-range behavior is gate-parking + SideHug's generic lateral commit;
the *designed* occlusion avoidance (the analytic sweep) has never run.

### 8.2 Option 1 (recommended FIRST step) — repair the read path, let the probe decide

Three small, separable changes; together they make the designed sweep runnable and
make the next session **decide** whether the game even assigns `characterAnchor`:

- **Bug C — un-blind diagnostics (one character, zero gameplay risk).**
  `Plugin.DiagErr` (Plugin.cs:1928-1937): `if (nowMs - _diagErrT < 10000)` is an
  inverted throttle — `_diagErrT` starts 0, so post-boot `nowMs-0 >= 10000` is
  always true and the branch is *never* taken; every swallowed exception
  (charAnchor, syncPump, Poll, Pump) is invisible. Change `<` to `>=` so it logs at
  most once per 10 s. (Confirm intended throttle semantics before shipping.) This
  alone would have surfaced the anchor failure three versions ago.
- **Bug B — make the read observable.** `ReadCharAnchor` (Plugin.cs:2037-2040):
  move the `charAnchor probe` log to *before* the `GetValue`, and log the resolved
  `m`/`f` handles first, so a throw inside the read is still reported. Then the probe
  distinguishes `prop=n field=n` (member not found), `field=y val=null` (found but
  unassigned), `prop=y val=<Transform>` (assigned), vs a caught exception (now
  visible via the Bug C fix).
- **Bug A — correct the field binding.** Plugin.cs:2038: add
  `BindingFlags.NonPublic` (`Public | NonPublic | Instance`). The field is private
  (dump-proven), so the field path can never bind as-is. Cheap; harmless alongside
  the property path.

**Outcome:** if the probe then reports `val=<Transform>`, `CharAnchor` populates and
`BodyOcclusion` works as designed at *all* distances (it samples the NPC head from
the anchor, independent of the gate's 0.9 m reach) — occlusion fixed with zero new
placement logic. If it reports `val=null`, the shipped prefab never sets the anchor
and we proceed to Option 2.

**Risk note:** this touches the anchor *read*, not the attach/wiring path that caused
the 3.9.9 invisible-box regression; the read is already invoked (it throws), so the
control flow is unchanged — only its binding flags, log order, and error sink are.

### 8.3 Option 2 — decouple `BodyOcclusion` from `CharAnchor` (if the anchor is unassigned)

Source the body reference from data the mod already computes instead of the anchor:

1. **Capture the gate hit.** At DHF:1081 the SphereCast already hits the NPC
   (`val6.collider`, named Head/Chest — §4.2). Store it: new fields
   `_npcHitPoint`/`_npcBody` set when `flag && val6.collider != null`.
2. **Feed SideHug a real head.** In the anchor-free fallback (DHF:84-88) use the
   captured NPC hit instead of the park point:
   `head = (_npcHitPoint != default(Vector3)) ? _npcHitPoint + Vector3.up*HeightBias : camForwardTarget + Vector3.up*HeightBias;`
   (Today the fallback passes the *park point* as `head`, which is wrong for occlusion
   sampling even if the null-gate were removed.)
3. **Relax the gate + guard the height.** DHF:153 → `if (rr == null) return 0f;`
   (drop the `CharAnchor == null` clause); DHF:154 →
   `float h = (CharAnchor != null && CharAnchor.lossyScale.y > 0.1f) ? CharAnchor.lossyScale.y : 1.7f;`
   (or the NPC collider's bounds height when available).
4. **Reach at distance.** The gate only sees 0.9 m; for the at-distance case either
   raise `Distance` (knob) or add a short NPC scan (the `CollectMoves` OverlapSphere
   at DHF:685-780 is a template) so `_npcBody` is populated beyond the park range.

**Caveat (§4.2):** the gate hit is the NPC's *own* collider — for occlusion that is
exactly the occluder we want (the body between camera and panel), unlike the park
path where it is a self-hit to be excluded. Keep the two uses semantically separate.

### 8.4 Option 3 (complement, not a fix) — the game's penetration helpers

`HasBlockingOverlapAt(worldPos)` / `ResolveXrPenetrationPosition` (dump.cs:159870-9,
private, reflectively reachable) answer "does a *collider* overlap here", not "is the
NPC's *body* between camera and panel" (§7.2-7.3: the game surface has zero
visibility/occlusion members). Useful as an extra clearance query inside the push-out
loop, but it cannot replace `BodyOcclusion`.

### 8.5 Recommendation + sequencing

Ship **Option 1** first — it is three tiny changes, the Bug C piece is zero-risk and
un-blinds all future diagnostics, and the probe then *decides* between "anchor works,
sweep runs" and "anchor unassigned → Option 2." Do **not** stack Option 2 until the
probe result is in; that is the discipline that avoids another 3.9.9-style surprise.
Either option is a placement-logic change and must go through the VR gate + owner test
(close + at-distance) as its own verified step.

---

## 9. Weld fix (`NeutralizeInnerRot`) + open questions

### 9.1 The fix and its true blast radius

Known fix (CHANGELOG 3.9.10 row): replace the foreach-enumerator (DHF:493-498) with
an index loop — `for (int i = 0; i < own.childCount; i++) { var child =
own.GetChild(i) as Transform; if (child == null) continue; ... }` — which never hits
the Il2CppInterop `Il2CppSystem.Object`→`Transform` cast.

**Owner priority: LOW** (box still positions; §5). **But §5 shows it is not purely
cosmetic:** the throw escapes `AttachDialogFollower` (via `InitializeAndSnap`), so it
also skips `ConvController = convInstance` (DHF:1370) and the prefix's `return false`
(Plugin.cs:2176). Fixing it therefore *un-cascades* the attach path — which is a
**behavior change** (ConvController populates; the dead `TryVanillaPlacement` path and
binder confirmations come alive). Per the owner's rule ("fix without affecting
in-game behavior"), this is acceptable *only if* the post-fix placement is re-verified
as identical-or-better; it is not a no-op. Recommend folding it into the same verified
step as whichever Option in §8 ships, not as a surprise on its own.

### 9.2 Open questions (need a live session — the fixed probe from §8.2 answers Q1)

1. **Does the shipped prefab/scene assign `characterAnchor`?** Undecided by the dump
   (metadata-only); decided by the §8.2 probe (`val=null` vs `val=<Transform>`), or by
   inspecting the conversation-UI prefab assets directly.
2. **Exact throw site inside `ReadCharAnchor`** — `m.GetValue` vs AccessTools property
   resolution vs the `GetField` call (§6.2 lists candidates); the probe-first log +
   DiagErr fix separates them on the next run.
3. **Why `_diagErrT` throttle was inverted** — original intent vs typo; confirm before
   changing `<`→`>=` (§8.2).
4. **At-distance body reference source** — raise gate `Distance` vs add an NPC scan
   (§8.3.4); pick after the close-range case is confirmed fixed.

---

*End of RE_DIALOG_PLACEMENT_394. Analysis §1-§7 reverse-engineered (static pass, game
not running); §8-§9 fix proposals authored by the parent agent after the subagent
run timed out at 1800 s having completed §1-§7. No mod source, dll, or log was
modified by this document.*
