# RE AUDIT — Lunar VR mod dialog-rect placement wiring vs GAME decompiled source (3.2.0)

Date: audit run (read-only). Authority: `vr_dialog_patch_dump/game_surface_3.2.0/` (6 files,
INDEX.txt). Audited mod wiring (read-only reference): `lunar_i18n/work/i18nmod/Plugin.cs`
(v3.9.7 state) and `DialogHeadFollow.cs`.

## 0. Method and stub limits (read first)

The game dumps are Il2CppInterop-generated **stubs**: every method body is a
`il2cpp_runtime_invoke` into native code (e.g. `ConversationUIRectXController.cs:567`, `:627`).
What the dump proves: **fields, properties, method signatures, visibility, types, member
names, `[CallerCount(n)]` call-site indicators within the scanned region, and cross-type
references**. What it does NOT prove: any behavior inside a method body, any Unity scene
hierarchy, any collider layout, any caller that lives outside the six dumped files.
Every claim below is tagged accordingly; body-level statements are marked **INFERENCE**.

Citation convention: `File.cs:LINE` where File is under `game_surface_3.2.0/` (game dump)
or `Plugin.cs:LINE` / `DialogHeadFollow.cs:LINE` (mod, read-only).

---

## Q1. `characterAnchor` — does the GAME declare it on `ConversationUIRectXController`?

**Finding: YES — dump-proven.**

- Native field registration: `NativeFieldInfoPtr_characterAnchor = IL2CPP.GetIl2CppField(..., "characterAnchor")`
  on `ConversationUIRectXController` (`ConversationUIRectXController.cs:99`, `:776`).
- Managed surface: `public unsafe Transform characterAnchor { get; set; }` — a public
  property **wrapper over the native field** (raw field-offset get/set; `ConversationUIRectXController.cs:202-215`).
  Type: `UnityEngine.Transform`.
- It lives on the **same class that owns `conversationRect`** (`ConversationUIRectXController.cs:97`, `:187`, `:775`).
- Exhaustive grep across all six dump files: `characterAnchor` appears **only** in
  `ConversationUIRectXController.cs` (lines 99, 202, 206, 213, 776). It is **not** declared on
  `AnimatorManager`, `GameDataStore`, `ScenarioController`, or `IKA9nt.Encrypter.*`.

Mod wiring checked: `ReadCharAnchor(Component ctrl)` (`Plugin.cs:2034-2046`) reads
`AccessTools.Property(ctrl.GetType(), "characterAnchor")` first, then
`GetField("characterAnchor", Public|Instance)`. The dump's managed surface is a **public
property**, so the property-first order matches. The caller passes the controller instance
that Harmony gave as `__instance` (the same object that owns `conversationRect`,
`Plugin.cs:2171-2173`) — resolution path is exactly "read the field/property off the
ConversationUIRectXController instance".

**Verdict: CORRECT.** One minor note: the mod's field fallback uses `Public|Instance` only
(`Plugin.cs:2039`), while the game field's interop exposure could in principle be
NonPublic; the property path covers the dump-proven case, so this is a latent-symmetry
nit, not a wiring error.

## Q2. `ResolveCharAnchor(rect)` — parent walk for the controller type

Mod: walks `rect` → parents, exact-type-matches components against
`TypeByName("ConversationUIRectXController")`, then `ReadCharAnchor` (`Plugin.cs:2048-2068`).

**Dump evidence:** the dump proves the controller is a `MonoBehaviour`
(`ConversationUIRectXController.cs:13`) and that `characterAnchor`/`conversationRect` are
its fields — but the dump contains **zero hierarchy information**: no scene graph, no
parenting, no indication of which GameObject carries the component relative to
`conversationRect`. There are no dump hierarchy clues for or against the walk.

Mitigating fact in the mod: the walk is only a **fallback**. The primary path in
`DialogXrPrefix` passes the live controller `__instance` directly into
`AttachDialogFollower(rt, __instance)` → `ReadCharAnchor(ctrl)` (`Plugin.cs:2079`,
`Plugin.cs:2172-2173`). The parent walk runs only when no ctrl is supplied.

**Verdict: UNSUPPORTED-BY-DUMP** (hierarchy unknowable from stubs; harmless as fallback).
Residual risk noted: exact `c.GetType() != ctrlType` comparison (`Plugin.cs:2057`) can miss
under Il2CppInterop if the runtime component type and the `TypeByName` result are distinct
wrapper types — an interop artifact the dump cannot rule out.

## Q3. Harmony prefixes on `SyncToCharacterWorldXR` + `SyncToCharacterScreenX` (`return false`)

### 3a. Do the methods exist and are they patchable? — YES, dump-proven.

- `SyncToCharacterScreenX`: **public** `void` (`ConversationUIRectXController.cs:560-568`;
  token 100663904 registered at `:803`). `[CallerCount(1)]` at `:560` — one call site
  inside the scanned region; **the caller's identity is not recoverable from the dump**.
- `SyncToCharacterWorldXR`: **private** `void` (`ConversationUIRectXController.cs:620-630`;
  token 100663909 at `:808`). `[CallerCount(0)]` at `:620` — no call site inside the
  scanned region.

### 3b. Who calls them in the game source?

**Exhaustive grep across all six dump files for `SyncToCharacter`: the only hits are the
declarations/registrations inside `ConversationUIRectXController.cs` itself (lines 153, 163,
562, 567, 622, 627, 803, 808) and INDEX.txt prose.** No dumped type calls either method.
Therefore: **the callers live outside the dumped surface** (an undumped conversation/UI
type, or native/Unity-side invocation). The dump can neither name the callers nor their
conditions (Validate(), UsesXrCameraForPlacement(), XR flag) — those gates are native bodies.

### 3c. Is there ANY other path that positions the rect without passing through these two?

What the dump can prove:
- `ConversationUIRectXController` has **no `Update()`** (complete method list:
  `ConversationUIRectXController.cs:526-762` — Awake, Start,
  WaitXRCheckedThenRefreshXrCamera, SyncToCharacterScreenX, ClampScreenXToSafeArea,
  GetScaledScreenOffsetXForFlatDisplay, GetCanvasCamera, Validate, SyncToCharacterWorldXR,
  UsesXrCameraForPlacement, GetXrPlacementParent, OrthonormalRightTowardCamera,
  ApplyXrYawSignFromCurrentRotation, ResolveXrPenetrationPosition, GetVisualForwardForEscape,
  TryFindEscapeDistance, HasBlockingOverlapAt, GetConversationHalfExtentsWorld,
  MovesTowardAnchor, ctor). **No per-frame self-placement loop exists on this controller.**
- No Canvas-group/Animator/parent-transform placement member exists on the class (full
  field inventory in Q7 contains no such member).
- One coroutine exists: `WaitXRCheckedThenRefreshXrCamera()` (`:548-557`, nested state
  machine `:15-93`). **INFERENCE:** its name says it waits for XR-checked then refreshes the
  `xrCamera` field (`:297`); whether it subsequently calls a Sync method is a native body —
  not dump-proven. `Start()` (`:537-545`) is the plausible starter; also INFERENCE.

What the dump cannot prove: absence of callers **outside** the six files. "No other path
exists" is therefore **not** establishable from this dump. An undumped type could reposition
`conversationRect` directly (it holds a `RectTransform` reference via the controller field).

Mod side (read-only observation): `DialogHeadFollow.TryVanillaPlacement()`
(`DialogHeadFollow.cs:845-871`) itself re-invokes `SyncToCharacterWorldXR` via reflection
when `SuppressVanilla` is false — i.e. the mod both suppresses and deliberately delegates to
the same patched method; recursion is guarded by `SuppressVanilla` (`DialogHeadFollow.cs:259`,
`:847`). The prefix gating (`Plugin.cs:2152-2178`): `return true` (vanilla runs) when
`!IsXrActive()` (flat display) or when `conversationRect` resolves null; `return false`
(suppress) only when XR is active and a rect was attached.

**Verdict:** patch targets **CORRECT** (methods exist, are the only placement-named methods,
are reflectively reachable). "These two are the *only* placement paths" is
**UNSUPPORTED-BY-DUMP** (callers outside the dump are invisible). The flat-display / null-rect
`return true` gating is **INFERENCE-ONLY** — the dump neither confirms nor contradicts it.

## Q4. AnimatorManager — "the original game placement is per animator controller"

**Finding: REFUTED within the dumped surface.**

- Case-insensitive grep of all 2,393 lines of `AnimatorManager.cs` for
  `conv|rect|dialog|canvas|transform`: **0 matches**.
- The class's entire member surface is animation: `BodyAnimator`, `FacialAnimatorList`,
  `LipSync`, layer indices, `Love` (public bool, `AnimatorManager.cs:1364`, `:1544`),
  `RootAnimatorManager`, target weights, `Awake`/`FixedUpdate`, state-machine helpers
  (`:1364-2393`). No field, property, or method references any UI, rect, canvas, transform,
  or conversation type.
- Cross-check: `ConversationUIRectXController` appears in only its own file + INDEX.txt
  (grep `-l` across the dump). `ScenarioController` likewise has no rect/transform member
  (it drives conversation *content*: `ConversationExec(EventStateBehaviour)`
  `ScenarioController.cs:535`, `:894`; `MainHiroine` CHARACTER `:584`; `ConvNext` `:698`).

**Discrepancy flag:** `INDEX.txt:8-9` claims AnimatorManager has "instance field Love
(nonpublic), conv (public)". The dumped `AnimatorManager.cs` declares **no `conv` member**
(and `Love` is a public property wrapper, `:1544`). INDEX.txt overstates; the .cs file is
the evidence. The owner's belief that placement is per-animator-controller has **no support
anywhere in the dump** — there is no reference of any kind between AnimatorManager and the
conversation/dialog UI.

**Verdict: REFUTED (dump-proven absence of any reference).** Caveat: native bodies are
invisible, but any placement linkage would have to traverse a typed field/property/method
reference, and none exists in the dumped surface.

## Q5. `GetXrPlacementParent()`, `xrCamera`, `rootCanvas`, `characterAnchor` — world-space placement object model

Dump-proven members (all on `ConversationUIRectXController`):
- `worldCamera` : `Camera` (`:217`), `xrCamera` : `Camera` (`:297`),
  `xrPlacementParent` : `Transform` (`:338`), `rootCanvas` : `Canvas` (`:483`),
  `characterAnchor` : `Transform` (`:202`).
- `GetXrPlacementParent()` returns `Transform`, `[CallerCount(2)]`
  (`ConversationUIRectXController.cs:642-652`) — two call sites in the scanned region,
  identities not recoverable.
- XR placement tuning fields: `xrPlacementForwardMode` (`:284`, enum `XrPlacementForwardMode`
  referenced but **not defined** in the dump), `xrForwardDistance` (`:312`),
  `xrHeightOffset` (`:325`), `xrMetersPerScreenPixel` (`:353`), `xrYawSign` (`:366`),
  `xrAvoidColliderPenetration` (`:379`), `xrCollisionLayers` : LayerMask (`:392`),
  `xrIncludeTriggerColliders` (`:405`), `xrCollisionThickness` (`:418`), escape-probe fields
  (`:431-478`), `xrOverlapBuffer` : Collider[] (`:498`), `xrAppliedYawSign` (`:513`).

**What parent does the game use for world-space placement?** Not determinable. The
*selection logic* inside `GetXrPlacementParent()` / `SyncToCharacterWorldXR()` is native.
The field set strongly suggests the game places a world-space canvas relative to
`xrPlacementParent`/`xrCamera`/`characterAnchor` with forward-distance + height-offset +
yaw-sign math (**INFERENCE** from field semantics only).

**Is `characterAnchor` head / chest / root?** The dump contains **no hierarchy, bone names,
or collider data whatsoever**. Nothing in the six files states what object `characterAnchor`
points at. **UNSUPPORTED-BY-DUMP.**

**Collider-subtree exclusion (mod side):** `DialogHeadFollow.cs:1093-1096` exempts a
SphereCast hit when `ct == CharAnchor.root || ct.IsChildOf(CharAnchor.root)` — note this is
the **root of the character's transform hierarchy**, which is *broader* than the anchor
bone's own subtree (if the anchor is a head/chest bone, `CharAnchor.root` still covers the
whole NPC). Whether a Head/Chest collider hit lands inside that subtree depends entirely on
the runtime NPC rig, which the dump cannot answer. The game's own avoidance machinery
(`HasBlockingOverlapAt` `[CallerCount(5)]` `:720-722`, `ResolveXrPenetrationPosition`
`[CallerCount(1)]` `:679-681`, `TryFindEscapeDistance` `[CallerCount(1)]` `:705-707`,
`MovesTowardAnchor` `[CallerCount(1)]` `:745-747`, layer-mask fields above) proves the game
does collider-aware XR placement, but its exclusion rule (does it exempt its own NPC?) is a
native body — **not dump-proven either way**.

**Verdict: field/method existence CORRECT (dump-proven); parent-selection semantics
UNSUPPORTED-BY-DUMP; head/chest/root identity UNSUPPORTED-BY-DUMP; subtree-exclusion match
vs game NPC model UNSUPPORTED-BY-DUMP (no hierarchy in dump).**

## Q6. `Validate()` and `UsesXrCameraForPlacement()` — semantics; mod gating contradictions

- `Validate()`: returns `bool`, `[CallerCount(1)]` (`ConversationUIRectXController.cs:608-618`).
  Signature-only; semantics native. **INFERENCE (name + CallerCount):** a precondition check
  called once per placement cycle (likely from a Sync method or Start).
- `UsesXrCameraForPlacement()`: **private** `bool`, `[CallerCount(0)]`, no CachedScanResults
  (`:631-640`). Likely chooses XR-camera vs world-camera placement (**INFERENCE**, name only).
- Mod XR gate: `IsXrActive()` (`Plugin.cs:1837-1888`) reads stereo-camera probes, then
  `GameDataStore.XRSubsystemsStarted` / `.XR` static props, then `RuntimeUtilities.isVREnabled`.
  Dump check: `XRSubsystemsStarted` (`GameDataStore.cs:799`), `XR` (`:743`), `XRChecked`
  (`:771`), `ExtraPatch_XR` (`:645`) all exist as static bool property wrappers — the mod's
  member-level wiring is **CORRECT (dump-proven)**. `RuntimeUtilities` is absent from the
  dump (INDEX.txt records it as unresolved at runtime) — mod's one-shot-fail handling is
  consistent with that.
- Mod forces `GameDataStore.ExtraPatch_XR = true` (`Plugin.cs:1786-1822`, gate patches on
  Awake/AwakeBase/Start/LateStart `:1754-1773`). Whether the *game* gates XR placement on
  `ExtraPatch_XR` is native-body territory: **INFERENCE** (the mod comment claims the
  bundle-presence check can reset it; the dump cannot confirm).
- Contradiction check: the mod applies the **same** `DialogXrPrefix` to both methods and
  suppresses both whenever XR is active + rect attached. The dump shows `SyncToCharacterScreenX`
  is the *public* entry (likely the externally-driven screen/flat path) while
  `SyncToCharacterWorldXR` is *private* (likely internally XR-dispatched). If the game ever
  routes an XR-mode frame through the Screen path (e.g. canvas screen-space sub-rect), the
  mod's blanket suppression would eat it — **the dump cannot confirm or refute this**; flag
  as residual risk requiring runtime telemetry (which method fires, when, in XR).

**Verdict: member wiring CORRECT; Validate/UsesXrCameraForPlacement semantics
UNSUPPORTED-BY-DUMP (names only); no dump-proven contradiction of the gating, one
dump-unfalsifiable risk on the Screen-path suppression.**

## Q7. Full inventory of `ConversationUIRectXController` public surface + unused placement-relevant members

Fields/properties (26; all public property wrappers over native fields, `:187-523`):
`conversationRect` RectTransform (used by mod, `Plugin.cs:2171`) · `characterAnchor` Transform
(used, `Plugin.cs:2038`) · `worldCamera` Camera (used, `DialogHeadFollow.cs:880-895`
`CamFromController`) · `screenOffsetX` float (**unused**) · `flatBaseWidth` / `flatBaseHeight`
float (**unused**) · `uiWidthScreenPixels` float (**unused**) · `xrPlacementForwardMode`
(**unused**) · `xrCamera` Camera (used, CamFromController) · `xrForwardDistance` ·
`xrHeightOffset` · `xrPlacementParent` Transform (**unused** — mod never reads the game's
own placement parent) · `xrMetersPerScreenPixel` · `xrYawSign` · `xrAvoidColliderPenetration` ·
`xrCollisionLayers` · `xrIncludeTriggerColliders` · `xrCollisionThickness` ·
`xrEscapeProbeStep` · `xrMaxEscapeDistance` · `xrEscapePadding` · `xrEscapeBinaryIterations` ·
`rootCanvas` Canvas (used, `DialogHeadFollow.cs:1372`, `:1478`) · `xrOverlapBuffer`
Collider[] · `xrAppliedYawSign` int.

Methods (CallerCount = call sites within scanned region only):
| Member | Sig | CallerCount | Mod usage |
|---|---|---|---|
| Awake / Start | void | 0 / 0 | Start postfix registers instance (`Plugin.cs:137-139`) |
| WaitXRCheckedThenRefreshXrCamera | IEnumerator | 0 | unused |
| **SyncToCharacterScreenX** | public void | 1 | Harmony-patched (`Plugin.cs:132-134`, `:2128-2129`) |
| ClampScreenXToSafeArea(float) | private float | 0 | **unused — placement-relevant**: clamps a pivot screen-X into the safe area for flat display (name-declared semantics; body native) |
| GetScaledScreenOffsetXForFlatDisplay() | private float | 0 | **unused — placement-relevant**: scales `screenOffsetX` for flat display (name-declared; body native) |
| GetCanvasCamera() | private Camera | 2 | unused (mod resolves cameras itself) |
| Validate() | private bool | 1 | unused |
| **SyncToCharacterWorldXR** | private void | 0 | Harmony-patched + reflective re-invoke fallback (`DialogHeadFollow.cs:855-869`) |
| UsesXrCameraForPlacement() | private bool | 0 | unused |
| GetXrPlacementParent() | private Transform | 2 | **unused — the game's own answer to "which parent"; mod substitutes its own camera math** |
| OrthonormalRightTowardCamera(Vector3, Transform) | static private Vector3 | 1 | **unused — mod's SideHug reimplements the same mechanism** (`DialogHeadFollow.cs:88-95`) |
| ApplyXrYawSignFromCurrentRotation(int) | private void | 0 | unused |
| ResolveXrPenetrationPosition(Vector3, Vector3) | private Vector3 | 1 | unused (mod has its own SphereCast/overlap dodge) |
| GetVisualForwardForEscape() | private Vector3 | 0 | unused |
| TryFindEscapeDistance(...) | private bool | 1 | unused |
| HasBlockingOverlapAt(Vector3) | private bool | 5 | unused |
| GetConversationHalfExtentsWorld() | private Vector3 | 0 | unused |
| MovesTowardAnchor(Vector3, Vector3, Vector3) | private bool | 1 | unused |

Flagged: the entire game XR escape/penetration suite (6 methods + 10 tuning fields) is
**parallel-implemented, not called**, by the mod. That is a design choice, not an error, but
it means the mod's placement does not inherit the game's tuned collision semantics.

---

## Verdict table

| # | Wiring point | Verdict | Reason (one line) |
|---|---|---|---|
| 1 | `ReadCharAnchor` reads characterAnchor off the conversationRect-owning instance | **CORRECT** | Field+public-property wrapper `Transform characterAnchor` declared on `ConversationUIRectXController` itself (`ConversationUIRectXController.cs:99,202,776`); nowhere else in dump. |
| 2 | `ResolveCharAnchor` parent-walk fallback | **UNSUPPORTED-BY-DUMP** | Dump has zero hierarchy data; walk is fallback only (primary path passes `__instance`); exact-type-match carries interop-wrapper risk. |
| 3a | Harmony prefix targets the two Sync methods | **CORRECT** | Both exist with expected signatures/visibility (`:560-568`, `:620-630`); only placement-named methods on the class. |
| 3b | "No other path positions the rect" | **UNSUPPORTED-BY-DUMP** | No caller of either Sync exists inside the 6 dumped files; external/native callers invisible. Controller has no Update (proven), but undumped types could reposition the rect. |
| 3c | Prefix `return false` gating (XR+rect → suppress; flat/null → vanilla) | **INFERENCE-ONLY** | Dump proves neither the callers' conditions nor that the Screen path is unused in XR; no dump-proven contradiction. |
| 4 | "Placement is per animator controller" (owner belief) | **REFUTED** | Zero conv/rect/dialog/canvas/transform references in all 2,393 lines of `AnimatorManager.cs`; INDEX.txt's "conv" claim is itself unsupported by the dumped file. |
| 5a | Game world-space placement parent/object | **INFERENCE-ONLY** | `xrPlacementParent`/`xrCamera`/`GetXrPlacementParent()` exist (`:338,297,642`); selection logic is native body. |
| 5b | characterAnchor = head/chest/root?; CharAnchor.root subtree exclusion matches game NPC model | **UNSUPPORTED-BY-DUMP** | No hierarchy/collider data in dump; mod exclusion uses `CharAnchor.root` (whole NPC root, broader than anchor bone) at `DialogHeadFollow.cs:1093-1096`. |
| 6 | IsXrActive member wiring (GameDataStore.XR/XRSubsystemsStarted/ExtraPatch_XR) | **CORRECT** | All four static bool props exist in dump (`GameDataStore.cs:645,743,771,799`). |
| 6b | Validate()/UsesXrCameraForPlacement() semantics | **UNSUPPORTED-BY-DUMP** | Signature-only; bodies native; names only. |
| 7 | Unused placement-relevant members (ClampScreenXToSafeArea, GetScaledScreenOffsetXForFlatDisplay, OrthonormalRightTowardCamera, GetXrPlacementParent, penetration suite) | **FACT (dump-proven), design flag** | All present with declared signatures; mod reimplements equivalents instead of calling them. |

---

## Recommended corrections (ranked; NO implementation in this audit)

1. **Retire the "per-animator-controller placement" belief in the ledger/notes.** The dump
   refutes it (Q4). Also correct `INDEX.txt`'s AnimatorManager entry (claims a `conv` field
   that the dumped file does not declare). Doc-only; zero runtime risk.
2. **Add runtime telemetry to separate the two unfalsifiable risks before changing code:**
   (a) log which Sync method fires in a real XR session and with what `UsesXrCameraForPlacement()`/
   `Validate()` return values (invoke reflectively, read-only); (b) log `characterAnchor.name`,
   its position in the NPC hierarchy, and whether Head/Chest colliders are under `CharAnchor.root`.
   These are the experiments that convert Q3c/Q5b from UNSUPPORTED to fact.
3. **Harden `ResolveCharAnchor`'s type match** (`Plugin.cs:2057`): prefer
   `ctrlType.IsAssignableFrom(c.GetType())` over exact equality to survive Il2CppInterop
   wrapper duplication; and add `NonPublic` to `ReadCharAnchor`'s field-binding flags
   (`Plugin.cs:2039`) for symmetry with `ResolveFieldOrProp`. Low risk, fallback-path only.
4. **Consider consulting the game's own `GetXrPlacementParent()` / `UsesXrCameraForPlacement()`**
   (both reflectively reachable, private) as the authority for parent choice and camera mode
   instead of the mod's parallel camera resolution — would align the mod with the game object
   model rather than duplicating it. Requires the Q2 telemetry first (semantics are INFERENCE).
5. **Re-evaluate blanket suppression of `SyncToCharacterScreenX` in XR** only after item 2(a)
   proves the Screen path is never load-bearing in XR; until then keep current behavior but
   record the risk in the ledger.
6. **Document the `TryVanillaPlacement` re-entrancy** (`DialogHeadFollow.cs:845-871` invokes a
   method the mod itself patches; `SuppressVanilla` is the only guard) in the behavior ledger
   so a future refactor does not silently create a recursion loop.

---

## What the game actually does for placement (synthesis, dump-bounded)

Within the dumped surface, dialog-rect placement is owned by exactly one type,
`ConversationUIRectXController` (a MonoBehaviour holding a `RectTransform conversationRect`,
a `Transform characterAnchor`, camera references `worldCamera`/`xrCamera`, a
`Transform xrPlacementParent`, a `Canvas rootCanvas`, and a large XR tuning/collision field
set). It exposes two placement entry points — the public `SyncToCharacterScreenX` (screen/flat
path, one in-scan caller) and the private `SyncToCharacterWorldXR` (world/XR path, zero
in-scan callers) — plus a private helper suite (validation, camera-mode choice, placement
parent resolution, yaw-sign application, and a full sphere-overlap escape/penetration
avoidance system). The controller has **no Update loop**, so placement is event-driven from
callers that are **outside the six dumped files** (undumped conversation/UI code or native
invocation); a `WaitXRCheckedThenRefreshXrCamera` coroutine exists to refresh the XR camera
after XR init (starter and follow-up calls are INFERENCE). AnimatorManager has **zero**
references to any UI/conversation/transform member, refuting the per-animator placement
belief. Everything about *which* parent wins, *when* each Sync runs, what `Validate()`
checks, and where `characterAnchor` sits on the NPC rig is native-body territory and must be
settled by runtime instrumentation, not by this dump.

---

*Stub-vs-body disclaimer: no statement above presents native-body behavior as
dump-proven fact. Dump-proven = member existence/type/visibility/naming and cross-file
reference absence. All behavioral statements are marked INFERENCE or UNSUPPORTED-BY-DUMP.*
