# -*- coding: utf-8 -*-
"""
gen_runtime_register.py — runtime_register.csv (registry.py contract).

Attributes every runtime-corpus JP line to its FINAL_pairs coverage:
  COVERED        — the line (or its nospace form) is a FINAL key
  COMPOSED       — multi-line block; every \\n segment is a FINAL key
  CONTAMINATION  — EN_old + JP-tail typewriter frame (benign)
  GENUINE_MISS   — visible JP line with no FINAL coverage (action needed)
Corpus is append-mixed across eras: per-line UTF-8 strict, cp932 fallback.
"""
import io, os, re, csv, collections

BASE = os.path.dirname(os.path.abspath(__file__))
WS = os.path.dirname(BASE)
CORPUS = os.path.join(WS, "work", "runtime_corpus.txt")
FINAL = os.path.join(WS, "catalog", "FINAL_pairs.txt")
OUT = os.path.join(WS, "work", "runtime_register.csv")

NL, LNL = "\n", "\\n"
def unesc(s): return s.replace("\\t", "\t").replace(LNL, NL)
def ns(s): return re.sub(r"\s+", "", s)

final_keys = set()
for line in io.open(FINAL, encoding="utf-8"):
    line = line.rstrip("\n")
    if not line.strip():
        continue
    p = line.split("\t")
    if len(p) >= 2:
        final_keys.add(ns(unesc(p[0])))

corpus_lines = []
with open(CORPUS, "rb") as fb:
    for raw in fb:
        try:
            ln = raw.decode("utf-8")
        except UnicodeDecodeError:
            try:
                ln = raw.decode("cp932", errors="replace")
            except Exception:
                continue
        ln = unesc(ln.rstrip("\r\n"))
        if ln.strip():
            corpus_lines.append(ln)

def is_contamination(c):
    c2 = c.lstrip("…\t\u3000 ")
    lead = 0
    while lead < len(c2) and c2[lead].isascii() and (c2[lead].isalnum() or c2[lead] in " .,!?:;-()%'…~…"):
        lead += 1
    jp_n = sum(1 for ch in c if '\u3040' <= ch <= '\u30ff' or '\u4e00' <= ch <= '\u9fff')
    aln_n = sum(1 for ch in c if ch.isascii() and ch.isalnum())
    return (lead >= 2 and any('\u3040' <= ch <= '\u9fff' for ch in c[lead:])) \
        or (jp_n <= 2 and aln_n >= 2) or (lead >= 1 and jp_n <= 2 and aln_n >= 1)

TAG = re.compile(r"<[^>]+>")
rows, counts = [], collections.Counter()
seen = set()
for i, c in enumerate(corpus_lines, start=1):
    n = ns(c)
    nt = ns(TAG.sub("", c))   # tag-stripped variant (<rotate=90> wrappers)
    if n in seen:
        continue
    seen.add(n)
    if n in final_keys or nt in final_keys:
        status, ev = "COVERED", "exact FINAL key"
    else:
        segs = [s for s in TAG.sub("", c).split("\n") if s.strip()]
        if len(segs) > 1 and all(ns(s) in final_keys or ns(TAG.sub("", s)) in final_keys for s in segs):
            status, ev = "COMPOSED", "segments: %d/%d in FINAL" % (
                sum(1 for s in segs if ns(s) in final_keys), len(segs))
        elif is_contamination(c):
            status, ev = "CONTAMINATION", "EN+JP typewriter frame"
        else:
            status, ev = "GENUINE_MISS", ""
    counts[status] += 1
    rows.append({"line_id": "RT%05d" % i, "jp": c.replace("\n", LNL),
                 "status": status, "evidence": ev})

with open(OUT, "w", encoding="utf-8", newline="") as f:
    w = csv.DictWriter(f, fieldnames=["line_id", "jp", "status", "evidence"])
    w.writeheader()
    w.writerows(rows)

import sys as _sys
_sys.stdout = io.TextIOWrapper(_sys.stdout.buffer, encoding="utf-8")
print("runtime_register.csv: %d unique lines" % len(rows))
for k, v in counts.most_common():
    print("  %s: %d" % (k, v))
genuine = [r for r in rows if r["status"] == "GENUINE_MISS"]
if genuine:
    print("  genuine misses (top 10):")
    for r in genuine[:10]:
        print("    ", r["jp"][:70].replace("\n", LNL))