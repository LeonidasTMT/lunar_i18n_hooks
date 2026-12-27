# -*- coding: utf-8 -*-
"""Deterministic pairs rebuild: dashboard units are the source of truth.

FINAL_pairs.txt = dashboard-derived keys (src=dash:<unit>:<lid>)
                + curated extras not present on any dashboard (src=extra),
                  kept verbatim in catalog/EXTRA_pairs.txt for traceability.

Newlines/tabs are re-escaped to literal \\n / \\t so the file stays TSV;
the runtime loader unescapes both sides.
"""
import json, glob, io, os, sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
UNITS = os.path.join(ROOT, "management", "harness", "project", "units")
CAT   = os.path.join(ROOT, "catalog")
NL, LNL = chr(10), chr(92) + "n"
TB, LTB = chr(9), chr(92) + "t"

def esc(s):  return s.replace(TB, LTB).replace(NL, LNL)
def unesc(s): return s.replace(LTB, TB).replace(LNL, NL)

def load_pairs(path):
    out = []
    if os.path.exists(path):
        for ln in io.open(path, encoding="utf-8"):
            ln = ln.rstrip(NL)
            if not ln.strip(): continue
            p = ln.split(TB)
            if len(p) >= 2: out.append((unesc(p[0]), p[1], p[2] if len(p) > 2 else "D", p[3] if len(p) > 3 else ""))
    return out

def main():
    dash = []          # (jp_unescaped, en_unescaped, src)
    seen = set()
    for f in sorted(glob.glob(os.path.join(UNITS, "scn_*.json"))) + sorted(glob.glob(os.path.join(UNITS, "pool_*.json"))):
        d = json.load(io.open(f, encoding="utf-8"))
        uid = d.get("unit_id", os.path.basename(f))
        for lid in d.get("line_order", []):
            l = d["lines"].get(lid)
            if not l: continue
            raw = (l.get("raw") or "").strip(" \t\r\n")  # keep U+3000: it is a meaningful runtime char
            if not raw: continue
            en = (l.get("tr") or l.get("ed") or "").strip(" \t\r\n")
            if not en: continue
            seen.add(raw)
            dash.append((raw, en, "dash:%s:%s" % (uid, lid)))  # one pair per dashboard line, dups included

    old = load_pairs(os.path.join(CAT, "FINAL_pairs.txt"))
    extras = [(jp, en, st, "extra") for (jp, en, st, src) in old
              if jp not in seen and not src.startswith("dash:")
              and not st.startswith("dash:") and st != "extra"
              and not jp.startswith("\\n") and not jp.startswith("\\r")]
    # de-dupe extras by jp
    ux = set(); ex = []
    for e in extras:
        if e[0] in ux: continue
        ux.add(e[0]); ex.append(e)

    lines = []
    allpairs = []
    for jp, en, src in dash:
        lines.append("%s\t%s\tD\t%s" % (esc(jp), esc(en), src))
        allpairs.append((jp, en, src))
    for jp, en, st, src in ex:
        lines.append("%s\t%s\t%s\t%s" % (esc(jp), esc(en), st or "D", src))
        allpairs.append((jp, en, src))
    io.open(os.path.join(CAT, "FINAL_pairs.txt"), "w", encoding="utf-8", newline=NL).write(NL.join(lines) + NL)

    # ---- consistency gate: duplicate divergence + placeholder integrity ----
    import re as _re
    groups = {}
    for jp, en, src in allpairs:
        groups.setdefault(jp, []).append((en, src))
    ph = _re.compile(r"\{\d+\}|%\w")
    flags = []
    for jp, occ in groups.items():
        if len(occ) > 1 and len(set(e for e, _ in occ)) > 1:
            flags.append("FLAG-DIVERGE\t%s\t%s" % (
                jp.replace(NL, LNL).replace(TB, LTB),
                " | ".join("%s => %s" % (s, e.replace(NL, LNL)[:44]) for e, s in occ)))
        if ph.findall(jp) != ph.findall(occ[0][0]):
            flags.append("FLAG-PLACEHOLDER\t%s\t%s" % (
                jp.replace(NL, LNL).replace(TB, LTB), occ[0][0].replace(NL, LNL)[:60]))
    io.open(os.path.join(CAT, "consistency_flags.txt"), "w", encoding="utf-8", newline=NL).write(
        NL.join(flags) + (NL if flags else ""))
    div = sum(1 for f in flags if f.startswith("FLAG-DIVERGE"))
    phm = sum(1 for f in flags if f.startswith("FLAG-PLACEHOLDER"))
    reuse = sum(1 for jp, occ in groups.items() if len(occ) > 1 and len(set(e for e, _ in occ)) == 1)
    print("consistency: route-reuse OK=%d | DIVERGE=%d | placeholder-mismatch=%d -> catalog/consistency_flags.txt"
          % (reuse, div, phm))

    # ---- runtime_seen side-file (rec#7: per-key runtime observation flag) ----
    corpus_path = os.path.join(ROOT, "work", "runtime_corpus.txt")
    corpus_ns = set()
    if os.path.exists(corpus_path):
        # corpus is append-mixed across eras: try UTF-8 strict per line, fall back cp932
        with open(corpus_path, "rb") as fb:
            for raw in fb:
                try:
                    ln = raw.decode("utf-8")
                except UnicodeDecodeError:
                    try:
                        ln = raw.decode("cp932", errors="replace")
                    except Exception:
                        continue
                ln = unesc(ln.rstrip("\r\n"))
                corpus_ns.add(_re.sub(r"\s+", "", ln))
    seen_lines = []
    hits = 0
    for jp, en, src in allpairs:
        seen = 1 if _re.sub(r"\s+", "", jp) in corpus_ns else 0
        hits += seen
        seen_lines.append("%s\t%d\t%s" % (esc(jp), seen, src))
    io.open(os.path.join(CAT, "runtime_seen.tsv"), "w", encoding="utf-8", newline=NL).write(
        NL.join(seen_lines) + NL)
    print("runtime_seen.tsv: %d/%d keys observed in runtime corpus" % (hits, len(allpairs)))

    # ---- category report (rec#7: finer dialogue/UI/system categorisation) ----
    UI_WORDS = ("めいん", "かすたむ", "せってい", "プレイ", "オプション", "コスプレ", "ぐらふぃっく",
                "おーでぃお", "もどる", "チャプター", "うら", "でばっぐ", "スロット", "ON推奨",
                "DLC未導入", "テキスト自動送り", "度/秒", "例: ", "スタンダート", "下着持ち帰り")
    SYS_PAT = _re.compile(r"\[Encrypter\]|スマホ配信|XR|モード|{\d}|%\w|ロード|ビルド|マニフェスト")
    cat_counts = {"dialogue": 0, "ui": 0, "system": 0}
    cat_lines = []
    for jp, en, src in allpairs:
        if SYS_PAT.search(jp):
            tag = "system"
        elif any(w in jp for w in UI_WORDS) or (len(jp) <= 6 and not any(c in jp for c in "かねよ吗?？！!。")):
            tag = "ui"
        else:
            tag = "dialogue"
        cat_counts[tag] += 1
        cat_lines.append("%s\t%s\t%s" % (esc(jp), tag, src))
    io.open(os.path.join(CAT, "category_report.txt"), "w", encoding="utf-8", newline=NL).write(
        NL.join(cat_lines) + NL)
    print("category_report.txt: %s" % cat_counts)
    if div and "--strict" in sys.argv:
        print("STRICT: divergent duplicate groups present — failing.")
        sys.exit(1)

    # traceability side-file: the curated extras only
    elines = ["%s\t%s\t%s" % (esc(jp), esc(en), st or "D") for (jp, en, st, src) in ex]
    io.open(os.path.join(CAT, "EXTRA_pairs.txt"), "w", encoding="utf-8", newline=NL).write(NL.join(elines) + NL)

    print("dashboard-derived: %d | extras kept: %d | total: %d" % (len(dash), len(ex), len(lines)))

if __name__ == "__main__":
    main()