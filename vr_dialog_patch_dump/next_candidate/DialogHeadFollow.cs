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
            for (int i = 0; i < Active.Count; i++)
                if (Active[i] != null) Active[i].Step(dt, carrier);
        }

        private long _lastStepMs;
        private long _lastVanillaMs; private long _lastProbeMs; private long _lastHierMs;
        private Vector3 _lastProbePos; private Quaternion _lastProbeRot;
        private Vector3 _lastHierPos;
        // parked (fixed-in-cone) dodge: latched world anchor + one-shot deflection
        private bool _wasFixed; private Vector3 _parkAnchor; private Vector3 _parkAvoid; private float _parkY;
        private Vector3 _parkAnchor0;  // original latch (keep-away drift cap reference)
        private bool _keepOn;  // keep-away hysteresis state (enter 0.60 / exit 0.60+band)
        private Vector3 _occAvoid; private Vector3 _occTarget; private long _lastOccMs;  // npc occlusion dodge
        private int _occChars; private int _parkHits;  // diagnostics: what the scans actually see
        private float _spkDist = -1f;  // speaker distance this tick (-1 = none)
        private Vector3 _charAvoid;    // one-shot lateral yield around a character (latched)
        private long _lastCharMs;      // last tick a character blocked us (encounter decay)
        private Vector3 _charDirWorld; // latched world yield direction (per encounter)
        private bool _occEnc;          // occlusion/identity clearance encounter active
        private Vector3 _occLatDir;    // latched world clearance direction
        private float _occLat;         // latched clearance magnitude
        private long _occClearMs;      // last tick clearance was wanted
        private Vector3 _parkDirWorld; // latched parked-yield direction
        private string _lastHitName = "-"; private long _lastProbeLogMs;
        internal static bool DebugLog;
        private static readonly System.Collections.Generic.HashSet<int> _tmpMoveIds =
            new System.Collections.Generic.HashSet<int>();
        private long _lastDtMs;

        public void Step(float dt) { Step(dt, "unmarked"); }

        // Active-instance gating (oracle 10:52): three NotificationManager instances
        // each own a follower; hidden popups must never be driven and must re-snap
        // when re-activated so every visible instance shares the live camera pose.
        private bool _wasActive;

        public void Step(float dt, string carrier)
        {
            var ownA = Owned;
            bool act = ownA != null && ownA.gameObject.activeInHierarchy;
            if (!act) { _wasActive = false; _selfDriving = false; return; }
            if (!_wasActive) { _wasActive = true; InitializeAndSnap(); _selfDriving = true; }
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
            Vector3 from = own.position;
            if (!_collected) CollectMoves();
            NeutralizeInnerRot(own);
            own.SetPositionAndRotation(target, rot);
            ApplyMoves(own, cam);
            _snapped = true;
            if (!_keepAliveStarted)
            {
                _keepAliveStarted = true;
                InvokeRepeating("KeepAliveTick", 0.016f, 0.016f);
            }
        }

        // KNOWN-GOOD WELD TRIAD (documented 913e300 / ledger):
        // unified text rotation authority + inner-rotation neutralise + single-unit moves.
        private static void AlignFacing(Transform ttT, Transform alignTo, Camera cam)
        {
            if (ttT == null || alignTo == null || cam == null) return;
            Vector3 toCam = cam.transform.position - ttT.position;
            if (toCam.sqrMagnitude < 1e-6f) return;
            toCam.Normalize();
            Vector3 yawT = Vector3.ProjectOnPlane(toCam, Vector3.up);
            if (yawT.sqrMagnitude < 1e-6f) yawT = Vector3.forward;
            Quaternion rot = Quaternion.LookRotation(yawT.normalized, Vector3.up);
            float det = ScaleDetSign(ttT, alignTo);
            if (det > 0f)
                rot = rot * Quaternion.Euler(0f, 180f, 0f);
            if (Quaternion.Angle(ttT.rotation, rot) > 5f)
                ttT.rotation = rot;
        }

        private static float ScaleDetSign(Transform t, Transform stop)
        {
            float s = 1f;
            for (Transform x = t; x != null && x != stop; x = x.parent)
                s *= x.localScale.x * x.localScale.y * x.localScale.z;
            return s;
        }

        // zero vanilla-baked LOCAL rotations on inner Conv/Popup nodes (positions
        // survive) so the root drive composites one clean rotation - the
        // bed-lying parallelogram fix.
        private static void NeutralizeInnerRot(Transform own)
        {
            if (own == null) return;
            var ident = Quaternion.identity;
            // Il2CppInterop pitfall: Transform's enumerator yields boxed
            // Il2CppSystem.Object which CANNOT cast to UnityEngine.Transform
            // (InvalidCastException per frame => follower dead, log had zero
            // follow lines). Index loop via GetChild returns Transform directly.
            for (int i = 0; i < own.childCount; i++)
            {
                Transform ch = own.GetChild(i);
                if (ch == null) continue;
                if (ch.name.StartsWith("Conv") || ch.name.StartsWith("Popup"))
                    if (ch.localRotation != ident) ch.localRotation = ident;
            }
        }

        // single-unit rigid writes: non-TMP visuals ride frozen local rot,
        // TMP text takes the unified AlignFacing authority.
        private void ApplyMoves(Transform own2, Camera cam)
        {
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = own2.TransformPoint(mv.Item2);
                if (_tmpMoveIds.Contains(t.GetInstanceID())) AlignFacing(t, own2, cam);
                else t.rotation = own2.rotation * mv.Item3;
            }
        }

        // FOV fixed/follow model (owner spec 2026-12-30): while the box is inside
        // the view cone it is FIXED in 3D space (no chase → no lag, no inverted or
        // amplified apparent motion); once it leaves the cone it re-follows via a
        // hard re-snap. The 12:43AM-era per-tick pin returned as the follow path.
        public const float FovGateDeg = 35f;
        internal bool InFov(Camera cam)
        {
            var own = Owned;
            if (cam == null || own == null) return false;
            Vector3 toBox = own.position - cam.transform.position;
            if (toBox.sqrMagnitude < 1e-6f) return true;
            return Vector3.Angle(cam.transform.forward, toBox) <= FovGateDeg;
        }
        public void ReSnapIfOutOfFov()
        {
            if (!_snapped || !InFov(ResolveCam())) InitializeAndSnap();
        }

        // CLAMP WELD: last-writer re-assert; box and every welded visual are
        // written from the SAME world pose in the same tick (text can never lag
        // or diverge from the pink frame).
        public void ReapplyPose()
        {
            var own2 = Owned;
            if (own2 == null) return;
            ApplyMoves(own2, ResolveCam());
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

        // Strict whitelist: only dialog-canvas visuals (pink frame, text panels)
        // ride the follower; beds/walls/HUD stay STATIC regardless of proximity.
        private static bool IsDialogVisual(Transform t)
        {
            try
            {
                for (Transform d = t; d != null; d = d.parent)
                {
                    var cv = d.GetComponent<Canvas>();
                    if (cv != null) return d.name.IndexOf("Conv") >= 0;
                }
            }
            catch { }
            return false;
        }

        private void AddMove(Transform own, Transform vis, System.Collections.Generic.HashSet<Transform> seen)
        {
            if (vis == null || vis == own || seen.Add(vis) == false) return;
            if (vis.GetComponent<Renderer>() == null && vis.GetComponent<TMPro.TMP_Text>() == null) return;
            if (!IsDialogVisual(vis)) return;  // bed/wall/HUD isolation
            if (vis.IsChildOf(own)) return;  // children follow the rect rigidly already
            if (vis.GetComponent<TMPro.TMP_Text>() != null) _tmpMoveIds.Add(vis.GetInstanceID());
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
                if (vr == null && vis.GetComponent<TMPro.TMP_Text>() == null) continue;
                if (!IsDialogVisual(vis)) continue;  // proximity whitelist: bed/walls stay static
                if (vis.GetComponent<TMPro.TMP_Text>() != null) _tmpMoveIds.Add(vis.GetInstanceID());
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

        private bool _selfDriving;   // follower attached + snapped: OUR placement drives
        private bool TryVanillaPlacement()
        {
            // Once the follower is self-driving, vanilla placement must NOT hijack the
            // box: the 17:44 run attached via the ctrl-setting path, so TryVanillaPlacement
            // returned true every frame, our stack never ran (zero follow lines) and the
            // box behaved vanilla. Vanilla stays only as the pre-snap fallback.
            if (_selfDriving) return false;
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
                    var f = ConvController.GetType().GetField(fn,
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    if (f != null)
                    {
                        var c = f.GetValue(ConvController) as Camera;
                        if (c != null && c.isActiveAndEnabled) return c;
                    }
                }
            }
            catch { }
            return null;
        }

        private void LateUpdate() { Step(0.016f, "late"); }

        private void StepBodyReal(float dt)
        {
            // prefer the game's own XR placement every frame (correct HMD camera,
            // collision avoidance, yaw sign all handled by the original code)
            if (TryVanillaPlacement()) return;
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
            else _anchorFwd = Vector3.Slerp(_anchorFwd, fwd, k);   // continuous track: deadzone caused move-move-move steps

            const float ParkEnterDeg = 35f;    // cone gate enter (fixed-in-space)
            const float ParkExitDeg = 42f;     // cone gate exit: hysteresis band kills boundary flicker
            const float ParkMaxDist = 1.5f;    // receding beyond this = out-of-FOV: re-follow
            const float MarginBand = 0.15f;    // margin of safety (owner: +-0.1..0.2) on every enter/exit
            Vector3 toBoxV = Owned != null ? Owned.position - cam.transform.position : Vector3.zero;
            float boxAng = toBoxV.sqrMagnitude > 1e-6f ? Vector3.Angle(cam.transform.forward, toBoxV) : 0f;
            bool fovHold = _wasFixed ? boxAng <= ParkExitDeg : boxAng <= ParkEnterDeg;
            float dcaNow = -1f;                // horizontal cam→park-anchor distance this tick
            if (fovHold)
            {
                Vector3 af = _parkAnchor - cam.transform.position; af.y = 0f;
                dcaNow = _wasFixed ? af.magnitude : (Owned.position - cam.transform.position).magnitude;
                // receding guard: past ParkMaxDist the latch releases and the box re-follows
                if (_wasFixed && dcaNow > ParkMaxDist) { _wasFixed = false; _parkAvoid = Vector3.zero; _keepOn = false; _parkDirWorld = Vector3.zero; }
                // park entry with the same band: re-latch only once inside ParkMaxDist - band
                else if (!_wasFixed && dcaNow < ParkMaxDist - MarginBand)
                { _wasFixed = true; _parkAnchor = Owned.position; _parkAnchor0 = Owned.position; _parkY = Owned.position.y; _parkAvoid = Vector3.zero; _keepOn = false; _parkDirWorld = Vector3.zero; }
                if (_wasFixed) _parkY = Mathf.Lerp(_parkY, cam.transform.position.y + HeightBias, k);
            }
            else if (_wasFixed) { _wasFixed = false; _parkAvoid = Vector3.zero; _keepOn = false; _parkDirWorld = Vector3.zero; }
            Vector3 targetPos = fovHold && _wasFixed
                              ? new Vector3(_parkAnchor.x + _parkAvoid.x, _parkY, _parkAnchor.z + _parkAvoid.z)
                              : cam.transform.position + _anchorFwd * Distance
                              + Vector3.up * HeightBias;
            const float MinCamClear = 0.60f;  // nose-bubble (follow clamp) + parked keep-away
            bool keepFired = false;
            // space-aware: never let the box clip into characters/props.
            // Own colliders are parked first so the probe can't hit the box itself.
            const float Radius = 0.22f;
            var ownE = Owned;
            bool clampFired = false; bool parkFired = false; bool pushFired = false; bool blocked = false;
            // COLLISION CORRECTNESS FIRST (94d3923 semantics restored): unthrottled
            // per-tick probe + unconditional front-park + 2-pass radial push-out. The
            // approximate layers (throttle, boundary gate, lateral bias, commit
            // hysteresis) traded exactness for forgiveness and lost the bed crutch's
            // accidental correctness. Smoothness comes from the position lerp below
            // (FollowK), never from approximating the dodge target.
            // dodge UNCONDITIONAL (old-era parity: avoidance was never mode-gated —
            // that gate is what regressed collision). Follow mode: base = follow
            // anchor, dir = anchor fwd. Parked mode: base = latched park target,
            // dir = cam->box. Same probe, same front-park, same push, either pose.
            {
                Vector3 adjPos = targetPos;
                Vector3 probeDir = _anchorFwd;
                if (fovHold && _wasFixed)
                {
                    Vector3 tb = targetPos - cam.transform.position; tb.y = 0f;
                    if (tb.sqrMagnitude > 1e-6f) probeDir = tb.normalized;
                }
                Self(false);
                RaycastHit hit;
                bool blockedHit = Physics.SphereCast(cam.transform.position + Vector3.up * HeightBias,
                        Radius, probeDir, out hit, Distance + 0.6f, ~0, QueryTriggerInteraction.Collide) &&
                        !(hit.collider != null && (hit.collider.transform == ownE ||
                          hit.collider.transform.IsChildOf(ownE) ||
                          hit.collider.transform.IsChildOf(cam.transform)));
                // CHARACTERS ARE ONE UNIT, NOT PER-LIMB BLOCKERS: per-part front-park
                // made the box dance around moving limbs (log: hit=Head/Chest/Hand,
                // 1.79 m jumps). Aggregate her part colliders to ONE center and yield
                // laterally once per encounter (the parked-mode yield philosophy).
                // Props/walls keep the exact front-park + radial push.
                bool charBlocked = false;
                Vector3 charCenter = Vector3.zero;
                if (blockedHit)
                {
                    var croot = hit.collider.transform.root;
                    charBlocked = croot != null && croot.GetComponentInChildren<Animator>() != null;
                    if (charBlocked)
                    {
                        Self(false);
                        var ch = Physics.OverlapSphereNonAlloc(hit.point, 0.7f, HitBuffer,
                            ~0, QueryTriggerInteraction.Collide);
                        Self(true);
                        Vector3 sum = Vector3.zero; int cnt = 0;
                        for (int i = 0; i < ch; i++)
                        {
                            var col = HitBuffer[i];
                            if (col == null || col.transform.root != croot) continue;
                            sum += col.bounds.center; cnt++;
                        }
                        charCenter = cnt > 0 ? sum / cnt : hit.collider.transform.position;
                    }
                    else
                    {
                        // unconditional front-park: sit just in front of the blocker
                        adjPos = hit.point - probeDir * (Radius + 0.02f);
                        parkFired = true;
                    }
                }
                if (charBlocked)
                {
                    Vector3 away = adjPos - charCenter; away.y = 0f;
                    if (away.sqrMagnitude > 1e-6f && _charAvoid.magnitude < 0.8f)
                    {
                        // LATCH the world direction at encounter start: re-deriving it
                        // from live camera geometry every tick made the box slide
                        // OPPOSITE to camera motion (the "inverted" feel, log corr -1.0)
                        if (_charDirWorld.sqrMagnitude < 1e-8f)
                        {
                            Vector3 lat = cam.transform.right * Vector3.Dot(away, cam.transform.right);
                            float s = lat.magnitude > 1e-4f ? Mathf.Sign(Vector3.Dot(lat, cam.transform.right)) : 1f;
                            _charDirWorld = cam.transform.right * s;
                        }
                        _charAvoid += _charDirWorld * 0.02f;
                        pushFired = true;
                        _lastCharMs = Ms();
                    }
                }
                else if (Ms() - _lastCharMs > 2000)
                {   // encounter over: glide home, then release the latch
                    _charAvoid = Vector3.Lerp(_charAvoid, Vector3.zero, k);
                    if (_charAvoid.sqrMagnitude < 1e-8f) _charDirWorld = Vector3.zero;
                }
                for (int pass = 0; pass < 2; pass++)
                {
                    var hits = Physics.OverlapSphereNonAlloc(adjPos, Radius, HitBuffer, ~0, QueryTriggerInteraction.Collide);
                    bool moved = false;
                    for (int i = 0; i < hits; i++)
                    {
                        var col = HitBuffer[i];
                        if (col == null) continue;
                        // wide rig exclusion (94d3923): the whole rig root, not just cam
                        // children — rig-mounted colliders must not phantom-push the box
                        if (col.transform.IsChildOf(cam.transform)
                            || col.transform.root == cam.transform.root) continue;
                        if (col.transform == ownE || col.transform.IsChildOf(ownE)) continue;
                        var croot2 = col.transform.root;
                        if (croot2 != null && croot2.GetComponentInChildren<Animator>() != null) continue;  // characters yield-latched above
                        Vector3 push = adjPos - col.bounds.center;
                        if (push.sqrMagnitude < 1e-6f) push = _anchorFwd;
                        adjPos += push.normalized * (Radius + 0.05f);
                        moved = true;
                        break;
                    }
                    if (!moved) break;
                }
                // nose-bubble safety (live lateral sign only)
                {
                    Vector3 toCam = adjPos - cam.transform.position;
                    float f = Mathf.Max(Vector3.Dot(toCam, probeDir), 0.05f);
                    float l = Vector3.Dot(toCam, cam.transform.right);
                    float v = Vector3.Dot(toCam, Vector3.up);
                    float needLat = Mathf.Sqrt(Mathf.Max(0f, MinCamClear * MinCamClear - f * f));
                    float sign = Mathf.Abs(l) > 1e-4f ? Mathf.Sign(l) : 1f;
                    float l2 = Mathf.Abs(l) < needLat ? needLat * sign : l;
                    if (Mathf.Abs(l2 - l) > 1e-4f) clampFired = true;
                    adjPos = cam.transform.position + probeDir * f + cam.transform.right * l2 + Vector3.up * v;
                }
                Self(true);
                targetPos = adjPos;
                blocked = blockedHit;
                _lastHitName = (blockedHit && hit.collider != null) ? hit.collider.name : "-";
            }
            if (fovHold)
            {
                // parked physical blocking: latched anchor + ONE-SHOT deflection with a
                // personal-space margin — yield once until the bubble is clear, then
                // stop repositioning (owner spec 2026-12-30). Lateral-biased so the
                // box stays at eye height; capped yield per encounter.
                if (Ms() - _lastProbeMs > 100
                    || (cam.transform.position - _lastProbePos).sqrMagnitude > 0.0009f
                    || _parkAvoid.sqrMagnitude > 1e-8f)
                {
                    _lastProbeMs = Ms(); _lastProbePos = cam.transform.position; _lastProbeRot = cam.transform.rotation;
                    const float Margin = 0.25f;
                    Vector3 probeAt = new Vector3(_parkAnchor.x + _parkAvoid.x, _parkY, _parkAnchor.z + _parkAvoid.z);
                    Self(false);
                    var hits = Physics.OverlapSphereNonAlloc(probeAt, Radius + Margin, HitBuffer, ~0, QueryTriggerInteraction.Collide);
                    _parkHits = hits;
                    for (int i = 0; i < hits; i++)
                    {
                        var col = HitBuffer[i];
                        if (col == null) continue;
                        if (col.transform.IsChildOf(cam.transform)) continue;
                        if (col.transform == ownE || col.transform.IsChildOf(ownE)) continue;
                        Vector3 push = probeAt - col.bounds.center;
                        if (push.sqrMagnitude < 1e-6f) continue;
                        float dist = push.magnitude;
                        float ext = col.bounds.extents.magnitude;
                        if (dist > ext + Radius + Margin) continue;   // outside bubble: settled
                        if (_parkAvoid.magnitude > 0.6f) break;       // yield cap per encounter
                        Vector3 pR = cam.transform.right * Vector3.Dot(push, cam.transform.right);
                        Vector3 pU = Vector3.up * Vector3.Dot(push, Vector3.up);
                        if (pR.sqrMagnitude < pU.sqrMagnitude) pR *= 3.0f;
                        Vector3 dir = (pR + pU * 0.25f).normalized;   // lateral-biased: stay at eye height
                        if (dir.sqrMagnitude < 1e-6f) dir = push.normalized;
                        // latch world direction per encounter (same inversion fix)
                        if (_parkDirWorld.sqrMagnitude < 1e-8f) _parkDirWorld = dir;
                        float need = (ext + Radius + Margin) - dist;
                        _parkAvoid += _parkDirWorld * Mathf.Min(need, 0.30f);
                        pushFired = true;
                        break;
                    }
                    Self(true);
                }
                // keep-away with enter/exit hysteresis (band = margin of safety): engage
                // when the camera closes on the park anchor inside MinCamClear, hold the
                // gap until the camera retreats a full band past it — no boundary jitter
                if (dcaNow > 0f)
                {
                    if (!_keepOn && dcaNow < MinCamClear) _keepOn = true;
                    else if (_keepOn && dcaNow > MinCamClear + MarginBand) _keepOn = false;
                }
                if (_keepOn)
                {
                    // drift the LATCHED anchor away (capped): the box keeps its gap as
                    // the camera closes, smoothly, instead of a weak target nudge
                    Vector3 away = _parkAnchor - cam.transform.position; away.y = 0f;
                    float dh = away.magnitude;
                    if (dh > 1e-4f && dh < MinCamClear)
                    {
                        if ((_parkAnchor - _parkAnchor0).magnitude < 0.6f)
                            _parkAnchor += (away / dh) * Mathf.Min(MinCamClear - dh, 0.015f);
                        keepFired = true;
                    }
                }
            }

            // occlusion avoidance: never sit directly in front of a character (the box
            // covering the NPC's face). 10 Hz scan; damped lateral offset with margin.
            if (Ms() - _lastOccMs > 100)
            {
                _lastOccMs = Ms();
                Vector3 fwdO = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
                if (fwdO.sqrMagnitude > 1e-6f) fwdO.Normalize();
                int nOcc = Physics.OverlapSphereNonAlloc(cam.transform.position + fwdO * 1.2f, 2.2f, ScanBuffer, ~0, QueryTriggerInteraction.Collide);
                Vector3 desired = Vector3.zero;
                _occChars = 0;
                for (int i = 0; i < nOcc; i++)
                {
                    var col = ScanBuffer[i];
                    if (col == null) continue;
                    if (col.transform.IsChildOf(cam.transform)) continue;
                    if (col.transform.IsChildOf(ownE)) continue;
                    if (col.GetComponentInParent<Animator>() == null
                        && col.GetComponentInParent<CharacterController>() == null) continue;  // character only
                    _occChars++;
                    Vector3 head = col.bounds.center + Vector3.up * (col.bounds.extents.y * 0.6f);
                    Vector3 toHead = head - cam.transform.position;
                    float proj = Vector3.Dot(toHead, fwdO);
                    if (proj < 0.3f || proj > 5f) continue;
                    Vector3 axis = toHead / toHead.magnitude;
                    float tSeg = Mathf.Clamp(Vector3.Dot(ownE.position - cam.transform.position, axis), 0f, toHead.magnitude);
                    Vector3 segPt = cam.transform.position + axis * tSeg;
                    float distSeg = (ownE.position - segPt).magnitude;
                    float charR = col.bounds.extents.magnitude * 0.5f;
                    float overlap = (0.45f + charR) - distSeg;
                    if (overlap <= 0f) continue;
                    float latSign = -Mathf.Sign(Vector3.Dot(head - cam.transform.position, cam.transform.right));
                    if (Mathf.Abs(latSign) < 1e-4f) latSign = 1f;
                    Vector3 cand = cam.transform.right * (latSign * (overlap + 0.25f));  // margin of safety
                    if (cand.magnitude > desired.magnitude) desired = cand;
                }
                // identity-driven clearance (the physics scans proved unreliable:
                // chars=0 all run — the girl's collider is not probe-visible). The
                // controller owns the speaker Transform; use it directly: the box
                // silhouette must never cover hers, in either mode.
                _spkDist = -1f;
                var spk = Plugin.SpeakerT;
                if (spk != null)
                {
                    Vector3 headS = spk.position + Vector3.up * 1.35f;
                    Vector3 toS = headS - cam.transform.position;
                    float projS = Vector3.Dot(toS, fwdO);
                    if (projS > 0.4f && projS < 5f)
                    {
                        _spkDist = projS;
                        float latBox = Vector3.Dot(ownE.position - cam.transform.position, cam.transform.right);
                        float latHer = Vector3.Dot(headS - cam.transform.position, cam.transform.right);
                        float need = 0.45f + 0.35f + 0.25f;  // box half + her half + margin
                        if (Mathf.Abs(latBox - latHer) < need)
                        {
                            // OPPOSITE side = minimum displacement that clears her
                            // silhouette. Same-side-beyond pinned the box to her side
                            // (owner: "insistent on staying to the left", occm 1.63 m).
                            float s = latHer >= 0f ? -1f : 1f;
                            Vector3 cand = cam.transform.right * ((latHer + s * need) - latBox);
                            if (cand.magnitude > desired.magnitude) desired = cand;
                        }
                    }
                }
                // cap the clearance: a full-body dodge should never exceed this, or
                // the box leaves the FOV edge entirely
                if (desired.magnitude > 0.8f) desired = desired.normalized * 0.8f;
                // latch clearance per encounter: derive once in world space, hold it.
                // Live re-derivation every tick slid the parked box opposite to camera
                // motion (log: cam/box corr -1.0 with occ=1, push=0, fov=1).
                if (desired.sqrMagnitude > 1e-8f)
                {
                    if (!_occEnc) { _occEnc = true; _occLatDir = desired.normalized; _occLat = desired.magnitude; }
                    else desired = _occLatDir * _occLat;
                    _occClearMs = Ms();
                }
                else if (_occEnc && Ms() - _occClearMs > 1500)
                { _occEnc = false; _occLat = 0f; }
                _occTarget = desired;
            }
            _occAvoid = Vector3.Lerp(_occAvoid, _occTarget, k);
            targetPos += _occAvoid + _charAvoid;

            var own2 = Owned;
            Vector3 pos = Vector3.Lerp(own2.position, targetPos, k);

            Quaternion flat = Quaternion.LookRotation(_anchorFwd, Vector3.up);
            Quaternion full = Quaternion.LookRotation(cam.transform.forward, Vector3.up);
            Quaternion targetRot = Quaternion.Slerp(flat, full, PitchBlend);
            Quaternion rot = Quaternion.Slerp(own2.rotation, targetRot, k);

            own2.SetPositionAndRotation(pos, rot);

            if (DebugOn)
            {
                if (Ms() - _dbgMs > 1000)
                {
                    _dbgMs = Ms();
                    DialogHeadFollow._log.LogInfo(string.Format("[dialog] follow rect={0} carrier={1} rectPos={2} camPos={3} dist={4:F2} cone={5:F1} blocked={6} fov={7} park={8} clamp={9} push={10} keep={11} occ={12} hit={13} chars={14} occm={15} ph={16} spk={17} lat={18}",
                        own2.name, _carrier, own2.position, cam.transform.position,
                        Vector3.Distance(own2.position, cam.transform.position),
                        Vector3.Angle(_anchorFwd, fwd), blocked ? 1 : 0,
                        fovHold ? 1 : 0, parkFired ? 1 : 0, clampFired ? 1 : 0, pushFired ? 1 : 0,
                        keepFired ? 1 : 0, _occAvoid.sqrMagnitude > 1e-4f ? 1 : 0,
                        _lastHitName, _occTarget.magnitude, _parkHits,
                        _spkDist < 0f ? -1f : _spkDist,
                        Vector3.Dot(ownE.position - cam.transform.position, cam.transform.right)));
                }
            }

            if (!_collected) CollectMoves();
            NeutralizeInnerRot(own2);
            ApplyMoves(own2, cam);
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
                if (DialogHeadFollow.DebugLog) DialogHeadFollow._log.LogInfo(string.Format(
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
                    if (comp != null) comp.InitializeAndSnap();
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
