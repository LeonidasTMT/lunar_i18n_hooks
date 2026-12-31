# REVIEW — side-hug / occlusion claim verification (2026-12-31, READ-ONLY)

Scope: confirm/refute C1–C6 with file:line evidence. No source modified, no build, no deploy, no commit.
Artifacts inspected:
- Dump: `vr_dialog_patch_dump/game_surface_3.2.0/` (abbr. **CURXC** = ConversationUIRectXController.cs)
- Mirror source: `lunar_i18n/work/i18nmod/{Plugin.cs,DialogHeadFollow.cs}` (abbr. **DHF**, **PLG**)
  - Mirror identity gate verified: DHF md5 `04020fa1e034360d7185f40e45554549` and PLG md5 `8f5cce5bb4d1a54ba9c7f112225c2875` are byte-identical to the hooks mirrors `vr_dialog_patch_dump/{DialogHeadFollow.cs,Plugin.cs}`.
- Deployed DLL: `Lunar/BepInEx/plugins/LunarI18n.dll` md5 `ad080357c45905034ea3ed76e96f7ef9` — VERIFIED by md5sum. Version stamp "3.8.2" at decompiled dll:60 == PLG:31.
- Deployed decompile: `ilspycmd` → `C:/tmp/review_decompile/LunarI18n.decompiled.cs` (4988 lines, abbr. **DLL**).

## C1 — Game-surface members in ConversationUIRectXController

| Member | Verdict | Kind / exact signature | Evidence (CURXC line) | Body nature |
|---|---|---|---|---|
| characterAnchor | CONFIRMED | public property `Transform characterAnchor {get;set;}` over native **field** `characterAnchor` | prop :202–215; native field ptr decl :116; registered `GetIl2CppField(...,"characterAnchor")` in static ctor | getter is a direct native-memory read `*(IntPtr*)(obj + il2cpp_field_get_offset(NativeFieldInfoPtr_characterAnchor))` (:206) — real field access, no method logic |
| xrAvoidColliderPenetration | CONFIRMED | public property `bool` | :379–390; field ptr :125 | pointer read/write of native bool |
| xrIncludeTriggerColliders | CONFIRMED | public property `bool` | :405–416; field ptr :129 | pointer read/write of native bool |
| ResolveXrPenetrationPosition | CONFIRMED | `Vector3 ResolveXrPenetrationPosition(Vector3 desiredPos, Vector3 anchorPos)` — game-side **private** (native token `..._Private_Vector3_Vector3_Vector3_0`, decl :173) | :681–693 | pure `IL2CPP.il2cpp_runtime_invoke` wrapper (token 100663914). NO real logic |
| HasBlockingOverlapAt | CONFIRMED | `bool HasBlockingOverlapAt(Vector3 worldPos)` — private (token :179); `[CallerCount(5)]` | :722–733 | pure runtime_invoke wrapper (token 100663917) |
| TryFindEscapeDistance | CONFIRMED | `bool TryFindEscapeDistance(Vector3 origin, Vector3 direction, out float escapeDistance)` — private (token :177) | :707–719 | pure runtime_invoke wrapper (token 100663916) |
| GetConversationHalfExtentsWorld | CONFIRMED | `Vector3 GetConversationHalfExtentsWorld()` — private (token :181) | :735–746 | pure runtime_invoke wrapper (token 100663918) |

All seven exist. Fields are exposed as interop property wrappers reading native instance memory; the four methods are public interop stubs whose bodies are exclusively `il2cpp_runtime_invoke` trampolines into the IL2CPP runtime — zero algorithmic content in the dump.

## C2 — Dump is a managed-wrapper decompile: CONFIRMED

- Every method body in CURXC is `IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_*, ...)` + unbox/pool-get; class identity via `IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ConversationUIRectXController")` (CURXC:773). Fields are raw pointer arithmetic on `il2cpp_field_get_offset`. These are Il2CppInterop-generated wrapper types, not game C#.
- Provenance notes: INDEX.txt:1–5 — "Game-side surface touched by v3.2.0 ... Members below extracted from the 3.2.0 binary's own references (decompiled source), not from prose"; INDEX.txt also records "Dynamic / unresolved in decomp" (pointerEnter, What/WhatLove, RuntimeUtilities) as-is. File headers carry no per-file provenance comments (usings only).
- **Can verify from these files:** member names, exact signatures, field/property/method kind, native visibility (`_Private_` token suffixes), call topology (CallerCount / CachedScanResults xref ranges), knob names+types (xrCollisionLayers LayerMask, xrEscapeBinaryIterations int, xrOverlapBuffer `Il2CppReferenceArray<Collider>` :498, etc.).
- **Cannot verify:** any native algorithm — which Physics API `HasBlockingOverlapAt` calls, its layer/trigger filters, cone constants, whether `SyncToCharacterWorldXR` (wrapper at :622) internally uses characterAnchor + the penetration resolver, default values of the xr* knobs, or anything inside `IKA9nt.Encrypter` beyond the pump carrier.

## C3 — No face-occlusion / visibility detector: CONFIRMED

- Case-insensitive grep of the whole dump dir for `occlu|visib|obscure|screen-space|ScreenPoint|WorldToScreen|WorldToViewport`: **0 matches** in all 6 files.
- Full native method table of CURXC (:160–183) contains no visibility-type member. Nearest camera-touching members are placement inputs, not tests: `GetCanvasCamera` (:166 token), `xrCamera`/`worldCamera` fields, `ClampScreenXToSafeArea` (flat-display safe-area clamp, not occlusion).
- What the penetration API actually is, from names/shapes: `HasBlockingOverlapAt(Vector3)` + `xrOverlapBuffer: Il2CppReferenceArray<Collider>` (:498) + `xrCollisionLayers: LayerMask` → collider-overlap (OverlapSphere-style) test at a world position; `TryFindEscapeDistance(origin, direction, out dist)` + `xrEscapeProbeStep/xrMaxEscapeDistance/xrEscapePadding/xrEscapeBinaryIterations` → stepped/binary-search ray probe for a free distance; `ResolveXrPenetrationPosition(desiredPos, anchorPos)` → top-level resolver; `GetConversationHalfExtentsWorld()` → panel half-extents for the overlap volume; `xrIncludeTriggerColliders`/`xrCollisionThickness` → its trigger/shape policy knobs. Nothing camera-relative or face-relative anywhere. (Caveat per C2: native bodies unseen; the conclusion rests on the complete member inventory — no member could host a face test.)

## C4 — v3.8.2 Step() placement sequence: CONFIRMED (all six stages, DHF line numbers)

1. **Camera-forward dialogue position** — DHF:971 `val3 = cam.transform.position + _anchorFwd * Distance + Vector3.up * HeightBias`; `_anchorFwd` Slerps toward cam-forward only past ConeDeg (DHF:966–970); `Distance = 0.9f` (DHF:36), `HeightBias = 0.05f` (DHF:44).
2. **SphereCast** — DHF:988 `Physics.SphereCast(cam.position + Vector3.up*HeightBias, 0.22f, _anchorFwd, out val6, Distance, -1)` → origin camera (+lift), radius **0.22** ✓, dir anchor-forward ✓, max distance **Distance = 0.9** ✓, layerMask -1 (everything).
3. **Park before hit** — DHF:990–991 `if (flag) val5 = val6.point - _anchorFwd * 0.24f;` ✓ (0.24 = Radius+0.02, ledger §1).
4. **SideHug on characterAnchor** — DHF:993 `val5 = SideHug(val5, cam.transform.position);`; SideHug body DHF:67–110 uses `CharAnchor` (game `characterAnchor` read via PLG:2032–2042 `ReadCharAnchor`, assigned PLG:2077, null-preserving 1-arg attach per 3.8.2 fix f9bac5a).
5. **Two-pass push-out** — DHF:995 `for (int i = 0; i < 2; i++)` → DHF:997 `Physics.OverlapSphereNonAlloc(val5, 0.22f, HitBuffer)`; **unconditional** (no gate on `flag`; only Self(on:false/true) wrap at :986/:1040) ✓.
6. **Smoothing** — DHF:1053–1062 `IL_04bc:` blocked→`val3=_lastAdjPos`; DHF:1060 `Vector3.Lerp(owned.position, val3, num)` with `num = 1-exp(-FollowK*dt)` (:964); `SetPositionAndRotation` :1064.
- **SphereCast does NOT test face coverage**: it is a physics sphere sweep against colliders (:988); no camera-visibility, viewport or screen-space math anywhere in StepBodyReal. CONFIRMED.
- **SideHug performs NO visibility test**: body :67–110 is pure geometry — NPC facing axis (`CharAnchor.forward` projected on plane), side = `Cross(up, fwd)`, camera-side dot with commit deadband (`toward * _escapeSide < -0.15f` to flip), FrontConeDeg 60 margin loop, CamMinDist 0.45 loop. No Camera object, no occlusion query. CONFIRMED.

## C5 — Trigger discrepancy vs DEPLOYED DLL: enumeration CONFIRMED; premise "SideHug Overlaps probe" REFUTED; **candidate10 fix ABSENT from deployed v3.8.2**

Every Physics call site in DHF (mirror == hooks mirror, md5 above):

| # | Site | Exact call | Trigger argument |
|---|---|---|---|
| 1 | DHF:632 (CollectMoves scan, not placement) | `Physics.OverlapSphereNonAlloc(owned.position + Vector3.up*HeightBias, 1.4f, ScanBuffer)` | **none — 3-arg overload, default** |
| 2 | DHF:988 (park cast) | `Physics.SphereCast(origin, 0.22f, _anchorFwd, out val6, Distance, -1)` | **none — 6-arg (layerMask=-1), no QueryTriggerInteraction → UseGlobal → Physics.queriesHitTriggers (default false) → triggers IGNORED** |
| 3 | DHF:997 (push-out, ×2 passes via :995) | `Physics.OverlapSphereNonAlloc(val5, 0.22f, HitBuffer)` | **none — 3-arg, default** |
| — | SideHug (DHF:67–110) | **no Physics query at all** | task premise "SideHug Overlaps probe" does not exist in v3.8.2 — REFUTED |

- `Physics.queriesHitTriggers` / `Physics.defaultQueriesHitTriggers`: grep over PLG + DHF → **0 hits**. Never set.
- **Deployed DLL verification** (ilspycmd decompile of md5-verified ad080357… dll): identical call sites DLL:4144 (1.4f scan), DLL:4545 (`Physics.SphereCast(..., 0.22f, _anchorFwd, ref val5, Distance, -1)`), DLL:4554 (`Physics.OverlapSphereNonAlloc(camForwardTarget, 0.22f, ...HitBuffer)`). Grep over the full 4988-line decompile for `QueryTriggerInteraction|queriesHitTriggers` → **0 hits**. Only differences from mirror are ILSpy variable naming (`val5`↔`camForwardTarget`, same expressions) and interop cast shapes → **mirror == deployed behaviorally confirmed at every physics call site, beyond md5**.
- **Critical finding:** the candidate10 fix does NOT exist in v3.8.2. Git archaeology: commit `0bcbf71` (CHANGELOG.md:151–156, "All four probe calls now pass QueryTriggerInteraction.Collide") added Collide to the *candidate-lineage* DHF; the 3.7.0 "restore VR implementation verbatim to locked baseline" commits (`519c9ef`, `7177bce`, `8efb86e`) replaced DHF wholesale and **dropped the Collide arguments**; 3.7.2/3.8.x were rebuilt from the restored baseline (current DHF log: 8efb86e → 7e95b80 → 0e4285a → 66ea48f → a84188e → f9bac5a) and never re-added them. Therefore the deployed build is in exactly the ledger §8 "chars=0" trigger-blind state, and §9's "MUST be trigger-aware" requirement is unmet in the shipping binary.

## C6 — Design assessment: headset-to-body occlusion-driven placement bias

**Math correctness (world-space Canvas rect).** `RectTransform.GetWorldCorners()` is valid only when the canvas renderMode is WorldSpace (or WorldSpace-compatible); for ScreenSpaceOverlay/Camera the corners are degenerate — the game exposes `rootCanvas` (CURXC field) and the mod already logs renderMode in the dossier line (PLG), so gate the feature on renderMode == WorldSpace and no-op otherwise. Prefer a **local-space containment test** over a world-corner polygon test: transform the ray/sample into the rect's local space and test |x| ≤ width/2 (+pivot offset), |y| ≤ height/2 — this is automatically correct under rotation, arbitrary scale, and **negative scale** (world-corner winding flips under mirrored transforms; local-space tests don't care). Ray-vs-plane: plane normal = rect transform.forward (double-sided: accept hits from either side, since the dialog is readable both ways — but verify against the game's actual facing rule), t = dot(planePt−camOrigin, n)/dot(rayDir, n); require t > ε and t < ‖sample−cam‖ (squared-distance compare, no sqrt) and local hit inside rect → sample occluded. Panel behind camera (t ≤ 0) or ray nearly parallel to plane (|dot(rayDir,n)| < ε) → treat as NOT occluding, never as occluded.

**Score, not binary.** 5–9 sample points on the whole body (owner revision): head/top, both eye line, chest, both shoulders/outer body points via CharAnchor + fixed humanoid offsets scaled by anchor lossyScale. score = occluded/total. This gives a graded signal and avoids single-ray knife-edge reactions.

**Determinism / commit + deadband.** Score may be evaluated per gated eval, but the SIDE must be committed state with a deadband mirroring the existing `_commitDir` pattern (flip only when opposite-side score exceeds committed by a margin, e.g. Δ > 0.25; release to normal position only after N consecutive clear evals — hysteresis against boundary flapping). Never write placement from a per-frame continuous score: that is the springing the ledger §9 explicitly killed. Keep occlusion-side state **separate** from `_commitDir` (push-out's commitment) — one writer per quantity, sequential evaluation only (ledger §3 desync rule: two writers = jitter).

**Hook point (prose sketch).** Inside StepBodyReal's gated block (rides the existing 100 ms / >15° gate — no extra per-frame cost): after DHF:993 (`val5 = SideHug(...)`) and **before** DHF:995 (the unconditional 2-pass push-out). Sequence: (a) bail to no-op if CharAnchor == null, conversationRect/rootCanvas unresolved, or renderMode ≠ WorldSpace (deterministic fallback = current behavior, same policy as SideHug's null-anchor return); (b) compute score at current val5 and, if score > 0, at the mirrored-side SideHug target; (c) pick the clearing side, commit with deadband, assign val5; (d) fall through — push-out then runs unconditionally on the biased point and remains the final physical constraint (§8: bias on top, never a gate; and never re-bias after push-out or the two writers fight and the margin gets eaten). Interaction with the front/reverse cone margin: SideHug's FrontConeDeg loop stays as the geometric prior; occlusion is evaluated on its output and may override laterally, but the committed side must satisfy BOTH the cone rule and the occlusion rule when both are computable (cone rule is cheaper and always available). Telemetry: `[occ] score=… side=… committed=…` at 1 Hz behind dialogDebug, per the telemetry dictionary discipline.

**Failure modes.** Panel has no collider — fine, the test is analytical (rect geometry), independent of Physics; note this also means C5's trigger-blindness does NOT affect the occlusion test itself, only the push-out that protects the final position. Rect behind camera / parallel — skip as not-occluding (above). Anchor null — skip the feature this eval (SideHug already falls back to camera-forward). Stereo — use the single ResolveCam() camera already used for placement (ledger §2 one-cam discipline); per-eye scores would diverge and spring the side.

**Belt-and-braces global flag?** Setting `Physics.queriesHitTriggers = true` globally is **not recommended** as the C5 fix: it mutates global engine state affecting the game's own queries and every other mod (scope beyond the mapped stage), it is unauditable at call sites, and the game's own design (`xrIncludeTriggerColliders` per-controller knob) indicates per-query policy is the intended pattern. The surgical, doctrine-consistent fix is the candidate10 pattern: pass `QueryTriggerInteraction.Collide` explicitly at the three call sites (DHF:632/:988/:997). If a global flag is ever adopted anyway, set it once at plugin load, record it in the ledger, and audit game-side query behavior — but that is an owner decision, not a review recommendation.

## Anything that contradicts ledger §8/§9 rules

1. **§9 VIOLATED (shipping binary):** "Sandwich detection probe MUST be trigger-aware (QueryTriggerInteraction.Collide) ... Non-trigger probes make the escape never fire in the exact case it exists for." Deployed v3.8.2 (md5 ad080357…) contains **zero** Collide arguments (DLL grep: 0 hits); all three physics queries use defaults → trigger-blind, the exact §8 "chars=0" condition. The candidate10 fix (0bcbf71) was silently dropped by the 3.7.0 verbatim-baseline restore and never re-applied on the 3.8.x line.
2. **§8/anti-reversion process gap:** the restore (519c9ef/7177bce/8efb86e, "stop straying from working impl") removed a gated token (Collide) without a recorded ledger row; the anti-reversion rule ("any edit that removes/renames a gated token is a regression until proven in VR") was breached in substance — vr_gate.py evidently does not guard the Collide token (it is absent from every current mirror).
3. **§1 stale knob value (minor):** ledger §1 says push-out margin "Radius+0.05"; code uses `magnitude + 0.22f + 0.1f` (DHF:1016; DLL:4577) — i.e. +0.10, matching §8's anti-clip "Radius+0.10". §1 row is stale doc, not a code defect.
4. **§8 rule "push-out UNCONDITIONAL": SATISFIED** — DHF:995–997 runs unconditionally after SideHug; §9 "hug shifts val5 BEFORE the push-out" confirmed (:993 before :995). No violation here.
5. §9 side-commit deadband (`toward * _escapeSide < -0.15f`) confirmed verbatim in mirror (DHF:90) and DLL (:3571).

## Open questions for the owner

1. Was dropping candidate10's Collide arguments in the 3.7.0 verbatim restore intentional ("stop straying from working impl") or accidental? If accidental, the side-hug + any occlusion work should be rebased on trigger-aware probes; if intentional, §9's "MUST" line needs amending — currently the ledger and the binary disagree.
2. Has the 3.8.x side-hug line been validated in VR against a trigger-collider NPC at all? (AGENTS.md: "Side-hug placement line (3.7.1-3.8.x) is candidate, unverified"; current lock is f2e0f7f9 / v3.7.0.)
3. Default value of the game's `xrIncludeTriggerColliders` knob is unknowable from the wrapper dump (native init) — observable only via runtime read or IL2CPP metadata; worth one runtime probe before deciding whether the mod should mirror the game's trigger policy.
4. For C6: confirm the dialog canvas renderMode in the VR path (dossier log line already prints it) — the whole analytical test is only valid for WorldSpace; if the XR path uses a screen-space canvas on a camera, the test must be re-planned in screen space.
5. Should the occlusion side state be a third committed state alongside `_escapeSide`/`_commitDir`, or folded into `_escapeSide`'s commit? Folding risks coupling push-out and occlusion commitments (two mechanisms, one state = surprising flips); recommendation: separate state, same deadband pattern.
