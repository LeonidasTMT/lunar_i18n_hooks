using UnityEngine;

namespace LunarI18n
{
    // Lazy head-follow for the world-space conversation canvas.
    // The box keeps its current anchor direction while the head stays inside a
    // yaw cone around it; once the view leaves the cone it eases the anchor back
    // toward the live camera forward, and position/rotation are exponentially
    // damped so it never snaps. Translation follows the camera always (the box
    // travels with you); only rotation/anchor direction are lazy.
    public class DialogHeadFollow : MonoBehaviour
    {
        public static float Distance = 0.9f;      // metres in front of camera
        public static float HeightBias = 0.05f;   // slight lift above eye line
        public static float FollowK = 6.0f;       // damping rate (1/s)
        public static float ConeDeg = 35.0f;      // lazy-follow cone half-angle
        public static float PitchBlend = 0.15f;   // 0 = yaw-only billboard, 1 = full look-at

        private Vector3 _anchorFwd;
        private bool _hasAnchor;

        private static readonly Collider[] HitBuffer = new Collider[4];
        private static readonly Collider[] ScanBuffer = new Collider[24];

        // the dialog is more than one object (pink frame mesh + text panel);
        // capture every visual near the anchor at attach time and move them rigidly
        private readonly System.Collections.Generic.List<System.Tuple<Transform, Vector3, Quaternion>> _moves =
            new System.Collections.Generic.List<System.Tuple<Transform, Vector3, Quaternion>>();
        private bool _collected;

        private void CollectMoves()
        {
            _collected = true;
            var cam = ResolveCam();
            var seen = new System.Collections.Generic.HashSet<Transform>();
            int n = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up * HeightBias, 1.4f, ScanBuffer);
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
                if (vis == null || vis == transform || seen.Add(vis) == false) continue;
                if (vis.GetComponent<Renderer>() == null && vis.GetComponent<TMPro.TMP_Text>() == null) continue;
                _moves.Add(System.Tuple.Create(vis,
                    transform.InverseTransformPoint(vis.position),
                    Quaternion.Inverse(transform.rotation) * vis.rotation));
            }
        }

        private static Camera ResolveCam()
        {
            var c = Camera.main;
            if (c != null && c.cameraType == CameraType.VR) return c;
            if (c != null) return c; // flat gameplay: main camera still owns the box
            foreach (var cam in Camera.allCameras)
                if (cam.isActiveAndEnabled && cam.cameraType == CameraType.VR) return cam;
            foreach (var cam in Camera.allCameras)
                if (cam.isActiveAndEnabled) return cam;
            return null;
        }

        private void LateUpdate()
        {
            var cam = ResolveCam();
            if (cam == null)
            {
                // left VR: hand the box back to the vanilla one-shot placement
                Destroy(this);
                return;
            }

            Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
            if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
            fwd.Normalize();

            float k = 1.0f - Mathf.Exp(-FollowK * Time.deltaTime);
            if (!_hasAnchor) { _anchorFwd = fwd; _hasAnchor = true; }
            else if (Vector3.Angle(_anchorFwd, fwd) > ConeDeg)
                _anchorFwd = Vector3.Slerp(_anchorFwd, fwd, k);   // ease-in recenter

            Vector3 targetPos = cam.transform.position + _anchorFwd * Distance
                              + Vector3.up * HeightBias;
            // space-aware: never let the box clip into characters/props
            const float Radius = 0.22f;
            RaycastHit hit;
            if (Physics.SphereCast(cam.transform.position + Vector3.up * HeightBias,
                    Radius, _anchorFwd, out hit, Distance, ~0))
            {
                // surface between camera and anchor: park just in front of it
                targetPos = hit.point - _anchorFwd * (Radius + 0.02f);
            }
            else
            {
                var hits = Physics.OverlapSphereNonAlloc(targetPos, Radius, HitBuffer);
                for (int i = 0; i < hits; i++)
                {
                    var col = HitBuffer[i];
                    if (col == null) continue;
                    if (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root) continue;
                    Vector3 push = targetPos - col.bounds.center;
                    if (push.sqrMagnitude < 1e-6f) push = _anchorFwd;
                    targetPos += push.normalized * (Radius + 0.05f);
                    break;
                }
            }
            Vector3 pos = Vector3.Lerp(transform.position, targetPos, k);

            Quaternion flat = Quaternion.LookRotation(_anchorFwd, Vector3.up);
            Quaternion full = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
            Quaternion targetRot = Quaternion.Slerp(flat, full, PitchBlend);
            Quaternion rot = Quaternion.Slerp(transform.rotation, targetRot, k);

            transform.SetPositionAndRotation(pos, rot);

            if (!_collected) CollectMoves();
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = transform.TransformPoint(mv.Item2);
                t.rotation = transform.rotation * mv.Item3;
            }
        }
    }
}