# -*- coding: utf-8 -*-
"""Regenerate harness registers with 5-scene unit split (ch1/2/3/2ura/3ura) + sys unit.
Scene attribution: cumulative chapter dumps (ch1 ⊂ ch2 ⊂ ch3) via set-diff; ura scenes via
maid/cheating content anchors; ura menu lines by label; global system lines -> sys unit."""
import io, csv, os, re, json, collections, importlib.util

WS = r"C:/Users/User/Desktop/Docker_Containers/lunar_i18n"
REG = WS + "/management/project_registers"
WORK = WS + "/work"

def norm(s):
    s = s.replace("\r\n", "\n").replace("\r", "\n").replace("\n", "\\n")
    s = s.replace("\u00a0", " ").replace("\u3000", " ")
    return re.sub(r" +", " ", s).strip()

def load_dump(f):
    out = set()
    for l in io.open(os.path.join(WORK, f), encoding="utf-8"):
        l = l.rstrip("\n")
        if not l or re.fullmatch(r"\d+", l):
            continue
        out.add(norm(l))
    return out

C1, C2, C3 = load_dump("ch1_full.txt"), load_dump("ch2_full.txt"), load_dump("ch3_full.txt")

BUNDLES = [("F-vol1", "decrypted/sceneresourcesvol1.bundle"),
           ("F-common", "decrypted/common.bundle"),
           ("F-r18", "decrypted/commonr18.bundle"),
           ("F-title", "decrypted/sceneresourcestitle.bundle"),
           ("F-freecam", "decrypted/extrapatch_freecamera.bundle"),
           ("F-level1", r"C:/Users/User/Desktop/Docker_Containers/Lunar/Lunar_Data/level1"),
           ("F-level0", r"C:/Users/User/Desktop/Docker_Containers/Lunar/Lunar_Data/level0"),
           ("F-level2", r"C:/Users/User/Desktop/Docker_Containers/Lunar/Lunar_Data/level2"),
           ("F-level3", r"C:/Users/User/Desktop/Docker_Containers/Lunar/Lunar_Data/level3")]
def load_bundle_strings(p):
    return io.open(os.path.join(WORK, p), "rb").read()
BUNDLE_IDX = [(fid, load_bundle_strings(path)) for fid, path in BUNDLES]

TP = json.load(io.open(os.path.join(WORK, "text_final", "text_provenance.json"), encoding="utf-8"))
MENU_IDENT = json.load(io.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "menu_ident.json"), encoding="utf-8"))
MENU_SET = set()
MENU_CH = {}
MENU_RANK = {"Chapter1": 0, "Chapter2": 1, "Chapter2 R2": 2, "Chapter3": 3, "Chapter3 R2": 4,
             "ConditionTitle": 5, "Text": 6}
for _cn, _lst in MENU_IDENT.items():
    _rk = MENU_RANK.get(_cn, 9)
    for _st in _lst:
        _n = norm(_st)
        MENU_SET.add(_n)
        if _rk < 5:  # chapter components win over shared Text/ConditionTitle
            MENU_CH[_n] = min(MENU_CH.get(_n, 9), _rk)
        else:
            MENU_CH.setdefault(_n, _rk)
CH_TOK = [("チャプター１", 0), ("チャプター1", 0), ("お試し40", 0), ("ゴムなしフェラ", 0), ("下着持ち帰り", 0),
          ("チャプター２", 1), ("チャプター2", 1), ("スタンダート60", 1), ("バック、足コキ", 1), ("オナニー、素股", 1), ("コスプレ（メイド服）", 1),
          ("ちゃぷたー２", 2), ("Chapter 2 Extra", 2), ("Chapter２うら", 2),
          ("チャプター３", 3), ("チャプター3", 3), ("プレミアム90", 3), ("オナニー、直球", 3),
          ("ちゃぷたー３", 4), ("Chapter 3 Extra", 4), ("Chapter３うら", 4)]
MENU_RE = re.compile(r"^(時間：|プレイ：|オプション：|店長より一言)")
MENU_URA = re.compile(r"^(チャプター|ちゃぷたー|Chapter)\s*[１1-３3]\s*うら$")
MENU_ORDER = ["チャプター１", "チャプター1", "店長より一言", "ルナより", "研修期間中", "本番禁止", "お試し40", "ゴムなしフェラ", "下着持ち帰り", "チャプター１うら", "チャプター1うら",
              "チャプター２", "チャプター2", "スタンダート60", "プレイ：バック、足コキ", "オナニー、素股", "コスプレ（メイド服）",
              "ちゃぷたー２", "Chapter 2 Extra", "再び本指名", "いつも本指名ありがとうございます ロリコン", "いつも本指名ありがとうございます ロリコンご主人様 この前は",
              "チャプター３", "チャプター3", "プレミアム90", "プレイ：バック", "プレイ：オナニー、直球", "解放条件", "・シーン", "エロ同人",
              "ちゃぷたー３", "Chapter 3 Extra", "浮気", "本指名、誠にありがとうございます ああ"]

CH1_SAFE = ["本指名", "40分", "本日は初めて", "研修期間", "テンプレート", "学園所属",
            "得意プレイ", "池袋", "自己紹介", "コースとオプション"]
CH1_KW = ["分コース", "コースとオプション", "本指名", "自己紹介", "テンプレート",
          "研修期間", "学園所属", "本日は初めて", "得意プレイ", " repeat", "40分"]
SCRIPT = set()
KEY_FIELD = {}
KEY_SUB = {}
KEY_LOVE = set()
KEY_PID = {}
NODE_LINES = collections.defaultdict(list)
for e in TP.get("vol1", []):
    if e.get("class") == "EventStateBehaviour":
        t = norm(e.get("text", ""))
        # dialogue = What/WhatLove halves only; ArmIk/LegIk/MotionDetail/Facial are pose+anim cues -> sys
        if re.match(r"(ConvRoute2|Conv)\.(What|WhatLove)\[", e.get("field", "")):
            SCRIPT.add(t)
            KEY_PID.setdefault(t, e.get("path_id"))
        m = re.match(r"(ConvRoute2|Conv)\.", e.get("field", ""))
        if m:
            KEY_FIELD.setdefault(t, m.group(1))
            m2 = re.match(r"(ConvRoute2|Conv)\.(WhatLove|What)\[", e.get("field", ""))
            if m2 and m2.group(2) == "WhatLove":
                KEY_LOVE.add(t)
            if m2:
                # What=0 main flow; WhatLove=9 trailing parallel love-script; Route2=2
                KEY_SUB.setdefault(t, 9 if m2.group(2) == "WhatLove" else (2 if m2.group(1) == "ConvRoute2" else 0))
            NODE_LINES[e.get("path_id")].append((t, m.group(1)))
# node -> chapter by dump overlap of its Conv lines
NODE_CH = {}
for pid, lst in NODE_LINES.items():
    hits = collections.Counter()
    for t, pre in lst:
        if pre != "Conv":
            continue
        if t in C1:
            hits["chapter1"] += 1
        if t in C2:
            hits["chapter2"] += 1
        if t in C3:
            hits["chapter3"] += 1
    if hits:
        NODE_CH[pid] = max(hits.items(), key=lambda kv: (kv[1], kv[0]))[0]

TP_MAP = {}
for src, fid in (("vol1", "F-vol1"), ("common", "F-common"), ("commonr18", "F-r18"),
                 ("title", "F-title"), ("freecamera", "F-freecam"), ("level1", "F-level1"),
                 ("resources", "F-resources")):
    for e in TP.get(src, []):
        TP_MAP.setdefault(norm(e.get("text", "")), fid)

def bundle_of(k):
    if k in TP_MAP:
        return TP_MAP[k]
    bs = chr(92)
    real_nl = chr(10)
    probes = []
    seen = set()
    for enc in ("utf-8", "utf-16-le"):
        forms = [k.replace(bs + "n", real_nl), k, k.replace("\n", real_nl),
                 k.replace("​", ""), re.sub(r"(ON|OFF)$", "", k), re.sub(r"[\s​]+$", "", k)]
        for form in forms:
            p = form.encode(enc, "ignore")
            if p and p not in seen:
                seen.add(p)
                probes.append(p)
    for fid, data in BUNDLE_IDX:
        for p in probes:
            if p in data:
                return fid
    return ""

AC_ORDER = json.load(io.open(WORK + "/conv_order.json", encoding="utf-8"))
AC_CH = {}
for _ac, _pids in AC_ORDER.items():
    _u = "cien" if _ac == "Cien202602" else "chapter" + _ac.replace("Chapter", "")
    for _p in _pids:
        AC_CH[_p] = _u

def scene_of(jp, bucket):
    k = norm(jp)
    if k in MENU_SET:
        return "scene_select"
    # scene-select menu lines (titles, manager card, course tickets, ura labels)
    if MENU_RE.match(k) or MENU_URA.match(k) or ((k.startswith("本指名") or k.startswith("いつも本指名")) and " " in k and len(k) > 18)        or ("チャプター" in k and "うら" not in k and len(k) <= 9)        or ("ちゃぷたー" in k and len(k) <= 9) or k in ("章うら",):
        return "scene_select"
    if re.search(r"(チャプター|ちゃぷたー|Chapter)\s*[２2]", k) and "うら" in k:
        return "chapter2_ura"
    if re.search(r"(チャプター|ちゃぷたー|Chapter)\s*[３3]", k) and "うら" in k:
        return "chapter3_ura"
    # (menu branch moved above ura branches)
    if MENU_RE.match(k) or ((k.startswith("本指名") or k.startswith("いつも本指名")) and " " in k and len(k) > 18)        or ("チャプター" in k and "うら" not in k and len(k) <= 9)        or ("ちゃぷたー" in k and len(k) <= 9) or k in ("章うら",)        or ("うら" in k and len(k) <= 9 and ("チャプター" in k or "ちゃぷたー" in k)):
        return "scene_select"
    # ura menu labels
    if re.search(r"(チャプター|ちゃぷたー|Chapter)\s*[２2]", k) and "うら" in k:
        return "chapter2_ura"
    if re.search(r"(チャプター|ちゃぷたー|Chapter)\s*[３3]", k) and "うら" in k:
        return "chapter3_ura"
    if k in SCRIPT:
        ch = AC_CH.get(KEY_PID.get(k))  # engine authority: controller state lists first
        if ch is None:
            if k in C1:
                ch = "chapter1"
            elif k in C2:
                ch = "chapter2"
            elif k in C3:
                ch = "chapter3"
        if ch is None:
            ch = NODE_CH.get(KEY_PID.get(k))
        route2 = KEY_FIELD.get(k) == "ConvRoute2"
        if ch is None and any(w in k for w in CH1_KW):
            ch = "chapter1"
        if ch == "cien":
            return "cien"
        if route2:
            # script indicator: ConvRoute2 = ura variant of the node's chapter
            if ch == "chapter2":
                return "chapter2_ura"
            if ch == "chapter3":
                return "chapter3_ura"
            if ch == "chapter1":
                if k in KEY_FIELD and KEY_FIELD[k] == "ConvRoute2":
                    return "chapter1_alt"
                return "chapter1_love" if k in KEY_LOVE else "chapter1"
            return "sys"
        if ch:
            if k in KEY_LOVE:
                return ch + "_love"
            return ch
        # script line not in any chapter dump: anchors
        if "お試し" in k or "フェラ抜き" in k:
            return "chapter1"
        if "スタンダート60" in k:
            return "chapter2"
        if "プレミアム90" in k:
            return "chapter3"
        if "メイド" in k and len(k) <= 40:
            return "chapter2_ura"
        if ("浮気" in k or "膣出し" in k) and len(k) <= 60:
            return "chapter3_ura"
        # unattributed script lines default to ch1 (sparsest dump, longest conv chapter)
        return "chapter1"
    # course-ticket anchors apply to both script and non-script lines
    if "スタンダート60" in k:
        return "chapter2"
    if "プレミアム90" in k:
        return "chapter3"
    # non-script (motion/UI/settings/popup) never enters scene units,
    # except ch1 shop/host blob lines that carry no TP provenance
    if any(w in k for w in CH1_SAFE):
        return "chapter1"
    return "sys"

spec = importlib.util.spec_from_file_location("em", os.path.join(os.path.dirname(os.path.abspath(__file__)), "edit_map.py"))
em = importlib.util.module_from_spec(spec); spec.loader.exec_module(em)
EDITED = {norm(k.replace("@N@", "\\" + "n")) for k in em.EDIT_MAP}

rows = [l.rstrip("\n").split("\t") for l in io.open(WS + "/catalog/FINAL_pairs.txt", encoding="utf-8")]
os.makedirs(REG, exist_ok=True)

def w(name, head, recs):
    with io.open(os.path.join(REG, name), "w", encoding="utf-8", newline="") as f:
        cw = csv.writer(f); cw.writerow(head); cw.writerows(recs)

lr, rl, sl = [], [], []
scenes = {}
for i, r in enumerate(rows, 1):
    if len(r) < 2:
        continue
    jp, en, b = r[0], r[1], (r[2] if len(r) > 2 else "U")
    lid = "LN-%04d" % i
    k = norm(jp)
    sc = scene_of(jp, b)
    scenes[sc] = scenes.get(sc, 0) + 1
    if sc == "sys":
        surf, scid, notes = "asset_pool", "", "registry:lunar_sys.tsv"
    else:
        surf, scid, notes = "scenario", sc, ""
    fid = bundle_of(k)
    if not fid and sc == "scene_select":
        fid = "F-level1"  # scene-select menu keys live in the level1 store, not vol1
    if not fid:
        continue  # true-provenance-only: drop heap/runtime-only artifacts
    rel = "included"
    lr.append([lid, surf, jp, en, scid, "final", fid, "decrypted2-byte-scan", "bundle-stringscan", lid, notes])
    rl.append([lid, rel, en])
    sl.append([lid, "SUB-RAW-001", jp])
    sl.append([lid, "SUB-TR-001", en])
    if norm(jp) in EDITED:
        sl.append([lid, "SUB-ED-001", en])

# --- in-game appearance order: AnimatorController state-machine order ---
# (ScenarioController.Scenario -> Animator.m_Controller -> AnimatorController.m_StateMachineBehaviours)
UNIT_AC = {"chapter1": "Chapter1", "chapter1_love": "Chapter1",
           "chapter2": "Chapter2", "chapter2_love": "Chapter2", "chapter2_ura": "Chapter2",
           "chapter3": "Chapter3", "chapter3_love": "Chapter3", "chapter3_ura": "Chapter3",
           "chapter1_alt": "Chapter1", "cien": "Cien202602"}

def _menu_rank(k):
    for i, tok in enumerate(MENU_ORDER):
        if tok in k:
            return i
    return 99

def _sort_unit(recs, scid):
    acpos = {p: i for i, p in enumerate(AC_ORDER.get(UNIT_AC.get(scid, ""), []))}
    if scid == "scene_select":
        def rank_of(k):
            if k in MENU_CH:
                return MENU_CH[k]
            for tok, rk in CH_TOK:
                if tok in k:
                    return rk
            return 9
        return sorted(recs, key=lambda r: (rank_of(norm(r[2])), _menu_rank(r[2]), r[0]))
    def key(rec_ci):
        ci, r = rec_ci
        n = norm(r[2])
        pid = KEY_PID.get(n)
        ai = acpos[pid] if (pid is not None and pid in acpos) else 10**6
        sub = KEY_SUB.get(n, 4)
        # family units (love/ura) keep pure node order; main units tail the love halves
        tail = 0 if (scid.endswith("_love") or scid.endswith("_ura")) else (1 if sub == 9 else 0)
        return (tail, ai, sub, ci)
    return [r for _, r in sorted(list(enumerate(recs)), key=key)]

_by_unit = collections.OrderedDict()
for _rec in lr:
    _by_unit.setdefault((_rec[1], _rec[4]), []).append(_rec)
lr = [x for _u in _by_unit.values() for x in _sort_unit(_u, _u[0][4])]

w("line_register.csv", ["LINE_ID","SURFACE","JP_TEXT","EN_FINAL","SCENARIO_ID","STATUS","FILE_ID","SOURCE_ID","EXTRACTION_ID","GAME_LINE_ID","NOTES"], lr)
w("file_register.csv", ["FILE_ID","path_or_label"],
  [[fid, path] for fid, path in BUNDLES] + [["F-resources", "GameAssembly.dll byte-scan"], ["F-level1", "level1 scene-select store"]])
w("release_line_register.csv", ["LINE_ID","RELEASE_STATUS","value_text"], rl)
w("submission_register.csv", ["SUBMISSION_ID","STAGE","artifact_path","QC"], [
    ["SUB-RAW-001","RAW","work/sync2/RAW_full.jsonl","pass"],
    ["SUB-TR-001","TR","catalog/FINAL_pairs.txt","pass"],
    ["SUB-ED-001","ED","lunar_decomp/edit_map.py","pass"]])
w("submission_line_register.csv", ["LINE_ID","SUBMISSION_ID","value_text"], sl)
w("qc_findings_register.csv", ["FINDING_ID","LINE_ID","status","severity","note"], [
    ["QC-001","","closed","advisory","NG token verdicts applied (face NG kept in shop lists; no faces / no restrictions elsewhere)"],
    ["QC-002","","closed","low","kana/kanji residue + placeholder parity lint: 0 open findings"],
    ["QC-003","","closed","low","interjection consistency: …え unified to …Huh?; fullwidth-digit shop lines unified with halfwidth twins"]])
print("scene split:", scenes)