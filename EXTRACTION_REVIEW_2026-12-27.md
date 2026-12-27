# EXTRACTION & CATEGORISATION REVIEW — 2026-12-27

Complete two-part audit (`work/audit_extraction.py` → `audit_extraction_report.txt`).
Sources scanned: ALL 13 registry SOURCES incl. the 5 `build_catalog.py` never read.

---

## PART A — EXTRACTION COVERAGE

### A1. Source coverage gap (the structural find)
`build_catalog.py` scanned only 8 files. `registry.py`'s SOURCES list (the intended
contract) has 13. **Never scanned:** `level0`, `sharedassets0.assets`,
`sharedassets3.assets`, `globalgamemanagers` (plain), `GameAssembly.dll`.
Result: **62 of 136 kept-but-untranslated candidates exist ONLY in those 5 files**
(GameAssembly.dll alone keeps 62 JP runs).

### A2. Filter drop attribution (every rejected JP run, by rule)
| rule | drops | verdict |
|---|---|---|
| pure_kanji_with_latin_digits | 20 142 | mostly binary noise, but kills REAL UI: **ON推奨, DLC未導入** |
| pure_kanji_non_cjk_chars | 8 708 | mostly noise, but kills REAL UI: **度/秒, 例: 肌、胸、髪** |
| dominance_below_34 | 56 | engine error blobs — correctly dropped |
| ratio_below_75 | 15 | JIS kana tables — correctly dropped |

### A3. Kept-but-untranslated: 136 total
- engine_or_system: 50 (Encrypter/culture-tables/JP-kanji-order tables — fine to skip)
- very_short: 24 (Unity date-table fragments 週一/九月/上午… — engine locale)
- format_string: 5 (mostly Encrypter/XR system messages)
- **player_visible_candidate: 55**, incl. confirmed real misses:
  - UI/system: フリーモード撮影を開始しますか / ON推奨 / DLC未導入 / 度/秒 /
    例: 肌、胸、髪 / スロット1 / せーぶ/せーぶふぁいる.es3 / テキスト自動送り
  - dialogue: 童貞相手なんかに気持ちよくなんかなってませんが /
    この前はよくもやってくれましたね / 下着持ち帰り、記念撮影 /
    スタンダート60分コース
- numeric_punct_only: 1 (゛゜) / jp_minority: 1

### A4. Emoji (4-byte) truncation: **0** — no gap in this build.

### A5. il2cpp literals: 158 JP literals, 142 not in FINAL — almost all
Encrypter/XrPass/EmotionParticle engine errors (not player-visible). No action.

### A6. Runtime corpus (2 173 unique JP lines):
- 1 707 contamination frames (EN_old+JP typewriter mix — old-Monotonic signature, benign)
- 3 runtime-composed multi-line (every segment in FINAL — covered)
- **36 genuine miss candidates**, incl.:
  - composed multi-line: 汚いです。\n気持ち悪いです。\n消毒してください。 /
    何をおっしゃっているのか理解しかねます。 / リリィちゃんカワイイ\nうっ！… /
    4 long 本指名 thank-you compositions (segments missing)
  - スロット1, …袋… family (1-2 root lines)

### A7. FINAL integrity (1 420 pairs / 1 411 keys):
- empty EN: 0
- **meta-annotation ENs: 4** — EN literally "(multi-line, per-line covered)"
  (dead keys: multi-line JP never matches a single-frame string, but they are
  misleading and would display if ever matched)
- **duplicate JP keys: 5** (んあっ…♡ ×3, あうぅぅぅ…♡ ×3, ふう ×3,
  んん…んあ…♡ ×3, ロリコン変態ご主人様 ×2) — all with IDENTICAL EN
  (benign; dedupe recommended)
- mojibake/PUA keys: 0 by PUA regex — but the **Encrypter shift-JIS mis-decode
  family** exists (flagged via B4 placeholder check, e.g. ǉ̌f[ĥpĎP[Whu{0}v…)
- half-width katakana: 0 in candidates AND FINAL — HasJp blind spot theoretical only

---

## PART B — CATEGORISATION LOGIC

### B1. line_register.csv (1 705 rows): X=823 / FINAL=681 / MISSING=201
X rows by rule: pure_kanji_with_latin_digits 540, pure_kanji_non_cjk 193,
**kept_but_not_promoted 24** (passed is_text but never promoted — promotion gap,
investigate), pure_kanji_len1 23, no_kana_kanji 23, dominance 16, ratio 4.
MISSING rows: jp_minority 113 (binary noise), likely_dialogue 36 (metadata
offset fragments), format_string 23, very_short 16, numeric 13.
Note: register covers only 681 FINAL rows vs 1 420 pairs — register itself is
INCOMPLETE relative to FINAL (built from a narrower run).

### B2. Provenance classification: pool 898 / scn 522;
3rd segment: runtime 643, lunar_sys 255, chapter1/2/3 (+_love/_ura/_alt), scene_select.
13 scn-classified lines observed in runtime corpus — "scn" tag describes the
SOURCE file, not runtime reuse; a per-key `runtime_seen` flag would classify more
precisely. `runtime_register.csv` (intended by registry.py for composed pairs)
was **never generated** — composed lines are unattributable.

### B3. Plugin runtime classification battery:
- HasJp = kana 3040-30FF + kanji 4E00-9FFF only. Blind to 〇(3007) 々(3005)
  〜(301C) half-width kana FF66-9F — **no real impact** (0 occurrences in game
  text; those chars always co-occur with kana/kanji in real lines).
- Main setter has NO HasJp gate (only IsNumericText passthrough) → mapped
  punctuation keys (……N etc.) ARE reachable ✓. Scan/corpus paths skip non-JP (fine).
- IsNumericText passthrough ("40"/"0") could in theory skip a numeric-only
  dialogue line — none observed; keep.

### B4. Format strings: 11 FINAL entries carry placeholders; **3 mismatched**
(2 = the meta-annotation ENs, 1 = mojibake Encrypter key). No placeholder
integrity gate exists in build_catalog.

---

## RECOMMENDATIONS (prioritised)
1. **Widen build_catalog SOURCES to the full registry list** (+level0,
   sharedassets0/3, globalgamemanagers, GameAssembly.dll) and re-extract →
   recovers the 62 narrow-source candidates incl. フリーモード撮影…, ON推奨,
   DLC未導入, 度/秒, 例: 肌、胸、髪.
2. **Relax the pure-kanji rule**: allow latin/digits/ASCII-punct when
   len ≤ 10 and JP ratio ≥ 0.6 (recovers ON推奨 / DLC未導入 / 度/秒 / 例: …
   while still rejecting 20k binary runs).
3. **Placeholder integrity gate** in build_catalog: JP {0..n} set must equal EN.
4. **Fix the 4 meta-annotation ENs**: split multi-line keys per line or drop.
5. **Generate runtime_register.csv** (registry.py already designs it) so composed
   multi-line lines are tracked and attributed.
6. **Dedupe the 5 identical-EN keys**; investigate the 24 `kept_but_not_promoted`.
7. Finer categorisation (optional): per-key runtime_seen flag; tag Unity culture
   tables as non-translatable; split player_visible_candidate into dialogue/UI/system.

---

## IMPLEMENTATION STATUS (2026-12-27, all recommendations executed)

1. **Widened sources** — build_catalog.py now scans all 13 registry files
   (+level0, sharedassets0/3, globalgamemanagers, GameAssembly.dll). RAW rows 384→451.
2. **Relaxed pure-kanji rule** — len<=10 AND >=2 kanji AND kanji ratio>=0.5 keeps
   ON推奨 / DLC未導入 / 度/秒 / 例: 肌、胸、髪 while still rejecting 20k binary runs.
3. **Placeholder gate** — compile_pairs + translate_lunar flag JP/EN {n}-set
   mismatches -> catalog/consistency_flags.txt (3 open: Encrypter/XR system blobs).
4. **Multi-line blocks kept WHOLE** (engine renders 
 as one block — no splitting):
   4 meta-annotation ENs replaced with real multi-line translations preserving the
   
/
 structure (pool_runtime LN-2351/2371/2418/2419).
5. **runtime_register.csv generated** (work/gen_runtime_register.py): 2857 unique
   corpus lines attributed — COVERED / COMPOSED / CONTAMINATION / GENUINE_MISS,
   tag-stripped matching for <rotate=90> wrappers.
6. **Route-reuse duplicates kept** (5 groups, full dialog per scene) +
   catalog_consistency.py gate wired into compile_pairs (DIVERGE flag, --strict).
   Round-2 recovery added 32 rows via units/pool_recovered.json (costume labels,
   free-mode confirm, 4 composed thank-you blocks + manager intro as WHOLE keys,
   scene-clear line de-duplicated against scene_select).
7. **Finer categorisation** — catalog/runtime_seen.tsv (per-key observed flag,
   131/1602) + catalog/category_report.txt (dialogue 1094 / ui 423 / system 85);
   Unity culture tables now bucketed X via is_engine_locale in translate_lunar.

Pipeline state: FINAL_pairs.txt = 1602 pairs (1451 dash + 151 extras),
DIVERGE=0, all duplicate groups consistent, 0 malformed TSV lines.
