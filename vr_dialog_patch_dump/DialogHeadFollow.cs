using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections;
using Microsoft.CodeAnalysis;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Logger = BepInEx.Logging.Logger;
using IEnumerator = Il2CppSystem.Collections.IEnumerator;

namespace LunarI18n
{
	public class DialogHeadFollow : MonoBehaviour
	{
		public static float Distance = 0.9f;
		public static float CamMinDist = 0.45f;
		public static float TightShift = 0.22f;
		public static float HugGap = 0.22f;
		public static float StepShift = 0.12f;
		public static float FrontConeDeg = 60f;
		private int _escapeSide;
		internal Transform CharAnchor;
		// v3.9.15: NPC collider found by the centre SphereCast — the occlusion
		// reference when CharAnchor is unresolved (anchor=NULL). NpcCoverage samples
		// its bounds, so the lateral push works while STAYING camera-relative.
		internal Collider NpcCollider;
		// v3.9.15: committed lateral push offset. Persisted across frames so the box
		// settles beside the NPC instead of recomputing from the base every frame
		// (the snap-back that oscillated 3.9.13).
		private float _pushExtra;
		private bool _canvasOk;
		private string _lastOccDiag;
		public static bool OccEnabled = true;
		private string _lastSideDiag;
		private long _lastSideLogMs;

		public static float HeightBias = 0.05f;

		public static float FollowK = 6f;

		public static float ConeDeg = 35f;

		public static float PitchBlend = 0.15f;

		public static bool DebugOn = false;

		internal static readonly ManualLogSource _log = Logger.CreateLogSource("LunarI18n");

		private long _dbgMs;

		public RectTransform Target;

		private static readonly long _bootTicks = Stopwatch.GetTimestamp();

		internal static readonly List<DialogHeadFollow> Active = new List<DialogHeadFollow>();

		private int _lastFrame = -1;

		private Vector3 _anchorFwd;
		private Vector3 SideHug(Vector3 camForwardTarget, Vector3 camPos, Camera cam)
		{
			// v3.9.19: controller binding fix (owner directive). 3.9.18 owner log: ZERO charAnchor
			// probes all session -> CharAnchor never bound -> every dialog ran the camera-relative
			// fallback frame. Root cause (log-proven): DialogXrPrefix attaches while the rect is
			// still inactive (returns null before ReadCharAnchor), and the binder's 1-arg path
			// lost its follower when InitializeAndSnap threw (NeutralizeInnerRot interop cast,
			// fixed in 3.9.19) - AttachDialogFollower never returned, so ConvController was never
			// set. Plugin.LastConvInstance (filled by ConvStartPost, log-verified) is the
			// reliable last resort. One controller now feeds BOTH the charAnchor bind and the
			// vanilla side read below.
			Component vCtrl = LastCtrl != null ? LastCtrl : ConvController;
			if (vCtrl == null) vCtrl = Plugin.LastConvInstance;
			// v3.9.25 REVERT: charAnchor bind stays 3.9.18-form (LastCtrl/ConvController only -
			// the recorded blessed state: ReadCharAnchor returns null for the runtime controller,
			// CharAnchor NULL all session). vCtrl's LastConvInstance leg feeds the vanilla side
			// read ONLY; E1 below makes any bind placement-inert regardless.
			if (CharAnchor == null)
			{
				Component anchorCtrl = LastCtrl != null ? LastCtrl : ConvController;
				if (anchorCtrl != null) CharAnchor = Plugin.ReadCharAnchor(anchorCtrl);
			}
			// v3.9.19: vanilla per-line side (owner: vanilla shows the box sometimes left,
			// sometimes right, determined per line). dump.cs ConversationUIRectXController.
			// screenOffsetX (0x38): "conv UI screen X - character screen X, px, negative = LEFT of
			// character"; xrMetersPerScreenPixel (0x68) converts px -> world metres. Reading both
			// per step reproduces the game's own side choice inside the mod frame
			// (SyncToCharacterWorldXR itself stays untouched - it is private and the Public-only
			// reflection in TryVanillaPlacement never finds it).
			float vSidePx = 0f;
			float vMPPx = 0f;
			float vHeight = 0f;
			bool vSideOK = Plugin.ReadVanillaSide(vCtrl, ref vSidePx, ref vMPPx, ref vHeight);
			Vector3 head;
			Vector3 fwd;
			// v3.9.21: CAMERA-RELATIVE frame is the foundation - owner: "Relative positioning to
			// camera is dead, the very basic dependence". The 3.9.19 chain unblock bound CharAnchor
			// for the first time and the anchor branch (head = CharAnchor.position) seated the box
			// AT the NPC, orbiting it as the view rotated - the exact reference-frame flip 3.9.14
			// REVERTed, and what 3.9.15-3.9.18 explicitly avoided ("Placement stays CAMERA-RELATIVE
			// (no reference-frame flip)"; the branch was dead code there because CharAnchor never
			// bound). The box now ALWAYS seats relative to the view: head = the gaze-follow park
			// (camForwardTarget), fwd = horizontal gaze, side = Cross(up, fwd). CharAnchor stays
			// bound ONLY as the controller for the vanilla side read - it never seats the box.
			head = camForwardTarget + Vector3.up * HeightBias;
			fwd = Vector3.ProjectOnPlane(camForwardTarget - camPos, Vector3.up);
			if (fwd.sqrMagnitude < 1E-06f) return camForwardTarget;
			fwd.Normalize();
			Vector3 side = Vector3.Cross(Vector3.up, fwd);
			if (side.sqrMagnitude < 1E-06f) return camForwardTarget;
			side.Normalize();
			// deterministic side: toward camera, committed with deadband (no springing)
			float toward = Vector3.Dot(side, camPos - head);
			int want = toward >= 0f ? 1 : -1;
			if (_escapeSide == 0) _escapeSide = want;
			else if (toward * _escapeSide < -0.15f) _escapeSide = want;
			Vector3 Place(int sign, float extra = 0f)
			{
				Vector3 t = head + side * (sign * (TightShift + extra));
				int g = 0;
				while (g++ < 8)
				{
					float ang = Vector3.Angle(Vector3.ProjectOnPlane(t - head, Vector3.up), fwd);
					if (ang >= FrontConeDeg && ang <= 180f - FrontConeDeg) break;
					t += side * (sign * StepShift);
				}
				while (Vector3.Distance(t, camPos) < CamMinDist && g++ < 12)
					t += side * (sign * StepShift);
				return t;
			}
			// v3.9.15: no occlusion reference at all (neither anchor nor NPC collider)
			// → clear any committed push and fall through to the pure side-hug
			// (== 3.9.4/3.9.14 behaviour). hasOccRef also gates the sweep below.
			bool hasOccRef = CharAnchor != null || NpcCollider != null;
			if (!hasOccRef) _pushExtra = 0f;
			Vector3 target = Place(_escapeSide, _pushExtra);
			// v3.9.0 occlusion acceptance, FOLDED into the existing side commit
			// v3.9.19: VANILLA SIDE WINS. When the game holds a per-line screenOffsetX its sign AND
			// magnitude are the intended side/offset (owner: vanilla flips side per line). Place
			// at head + screenRight * (px * m/px) and SKIP the occlusion hug/sweep below -
			// re-pushing on top of the game's own offset is what threw the box ~1.2 m out of
			// FOV in 3.9.18 (extra pinned ~0.98 clearing the whole ~1.2 m conversation trigger
			// at every range). screenRight is camera-derived, NOT the NPC-facing `side` above:
			// the px convention is screen-space. FrontCone/CamMinDist safety steps still apply
			// (same constants as Place).
			if (vSideOK)
				{
				Vector3 gazeH = Vector3.ProjectOnPlane(camForwardTarget - camPos, Vector3.up);
				if (gazeH.sqrMagnitude < 1E-06f) gazeH = fwd;
				gazeH.Normalize();
				Vector3 screenRight = Vector3.Cross(Vector3.up, gazeH);
				if (screenRight.sqrMagnitude < 1E-06f) screenRight = side;
				screenRight.Normalize();
				int vSign = vSidePx >= 0f ? 1 : -1;
				// v3.9.20: MIN offset floor. A configured-but-tiny px (or mppx) would place the box
				// AT the head (= covering the NPC / front-of-face), and the FrontCone step below
				// cannot catch it: a lateral offset is always ~90 deg off gaze, never < FrontConeDeg.
				// Clamp the vanilla offset into [0.25, 1.5] m, keeping the game's chosen side.
				// v3.9.27: 2-D bias (owner: "both x and y bias, towards sides and corners"). x from
				// screenOffsetX (lateral, the 3.9.4 property), y from xrHeightOffset (vertical).
				// A BIAS, not a fixed seat: clamped to stay inside the camera FOV (owner: "should still
				// stay within FOV"); the push-out/occlusion passes downstream still overrule it when the
				// biased spot is infeasible (owner: "no room -> pushout wins").
				float vOffX = System.Math.Abs(vSidePx) > 0.5f ? Mathf.Clamp(System.Math.Abs(vSidePx) * vMPPx, 0.25f, 1.5f) * vSign : 0f;
				float vOffY = vHeight;
				float fovV = (cam != null) ? cam.fieldOfView : 60f;
				float aspect = (cam != null && cam.aspect > 0.1f) ? cam.aspect : 1.7778f;
				float hHalf = Mathf.Atan(Mathf.Tan(fovV * 0.5f * Mathf.Deg2Rad) * aspect);
				float vHalf = fovV * 0.5f * Mathf.Deg2Rad;
				float dPark = Mathf.Max(0.3f, (camForwardTarget - camPos).magnitude);
				float maxLat = dPark * Mathf.Tan(hHalf * 0.8f);
				float maxVert = dPark * Mathf.Tan(vHalf * 0.8f);
				vOffX = Mathf.Clamp(vOffX, -maxLat, maxLat);
				vOffY = Mathf.Clamp(vOffY, -maxVert, maxVert);
				_escapeSide = vSign;
				_pushExtra = Mathf.Abs(vOffX);
				Vector3 vt = head + screenRight * vOffX + Vector3.up * vOffY;
				int vg = 0;
				float vang = Vector3.Angle(Vector3.ProjectOnPlane(vt - head, Vector3.up), gazeH);
				while (vang < FrontConeDeg && vg++ < 8)
				{
				vt += screenRight * (vSign * StepShift);
				vang = Vector3.Angle(Vector3.ProjectOnPlane(vt - head, Vector3.up), gazeH);
				}
				while (Vector3.Distance(vt, camPos) < CamMinDist && vg++ < 12)
				{
				Vector3 away = vt - camPos;
				if (away.sqrMagnitude < 1E-08f) away = screenRight;
				vt += away.normalized * StepShift;
				}
				target = vt;
				// v3.9.26: side telemetry - rect + controller source + 2 s throttle re-log so a session
				// log shows the side mechanism FIRING (owner: "way more than 5 lines, it was not
				// firing consistently"). Change-triggered-only logging hid the fire rate; src= says
				// whether the read came from the fresh per-fire LastCtrl (last), ConvController
				// (conv), the LastConvInstance fallback (lci), or nothing (null).
				string srcTag = LastCtrl != null ? "last" : (ConvController != null ? "conv" : (Plugin.LastConvInstance != null ? "lci" : "null"));
				string rname = ((Object)(object)Owned != (Object)null) ? ((Object)Owned).name : "?";
				string vmsg = "[side] vanilla rect=" + rname + " src=" + srcTag + " px=" + vSidePx.ToString("0.#") + " m/px=" + vMPPx.ToString("0.####") + " h=" + vHeight.ToString("0.###") + " sign=" + vSign + " offX=" + vOffX.ToString("0.##") + " offY=" + vOffY.ToString("0.##") + " maxLat=" + maxLat.ToString("0.##") + " maxVert=" + maxVert.ToString("0.##");
				if (vmsg != _lastSideDiag || Ms() - _lastSideLogMs > 2000) { _lastSideDiag = vmsg; _lastSideLogMs = Ms(); _log.LogInfo(vmsg); }
			}
			// (owner priority: build on current impl, minimal regression surface):
			// same committed side, same deadband, same gated eval; bias applied
			// BEFORE the unconditional push-out (ledger S8/S9). Fallback = current
			// behavior on any failure. v3.9.15: the occlusion source is CharAnchor
			// body samples when the anchor resolves, else the SphereCast-found NPC
			// collider (NpcCoverage) — and the winning lateral offset is PERSISTED
			// (_pushExtra) so the box settles beside the NPC instead of recomputing
			// from the base every frame (the snap-back that oscillated 3.9.13).
			else if (OccEnabled && _canvasOk && Owned != null && hasOccRef)
			{
				RectTransform rr = Owned as RectTransform;
				if (NpcCollider != null && rr != null)
				{
					// v3.9.17: GEOMETRIC HUG (owner spec 2027-01-01). The 3.9.15 sweep
					// demanded OccScore==0 — zero coverage of all 7 collider-BOUND sample
					// points — a conservative proxy that over-reached to ~1.2 m lateral even
					// when the NPC was clearly visible much nearer. Instead: place the panel's
					// inner PLANE EDGE a fixed HugGap (0.22) past the NPC's near-side silhouette
					// so the WHOLE npc (face/body/hands/legs) stays visible, at the minimum such
					// offset. Sticky committed side + a small hysteresis deadband keep it
					// dead-stable: no left<->right bounce, no boundary judder. The 0.22 push-out
					// (OverlapSphere, 3.9.11-stable) is left untouched as the 3D safety net.
					Bounds nb = NpcCollider.bounds;
					float npcRel = Vector3.Dot(nb.center - head, side);
					float npcReach = Mathf.Abs(side.x) * nb.extents.x + Mathf.Abs(side.y) * nb.extents.y + Mathf.Abs(side.z) * nb.extents.z;
					int sign = _escapeSide;
					float npcNear = npcRel + sign * npcReach;
					// v3.9.18: WORLD units. rect.width/height are canvas units; mixing them with
					// world-meter npcRel/npcReach/HugGap made nearEdge ~+/-250, so Clamp(0,1)
					// pinned extra=1 on every line (3.9.17 log: 1182/1182). Scale to metres.
					float W = rr.rect.width * rr.lossyScale.x;
					float H = rr.rect.height * rr.lossyScale.y;
					Vector2 pv = rr.pivot;
					float rx = Vector3.Dot(rr.right, side);
					float ry = Vector3.Dot(rr.up, side);
					float x0 = -pv.x * W;
					float x1 = (1f - pv.x) * W;
					float y0 = -pv.y * H;
					float y1 = (1f - pv.y) * H;
					float c00 = x0 * rx + y0 * ry;
					float c01 = x0 * rx + y1 * ry;
					float c10 = x1 * rx + y0 * ry;
					float c11 = x1 * rx + y1 * ry;
					float nearEdge = sign > 0
						? Mathf.Min(Mathf.Min(c00, c01), Mathf.Min(c10, c11))
						: Mathf.Max(Mathf.Max(c00, c01), Mathf.Max(c10, c11));
					float centreSide = npcNear + sign * HugGap - nearEdge;
					float rawExtra = sign * centreSide - TightShift;
					float extra = Mathf.Clamp(rawExtra, 0f, 1.0f);
					// v3.9.19: owner 3.9.4 occlusion profile - at <=0.55 m player-NPC range the 0.9 m
					// camera park sits BEHIND the NPC's depth so the box cannot occlude at all; partial
					// cover ~0.9 m; full cover only >1 m. 3.9.18 cleared the whole ~1.2 m conversation
					// trigger at every range and threw the box to dist 1.51 (out of FOV) at close range.
					// Scale the extra by a severity ramp. v3.9.21: UNCONDITIONAL - placement is now
					// ALWAYS camera-relative (the v3.9.19 gate `CharAnchor == null` died the moment
					// the chain bound the anchor while placement stayed camera-relative). The owner
					// 3.9.4 profile applies whenever the hug runs: <=0.55 m no push, ~0.9 m partial,
					// >=1 m full. (The geometric-hug branch guarantees NpcCollider != null.)
					float ramp = 1f;
					float npcDist = Vector3.Distance(camPos, NpcCollider.bounds.center);
					ramp = Mathf.Clamp((npcDist - 0.55f) / 0.45f, 0f, 1f);
					extra *= ramp;
					if (extra <= 0f) _pushExtra = 0f;
					else if (Mathf.Abs(extra - _pushExtra) > 0.02f) _pushExtra = extra;
					target = Place(sign, _pushExtra);
					string tmsg = "[occ] hug sign=" + sign
						+ " extra=" + _pushExtra.ToString("0.##")
						+ " npcRel=" + npcRel.ToString("0.##")
						+ " npcReach=" + npcReach.ToString("0.##")
						+ " nearEdge=" + nearEdge.ToString("0.##")
						+ " gap=" + HugGap.ToString("0.##")
						+ " npcDist=" + npcDist.ToString("0.##")
						+ " ramp=" + ramp.ToString("0.##");
					if (tmsg != _lastOccDiag) { _lastOccDiag = tmsg; _log.LogInfo(tmsg); }
				}
				else
				{
					// CharAnchor path (binder armed): keep the proven 3.9.15 screen-space
					// sweep — BodyOcclusion already models the anchor body. Rare in the owner
					// setup (binder disarmed); preserved so no gated token is removed silently.
					float sc = OccScore(target, camPos, side, head);
					float best = sc;
					Vector3 bestT = target;
					int bestSign = _escapeSide;
					float bestExtra = _pushExtra;
					int bestTries = 0;
					for (int tries = 1; tries <= 6 && best > 0f; tries++)
					{
						float extra = _pushExtra + 0.16f * tries;
						if (extra > 1.0f) break;
						for (int sgn = 0; sgn < 2; sgn++)
						{
							int sign = sgn == 0 ? _escapeSide : -_escapeSide;
							Vector3 cand = Place(sign, extra);
							float c = OccScore(cand, camPos, side, head);
							bool better = c < best - 1E-04f || (c == best && sign == _escapeSide && bestSign != _escapeSide);
							if (better) { best = c; bestT = cand; bestSign = sign; bestExtra = extra; bestTries = tries; }
						}
					}
					if (bestTries > 0)
					{
						string tmsg = "[occ] ref=" + (CharAnchor != null ? "anchor" : "collider")
							+ " sc0=" + sc.ToString("0.##") + " best=" + best.ToString("0.##")
							+ " tries=" + bestTries + " side=" + bestSign + " extra=" + bestExtra.ToString("0.##");
						if (tmsg != _lastOccDiag) { _lastOccDiag = tmsg; _log.LogInfo(tmsg); }
						_escapeSide = bestSign;
						_pushExtra = bestExtra;
						target = bestT;
					}
				}
			}
			return target;
		}
		private float BodyOcclusion(Vector3 panelPos, Vector3 camPos, Vector3 side, Vector3 head)
		{
			RectTransform rr = Owned as RectTransform;
			if (rr == null || CharAnchor == null) return 0f;
			float h = CharAnchor.lossyScale.y > 0.1f ? CharAnchor.lossyScale.y : 1.7f;
			Vector3 n = Owned.forward;
			// v3.9.18: world units (canvas rect x lossyScale). lx/ly below are world
			// projections, so the rect test must be in metres or it never rejects and
			// OccScore stays pinned ~1 (the sweep can never find clearance).
			float width = rr.rect.width * rr.lossyScale.x;
			float height = rr.rect.height * rr.lossyScale.y;
			Vector2 pivot = rr.pivot;
			int occ = 0;
			int tot = 0;
			for (int i = 0; i < OccSamples.Length; i++)
			{
				Vector3 off = OccSamples[i];
				Vector3 samp = head + side * (off.x * h) + Vector3.up * (off.y * h);
				Vector3 ray = samp - camPos;
				float dist = ray.magnitude;
				if (dist < 0.05f) continue;
				tot++;
				ray /= dist;
				float denom = Vector3.Dot(ray, n);
				if (Mathf.Abs(denom) < 1E-04f) continue;
				float t = Vector3.Dot(panelPos - camPos, n) / denom;
				if (t <= 0.0001f || t >= dist) continue;
				Vector3 v = camPos + ray * t - panelPos;
				float lx = Vector3.Dot(v, Owned.right);
				float ly = Vector3.Dot(v, Owned.up);
				if (lx >= -pivot.x * width && lx <= (1f - pivot.x) * width
					&& ly >= -pivot.y * height && ly <= (1f - pivot.y) * height) occ++;
			}
			return tot == 0 ? 0f : (float)occ / (float)tot;
		}
		private static readonly Vector3[] OccSamples = new Vector3[]
		{
			new Vector3(0f, 0.98f), new Vector3(-0.05f, 0.92f), new Vector3(0.05f, 0.92f),
			new Vector3(0f, 0.72f), new Vector3(-0.16f, 0.8f), new Vector3(0.16f, 0.8f)
		};

		// v3.9.15: reused scratch buffer for NpcCoverage sample points (pump is
		// single-threaded; avoids a per-frame Vector3[] allocation).
		private static readonly Vector3[] NpcBuf = new Vector3[7];

		// v3.9.15: unified occlusion score for the side-hug sweep. CharAnchor body
		// samples when the anchor resolves (3.9.0 path); else coverage of the
		// SphereCast-found NPC collider so avoidance works while staying
		// camera-relative; 0 when no reference is available (no avoidance).
		private float OccScore(Vector3 panelPos, Vector3 camPos, Vector3 side, Vector3 head)
		{
			// v3.9.21: the anchor body path stays DORMANT. BodyOcclusion samples around `head`,
			// which in the camera-relative frame is the park point - phantom body samples in front
			// of the camera - and OccSamples' y-band (0.72-0.98 x height) assumes a feet-level
			// reference that a chest-level CharAnchor never provided. It never ran in an owner
			// session; 3.9.18-verified avoidance = collider coverage only (hug + NpcCoverage).
			// Method + signature kept (not a gate token; no silent removal of mechanism code).
			if (NpcCollider != null) return NpcCoverage(panelPos, camPos);
			return 0f;
		}

		// v3.9.15: collider-driven coverage — the fraction of the NPC collider's
		// screen footprint covered by the panel at panelPos, seen from camPos. Used
		// when CharAnchor==null (anchor=NULL): the centre SphereCast already found
		// the NPC collider, so sample its world bounds (centre + 6 face offsets) and
		// run the SAME ray-vs-rect test as BodyOcclusion. 0 = panel clears the NPC.
		private float NpcCoverage(Vector3 panelPos, Vector3 camPos)
		{
			RectTransform rr = Owned as RectTransform;
			Collider npc = NpcCollider;
			if (rr == null || npc == null) return 0f;
			Bounds b = npc.bounds;
			Vector3 n = rr.forward;
			// v3.9.18: world units (canvas rect x lossyScale) - same fix as BodyOcclusion.
			float width = rr.rect.width * rr.lossyScale.x;
			float height = rr.rect.height * rr.lossyScale.y;
			Vector2 pivot = rr.pivot;
			Vector3 c = b.center;
			Vector3 e = b.extents;
			Vector3[] pts = NpcBuf;
			pts[0] = c;
			pts[1] = c + Vector3.up * e.y;
			pts[2] = c - Vector3.up * e.y;
			pts[3] = c + Vector3.right * e.x;
			pts[4] = c - Vector3.right * e.x;
			pts[5] = c + Vector3.forward * e.z;
			pts[6] = c - Vector3.forward * e.z;
			int occ = 0;
			int tot = 0;
			for (int i = 0; i < pts.Length; i++)
			{
				Vector3 ray = pts[i] - camPos;
				float dist = ray.magnitude;
				if (dist < 0.05f) continue;
				ray /= dist;
				float denom = Vector3.Dot(ray, n);
				if (Mathf.Abs(denom) < 1E-04f) continue;
				float t = Vector3.Dot(panelPos - camPos, n) / denom;
				if (t <= 0.0001f || t >= dist) continue;
				Vector3 v = camPos + ray * t - panelPos;
				float lx = Vector3.Dot(v, rr.right);
				float ly = Vector3.Dot(v, rr.up);
				if (lx >= -pivot.x * width && lx <= (1f - pivot.x) * width
					&& ly >= -pivot.y * height && ly <= (1f - pivot.y) * height) occ++;
				tot++;
			}
			return tot == 0 ? 0f : (float)occ / (float)tot;
		}


		private bool _hasAnchor;

		private static bool _censused;

		private long _lastStepMs;

		private long _lastVanillaMs;

		private long _lastProbeMs;

		private long _lastHierMs;

		private Vector3 _lastProbePos;

		private Quaternion _lastProbeRot;

		private bool _lastBlocked;
		private bool _gateDiagDone;
		internal Component LastCtrl;

		private Vector3 _lastAdjPos;

		private Vector3 _lastHierPos;

		private Vector3 _commitDir;

		private string _lastHitName = "-";

		private long _lastProbeLogMs;

		internal static bool DebugLog;

		private static readonly HashSet<int> _tmpMoveIds = new HashSet<int>();

		private long _lastDtMs;

		private bool _wasActive;

		private string _carrier = "unmarked";

		private bool _keepAliveStarted;

		internal bool _snapped;

		private static readonly Collider[] HitBuffer = (Collider[])(object)new Collider[4];

		private static readonly Collider[] ScanBuffer = (Collider[])(object)new Collider[24];

		private readonly List<Tuple<Transform, Vector3, Quaternion>> _moves = new List<Tuple<Transform, Vector3, Quaternion>>();

		private bool _collected;

		private readonly List<Collider> _self = new List<Collider>();

		public bool RigidRoot;

		public Component ConvController;

		private MethodInfo _syncXR;

		private bool _syncXTried;

		internal static bool SuppressVanilla;

		private Transform Owned
		{
			get
			{
				if (!((Object)(object)Target != (Object)null))
				{
					return ((Component)this).transform;
				}
				return (Transform)(object)Target;
			}
		}

		internal static long Ms()
		{
			return (Stopwatch.GetTimestamp() - _bootTicks) * 1000 / Stopwatch.Frequency;
		}

		private void OnEnable()
		{
			if (!Active.Contains(this))
			{
				Active.Add(this);
			}
		}

		private void OnDisable()
		{
			Active.Remove(this);
		}

		internal static void Pump(float dt, string carrier)
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			if (DebugOn && ((Il2CppArrayBase<Camera>)(object)Camera.allCameras).Length > 0 && !_censused && Ms() > 3000)
			{
				StringBuilder stringBuilder = new StringBuilder("[dialog] cam census:");
				foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
				{
					string arg = "?";
					string arg2 = "?";
					bool flag = false;
					try
					{
						arg = ((Object)item).name;
						flag = item.stereoEnabled;
						arg2 = ((object)item.cameraType/*cast due to .constrained prefix*/).ToString();
					}
					catch
					{
					}
					stringBuilder.Append($" {arg}(stereo={flag},type={arg2})");
				}
				_log.LogInfo((object)stringBuilder.ToString());
				_censused = true;
			}
			for (int i = 0; i < Active.Count; i++)
			{
				if ((Object)(object)Active[i] != (Object)null)
				{
					Active[i].Step(dt, carrier);
				}
			}
		}

		public void Step(float dt)
		{
			Step(dt, "unmarked");
		}

		public void Step(float dt, string carrier)
		{
			Transform owned = Owned;
			if (!((Object)(object)owned != (Object)null) || !((Component)owned).gameObject.activeInHierarchy)
			{
				_wasActive = false;
				return;
			}
			if (!_wasActive)
			{
				_wasActive = true;
				InitializeAndSnap();
			}
			long num = Ms();
			if (num - _lastStepMs >= 8)
			{
				float dt2 = ((_lastDtMs == 0L) ? 0.016f : ((float)(num - _lastDtMs) / 1000f));
				_lastStepMs = num;
				_lastDtMs = num;
				_carrier = carrier;
				StepBodyReal(dt2);
			}
		}

		public void InitializeAndSnap()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			Camera val = ResolveCam();
			Transform owned = Owned;
			if ((Object)(object)val == (Object)null)
			{
				_log.LogInfo((object)"[dialog] snap FAIL: no camera");
				return;
			}
			Vector3 anchorFwd = Vector3.ProjectOnPlane(((Component)val).transform.forward, Vector3.up);
			if (anchorFwd.sqrMagnitude < 1E-06f)
			{
				anchorFwd = Vector3.forward;
			}
			anchorFwd.Normalize();
			_anchorFwd = anchorFwd;
			_hasAnchor = true;
			// v3.9.19: gaze-follow snap park (same rule as the per-frame val5 below).
			Vector3 gazeSnap = ((Component)val).transform.forward;
			if (gazeSnap.sqrMagnitude < 1E-06f) gazeSnap = _anchorFwd;
			Vector3 val2 = ((Component)val).transform.position + gazeSnap * Distance + Vector3.up * HeightBias;
			_escapeSide = 0;
			_pushExtra = 0f;
			NpcCollider = null;
			// v3.9.18: force the first post-attach frame through the park path so _lastAdjPos
			// is recomputed fresh - the de-gated val3 reads it unconditionally, and a stale
			// _lastProbeMs would early-out and snap the box to the previous dialog's pos.
			_lastProbeMs = 0;
			_lastBlocked = false;
			var occCanvas = GetComponentInParent<Canvas>();
			_canvasOk = occCanvas != null && occCanvas.renderMode == RenderMode.WorldSpace;
			_gateDiagDone = false;
			Quaternion val3 = Quaternion.LookRotation(((Component)val).transform.forward, Vector3.up);
			// v3.9.19: TRUE BILLBOARD snap (same rule as the per-frame pose below): face the camera
			// from the box's position - yaw grows as the box sits further to the side, pitch
			// follows the headset look, world-up kills roll.
			Vector3 snapEye = val2 - ((Component)val).transform.position;
			Quaternion val4 = snapEye.sqrMagnitude > 1E-04f
				? Quaternion.LookRotation(snapEye, Vector3.up)
				: Quaternion.Slerp(Quaternion.LookRotation(_anchorFwd, Vector3.up), val3, PitchBlend);
			_ = owned.position;
			if (!_collected)
			{
				CollectMoves();
			}
			// v3.9.25 REVERT: snap-site triad calls LIVE exactly as 3.9.18 (regime anchor). The
			// NeutralizeInnerRot throw here kills the snap BEFORE SetPositionAndRotation - the
			// recorded blessed state: snap never completes, Step's placement is the last writer.
			NeutralizeInnerRot(owned);
			owned.SetPositionAndRotation(val2, val4);
			ApplyMoves(owned, val);
			_snapped = true;
			if (!_keepAliveStarted)
			{
				_keepAliveStarted = true;
				((MonoBehaviour)this).InvokeRepeating("KeepAliveTick", 0.016f, 0.016f);
			}
		}

		private static void AlignFacing(Transform ttT, Transform alignTo, Camera cam)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)ttT == (Object)null || (Object)(object)alignTo == (Object)null || (Object)(object)cam == (Object)null)
			{
				return;
			}
			Vector3 val = ((Component)cam).transform.position - ttT.position;
			if (!(val.sqrMagnitude < 1E-06f))
			{
				val.Normalize();
				Vector3 val2 = Vector3.ProjectOnPlane(val, Vector3.up);
				if (val2.sqrMagnitude < 1E-06f)
				{
					val2 = Vector3.forward;
				}
				Quaternion val3 = Quaternion.LookRotation(val2.normalized, Vector3.up);
				if (ScaleDetSign(ttT, alignTo) > 0f)
				{
					val3 *= Quaternion.Euler(0f, 180f, 0f);
				}
				if (Quaternion.Angle(ttT.rotation, val3) > 5f)
				{
					ttT.rotation = val3;
				}
			}
		}

		private static float ScaleDetSign(Transform t, Transform stop)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			float num = 1f;
			Transform val = t;
			while ((Object)(object)val != (Object)null && (Object)(object)val != (Object)(object)stop)
			{
				num *= val.localScale.x * val.localScale.y * val.localScale.z;
				val = val.parent;
			}
			return num;
		}

		private static void NeutralizeInnerRot(Transform own)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)own == (Object)null)
			{
				return;
			}
			Quaternion identity = Quaternion.identity;
			// v3.9.25 REVERT: enumerator form restored EXACTLY as 3.9.18 (owner directive: restore
			// the working behaviour). The Il2CppInterop cast throw is LOAD-BEARING - the regime
			// anchor: it kills the snap (before SetPositionAndRotation) and the per-frame weld
			// (ApplyMoves sits after it), while StepBodyReal's placement commits BEFORE it. 3.9.19's
			// childCount "fix" completed the snap -> front-of-face pinning (owner-rejected); the
			// throw regime is the only owner-blessed follow regime on record (high-frequency
			// syncXR pump + snap-never-completes + Step placement as last writer).
			IEnumerator enumerator = own.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Transform val = (Transform)enumerator.Current;
					if ((((Object)val).name.StartsWith("Conv") || ((Object)val).name.StartsWith("Popup")) && val.localRotation != identity)
					{
						val.localRotation = identity;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}

		private void ApplyMoves(Transform own2, Camera cam)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			foreach (Tuple<Transform, Vector3, Quaternion> move in _moves)
			{
				Transform item = move.Item1;
				if (!((Object)(object)item == (Object)null))
				{
					item.position = own2.TransformPoint(move.Item2);
					if (_tmpMoveIds.Contains(((Object)item).GetInstanceID()))
					{
						AlignFacing(item, own2, cam);
					}
					else
					{
						item.rotation = own2.rotation * move.Item3;
					}
				}
			}
		}

		public void ReapplyPose()
		{
			Transform owned = Owned;
			if (!((Object)(object)owned == (Object)null))
			{
				ApplyMoves(owned, ResolveCam());
			}
		}

		private void KeepAliveTick()
		{
			if (Active.Contains(this))
			{
				Step(0.016f, "keepalive");
			}
		}

		private void LogHierarchy(Transform own, Camera cam)
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				StringBuilder stringBuilder = new StringBuilder("[dialog] hierarchy rect=");
				stringBuilder.Append(((Object)own).name);
				Transform val = own;
				for (int i = 0; i < 6; i++)
				{
					if (!((Object)(object)val != (Object)null))
					{
						break;
					}
					stringBuilder.Append(" <- ");
					stringBuilder.Append(((Object)(object)val.parent != (Object)null) ? ((Object)val.parent).name : "ROOT");
					val = val.parent;
				}
				Canvas componentInParent = ((Component)own).GetComponentInParent<Canvas>();
				stringBuilder.Append(" canvas=").Append(((Object)(object)componentInParent != (Object)null) ? (((Object)componentInParent).name + "/" + ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString()) : "NULL");
				stringBuilder.Append(" children=").Append(own.childCount);
				for (int j = 0; j < own.childCount && j < 5; j++)
				{
					stringBuilder.Append(' ').Append(((Object)own.GetChild(j)).name);
				}
				_log.LogInfo((object)stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				_log.LogWarning((object)("[dialog] hierarchy log fail: " + ex.Message));
			}
		}

		private void CollectSelf()
		{
			_self.Clear();
			foreach (Collider componentsInChild in ((Component)Owned).GetComponentsInChildren<Collider>(true))
			{
				if ((Object)(object)componentsInChild != (Object)null)
				{
					_self.Add(componentsInChild);
				}
			}
			foreach (Tuple<Transform, Vector3, Quaternion> move in _moves)
			{
				if (!((Object)(object)move.Item1 != (Object)null))
				{
					continue;
				}
				foreach (Collider component in ((Component)move.Item1).GetComponents<Collider>())
				{
					if ((Object)(object)component != (Object)null && !_self.Contains(component))
					{
						_self.Add(component);
					}
				}
			}
		}

		private void Self(bool on)
		{
			for (int i = 0; i < _self.Count; i++)
			{
				if ((Object)(object)_self[i] != (Object)null)
				{
					_self[i].enabled = on;
				}
			}
		}

		private static bool IsSceneProp(Renderer r)
		{
			try
			{
				if ((Object)(object)r == (Object)null)
				{
					return false;
				}
				if ((Object)(object)((Component)r).GetComponentInParent<Canvas>() != (Object)null)
				{
					return false;
				}
				return true;
			}
			catch
			{
				return false;
			}
		}

		private static bool IsDialogVisual(Transform t)
		{
			try
			{
				Transform val = t;
				while ((Object)(object)val != (Object)null)
				{
					if ((Object)(object)((Component)val).GetComponent<Canvas>() != (Object)null)
					{
						return ((Object)val).name.IndexOf("Conv") >= 0;
					}
					val = val.parent;
				}
			}
			catch
			{
			}
			return false;
		}

		private void AddMove(Transform own, Transform vis, HashSet<Transform> seen)
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			if (!((Object)(object)vis == (Object)null) && !((Object)(object)vis == (Object)(object)own) && seen.Add(vis) && (!((Object)(object)((Component)vis).GetComponent<Renderer>() == (Object)null) || !((Object)(object)((Component)vis).GetComponent<TMP_Text>() == (Object)null)) && IsDialogVisual(vis) && !vis.IsChildOf(own))
			{
				if ((Object)(object)((Component)vis).GetComponent<TMP_Text>() != (Object)null)
				{
					_tmpMoveIds.Add(((Object)vis).GetInstanceID());
				}
				_moves.Add(Tuple.Create<Transform, Vector3, Quaternion>(vis, own.InverseTransformPoint(vis.position), Quaternion.Inverse(own.rotation) * vis.rotation));
			}
		}

		private void CollectMoves()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			_collected = true;
			if (RigidRoot)
			{
				return;
			}
			Camera val = ResolveCam();
			Transform owned = Owned;
			HashSet<Transform> hashSet = new HashSet<Transform>();
			Transform parent = owned.parent;
			while ((Object)(object)parent != (Object)null)
			{
				foreach (TMP_Text componentsInChild in ((Component)parent).GetComponentsInChildren<TMP_Text>(true))
				{
					AddMove(owned, componentsInChild.transform, hashSet);
				}
				foreach (Renderer componentsInChild2 in ((Component)parent).GetComponentsInChildren<Renderer>(true))
				{
					if ((Object)(object)componentsInChild2 != (Object)null && (Object)(object)((Component)componentsInChild2).transform != (Object)null && !IsSceneProp(componentsInChild2))
					{
						AddMove(owned, ((Component)componentsInChild2).transform, hashSet);
					}
				}
				if ((Object)(object)parent.parent == (Object)null)
				{
					break;
				}
				parent = parent.parent;
			}
			int num = Physics.OverlapSphereNonAlloc(owned.position + Vector3.up * HeightBias, 1.4f, ScanBuffer);
			for (int i = 0; i < num; i++)
			{
				Collider val2 = ScanBuffer[i];
				if ((Object)(object)val2 == (Object)null || (Object)(object)((Component)val2).transform == (Object)null || ((Object)(object)val != (Object)null && (((Component)val2).transform.IsChildOf(((Component)val).transform) || (Object)(object)((Component)val2).transform.root == (Object)(object)((Component)val).transform.root)))
				{
					continue;
				}
				Transform val3 = ((Component)val2).transform;
				for (int j = 0; j < 4; j++)
				{
					if (!((Object)(object)val3 != (Object)null))
					{
						break;
					}
					if (!((Object)(object)((Component)val3).GetComponent<Renderer>() == (Object)null))
					{
						break;
					}
					if (!((Object)(object)((Component)val3).GetComponent<TMP_Text>() == (Object)null))
					{
						break;
					}
					if (!((Object)(object)val3.parent != (Object)null))
					{
						break;
					}
					val3 = val3.parent;
				}
				if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3 == (Object)(object)owned) && hashSet.Add(val3) && (!((Object)(object)((Component)val3).GetComponent<Renderer>() == (Object)null) || !((Object)(object)((Component)val3).GetComponent<TMP_Text>() == (Object)null)) && IsDialogVisual(val3))
				{
					if ((Object)(object)((Component)val3).GetComponent<TMP_Text>() != (Object)null)
					{
						_tmpMoveIds.Add(((Object)val3).GetInstanceID());
					}
					_moves.Add(Tuple.Create<Transform, Vector3, Quaternion>(val3, owned.InverseTransformPoint(val3.position), Quaternion.Inverse(owned.rotation) * val3.rotation));
				}
			}
			CollectSelf();
		}

		internal static Camera XrActiveCam()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Invalid comparison between Unknown and I4
			foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if (SafeStereo(item))
				{
					return item;
				}
			}
			foreach (Camera item2 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item2 != (Object)null && ((Behaviour)item2).isActiveAndEnabled && (int)item2.cameraType == 8)
				{
					return item2;
				}
			}
			return null;
		}

		internal static bool SafeStereo(Camera c)
		{
			try
			{
				return (Object)(object)c != (Object)null && ((Behaviour)c).isActiveAndEnabled && c.stereoEnabled;
			}
			catch
			{
				return false;
			}
		}

		private Camera ResolveCam()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Invalid comparison between Unknown and I4
			Camera val = CamFromController();
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
			foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item != (Object)null && SafeStereo(item))
				{
					return item;
				}
			}
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null && ((Behaviour)main).isActiveAndEnabled)
			{
				return main;
			}
			foreach (Camera item2 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item2 != (Object)null && ((Behaviour)item2).isActiveAndEnabled && (int)item2.cameraType == 8)
				{
					return item2;
				}
			}
			foreach (Camera item3 in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
			{
				if ((Object)(object)item3 != (Object)null && ((Behaviour)item3).isActiveAndEnabled)
				{
					return item3;
				}
			}
			return null;
		}

		private bool TryVanillaPlacement()
		{
			if ((Object)(object)ConvController == (Object)null || SuppressVanilla)
			{
				return false;
			}
			if (!_syncXTried)
			{
				_syncXTried = true;
				_syncXR = ((object)ConvController).GetType().GetMethod("SyncToCharacterWorldXR", BindingFlags.Instance | BindingFlags.Public);
				if (_syncXR == null)
				{
					_log.LogInfo((object)"[dialog] SyncToCharacterWorldXR method not found on controller");
				}
			}
			if (_syncXR == null)
			{
				return false;
			}
			try
			{
				_syncXR.Invoke(ConvController, null);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private Camera CamFromController()
		{
			if ((Object)(object)ConvController == (Object)null)
			{
				return null;
			}
			try
			{
				string[] array = new string[2] { "xrCamera", "worldCamera" };
				foreach (string name in array)
				{
					FieldInfo field = ((object)ConvController).GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						object? value = field.GetValue(ConvController);
						Camera val = (Camera)((value is Camera) ? value : null);
						if ((Object)(object)val != (Object)null && ((Behaviour)val).isActiveAndEnabled)
						{
							return val;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		private void LateUpdate()
		{
			Step(0.016f, "late");
		}

		private void StepBodyReal(float dt)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0501: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_0512: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_051e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0522: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0533: Unknown result type (might be due to invalid IL or missing references)
			//IL_0535: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_048b: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_0476: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0359: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_0416: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0424: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			if (TryVanillaPlacement())
			{
				return;
			}
			Camera val = ResolveCam();
			if ((Object)(object)val == (Object)null)
			{
				Object.Destroy((Object)(object)this);
				return;
			}
			Vector3 val2 = Vector3.ProjectOnPlane(((Component)val).transform.forward, Vector3.up);
			if (val2.sqrMagnitude < 1E-06f)
			{
				val2 = Vector3.forward;
			}
			val2.Normalize();
			float num = 1f - Mathf.Exp((0f - FollowK) * dt);
			if (!_hasAnchor)
			{
				_anchorFwd = val2;
				_hasAnchor = true;
			}
			else if (Vector3.Angle(_anchorFwd, val2) > ConeDeg)
			{
				_anchorFwd = Vector3.Slerp(_anchorFwd, val2, num);
			}
			Vector3 val3 = ((Component)val).transform.position + _anchorFwd * Distance + Vector3.up * HeightBias;
			Transform owned = Owned;
			Vector3 val4;
			if (!_lastBlocked && Ms() - _lastProbeMs <= 100)
			{
				val4 = ((Component)val).transform.position - _lastProbePos;
				if (!(val4.sqrMagnitude > 0.0009f) && !(Quaternion.Angle(((Component)val).transform.rotation, _lastProbeRot) > 3f))
				{
					goto IL_04bc;
				}
			}
			_lastProbeMs = Ms();
			_lastProbePos = ((Component)val).transform.position;
			_lastProbeRot = ((Component)val).transform.rotation;
			// v3.9.19: gaze-follow park (owner: "the text box can also move along the vertical plane
			// following the headset camera looking direction"). _anchorFwd is horizontal
			// (ProjectOnPlane) so the old park never rose/fell with head pitch. Park along the
			// FULL camera forward; the side/cone math downstream still projects to horizontal.
			Vector3 gazeFull = ((Component)val).transform.forward;
			if (gazeFull.sqrMagnitude < 1E-06f) gazeFull = _anchorFwd;
			Vector3 val5 = ((Component)val).transform.position + gazeFull * Distance + Vector3.up * HeightBias;
			Self(on: false);
			RaycastHit val6 = default(RaycastHit);
			bool flag = Physics.SphereCast(((Component)val).transform.position + Vector3.up * HeightBias, 0.22f, _anchorFwd, out val6, Distance, -1) && (!((Object)(object)val6.collider != (Object)null) || (!((Object)(object)((Component)val6.collider).transform == (Object)(object)owned) && !((Component)val6.collider).transform.IsChildOf(owned) && !((Component)val6.collider).transform.IsChildOf(((Component)val).transform)));
			if (flag && CharAnchor != null && val6.collider != null)
			{
				var ct = val6.collider.transform;
				if (ct == CharAnchor.root || ct.IsChildOf(CharAnchor.root)) flag = false;
			}
			if (flag)
			{
				val5 = val6.point - _anchorFwd * 0.24f;
			}
			// v3.9.16: STICKY latch - capture the SphereCast-found NPC collider on the
			// first hit and HOLD it for the dialog (InitializeAndSnap resets per attach).
			// The park cast intermittently misses the small Head/Chest target at the
			// 0.9 m range edge (VR head motion); nulling on every miss reset _pushExtra
			// and re-committed the side each frame, so the box jittered aside<->center
			// and flip-flopped sides (3.9.15 log: side 1/-1 flip, extra 0.16..0.96 jump).
			// Latching lets the STABLE NpcCoverage (not the flaky cast) drive avoidance,
			// so the box settles beside the NPC and stays. A destroyed collider yields 0
			// via the Unity null-checks in OccScore/NpcCoverage - safe.
			if (flag && ((Object)val6.collider != (Object)null)) NpcCollider = val6.collider;
			val5 = SideHug(val5, ((Component)val).transform.position, val);
			Vector3 val7 = val5;
			for (int i = 0; i < 2; i++)
			{
				// v3.9.26: push-out safety margin HALVED 0.22 -> 0.11 (owner directive: "reduce the
				// pushout ... half the current knob so it is even closer to the npc" - the margin of
				// safety from the box inner edge to the NPC). 3.9.25 log: blocked=1 hit=Head x95 -
				// the extents+0.32 threshold pushed the box 0.32 m off the NPC per iteration.
				// vr_gate token updated DELIBERATELY in the same change (owner directive, never silent).
				int num2 = Physics.OverlapSphereNonAlloc(val5, 0.11f, HitBuffer);
				bool flag2 = false;
				for (int j = 0; j < num2; j++)
				{
					Collider val8 = HitBuffer[j];
					if ((Object)(object)val8 == (Object)null || ((Component)val8).transform.IsChildOf(((Component)val).transform) || (Object)(object)((Component)val8).transform == (Object)(object)owned || ((Component)val8).transform.IsChildOf(owned))
					{
						continue;
					}
					Vector3 val9 = val5;
					Bounds bounds = val8.bounds;
					Vector3 val10 = val9 - bounds.center;
					if (val10.sqrMagnitude < 1E-06f)
					{
						val10 = _anchorFwd;
					}
					bounds = val8.bounds;
					val4 = bounds.extents;
					float magnitude = val4.magnitude;
					// v3.9.26: margin term halved with the OverlapSphere radius above (owner directive).
					if (!(val10.magnitude > magnitude + 0.11f + 0.1f))
					{
						Vector3 val11 = ((Component)val).transform.right * Vector3.Dot(val10, ((Component)val).transform.right);
						Vector3 val12 = Vector3.up * Vector3.Dot(val10, Vector3.up);
						if (val11.sqrMagnitude < val12.sqrMagnitude)
						{
							val11 *= 2f;
						}
						val4 = val11 + val12 * 0.35f;
						Vector3 val13 = val4.normalized;
						if (val13.sqrMagnitude < 1E-06f)
						{
							val13 = _anchorFwd;
						}
						val5 += (_commitDir = ((_commitDir.sqrMagnitude > 1E-06f && Vector3.Dot(val13, _commitDir) > 0.25f) ? _commitDir : val13)) * 0.32f;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					break;
				}
			}
			Self(on: true);
			if (!flag)
			{
				val4 = val5 - val7;
				if (val4.sqrMagnitude < 1E-08f)
				{
					_commitDir = Vector3.zero;
				}
			}
			_lastBlocked = flag;
			_lastAdjPos = val5;
			_lastHitName = ((flag && (Object)(object)val6.collider != (Object)null) ? ((Object)val6.collider).name : "-");
			if (flag && !_gateDiagDone)
			{
				_gateDiagDone = true;
				var gc = val6.collider;
				_log.LogInfo("[gate] blocked by " + ((Object)gc).name + " layer=" + gc.gameObject.layer + " parent=" + ((Object)gc.transform.parent).name + " dist=" + val6.distance + " null=" + (gc == null));
			}
			goto IL_04bc;
			IL_04bc:
			// v3.9.18: DE-GATE (owner directive + Ledger S8: front-avoidance is a bias on top,
			// never a gate on it). The old `if (_lastBlocked)` fired the SideHug sidestep
			// only when the 0.9 m park cast hit; at conversation range (1-3 m) the cast can't
			// reach the NPC, so the sidestep was discarded and the box parked head-on,
			// occluding the NPC (3.9.17 log: blocked=0 -> dist~0.9). Commit _lastAdjPos
			// unconditionally so the lateral side-park applies at ANY range.
			val3 = _lastAdjPos;
			bool lastBlocked = _lastBlocked;
			Transform owned2 = Owned;
			Vector3 val14 = Vector3.Lerp(owned2.position, val3, num);
			Quaternion val15 = Quaternion.LookRotation(_anchorFwd, Vector3.up);
			Quaternion val16 = Quaternion.LookRotation(((Component)val).transform.forward, Vector3.up);
			// v3.9.19: TRUE BILLBOARD (owner: "the front should always face the player ... the
			// more right it is the more the box needs to turn on the Y axis ... roll should not
			// be needed just yaw and pitch"). LookRotation(boxPos - camPos, up) = yaw+pitch
			// toward the camera with world-up (no roll); on-axis it reduces to the old
			// orientation. The old 85%-horizontal blend (PitchBlend 0.15) stays as the
			// degenerate-direction fallback.
			Vector3 toEye = val14 - ((Component)val).transform.position;
			Quaternion val17 = toEye.sqrMagnitude > 1E-04f
				? Quaternion.LookRotation(toEye, Vector3.up)
				: Quaternion.Slerp(val15, val16, PitchBlend);
			Quaternion val18 = Quaternion.Slerp(owned2.rotation, val17, num);
			owned2.SetPositionAndRotation(val14, val18);
			if (DebugOn && Ms() - _dbgMs > 1000)
			{
				_dbgMs = Ms();
				_log.LogInfo((object)$"[dialog] follow rect={((Object)owned2).name} carrier={_carrier} rectPos={owned2.position} camPos={((Component)val).transform.position} dist={Vector3.Distance(owned2.position, ((Component)val).transform.position):F2} cone={Vector3.Angle(_anchorFwd, val2):F1} blocked={(lastBlocked ? 1 : 0)} hit={_lastHitName}");
			}
			if (!_collected)
			{
				CollectMoves();
			}
			// v3.9.25 REVERT: per-frame triad calls LIVE exactly as 3.9.18 (regime anchor).
			// Placement is already committed above (SetPositionAndRotation); the NeutralizeInnerRot
			// throw here kills the weld and spares the placement - the recorded blessed dynamics.
			NeutralizeInnerRot(owned2);
			ApplyMoves(owned2, val);
		}
	}
	public class DialogFollowBinder : MonoBehaviour
	{
		private static long _binderDbgMs;

		private static float _tS;

		private static MemberInfo _f2;

		private static float _exitT;

		private static float _dossierT;

		private static long _hbT;

		private float _t;

		private long _tW;

		private long _dbgMs;

		private MemberInfo _rectF;

		internal static object MemberGet(MemberInfo m, object inst)
		{
			if (m is FieldInfo fieldInfo)
			{
				return fieldInfo.GetValue(inst);
			}
			if (m is PropertyInfo propertyInfo)
			{
				return propertyInfo.GetValue(inst);
			}
			return null;
		}

		private static void ExitLog(string msg)
		{
			if (DialogHeadFollow.DebugOn)
			{
				long num = DialogHeadFollow.Ms();
				if (!((float)num - _exitT < 5000f))
				{
					_exitT = num;
					DialogHeadFollow._log.LogInfo((object)("[dialog] poll exit: " + msg));
				}
			}
		}

		internal static void Poll()
		{
			try
			{
				PollStatic(attachNow: true);
			}
			catch (Exception e)
			{
				Plugin.DiagErr("Poll", e);
			}
		}

		internal static void PollMaintenance()
		{
			try
			{
				long num = DialogHeadFollow.Ms();
				if (!((float)num - _tS < 300f))
				{
					_tS = num;
					PollStatic(attachNow: false);
				}
			}
			catch (Exception e)
			{
				Plugin.DiagErr("PollMaintenance", e);
			}
		}

		private static void ScanInstances(Type ct)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					Scene sceneAt = SceneManager.GetSceneAt(i);
					foreach (GameObject item in (Il2CppArrayBase<GameObject>)(object)sceneAt.GetRootGameObjects())
					{
						foreach (MonoBehaviour componentsInChild in item.GetComponentsInChildren<MonoBehaviour>(true))
						{
							if ((Object)(object)componentsInChild != (Object)null && ct.IsInstanceOfType(componentsInChild) && !Plugin.ConvInstances.Contains((Component)(object)componentsInChild))
							{
								Plugin.ConvInstances.Add((Component)(object)componentsInChild);
							}
						}
					}
				}
			}
			catch (Exception e)
			{
				Plugin.DiagErr("ScanInstances", e);
			}
		}

		private static void PollStatic(bool attachNow)
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			Plugin.EnsureXrFlag();
			if (DialogHeadFollow.Ms() - _hbT > 2000)
			{
				_hbT = DialogHeadFollow.Ms();
				int num = 0;
				string text = "";
				foreach (Camera item in (Il2CppArrayBase<Camera>)(object)Camera.allCameras)
				{
					num++;
					if ((Object)(object)item != (Object)null && text.Length < 220)
					{
						text += $"[{((Object)item).name} stereo={DialogHeadFollow.SafeStereo(item)} type={item.cameraType} active={((Behaviour)item).isActiveAndEnabled}] ";
					}
				}
				if (DialogHeadFollow.DebugLog)
				{
					DialogHeadFollow._log.LogInfo((object)$"[dialog] poll hb xr={Plugin.IsXrActive()} cams={num} insts={Plugin.ConvInstances.Count} :: {text}");
				}
			}
			if (!Plugin.IsXrActive())
			{
				ExitLog("IsXrActive=false (no stereo camera)");
				return;
			}
			Type type = AccessTools.TypeByName("ConversationUIRectXController");
			if (type == null)
			{
				ExitLog("convType null");
				return;
			}
			ScanInstances(type);
			if (_f2 == null)
			{
				_f2 = (MemberInfo)(type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? ((object)AccessTools.Field(type, "conversationRect")) ?? ((object)(type.GetProperty("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Property(type, "conversationRect"))));
			}
			if (_f2 == null)
			{
				ExitLog("conversationRect field/prop null");
				return;
			}
			bool flag = false;
			foreach (Component convInstance in Plugin.ConvInstances)
			{
				if ((Object)(object)convInstance == (Object)null)
				{
					continue;
				}
				RectTransform val = null;
				try
				{
					object obj = MemberGet(_f2, convInstance);
					val = (RectTransform)((obj is RectTransform) ? obj : null);
				}
				catch
				{
					continue;
				}
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				flag = true;
				if (DialogHeadFollow.DebugOn && (float)DialogHeadFollow.Ms() - _dossierT > 1000f)
				{
					_dossierT = DialogHeadFollow.Ms();
					Canvas componentInParent = ((Component)val).GetComponentInParent<Canvas>();
					object obj3 = Plugin.ResolveFieldOrProp(((object)convInstance).GetType(), convInstance, "rootCanvas");
					Canvas val2 = (Canvas)((obj3 is Canvas) ? obj3 : null);
					DialogHeadFollow._log.LogInfo((object)string.Format("[dialog] dossier rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6} inst={7}", ((Object)val).name, ((Object)(object)((Transform)val).parent != (Object)null) ? ((Object)((Transform)val).parent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((Object)componentInParent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((Transform)val).position, ((Transform)val).childCount, ((Object)(object)val2 != (Object)null) ? ((object)val2.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((object)convInstance).GetType().Name));
				}
				if ((Object)(object)((Component)val).GetComponent<DialogHeadFollow>() == (Object)null)
				{
					DialogHeadFollow dialogHeadFollow = Plugin.AttachDialogFollower(val);
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.ConvController = convInstance;
					}
					DialogHeadFollow._log.LogInfo((object)("[dialog] poll attached follower to conversationRect " + ((Object)val).name + " ctrl=" + ((Object)convInstance).name));
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.InitializeAndSnap();
					}
				}
				else if (attachNow)
				{
					DialogHeadFollow component = ((Component)val).GetComponent<DialogHeadFollow>();
					if ((Object)(object)component != (Object)null && !component._snapped)
					{
						component.InitializeAndSnap();
					}
				}
			}
			if (!flag && DialogHeadFollow.DebugOn && (float)DialogHeadFollow.Ms() - _exitT > 5000f)
			{
				ExitLog("no rect on " + Plugin.ConvInstances.Count + " instance(s) yet");
			}
		}

		private void Start()
		{
			DialogHeadFollow._log.LogInfo((object)"[dialog] binder alive");
		}

		private void Update()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			long num = DialogHeadFollow.Ms();
			if (num - _tW < 300)
			{
				return;
			}
			_tW = num;
			Type type = AccessTools.TypeByName("ConversationUIRectXController");
			Plugin.TryPatchConvHooks();
			bool debugOn = DialogHeadFollow.DebugOn;
			long num2 = DialogHeadFollow.Ms();
			bool flag = debugOn && num2 - _binderDbgMs > 1000;
			if (flag)
			{
				_binderDbgMs = num2;
			}
			if (type == null)
			{
				if (flag)
				{
					DialogHeadFollow._log.LogInfo((object)"[dialog] binder tick: ct=null");
				}
				return;
			}
			if (_rectF == null)
			{
				_rectF = (MemberInfo)(type.GetField("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? ((object)AccessTools.Field(type, "conversationRect")) ?? ((object)(type.GetProperty("conversationRect", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? AccessTools.Property(type, "conversationRect"))));
			}
			int count = Plugin.ConvInstances.Count;
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene sceneAt = SceneManager.GetSceneAt(i);
				foreach (GameObject item in (Il2CppArrayBase<GameObject>)(object)sceneAt.GetRootGameObjects())
				{
					foreach (MonoBehaviour componentsInChild in item.GetComponentsInChildren<MonoBehaviour>(true))
					{
						if ((Object)(object)componentsInChild != (Object)null && type.IsInstanceOfType(componentsInChild) && !Plugin.ConvInstances.Contains((Component)(object)componentsInChild))
						{
							Plugin.ConvInstances.Add((Component)(object)componentsInChild);
						}
					}
				}
			}
			if (flag)
			{
				DialogHeadFollow._log.LogInfo((object)$"[dialog] binder tick: ct=ok inst={Plugin.ConvInstances.Count} (+{Plugin.ConvInstances.Count - count}) rectF={_rectF != null}");
			}
			foreach (Component convInstance in Plugin.ConvInstances)
			{
				if ((Object)(object)convInstance == (Object)null)
				{
					continue;
				}
				RectTransform val = (_rectF != null) ? (((FieldInfo)_rectF).GetValue(convInstance) as RectTransform) : null;
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				if (debugOn)
				{
					Canvas componentInParent = ((Component)val).GetComponentInParent<Canvas>();
					object obj = Plugin.ResolveFieldOrProp(((object)convInstance).GetType(), convInstance, "rootCanvas");
					Canvas val2 = (Canvas)((obj is Canvas) ? obj : null);
					DialogHeadFollow._log.LogInfo((object)string.Format("[dialog] rect={0} parent={1} canvas={2} renderMode={3} worldPos={4} children={5} rootCanvasField={6}", ((Object)val).name, ((Object)(object)((Transform)val).parent != (Object)null) ? ((Object)((Transform)val).parent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((Object)componentInParent).name : "NULL", ((Object)(object)componentInParent != (Object)null) ? ((object)componentInParent.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL", ((Transform)val).position, ((Transform)val).childCount, ((Object)(object)val2 != (Object)null) ? ((object)val2.renderMode/*cast due to .constrained prefix*/).ToString() : "NULL"));
				}
				if ((Object)(object)((Component)val).GetComponent<DialogHeadFollow>() == (Object)null)
				{
					DialogHeadFollow dialogHeadFollow = Plugin.AttachDialogFollower(val);
					if ((Object)(object)dialogHeadFollow != (Object)null)
					{
						dialogHeadFollow.ConvController = convInstance;
					}
					DialogHeadFollow._log.LogInfo((object)("[dialog] binder attached follower to conversationRect " + ((Object)val).name));
				}
			}
		}
	}
}
