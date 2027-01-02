using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using Il2CppInterop.Runtime.Injection;
using UnityEngine.UI;
using TMPro;
using BepInEx.Configuration;

namespace LunarI18n
{
    // v2: before-render translation that survives the game's incremental text building.
    //
    // The game builds some texts incrementally: a horizontal typewriter sets growing
    // prefixes ("池", "池袋", "池袋セ", …), and vertical text appends one <rotate=90>X</rotate>
    // fragment per frame ONTO whatever the component currently holds (which, after our
    // first-frame translation, is already EN). v1 only matched whole strings, so every
    // incremental frame leaked JP and stayed vertical.
    //
    // v2 keeps per-instance state (last original JP + last value we set) and:
    //  - append frames: candidate = lastJp + appendedChars; exact hit -> full EN;
    //    prefix-of-key -> proportional EN prefix; over-append garbage -> keep last EN.
    //  - fresh frames: exact hit -> EN; prefix-of-key -> proportional EN prefix;
    //    unknown -> log MISS.
    // Any frame whose raw held <rotate=…> tags and whose output has none is flattened:
    // rect unrotated + widened, so vertical JP layout becomes normal horizontal EN.
    [BepInPlugin("lunar.i18n", "Lunar I18n", "3.9.23")]
    public class Plugin : BepInEx.Unity.IL2CPP.BasePlugin
    {
        internal static ManualLogSource Log;
        internal static readonly Dictionary<string, string> Map = new Dictionary<string, string>();
        internal static int hits, misses;

        private const string PairPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt";
        private const string CorpusPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\runtime_corpus.txt";
        private const string MissPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\untranslated.txt";
        private const string AuditPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\render_audit.txt";

        // per-instance state, keyed by GameObject instance id
        private static readonly Dictionary<int, string> LastJp = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> LastSet = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> LastKey = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> PendingExact = new Dictionary<int, string>();
        private static string ExpectedJp;   // full JP of the line the AC just entered (call-time identity)
        private static string ExpectedJpLove;
        private static string ExpectedKey;
        // longest catalog key that is a prefix of an UNMAPPED identity with a
        // <=3-char decorative tail (e.g. フッ / …N): enables proportional render
        private static string IdentityTailKey;
        private static readonly HashSet<int> Widened = new HashSet<int>();
        private static readonly object CorpLock = new object();
        private static int diagCount;

        public override void Load()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("LunarI18n");
            LoadPairs();
            // IL2CPP class injection: AddComponent<T> on custom MonoBehaviours
            // throws TypeInitializationException (MethodInfoStoreGeneric_AddComponent…)
            // unless the managed types are registered with the class injector first.
            try
            {
                ClassInjector.RegisterTypeInIl2Cpp<DialogHeadFollow>();
                ClassInjector.RegisterTypeInIl2Cpp<DialogFollowBinder>();
                Log.LogInfo("[dialog] custom components registered with IL2CPP");
            }
            catch (Exception e) { Log.LogWarning("[dialog] ClassInjector registration: " + e.Message); }

            var h = new Harmony("lunar.i18n");
            h.Patch(AccessTools.Method(typeof(Text), "set_text"),
                prefix: new HarmonyMethod(typeof(Plugin), nameof(TranslateText)),
                postfix: null);
            h.Patch(AccessTools.Method(typeof(TMP_Text), "set_text"),
                prefix: new HarmonyMethod(typeof(Plugin), nameof(TranslateText)),
                postfix: null);
            // baked-label sweep carrier: serialized m_text (scene-select headers etc.)
            // never trips set_text; EncrypterCore.Update ticks every frame, so ride it
            // with a throttled ScanTexts (~5 s) + a scene-load sweep.
            try
            {
                var ecT = AccessTools.TypeByName("IKA9nt.Encrypter.EncrypterCore");
                var ecUpd = ecT != null ? ecT.GetMethod("Update",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                    | System.Reflection.BindingFlags.Instance) : null;
                if (ecUpd != null) h.Patch(ecUpd, postfix: new HarmonyMethod(typeof(Plugin), nameof(SweepTickPost)));
                // NOTE: SceneManager.sceneLoaded is an interop UnityAction<> FIELD here;
                // method-group/lambda += fails to compile — the 5 s Update rider covers
                // the first-display gap instead.
            }
            catch (System.Exception e) { Log.LogWarning("[i18n] sweep carrier patch err: " + e.Message); }
            // v3.9.23: dialog-follow carrier on the game's AnimatorManager physics tick (50 Hz).
            // The 3.9.22 log proved the box seats correctly (dist 0.90) on every sync-hook fire,
            // but those hooks fire only on dialog/character events - NOT while the owner moves
            // their head - so the box lags (dist 1.46-1.67) during movement and snaps back when
            // sync resumes ("parked, does not follow"). Coroutine + Camera.onPreRender carriers
            // are compile-dead on this Il2CppInterop surface, the injected follower's lifecycle
            // never fires, and EncrypterCore.Update does not tick during dialog. AnimatorManager
            // hosts the game's own animation coroutines (WaitLoopHeadAndCrossFade), proving its
            // GameObject is active+ticking whenever characters/popups animate - i.e. during
            // dialog - and FixedUpdate is independent of dialog-event frequency, so it fires
            // while the head moves. Same il2cpp patch pattern as the EncrypterCore rider above;
            // null-type / null-method are logged, and AnimTickPost logs a FIRST FIRE marker, so
            // the next session's log is a definitive verdict on whether this carrier lives.
            try
            {
                var amT = AccessTools.TypeByName("AnimatorManager");
                var amFix = amT != null ? amT.GetMethod("FixedUpdate",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) : null;
                if (amFix != null) h.Patch(amFix, postfix: new HarmonyMethod(typeof(Plugin), nameof(AnimTickPost)));
                else Log.LogWarning("[dialog] anim carrier: AnimatorManager.FixedUpdate NOT FOUND (type resolved=" + (amT != null) + ")");
            }
            catch (System.Exception e) { Log.LogWarning("[dialog] anim carrier patch err: " + e.Message); }

            // VR dialog lazy head-follow (see DialogHeadFollow.cs / VR_DIALOG_PATCH.md)
            DialogHeadFollow.Distance = Bind("dialog", "dialogDistance", 0.9f, "metres in front of camera").Value;
            DialogHeadFollow.HeightBias = Bind("dialog", "dialogHeightBias", 0.05f, "lift above eye line").Value;
            DialogHeadFollow.FollowK = Bind("dialog", "dialogFollowK", 6f, "exponential damping rate").Value;
            DialogHeadFollow.ConeDeg = Bind("dialog", "dialogConeDeg", 35f, "lazy-follow cone half-angle").Value;
            DialogHeadFollow.PitchBlend = Bind("dialog", "dialogPitchBlend", 0.15f, "0=yaw-only billboard").Value;
            DialogHeadFollow.TightShift = Bind("dialog", "dialogTightShift", 0.22f, "tight side-hug offset: box right next to the NPC").Value;
            DialogHeadFollow.FrontConeDeg = Bind("dialog", "dialogFrontConeDeg", 60f, "front/reverse facing cone that gets the lateral margin").Value;
            DialogHeadFollow.OccEnabled = Config.Bind("dialog", "dialogOcc", true, "headset-to-body occlusion acceptance for the side-hug (analytic ray-vs-rect)").Value;
            DialogHeadFollow.DebugOn = Config.Bind("dialog", "dialogDebug", true,
                "verbose VR follow logging: attach events + 1Hz rect/cam/cone state").Value;
            ForceFollow = Config.Bind("dialog", "dialogForceFollow", false,
                "desktop test: attach head-follow without the XR gate (follows Camera.main)").Value;
            ForceWorldSpace = Config.Bind("dialog", "dialogWorldSpaceForce", false,
                "desktop test: flip the conversation canvas to WorldSpace (mimics VR 6DOF); DISABLE for real gameplay").Value;
            DebugFreeCam = Config.Bind("dialog", "debugFreeCam", false,
                "desktop test: wire the game's FreeCamera onto Main Camera (Look/Move/Zoom actions)").Value;
            try
            {
                // expert review #2: make dev-time corpus collection opt-outable
                _corpusOn = Config.Bind("logging", "corpusLogging", false,
                    "buffered write of unique JP setter frames to work/runtime_corpus.txt (dev only)").Value;
                _debugOn = Config.Bind("debug", "telemetry", false,
                    "master switch for render_audit MISMATCH/STALL, miss files, [jp] tap and [identity] capture logs").Value;
            }
            catch { }
            // never lose buffered corpus lines on shutdown (BasePlugin has no OnDestroy)
            try { System.AppDomain.CurrentDomain.ProcessExit += (s, e) => FlushCorpus(); } catch { }
            var convType = AccessTools.TypeByName("ConversationUIRectXController");
            if (convType != null)
            {
                var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                          | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
                var syncXR = convType.GetMethod("SyncToCharacterWorldXR", flags);
                if (syncXR != null)
                    h.Patch(syncXR, prefix: new HarmonyMethod(typeof(Plugin), nameof(DialogXrPrefix)), postfix: null);
                var syncScreen = convType.GetMethod("SyncToCharacterScreenX", flags);
                if (syncScreen != null)
                    h.Patch(syncScreen, prefix: new HarmonyMethod(typeof(Plugin), nameof(DialogXrPrefix)), postfix: null);
                // register every controller instance at Start so the binder can find
                // the rect without FindObjectOfType (IL2CPP Type interop friction)
                var startM = convType.GetMethod("Start", flags);
                if (startM != null)
                    h.Patch(startM, postfix: new HarmonyMethod(typeof(Plugin), nameof(ConvStartPost)));
            }
            // call-time line identity: ScenarioController.OnEventEnter(node) fires the moment
            // a conversation node activates, before the typewriter trims the string
            // VR scene-select debug tap: log hover/click events + pad presence.
            // Each optional patch site is individually guarded: one Harmony param-name
            // mismatch must never abort Load() — the OnEventEnter identity patch below
            // would be skipped and every line would lose call-time identity.
            try
            {
                var seType = AccessTools.TypeByName("SettingsElement");
                if (seType != null)
                {
                    var dflags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                               | System.Reflection.BindingFlags.Instance;
                    var onCl = seType.GetMethod("OnPointerClick", dflags);
                    if (onCl != null) h.Patch(onCl, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrClickLog)), postfix: null);
                    var onEn = seType.GetMethod("OnPointerEnter", dflags);
                    if (onEn != null) h.Patch(onEn, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrEnterLog)), postfix: null);
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] settings tap err " + e.Message); }
            try
            {
                var aclType = AccessTools.TypeByName("AudioClipList");
                if (aclType != null)
                {
                    var advM = aclType.GetMethod("AdvanceIndex", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (advM != null) h.Patch(advM, prefix: new HarmonyMethod(typeof(Plugin), nameof(VoiceAdvanceLog)), postfix: null);
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] voice tap err " + e.Message); }
            try
            {
                var btnClick = typeof(UnityEngine.UI.Button).GetMethod("OnPointerClick", dflags2());
                if (btnClick != null) h.Patch(btnClick, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrClickLog)), postfix: null);
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] button tap err " + e.Message); }

            // blanket tap: every pointer-click/enter handler in the game logs for VR debug
            try
            {
                var ipc = AccessTools.TypeByName("UnityEngine.EventSystems.IPointerClickHandler");
                var ipe = AccessTools.TypeByName("UnityEngine.EventSystems.IPointerEnterHandler");
                if (ipc != null && ipe != null)
                {
                    foreach (var ty in AccessTools.GetTypesFromAssembly(typeof(UnityEngine.MonoBehaviour).Assembly))
                    {
                        if (ty == null || !ty.IsClass || ty.IsAbstract) continue;
                        if (!ipc.IsAssignableFrom(ty)) continue;
                        var mc = ty.GetMethod("OnPointerClick", dflags2());
                        if (mc != null) h.Patch(mc, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrClickLog)), postfix: null);
                        if (ipe.IsAssignableFrom(ty))
                        {
                            var me = ty.GetMethod("OnPointerEnter", dflags2());
                            if (me != null) h.Patch(me, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrEnterLog)), postfix: null);
                        }
                    }
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] blanket tap err " + e.Message); }

            _harmony = h;
            TryPatchIdentity();
            TryPatchXrGate();
            // Il2CppInterop type wrappers can lag plugin Load by seconds; retries are
            // EVENT-DRIVEN (Load, every 10th set_text call, every ScanTexts pass) —
            // runner installs the identity hook the instant the type resolves so even
            // the FIRST dialog line gets call-time identity (ScanTexts cadence was too slow).
            Log.LogInfo($"LunarI18n v3.0 loaded: {Map.Count} pairs, identity-hook-patched={_identityHookPatched}");
            // head-follow binder: attaches the follower straight onto conversationRect
            // regardless of which vanilla path performs the one-shot placement
            var binderGo = new GameObject("DialogFollowBinder");
            UnityEngine.Object.DontDestroyOnLoad(binderGo);
            binderGo.AddComponent<DialogFollowBinder>();
        }

        // Il2CppInterop generates game-type wrappers lazily: at plugin Load() time
        // TypeByName("ScenarioController") can return null even though the type exists
        // (global-metadata.dat has it). Install the identity patch best-effort here and
        // RETRY from ScanTexts until it succeeds; log one detailed failure reason.
        private static Harmony _harmony;
        private static bool _identityFailureLogged = false;
        internal static void TryPatchIdentity()
        {
            if (_identityHookPatched || _harmony == null) return;
            try
            {
                var scenType = AccessTools.TypeByName("ScenarioController");
                if (scenType == null)
                {
                    if (!_identityFailureLogged) { _identityFailureLogged = true; Log.LogWarning("[identity] ScenarioController type not resolvable yet — retrying"); }
                    return;
                }
                var sflags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                           | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
                var onEnter = scenType.GetMethod("OnEventEnter", sflags);
                if (onEnter == null)
                {
                    // name-scan fallback (inheritance/visibility quirks) + diagnostics
                    foreach (var m in scenType.GetMethods(sflags))
                        if (m.Name == "OnEventEnter") { onEnter = m; break; }
                }
                if (onEnter == null)
                {
                    if (!_identityFailureLogged)
                    {
                        _identityFailureLogged = true;
                        var names = new System.Text.StringBuilder();
                        foreach (var m in scenType.GetMethods(sflags)) names.Append(m.Name).Append(' ');
                        Log.LogWarning("[identity] OnEventEnter missing on " + scenType.FullName + "; methods: " + names);
                    }
                    return;
                }
                _harmony.Patch(onEnter, prefix: new HarmonyMethod(typeof(Plugin), nameof(EventEnterPrefix)), postfix: null);
                _identityHookPatched = true;
                Log.LogInfo("[identity] OnEventEnter patched (deferred install ok) on "
                    + onEnter.DeclaringType.FullName + "::" + onEnter.Name);
            }
            catch (System.Exception e) { Log.LogWarning("[identity] patch retry err " + e.Message); }
        }

        private static DateTime _pairsLoaded;
        private static void RefreshPairsIfChanged()
        {
            try
            {
                var mt = File.GetLastWriteTime(PairPath);
                if (_pairsLoaded == default) _pairsLoaded = mt; // first call: snapshot, never reload
                if (mt == _pairsLoaded) return;
                _pairsLoaded = mt;
                lock (Map) Map.Clear();
                LoadPairs();
                Log.LogInfo("[i18n] pairs reloaded: " + Map.Count + " entries");
            }
            catch (System.Exception e) { Log.LogWarning("[i18n] pairs reload err " + e.Message); }
        }

        private static void LoadPairs()
        {
            if (!File.Exists(PairPath)) { Log.LogWarning("pairs missing: " + PairPath); return; }
            foreach (var line in File.ReadAllLines(PairPath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('\t');
                if (parts.Length < 2) continue;
                // strip literal \r escapes AND real \r so \r\n runtime strings match
                // the collapsed \n keys (ch2-extra notes carry CRLF)
                var jp = parts[0].Replace("\\r", "").Replace("\\n", "\n").Replace("\r", "");
                var en = parts[1].Replace("\\r", "").Replace("\\n", "\n").Replace("\r", "");
                // mixed line-ending notes: register the collapsed variant too
                var jpN = jp.Replace("\r\n", "\n");
                if (jpN != jp && !Map.ContainsKey(jpN)) Map[jpN] = en;
                en = System.Text.RegularExpressions.Regex.Replace(en, @"\t[UDSE](?=\n|$)", "");
                if (!Map.ContainsKey(jp)) Map[jp] = en;
                // engine multi-line TMP strings carry \r\n; register that variant too
                if (jp.Contains("\n") && !Map.ContainsKey(jp.Replace("\n", "\r\n")))
                    Map[jp.Replace("\n", "\r\n")] = en;
                // collapsed runtime form: some UI passes notes with newlines folded to spaces
                var jpSp = System.Text.RegularExpressions.Regex.Replace(jp, @"\s+", " ");
                if (jpSp != jp && !Map.ContainsKey(jpSp)) Map[jpSp] = en;
                // alias without leading ellipsis so prefix matching can't steal
                // What-line frames onto the WhatLove key
                if (jp.StartsWith("…") || jp.StartsWith("…"))
                {
                    var alias = jp.TrimStart('…', '…');
                    if (alias.Length > 1 && !Map.ContainsKey(alias)) Map[alias] = en;
                    if (alias.Contains("\n") && !Map.ContainsKey(alias.Replace("\n", "\r\n")))
                        Map[alias.Replace("\n", "\r\n")] = en;
                }
            }
        }

        private static bool IsNumericText(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s)
                if (!((c >= '0' && c <= '9') || c == '.' || c == '%' || c == '/' || c == ' ' || c == '-'))
                    return false;
            return true;
        }

        // Raw key-name glyphs for settings UI hints: O / P / ESC / R1 / LB …
        // Short pure-ASCII tokens with at least one letter. JP keys are never ASCII,
        // and EN typewriter slices reproduce identically via passthrough, so this is
        // safe for both directions.
        private static bool IsKeyGlyph(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length > 4) return false;
            bool alpha = false;
            foreach (char c in s)
            {
                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) alpha = true;
                else if (!((c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '+')) return false;
            }
            return alpha;
        }

        private static int InstId(object inst)
        {
            try { return ((UnityEngine.Object)inst).GetInstanceID(); } catch { return 0; }
        }

        private static string _expectedWhat = "";
        private static void TranslateText(ref string __0, object __instance)
        {
            if (string.IsNullOrEmpty(__0)) return;
            lock (CorpLock)
            {
                DumpCorpus(__0);
            }

            bool hadRotate = __0.IndexOf("<rotate=") >= 0 || __0.IndexOf("<voffset") >= 0;
            string stripped = StripTags(__0);
            // numeric/load-counter passthrough: "40"/"0" must never prefix-match a JP key
            // (e.g. 0デバッグ表示の色 -> "Debug") and leak a stray EN word onto the screen.
            if (IsNumericText(stripped)) { __0 = stripped; return; }
            // key-glyph passthrough: settings-UI button hints (O / P / ESC / RT …) are
            // raw key names — never JP keys — so they must pass through verbatim instead
            // of fragment-matching into longer lines (the STOPS/VERTICAL nonsense).
            if (IsKeyGlyph(stripped)) { __0 = stripped; return; }
            // TMP native typewriter only sends the first frame to set_text; resolve
            // 1-2 char candidates against the live node's full Conv.What/WhatLove string
            int id = InstId(__instance);
            string lastSet, lastJp, lastKey;
            LastSet.TryGetValue(id, out lastSet);
            LastJp.TryGetValue(id, out lastJp);
            LastKey.TryGetValue(id, out lastKey);

            string result = lastSet ?? stripped;
            string frameKeyCand = null;
            try
            {
            if (lastSet != null && lastJp != null)
            {
                string lastStripped = StripTags(lastSet);
                if (stripped.Length >= lastStripped.Length && stripped.StartsWith(lastStripped))
                {
                    // incremental frame: game appended chars onto what we set last
                    string appended = stripped.Substring(lastStripped.Length);
                    // IDENTITY PIN: once this instance's key was chosen from the call-time
                    // node identity, a garbled candidate (node-boundary reset with lastJp=""
                    // + append-onto-old-EN produces a 1-char decoy like "す"->すき->"Like")
                    // must never re-pick another key mid-line. The appended chars still
                    // advance the reveal on the pinned key — fragments drive reveal, not identity.
                    if (lastKey != null && ExpectedKey != null && lastKey == ExpectedKey)
                    {
                        // MID-LINE LOVE FLIP: the pin was chosen at node entry, when
                        // AnimatorManager.Love was still false (it flips when the love
                        // motion starts). The appended chars are the true new-line JP
                        // prefix; once they prove the love variant (>=3 chars, love
                        // prefix, base excluded) unpin and re-identity to the love line.
                        string appC = appended.Replace("\r", "");
                        string rawJp = ((lastJp ?? "") + appended).Replace("\r", "");
                        bool flipOk = ExpectedJpLove != null && appC.Length >= 3
                            && ExpectedJpLove.StartsWith(appC)
                            && !(ExpectedJp != null && ExpectedJp.StartsWith(appC));
                        // node-boundary hardening (§D4): even when the fresh appended
                        // tail is too short, the accumulated raw JP outgrowing the base
                        // line and prefixing the love half is provable love evidence.
                        if (!flipOk && ExpectedJpLove != null && rawJp.Length >= 3
                            && ExpectedJp.Length > 0 && rawJp.Length > ExpectedJp.Length
                            && ExpectedJpLove.StartsWith(rawJp)
                            && !(ExpectedJp != null && ExpectedJp.StartsWith(rawJp)))
                            flipOk = true;
                        if (appC.Length >= 3)
                        {
                            string fmsg = "[flip] appC=" + appC + " loveP=" + (ExpectedJpLove != null && ExpectedJpLove.StartsWith(appC))
                                + " baseP=" + (ExpectedJp != null && ExpectedJp.StartsWith(appC)) + " -> " + flipOk;
                            if (fmsg != _lastFlipDiag) { _lastFlipDiag = fmsg; Log.LogInfo(fmsg); }
                        }
                        string loveKey = flipOk
                            ? (Map.ContainsKey(ExpectedJpLove) ? ExpectedJpLove : IdentityTailKey)
                            : null;
                        if (loveKey != null)
                        {
                            lastKey = ExpectedKey = loveKey;
                            lastJp = appC;
                            string lp = ProportionalFromKey(loveKey, appC);
                            // §D2: bypass Monotonic — prev is the stalled base EN, so
                            // clamping/word-align would freeze or truncate; the love
                            // reveal restarts from its own line instead.
                            result = lp ?? lastSet;
                            hits++;
                        }
                        else
                        {
                        string pinnedJp = lastJp + appended;
                        // divergence audit §D: the cap must follow the PINNED key's own
                        // full JP line — clamping love-reveals at the base line length
                        // truncated love EN proportionally (base never hits this).
                        int cap = ExpectedJp != null ? ExpectedJp.Length : 0;
                        if (lastKey != null && lastKey.Length > cap) cap = lastKey.Length;
                        if (pinnedJp.Length > cap) pinnedJp = pinnedJp.Substring(0, cap);
                        string ppin = ProportionalFromKey(ExpectedKey, pinnedJp);
                        result = ppin != null ? Monotonic(StripTags(lastSet), ppin) : lastSet;
                        lastJp = pinnedJp;
                        hits++;
                        }
                    }
                    else
                    {
                    string candidate = (lastJp + appended).Replace("\r", "");
                    // line-switch contamination: the typewriter appends onto the EN we
                    // returned, so on a new line the frame is EN_old + new-JP-chars.
                    // When the naive candidate matches no known key/expected line, the
                    // appended tail is the true new-line prefix — adopt it.
                    if (!Map.ContainsKey(candidate) && BestPrefixKey(candidate) == null
                        && !(ExpectedJp != null && ExpectedJp.StartsWith(candidate))
                        && !(ExpectedJpLove != null && ExpectedJpLove.StartsWith(candidate))
                        && appended.Length > 0
                        && (Map.ContainsKey(appended) || BestPrefixKey(appended) != null
                            || (ExpectedJp != null && ExpectedJp.StartsWith(appended))))
                    {
                        candidate = appended;
                    }
                    frameKeyCand = candidate;
                    // typing path: a longer key that the candidate still prefixes must win,
                    // so fragment keys (splash-style) can't exact-match mid-render and swap phrasing
                    // call-time identity: if the AC node we just entered still prefixes the
                    // candidate, render that key's EN from frame 0 (correct variant, no guess)
                    string primary = ExpectedJp != null && ExpectedJp.StartsWith(candidate) ? ExpectedJp
                                   : (ExpectedJpLove != null && ExpectedJpLove.StartsWith(candidate) ? ExpectedJpLove : null);
                    if (primary != null)
                    {
                        if (!Map.ContainsKey(primary))
                        {
                            // Expert rule #1: the positively identified FULL line has no
                            // catalog entry. Even a mapped intermediate key must not steal
                            // the compatible fragment — stay Japanese while compatible,
                            // unless the identity is a mapped core + small tail.
                            string tpref = IdentityTailKey != null
                                ? ProportionalFromKey(IdentityTailKey, candidate) : null;
                            result = tpref ?? candidate;
                            lastJp = candidate;
                            hits++;
                        }
                        else
                        {
                        // divergence audit: when the candidate provably matches the LOVE
                        // half, the love key wins over the call-time base ExpectedKey.
                        string ek = (primary != null && primary == ExpectedJpLove)
                            ? primary
                            : (ExpectedKey ?? primary);
                        // re-key: the pinned key changed (usually the previous frame-0 guess
                        // was a decoy prefix key like 本指名待ってます♪ stealing 本日は…). Take the
                        // new key's EN directly instead of Monotonic-locking onto the wrong
                        // old phrasing, which diverges at char 0 and freezes forever.
                        bool rekey = lastKey != null && ek != null && lastKey != ek;
                        lastKey = ek;
                        LastKey[id] = ek;
                        string pref = ProportionalFromKey(ek, candidate);
                        if (pref == null)
                        {
                            // Expert rule #1: ek resolved to an UNMAPPED key (the positively
                            // identified full line has no catalog entry) — keep the compatible
                            // fragment Japanese; never fall through to unrelated shorter keys.
                            result = candidate;
                        }
                        else
                            result = rekey ? pref : Monotonic(StripTags(lastSet), pref);
                        lastJp = candidate;
                        hits++;
                        }
                    }
                    else
                    {
                    string longer = BestPrefixKey(candidate);
                    // completion hysteresis: an exact hit only settles when the same
                    // string is held across frames (typewriter done), so mid-render
                    // fragment/variant keys can't swap phrasing
                    bool exactHere = Map.ContainsKey(candidate);
                    string settled = null;
                    string pend;
                    if (exactHere)
                    {
                        if (PendingExact.TryGetValue(id, out pend) && pend == candidate)
                            settled = TranslateOne(candidate);
                        else
                            PendingExact[id] = candidate;
                    }
                    else PendingExact.Remove(id);

                    if (settled != null) { result = settled; lastJp = candidate; hits++; lastKey = candidate; }
                    else if (longer != null)
                    {
                        // re-key correction (same class as primary/pinned): a decoy prefix
                        // key losing to the true completion must not freeze the old phrasing
                        bool rekey2 = lastKey != null && longer != lastKey;
                        lastKey = longer;
                        LastKey[id] = longer;
                        string lpref = ProportionalFromKey(longer, candidate);
                        result = rekey2 ? lpref : Monotonic(StripTags(lastSet), lpref);
                        lastJp = candidate;
                        hits++;
                    }
                    else if (exactHere) { result = TranslateOne(candidate); lastJp = candidate; hits++; lastKey = candidate; }
                    else
                    {
                        // pinned key: never re-guess mid-line; only re-pick when the candidate
                        // diverges from the pinned key (new/edited line)
                        bool pinnedOk = lastKey != null
                            && candidate.Length <= lastKey.Length
                            && lastKey.StartsWith(candidate);
                        string prevKey = lastKey;
                        if (!pinnedOk)
                        {
                            lastKey = BestPrefixKey(candidate);
                            if (lastKey != null) LastKey[id] = lastKey;
                        }
                        if (lastKey != null)
                        {
                            // re-pin correction: swapping the pinned key must not freeze on the
                            // old key's phrasing (diverges at char 0 under Monotonic)
                            bool repin = prevKey != null && lastKey != prevKey;
                            string ppref = ProportionalFromKey(lastKey, candidate);
                            result = repin ? ppref : Monotonic(StripTags(lastSet), ppref);
                            lastJp = candidate; hits++;
                        }
                        else { result = lastSet; } // over-append garbage: keep last EN, drop JP chars
                    }
                    }
                    }
                }
                else
                {
                    result = FreshTranslate(stripped, ref lastJp, ref hadRotate, ref lastKey);
                }
            }
            else
            {
                result = FreshTranslate(stripped, ref lastJp, ref hadRotate, ref lastKey);
            }
            }
            catch { /* never let a translation edge case kill the setter */ }

            result = StripStrayCJK(result);
            // empty-result edge: a re-set identical frame slices proportional to "",
            // which the engine can read as "line finished/skipped" and reset voice
            if (string.IsNullOrEmpty(result)) result = lastSet ?? stripped;
            __0 = result;
            if (!_identityHookPatched && ++patchTryCounter % 10 == 0) TryPatchIdentity();
            // dialog hooks use the SAME lazy-retry cadence as the identity patch
            if (!_convHooksPatched && ++_convTryCounter % 10 == 0) TryPatchConvHooks();
            // XR gate: flip GameDataStore.ExtraPatch_XR (bundle may be absent / late)
            if (!_xrGateDone) EnsureXrFlag();
            // carrier-independent VR follow: the setter tick is proven to run per frame
            try { DialogFollowBinder.Poll(); } catch (Exception e) { DiagErr("Poll", e); }
            try { DialogFollowBinder.PollMaintenance(); } catch (Exception e) { DiagErr("PollM", e); }
            try { DialogHeadFollow.Pump(0.016f, "setter"); } catch (Exception e) { DiagErr("Pump", e); }
            if (++scanCounter % 120 == 0) ScanTexts();
            if (++padCounter % 240 == 0) EnsureVrPads();
            if (++convCounter >= 600) { convCounter = 0; LogConvState(); }
            AuditRender(id, stripped, frameKeyCand, lastSet, result);
            LastSet[id] = result;
            LastJp[id] = lastJp;
            if (lastKey != null) LastKey[id] = lastKey; else LastKey.Remove(id);
            if (hadRotate && result.IndexOf("<rotate=") < 0) UnrotateAndWiden(__instance);
            Diag(__instance, __0);
        }

        // render audit: machine-readable telemetry for offline refinement (work\render_audit.txt)
        // MISMATCH = full JP string presented but rendered EN != map EN (wrong/frozen/truncated).
        // STALL = JP kept growing for 10 consecutive frames while the render held (the
        // classic Monotonic/prefix-lock signature). Parse this file after a test run.
        private static readonly Dictionary<int, int> StallCount = new Dictionary<int, int>();
        private static readonly HashSet<string> AuditedKeys = new HashSet<string>();
        private static int _auditLogBudget = 12;
        private static void AuditRender(int id, string inputJp, string candidate, string prevSet, string result)
        {
            try
            {
                if (Map.TryGetValue(inputJp, out var want))
                {
                    string k = "M|" + id + "|" + inputJp;
                    if (result != want && AuditedKeys.Add(k))
                    {
                        if (_auditLogBudget-- > 0)
                            Log.LogWarning("[audit] MISMATCH id=" + id + " in=" + inputJp.Substring(0, Math.Min(18, inputJp.Length))
                                + " got-head=" + (result ?? "").Substring(0, Math.Min(18, (result ?? "").Length)));
                        if (_debugOn)
                        lock (CorpLock) { File.AppendAllText(AuditPath,
                            "MISMATCH\tid=" + id
                            + "\tin=" + inputJp.Replace("\n", "\\n").Replace("\r", "\\r")
                            + "\twant=" + want.Replace("\n", "\\n").Replace("\r", "\\r")
                            + "\tgot=" + (result ?? "").Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8); }
                    }
                }
                if (candidate != null && prevSet != null && result == prevSet
                    && candidate.Length > StripTags(prevSet).Length)
                {
                    int n = StallCount.TryGetValue(id, out var c) ? c + 1 : 1;
                    StallCount[id] = n;
                    if (n == 1 && _auditLogBudget-- > 0)
                        Log.LogInfo("[audit] STALL id=" + id + " cand=" + candidate.Substring(0, Math.Min(24, candidate.Length)));
                    if (_debugOn && n == 10)
                    {
                        string k2 = "S|" + id + "|" + candidate;
                        if (AuditedKeys.Add(k2))
                            lock (CorpLock) { File.AppendAllText(AuditPath,
                                "STALL\tid=" + id
                                + "\tcand=" + candidate.Replace("\n", "\\n").Replace("\r", "\\r")
                                + "\theld=" + prevSet.Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8); }
                    }
                }
                else StallCount[id] = 0;
            }
            catch { }
        }

        // remove CJK chars that landed inside an EN line (mid-string vertical inserts)
        private static string StripStrayCJK(string s)
        {
            if (s == null || s.Length < 2) return s;
            var sb = new System.Text.StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool isCJK = c >= '\u3040' && c <= '\u9fff';
                if (isCJK)
                {
                    char prev = i > 0 ? s[i - 1] : '\0';
                    char next = i + 1 < s.Length ? s[i + 1] : '\0';
                    bool asciiPrev = prev != '\0' && prev < 128 && prev != '\n' && prev != '\r';
                    bool asciiNext = next != '\0' && next < 128 && next != '\n' && next != '\r';
                    if (asciiPrev && asciiNext) continue; // stray JP inside EN
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        // deterministic prefix pick: TIGHTEST strictly-longer key starting with s
        // (nearest completion wins, so prefix-family variants don't borrow each other's phrasing)
        private static string BestPrefixKey(string s)
        {
            string bestKey = null, bestEn = null;
            // two passes: prefer keys whose EN isn't a decorative leading "…",
            // so ellipsis-styled keys can't steal frames and dump "…" on screen
            foreach (var kv in Map)
            {
                if (kv.Value != null && kv.Value.StartsWith("…")) continue;
                if (kv.Key.Length > s.Length && kv.Key.StartsWith(s)
                    && (bestKey == null || kv.Key.Length < bestKey.Length
                        || (kv.Key.Length == bestKey.Length && string.CompareOrdinal(kv.Key, bestKey) < 0)))
                { bestKey = kv.Key; bestEn = kv.Value; }
            }
            if (bestKey != null) return bestKey;
            foreach (var kv in Map)
            {
                if (kv.Key.Length > s.Length && kv.Key.StartsWith(s)
                    && (bestKey == null || kv.Key.Length < bestKey.Length
                        || (kv.Key.Length == bestKey.Length && string.CompareOrdinal(kv.Key, bestKey) < 0)))
                { bestKey = kv.Key; }
            }
            return bestKey;
        }

        // monotonic render: never rephrase mid-line; roll a divergent new EN back to the
        // last word boundary it shares with what's already on screen (stall, then extend)
        private static string Monotonic(string prev, string next)
        {
            if (string.IsNullOrEmpty(prev) || string.IsNullOrEmpty(next)) return next;
            int i = 0, m = Math.Min(prev.Length, next.Length);
            while (i < m && prev[i] == next[i]) i++;
            // pure extension: prev is fully contained as a prefix of next (no divergence).
            // Without this, a 1-char decorative prev ("…") whose EN also starts with "…"
            // could never grow past the shared char — the i<2 rule froze the line.
            if (i >= prev.Length) return next;
            if (i < 2) return prev;                 // diverged at word 1: hold the old EN, settle handles the rest
            if (i > 0 && i < next.Length && next[i - 1] != ' ')
            {
                int sp = next.LastIndexOf(' ', Math.Min(i, next.Length - 1));
                if (sp > 2) i = sp;                 // word-align the shared prefix
            }
            return next.Substring(0, Math.Min(i, next.Length));
        }

        private static string ProportionalFromKey(string key, string s)
        {
            string en = Map.TryGetValue(key, out var e) ? e : null;
            if (en == null || string.IsNullOrEmpty(s)) return null;
            int n = (int)Math.Round(s.Length * (double)en.Length / key.Length);
            if (n < 1) n = 1;
            if (n > en.Length) n = en.Length;
            // completed frame: the whole candidate has arrived — never word-snap BACK
            // and drop the final words (e.g. "…blowjob-only " losing "course.")
            if (n >= en.Length) return en;
            int snap = -1;
            for (int d = 0; d < 14 && snap < 0; d++)
                foreach (int t in new[] { n + d, n - d })
                    if (t > 0 && t <= en.Length && en[t - 1] == ' ') { snap = t; break; }
            // no word boundary in reach: EN is symbolic/spaceless ("……Nn", "…Tch.").
            // Snap to the nearest letter-run boundary instead of slicing mid-word
            // ("……N" leaks a stray N); fall back to the full EN when there is none.
            if (snap < 0)
            {
                int best = -1, bestD = int.MaxValue;
                for (int t = 1; t < en.Length; t++)
                {
                    bool a = IsLetter(en[t - 1]), b = IsLetter(en[t]);
                    if (a != b)
                    {
                        int d = Math.Abs(t - n);
                        if (d < bestD) { bestD = d; best = t; }
                    }
                }
                if (best >= 0) n = best; else return en;
            }
            else n = snap;
            return en.Substring(0, n);
        }

        private static bool IsLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        private static string FreshTranslate(string stripped, ref string lastJp, ref bool hadRotate, ref string lastKey)
        {
            // The FULL line decides translation identity — never a fragment. When the
            // live conversation node strictly extends the incoming frame, render its key
            // proportionally from frame 0 (exact-fragment hits like 本指名待ってます♪ or
            // standalone … would otherwise win and lock that phrasing in). A frame that
            // IS the full node line, or a standalone line whose own node is that short
            // (e.g. …), falls through to the exact lookup below.
            // A frame that IS a complete catalog key is never a fragment of the stale
            // node line — exact lookup must win even when ExpectedJp still starts with
            // it (01:12 case: scene-select 解放条件 gated by a leftover longer node →
            // silent JP, no LogMiss, because the gate returns before TranslateOne).
            if (ExpectedJp != null && !Map.ContainsKey(stripped)
                && ExpectedJp.Length > stripped.Length && ExpectedJp.StartsWith(stripped))
            {
                if (ExpectedKey != null)
                {
                    string ipref = ProportionalFromKey(ExpectedKey, stripped);
                    if (ipref != null) { lastJp = stripped; lastKey = ExpectedKey; hits++; return ipref; }
                }
                else if (IdentityTailKey != null)
                {
                    // identity = catalog core + small decorative tail: render the core
                    // key proportionally across the whole line so the tail is covered.
                    string tpref = ProportionalFromKey(IdentityTailKey, stripped);
                    if (tpref != null) { lastJp = stripped; lastKey = IdentityTailKey; hits++; return tpref; }
                    lastJp = stripped;
                    return stripped;
                }
                else
                {
                    // Expert rule: the FULL line is positively identified but UNMAPPED
                    // (big unmapped remainder). An unrelated shorter catalog entry must
                    // never translate it while the fragment stays compatible — leave JP.
                    lastJp = stripped;
                    return stripped;
                }
            }
            string t = TranslateOne(stripped);
            if (t != null) { lastJp = stripped; hits++; lastKey = stripped; return t; }
            lastKey = BestPrefixKey(stripped);
            string pref = lastKey != null ? ProportionalFromKey(lastKey, stripped) : null;  // proportional: static splash JP that is
            if (pref != null) { lastJp = stripped; hits++; return pref; }   // a prefix of a longer key must not get the FULL EN
            string hp = EnPrefixStrip(stripped);
            if (hp != null) { lastJp = stripped; hits++; return hp; }
            misses++;
            LogMiss(stripped);
            lastJp = stripped;
            return stripped;
        }

        // hybrid fix: the vertical component appends JP chars ONTO the EN we already set,
        // producing "<EN prefix><JP suffix>". If the string begins with a known EN value and
        // the remainder is Japanese, collapse back to that EN value (never show the mix).
        private static string EnPrefixStrip(string s)
        {
            string best = null; int bestLen = 0;
            foreach (var kv in Map)
            {
                string en = kv.Value;
                if (en.Length < 2) continue;
                int L = 0;
                int m = Math.Min(s.Length, en.Length);
                while (L < m && s[L] == en[L]) L++;
                if (L < 2) continue;                 // need a real EN prefix
                if (L >= s.Length) continue;         // s is just the EN, nothing leaked
                string tail = s.Substring(L);
                if (!HasJp(tail)) continue;          // tail must be the leaked JP
                if (L > bestLen) { bestLen = L; best = s.Substring(0, L); }
            }
            return best;
        }

        private static bool HasJp(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= 0x3040 && c <= 0x30ff) return true;   // kana
                if (c >= 0x4e00 && c <= 0x9fff) return true;   // kanji
            }
            return false;
        }

        // exact -> tag-stripped exact -> per-line (multi-line values, \r trimmed)
        private static readonly System.Text.StringBuilder _log = new System.Text.StringBuilder();
        private static string _logPath = System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(typeof(Plugin).Assembly.Location) ?? ".",
            "..", "..", "..", "lunar_i18n", "work", "match_log.txt");
        private static int _logCount = 0;
        private static readonly System.Collections.Generic.HashSet<string> _seenCorpus = new System.Collections.Generic.HashSet<string>();
        // Batched corpus I/O (expert review #2): unique strings only, buffered and
        // flushed on a count/time threshold instead of one AppendAllText per typewriter
        // frame. Incremental fragments are derivable from completed lines anyway.
        private static readonly System.Collections.Generic.List<string> _corpusPending = new System.Collections.Generic.List<string>();
        private static System.DateTime _corpusLastFlush = System.DateTime.UtcNow;
        private const int CorpusFlushCount = 64;
        private static bool _corpusOn = false;
        private static bool _debugOn = false;

        private static void DumpCorpus(string s)
        {
            if (!_corpusOn || string.IsNullOrEmpty(s)) return;
            bool isNew;
            try
            {
                lock (CorpLock)
                {
                    isNew = _seenCorpus.Add(s);
                    if (isNew)
                    {
                        _corpusPending.Add(s);
                        var now = System.DateTime.UtcNow;
                        if (_corpusPending.Count >= CorpusFlushCount
                            || (now - _corpusLastFlush).TotalSeconds >= 2.0)
                            FlushCorpusLocked();
                    }
                }
            }
            catch { return; }
            if (!isNew) return;
            // terminal tap: unique multi-char JP lines, so LogOutput.log shows true dialog order
            string clean = StripTags(s);
            if (_debugOn && clean.Length > 2 && HasJp(clean))
                try { Log.LogInfo("[jp] " + clean.Replace("\n", " | ").Replace("\r", "")); } catch { }
        }

        private static void FlushCorpus()
        {
            try { lock (CorpLock) FlushCorpusLocked(); } catch { }
        }

        private static void FlushCorpusLocked()
        {
            if (_corpusPending.Count == 0) return;
            try
            {
                var sb = new System.Text.StringBuilder();
                foreach (var s in _corpusPending)
                    sb.Append(s.Replace("\n", "\\n").Replace("\r", "\\r")).Append('\n');
                File.AppendAllText(CorpusPath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
            _corpusPending.Clear();
            _corpusLastFlush = System.DateTime.UtcNow;
        }
        private static void LogMatch(string a, string b)
        {
            _log.Append("IN: ").Append(a.Replace("\n", "\\n")).Append("\nOUT: ").Append(b.Replace("\n", "\\n")).Append("\n---\n");
            if (++_logCount % 10 == 0) FlushLog();
        }
        public static void FlushLog()
        {
            try { System.IO.File.AppendAllText(_logPath, _log.ToString()); _log.Clear(); } catch { }
        }
        private static int patchTryCounter = 0;
        internal static bool ForceFollow;
        internal static bool ForceWorldSpace;
        internal static bool DebugFreeCam;
        private static bool _camInit;
        private static bool _camActive;   // opt-in: cursor stays free until ` is pressed
        private static float _camYaw, _camPitch;
        private static long _camLastMs;

        // Desktop test camera: pure transform math driven from the EncrypterCore.Update
        // postfix (the only proven per-frame carrier; Time.* is dead in DMD trampolines,
        // so dt comes from the wall clock). WASD + Q/E, mouse look, Shift turbo.
        // If the build disabled the legacy Input Manager this silently does nothing —
        // the init log line reports mouse presence so we can tell.
        internal static void TestFreeCamTick()
        {
            if (!DebugFreeCam) return;
            var cam = Camera.main;
            if (cam == null) return;
            var tr = cam.transform;
            // New Input System direct device reads — the legacy Input Manager is
            // disabled in this build (10:14 run: no activation line ever printed).
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var ms = UnityEngine.InputSystem.Mouse.current;
            // ` toggles: OFF by default so menus/scene-select keep their cursor
            bool toggle = kb != null && kb.backquoteKey.wasPressedThisFrame;
            if (toggle)
            {
                _camActive = !_camActive;
                Cursor.lockState = _camActive ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !_camActive;
                if (_camActive)
                {
                    _camYaw = tr.eulerAngles.y; _camPitch = tr.eulerAngles.x;
                    _camLastMs = DialogHeadFollow.Ms();
                    if (!_camInit)
                    {
                        _camInit = true;
                        Log.LogInfo("[freecam] test cam ON: WASD+QE move, mouse look, Shift turbo, ` off (kb="
                            + (kb != null) + " mouse=" + (ms != null) + ")");
                    }
                }
            }
            if (!_camActive || kb == null) return;
            long now = DialogHeadFollow.Ms();
            float dt = Mathf.Clamp((now - _camLastMs) / 1000f, 0f, 0.1f);
            _camLastMs = now;
            if (Cursor.lockState == CursorLockMode.Locked && ms != null)
            {
                Vector2 d = ms.delta.ReadValue();
                if (d.x != 0f || d.y != 0f)
                {
                    _camYaw += d.x * 0.12f;
                    _camPitch = Mathf.Clamp(_camPitch - d.y * 0.12f, -85f, 85f);
                    tr.rotation = Quaternion.Euler(_camPitch, _camYaw, 0f);
                }
            }
            float sp = (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed) ? 9f : 3.5f;
            Vector3 dir = Vector3.zero;
            if (kb.wKey.isPressed) dir += tr.forward;
            if (kb.sKey.isPressed) dir -= tr.forward;
            if (kb.dKey.isPressed) dir += tr.right;
            if (kb.aKey.isPressed) dir -= tr.right;
            if (kb.eKey.isPressed) dir += Vector3.up;
            if (kb.qKey.isPressed) dir -= Vector3.up;
            if (dir.sqrMagnitude > 0.0001f) tr.position += dir.normalized * sp * dt;
        }

        private static int scanCounter = 0;
        private static long _lastSweepMs;
        private static int _sweepTick;
        // throttled baked-label sweep rider on EncrypterCore.Update (~5 s min gap)
        private static void SweepTickPost()
        {
            try
            {
                TestFreeCamTick();
                // v3.9.22: dialog follow rides the EncrypterCore.Update tick - a PROVEN
                // per-frame carrier (the translation sweep below relies on it every frame and
                // translation works). The 3.9.21 owner session proved the sync hooks alone are
                // EVENT-driven-sparse: 15 throttled follow lines, no same-rect consecutive
                // pairs, and the InvokeRepeating keepalive never fires under IL2CPP (zero
                // carrier=keepalive lines in 3 sessions) - so with the hooks as the only Step
                // driver the box 'positioned once then stayed parked'. Pumping here = continuous
                // per-frame pose regardless of sync-hook frequency; Step's internal 8 ms
                // throttle + camera-stillness skip keep the cost identical to the 3.9.18
                // hook-driven per-frame path. carrier="tick" shows up in the follow lines.
                DialogHeadFollow.Pump(0.016f, "tick");
                if (++_sweepTick % 60 != 0) return;
                long now = DialogHeadFollow.Ms();
                if (now - _lastSweepMs < 5000) return;
                _lastSweepMs = now;
                ScanTexts();
            }
            catch { }
        }
        private static readonly System.Collections.Generic.HashSet<string> _seenText = new System.Collections.Generic.HashSet<string>();
        // baked-label pass: serialized m_text (settings/menu labels) never trips the
        // runtime setters, so sweep live texts and swap any JP hit through the Map
        private static void ScanTexts()
        {
            RefreshPairsIfChanged();
            if (!_identityHookPatched) TryPatchIdentity();
            foreach (var t in UnityEngine.Resources.FindObjectsOfTypeAll<Text>())
            {
                string s = t.text;
                if (string.IsNullOrEmpty(s) || !HasJp(s)) continue;
                DumpCorpus(s);
                string en = MapTranslate(s);
                if (en != null && en != s) t.text = en;
                else if (s.IndexOf('\n') < 0 && _seenText.Add(s)) LogMatch(s, s);
            }
            foreach (var t in UnityEngine.Resources.FindObjectsOfTypeAll<TMPro.TMP_Text>())
            {
                string s = t.text;
                if (string.IsNullOrEmpty(s) || !HasJp(s)) continue;
                DumpCorpus(s);
                string en = MapTranslate(s);
                if (en != null && en != s) t.text = en;
                else if (s.IndexOf('\n') < 0 && _seenText.Add(s)) LogMatch(s, s);
            }
        }

        private static string MapTranslate(string s)
        {
            string en;
            if (Map.TryGetValue(s, out en)) return en;
            string stripped = StripTags(s);
            if (stripped != s && Map.TryGetValue(stripped, out en)) return en;
            if (s.IndexOf('\n') < 0) return null;
            // multi-line: translate each JP line, keep layout
            var raw = s.Split('\n');
            var sb = new System.Text.StringBuilder();
            bool any = false;
            for (int i = 0; i < raw.Length; i++)
            {
                string piece = raw[i];
                string pe = MapTranslateLine(piece);
                if (pe != null) { any = true; pe = pe; }
                else pe = piece;
                if (i > 0) sb.Append('\n');
                sb.Append(pe);
            }
            return any ? sb.ToString() : null;
        }

        private static string MapTranslateLine(string piece)
        {
            string en;
            if (Map.TryGetValue(piece, out en)) return en;
            string stripped = StripTags(piece);
            if (stripped != piece && Map.TryGetValue(stripped, out en)) return en;
            return null;
        }

        private static System.Reflection.BindingFlags dflags2()
        {
            return System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                 | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
        }

        private static readonly System.Collections.Generic.HashSet<string> _voiceCallers = new System.Collections.Generic.HashSet<string>();
        private static void VoiceAdvanceLog()
        {
            try
            {
                var st = new System.Diagnostics.StackTrace(2, false);
                if (st.FrameCount > 1)
                {
                    var f = st.GetFrame(1);
                    var mi = f != null ? f.GetMethod() : null;
                    string caller = mi != null ? (mi.DeclaringType != null ? mi.DeclaringType.Name : "?") + "." + mi.Name : "?";
                    if (_debugOn && _voiceCallers.Add(caller)) Log.LogInfo("[vrdbg] voiceAdvance caller=" + caller);
                }
            }
            catch { }
        }

        // NB: the second parameter name MUST match the target methods' parameter
        // (PointerEventData eventData) or Harmony throws "Parameter not found" and
        // aborts the whole patch pass — which used to kill the OnEventEnter identity hook.
        private static void VrClickLog(object __0, object eventData)
        {
            try
            {
                var comp = __0 as UnityEngine.Component;
                var go = (comp != null ? comp.gameObject : null) ?? GetPointerEnter(eventData);
                string name = go != null ? FullPath(go.transform) : "?";
                string pad = go != null && go.transform.Find("VRPad") != null ? "pad=Y" : "pad=N";
                if (_debugOn) Log.LogInfo("[vrdbg] CLICK " + name + " " + pad);
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] clicklog err " + e.Message); }
        }

        private static void VrEnterLog(object __0, object eventData)
        {
            try
            {
                var comp = __0 as UnityEngine.Component;
                var go = comp != null ? comp.gameObject : GetPointerEnter(eventData);
                if (_debugOn && go != null) Log.LogInfo("[vrdbg] ENTER " + FullPath(go.transform));
            }
            catch { }
        }

        private static UnityEngine.GameObject GetPointerEnter(object pe)
        {
            try
            {
                var pi = pe.GetType().GetProperty("pointerEnter");
                return pi != null ? pi.GetValue(pe) as UnityEngine.GameObject : null;
            }
            catch { return null; }
        }

        private static string FullPath(UnityEngine.Transform t)
        {
            var s = t.name;
            while (t.parent != null) { t = t.parent; s = t.name + "/" + s; }
            return s;
        }

        private static bool CompatibleJp(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return true;
            if (a.StartsWith(b) || b.StartsWith(a)) return true;
            int n = Math.Min(2, Math.Min(a.Length, b.Length));
            return a.Substring(0, n) == b.Substring(0, n);
        }

        private static int _lastConvScan;
        private static string _lastRouteSig = "";
        private static bool _routeSaysLove = false;
        private static void PollRouteLove()
        {
            try
            {
                var gds = AccessTools.TypeByName("GameDataStore");
                if (gds == null) return;
                var routeF = gds.GetField("Route", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                var nameF = gds.GetField("ScenarioName", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                object route = routeF != null ? routeF.GetValue(null) : null;
                string scen = nameF != null ? (nameF.GetValue(null) as string) : "";
                bool love = false; string loveNode = "";
                var amT = AccessTools.TypeByName("AnimatorManager");
                if (amT != null)
                {
                    var loveF = amT.GetField("Love", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    foreach (var mb in UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>())
                    {
                        if (mb == null || mb.GetType() != amT) continue;
                        var convF2 = amT.GetField("conv", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                        if (convF2 != null)
                        {
                            var conv2 = convF2.GetValue(mb);
                            bool lv = loveF != null && loveF.GetValue(mb) is bool lb2 && lb2;
                            if (lv) love = true;
                            var wf = conv2 != null ? conv2.GetType().GetField(lv ? "WhatLove" : "What") : null;
                            var arr2 = wf != null ? wf.GetValue(conv2) as string[] : null;
                            if (arr2 != null && arr2.Length > 0 && !string.IsNullOrEmpty(arr2[0]))
                            {
                                _expectedWhat = arr2[0];
                                if (lv) loveNode = arr2[0];
                            }
                        }
                        if (love) break;
                    }
                }
                string sig = (route == null ? "?" : route.ToString()) + "|" + scen + "|" + (love ? "Y" : "N");
                if (sig != _lastRouteSig)
                {
                    _lastRouteSig = sig;
                    // unconditional: route/scenario names are the component-free love
                    // evidence (AnimatorManager instances don't exist at node entry).
                    Log.LogInfo("[route] " + sig + (loveNode.Length > 0 ? " loveNode=" + loveNode.Substring(0, System.Math.Min(12, loveNode.Length)) : ""));
                    string low = ((route == null ? "" : route.ToString()) + "|" + scen).ToLowerInvariant();
                    _routeSaysLove = low.Contains("love") || low.Contains("ラブ");
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] route/love poll err " + e.Message); }
        }
        private static void LogConvState()
        {
            RefreshPairsIfChanged();
            PollRouteLove();
            try
            {
                foreach (var mb in UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>())
                {
                    if (mb == null || mb.GetType().Name != "ConversationUIRectXController") continue;
                    var t = mb.GetType();
                    var rectF = t.GetField("conversationRect", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var camF = t.GetField("xrCamera", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var canvasF = t.GetField("rootCanvas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var rect = rectF != null ? rectF.GetValue(mb) as RectTransform : null;
                    var cam = camF != null ? camF.GetValue(mb) as Camera : null;
                    var canvas = canvasF != null ? canvasF.GetValue(mb) : null;
                    bool canvasOn = false;
                    if (canvas != null)
                    {
                        var ep = canvas.GetType().GetProperty("enabled");
                        canvasOn = ep != null && ep.GetValue(canvas) is bool eb && eb;
                    }
                    string pos = rect != null ? string.Format("{0:F1},{1:F1},{2:F1}", rect.position.x, rect.position.y, rect.position.z) : "none";
                    float dist = (rect != null && cam != null) ? Vector3.Distance(rect.position, cam.transform.position) : -1f;
                    if (_debugOn) Log.LogInfo(string.Format("[vrdbg] conv active={0} rect={1} dist={2:F1} canvas={3} xrCam={4}",
                        mb.gameObject.activeInHierarchy, pos, dist,
                        canvas != null ? (canvasOn ? "on" : "off") : "none", cam != null ? "Y" : "N"));
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] convstate err " + e.Message); }
        }

        private static string _lastIdentityLog = null;
        private static string _lastIdentDiag = null;
        private static string _lastFlipDiag = null;
        internal static bool _identityHookPatched = false;
        private static bool _prefixErrLogged = false;
        private static void EventEnterPrefix(object eventState)
        {
            try
            {
                bool love = ReadLoveFlag() || _routeSaysLove;
                object conv = FindConvData(eventState, "Conv");
                object conv2 = FindConvData(eventState, "ConvRoute2");
                string what = ReadListField(conv, "What");
                string wlove = ReadListField(conv, "WhatLove");
                string what2 = ReadListField(conv2, "What");
                string wlove2 = ReadListField(conv2, "WhatLove");
                // love-route scenes: all lines come from the WhatLove half (fairly obvious
                // to the engine via AnimatorManager.Love), so cache that as primary
                ExpectedJp = love ? FirstNonEmpty(wlove, wlove2, what) : FirstNonEmpty(what, what2);
                ExpectedJpLove = FirstNonEmpty(wlove, wlove2);
                // telemetry BEFORE any dictionary use — Map.ContainsKey(null) throws
                if (string.IsNullOrEmpty(ExpectedJp))
                {
                    DumpOwnerFields(eventState, conv, conv2);
                    string msg = "[identity] FAILED to retrieve full JP line (owner="
                        + (eventState == null ? "null" : eventState.GetType().Name)
                        + ", conv=" + (conv == null ? "null" : conv.GetType().Name)
                        + ", conv2=" + (conv2 == null ? "null" : conv2.GetType().Name) + ")";
                    if (msg != _lastIdentityLog) { _lastIdentityLog = msg; Log.LogWarning(msg); }
                }
                ExpectedKey = !string.IsNullOrEmpty(ExpectedJp) && Map.ContainsKey(ExpectedJp) ? ExpectedJp : null;
                IdentityTailKey = null;
                if (ExpectedKey == null && !string.IsNullOrEmpty(ExpectedJp))
                {
                    string bestTail = null;
                    foreach (var kv in Map)
                    {
                        string k = kv.Key;
                        if (k.Length >= 2 && k.Length <= ExpectedJp.Length
                            && ExpectedJp.StartsWith(k)
                            && ExpectedJp.Length - k.Length <= 3
                            && (bestTail == null || k.Length > bestTail.Length))
                            bestTail = k;
                    }
                    IdentityTailKey = bestTail;
                }
                // per-node ident diag (unconditional, deduped): shows what the two
                // identity halves hold at decision time.
                {
                    string msg = "[ident] love=" + love + " eJ="
                        + (ExpectedJp == null ? "null" : ExpectedJp.Substring(0, System.Math.Min(18, ExpectedJp.Length)).Replace("\n", "|"))
                        + " eL=" + (ExpectedJpLove == null ? "null" : ExpectedJpLove.Substring(0, System.Math.Min(18, ExpectedJpLove.Length)).Replace("\n", "|"));
                    if (msg != _lastIdentDiag) { _lastIdentDiag = msg; Log.LogInfo(msg); }
                }
                if (!string.IsNullOrEmpty(ExpectedJp) && _debugOn)
                {
                    string flat = ExpectedJp.Replace("\n", " | ");
                    {
                        string msg = "[identity] captured " + ExpectedJp.Length + " chars, catalog-hit="
                            + (ExpectedKey != null) + ": " + flat.Substring(0, Math.Min(60, flat.Length));
                        if (msg != _lastIdentityLog) { _lastIdentityLog = msg; Log.LogInfo(msg); }
                    }
                }
                // per-node epoch bump: the typewriter appends onto the EN we returned, so
                // at node entry the retained LastSet (old EN) is the anchor; blank LastJp
                // makes the incremental branch read the appended tail as the true new-line
                // prefix — kills past/future line bleed without freezing the typewriter.
                foreach (var k in new System.Collections.Generic.List<int>(LastJp.Keys)) LastJp[k] = "";
                LastKey.Clear();
                PendingExact.Clear();
            }
            catch (System.Exception e)
            {
                // never swallow: a throwing prefix looks identical to a hook that never fired
                if (!_prefixErrLogged)
                {
                    _prefixErrLogged = true;
                    Log.LogWarning("[identity] EventEnterPrefix threw: " + e.GetType().Name + ": " + e.Message
                        + " | " + (e.StackTrace ?? "").Split('\n')[0]);
                }
            }
        }

        private static string FirstNonEmpty(params string[] s)
        {
            foreach (var x in s) if (!string.IsNullOrEmpty(x)) return x;
            return null;
        }

        private static bool _lastLoveLogged = false;
        private static bool _amScanLogged = false;
        private static bool _hateLogged = false;
        private static bool ReadLoveFlag()
        {
            try
            {
                int total = 0, n = 0, nSub = 0, mgr = 0; bool love = false; string sample = ""; string hate = "";
                foreach (var mb in UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>())
                {
                    total++;
                    if (mb == null) continue;
                    var tn = mb.GetType().Name;
                    // PRIMARY love evidence (forensics §A): per-character HATE_LEVEL
                    // (LOVE=1) on HiroineInfo, owned by CharacterInfoManager — present
                    // at node entry, unlike AnimatorManager (lazy, am=0).
                    if (tn == "CharacterInfoManager")
                    {
                        mgr++;
                        var hf = mb.GetType().GetField("HiroineInfoList", FieldFlags);
                        var list = hf != null ? hf.GetValue(mb) as System.Collections.IEnumerable : null;
                        if (list != null)
                            foreach (var ci in list)
                            {
                                if (ci == null) continue;
                                var hateF = ci.GetType().GetField("Hate", FieldFlags);
                                var hv = hateF != null ? hateF.GetValue(ci) : null;
                                if (hv == null) continue;
                                var hs = hv.ToString();
                                if (hs.Length < 24) hate += hs + ",";
                                if (hs == "LOVE" || (hv is int hi && hi == 1)) love = true;
                            }
                    }
                    // FALLBACK: derived animation flag, where an instance exists.
                    if (tn == "AnimatorManager") n++;
                    else if (tn.Contains("AnimatorManager"))
                    {
                        nSub++;
                        if (sample.Length < 60) sample += tn + ";";
                    }
                    if (!tn.Contains("AnimatorManager")) continue;
                    var f = mb.GetType().GetField("Love", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (f == null) continue;
                    if (f.GetValue(mb) is bool b && b) love = true;
                }
                if (!_hateLogged)
                {
                    _hateLogged = true;
                    Log.LogInfo("[hate] mgr=" + mgr + " love=" + love + " levels=[" + hate + "]");
                }
                // one-shot census: tells us apart "instance absent" (total=0 → scan
                // broken under IL2CPP) from "type absent" (total>0, n=0 → wrong name)
                // from "name variant" (nSub>0).
                if (!_amScanLogged)
                {
                    _amScanLogged = true;
                    string fm = "";
                    try
                    {
                        var gds = AccessTools.TypeByName("GameDataStore");
                        var ff = gds?.GetField("FlagMap", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                        var dict = ff != null ? ff.GetValue(null) : null;
                        var keys = dict != null ? (dict.GetType().GetProperty("Keys")?.GetValue(dict) as System.Collections.IEnumerable) : null;
                        if (keys != null)
                        {
                            int c = 0;
                            foreach (var k in keys)
                            {
                                var ks = k != null ? k.ToString() : "";
                                if (ks.IndexOf("ove", System.StringComparison.OrdinalIgnoreCase) >= 0
                                    || ks.IndexOf("oute", System.StringComparison.OrdinalIgnoreCase) >= 0)
                                    fm += ks + ",";
                                else if (c < 8) { fm += ks + ","; c++; }
                            }
                        }
                    }
                    catch { }
                    Log.LogInfo("[amscan] total=" + total + " exact=" + n + " sub=" + nSub + " sample=" + sample + " flagmap=[" + fm + "]");
                }
                if (n == 0 && nSub == 0 && love != _lastLoveLogged)
                {
                    Log.LogInfo("[loveflag] am=" + n + " love=" + love);
                    _lastLoveLogged = love;
                }
                return love;
            }
            catch { }
            return false;
        }

        // Instance|Public|NonPublic is REQUIRED: GetField without Instance/Static
        // finds nothing for instance fields, so What/WhatLove came back null and
        // ExpectedJp was permanently null (identity dead even when patched).
        private const System.Reflection.BindingFlags FieldFlags =
            System.Reflection.BindingFlags.Instance
            | System.Reflection.BindingFlags.Public
            | System.Reflection.BindingFlags.NonPublic;

        private static string ReadWhatList(object owner, string fieldName, bool love)
        {
            if (owner == null) return null;
            var fv = owner.GetType().GetField(fieldName, FieldFlags);
            if (fv == null) return null;
            var conv = fv.GetValue(owner);
            if (conv == null) return null;
            var fw = conv.GetType().GetField(love ? "WhatLove" : "What", FieldFlags);
            if (fw == null) return null;
            var list = fw.GetValue(conv) as System.Collections.IList;
            if (list != null && list.Count > 0) return list[0] as string;
            return null;
        }

        // type-driven ConvData discovery: GetField(name) can miss on interop-wrapped
        // types (name/visibility drift), so fall back to scanning members for anything
        // whose runtime type contains ConvData — the payload we actually need.
        private static object FindConvData(object owner, string fieldName)
        {
            if (owner == null) return null;
            try
            {
                // AUTHORITATIVE (Cpp2IL dump, acsharp/EventStateBehaviour.cs): Conv and
                // ConvRoute2 are PROPERTIES over NativeFieldInfoPtr — GetField always
                // missed. Property first, then field, then type-driven scans.
                var pv = owner.GetType().GetProperty(fieldName, FieldFlags);
                if (pv != null)
                {
                    object vp;
                    try { vp = pv.GetValue(owner, null); } catch { vp = null; }
                    if (vp != null) return vp;
                }
                var fv = owner.GetType().GetField(fieldName, FieldFlags);
                if (fv != null)
                {
                    object v0;
                    try { v0 = fv.GetValue(owner); } catch { v0 = null; }
                    if (v0 != null) return v0;
                }
                foreach (var f in owner.GetType().GetFields(FieldFlags | System.Reflection.BindingFlags.Static))
                {
                    object v;
                    try { v = f.GetValue(owner); } catch { continue; }
                    if (v != null && v.GetType().Name.Contains("ConvData")) return v;
                }
                foreach (var p in owner.GetType().GetProperties(FieldFlags | System.Reflection.BindingFlags.Static))
                {
                    object v;
                    try { v = p.GetValue(owner, null); } catch { continue; }
                    if (v != null && v.GetType().Name.Contains("ConvData")) return v;
                }
            }
            catch { }
            return null;
        }

        // element-0 reader for both System and Il2Cpp list types (Il2Cpp List<T> has
        // Count + Item[] but no IList implementation)
        private static string FirstListItem(object listObj)
        {
            if (listObj == null) return null;
            var si = listObj as System.Collections.IList;
            if (si != null) { if (si.Count > 0) return si[0] as string; return null; }
            try
            {
                var t = listObj.GetType();
                var countP = t.GetProperty("Count", FieldFlags);
                if (countP == null) return null;
                object cv = countP.GetValue(listObj, null);
                int count = cv is int ci ? ci : Convert.ToInt32(cv);
                if (count <= 0) return null;
                var itemP = t.GetProperty("Item", FieldFlags);
                if (itemP == null) return null;
                object v = itemP.GetValue(listObj, new object[] { 0 });
                return v as string;
            }
            catch { return null; }
        }

        private static string ReadListField(object conv, string listName)
        {
            if (conv == null) return null;
            try
            {
                // AUTHORITATIVE (Cpp2IL dump, acsharp/ConvData.cs): What/WhatLove are
                // PROPERTIES over NativeFieldInfoPtr_What/_WhatLove, typed
                // Il2CppSystem.Collections.Generic.List<string> — which does NOT
                // implement System.Collections.IList, so read via Count+Item indexer.
                var pw = conv.GetType().GetProperty(listName, FieldFlags);
                if (pw != null)
                {
                    object vp;
                    try { vp = pw.GetValue(conv, null); } catch { vp = null; }
                    string s = FirstListItem(vp);
                    if (s != null) return s;
                }
                var fw = conv.GetType().GetField(listName, FieldFlags);
                if (fw != null)
                {
                    string s = FirstListItem(fw.GetValue(conv));
                    if (s != null) return s;
                }
                // name-drift fallback: first list member whose name contains the target
                foreach (var f in conv.GetType().GetFields(FieldFlags | System.Reflection.BindingFlags.Static))
                {
                    if (f.Name.IndexOf(listName, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                    object v;
                    try { v = f.GetValue(conv); } catch { continue; }
                    string s = FirstListItem(v);
                    if (s != null) return s;
                }
            }
            catch { }
            return null;
        }

        // when identity extraction fails, log the owner's real members once so
        // field-name mismatches become visible
        private static bool _fieldsDumped = false;
        private static void DumpOwnerFields(object owner, object conv, object conv2)
        {
            if (_fieldsDumped || owner == null) return;
            _fieldsDumped = true;
            try
            {
                var t = owner.GetType();
                var names = new System.Text.StringBuilder();
                foreach (var f in t.GetFields(FieldFlags | System.Reflection.BindingFlags.Static))
                    names.Append(f.Name).Append(' ');
                foreach (var p in t.GetProperties(FieldFlags | System.Reflection.BindingFlags.Static))
                    names.Append("prop:" + p.Name).Append(' ');
                Log.LogWarning("[identity] " + t.Name + " members: " + names);
                if (conv != null)
                {
                    var cn = new System.Text.StringBuilder();
                    foreach (var f in conv.GetType().GetFields(FieldFlags | System.Reflection.BindingFlags.Static))
                        cn.Append(f.Name).Append(' ');
                    Log.LogWarning("[identity] conv members: " + cn);
                }
            }
            catch (System.Exception e) { Log.LogWarning("[identity] field dump err " + e.Message); }
        }

        private static int padCounter = 0;
        private static int convCounter = 0;

        // VR laser assist: UGUI pointer rays are pixel-faithful, so small scene-select
        // icons are fragile with a laser. Add a transparent, oversized pad child to
        // every clickable element; ExecuteEvents bubbles the hit up to the real handler.
        private static void EnsureVrPads()
        {
            bool vr = false;
            var mc = Camera.main;
            if (mc != null && mc.cameraType == CameraType.VR) vr = true;
            if (!vr)
                foreach (var cam in Camera.allCameras)
                    if (cam != null && cam.cameraType == CameraType.VR) { vr = true; break; }
            if (!vr) return;

            var list = new System.Collections.Generic.List<UnityEngine.UI.Button>();
            list.AddRange(UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.UI.Button>());
            foreach (var b in list) Pad(b.gameObject);
            // Michsky-style custom handlers implement IPointerClickHandler on the GO
            foreach (var mb in UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                if (mb == null) continue;
                if (mb.GetType().GetInterfaces().Length == 0) continue;
                bool handler = false;
                foreach (var i in mb.GetType().GetInterfaces())
                    if (i.Name == "IPointerClickHandler") { handler = true; break; }
                if (handler) Pad(mb.gameObject);
            }
        }

        private static void Pad(GameObject go)
        {
            var t = go.transform;
            if (t.Find("VRPad") != null) return;
            var rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            var pad = new GameObject("VRPad");
            pad.transform.SetParent(t, false);
            var img = pad.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(1f, 1f, 1f, 0f);
            img.raycastTarget = true;
            var prt = pad.AddComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            float w = Mathf.Max(60f, rt.rect.width * 0.45f);
            float h = Mathf.Max(60f, rt.rect.height * 0.45f);
            prt.offsetMin = new Vector2(-w, -h);
            prt.offsetMax = new Vector2(w, h);
        }

        private static void OnApplicationQuit() { FlushLog(); }

        private static string TranslateOne(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            string en;
            if (Map.TryGetValue(s, out en)) { LogMatch(s, en); return en; }
            string stripped = StripTags(s);
            if (stripped != s && Map.TryGetValue(stripped, out en)) { LogMatch(s, en); return en; }
            // collapsed line-endings (notes carry mixed \r\n and \n, and lone \r artifacts)
            string collapsed = s.Replace("\r\n", "\n").Replace("\r", "\n");
            if (collapsed != s && Map.TryGetValue(collapsed, out en)) { LogMatch(s, en); return en; }
            // source note blocks end in a trailing CR: folded key may carry a tail newline
            string ct = collapsed.TrimEnd('\n');
            if (ct != collapsed && Map.TryGetValue(ct, out en)) { LogMatch(s, en); return en; }
            if (collapsed != s) { var cs = StripTags(collapsed); if (cs != collapsed && Map.TryGetValue(cs, out en)) { LogMatch(s, en); return en; } }
            // mojibake repair: UTF-8 bytes decoded as cp932 somewhere in the pipeline
            try
            {
                var enc932 = System.Text.Encoding.GetEncoding(932);
                var repaired = System.Text.Encoding.UTF8.GetString(enc932.GetBytes(s));
                if (repaired != s && Map.TryGetValue(repaired, out en)) { LogMatch(s, en); return en; }
                var repairedN = repaired.Replace("\r\n", "\n");
                if (repairedN != repaired && Map.TryGetValue(repairedN, out en)) { LogMatch(s, en); return en; }
            }
            catch { /* encoding unavailable — fall through */ }
            if (s.IndexOf('\n') >= 0)
            {
                var raw = s.Split('\n');
                var parts = new System.Collections.Generic.List<string>();
                bool any = false;
                for (int i = 0; i < raw.Length; i++)
                {
                    var piece = raw[i].TrimEnd('\r');
                    var t = TranslateOne(piece);
                    if (t != null) { parts.Add(t); any = true; } else parts.Add(piece);
                }
                if (any) { string j = string.Join("\n", parts); LogMatch(s, j); return j; }
            }
            LogMatch(s, s);
            return null;
        }

        // if s is a strict prefix of the longest matching key, return the FULL EN so the
        // player never sees an EN shorter than the JP being typed
        private static string PrefixEnFull(string s)
        {
            string bestKey = null, bestEn = null;
            foreach (var kv in Map)
            {
                if (kv.Key.Length > s.Length && kv.Key.StartsWith(s) && (bestKey == null || kv.Key.Length > bestKey.Length))
                { bestKey = kv.Key; bestEn = kv.Value; }
            }
            return bestEn;
        }

        // if s is a strict prefix of the longest matching key, return the proportional
        // EN prefix (typewriter / vertical-fragment safe: player sees EN growing, never JP)
        private static string PrefixEn(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            string bestKey = null, bestEn = null;
            foreach (var kv in Map)
            {
                if (kv.Key.Length > s.Length && kv.Key.StartsWith(s) && (bestKey == null || kv.Key.Length > bestKey.Length))
                { bestKey = kv.Key; bestEn = kv.Value; }
            }
            if (bestKey == null) return null;
            int n = (int)Math.Round(s.Length * (double)bestEn.Length / bestKey.Length);
            if (n < 1) n = 1;
            if (n > bestEn.Length) n = bestEn.Length;
            // snap to nearest word boundary so we never cut mid-word on static screens
            int snap = -1;
            for (int d = 0; d < 14 && snap < 0; d++)
            {
                foreach (int t in new[] { n + d, n - d })
                {
                    if (t > 0 && t <= bestEn.Length && bestEn[t - 1] == ' ') { snap = t; break; }
                }
            }
            if (snap > 0) n = snap;
            return bestEn.Substring(0, n);
        }

        private static void LogMiss(string s)
        {
            if (!_debugOn) return;   // miss files/warnings are dev telemetry
            try { lock (CorpLock) { File.AppendAllText(MissPath, s.Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8); } } catch { }
            Log.LogWarning("MISS: " + s.Replace("\n", "\\n"));
        }

        private static void UnrotateAndWiden(object inst)
        {
            try
            {
                var tt = inst as TMP_Text;
                if (tt == null) return;
                var rt = tt.rectTransform;
                if (rt == null) return;
                int id = InstId(inst);
                lock (Widened) { if (!Widened.Add(id)) return; }
                rt.sizeDelta = new UnityEngine.Vector2(rt.sizeDelta.x * 2f, rt.sizeDelta.y);
                var ident = UnityEngine.Quaternion.identity;
                if (rt.localRotation != ident) { rt.localRotation = ident; Log.LogInfo("UNROTATE go=" + tt.gameObject.name); }
                var par = rt.parent;
                if (par != null && par.localRotation != ident) { par.localRotation = ident; if (_debugOn) Log.LogInfo("UNROTATE-PARENT go=" + par.name); }
                if (_debugOn) Log.LogInfo("FLATTEN go=" + tt.gameObject.name + " w=" + rt.rect.width);
            }
            catch { }
        }

        private static string StripTags(string s)
        {
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '<')
                {
                    int j = s.IndexOf('>', i);
                    if (j > i) { i = j; continue; }
                }
                // CR from CRLF engine strings: keys are stored LF-only
                if (s[i] == '\r') continue;
                // literal escape text (\n / \r) the engine ships in note strings:
                // keys are unescaped at load, so candidates must match form
                if (s[i] == '\\' && i + 1 < s.Length && (s[i + 1] == 'n' || s[i + 1] == 'r'))
                {
                    if (s[i + 1] == 'n') sb.Append('\n');
                    i++;
                    continue;
                }
                // invisible joiners the engine sprinkles into numeric/percent values
                if (s[i] == '\u200b' || s[i] == '\u200c' || s[i] == '\u200d' || s[i] == '\ufeff' || s[i] == '\u2060') continue;
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        private ConfigEntry<float> Bind(string sect, string key, float def, string desc)
        {
            return Config.Bind(sect, key, def, new ConfigDescription(desc));
        }


        // ---- XR gate: the game's XR init is gated by GameDataStore.ExtraPatch_XR
        // (dump.cs TypeDefIndex 1767, field 0x48). Without the optional extrapatch_xr
        // bundle the flag stays false and GameDataStore.LateStart logs
        // "XR initialization skipped because ExtraPatch_XR is disabled. Launching in
        // desktop mode." → no stereo camera → IsXrActive() never true → the head-follower
        // never attaches. This mod IS the VR layer (own pads, own head math), so we force
        // the flag: prefix on GameDataStore lifecycle methods + belt-and-suspenders
        // re-assert from the poll tick (the game's own bundle-presence check can run
        // after our prefix and reset it to false).
        internal static bool _xrGatePatched;
        internal static bool _xrGateDone;
        private static System.Reflection.FieldInfo _xrFlagF;
        private static bool _xrFlagLogged;

        internal static void TryPatchXrGate()
        {
            if (_harmony == null) return;
            try
            {
                var t = AccessTools.TypeByName("GameDataStore");
                if (t == null) return;
                var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                          | System.Reflection.BindingFlags.Instance;
                bool any = false;
                foreach (var mname in new[] { "AwakeBase", "Awake", "Start", "LateStart" })
                {
                    var m = t.GetMethod(mname, flags, null, System.Type.EmptyTypes, null);
                    if (m != null) { _harmony.Patch(m, prefix: new HarmonyMethod(typeof(Plugin), nameof(XrGatePrefix)), postfix: null); any = true; }
                }
                if (any) { _xrGatePatched = true; Log.LogInfo("[xr] ExtraPatch_XR gate patched on GameDataStore lifecycle"); }
                EnsureXrFlag();
            }
            catch (System.Exception e) { Log.LogWarning("[xr] gate patch err: " + e.Message); }
        }

        private static void XrGatePrefix()
        {
            try
            {
                if (!(_xrFlagF != null && _xrFlagF.GetValue(null) is bool b0 && b0)) EnsureXrFlag();
            }
            catch { }
        }

        // idempotent, cheap: cached FieldInfo; only writes when the flag is not yet true
        internal static void EnsureXrFlag()
        {
            try
            {
                if (_xrFlagF == null)
                {
                    var t = AccessTools.TypeByName("GameDataStore");
                    if (t == null) return;
                    var pf = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                           | System.Reflection.BindingFlags.Static;
                    _xrFlagF = t.GetField("ExtraPatch_XR", pf);
                    if (_xrFlagF == null) _xrFlagF = AccessTools.Field(t, "ExtraPatch_XR");
                    if (_xrFlagF == null)
                    {
                        // il2cpp interop may expose it as a property only (LunarDump saw both)
                        var p = t.GetProperty("ExtraPatch_XR", pf) ?? AccessTools.Property(t, "ExtraPatch_XR");
                        if (p != null)
                        {
                            if (!(p.GetValue(null) is bool cb && cb)) { p.SetValue(null, true); Log.LogInfo("[xr] ExtraPatch_XR (prop) forced true"); }
                            _xrGateDone = true;
                            return;
                        }
                        if (!_xrFlagLogged) { _xrFlagLogged = true; Log.LogWarning("[xr] ExtraPatch_XR field/prop not found on GameDataStore"); }
                        return;
                    }
                }
                if (!(_xrFlagF.GetValue(null) is bool cur && cur))
                {
                    _xrFlagF.SetValue(null, true);
                    Log.LogInfo("[xr] GameDataStore.ExtraPatch_XR forced true — game XR init unblocked");
                }
                else if (!_xrGateDone) { _xrGateDone = true; }
            }
            catch (System.Exception e)
            {
                if (!_xrFlagLogged) { _xrFlagLogged = true; Log.LogWarning("[xr] flag set err: " + e.Message); }
            }
        }

        // Prefix on the one-shot XR placement: take over only while an XR camera is live.
        private static System.Reflection.PropertyInfo _vrProp;
        private static bool _vrPropTried;
        // Game's own XR state (LunarDump FlipXR member sweep proved these exist on
        // GameDataStore: PROP Boolean XR / XRChecked / XRSubsystemsStarted).
        // 00:34-run evidence: TypeByName("RuntimeUtilities") FAILS in this il2cpp
        // domain (CoreModule type enumeration poisoned by LightProbesQueryDisposeJob
        // 'format is invalid'), and CameraType.VR is editor-only — so while the game
        // runs real OpenXR stereo, ALL THREE old gates stayed false and the follower
        // never attached. GameDataStore.xr* is the authoritative signal here.
        private static System.Reflection.PropertyInfo _gdsXrProp, _gdsXrSubsProp;
        private static bool _gdsXrTried;

        internal static bool IsXrActive()
        {
            // desktop test mode: force the follower on without an XR session
            if (ForceFollow) return true;
            // CameraType.VR is an EDITOR-only flag; a real headset renders CameraType.Game
            foreach (var cam in Camera.allCameras)
                if (DialogHeadFollow.SafeStereo(cam)) return true;
            foreach (var cam in Camera.allCameras)
                if (cam != null && cam.isActiveAndEnabled && cam.cameraType == CameraType.VR) return true;
            // game-level XR state: GameDataStore.XRSubsystemsStarted / .XR (static bool props)
            try
            {
                if (!_gdsXrTried)
                {
                    _gdsXrTried = true;
                    var g = HarmonyLib.AccessTools.TypeByName("GameDataStore");
                    if (g != null)
                    {
                        var pf = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                               | System.Reflection.BindingFlags.Static;
                        _gdsXrSubsProp = g.GetProperty("XRSubsystemsStarted", pf);
                        _gdsXrProp = g.GetProperty("XR", pf);
                        if (_gdsXrSubsProp == null && _gdsXrProp == null)
                            Log.LogWarning("[xr] GameDataStore XR props not found (XRSubsystemsStarted/XR)");
                    }
                }
                if (_gdsXrSubsProp != null && _gdsXrSubsProp.GetValue(null) is bool s1 && s1) return true;
                if (_gdsXrProp != null && _gdsXrProp.GetValue(null) is bool s2 && s2) return true;
            }
            catch { }
            // engine-level flag (dump.cs RuntimeUtilities.isVREnabled, TypeDefIndex 11059)
            // one-shot: on failure never retry (each retry re-enumerates every assembly
            // and spams the LightProbesQueryDisposeJob TypeLoadException wall)
            try
            {
                if (!_vrPropTried)
                {
                    _vrPropTried = true;
                    var t = HarmonyLib.AccessTools.TypeByName("RuntimeUtilities");
                    if (t != null) _vrProp = t.GetProperty("isVREnabled");
                }
                if (_vrProp != null)
                {
                    var v = _vrProp.GetValue(null);
                    if (v is bool b && b) return true;
                }
            }
            catch { }
            return false;
        }

        // il2cpp interop wrapper types expose private instance fields as PROPERTIES
        // (prop:<name> accessors + NativeFieldInfoPtr_<name>), NOT as FieldInfo —
        // 01:12-run proof: GetField AND AccessTools.Field both returned null
        // ("rf=False rectVal=FIELD-NOT-FOUND") while the dump shows the field at 0x20.
        // Resolve in order: FieldInfo → AccessTools.Field → PropertyInfo → AccessTools.Property.
        internal static object ResolveFieldOrProp(System.Type t, object inst, string name)
        {
            try
            {
                const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Public
                    | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                var fi = t.GetField(name, F) ?? AccessTools.Field(t, name);
                if (fi != null) return fi.GetValue(inst);
                var pi = t.GetProperty(name, F) ?? AccessTools.Property(t, name);
                if (pi != null) return pi.GetValue(inst);
            }
            catch { }
            return null;
        }

        // throttled diagnosis for the silent vanilla-placement path in DialogXrPrefix
        private static long _xrRectLogT;
        private static void XrPrefixRectLog(Component inst, object unused)
        {
            try
            {
                long now = DialogHeadFollow.Ms();
                if (now - _xrRectLogT < 5000) return;
                _xrRectLogT = now;
                var t = inst != null ? inst.GetType() : null;
                string fld = t != null ? (t.GetField("conversationRect", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null ? "field" :
                    (t.GetProperty("conversationRect", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null ? "prop" : "NONE")) : "-";
                string val = "?";
                try { val = Convert.ToString(ResolveFieldOrProp(t, inst, "conversationRect")) ?? "null"; } catch (System.Exception e2) { val = "err:" + e2.GetType().Name; }
                Log.LogInfo(string.Format("[dialog] sync prefix: inst={0} type={1} access={2} rectVal={3}",
                    inst != null ? inst.name : "null", t != null ? t.FullName : "null", fld, val));
            }
            catch { }
        }

        private static long _diagErrT;
        internal static void DiagErr(string where, Exception e)
        {
            long nowMs = DialogHeadFollow.Ms();
            // v3.9.12 Bug C fix: throttle was inverted (< with _diagErrT=0 is never true
            // post-boot, so DiagErr logged NOTHING ever). >= = log at most once per 10 s.
            if (nowMs - _diagErrT >= 10000)
            {
                _diagErrT = nowMs;
                Log.LogWarning("[dialog] " + where + ": " + e.GetType().Name + ": " + e.Message);
            }
        }

        // Desktop-test parity with VR: the conversation canvas ships ScreenSpaceOverlay
        // on flat display; in VR the world placement path implies world-space rendering.
        // Flipping it makes the desktop head-follow visually truthful. Pixel-authored
        // canvases are rescaled so the box reads ~0.7 m wide at 0.9 m distance.
        // One-shot canvas map: every active canvas with name/root/chain/mode/scale.
        // Reveals nested-canvas scalers and foreign roots that break rigid drives.
        private static string RootName(Transform t)
        {
            try { while (t.parent != null) t = t.parent; return t.name; } catch { return "?"; }
        }

        internal static void DumpCanvases(string tag)
        {
            try
            {
                foreach (var cv in Resources.FindObjectsOfTypeAll<Canvas>())
                {
                    var go = cv == null ? null : cv.gameObject;
                    if (go == null || !go.activeInHierarchy) continue;
                    var rt = cv.GetComponent<RectTransform>();
                    string chain = go.name;
                    var p = go.transform.parent; int d = 0;
                    while (p != null && d++ < 6) { chain = p.name + "/" + chain; p = p.parent; }
                    Log.LogInfo("[canvas] " + tag + " name=" + cv.name + " mode=" + cv.renderMode +
                        " sort=" + cv.sortingOrder + " root=" + RootName(go.transform) +
                        " chain=" + chain +
                        " wpos=" + (rt != null ? rt.position.ToString() : "-") +
                        " wscale=" + (rt != null ? rt.lossyScale.ToString() : "-"));
                }
            }
            catch (System.Exception e) { Log.LogWarning("[canvas] dump err: " + e.Message); }
        }

        // Nested canvases keep their OWN localScale/renderMode: a pixel-scale nested
        // canvas inside the driven root renders ~10x oversized and unflipped. Flatten
        // every nested canvas under the root to inherit the root's rescale, flip any
        // overlay to WorldSpace, and reparent+rescale conv-named foreign roots so the
        // whole dialog rides as one rigid body.
        internal static void HarmonizeCanvases(RectTransform rootRt)
        {
            if (rootRt == null) return;
            try
            {
                foreach (var cv in Resources.FindObjectsOfTypeAll<Canvas>())
                {
                    if (cv == null || cv.gameObject == null || !cv.gameObject.activeInHierarchy) continue;
                    var t = cv.transform;
                    bool isRoot = t == rootRt;
                    bool under = false;
                    for (Transform p = t.parent; p != null; p = p.parent)
                        if (p == rootRt) { under = true; break; }
                    if (!isRoot && !under)
                    {
                        string nm = (cv.name + " " + RootName(t)).ToLowerInvariant();
                        if (!nm.Contains("conv") && !nm.Contains("popup") && !nm.Contains("notif") && !nm.Contains("dialog")) continue;
                        // foreign conv root: weld it under the driven root, keep world pose
                        try { t.SetParent(rootRt, true); } catch { continue; }
                    }
                    if (cv.renderMode != RenderMode.WorldSpace) cv.renderMode = RenderMode.WorldSpace;
                    if (!isRoot)
                    {
                        // nested: drop own scale so the root rescale applies uniformly
                        t.localScale = Vector3.one;
                    }
                    else
                    {
                        var rt = cv.GetComponent<RectTransform>();
                        if (rt != null && rt.sizeDelta.x > 1f)
                            t.localScale = Vector3.one * (0.7f / rt.sizeDelta.x);
                    }
                }
            }
            catch (System.Exception e) { Log.LogWarning("[canvas] harmonize err: " + e.Message); }
        }

        internal static void ForceWorldCanvas(RectTransform rect)
        {
            try
            {
                var cv = rect.GetComponentInParent<Canvas>();
                if (cv == null || cv.renderMode == RenderMode.WorldSpace) return;
                cv.renderMode = RenderMode.WorldSpace;
                var rt = cv.GetComponent<RectTransform>();
                if (rt != null && rt.sizeDelta.x > 1f)
                    cv.transform.localScale = Vector3.one * (0.7f / rt.sizeDelta.x);
                Log.LogInfo("[dialog] canvas forced WorldSpace for desktop test (scale=" + cv.transform.localScale.x.ToString("F4") + ")");
            }
            catch (System.Exception e) { Log.LogWarning("[dialog] ForceWorldCanvas err: " + e.Message); }
        }

        internal static DialogHeadFollow AttachDialogFollower(RectTransform rect)
        {
            return AttachDialogFollower(rect, null);
        }

        // v3.9.12 occlusion-fix Option 1 (RE_DIALOG_PLACEMENT_394 §8.2): make the
        // characterAnchor read observable + bindable. SideHug retries ReadCharAnchor
        // every step while CharAnchor==null, so probes are de-duplicated (else ~125Hz spam).
        private static string _lastCaHandles;
        private static string _lastCaVal;
        internal static Transform ReadCharAnchor(Component ctrl)
        {
            try
            {
                var m = AccessTools.Property(ctrl.GetType(), "characterAnchor");
                // Bug A fix: characterAnchor is a PRIVATE [SerializeField] field (dump.cs:159760);
                // Public|Instance could never bind it -> add NonPublic.
                var f = ctrl.GetType().GetField("characterAnchor", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                // Bug B fix: log member resolution BEFORE the value read so a throw inside the
                // property-getter/GetValue is still diagnosable (DiagErr fixed by Bug C).
                string h = "[dialog] charAnchor probe ctrl=" + ctrl.GetType().FullName + " prop=" + (m != null ? "y" : "n") + " field=" + (f != null ? "y" : "n");
                if (h != _lastCaHandles) { _lastCaHandles = h; Log.LogInfo(h); }
                object v = m != null ? m.GetValue(ctrl, null) : (f != null ? f.GetValue(ctrl) : null);
                string val = "[dialog] charAnchor read val=" + (v == null ? "null" : v.GetType().Name);
                if (val != _lastCaVal) { _lastCaVal = val; Log.LogInfo(val); }
                return v as Transform;
            }
            catch (System.Exception e) { DiagErr("charAnchor", e); }
            return null;
        }

        // v3.9.19: vanilla per-line side read (owner: vanilla flips the box side per line).
        // dump.cs ConversationUIRectXController: screenOffsetX (0x38, px, negative = left of
        // character) + xrMetersPerScreenPixel (0x68, px -> world metres). FieldInfos cached;
        // the game writes screenOffsetX per dialog line, so SideHug re-reads it every step
        // and each change is logged ([dialog] vanilla-side sx=... mppx=...) - that log IS the
        // proof of the per-line flip. Returns false (-> 3.9.18 hug fallback) when either
        // field is missing or the px->m conversion is unconfigured, so an unset prefab
        // degrades safely to the previous behaviour.
        private static System.Reflection.FieldInfo _vsxField;
        private static System.Reflection.FieldInfo _vmppxField;
        // v3.9.20: PROPERTY probe. The 3.9.19 log showed the runtime type exposes
        // characterAnchor as a PROPERTY (prop=y field=n) while GetField found NOTHING for
        // screenOffsetX/xrMetersPerScreenPixel (sx=n mppx=n) - the IL2CPP interop layer
        // surfaces il2cpp fields as properties, so the field-only probe missed both and the
        // per-line side path never armed. Probe Property first, Field as fallback.
        private static System.Reflection.PropertyInfo _vsxProp;
        private static System.Reflection.PropertyInfo _vmppxProp;
        private static bool _vsProbed;
        private static float _lastVsPx = float.NaN;
        private static float _lastVsMPPx = float.NaN;
        private static string _lastVsDiag;
        internal static bool ReadVanillaSide(Component ctrl, ref float px, ref float mppx)
            {
            px = 0f;
            mppx = 0f;
            if (ctrl == null) return false;
            try
            {
            if (!_vsProbed)
            {
                _vsProbed = true;
                var vt = ctrl.GetType();
                System.Reflection.BindingFlags fb = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                _vsxProp = vt.GetProperty("screenOffsetX", fb);
                _vmppxProp = vt.GetProperty("xrMetersPerScreenPixel", fb);
                _vsxField = vt.GetField("screenOffsetX", fb);
                _vmppxField = vt.GetField("xrMetersPerScreenPixel", fb);
                string h = "[dialog] vanilla-side probe sx=prop" + (_vsxProp != null ? "y" : "n") + "/field" + (_vsxField != null ? "y" : "n") + " mppx=prop" + (_vmppxProp != null ? "y" : "n") + "/field" + (_vmppxField != null ? "y" : "n");
                if (h != _lastVsDiag) { _lastVsDiag = h; Log.LogInfo(h); }
            }
            if (_vsxProp == null && _vsxField == null) return false;
            object a = _vsxProp != null ? _vsxProp.GetValue(ctrl) : _vsxField.GetValue(ctrl);
            object b = _vmppxProp != null ? _vmppxProp.GetValue(ctrl) : (_vmppxField != null ? _vmppxField.GetValue(ctrl) : null);
            px = a is float ? (float)a : 0f;
            mppx = b is float ? (float)b : 0f;
            if (px != _lastVsPx || mppx != _lastVsMPPx)
            {
                _lastVsPx = px;
                _lastVsMPPx = mppx;
                Log.LogInfo("[dialog] vanilla-side sx=" + px.ToString("0.#") + " mppx=" + mppx.ToString("0.####"));
            }
            }
            catch (System.Exception e) { DiagErr("vanillaSide", e); }
            return mppx > 1E-06f && System.Math.Abs(px) > 0.5;
        }

        internal static Transform ResolveCharAnchor(RectTransform rect)
        {
            try
            {
                var ctrlType = AccessTools.TypeByName("ConversationUIRectXController");
                if (ctrlType == null || rect == null) return null;
                Transform t = rect;
                while (t != null)
                {
                    foreach (var c in t.GetComponents<Component>())
                    {
                        if (c == null || c.GetType() != ctrlType) continue;
                        return ReadCharAnchor(c);
                    }
                    t = t.parent;
                }
            }
            catch (System.Exception e) { DiagErr("charAnchor", e); }
            return null;
        }

        internal static DialogHeadFollow AttachDialogFollower(RectTransform rect, Component ctrl)
        {
            if (rect == null) return null;
            // hidden popup instance: never drive it (independent damping desyncs box vs text)
            if (!rect.gameObject.activeInHierarchy) return null;
            if (_attachLogged.Add(rect.gameObject.GetInstanceID()))
                Log.LogInfo("[dialog] attach inst=" + rect.gameObject.GetInstanceID() + " rect=" + rect.name);
            var follower = rect.GetComponent<DialogHeadFollow>();
            if (follower == null) follower = rect.gameObject.AddComponent<DialogHeadFollow>();
            follower.Target = rect;
            follower.CharAnchor = ctrl != null ? ReadCharAnchor(ctrl) : (follower.CharAnchor ?? ResolveCharAnchor(rect));
            if (ForceWorldSpace) ForceWorldCanvas(rect);
            // Rigid-body drive: the conversation TEXT may live outside the driven rect
            // (several Popup Notification instances share one "Canvas - Conv" root).
            // Driving the root canvas transform moves box+text+popups as one body.
            if (ForceWorldSpace)
            {
                var cvT = rect.GetComponentInParent<Canvas>();
                var rootRt = cvT != null ? cvT.transform as RectTransform : null;
                if (rootRt != null && rootRt != rect)
                {
                    follower.Target = rootRt;
                    follower.RigidRoot = true;
                    HarmonizeCanvases(rootRt);
                    if (DialogHeadFollow.DebugOn)
                    {
                        Log.LogInfo("[dialog] driving root canvas " + rootRt.name + " (rigid box+text)");
                        DumpCanvases("attach");
                    }
                }
            }
            // explicit registration: IL2CPP may never fire OnEnable on injected
            // MonoBehaviours, so the Active pump list is filled HERE, not by lifecycle
            if (!DialogHeadFollow.Active.Contains(follower)) DialogHeadFollow.Active.Add(follower);
            // immediate synchronous snap on EVERY attach path (P1/P3): no waiting for
            // the first damped Step; the box must land at the headset pose at once
            // v3.9.19: snap resilience (defense in depth - the NeutralizeInnerRot interop fix
            // removes the known throw, but a snap failure must NEVER cost the caller the
            // follower: the 3.9.18 log proved a throw here loses the LastCtrl/ConvController
            // wiring and every downstream read (charAnchor, vanilla side) for the whole session.
            // The follower is already in Active (added above) so it pumps regardless; the
            // per-frame pose lands it within ~0.5 s even without the snap.
            // v3.9.20: ONE-SHOT snap. The 3.9.19 log proved DialogXrPrefix re-enters
            // AttachDialogFollower EVERY frame while the rect is alive (2609 head-follow lines
            // vs 38 in 3.9.18); with the interop throw gone the snap now COMPLETES, so this
            // unguarded call hard SetPositionAndRotation'd the box to the CENTER park every
            // frame - overwriting SideHug/push-out and pinning the box "directly in front of
            // the player's face" (owner verdict on 3.9.19). _snapped (internal, set by the
            // snap itself) restores the attach-time-only intent the binder already honors.
            if (!follower._snapped)
            {
                try { follower.InitializeAndSnap(); }
                catch (System.Exception e) { DiagErr("attachSnap", e); }
            }
            return follower;
        }

        private static readonly System.Collections.Generic.HashSet<int> _attachLogged =
            new System.Collections.Generic.HashSet<int>();
        // v3.9.20: attach-log dedupe (see DialogXrPrefix).
        private static string _lastAttachDiag;

        internal static bool _convHooksPatched;
        private static int _convTryCounter;

        // Lazy-type retry, mirroring the identity-hook structure: TypeByName can be
        // null at Load(); re-attempt the dialog patches from the binder tick until
        // the IL2CPP wrapper materialises, then install once.
        internal static void TryPatchConvHooks()
        {
            if (_convHooksPatched || _harmony == null) return;
            var convType = AccessTools.TypeByName("ConversationUIRectXController");
            if (convType == null) return;
            var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                      | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
            bool any = false;
            var syncXR = convType.GetMethod("SyncToCharacterWorldXR", flags);
            if (syncXR != null) { _harmony.Patch(syncXR, prefix: new HarmonyMethod(typeof(Plugin), nameof(DialogXrPrefix)), postfix: null); any = true; }
            var syncScreen = convType.GetMethod("SyncToCharacterScreenX", flags);
            if (syncScreen != null) { _harmony.Patch(syncScreen, prefix: new HarmonyMethod(typeof(Plugin), nameof(DialogXrPrefix)), postfix: null); any = true; }
            var startM = convType.GetMethod("Start", flags);
            if (startM != null) { _harmony.Patch(startM, postfix: new HarmonyMethod(typeof(Plugin), nameof(ConvStartPost))); any = true; }
            if (any)
            {
                _convHooksPatched = true;
                Log.LogInfo("[dialog] conv hooks installed via lazy retry (xr=" + (syncXR != null) + ", screen=" + (syncScreen != null) + ", start=" + (startM != null) + ")");
            }
        }

        internal static readonly System.Collections.Generic.List<Component> ConvInstances =
            new System.Collections.Generic.List<Component>();
        // v3.9.19: most-recent live controller (filled by ConvStartPost - log-verified
        // "controller instance registered"). SideHug's retry chain ends here when neither
        // LastCtrl nor ConvController is set: the 3.9.18 log showed ZERO charAnchor probes
        // because the binder lost its follower to the InitializeAndSnap throw and
        // DialogXrPrefix bailed on inactive rects. Reliable last resort for the charAnchor
        // bind + the vanilla screenOffsetX read.
        internal static Component LastConvInstance
            {
            get
            {
                int n = ConvInstances.Count;
                return n > 0 ? ConvInstances[n - 1] : null;
            }
        }

        private static void ConvStartPost(Component __instance)
        {
            if (__instance != null && !ConvInstances.Contains(__instance))
            {
                ConvInstances.Add(__instance);
                if (DialogHeadFollow.DebugOn) Log.LogInfo("[dialog] controller instance registered");
            }
        }

        private static long _syncHbT;
        private static bool DialogXrPrefix(Component __instance)
        {
            if (DialogHeadFollow.Ms() - _syncHbT > 2000)
            {
                _syncHbT = DialogHeadFollow.Ms();
                Log.LogInfo(string.Format("[dialog] sync hook fired inst={0} xr={1}",
                    __instance != null ? __instance.name : "null", IsXrActive()));
            }
            if (__instance == null) return true;
            if (!IsXrActive()) return true; // flat display: vanilla screen-projection owns placement
            // proven per-frame carrier while the dialog rect is alive: pump the
            // follower + un-throttled attach poll from the sync hooks themselves (P6).
            // SuppressVanilla guards recursion: the ORIGINAL SyncToCharacterWorldXR
            // executes natively right after this prefix returns.
            DialogHeadFollow.SuppressVanilla = true;
            try { DialogHeadFollow.Pump(0.016f, "syncXR"); } catch (System.Exception e) { DiagErr("syncPump", e); }
            try { DialogFollowBinder.Poll(); } catch (System.Exception e) { DiagErr("syncPoll", e); }
            DialogHeadFollow.SuppressVanilla = false;

            var rt = ResolveFieldOrProp(__instance.GetType(), __instance, "conversationRect") as RectTransform;
            if (rt == null) { XrPrefixRectLog(__instance, null); return true; } // no rect yet: let vanilla place once
            var comp = AttachDialogFollower(rt, __instance);
            if (comp != null) comp.LastCtrl = __instance;
            // v3.9.20: dedupe the attach log (was every frame while the rect lived: 2609 lines
            // in one 3.9.19 session; the gate log-audit wants attach logs bounded by snap count).
            string aDiag = "[dialog] head-follow attached -> conversationRect " + rt.name + " anchor=" + (comp != null && comp.CharAnchor != null ? comp.CharAnchor.name : "NULL");
            if (aDiag != _lastAttachDiag) { _lastAttachDiag = aDiag; Log.LogInfo(aDiag); }
            // v3.9.20: ONE-SHOT snap (same root cause as the AttachDialogFollower guard: this
            // per-frame re-snap overwrote the SideHug pose with the center park every frame).
            if (comp != null && !comp._snapped) comp.InitializeAndSnap();
            return false; // skip vanilla anchor placement; follower owns the rect
        }

        // v3.9.23: AnimatorManager.FixedUpdate carrier pump (see the patch in init). carrier="anim"
        // shows up in follow lines; FIRST FIRE is logged once so the log gives a definitive
        // verdict on whether this carrier ticks during dialog. Step's 8 ms throttle de-dupes
        // against the sync-hook pump when both fire in the same frame.
        private static bool _animFirst = true;

        private static void AnimTickPost()
        {
            if (_animFirst) { _animFirst = false; Log.LogInfo("[dialog] anim carrier FIRST FIRE (AnimatorManager.FixedUpdate)"); }
            try { DialogHeadFollow.Pump(0.016f, "anim"); } catch (System.Exception e) { DiagErr("anim", e); }
        }

        private static void Diag(object inst, string after)
        {
            try
            {
                if (!_debugOn) return;
                int n = System.Threading.Interlocked.Increment(ref diagCount);
                if (inst == null) return;
                bool log = n <= 200;
                if (!log) return;
                string info = "DIAG #" + n + " out=[" + (after ?? "NULL").Replace("\n", "\\n").Replace("\r", "\\r") + "]";
                Log.LogInfo(info);
            }
            catch { }
        }
    }
}