> **HISTORICAL** — original design doc (LateUpdate follower, prefix-false, cone 55). Superseded by centralised 14:10+ architecture; retained as revert-design reference.

# VR Dialog Box — Head-Locked Follow Patch Design

## Problem
The conversation canvas (`ConversationUIRectXController`, TypeDefIndex 1694, dump.cs ~L159753) is a
**world-space** canvas placed **once** at display time:
- `SyncToCharacterScreenX()` — flat-display path: projects `characterAnchor` (character's head) to the
  screen via `worldCamera` and offsets by `screenOffsetX` px (`uiWidthScreenPixels` clamp).
- `SyncToCharacterWorldXR()` — XR path: places the rect relative to `characterAnchor` → `xrCamera`
  (mode `xrPlacementForwardMode`: AnchorToXrCamera or ParentLocal), `xrForwardDistance`, `xrHeightOffset`,
  `xrYawSign`, plus one-shot collider escape (`xrAvoidColliderPenetration` binary search).

Result in VR: the box lives at the character/anchor for the whole line. Turn your head and you're staring
at it from a "third-person cuck" angle — exactly the complaint.

## Goal
Box appears where the user is **facing**, at reading distance, upright and damped:
- position = head/camera + yaw-only forward * `distance` (+ small height bias)
- rotation = face the camera (yaw-damped; optional 20% pitch)
- lazy recenter: hold until head yaw leaves the cone (±35° orig, ±55° at 11:24), then glide back (reduces sickness)

## Patch plan (BepInEx + Harmony, lands in `Lunar_VR_Work/i18nmod` or a sibling `lunavrmod`)

### 1. Locate the canvas at runtime
On first dialog display (hook `ConversationUIRectXController.Validate()` postfix or `Start()`):
cache `conversationRect` + `rootCanvas` fields (private; AccessTools.Field).

### 2. Disable the one-shot world placement (XR only)
Harmony **prefix → false** on:
- `SyncToCharacterWorldXR()` (RVA 0x5EF670) — only when an XR camera is active
  (`Camera.main != null && Camera.main.cameraType == CameraType.VR` or `XR tracking` check).
Keep `SyncToCharacterScreenX()` untouched for flat/monitor mode.

### 3. Inject a per-frame follower
`MonoBehaviour DialogHeadFollow` added to the same GameObject (or a persistent plugin component):
```csharp
void LateUpdate() {
    var cam = ResolveCam();           // xrCamera ?? Camera.main; prefer the rig root under XROrigin
    if (!cam) return;
    Vector3 f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
    if (f.sqrMagnitude < 1e-6) f = Vector3.forward;
    // lazy-follow cone: keep last anchor until head yaw deviates > 35 deg
    float yaw = Vector3.SignedAngle(lastF, f, Vector3.up);
    if (Mathf.Abs(yaw) > 35f) lastF = f;
    Vector3 tp = cam.transform.position + lastF * distance + Vector3.up * heightBias;
    Vector3 rp = Vector3.Slerp(transform.position, tp, 1f - Mathf.Exp(-k * Time.deltaTime));
    Quaternion tr = Quaternion.LookRotation(lastF);
    transform.SetPositionAndRotation(Vector3.Lerp(...), Quaternion.Slerp(transform.rotation, tr, 1f - Mathf.Exp(-k2 * Time.deltaTime)));
}
```
Config keys (BepInEx cfg): `dialogDistance=0.9`, `dialogHeightBias=0.05`, `dialogFollowK=10`,
`dialogConeDeg=35`, `dialogYawOnly=true`, `dialogPitchBlend=0.2`.

### 4. Camera resolution in XR
`xrCamera` field is only populated for AnchorToXrCamera mode; for robustness resolve:
`Camera.main` (XR rig child) but drive position from its **parent rig** (`XROrigin` child) so eye-pose
jitter doesn't shake the box; forward from the live camera.

### 5. Collider escape interplay
When follow is on, skip `xrAvoidColliderPenetration` (the box now tracks the head; wall clipping is
handled by the same escape probe if desired — call the existing private method via reflection if we keep
the field true).

### 6. Fallbacks / edge cases
- Flat display: original screen-projection path runs (prefix returns without skip).
- Free-camera bundle (`extrapatch_freecamera`): follow uses the *view* camera, so the dialog stays in
  frame even in free-cam — acceptable, arguably desired.
- Non-VR headset idle: if no XR camera for >2s, restore original placement by re-calling the
  (now-patched-out) original via the original method pointer (keep a Harmony `__original` ref).

## Test checklist
1. VR on, trigger ch1 intro (`…池袋セクサロイド…`): box should sit ~0.9m ahead, upright.
2. Turn head 90°: after cone exit, box glides back into view within ~0.5s, no spin jitter.
3. Look up/down: yaw-only keeps text plane vertical (pitchBlend optional).
4. Love-hotel scene with MagicaCloth motion: no canvas flicker from `MotionInfoDetail` swaps.
5. Flat mode regression: monitor dialog identical to vanilla.

## Effort estimate
- Prefix/postfix + component: ~120 LoC C#, half a day incl. iteration.
- Risk: private field names stable (dump-verified); IL2CPP Harmony on `SyncToCharacterWorldXR` is
  method-body prefix → safe (no generics, no pointers).