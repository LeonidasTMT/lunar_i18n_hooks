# MASTER OVERRIDE MAP — every hook, override and mechanism in LunarI18n

Complete inventory (line refs = `work/i18nmod/Plugin.cs` unless noted; DHF = DialogHeadFollow.cs).
Game targets resolved at runtime via il2cpp names/offsets; see GAME_PLACEMENT_SPEC.md.

## 1. Harmony patch surface

| # | Target | Kind | Handler | Effect |
|---|---|---|---|---|
| 1 | `EncrypterCore.Update` | postfix | `SweepTickPost` (P:89, P:926) | SOLE DRIVER: `TestFreeCamTick()` then `PumpFromGameUpdate()` BEFORE the 60-tick scan throttle; throttled ScanTexts/VR discovery. |
| 2 | `ConversationUIRectXController.SyncToCharacterWorldXR` | prefix | `DialogXrPrefix` (P:128, P:2003) | Returns FALSE (vanilla suppressed) while `AnyControlled()` or XR active; captures controller instance via `SetConvController` (feeds characterAnchor reject). |
| 3 | `SyncToCharacterScreenX` | prefix | `DialogXrPrefix` (P:131) | Same suppression for the flat screen-projection path. |
| 4 | `Validate()` | postfix | `ValidatePostfix` (P:136, P:2045) | Last-writer re-assert of `_lastPos/_lastRot` after the game's per-frame pin (bool-return gate preserved). |
| 5 | `ConversationUIRectXController.Start` | postfix | `ConvStartPost` (P:139, P:1993) | Registers controller instances for follower attach + characterAnchor. |
| 6 | VR click / enter / voice-advance methods (several MUIP/VR types) | prefix | `VrClickLog` / `VrEnterLog` / `VoiceAdvanceLog` (P:155-194) | Telemetry + input arbitration (freecam mouse capture vs UI clicks). |
| 7 | Event enter state | prefix | `EventEnterPrefix` (P:253) | Scene/event state observation for attach/detach lifecycle. |
| 8 | XR-active gate method | prefix | `XrGatePrefix` (P:1625, P:1633) | Forces/reads XR active state so `IsXrActive()` behaves on flat display test rig. |

Re-patch path: P:1976-1982 re-installs 2-5 if the first pass missed (scene reload).

Omitted by scope: the JP→EN `TranslateText` prefixes on `Text.set_text` / `TMP_Text.set_text`
(P:74/P:77) — same patch table but a separate translation topic, documented in the
i18n pipeline docs; they also seed the per-line dialog-activation capture.

## 2. Non-Harmony overrides (canvas / camera / objects)

| Mechanism | Where | Behaviour |
|---|---|---|
| `ForceWorldCanvas` | Plugin | Flips any Overlay dialog canvas to WorldSpace; rescales pixel-authored canvas by `0.7f / sizeDelta.x` (strictly positive → no negative scale, review-verified). |
| `HarmonizeCanvases` | Plugin | Nested canvases localScale=1; overlay→WorldSpace; foreign `Conv`-named roots re-parented welding world pose; one-shot `[canvas]` dump (mode/sort/chain/wscale). |
| Animator kill | AttachDialogFollower | Kills `notificationAnimator`/animators on rect + rect.parent (per-frame local-pose holds pinned world writes). |
| Camera resolution | DHF `ResolveCentralCam` | Order: reflective `stereoActiveCamera` → controller `xrCamera` (0x50) → `worldCamera` (0x30) → `Camera.main`; `[camcheck]` 1 Hz HMD-correlation proof. |
| Free camera | `TestFreeCamTick` | Direct `InputSystem.Keyboard.current.backquoteKey` toggle + `Mouse.current` look/strafe; runs BEFORE pump (review P2-b). |
| `IsXrActive` | Plugin:1695 | Stereo-camera presence test; gates vanilla suppression fallback. |

## 3. Dialog object handling (DHF)

| Mechanism | Behaviour |
|---|---|
| Attach gate | `AttachDialogFollower` requires `activeInHierarchy`; 300 ms poll re-attach; re-snap on reactivation (`_wasActive` read). |
| `_moves` capture | `AddMove` filters: skip self/descendants of own; skip foreign `GetComponentInParent<Canvas>()`; skip descendants of welded Conv root; skip scene props (`IsSceneProp` = no Canvas ancestor). `RefreshMoves` early-returns under RigidRoot (no re-growth). |
| Rigid drive | `ApplyCentralPose`: rect `SetPositionAndRotation(_sharedPos,_sharedRot)`; non-TMP moves replay `TransformPoint(Item2)` + `own.rotation*Item3`; TMP moves **position-only**. |
| Facing | `AlignFacing`: base `LookRotation(yaw toward camera)`; `det>0 ⇒ *Y180` latch (content authored local −Z; negative scale cancels); 5° deadband; 1 Hz recheck; proof via `[facetext]`. |
| Weld | Every `Canvas - Conv*` child of EVERY cached UI parent (one per `LilyAsset(Clone)` chain) posed to `_sharedPos/_sharedRot`; 2 s cache refresh; `[weld] uiCaches=N convRoots=M`. |
| Placement math | `PumpFromGameUpdate`: horizontal lazy-cone anchor (Slerp past ConeDeg), `basePos = camPos + anchor*0.9 + up*0.05`, rot `Slerp(flat, LookRotation(cam.forward), 0.15)`, single collision eval. |
| Collision | 10 Hz gate (>15° re-trigger). Park-at-hit (`Radius+0.02`) + 2-pass push-out from collider centres (`Radius+0.05`) + **collider-free 0.6 m lateral sphere reject around characterAnchor (0x28)** — the character has no probe-able collider, so the anchor reject is the torso-clip guard. |
| Collider policy for the box | The dialog canvas carries **no collider** today; probes exclude ownE/own children explicitly. PLAN if the box must become physical: add a `BoxCollider` (trigger) to the Conv root sized `rect.rectTransform.sizeDelta * canvasScale * 0.01` and INCLUDE it in `xrCollisionLayers`-style probes — the ownE exclusion already prevents self-hits; scene props then dodge it via the same push-out. |
| Scene-prop exclusion | `IsSceneProp` = Renderer with no Canvas ancestor (bed/nightstand never enter `_moves`). |

## 4. Config knobs (`Lunar/BepInEx/config/lunar.i18n.cfg` [dialog])

`dialogDistance=0.9` · `dialogHeightBias=0.05` · `dialogFollowK=6` · `dialogConeDeg=20` (live cfg) · `dialogPitchBlend=0.15` · `dialogDebug=true` · `dialogForceFollow=true` · `debugFreeCam=true` · `dialogWorldSpaceForce=false` — **RETIRED dead knob**: the WorldSpace flip + 0.7 rescale + RigidRoot + Harmonize run UNCONDITIONALLY (see DEAD_CODE.md); setting it does nothing.

## 5. Telemetry

`[camcheck]` · `[weld]` · `[facetext]` · `[dialog] follow` (pos/wr/tp/dt) · `[canvas] attach` · `[dialog] dossier` (attach-time canvas map). All gated by `dialogDebug`.

## 6. Revert anchors

- `WELD_REFERENCE.md` — verbatim weld/consumer/AddMove blocks (md5 1eaebe07…).
- `DIALOG_BEHAVIOR_LEDGER.md` — knob table + symptom→touch decision table.
- `GAME_PLACEMENT_SPEC.md` — game-side field/RVA dump + no-animator proof.