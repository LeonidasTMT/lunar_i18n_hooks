# -*- coding: utf-8 -*-
"""
audit_extraction.py — complete extraction + categorisation audit.

PART A  extraction coverage:
  A1 full re-scan of every registry SOURCES file (incl. the ones
     build_catalog.py did NOT scan: level0, sharedassets0/3,
     globalgamemanagers, GameAssembly.dll)
  A2 drop-rule attribution for every JP run rejected by is_text
  A3 per-source gap analysis (candidates missing from FINAL, by source)
  A4 4-byte (emoji) truncation detection
  A5 il2cpp string literals not in FINAL
  A6 runtime-composed visible lines not in FINAL
  A7 FINAL integrity: mojibake keys, meta-annotation ENs, dupes, empty EN

PART B  categorisation logic review:
  B1 line_register status + drop-rule attribution for X rows
  B2 provenance classification consistency (pool/scn/runtime/love/ura)
  B3 plugin runtime-classification probe battery (HasJp / numeric / etc.)
  B4 format-string & placeholder classification
"""
import re, os, json, collections, csv, sys, io

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

GAME = r"C:/Users/User/Desktop/Docker_Containers/Lunar"
WS   = r"C:/Users/User/Desktop/Docker_Containers/lunar_i18n"
CAT  = os.path.join(WS, "catalog")
WORK = os.path.join(WS, "work")

# ---- build_catalog.py byte pattern + filter (mirrored exactly) ----
pat = re.compile(rb'((?:[\x8e-\x9f][\xa1-\xfe]|[\xe3-\xe9][\x80-\xbf][\x80-\xbf]|[\x20-\x7e]){2,})')
CJK = lambda c: ('\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff'
                 or '\u3000'<=c<='\u303f' or '\uff00'<=c<='\uffef' or c in '「」『』・〜～…―ー・！＂＃＄％＆＇（）＊＋，－．／０１２３４５６７８９：；＜＝＞？＠ＡＢＣＤＥＦＧＨＩＪＫＬＭＮＯＰＱＲＳＴＵＶＷＸＹＺ［］＾＿｀ａｂｃｄｅｆｇｈｉｊｋｌｍｎｏｐｑｒｓｔｕｖｗｘｙｚ｛｜｝～')
def is_text(t):
    has_kana  = any('\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' for c in t)
    has_kanji = any('\u4e00'<=c<='\u9fff' for c in t)
    has_latin = any('A'<=c<='Z' or 'a'<=c<='z' for c in t)
    if not (has_kana or has_kanji): return "no_kana_kanji"
    if not has_kana:
        if has_latin or any(c.isdigit() for c in t): return "pure_kanji_with_latin_digits"
        if len(t) < 2: return "pure_kanji_len1"
        if not all('\u4e00'<=c<='\u9fff' or '\u3000'<=c<='\u303f' or '\uff00'<=c<='\uffef' for c in t):
            return "pure_kanji_non_cjk_chars"
    good = sum(1 for c in t if CJK(c) or c in ' \u3000-・！＂＃＄％＆＇（）＊＋，－．／：；＜＝＞？＠［］＾＿｀｜｛｝～0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz')
    if good/len(t) < 0.75: return "ratio_below_75"
    cjk = sum(1 for c in t if '\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff')
    if cjk/len(t) < 0.34 and len(t) > 6: return "dominance_below_34"
    return None

def has_jp_char(t):
    return any('\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff' for c in t)

# ---- sources: registry.py superset (what SHOULD be covered) ----
SOURCES_ALL = [
    ("Lunar_Data/level0",), ("Lunar_Data/level1",), ("Lunar_Data/level2",), ("Lunar_Data/level3",),
    ("Lunar_Data/resources.assets",),
    ("Lunar_Data/sharedassets0.assets",), ("Lunar_Data/sharedassets1.assets",),
    ("Lunar_Data/sharedassets2.assets",), ("Lunar_Data/sharedassets3.assets",),
    ("Lunar_Data/globalgamemanagers",), ("Lunar_Data/globalgamemanagers.assets",),
    ("Lunar_Data/il2cpp_data/Metadata/global-metadata.dat",),
    ("GameAssembly.dll",),
]
# what build_catalog.py ACTUALLY scanned (narrow list)
SOURCES_CATALOG = {
    "level1","level2","level3","resources.assets","globalgamemanagers.assets",
    "sharedassets1.assets","sharedassets2.assets","global-metadata.dat",
}

def scan(rel):
    p = os.path.join(GAME, rel)
    if not os.path.exists(p): return None
    b = open(p, "rb").read()
    kept, drops = [], collections.Counter()
    drop_samples = collections.defaultdict(list)
    for m in pat.finditer(b):
        try: t = m.group(1).decode("utf-8").strip()
        except Exception: continue
        if len(t) < 2: continue
        if not has_jp_char(t): continue
        r = is_text(t)
        if r is None: kept.append(t)
        else:
            drops[r] += 1
            if len(drop_samples[r]) < 400: drop_samples[r].append(t)
    return kept, drops, drop_samples

# ---- FINAL keys (normalised: literal \n \r escapes -> real) ----
def norm(s):
    return s.replace("\\n", "\n").replace("\\r", "\r").replace("\uFEFF", "").strip()

fin = []
for line in open(os.path.join(CAT, "FINAL_pairs.txt"), encoding="utf-8"):
    line = line.rstrip("\n")
    if not line.strip(): continue
    parts = line.split("\t")
    fin.append(parts)
FINAL_KEYS = set(norm(p[0]) for p in fin if len(p) >= 2)
FINAL_KEYS_NOSPACE = set(re.sub(r"\s+", "", k) for k in FINAL_KEYS)

rep = io.StringIO()
def W(s=""): rep.write(s + "\n")

W("=" * 72)
W("PART A — EXTRACTION COVERAGE AUDIT")
W("=" * 72)
W(f"FINAL pairs: {len(fin)}  unique normalised JP keys: {len(FINAL_KEYS)}")
W()

all_kept, all_drops, drop_samples_all = set(), collections.Counter(), {}
per_source = {}
W("--- A1/A3 per-source scan (is_text-kept JP runs) ---")
for (rel,) in SOURCES_ALL:
    base = rel.split("/")[-1]
    r = scan(rel)
    if r is None:
        W(f"  {rel}: FILE MISSING"); continue
    kept, drops, samples = r
    per_source[base] = set(kept)
    all_kept.update(kept); all_drops.update(drops)
    for k, v in samples.items(): drop_samples_all.setdefault(k, []).extend(v[:3])
    in_cat = base in SOURCES_CATALOG
    W(f"  {rel}: kept={len(kept)} dropped={sum(drops.values())}"
      f"{'  [in build_catalog list]' if in_cat else '  [NOT scanned by build_catalog.py!]'}")
W()

W("--- A2 filter drop attribution (every rejected JP run, by rule) ---")
for rule, n in all_drops.most_common():
    W(f"  {rule}: {n}")
    for s in drop_samples_all.get(rule, [])[:4]:
        W(f"      e.g. {s[:70]!r}")
W()

# A2b: real misclassification candidates among drops — short, JP-majority,
# clean strings (the 'ON推奨' class wrongly killed by pure-kanji+latin rule)
W("--- A2b genuine misclassification candidates (short clean JP dropped) ---")
def clean_jp(t):
    if len(t) > 14: return False
    jp = sum(1 for c in t if '\u3040'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff')
    if jp / len(t) < 0.5: return False
    junk = sum(1 for c in t if ord(c) > 0x4e00 and not ('\u3040'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff') and c not in '々〇〜・「」『』。、！？')
    return junk == 0
cand = []
for rule, samples in drop_samples_all.items():
    for s in samples:
        if clean_jp(s): cand.append((rule, s))
seen_c = set()
for rule, s in cand:
    if s in seen_c: continue
    seen_c.add(s)
    W(f"  [{rule}] {s!r}")
if not cand: W("  (none found in sampled drops)")
W()

# A3: kept candidates missing from FINAL, split by catalog-list coverage
missing = [t for t in all_kept if norm(t) not in FINAL_KEYS
           and re.sub(r"\s+", "", t) not in FINAL_KEYS_NOSPACE]
only_narrow = set()
for base, s in per_source.items():
    if base not in SOURCES_CATALOG:
        for t in s:
            if norm(t) not in FINAL_KEYS and re.sub(r"\s+", "", t) not in FINAL_KEYS_NOSPACE:
                only_narrow.add(t)
W("--- A3 kept-but-untranslated candidates (by class) ---")
ENGINE_PAT = re.compile(
    r"Encrypter|Xr[A-Z]|EmotionParticle|manifest|マニフェスト|アセットバンドル|"
    r"水曜日|月曜日|火曜日|金曜日|土曜日|木曜日|日曜日|星期|九月|八月|七月|六月|五月|四月|三月|"
    r"十月|十一月|十二月|週一|週二|週三|週四|週五|日本円|港元|新台币|韩元|西暦|グレゴリオ|"
    r"特别行政区|衣謂違遺医井亥|日日焼け率时|穳|烪|坶|猘|诮|恡|坸|艞|誘%|"
    r"Local:|World:|Local座標|ComputeBuffer|CharacterController|UIR |Mesh |atlas|"
    r"パーティクル|ラベル\[|パッケージ\[|キーデータ|パスワードマップ|ビルドターゲット|"
    r"ストリーミングロード|メモリロード|非暗号化|ロード中です|アンロード済み")
def classify(t):
    ts = re.sub(r"\s+", "", t)
    if ENGINE_PAT.search(t): return "engine_or_system"
    if re.fullmatch(r"[\d\W_]+", ts): return "numeric_punct_only"
    if len(ts) <= 2: return "very_short"
    if re.search(r"\{0\}|%\w", t): return "format_string"
    if has_jp_char(t) and sum(1 for c in t if has_jp_char(c)) / len(t) < 0.4: return "jp_minority"
    return "player_visible_candidate"
cls = collections.Counter(classify(t) for t in missing)
for k, n in cls.most_common(): W(f"  {k}: {n}")
W(f"  TOTAL kept-but-untranslated: {len(missing)}")
W(f"  of which ONLY in sources build_catalog.py never scanned: {len(only_narrow)}")
W()
W("  samples per class (player_visible_candidate first — real miss candidates):")
for k in ("player_visible_candidate", "format_string", "numeric_punct_only", "very_short", "jp_minority", "engine_or_system"):
    ex = [t for t in missing if classify(t) == k][:10]
    if ex:
        W(f"   [{k}]")
        for t in ex: W(f"      {t[:80]!r}")
W()

# A4 emoji truncation
W("--- A4 4-byte (emoji) truncation detection ---")
emoji_lines = 0; emoji_samples = []
for (rel,) in SOURCES_ALL:
    p = os.path.join(GAME, rel)
    if not os.path.exists(p): continue
    b = open(p, "rb").read()
    for m in re.finditer(rb'[\xf0-\xf4][\x80-\xbf]{3}', b):
        i = m.start()
        # a JP run ending exactly at the emoji byte => line was truncated at emoji
        j = i
        while j > 0 and (0x20 <= b[j-1] <= 0x7e or 0x80 <= b[j-1] <= 0xbf or 0xe0 <= b[j-1] <= 0xef):
            j -= 1
        if i - j >= 3:
            try: pre = b[j:i].decode("utf-8")
            except Exception: continue
            if has_jp_char(pre):
                emoji_lines += 1
                if len(emoji_samples) < 8: emoji_samples.append((rel, pre[:50]))
W(f"  JP runs truncated at a 4-byte emoji char: {emoji_lines}")
for rel, s in emoji_samples: W(f"      {rel}: {s!r}")
in_fin = sum(1 for _, s in emoji_samples if norm(s) in FINAL_KEYS)
W(f"  (samples found in FINAL: {in_fin})")
W()

# A5 il2cpp literals
W("--- A5 il2cpp string literals (stringliteral.json) not in FINAL ---")
try:
    lits = json.load(open(r"C:/Users/User/Desktop/Docker_Containers/Lunar_VR_Work/dump_full/stringliteral.json", encoding="utf-8"))
    lit_jp = [l["value"] for l in lits if has_jp_char(l.get("value", ""))]
    lit_missing = [v for v in lit_jp if norm(v) not in FINAL_KEYS
                   and re.sub(r"\s+", "", v) not in FINAL_KEYS_NOSPACE]
    W(f"  JP literals total: {len(lit_jp)}  not in FINAL: {len(lit_missing)}")
    for v in lit_missing[:12]: W(f"      {v[:80]!r}")
except Exception as e:
    W(f"  (stringliteral.json unreadable: {e})")
W()

# A6 runtime-composed lines
W("--- A6 runtime corpus lines not in FINAL and not fragments of FINAL keys ---")
TAG = re.compile(r"<[^>]+>")
def norm2(s):
    # tag-strip + CRLF collapse so runtime-wrapped/composed lines compare fairly
    return TAG.sub("", norm(s)).replace("\r\n", "\n").replace("\r", "\n").strip()
FINAL_NORM2 = set(norm2(k) for k in FINAL_KEYS)
FINAL_NOSPACE2 = set(re.sub(r"\s+", "", k) for k in FINAL_NORM2)
corpus = [norm2(l) for l in open(os.path.join(WORK, "runtime_corpus.txt"), encoding="utf-8")]
corpus = [c for c in corpus if c and has_jp_char(c) and not set(c) <= set("-–—")]
def is_fragment(c):
    cc = re.sub(r"\s+", "", c)
    return any(cc in k for k in FINAL_NOSPACE2) if len(cc) > 2 else True
rt_missing = [c for c in dict.fromkeys(corpus) if c not in FINAL_NORM2
              and re.sub(r"\s+", "", c) not in FINAL_NOSPACE2 and not is_fragment(c)]
# sub-classify: composed (every \n segment in FINAL) / contamination (EN+JP mix) / genuine
composed, contamination, genuine = [], [], []
for c in rt_missing:
    segs = [s for s in c.split("\n") if s.strip()]
    if segs and all(re.sub(r"\s+", "", s) in FINAL_NOSPACE2 for s in segs):
        composed.append(c); continue
    # contamination: long ASCII/EN lead (>=8) with JP only after it (EN_old+JP tail)
    c2 = c.lstrip("…	　 ")
    lead = 0
    while lead < len(c2) and (c2[lead].isascii() and (c2[lead].isalnum() or c2[lead] in " .,!?:;-()%'…~…")):
        lead += 1
    jp_n = sum(1 for ch in c if has_jp_char(ch))
    aln_n = sum(1 for ch in c if ch.isascii() and ch.isalnum())
    if (lead >= 2 and has_jp_char(c[lead:])) or (jp_n <= 2 and aln_n >= 2) or (lead >= 1 and jp_n <= 2 and aln_n >= 1):
        contamination.append(c); continue
    genuine.append(c)
W(f"  unique JP corpus lines: {len(set(corpus))}  unaccounted (tags+CRLF stripped): {len(rt_missing)}")
W(f"    runtime-composed (every segment in FINAL — covered): {len(composed)}")
W(f"    contamination frames (EN+JP typewriter mix): {len(contamination)}")
W(f"    GENUINE miss candidates: {len(genuine)}")
for c in genuine[:25]: W(f"      {c[:80]!r}")
W()

# A7 FINAL integrity
W("--- A7 FINAL integrity ---")
mojibake = re.compile(r'[\uFFFD]|(?:[ŁłɃƒĥǉ̌ǒ]{3,})')
meta_en, dupes, empty_en = [], [], 0
seen = collections.Counter()
for p in fin:
    if len(p) < 2: continue
    jp, en = norm(p[0]), p[1]
    seen[jp] += 1
    if not en.strip(): empty_en += 1
    if en.strip().startswith("(") and ("multi-line" in en or "covered" in en): meta_en.append((jp, en))
W(f"  empty EN: {empty_en}")
W(f"  meta-annotation ENs (placeholder text shipped as translation): {len(meta_en)}")
for jp, en in meta_en[:6]: W(f"      JP: {jp[:50]!r}  EN: {en[:50]!r}")
dk = [k for k, n in seen.items() if n > 1]
W(f"  duplicate JP keys: {len(dk)}")
for k in dk[:8]: W(f"      {k[:70]!r}  (x{seen[k]})")
mb = [norm(p[0]) for p in fin if len(p) >= 1 and (mojibake.search(p[0]) or re.search(r'[\ue000-\uf8ff]', p[0]))]
W(f"  mojibake/PUA-corrupted JP keys: {len(mb)}")
for k in mb[:8]: W(f"      {k[:70]!r}")
# A8: half-width katakana (FF66-FF9F) — HasJp misses these at runtime
hw = [k for k in FINAL_KEYS if any('\uff66' <= c <= '\uff9f' for c in k)]
hw_cand = [t for t in all_kept if any('\uff66' <= c <= '\uff9f' for c in t)]
W(f"  half-width-katakana FINAL keys (HasJp=false -> never translated at runtime): {len(hw)}")
for k in hw[:6]: W(f"      {k[:70]!r}")
W(f"  half-width-katakana extraction candidates overall: {len(hw_cand)}")
W()
# A9: confirmed concrete misses (known-suspect strings)
W("--- A9 concrete suspect check (present in assets but not FINAL) ---")
for s in ["フリーモード撮影を開始しますか", "ON推奨", "スロット1", "水曜日", "日本円"]:
    W(f"  {s!r}: in FINAL={s in FINAL_KEYS}")
W()

W("=" * 72)
W("PART B — CATEGORISATION LOGIC REVIEW")
W("=" * 72)

# B1 register
W("--- B1 line_register.csv status + drop attribution ---")
rows = list(csv.DictReader(open(os.path.join(WORK, "line_register.csv"), encoding="utf-8")))
st = collections.Counter(r["status"] for r in rows)
W(f"  rows: {len(rows)}  status: {dict(st)}")
x_drops = collections.Counter()
for r in rows:
    if r["status"] == "X":
        rr = is_text(r["jp"]) or "kept_but_not_promoted"
        x_drops[rr] += 1
for k, n in x_drops.most_common(): W(f"  X rows by rule: {k} = {n}")
miss_rows = [r for r in rows if r["status"] == "MISSING"]
miss_cls = collections.Counter(classify(r["jp"]) for r in miss_rows)
W(f"  MISSING rows by class: {dict(miss_cls)}")
for r in miss_rows[:10]:
    W(f"      [{classify(r['jp'])}] {r['jp'][:60]!r}  src={r['src']}")
W()

# B2 provenance consistency
W("--- B2 provenance classification consistency ---")
seg2 = collections.Counter(); seg3 = collections.Counter()
pool_with_ch, scn_no_log = 0, 0
for p in fin:
    if len(p) < 4: continue
    prov = p[3]
    a = prov.split(":")
    seg2[a[1] if len(a) > 1 else "?"] += 1
    seg3[a[2] if len(a) > 2 else "?"] += 1
W(f"  pool/scn: {dict(seg2)}")
W(f"  3rd segment: {dict(seg3.most_common(12))}")
# scn-classified lines that also appear in runtime corpus (should they be 'runtime'?)
corpus_set = set(re.sub(r"\s+", "", c) for c in corpus)
scn_in_runtime = 0
for p in fin:
    if len(p) >= 4 and p[3].split(":")[1:2] == ["scn"]:
        if re.sub(r"\s+", "", norm(p[0])) in corpus_set: scn_in_runtime += 1
W(f"  scn-classified lines observed in runtime corpus: {scn_in_runtime} (classify vs log_seen cross-check)")
W()

# B3 plugin probe battery
W("--- B3 plugin runtime-classification probe battery ---")
def plugin_hasjp(s):
    return any(0x3040 <= ord(c) <= 0x30FF or 0x4E00 <= ord(c) <= 0x9FFF for c in s)
def plugin_is_numeric(s):
    return bool(s) and all(c in "0123456789.%/ -" for c in s)
probes = ["？", "！", "…", "……", "♡", "💕", "OK", "100%", "12:34", "HP", "VR",
          "ｶﾅ", "〇", "々", "〜", "・…", "0", "N/A", "R18", "SEX", "は？", "♪",
          "フフ", "……N", "第3話", "？！", "！推し", "3年生の"]
for s in probes:
    hj = plugin_hasjp(s)
    nu = plugin_is_numeric(s)
    # final classification outcome
    if not hj: outcome = "scan/corpus path SKIPS (HasJp false); main setter still processes"
    elif nu: outcome = "NUMERIC-SKIP (audit skips; runtime still translates if mapped)"
    elif norm(s) in FINAL_KEYS: outcome = "MAPPED"
    else: outcome = "unmapped -> runtime fallback (exact/prefix/JP)"
    W(f"  {s!r:14} HasJp={hj!s:5} numeric={nu!s:5} -> {outcome}")
W()

# B4 placeholders
W("--- B4 format-string / placeholder classification ---")
ph = re.compile(r"\{\d+\}|%\w")
bad = [(norm(p[0]), p[1]) for p in fin if len(p) >= 2 and ph.findall(p[0])
       and ph.findall(p[0]) != ph.findall(p[1])]
W(f"  FINAL entries with JP placeholders but mismatched EN placeholders: {len(bad)}")
for jp, en in bad[:8]: W(f"      JP: {jp[:55]!r}  EN: {en[:45]!r}")
ph_keys = [norm(p[0]) for p in fin if len(p) >= 1 and ph.findall(p[0])]
W(f"  FINAL entries containing placeholders at all: {len(ph_keys)}")
W()

out = rep.getvalue()
open(os.path.join(WORK, "audit_extraction_report.txt"), "w", encoding="utf-8").write(out)
print(out)