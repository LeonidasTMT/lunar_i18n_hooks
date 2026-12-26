using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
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
    [BepInPlugin("lunar.i18n", "Lunar I18n", "2.0.0")]
    public class Plugin : BepInEx.Unity.IL2CPP.BasePlugin
    {
        internal static ManualLogSource Log;
        internal static readonly Dictionary<string, string> Map = new Dictionary<string, string>();
        internal static int hits, misses;

        private const string PairPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt";
        private const string CorpusPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\runtime_corpus.txt";
        private const string MissPath = @"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\untranslated.txt";

        // per-instance state, keyed by GameObject instance id
        private static readonly Dictionary<int, string> LastJp = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> LastSet = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> LastKey = new Dictionary<int, string>();
        private static readonly Dictionary<int, string> PendingExact = new Dictionary<int, string>();
        private static string ExpectedJp;   // full JP of the line the AC just entered (call-time identity)
        private static string ExpectedJpLove;
        private static string ExpectedKey;
        private static readonly HashSet<int> Widened = new HashSet<int>();
        private static readonly object CorpLock = new object();
        private static int diagCount;

        public override void Load()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("LunarI18n");
            LoadPairs();
            var h = new Harmony("lunar.i18n");
            h.Patch(AccessTools.Method(typeof(Text), "set_text"),
                prefix: new HarmonyMethod(typeof(Plugin), nameof(TranslateText)),
                postfix: null);
            h.Patch(AccessTools.Method(typeof(TMP_Text), "set_text"),
                prefix: new HarmonyMethod(typeof(Plugin), nameof(TranslateText)),
                postfix: null);

            // VR dialog lazy head-follow (see DialogHeadFollow.cs / VR_DIALOG_PATCH.md)
            DialogHeadFollow.Distance = Bind("dialog", "dialogDistance", 0.9f, "metres in front of camera").Value;
            DialogHeadFollow.HeightBias = Bind("dialog", "dialogHeightBias", 0.05f, "lift above eye line").Value;
            DialogHeadFollow.FollowK = Bind("dialog", "dialogFollowK", 6f, "exponential damping rate").Value;
            DialogHeadFollow.ConeDeg = Bind("dialog", "dialogConeDeg", 35f, "lazy-follow cone half-angle").Value;
            DialogHeadFollow.PitchBlend = Bind("dialog", "dialogPitchBlend", 0.15f, "0=yaw-only billboard").Value;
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
            }
            // call-time line identity: ScenarioController.OnEventEnter(node) fires the moment
            // a conversation node activates, before the typewriter trims the string
            // VR scene-select debug tap: log hover/click events + pad presence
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
            var btnClick = typeof(UnityEngine.UI.Button).GetMethod("OnPointerClick", dflags2());
            if (btnClick != null) h.Patch(btnClick, prefix: new HarmonyMethod(typeof(Plugin), nameof(VrClickLog)), postfix: null);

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

            var scenType = AccessTools.TypeByName("ScenarioController");
            if (scenType != null)
            {
                var sflags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
                           | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
                var onEnter = scenType.GetMethod("OnEventEnter", sflags);
                if (onEnter != null)
                    h.Patch(onEnter, prefix: new HarmonyMethod(typeof(Plugin), nameof(EventEnterPrefix)), postfix: null);
            }
            Log.LogInfo($"LunarI18n v2 loaded: {Map.Count} pairs");
        }

        private static void LoadPairs()
        {
            if (!File.Exists(PairPath)) { Log.LogWarning("pairs missing: " + PairPath); return; }
            foreach (var line in File.ReadAllLines(PairPath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('\t');
                if (parts.Length < 2) continue;
                var jp = parts[0];
                var en = parts[1];
                en = System.Text.RegularExpressions.Regex.Replace(en, @"\t[UDSE](?=\n|$)", "");
                if (!Map.ContainsKey(jp)) Map[jp] = en;
                // alias without leading ellipsis so prefix matching can't steal
                // What-line frames onto the WhatLove key
                if (jp.StartsWith("…") || jp.StartsWith("…"))
                {
                    var alias = jp.TrimStart('…', '…');
                    if (alias.Length > 1 && !Map.ContainsKey(alias)) Map[alias] = en;
                }
            }
        }

        private static int InstId(object inst)
        {
            try { return ((UnityEngine.Object)inst).GetInstanceID(); } catch { return 0; }
        }

        private static void TranslateText(ref string __0, object __instance)
        {
            if (string.IsNullOrEmpty(__0)) return;
            lock (CorpLock)
            {
                try { File.AppendAllText(CorpusPath, __0.Replace("\n", "\\n").Replace("\r", "\\r") + "\n", Encoding.UTF8); } catch { }
            }

            bool hadRotate = __0.IndexOf("<rotate=") >= 0 || __0.IndexOf("<voffset") >= 0;
            string stripped = StripTags(__0);
            int id = InstId(__instance);
            string lastSet, lastJp, lastKey;
            LastSet.TryGetValue(id, out lastSet);
            LastJp.TryGetValue(id, out lastJp);
            LastKey.TryGetValue(id, out lastKey);

            string result = lastSet ?? stripped;
            try
            {
            if (lastSet != null && lastJp != null)
            {
                string lastStripped = StripTags(lastSet);
                if (stripped.Length >= lastStripped.Length && stripped.StartsWith(lastStripped))
                {
                    // incremental frame: game appended chars onto what we set last
                    string appended = stripped.Substring(lastStripped.Length);
                    string candidate = lastJp + appended;
                    // typing path: a longer key that the candidate still prefixes must win,
                    // so fragment keys (splash-style) can't exact-match mid-render and swap phrasing
                    // call-time identity: if the AC node we just entered still prefixes the
                    // candidate, render that key's EN from frame 0 (correct variant, no guess)
                    string primary = ExpectedJp != null && ExpectedJp.StartsWith(candidate) ? ExpectedJp
                                   : (ExpectedJpLove != null && ExpectedJpLove.StartsWith(candidate) ? ExpectedJpLove : null);
                    if (primary != null)
                    {
                        string ek = Map.ContainsKey(candidate) && !Map.ContainsKey(primary) ? candidate
                                  : (ExpectedKey ?? primary);
                        lastKey = ek;
                        LastKey[id] = ek;
                        result = Monotonic(StripTags(lastSet), ProportionalFromKey(ek, candidate));
                        lastJp = candidate;
                        hits++;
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
                        lastKey = longer;
                        LastKey[id] = longer;
                        result = Monotonic(StripTags(lastSet), ProportionalFromKey(longer, candidate));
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
                        if (!pinnedOk)
                        {
                            lastKey = BestPrefixKey(candidate);
                            if (lastKey != null) LastKey[id] = lastKey;
                        }
                        if (lastKey != null) { result = Monotonic(StripTags(lastSet), ProportionalFromKey(lastKey, candidate)); lastJp = candidate; hits++; }
                        else { result = lastSet; } // over-append garbage: keep last EN, drop JP chars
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
            if (result == null) result = lastSet ?? stripped;
            __0 = result;
            if (++scanCounter % 120 == 0) ScanTexts();
            if (++padCounter % 240 == 0) EnsureVrPads();
            if (++convCounter >= 600) { convCounter = 0; LogConvState(); }
            LastSet[id] = result;
            LastJp[id] = lastJp;
            if (lastKey != null) LastKey[id] = lastKey; else LastKey.Remove(id);
            if (hadRotate && result.IndexOf("<rotate=") < 0) UnrotateAndWiden(__instance);
            Diag(__instance, __0);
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
            foreach (var kv in Map)
            {
                if (kv.Key.Length > s.Length && kv.Key.StartsWith(s)
                    && (bestKey == null || kv.Key.Length < bestKey.Length
                        || (kv.Key.Length == bestKey.Length && string.CompareOrdinal(kv.Key, bestKey) < 0)))
                { bestKey = kv.Key; bestEn = kv.Value; }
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
            int snap = -1;
            for (int d = 0; d < 14 && snap < 0; d++)
                foreach (int t in new[] { n + d, n - d })
                    if (t > 0 && t <= en.Length && en[t - 1] == ' ') { snap = t; break; }
            if (snap > 0) n = snap;
            return en.Substring(0, n);
        }

        private static string FreshTranslate(string stripped, ref string lastJp, ref bool hadRotate, ref string lastKey)
        {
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
        private static void LogMatch(string a, string b)
        {
            _log.Append("IN: ").Append(a.Replace("\n", "\\n")).Append("\nOUT: ").Append(b.Replace("\n", "\\n")).Append("\n---\n");
            if (++_logCount % 10 == 0) FlushLog();
        }
        public static void FlushLog()
        {
            try { System.IO.File.AppendAllText(_logPath, _log.ToString()); _log.Clear(); } catch { }
        }
        private static int scanCounter = 0;
        private static readonly System.Collections.Generic.HashSet<string> _seenText = new System.Collections.Generic.HashSet<string>();
        // baked-label pass: serialized m_text (settings/menu labels) never trips the
        // runtime setters, so sweep live texts and swap any JP hit through the Map
        private static void ScanTexts()
        {
            foreach (var t in UnityEngine.Resources.FindObjectsOfTypeAll<Text>())
            {
                string s = t.text;
                if (string.IsNullOrEmpty(s) || !HasJp(s)) continue;
                string en = MapTranslate(s);
                if (en != null && en != s) t.text = en;
                else if (s.IndexOf('\n') < 0 && _seenText.Add(s)) LogMatch(s, s);
            }
            foreach (var t in UnityEngine.Resources.FindObjectsOfTypeAll<TMPro.TMP_Text>())
            {
                string s = t.text;
                if (string.IsNullOrEmpty(s) || !HasJp(s)) continue;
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

        private static void VrClickLog(object __0, object pe)
        {
            try
            {
                var comp = __0 as UnityEngine.Component;
                var go = (comp != null ? comp.gameObject : null) ?? GetPointerEnter(pe);
                string name = go != null ? FullPath(go.transform) : "?";
                string pad = go != null && go.transform.Find("VRPad") != null ? "pad=Y" : "pad=N";
                Log.LogInfo("[vrdbg] CLICK " + name + " " + pad);
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] clicklog err " + e.Message); }
        }

        private static void VrEnterLog(object __0, object pe)
        {
            try
            {
                var comp = __0 as UnityEngine.Component;
                var go = comp != null ? comp.gameObject : GetPointerEnter(pe);
                if (go != null) Log.LogInfo("[vrdbg] ENTER " + FullPath(go.transform));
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
        private static void LogConvState()
        {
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
                    Log.LogInfo(string.Format("[vrdbg] conv active={0} rect={1} dist={2:F1} canvas={3} xrCam={4}",
                        mb.gameObject.activeInHierarchy, pos, dist,
                        canvas != null ? (canvasOn ? "on" : "off") : "none", cam != null ? "Y" : "N"));
                }
            }
            catch (System.Exception e) { Log.LogWarning("[vrdbg] convstate err " + e.Message); }
        }

        private static void EventEnterPrefix(object eventState)
        {
            try
            {
                bool love = ReadLoveFlag();
                string what = ReadWhatList(eventState, "Conv", false);
                string wlove = ReadWhatList(eventState, "Conv", true);
                string what2 = ReadWhatList(eventState, "ConvRoute2", false);
                string wlove2 = ReadWhatList(eventState, "ConvRoute2", true);
                // love-route scenes: all lines come from the WhatLove half (fairly obvious
                // to the engine via AnimatorManager.Love), so cache that as primary
                ExpectedJp = love ? FirstNonEmpty(wlove, wlove2, what) : FirstNonEmpty(what, what2);
                ExpectedJpLove = FirstNonEmpty(wlove, wlove2);
                ExpectedKey = Map.ContainsKey(ExpectedJp) ? ExpectedJp : null;
            }
            catch { }
        }

        private static string FirstNonEmpty(params string[] s)
        {
            foreach (var x in s) if (!string.IsNullOrEmpty(x)) return x;
            return null;
        }

        private static bool ReadLoveFlag()
        {
            try
            {
                foreach (var mb in UnityEngine.Resources.FindObjectsOfTypeAll<MonoBehaviour>())
                {
                    if (mb == null || mb.GetType().Name != "AnimatorManager") continue;
                    var f = mb.GetType().GetField("Love", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (f == null) continue;
                    if (f.GetValue(mb) is bool b && b) return true;
                }
            }
            catch { }
            return false;
        }

        private static string ReadWhatList(object owner, string fieldName, bool love)
        {
            if (owner == null) return null;
            var fv = owner.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (fv == null) return null;
            var conv = fv.GetValue(owner);
            if (conv == null) return null;
            var fw = conv.GetType().GetField(love ? "WhatLove" : "What",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (fw == null) return null;
            var list = fw.GetValue(conv) as System.Collections.IList;
            if (list != null && list.Count > 0) return list[0] as string;
            return null;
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
                if (par != null && par.localRotation != ident) { par.localRotation = ident; Log.LogInfo("UNROTATE-PARENT go=" + par.name); }
                Log.LogInfo("FLATTEN go=" + tt.gameObject.name + " w=" + rt.rect.width);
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
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        private ConfigEntry<float> Bind(string sect, string key, float def, string desc)
        {
            return Config.Bind(sect, key, def, new ConfigDescription(desc));
        }

        // Prefix on the one-shot XR placement: take over only while an XR camera is live.
        private static bool DialogXrPrefix(Component __instance)
        {
            if (__instance == null) return true;
            // camera-follow owns placement in every display mode (flat included)
            if (__instance.GetComponent<DialogHeadFollow>() == null)
            {
                __instance.gameObject.AddComponent<DialogHeadFollow>();
                Log.LogInfo("[dialog] head-follow attached");
            }
            return false; // skip vanilla anchor placement; follower owns the transform
        }

        private static void Diag(object inst, string after)
        {
            try
            {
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