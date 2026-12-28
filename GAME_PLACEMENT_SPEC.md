# GAME PLACEMENT SPEC — how Lunar positions the dialog text box (VR + flat)

Source of truth: il2cpp dump `Lunar_VR_Work/dump_full/dump.cs`
`public class ConversationUIRectXController : MonoBehaviour` @ **line 159753** (TypeDefIndex 1694).
Pure IL2CPP (no managed DLLs) → bodies are native; semantics recovered from
serialized fields + tooltips + method inventory + RVAs below.

## 1. Serialized placement fields (offsets in bytes)

| Field | Off | Tooltip / meaning |
|---|---|---|
| `RectTransform conversationRect` | 0x20 | The dialog canvas rect we drive/weld. |
| `Transform characterAnchor` | 0x28 | Character head — the game's assumed "who is talking" reference point. |
| `Camera worldCamera` | 0x30 | "未設定時は Camera.main" (flat display camera). |
| `float screenOffsetX` | 0x38 | Screen-space X offset in px; "マイナスでキャラより左" (negative = left of character) — the developer-intended LEFT/RIGHT placement. |
| `float flatBaseWidth/Height` | 0x3C/0x40 | Reference resolution for flat-display scaling (GetScaledScreenOffsetXForFlatDisplay). |
| `float uiWidthScreenPixels` | 0x44 | Clamp width for ClampScreenXToSafeArea. |
| `XrPlacementForwardMode xrPlacementForwardMode` | 0x48 | 0 = AnchorToXrCamera, 1 = ParentLocal. |
| `Camera xrCamera` | 0x50 | HMD camera slot (separate from worldCamera). |
| `float xrForwardDistance` | 0x58 | Metres forward (ParentLocal: parent local +Z; AnchorToXrCamera: along anchor→camera). |
| `float xrHeightOffset` | 0x5C | World up (AnchorToXrCamera) / parent local +Y (ParentLocal). |
| `Transform xrPlacementParent` | 0x60 | ParentLocal reference (default: conversationRect's parent). |
| `float xrMetersPerScreenPixel` | 0x68 | Converts screenOffsetX px → world lateral metres. |
| `int xrYawSign` | 0x6C | "Y軸回頭の向き補正。1=そのまま、-1=反転（裏返り対策)" — the game's own anti-mirror yaw compensation. |
| `bool xrAvoidColliderPenetration` | 0x70 | Native avoidance on/off. |
| `LayerMask xrCollisionLayers` | 0x74 | Probe mask. |
| `bool xrIncludeTriggerColliders` | 0x78 | Trigger probe option. |
| `float xrCollisionThickness` | 0x7C | Probe thickness. |
| `float xrEscapeProbeStep` | 0x80 | Escape probe step. |
| `float xrMaxEscapeDistance` | 0x84 | Max escape distance. |
| `float xrEscapePadding` | 0x88 | Escape padding. |
| `int xrEscapeBinaryIterations` | 0x8C | Binary-search iterations for escape distance. |
| `Canvas rootCanvas` | 0x90 | Cached root canvas (the weld target). |
| `Collider[] xrOverlapBuffer` | 0x98 | Native overlap buffer. |
| `int xrAppliedYawSign` | 0xA0 | Latched applied yaw sign. |

## 2. Method inventory (RVA) — the placement pipeline

| Method | RVA | Role |
|---|---|---|
| `SyncToCharacterScreenX` (public) | 0x5EF230 | FLAT path: project characterAnchor to screen, add screenOffsetX (scaled by flatBase*, clamped by uiWidthScreenPixels), place rect at that screen X. |
| `SyncToCharacterWorldXR` (private) | 0x5EF670 | XR path: forward per mode; distance xrForwardDistance; height xrHeightOffset; yaw sign via ApplyXrYawSignFromCurrentRotation (0x5EDB60); then ResolveXrPenetrationPosition. |
| `Validate` (private) | 0x5F00C0 | Per-frame re-place guard (we postfix re-assert). |
| `ResolveXrPenetrationPosition` (private) | 0x5EEBC0 | Escape logic: HasBlockingOverlapAt (0x5EE310) + TryFindEscapeDistance (0x5EFD80, binary search) + MovesTowardAnchor (0x5EE610) + GetConversationHalfExtentsWorld (0x5EDFA0) + OrthonormalRightTowardCamera (0x5EE9E0). |
| `WaitXRCheckedThenRefreshXrCamera` (private) | 0x5F03B0 | Async XR camera wait coroutine. |
| `ClampScreenXToSafeArea` / `GetScaledScreenOffsetXForFlatDisplay` | 0x5EDDC0 / 0x5EE080 | Flat-path screen X clamp/scale helpers. |

NOTE: `ConversationUIRectXController_full.cs` now contains the COMPLETE class
slice (dump.cs 159753–159889). NotificationManager/Stacking bodies are native
IL2CPP and remain UNPROVEN — see MASTER §1 omitted-scope note.
| Others | — | Awake/Start/ClampScreenXToSafeArea/GetScaledScreenOffsetXForFlatDisplay/GetCanvasCamera/UsesXrCameraForPlacement/GetXrPlacementParent/GetVisualForwardForEscape/.ctor. |

## 3. Animator question — NO

- `ConversationUIRectXController` contains **no Animator/Animation member**.
- `NotificationStacking` (TypeDefIndex 2159) also has none; popup sequencing is the
  `StartNotification` coroutine (delay 0x20, list 0x28, current 0x30).
- The only `Animator` in the dialog vicinity is `barAnimatior` (0x60) on a MUIP
  bar widget (`Michsky.MUIP` namespace) — decorative, not placement.
⇒ VR box position is **purely procedural** via the two Sync methods above.

## 4. Predefined-coords spec vs OUR relative spec

**Game (predefined):** box sits at a pose the developer authored around
`characterAnchor` — flat: screen X = char screen X + screenOffsetX (left/right as
authored, clamped); XR: anchor→camera forward * xrForwardDistance + xrHeightOffset,
yaw-sign compensated, collider-escaped. Assumes a fixed standing position.

**Ours (relative, disregards predefined):** while `AnyControlled()`,
`DialogXrPrefix` returns false → vanilla never writes. Central pose each pump:
`pos = camPos + anchorFwd*Distance(0.9) + up*HeightBias(0.05)`;
`rot = Slerp(LookRotation(anchorYaw), LookRotation(cam.forward), PitchBlend 0.15)`;
avoidance = park-at-hit + 2-pass push-out (Radius 0.22, margins +0.02/+0.05)
**plus** collider-free 0.6 m lateral sphere reject around `characterAnchor`;
all `Canvas - Conv*` roots of every instance chain welded to the one pose.

## 5. Current issues (open at time of writing)

1. 16:41 "hallway text" — one unexplained escaped instance; watch `[weld] uiCaches=N`.
2. Clipping reject added (0.6 m anchor sphere) — verify in headset.
3. Mirror: latched yaw-base + Y180 (det>0) — locked, evidence in ledger §3.
4. `_moves` must stay position-only for TMP (rotation authority = AlignFacing 1 Hz).

## 6. Debug log map (BepInEx LogOutput.log)

| Line | Meaning |
|---|---|
| `[camcheck] sel=… xr=… cyc= coll= writes= scans= act=` | 1 Hz camera validation + op rates (coll ≤10/s). |
| `[weld] uiCaches=N convRoots=M [names]` | weld coverage per refresh (2 s). |
| `[facetext] name=… localRot= fwd= toCamDot= root= detSign= inMoves= item3=` | per-text facing proof window. |
| `[dialog] follow rect=… rectPos= camPos= dist= wr= tp= dt=` | pose write-back proof (wr≈0). |
| `[canvas] attach name=… mode=… wpos= wscale=` | canvas map at attach. |

## 7. Revert / extend pointers

- `WELD_REFERENCE.md` — verbatim weld/consumer/AddMove blocks (md5 1eaebe07…).
- `DIALOG_BEHAVIOR_LEDGER.md` — every knob + symptom→touch decision table.
- `CHANGELOG.md` — version ledger.