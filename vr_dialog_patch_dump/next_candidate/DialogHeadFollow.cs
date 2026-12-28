using System;
using UnityEngine;

namespace LunarI18n
{
    // Lazy head-follow for the world-space conversation canvas.
    // KNOWN-GOOD CENTRALISED ARCHITECTURE (expert 13:30 rebuild):
    //   ONE camera read, ONE anchor/filter advance, ONE collision evaluation per
    //   logical update — the authoritative carrier is EncrypterCore.Update via
    //   PumpFromGameUpdate(). Followers are pure consumers: they copy the
    //   published _sharedPos/_sharedRot verbatim (no independent trajectories).
    //   LateUpdate/InvokeRepeating no longer advance the tracking filter; they
    //   only re-snap unsnapped instances and act as a 1 Hz stall watchdog.
    public class DialogHeadFollow : MonoBehaviour
    {
        public static float Distance = 0.9f;      // metres in front of camera
        public static float HeightBias = 0.05f;   // slight lift above eye line
        public static float FollowK = 6.0f;       // damping rate (1/s)
        public static float ConeDeg = 35.0f;      // lazy-follow cone half-angle
        public static float PitchBlend = 0.15f;   // 0 = yaw-only billboard, 1 = full look-at
        public static bool DebugOn = false;      // VR-follow verbose logging ([dialog] dialogDebug)

        // BepInEx 6: `new ManualLogSource(...)` is an ORPHAN — never attached to the
        // log manager, so every [dialog] telemetry line vanished silently (00:34/01:00
        // runs proved it). Must go through Logger.CreateLogSource to be visible.
        internal static readonly BepInEx.Logging.ManualLogSource _log =
            BepInEx.Logging.Logger.CreateLogSource("LunarI18n");

        private long _dbgMs;

        // The visual is the world-space conversation rect, NOT the controller's own
        // transform. Plugin assigns conversationRect here at attach time; until then
        // (or if absent) fall back to our own transform.
        public RectTransform Target;

        private Transform Owned { get { return Target != null ? (Transform)Target : transform; } }

        private static readonly long _bootTicks = System.Diagnostics.Stopwatch.GetTimestamp();
        internal static long Ms()
        {
            return (System.Diagnostics.Stopwatch.GetTimestamp() - _bootTicks) * 1000L
                 / System.Diagnostics.Stopwatch.Frequency;
        }

        internal static readonly System.Collections.Generic.List<DialogHeadFollow> Active =
            new System.Collections.Generic.List<DialogHeadFollow>();

        private void OnEnable() { if (!Active.Contains(this)) Active.Add(this); }
        private void OnDisable() { Active.Remove(this); }

        // ── Centralised coordinator state (expert 13:30) ─────────────────────
        internal static Camera _centralCam;
        internal static Vector3 _centralAnchorFwd;
        internal static bool _centralHasAnchor;
        internal static int _updateCycle;
        internal static long _lastPumpMs;          // last authoritative pump (watchdog ref)
        private static long _lastPumpWallMs;
        private static long _lastCollMs;           // collision re-eval gate (10 Hz)
        private static Vector3 _centralEvalAnchorFwd;
        private static bool _collHasOffset;
        private static Vector3 _collOffset;        // collision-adjusted delta over base target
        private static long _lastCamCheckMs;
        internal static int _nCamReads, _nColl, _nWrites, _nScans;
        private static long _lastTeleMs;
        private static long _camCensusMs;
        private static long _lastDistMs;

        // ScanInstances cooldown: scene traversal never runs per frame (2 s gate).
        private static long _scanCoolMs = -9999;
        internal static bool NoteScan()
        {
            if (Ms() - _scanCoolMs < 2000) return false;
            _scanCoolMs = Ms();
            _nScans++;
            return true;
        }

        // Carrier-independent pump (setter tick / syncXR prefix): carriers no longer
        // advance the tracking filter — they only activate/recover unsnapped instances.
        internal static void Pump(float dt, string carrier)
        {
            for (int i = 0; i < Active.Count; i++)
                if (Active[i] != null) Active[i].Step(dt, carrier);
        }

        public void Step(float dt) { Step(dt, "unmarked"); }

        // Active-instance gating (oracle 10:52): three NotificationManager instances
        // each own a follower; hidden popups must never be driven and must re-snap
        // when re-activated so every visible instance shares the live camera pose.
        private bool _wasActive;

        internal static Vector3 _sharedPos;
        internal static Quaternion _sharedRot;

        private long _faceCheckMs;

        // snap-OK log throttle state (15k lines/frame-flood was the perf hit)
        private Vector3 _lastLoggedPos;
        private Quaternion _lastLoggedRot;
        private long _lastLoggedLogMs;

        public void Step(float dt, string carrier)
        {
            var ownA = Owned;
            bool act = ownA != null && ownA.gameObject.activeInHierarchy;
            if (!act) { _wasActive = false; return; }
            bool reactivated = !_wasActive;
            _wasActive = true;
            if (!_snapped || reactivated) InitializeAndSnap();  // no pose math here
        }

        internal static Component _convInst;
        private static Transform _charAnchorT;
        internal static void SetConvController(Component c)
        {
            if (c == null) return;
            _convInst = c; _charAnchorT = null;
        }

        private static Transform CharAnchor()
        {
            if (_charAnchorT != null) return _charAnchorT;
            if (_convInst == null) return null;
            _charAnchorT = Plugin.ResolveFieldOrProp(_convInst.GetType(), _convInst, "characterAnchor") as Transform;
            return _charAnchorT;
        }

        internal static bool AnyControlled()
        {
            foreach (var f in Active)
                if (f != null && f._snapped && f.Owned != null) return true;
            return false;
        }

        private bool _keepAliveStarted;
        internal bool _snapped;

        // Immediate initial placement, separate from continuous damping (expert P3).
        public void InitializeAndSnap()
        {
            _snapCount++;
            var cam = ResolveCam();
            var own = Owned;
            if (cam == null)
            {
                _log.LogInfo("[dialog] snap FAIL: no camera");
                return;
            }
            // snapshot-exact known-good placement: horizontal anchor for the
            // position (stable height, never sinks under/behind), camera forward
            // for the view-plane rotation blend
            Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
            if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 fwdFull = cam.transform.forward;
            if (fwdFull.sqrMagnitude < 1e-6f) fwdFull = Vector3.forward;
            fwdFull.Normalize();
            _anchorFwd = fwd;
            _hasAnchor = true;
            Vector3 target = cam.transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
            // face TOWARD the viewer: LookRotation(cam.forward) points the panel's
            // +Z away from the player -> single-sided TMP reads mirrored (back face)
            Vector3 toCamS = cam.transform.position - own.position;
            if (toCamS.sqrMagnitude < 1e-6f) toCamS = -_anchorFwd;
            Vector3 yawS = Vector3.ProjectOnPlane(toCamS, Vector3.up);
            if (yawS.sqrMagnitude < 1e-6f) yawS = -_anchorFwd;
            Quaternion full = Quaternion.LookRotation(toCamS.normalized, Vector3.up);
            Quaternion flat = Quaternion.LookRotation(yawS.normalized, Vector3.up);
            Quaternion rot = Quaternion.Slerp(flat, full, PitchBlend);
            Vector3 from = own.position;
            if (!_collected) CollectMoves();
            own.SetPositionAndRotation(target, rot);
            _sharedPos = target; _sharedRot = rot;   // seed consumers until first pump
            // text-plane facing fix: TMP children authored facing away read mirrored
            // in world space; flip 180 deg about Y so they match the box
            foreach (var tt in own.GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (tt != null) AlignFacing(tt.transform, own, cam);
            FinishSnap(cam, from, target);
        }

        // facing fix must survive animations/reactivation — rechecked at 1 Hz from
        // the central apply loop (expert: not per-follower per-frame)
        private void FixFacingRecheck(Camera cam)
        {
            if (cam == null) return;
            var ownR = Owned;
            if (ownR == null) return;
            foreach (var tt in ownR.GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (tt != null) AlignFacing(tt.transform, ownR, cam);
            // spawned per-line text lives in _moves (sibling of rect), not under it
            foreach (var mv in _moves)
            {
                if (mv == null || mv.Item1 == null) continue;
                var tt = mv.Item1.GetComponent<TMPro.TMP_Text>();
                if (tt != null)
                {
                    var c = mv.Item1.GetComponentInParent<Canvas>();
                    AlignFacing(mv.Item1, c != null ? c.transform : ownR, cam);
                }
            }
        }

        // deterministic facing: snap the text's WORLD rotation to the rect's so
        // box and text always present the same face. The old 180deg local-flip
        // heuristic fought animations and left single-sided TMP mirrored whenever
        // the flip landed twice (or zero times) across reactivation.
        private static void AlignFacing(Transform ttT, Transform alignTo, Camera cam)
        {
            if (ttT == null || alignTo == null || cam == null) return;
            Vector3 toCam = cam.transform.position - ttT.position;
            if (toCam.sqrMagnitude < 1e-6f) return;
            toCam.Normalize();
            // B: content authored on local -Z, or a negative scale chain, renders
            // mirrored at the plain root rotation -> compensate with Y180. C: the
            // exact world snap also erases any authored roll (14:40:13 shot).
            // root-convention-independent base: yaw toward the camera. The text
            // reads when its world forward points AWAY from the viewer (content
            // authored on local -Z), so base*Y180 with det>0. Deriving from
            // alignTo.rotation broke when the root flipped to view-plane facing
            // (15:48-15:50 inverted-text regression).
            Vector3 yawT = Vector3.ProjectOnPlane(toCam, Vector3.up);
            if (yawT.sqrMagnitude < 1e-6f) yawT = Vector3.forward;
            Quaternion rot = Quaternion.LookRotation(yawT.normalized, Vector3.up);
            float det = ScaleDetSign(ttT, alignTo);
            if (det > 0f)
                rot = rot * Quaternion.Euler(0f, 180f, 0f);
            // Evidence-driven default: the plain-root branch (root facing camera,
            // positive scale chain) rendered MIRRORED in every 14:38-14:40 shot ->
            // content is authored on local -Z. Y180 is the default; a negative
            // scale chain mirrors once, so Y180 cancels it instead (identity).
            // backFace (root facing away) also needs the flip to present +Z.
            if (Quaternion.Angle(ttT.rotation, rot) > 5f)
                ttT.rotation = rot;
        }

        // product of per-node localScale determinants from t up to (exclusive) stop
        private static float ScaleDetSign(Transform t, Transform stop)
        {
            float s = 1f;
            for (Transform x = t; x != null && x != stop; x = x.parent)
                s *= x.localScale.x * x.localScale.y * x.localScale.z;
            return s;
        }

        private void FinishSnap(Camera cam, Vector3 from, Vector3 target)
        {
            var own = Owned;
            if (own == null) return;
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = own.TransformPoint(mv.Item2);
                if (t.GetComponent<TMPro.TMP_Text>() == null)
                    t.rotation = own.rotation * mv.Item3;
            }
            _snapped = true;
            _lastPos = target; _lastRot = own.rotation;
            var xcam = XrActiveCam();
            bool logPose = (own.position - _lastLoggedPos).sqrMagnitude > 0.000025f
                || Quaternion.Angle(own.rotation, _lastLoggedRot) > 0.5f;
            if (logPose || Ms() - _lastLoggedLogMs > 1000)
            {
                _lastLoggedPos = own.position; _lastLoggedRot = own.rotation; _lastLoggedLogMs = Ms();
                _log.LogInfo(string.Format(
                    "[dialog] snap OK rect={0} from={1} to={2} cam={3}({4}) xrCam={5}({6}) match={7} rectPos={8} camPos={9}",
                    own.name, from, target, cam.GetInstanceID(), cam.name,
                    xcam != null ? xcam.GetInstanceID() : -1,
                    xcam != null ? xcam.name : "none",
                    xcam != null ? (xcam.GetInstanceID() == cam.GetInstanceID()).ToString() : "n/a",
                    target, cam.transform.position));
                LogHierarchy(own, cam);
            }
            if (!_keepAliveStarted)
            {
                _keepAliveStarted = true;
                // 1 Hz watchdog ONLY: re-pumps if the authoritative carrier stalls >250 ms
                InvokeRepeating("KeepAliveTick", 1.0f, 1.0f);
            }
        }

        private void KeepAliveTick()
        {
            // watchdog: the EncrypterCore.Update carrier owns continuous tracking;
            // this only recovers if that pump has gone stale
            if (Ms() - _lastPumpMs > 250) PumpFromGameUpdate();
        }

        private void LogHierarchy(Transform own, Camera cam)
        {
            try
            {
                var sb = new System.Text.StringBuilder("[dialog] hierarchy rect=");
                sb.Append(own.name);
                Transform t = own;
                for (int d = 0; d < 6 && t != null; d++)
                {
                    sb.Append(" <- ");
                    sb.Append(t.parent != null ? t.parent.name : "ROOT");
                    t = t.parent;
                }
                var canvas = own.GetComponentInParent<Canvas>();
                sb.Append(" canvas=").Append(canvas != null ? canvas.name + "/" + canvas.renderMode : "NULL");
                sb.Append(" children=").Append(own.childCount);
                for (int i = 0; i < own.childCount && i < 5; i++) sb.Append(' ').Append(own.GetChild(i).name);
                _log.LogInfo(sb.ToString());
            }
            catch (System.Exception e) { _log.LogWarning("[dialog] hierarchy log fail: " + e.Message); }
        }

        // ── Central tracking driver (sole authoritative movement path) ───────
        public static void PumpFromGameUpdate()
        {
            long now = Ms();
            float dt = _lastPumpWallMs == 0 ? 0.016f
                : Mathf.Clamp((now - _lastPumpWallMs) / 1000f, 0.001f, 0.05f);
            _lastPumpWallMs = now;

            var cam = ResolveCentralCam();
            if (cam == null) return;
            _updateCycle++;
            _lastPumpMs = now;

            // snapshot-exact known-good placement: horizontal anchor for the
            // position (stable height, never sinks under/behind), camera forward
            // for the view-plane rotation blend
            Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
            if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 fwdFull = cam.transform.forward;
            if (fwdFull.sqrMagnitude < 1e-6f) fwdFull = Vector3.forward;
            fwdFull.Normalize();

            float k = 1.0f - Mathf.Exp(-FollowK * dt);

            // known-good lazy cone: anchor eases ONLY past the cone threshold
            // (snapshot behaviour; the in-cone 0.35 continuous pull is removed)
            if (!_centralHasAnchor) { _centralAnchorFwd = fwd; _centralHasAnchor = true; }
            else if (Vector3.Angle(_centralAnchorFwd, fwd) > ConeDeg)
                _centralAnchorFwd = Vector3.Slerp(_centralAnchorFwd, fwd, k);

            Vector3 basePos = cam.transform.position + _centralAnchorFwd * Distance
                            + Vector3.up * HeightBias;

            // collision ONCE per 100 ms (or >15deg anchor swing): cache the offset
            // between the adjusted and base target; between evals the offset rides
            // the moving base so the box still tracks translation without queries.
            if (Ms() - _lastCollMs >= 100 ||
                Vector3.Angle(_centralAnchorFwd, _centralEvalAnchorFwd) > 15f)
            {
                _lastCollMs = Ms();
                _centralEvalAnchorFwd = _centralAnchorFwd;
                _nColl++;
                Vector3 adj;
                _collHasOffset = EvalCollision(cam, basePos, out adj);
                _collOffset = adj - basePos;
            }
            Vector3 targetPos = basePos + (_collHasOffset ? _collOffset : Vector3.zero);

            // snapshot-exact orientation: flat = anchor yaw, full = camera
            // forward (view-plane parallel), blended by PitchBlend
            Quaternion flat = Quaternion.LookRotation(_centralAnchorFwd, Vector3.up);
            Quaternion full = Quaternion.LookRotation(fwdFull, Vector3.up);
            Quaternion targetRot = Quaternion.Slerp(flat, full, PitchBlend);

            // damp from the first snapped consumer's live pose (single trajectory)
            Vector3 refPos = _sharedPos;
            Quaternion refRot = _sharedRot;
            foreach (var f in Active)
            {
                if (f == null || !f._snapped) continue;
                var o = f.Owned;
                if (o != null) { refPos = o.position; refRot = o.rotation; break; }
            }
            _sharedPos = Vector3.Lerp(refPos, targetPos, k);
            _sharedRot = Quaternion.Slerp(refRot, targetRot, k);

            // three visual consumers, one authoritative pose — no independent math
            foreach (var f in Active)
                if (f != null && f._snapped && f.Owned != null &&
                    f.Owned.gameObject.activeInHierarchy) f.ApplyCentralPose(cam);

            // weld EVERY dialog canvas root (sibling NotificationManager instances)
            // to the same pose: un-driven sibling Conv canvases stayed parked at
            // the game's default far placement while our follower moved its own
            // rect -> text floating far from the camera (14:39 shot)
            if (_uiCaches == null || now - _uiCacheMs > 2000)
            {
                _uiCacheMs = now;
                _uiCaches = new System.Collections.Generic.List<Transform>();
                foreach (var f in Active)
                {
                    if (f == null || f.Owned == null) continue;
                    for (Transform p = f.Owned.parent; p != null; p = p.parent)
                    {
                        bool hasConv = false;
                        foreach (Transform ch in p)
                            if (ch.name.StartsWith("Canvas - Conv")) { hasConv = true; break; }
                        if (hasConv)
                        {
                            bool dup = false;
                            foreach (var u in _uiCaches) if (u == p) { dup = true; break; }
                            if (!dup) _uiCaches.Add(p);
                            break;
                        }
                    }
                }
                var names = new System.Text.StringBuilder();
                int n = 0;
                foreach (var ui in _uiCaches)
                    foreach (Transform ch in ui)
                        if (ch.name.StartsWith("Canvas - Conv")) { n++; names.Append(ch.name).Append(' '); }
                _log.LogInfo(string.Format("[weld] uiCaches={0} convRoots={1} [{2}]", _uiCaches.Count, n, names));
            }
            if (_uiCaches != null)
                foreach (var ui in _uiCaches)
                {
                    if (ui == null) continue;
                    foreach (Transform ch in ui)
                        if (ch.name.StartsWith("Canvas - Conv"))
                            ch.SetPositionAndRotation(_sharedPos, _sharedRot);
                }

            // 1 Hz distance-reality diagnostic line
            if (now - _lastDistMs > 1000)
            {
                _lastDistMs = now;
                var pivot = _sharedPos;
                float dPivot = Vector3.Distance(cam.transform.position, pivot);
                // panel centre estimate: pivot + canvas rect pivot offset (sizeDelta * localScale)
                Vector3 panelCentre = pivot;
                float dPanel = dPivot, dNear = dPivot;
                float dTarget = Distance;
                float dCollAdj = 0.0f;
                if (_collHasOffset)
                    dCollAdj = Vector3.Distance(pivot, basePos);
                foreach (var f in Active)
                {
                    if (f != null && f._snapped && f.Owned != null)
                    {
                        var r = f.Owned.GetComponent<RectTransform>();
                        if (r != null)
                        {
                            Vector3 localOff = new Vector3((0.5f - r.pivot.x) * r.rect.width * 0.01f * r.localScale.x,
                                                           (0.5f - r.pivot.y) * r.rect.height * 0.01f * r.localScale.y, 0f);
                            panelCentre = pivot + r.TransformVector(localOff);
                            dPanel = Vector3.Distance(cam.transform.position, panelCentre);
                            dNear = dPivot - 0.05f; // single-sided canvas approximation (5 cm depth)
                        }
                        break;
                    }
                }
                _log.LogInfo(string.Format(
                    "[dist] cam={0}({1}) xr={2}({3}) dPivot={4:F3} dPanel={5:F3} dNear={6:F3} dTarget={7:F3} dCollAdj={8:F3} act={9} writes={10}",
                    cam.GetInstanceID(), cam.name,
                    XrActiveCam() != null ? XrActiveCam().GetInstanceID() : -1,
                    XrActiveCam() != null ? XrActiveCam().name : "none",
                    dPivot, dPanel, dNear, dTarget, dCollAdj, Active.Count, _nWrites));
            }

            // HMD-correlation telemetry at 1 Hz (expert: selected cam must track HMD)
            if (now - _lastCamCheckMs > 1000)
            {
                _lastCamCheckMs = now;
                var xr = XrActiveCam();
                _log.LogInfo(string.Format(
                    "[camcheck] sel={0}({1}) xr={2}({3}) cyc={4} coll={5} writes={6} scans={7} act={8}",
                    _centralCam != null ? _centralCam.name : "none",
                    _centralCam != null ? _centralCam.transform.forward.ToString("F2") : "-",
                    xr != null ? xr.name : "none",
                    xr != null ? xr.transform.forward.ToString("F2") : "-",
                    _updateCycle, _nColl, _nWrites, _nScans, Active.Count));
            }
        }

        // snapshot physics, evaluated ONCE per gate: returns true when a collision
        // offset was derived; `adj` is the collision-adjusted target
        private static bool OverlapBlocker(Vector3 at, Transform ownE, Camera cam)
        {
            var hits = Physics.OverlapSphereNonAlloc(at, 0.22f, HitBuffer);
            for (int i = 0; i < hits; i++)
            {
                var col = HitBuffer[i];
                if (col == null) continue;
                if (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root) continue;
                if (ownE != null && (col.transform == ownE || col.transform.IsChildOf(ownE))) continue;
                return true;
            }
            return false;
        }

        private static bool ClearSpot(Camera cam, Vector3 at, Transform ownE, float Radius)
        {
            Vector3 dir = at - cam.transform.position;
            float len = dir.magnitude;
            if (len < 1e-3f) return false;
            dir /= len;
            RaycastHit h;
            if (Physics.SphereCast(cam.transform.position + Vector3.up * HeightBias, 0.16f, dir, out h,
                    len - 0.05f, ~0) &&
                !(h.collider != null && (h.collider.transform == ownE || h.collider.transform.IsChildOf(ownE) ||
                  h.collider.transform.IsChildOf(cam.transform))))
                return false;
            return !OverlapBlocker(at, ownE, cam);
        }

        private static bool EvalCollision(Camera cam, Vector3 basePos, out Vector3 adj)
        {
            adj = basePos;
            const float Radius = 0.22f;
            DialogHeadFollow first = null;
            Transform ownE = null;
            foreach (var f in Active)
                if (f != null && f._snapped) { first = f; ownE = f.Owned; break; }
            if (first == null) return false;

            first.Self(false);   // park box colliders so the probe can't hit the box
            RaycastHit hit;
            bool blocked = Physics.SphereCast(cam.transform.position + Vector3.up * HeightBias,
                    Radius, _centralAnchorFwd, out hit, Distance, ~0) &&
                    !(hit.collider != null && (hit.collider.transform == ownE ||
                      hit.collider.transform.IsChildOf(ownE) ||
                      hit.collider.transform.IsChildOf(cam.transform)));
            Vector3 target = basePos;
            // collider-free reject: the character often has no probe-able
            // collider (16:40 clip), so keep the target outside a 0.6 m lateral
            // sphere around the game's own characterAnchor
            var anchorT = CharAnchor();
            if (anchorT != null)
            {
                Vector3 away = target - anchorT.position; away.y = 0f;
                float d = away.magnitude;
                if (d < 0.6f)
                {
                    if (d < 1e-4f) { away = Vector3.Cross(_centralAnchorFwd, Vector3.up); away.y = 0f; if (away.sqrMagnitude < 1e-6f) away = Vector3.right; away.Normalize(); d = 0f; }
                    else away /= d;
                    target += away * (0.6f - d);
                }
            }
            if (blocked || OverlapBlocker(basePos, ownE, cam))
            {
                // SNAPSHOT-MIGRATED placement: park at the cast surface ONLY if
                // the cast actually succeeded; else keep dodged basePos and let
                // the iterative push-out resolve the overlap.
                if (blocked)
                    target = hit.point - _centralAnchorFwd * (Radius + 0.02f);
                for (int pass = 0; pass < 2; pass++)
                {
                    var hits = Physics.OverlapSphereNonAlloc(target, Radius, HitBuffer);
                    bool moved = false;
                    for (int i = 0; i < hits; i++)
                    {
                        var col = HitBuffer[i];
                        if (col == null) continue;
                        if (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root) continue;
                        if (col.transform == ownE || col.transform.IsChildOf(ownE)) continue;
                        Vector3 push = target - col.bounds.center;
                        if (push.sqrMagnitude < 1e-6f) push = _centralAnchorFwd;
                        target += push.normalized * (Radius + 0.05f);
                        moved = true;
                        break;
                    }
                    if (!moved) break;
                }
            }
            for (int pass = 0; pass < 2; pass++)
            {
                var hits = Physics.OverlapSphereNonAlloc(target, Radius, HitBuffer);
                bool moved = false;
                for (int i = 0; i < hits; i++)
                {
                    var col = HitBuffer[i];
                    if (col == null) continue;
                    if (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root) continue;
                    if (col.transform == ownE || col.transform.IsChildOf(ownE)) continue;
                    Vector3 push = target - col.bounds.center;
                    if (push.sqrMagnitude < 1e-6f) push = _centralAnchorFwd;
                    target += push.normalized * (Radius + 0.05f);
                    moved = true;
                    break;
                }
                if (!moved) break;
            }
            first.Self(true);
            if (blocked || (target - basePos).sqrMagnitude > 1e-8f) { adj = target; return true; }
            return false;
        }

        // consumer: copy the authoritative pose, ride _moves rigidly, 1 Hz facing
        internal void ApplyCentralPose(Camera cam)
        {
            var own = Owned;
            if (own == null) return;
            own.SetPositionAndRotation(_sharedPos, _sharedRot);
            _lastPos = _sharedPos; _lastRot = _sharedRot;
            _nWrites++;
            if (!_collected) CollectMoves();
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = own.TransformPoint(mv.Item2);
                // A: TMP rotation authority is AlignFacing ONLY — replaying a stale
                // Item3 here fights the 1Hz align (oscillation -> mirrored/rolled
                // text, 14:40 shots). Non-text visuals keep rigid Item3 replay.
                if (t.GetComponent<TMPro.TMP_Text>() == null)
                    t.rotation = own.rotation * mv.Item3;
                _nWrites++;
            }
            if (Ms() - _faceCheckMs > 1000) { _faceCheckMs = Ms(); FixFacingRecheck(cam); }
            if (Ms() - _movesRefreshMs > 1000) { _movesRefreshMs = Ms(); RefreshMoves(); }
            if (_facetSamples < 0) { _facetSamples = 3; _facetNextMs = Ms(); }
            if (_facetSamples > 0 && Ms() >= _facetNextMs)
            {
                _facetSamples--;
                _facetNextMs = Ms() + 2000;
                LogFacetext(cam, own);
            }
            if (DebugOn && Ms() - _dbgMs > 1000)
            {
                _dbgMs = Ms();
                _log.LogInfo(string.Format(
                    "[dialog] follow rect={0} rectPos={1} camPos={2} dist={3:F2} snap={4} wr={5:F2}",
                    own.name, own.position, cam.transform.position,
                    Vector3.Distance(own.position, cam.transform.position),
                    _snapCount, Vector3.Distance(own.position, _sharedPos)));
            }
        }

        private long _movesRefreshMs;
        private static int _facetSamples = -1;
        private static long _facetNextMs;

        // [facetext] one-shot proof window: which rule applied to every TMP text
        private void LogFacetext(Camera cam, Transform own)
        {
            var root = own.GetComponentInParent<Canvas>();
            Transform rootT = root != null ? root.transform : own;
            var seen = new System.Collections.Generic.HashSet<Transform>();
            if (root != null)
                foreach (var tt in root.GetComponentsInChildren<TMPro.TMP_Text>(true))
                    if (tt != null && seen.Add(tt.transform)) LogOneFacetext(cam, tt.transform, rootT);
            foreach (var mv in _moves)
                if (mv != null && mv.Item1 != null && seen.Add(mv.Item1)) LogOneFacetext(cam, mv.Item1, rootT);
        }

        private void LogOneFacetext(Camera cam, Transform t, Transform rootT)
        {
            bool inMoves = false;
            string item3 = "-";
            foreach (var mv in _moves)
                if (mv != null && mv.Item1 == t)
                { inMoves = true; item3 = mv.Item3.eulerAngles.ToString("F0"); break; }
            Vector3 toCam = (cam.transform.position - t.position).normalized;
            _log.LogInfo(string.Format(
                "[facetext] {0} localRot={1} fwd={2} toCamDot={3:F2} root={4} detSign={5:F3} inMoves={6} item3={7}",
                t.name, t.localRotation.eulerAngles.ToString("F0"), t.forward.ToString("F2"),
                Vector3.Dot(t.forward, toCam), rootT.name, ScaleDetSign(t, rootT), inMoves, item3));
        }
        internal static int _snapCount;
        internal Vector3 _lastPos;
        private static System.Collections.Generic.List<Transform> _uiCaches;
        private static long _uiCacheMs;
        internal Quaternion _lastRot;
        internal void ReapplyPose()
        {
            var own = Owned;
            if (own != null) own.SetPositionAndRotation(_lastPos, _lastRot);
        }
        private void RefreshMoves()
        {
            if (RigidRoot) return;  // rigid weld = parenting; no sibling capture
            var own = Owned;
            if (own == null) return;
            var seen = new System.Collections.Generic.HashSet<Transform>();
            int depth = 0;
            for (Transform p = own.parent; p != null && depth < 2; p = p.parent, depth++)
            {
                foreach (var t in p.GetComponentsInChildren<TMPro.TMP_Text>(true))
                {
                    if (t == null) continue;
                    bool have = false;
                    foreach (var mv in _moves) if (mv.Item1 == t.transform) { have = true; break; }
                    if (!have) AddMove(own, t.transform, seen);
                }
            }
        }

        private void AddMove(Transform own, Transform vis, System.Collections.Generic.HashSet<Transform> seen)
        {
            if (vis == null || vis == own || seen.Add(vis) == false) return;
            if (vis.GetComponent<Renderer>() == null && vis.GetComponent<TMPro.TMP_Text>() == null) return;
            if (vis.IsChildOf(own)) return;  // children follow the rect rigidly already
            // canvas-scoped: text belonging to a DIFFERENT canvas (sibling dialog
            // popups under the shared UI root) must not be dragged by this
            // follower's stale offsets (floating/mirrored text, 14:38-14:40)
            var ownC = own.GetComponentInParent<Canvas>();
            var visC = vis.GetComponentInParent<Canvas>();
            if (ownC != null && visC != null && ownC != visC) return;
            // D: anything under the welded canvas root rides parenting — a replayed
            // Item2 would push it sideways/into scene under the rotated rect (shot 4)
            Transform rootT = ownC != null ? ownC.transform : own;
            if (vis.IsChildOf(rootT)) return;
            _moves.Add(System.Tuple.Create(vis,
                own.InverseTransformPoint(vis.position),
                Quaternion.Inverse(own.rotation) * vis.rotation));
        }

        // Rigid-body mode (desktop WorldSpace test): the drive target IS the canvas
        // root, so every dialog visual under it transforms identically by parenting —
        // no sibling capture needed (and capturing would drag sibling HUD canvases).
        public bool RigidRoot;

        private static readonly Collider[] HitBuffer = new Collider[4];
        private static readonly Collider[] ScanBuffer = new Collider[24];

        // the dialog is more than one object (pink frame mesh + text panel);
        // capture every visual near the anchor at attach time and move them rigidly
        private readonly System.Collections.Generic.List<System.Tuple<Transform, Vector3, Quaternion>> _moves =
            new System.Collections.Generic.List<System.Tuple<Transform, Vector3, Quaternion>>();
        private bool _collected;

        // the box's own colliders, parked for the duration of the escape probes so the
        // sphere-cast never hits the pink frame / text panel itself (feedback collapse)
        private readonly System.Collections.Generic.List<Collider> _self =
            new System.Collections.Generic.List<Collider>();

        private void CollectSelf()
        {
            _self.Clear();
            var own = Owned;
            foreach (var c in own.GetComponentsInChildren<Collider>(true))
                if (c != null) _self.Add(c);
            foreach (var mv in _moves)
                if (mv.Item1 != null)
                    foreach (var c in mv.Item1.GetComponents<Collider>())
                        if (c != null && !_self.Contains(c)) _self.Add(c);
        }

        private void Self(bool on)
        {
            for (int i = 0; i < _self.Count; i++)
                if (_self[i] != null) _self[i].enabled = on;
        }

        // Dialog visuals (pink frame mesh, text panels) are small; scene furniture
        // (bed, headboard, walls) shares ancestor hierarchies and got captured by the
        // P4 sibling scan → the bed rode along with the box (09:51 screenshot).
        // Bounds-magnitude cap separates the two worlds reliably.
        // Dialog visuals live UNDER the conversation Canvas (dossier: canvas="Canvas - Conv",
        // renderMode=ScreenSpaceOverlay); scene props (bed, walls) have no Canvas ancestor.
        // Canvas ancestry is the exact discriminator — bounds size is not (a bed is ~2-3 m).
        private static bool IsSceneProp(Renderer r)
        {
            try
            {
                if (r == null) return false;
                if (r.GetComponentInParent<Canvas>() != null) return false;  // UI graphic
                return true;                                                   // bare scene mesh
            }
            catch { return false; }
        }

        private void CollectMoves()
        {
            _collected = true;
            if (RigidRoot) return;
            var cam = ResolveCam();
            var own = Owned;
            var seen = new System.Collections.Generic.HashSet<Transform>();
            // P4: hierarchy-based sibling capture — UI elements need no colliders,
            // so scan ancestors (2 levels) for TMP_Text/Renderers outside the rect
            for (Transform p = own.parent; p != null; p = p.parent)
            {
                foreach (var t in p.GetComponentsInChildren<TMPro.TMP_Text>(true)) AddMove(own, t.transform, seen);
                foreach (var r in p.GetComponentsInChildren<Renderer>(true))
                    if (r != null && r.transform != null && !IsSceneProp(r)) AddMove(own, r.transform, seen);
                if (p.parent == null) break;
            }
            int n = Physics.OverlapSphereNonAlloc(own.position + Vector3.up * HeightBias, 1.4f, ScanBuffer);
            for (int i = 0; i < n; i++)
            {
                var col = ScanBuffer[i];
                if (col == null || col.transform == null) continue;
                if (cam != null && (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root)) continue;
                Transform vis = col.transform;
                // walk up to the nearest ancestor that owns a visual, stop at parent level
                for (int d = 0; d < 4 && vis != null && vis.GetComponent<Renderer>() == null
                      && vis.GetComponent<TMPro.TMP_Text>() == null && vis.parent != null; d++)
                    vis = vis.parent;
                if (vis == null || vis == own || seen.Add(vis) == false) continue;
                var vr = vis.GetComponent<Renderer>();
                if (vr != null && IsSceneProp(vr)) continue;  // bed/wall-scale scene prop
                if (vr == null && vis.GetComponent<TMPro.TMP_Text>() == null) continue;
                _moves.Add(System.Tuple.Create(vis,
                    own.InverseTransformPoint(vis.position),
                    Quaternion.Inverse(own.rotation) * vis.rotation));
            }
            CollectSelf();
        }

        // P5: mirror of Plugin.IsXrActive()'s camera pick, for the snap-log comparison
        internal static Camera XrActiveCam()
        {
            foreach (var cam in Camera.allCameras)
                if (SafeStereo(cam)) return cam;
            foreach (var cam in Camera.allCameras)
                if (cam != null && cam.isActiveAndEnabled && cam.cameraType == CameraType.VR) return cam;
            return null;
        }

        internal static bool SafeStereo(Camera c)
        {
            try { return c != null && c.isActiveAndEnabled && c.stereoEnabled; }
            catch { return false; }
        }

        // game's interop CoreModule stub lacks Camera.stereoActiveCamera (il2cpp
        // metadata-dependent), so probe it reflectively; null falls back to the
        // stereo root camera itself
        private static System.Reflection.PropertyInfo _sacP;
        private static Camera StereoActiveOf(Camera cam)
        {
            try
            {
                if (_sacP == null) _sacP = typeof(Camera).GetProperty("stereoActiveCamera");
                if (_sacP != null) return _sacP.GetValue(cam, null) as Camera;
            }
            catch { }
            return null;
        }

        // ── Central camera resolution + HMD validation (expert §3) ───────────
        // Selection order: stereoActiveCamera (the HMD) → controller xrCamera/
        // worldCamera → Camera.main → first active. A merely-active controller cam
        // is NO LONGER trusted over the stereo pick; the census log lists every
        // candidate with its forward so the HMD correlation is auditable.
        internal static Camera ResolveCentralCam()
        {
            if (_centralCam != null && _centralCam.isActiveAndEnabled) { _nCamReads++; return _centralCam; }
            _nCamReads++;

            Camera stereo = null, ctrl = null, main = Camera.main;
            foreach (var cam in Camera.allCameras)
            {
                if (cam == null || !cam.isActiveAndEnabled) continue;
                if (stereo == null && SafeStereo(cam))
                {
                    var sac = StereoActiveOf(cam);
                    if (sac != null && sac.isActiveAndEnabled) stereo = sac;
                    else stereo = cam;
                }
            }
            foreach (var f in Active)
            {
                if (f == null || f.ConvController == null) continue;
                ctrl = f.CamFromController();
                break;
            }
            Camera sel = stereo ?? ctrl ?? (main != null && main.isActiveAndEnabled ? main : null);
            if (sel == null)
                foreach (var cam in Camera.allCameras)
                    if (cam != null && cam.isActiveAndEnabled) { sel = cam; break; }

            if (sel != _centralCam || Ms() - _camCensusMs > 5000)
            {
                _camCensusMs = Ms();
                var sb = new System.Text.StringBuilder("[camcensus] sel=");
                sb.Append(sel != null ? sel.name : "none");
                sb.Append(" stereo=").Append(stereo != null ? stereo.name : "none");
                sb.Append(" ctrl=").Append(ctrl != null ? ctrl.name : "none");
                sb.Append(" main=").Append(main != null ? main.name : "none");
                foreach (var cam in Camera.allCameras)
                    if (cam != null)
                        sb.Append(string.Format(" [{0} f={1} st={2} act={3}]",
                            cam.name, cam.transform.forward.ToString("F2"),
                            SafeStereo(cam).ToString(), cam.isActiveAndEnabled.ToString()));
                _log.LogInfo(sb.ToString());
            }
            _centralCam = sel;
            return _centralCam;
        }

        private Camera ResolveCam()
        {
            // controller-resolved cameras first (the game's own validation result)
            var cc = CamFromController();
            if (cc != null) return cc;
            // stereo (real headset) first — CameraType.VR is editor-only
            foreach (var cam in Camera.allCameras)
                if (cam != null && SafeStereo(cam)) return cam;
            var c = Camera.main;
            if (c != null && c.isActiveAndEnabled) return c;
            foreach (var cam in Camera.allCameras)
                if (cam != null && cam.isActiveAndEnabled && cam.cameraType == CameraType.VR) return cam;
            foreach (var cam in Camera.allCameras)
                if (cam != null && cam.isActiveAndEnabled) return cam;
            return null;
        }

        // the vanilla controller's own XR placement + its resolved cameras (dump.cs:
        // SyncToCharacterWorldXR() public; xrCamera/worldCamera fields; the game
        // only refreshes xrCamera after its VR check passes — when that never runs,
        // the box keeps its flat/parent-local spot = the observed frozen box).
        public Component ConvController;
        private System.Reflection.MethodInfo _syncXR;
        private bool _syncXTried;
        // set while DialogXrPrefix is on the stack: the ORIGINAL SyncToCharacterWorldXR
        // runs right after the prefix, so re-invoking it from inside would recurse.
        internal static bool SuppressVanilla;

        private bool TryVanillaPlacement()
        {
            if (ConvController == null || SuppressVanilla) return false;
            if (!_syncXTried)
            {
                _syncXTried = true;
                _syncXR = ConvController.GetType().GetMethod("SyncToCharacterWorldXR",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                if (_syncXR == null) _log.LogInfo("[dialog] SyncToCharacterWorldXR method not found on controller");
            }
            if (_syncXR == null) return false;
            try { _syncXR.Invoke(ConvController, null); return true; } catch { return false; }
        }

        private Camera CamFromController()
        {
            if (ConvController == null) return null;
            try
            {
                foreach (var fn in new[] { "xrCamera", "worldCamera" })
                {
                    // expert 11:30: property-aware resolution — il2cpp wrappers expose
                    // private fields as properties; GetField alone misses xrCamera
                    var c = Plugin.ResolveFieldOrProp(ConvController.GetType(), ConvController, fn) as Camera;
                    if (c != null && c.isActiveAndEnabled) return c;
                }
            }
            catch { }
            return null;
        }

        private Vector3 _anchorFwd;
        private bool _hasAnchor;

        // NOTE: LateUpdate intentionally removed — injected Unity message pumps are
        // not a production movement mechanism (expert §2). KeepAliveTick watchdog
        // + EncrypterCore.Update carrier own all continuous tracking now.
    }
    // Runtime binder: the vanilla one-shot placement may run from a coroutine
    // (WaitXRCheckedThenRefreshXrCamera) rather than the Sync* methods we prefix,
    // so we don't rely on the prefix firing. Poll the controller while any dialog
    // rect is alive and attach the follower straight onto the rect; the follower
    // overwrites the transform every LateUpdate regardless of who placed it first.
    public class DialogFollowBinder : MonoBehaviour
    {
        private static long _binderDbgMs;
        private static float _tS;
        private static System.Reflection.MemberInfo _f2; // FieldInfo OR PropertyInfo (interop exposes fields as props)
        internal static object MemberGet(System.Reflection.MemberInfo m, object inst)
        {
            if (m is System.Reflection.FieldInfo fi) return fi.GetValue(inst);
            if (m is System.Reflection.PropertyInfo pi) return pi.GetValue(inst);
            return null;
        }
        private static float _exitT;
        private static float _dossierT;
        private static void ExitLog(string msg)
        {
            if (!DialogHeadFollow.DebugOn) return;
            long now = DialogHeadFollow.Ms();
            if (now - _exitT < 5000) return;
            _exitT = now;
            DialogHeadFollow._log.LogInfo("[dialog] poll exit: " + msg);
        }

        internal static void Poll()
        {
            try { PollStatic(true); } catch (System.Exception e) { Plugin.DiagErr("Poll", e); }
        }

        internal static void PollMaintenance()
        {
            try
            {
                long now = DialogHeadFollow.Ms();
                if (now - _tS < 300) return;
                _tS = now;
                PollStatic(false);
            }
            catch (System.Exception e) { Plugin.DiagErr("PollMaintenance", e); }
        }

        // scene scan that registers conversation controller instances. 2 s cooldown
        // (expert §6A): discovery is maintenance, never a per-frame path.
        private static void ScanInstances(Type ct)
        {
            if (!DialogHeadFollow.NoteScan()) return;
            try
            {
                for (int sc = 0; sc < UnityEngine.SceneManagement.SceneManager.sceneCount; sc++)
                {
                    foreach (var root in UnityEngine.SceneManagement.SceneManager.GetSceneAt(sc).GetRootGameObjects())
                        foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                            if (mb != null && ct.IsInstanceOfType(mb) && !Plugin.ConvInstances.Contains(mb))
                                Plugin.ConvInstances.Add(mb);
                }
            }
            catch (System.Exception e) { Plugin.DiagErr("ScanInstances", e); }
        }

        private static long _hbT;
        private static void PollStatic(bool attachNow)
        {
            // keep the game's XR gate flipped (bundle-presence check may reset it)
            Plugin.EnsureXrFlag();
            // unconditional heartbeat: proves the poll runs and which gate fails
            if (DialogHeadFollow.Ms() - _hbT > 2000)
            {
                _hbT = DialogHeadFollow.Ms();
                int nc = 0; string cams = "";
                foreach (var c in Camera.allCameras)
                {
                    nc++;
                    if (c != null && cams.Length < 220)
                        cams += string.Format("[{0} stereo={1} type={2} active={3}] ", c.name,
                            DialogHeadFollow.SafeStereo(c), c.cameraType, c.isActiveAndEnabled);
                }
                DialogHeadFollow._log.LogInfo(string.Format(
                    "[dialog] poll hb xr={0} cams={1} insts={2} :: {3}",
                    Plugin.IsXrActive(), nc, Plugin.ConvInstances.Count, cams));
            }
            if (!Plugin.IsXrActive()) { ExitLog("IsXrActive=false (no stereo camera)"); return; }
            var ct2 = HarmonyLib.AccessTools.TypeByName("ConversationUIRectXController");
            if (ct2 == null) { ExitLog("convType null"); return; }
            ScanInstances(ct2);
            if (_f2 == null)
            {
                const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                _f2 = ct2.GetField("conversationRect", F)
                    ?? (System.Reflection.MemberInfo)HarmonyLib.AccessTools.Field(ct2, "conversationRect")
                    ?? ct2.GetProperty("conversationRect", F)
                    ?? HarmonyLib.AccessTools.Property(ct2, "conversationRect");
            }
            if (_f2 == null) { ExitLog("conversationRect field/prop null"); return; }
            bool anyRect = false;
            foreach (var inst in Plugin.ConvInstances)
            {
                if (inst == null) continue;
                var rect = null as RectTransform;
                try { rect = MemberGet(_f2, inst) as RectTransform; } catch { continue; }
                if (rect == null) continue;
                anyRect = true;
                if (DialogHeadFollow.DebugOn && DialogHeadFollow.Ms() - _dossierT > 1000)
                {
                    _dossierT = DialogHeadFollow.Ms();
                    var canvas = rect.GetComponentInParent<Canvas>();
                    var rc = Plugin.ResolveFieldOrProp(inst.GetType(), inst, "rootCanvas") as Canvas;
                    DialogHeadFollow._log.LogInfo(string.Format(
                        "[dialog] dossier rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6} inst={7}",
                        rect.name, rect.parent != null ? rect.parent.name : "NULL",
                        canvas != null ? canvas.name : "NULL",
                        canvas != null ? canvas.renderMode.ToString() : "NULL",
                        rect.position, rect.childCount,
                        rc != null ? rc.renderMode.ToString() : "NULL",
                        inst.GetType().Name));
                }
                if (rect.GetComponent<DialogHeadFollow>() == null)
                {
                    var comp = Plugin.AttachDialogFollower(rect);
                    if (comp != null) comp.ConvController = inst;
                    DialogHeadFollow._log.LogInfo("[dialog] poll attached follower to conversationRect " + rect.name + " ctrl=" + inst.name);
                    if (comp != null && !comp._snapped) comp.InitializeAndSnap(); // expert: no redundant second snap
                }
                else if (attachNow)
                {
                    var ex = rect.GetComponent<DialogHeadFollow>();
                    if (ex != null && !ex._snapped) ex.InitializeAndSnap();
                }
            }
            if (!anyRect && DialogHeadFollow.DebugOn && DialogHeadFollow.Ms() - _exitT > 5000)
                ExitLog("no rect on " + Plugin.ConvInstances.Count + " instance(s) yet");
        }

        private float _t;
        private long _tW;
        private long _dbgMs;
        private System.Reflection.MemberInfo _rectF;

        private void Start()
        {
            DialogHeadFollow._log.LogInfo("[dialog] binder alive");
        }

        private void Update()
        {
            long nowW = DialogHeadFollow.Ms();
            if (nowW - _tW < 300) return;
            _tW = nowW;
            var ct = HarmonyLib.AccessTools.TypeByName("ConversationUIRectXController");
            Plugin.TryPatchConvHooks(); // lazy retry, same structure as identity hook
            bool dbg = DialogHeadFollow.DebugOn;
            long nowMs = DialogHeadFollow.Ms();
            bool log1s = dbg && nowMs - _binderDbgMs > 1000;
            if (log1s) _binderDbgMs = nowMs;
            if (ct == null) { if (log1s) DialogHeadFollow._log.LogInfo("[dialog] binder tick: ct=null"); return; }
            if (_rectF == null)
            {
                const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                _rectF = ct.GetField("conversationRect", F)
                    ?? (System.Reflection.MemberInfo)HarmonyLib.AccessTools.Field(ct, "conversationRect")
                    ?? ct.GetProperty("conversationRect", F)
                    ?? HarmonyLib.AccessTools.Property(ct, "conversationRect");
            }
            int n0 = Plugin.ConvInstances.Count;
            ScanInstances(ct);   // cooldown-gated (2 s); no per-frame scene traversal
            if (log1s)
                DialogHeadFollow._log.LogInfo(string.Format(
                    "[dialog] binder tick: ct=ok inst={0} (+{1}) rectF={2}",
                    Plugin.ConvInstances.Count, Plugin.ConvInstances.Count - n0, _rectF != null));
            foreach (var inst in Plugin.ConvInstances)
            {
                if (inst == null) continue;
                var rect = _rectF != null ? MemberGet(_rectF, inst) as RectTransform : null;
                if (rect == null) continue;
                if (dbg)
                {
                    var canvas = rect.GetComponentInParent<Canvas>();
                    var rc = Plugin.ResolveFieldOrProp(inst.GetType(), inst, "rootCanvas") as Canvas;
                    DialogHeadFollow._log.LogInfo(string.Format(
                        "[dialog] rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6}",
                        rect.name, rect.parent != null ? rect.parent.name : "NULL",
                        canvas != null ? canvas.name : "NULL",
                        canvas != null ? canvas.renderMode.ToString() : "NULL",
                        rect.position, rect.childCount,
                        rc != null ? rc.renderMode.ToString() : "NULL"));
                }
                if (rect.GetComponent<DialogHeadFollow>() == null)
                {
                    var comp2 = Plugin.AttachDialogFollower(rect);
                    if (comp2 != null) comp2.ConvController = inst;
                    DialogHeadFollow._log.LogInfo("[dialog] binder attached follower to conversationRect " + rect.name);
                }
            }
        }
    }
}