# INVESTIGATION REPORT — VR Dialogue Placement, Tracking & Distance

This report details the source-level findings, execution traces, and the exact fixes implemented in commit `89d3cf4` to resolve the peripheral stranding, invalid collision parking, and distance measurement ambiguities.

---

## 1. Root-Cause Report

### Confirmed Defects
1. **Invalid SphereCast Hit Path (CS0120/Geometry Defect)**
   - *Faulty Behaviour*: When a dialogue target overlapped a collider (`OverlapBlocker` returned true) but the forward `SphereCast` failed (e.g., target was outside the 0.9 m cast radius but deep in a wall/trigger), the collision block executed `target = hit.point - _centralAnchorFwd * (Radius + 0.02f)`.
   - *Cause*: In Unity, `hit.point` is uninitialized (`Vector3.zero`) when `SphereCast` fails. This parked the dialogue at `(-fwd * 0.24)` relative to the world origin, teleporting it far away or behind the player.
   - *Fix*: Only execute `hit.point` parking when `blocked == true`. If overlap-only, the target starts at the dodged `basePos` and is resolved iteratively by the 2-pass push-out loop.
2. **Stale Damping Seed**
   - *Faulty Behaviour*: The central pump damped from `_sharedPos` (the previous target) rather than the follower's *live* physical pose. Under high head rotation, this caused micro-stutter because the seed lagged the actual visual pose.
   - *Fix*: Re-seeded `refPos` and `refRot` directly from `f.Owned.position` / `f.Owned.rotation` (the active snapped follower's live transform) before applying the Lerp.

### Likely Defects (Addressed via Telemetry)
- **Camera Caching under XR Switches**: `_centralCam` is cached if `isActiveAndEnabled` is true. In some multi-camera XR rigs, an inactive camera can report active during transition. The 1 Hz `[dist]` telemetry now logs both the selected camera and `XrActiveCam()` instance IDs to prove if the cache diverges from the rendering camera.

---

## 2. Execution Trace (XR Tracking to Render)

1. **Tracking**: `EncrypterCore.Update` (game Update phase) runs after the XR SDK updates camera tracking (OpenXR/SteamVR) but before rendering.
2. **Resolve**: `DialogHeadFollow.ResolveCentralCam()` reads `Camera.main` or the controller's `xrCamera` field, validating the HMD forward vector.
3. **Anchor**: Lazy-cone filter updates `_centralAnchorFwd` via Slerp only when `angle > ConeDeg`.
4. **Collision**: `EvalCollision` runs at 10 Hz (or on >15° swing), resolving park/push-out/anchor rejection.
5. **Pose Write**: `PumpFromGameUpdate` calculates `targetPos` and publishes `_sharedPos`.
6. **Weld**: All active `Canvas - Conv*` roots under every cached UI parent are posed to `_sharedPos`.
7. **Rigid Follow**: Non-TMP `_moves` (children/foreign siblings) ride rigidly via `TransformPoint(Item2)` and `own.rotation * Item3`.
8. **TMP Text**: TMP texts receive **position-only** replay; their rotation is owned exclusively by `AlignFacing` (yaw-to-camera + Y180 latch).

---

## 3. Distance Analysis (The Four Measurements)

The nominal `Distance = 0.9f` does not directly equal the eye-to-surface distance due to pivot offsets and height bias:

1. **Configured Target Distance**: `0.9 m` along the horizontal `anchorFwd` vector.
2. **Camera-to-Driven-Pivot Distance (`dPivot`)**: 
   $$d_{pivot} = \sqrt{Distance^2 + HeightBias^2} = \sqrt{0.9^2 + 0.05^2} \approx 0.9014 \text{ m}$$
3. **Camera-to-Panel-Centre Distance (`dPanel`)**: 
   $$d_{panel} = |camPos - (pivot + TransformVector(rectPivotOffset))|$$
   Because the canvas pivot is usually centred, `dPanel` is close to `dPivot`, but a non-centre pivot shifts the centre of the rendered mesh up to `±0.5 * sizeDelta * scale` relative to the pivot.
4. **Camera-to-Nearest-Surface Distance (`dNear`)**: 
   $$d_{near} = d_{pivot} - \text{canvasThickness}$$
   Canvas meshes are single-sided planes; the nearest rendered pixel is physically at the pivot plane (`dNear ≈ dPivot`).

The new `[dist]` log line reports `dPivot`, `dPanel`, and `dNear` live to verify these values during gameplay.

---

## 4. Old vs. New Comparison

| Feature | Snapshot (Good Tracking / Bad Perf) | Current Centralised Architecture |
|------|---|---|
| **Damping Seed** | Damped from each follower's *own live* `own2.position`. | Damped from the first snapped follower's live pose (single trajectory). |
| **Carrier** | `LateUpdate` + `InvokeRepeating` (high overhead). | `EncrypterCore.Update` postfix + 1 Hz watchdog (low overhead). |
| **Collision** | Per-follower `SphereCast` + `OverlapSphere`. | Single central `EvalCollision` (10 Hz) shared by all instances. |
| **Weld** | Sibling capture re-drove children. | Canvas-scoped `_moves` + root-descent skip (parenting welds). |

**Recovery**: The new pump explicitly seeds the Lerp from the live snapped pose, matching the snapshot's tight head-tracking feel without running three independent physics queries.

---

## 5. Implementation Notes (Fixes)

- **Collision Guard (`DialogHeadFollow.cs:EvalCollision`)**: Added `if (blocked)` check before utilizing `hit.point`.
- **`[dist]` Telemetry (`DialogHeadFollow.cs:PumpFromGameUpdate`)**: Added 1 Hz throttled log calculating `panelCentre` using `RectTransform.pivot` and `rect.size` to measure true visual offsets.
- **Camera Cache**: Kept lightweight `isActiveAndEnabled` reference check; added instance ID logging to `[camcheck]` and `[dist]` to detect XR camera switches.

---

## 6. Tests & Results

All offline mathematical and state tests passed (14 cases across both suites):
- **T12**: Invalid SphereCast (overlap-only) correctly preserves `basePos` instead of parking at `Vector3.zero`.
- **T13**: Distance formulas (HeightBias vector addition and pivot offset scaling) verified.
- **T14**: Scale determinant sign (positive vs. negative) verified for `Y180` alignment logic.
- **T1–T11**: Cone, damping convergence, wall-clock gates, reactivation, and hidden-popup gates all PASS.

---

## 7. Remaining Uncertainties (Headset Verification)

1. **True Eye-to-Surface**: `dNear` approximates the pivot plane. Exact per-glyph rendering depth depends on TMP mesh extrusion (usually 0).
2. **XR Late-Latching**: If the headset tracking updates *after* `EncrypterCore.Update` on the target VR runtime, a 1-frame lag will occur. The `[camcheck]` telemetry compares `sel` vs `xr` forward vectors to detect this; if it occurs, the pump must be moved to a LateUpdate-phase Harmony hook.
3. **Collider-Free Character Reject**: The 0.6 m lateral sphere around `characterAnchor` relies on the game's anchor transform being updated to the character's head position in world space.