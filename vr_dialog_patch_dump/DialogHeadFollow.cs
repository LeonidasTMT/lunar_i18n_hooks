using System;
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
        private int _lastFrame = -1;
        private Vector3 _anchorFwd;
        private bool _hasAnchor;

        private void OnEnable() { if (!Active.Contains(this)) Active.Add(this); }
        private void OnDisable() { Active.Remove(this); }

        // Carrier-independent pump: called from the proven TranslateText setter tick
        // (and from LateUpdate if Unity pumps injected MonoBehaviours). The frame
        // guard makes double execution in one frame a no-op.
        private static bool _censused;

        internal static void Pump(float dt, string carrier)
        {
            if (DialogHeadFollow.DebugOn && Camera.allCameras.Length > 0 && !_censused && Ms() > 3000)
            {
                var sb = new System.Text.StringBuilder("[dialog] cam census:");
                foreach (var c in Camera.allCameras)
                {
                    string nm = "?", ty = "?"; bool st = false;
                    try { nm = c.name; st = c.stereoEnabled; ty = c.cameraType.ToString(); } catch { }
                    sb.Append(string.Format(" {0}(stereo={1},type={2})", nm, st, ty));
                }
                _log.LogInfo(sb.ToString());
                _censused = true;
            }
            _pumpCycle++; // logical pump-cycle id: first follower publishes pose this cycle
            for (int i = 0; i < Active.Count; i++)
                if (Active[i] != null) Active[i].Step(dt, carrier);
        }

        private long _lastStepMs;
        private long _lastDtMs;

        public void Step(float dt) { Step(dt, "unmarked"); }

        // Active-instance gating (oracle 10:52): three NotificationManager instances
        // each own a follower; hidden popups must never be driven and must re-snap
        // when re-activated so every visible instance shares the live camera pose.
        private bool _wasActive;

        // Shared-pose weld: first follower in a frame window publishes, the rest copy
        // verbatim so ALL stacked visible NotificationManager instances land identical.
        internal static bool _poseShared = true;
        internal static Vector3 _sharedPos;
        internal static Quaternion _sharedRot;
        internal static long _sharedFrameMs;
        // expert 11:30: per-pump-cycle authorship replaces the 50 ms window
        // (window imposed a ~20 Hz update ceiling on stacked followers)
        internal static int _pumpCycle;
        internal static int _sharedCycle = -1;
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
            if (!_wasActive) { _wasActive = true; InitializeAndSnap(); }
            long now = DialogHeadFollow.Ms();
            if (now - _lastStepMs < 8) return;   // ~per-frame at 120Hz
            float d = _lastDtMs == 0 ? 0.016f : (now - _lastDtMs) / 1000f;
            _lastStepMs = now; _lastDtMs = now;
            _carrier = carrier;
            StepBodyReal(d);
        }

        private string _carrier = "unmarked";
        private bool _keepAliveStarted;
        internal bool _snapped;

        // Immediate initial placement, separate from continuous damping (expert P3).
        public void InitializeAndSnap()
        {
            var cam = ResolveCam();
            var own = Owned;
            if (cam == null)
            {
                _log.LogInfo("[dialog] snap FAIL: no camera");
                return;
            }
            Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
            if (fwd.sqrMagnitude < 1e-6f) fwd = Vector3.forward;
            fwd.Normalize();
            _anchorFwd = fwd;
            _hasAnchor = true;
            Vector3 target = cam.transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
            Quaternion full = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
            Quaternion flat = Quaternion.LookRotation(_anchorFwd, Vector3.up);
            Quaternion rot = Quaternion.Slerp(flat, full, PitchBlend);
            if (_poseShared && _sharedCycle == _pumpCycle) { target = _sharedPos; rot = _sharedRot; }
            else { _sharedPos = target; _sharedRot = rot; _sharedCycle = _pumpCycle; }
            Vector3 from = own.position;
            if (!_collected) CollectMoves();
            own.SetPositionAndRotation(target, rot);
            // text-plane facing fix: TMP children authored facing away read mirrored
            // in world space; flip 180 deg about Y so they match the box
            foreach (var tt in own.GetComponentsInChildren<TMPro.TMP_Text>(true))
            {
                if (tt == null) continue;
                var ttT = tt.transform;
                Vector3 toCam = cam.transform.position - ttT.position;
                if (toCam.sqrMagnitude > 1e-6f && Vector3.Dot(ttT.forward, toCam.normalized) < -0.2f)
                    ttT.localRotation = ttT.localRotation * Quaternion.Euler(0f, 180f, 0f);
            }
            FinishSnap(cam, from, target);
        }

        // expert 11:30: facing fix must survive animations/reactivation — recheck
        // at 2 Hz from Step instead of snap-time-only
        private void FixFacingRecheck(Camera cam)
        {
            if (cam == null) return;
            var ownR = Owned;
            if (ownR == null) return;
            foreach (var tt in ownR.GetComponentsInChildren<TMPro.TMP_Text>(true))
                FixOneFacing(tt, cam);
            // spawned per-line text lives in _moves (sibling of rect), not under it
            foreach (var mv in _moves)
            {
                if (mv == null || mv.Item1 == null) continue;
                var tt = mv.Item1.GetComponent<TMPro.TMP_Text>();
                if (tt != null) FixOneFacing(tt, cam);
            }
        }

        private static void FixOneFacing(TMPro.TMP_Text tt, Camera cam)
        {
            var ttT = tt.transform;
            Vector3 toCam = cam.transform.position - ttT.position;
            if (toCam.sqrMagnitude > 1e-6f && Vector3.Dot(ttT.forward, toCam.normalized) < -0.2f)
                ttT.localRotation = ttT.localRotation * Quaternion.Euler(0f, 180f, 0f);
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
                t.rotation = own.rotation * mv.Item3;
            }
            _snapped = true;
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
                InvokeRepeating("KeepAliveTick", 0.016f, 0.016f);
            }
        }

        private void KeepAliveTick()
        {
            // InvokeRepeating: Unity message pump on the injected component; realtime-paced.
            if (Active.Contains(this)) Step(0.016f, "keepalive");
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

        // expert 11:56: NotificationManager SPAWNS a fresh Description TMP per line,
        // after the one-shot CollectMoves ran at attach → new text never entered
        // _moves and stayed at the game anchor while the box followed. Refresh at
        // 1 Hz captures newly spawned text (descendants of own stay rigid via rect).
        private long _movesRefreshMs;
        private void RefreshMoves()
        {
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
            _moves.Add(System.Tuple.Create(vis,
                own.InverseTransformPoint(vis.position),
                Quaternion.Inverse(own.rotation) * vis.rotation));
        }

        // Rigid-body mode (desktop WorldSpace test): the drive target IS the canvas
        // root, so every dialog visual under it transforms identically by parenting —
        // no sibling capture needed (and capturing would drag sibling HUD canvases).
        public bool RigidRoot;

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

        private void LateUpdate() { Step(0.016f, "late"); }

        private void StepBodyReal(float dt)
        {
            // expert 11:30: TryVanillaPlacement removed from the continuous path —
            // it invokes the HARMONY-PATCHED SyncToCharacter*, whose prefix returns
            // false, so the original body never runs and Invoke() still "succeeds",
            // skipping our own movement math on a false positive.
            // (TryVanillaPlacement kept below for one-shot reference use only.)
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

            float k = 1.0f - Mathf.Exp(-FollowK * dt);
            if (!_hasAnchor) { _anchorFwd = fwd; _hasAnchor = true; }
            else if (Vector3.Angle(_anchorFwd, fwd) > ConeDeg)
                _anchorFwd = Vector3.Slerp(_anchorFwd, fwd, k);   // ease-in recenter

            Vector3 targetPos = cam.transform.position + _anchorFwd * Distance
                              + Vector3.up * HeightBias;
            // space-aware: never let the box clip into characters/props.
            // Own colliders are parked first so the probe can't hit the box itself.
            const float Radius = 0.22f;
            var ownE = Owned;
            Self(false);
            RaycastHit hit;
            bool blocked = Physics.SphereCast(cam.transform.position + Vector3.up * HeightBias,
                    Radius, _anchorFwd, out hit, Distance, ~0) &&
                    !(hit.collider != null && (hit.collider.transform == ownE ||
                      hit.collider.transform.IsChildOf(ownE) ||
                      hit.collider.transform.IsChildOf(cam.transform)));
            if (blocked)
            {
                // surface between camera and anchor: park just in front of it
                targetPos = hit.point - _anchorFwd * (Radius + 0.02f);
            }
            // iterative push-out (max 2 passes) so a single step can't leave us embedded
            for (int pass = 0; pass < 2; pass++)
            {
                var hits = Physics.OverlapSphereNonAlloc(targetPos, Radius, HitBuffer);
                bool moved = false;
                for (int i = 0; i < hits; i++)
                {
                    var col = HitBuffer[i];
                    if (col == null) continue;
                    if (col.transform.IsChildOf(cam.transform) || col.transform.root == cam.transform.root) continue;
                    if (col.transform == ownE || col.transform.IsChildOf(ownE)) continue;
                    Vector3 push = targetPos - col.bounds.center;
                    if (push.sqrMagnitude < 1e-6f) push = _anchorFwd;
                    targetPos += push.normalized * (Radius + 0.05f);
                    moved = true;
                    break;
                }
                if (!moved) break;
            }
            Self(true);
            var own2 = Owned;
            Vector3 pos = Vector3.Lerp(own2.position, targetPos, k);

            Quaternion flat = Quaternion.LookRotation(_anchorFwd, Vector3.up);
            Quaternion full = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
            Quaternion targetRot = Quaternion.Slerp(flat, full, PitchBlend);
            Quaternion rot = Quaternion.Slerp(own2.rotation, targetRot, k);
            if (_poseShared && _sharedCycle == _pumpCycle) { pos = _sharedPos; rot = _sharedRot; }
            else { _sharedPos = pos; _sharedRot = rot; _sharedCycle = _pumpCycle; }

            own2.SetPositionAndRotation(pos, rot);
            if (Ms() - _faceCheckMs > 500) { _faceCheckMs = Ms(); FixFacingRecheck(cam); }
            if (Ms() - _movesRefreshMs > 1000) { _movesRefreshMs = Ms(); RefreshMoves(); }

            if (DebugOn)
            {
                if (Ms() - _dbgMs > 1000)
                {
                    _dbgMs = Ms();
                    DialogHeadFollow._log.LogInfo(string.Format("[dialog] follow rect={0} carrier={1} rectPos={2} camPos={3} dist={4:F2} cone={5:F1} blocked={6}",
                        own2.name, _carrier, own2.position, cam.transform.position,
                        Vector3.Distance(own2.position, cam.transform.position),
                        Vector3.Angle(_anchorFwd, fwd), blocked ? 1 : 0));
                }
            }

            if (!_collected) CollectMoves();
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = own2.TransformPoint(mv.Item2);
                t.rotation = own2.rotation * mv.Item3;
            }
        }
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

        // scene scan that registers conversation controller instances. The binder
        // MonoBehaviour's Update is NOT reliable under IL2CPP (Start may never fire),
        // so this scan lives here and runs on every setter-tick Poll instead.
        private static void ScanInstances(Type ct)
        {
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
            for (int sc = 0; sc < UnityEngine.SceneManagement.SceneManager.sceneCount; sc++)
            {
                foreach (var root in UnityEngine.SceneManagement.SceneManager.GetSceneAt(sc).GetRootGameObjects())
                    foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                        if (mb != null && ct.IsInstanceOfType(mb) && !Plugin.ConvInstances.Contains(mb))
                            Plugin.ConvInstances.Add(mb);
            }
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
