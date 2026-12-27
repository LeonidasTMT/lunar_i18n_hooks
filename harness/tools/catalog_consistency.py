# -*- coding: utf-8 -*-
"""
catalog_consistency.py — duplicate-key / translation-propagation gate.

Duplicate JP keys are EXPECTED: the same line recurs across scenario routes
(chapterN / chapterN_love / chapterN_ura) and pool/scene_select. Every row must
be kept so each scene's review shows the full dialog, but ALL occurrences of one
JP key must carry ONE canonical EN translation.

Modes:
  check (default) — report every duplicate group, its provenance spread, and any
                    EN divergence; exit 1 if divergent.
  --fix           — propagate the canonical EN (most frequent; tie -> first
                    occurrence in file order) to every divergent occurrence,
                    rewriting FINAL_pairs.txt in place (backup .bak).
"""
import collections, sys, io, os, shutil

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")
BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PATH = os.path.join(BASE, "catalog", "FINAL_pairs.txt")
FIX = "--fix" in sys.argv

rows = []
with open(PATH, encoding="utf-8") as f:
    for i, line in enumerate(f):
        line = line.rstrip("\n")
        if not line.strip():
            continue
        parts = line.split("\t")
        rows.append((i, parts))

groups = collections.OrderedDict()
for i, p in rows:
    if len(p) < 2:
        continue
    groups.setdefault(p[0], []).append((i, p))

dup_groups = {k: v for k, v in groups.items() if len(v) > 1}
print(f"rows: {len(rows)}  unique JP keys: {len(groups)}  duplicate groups: {len(dup_groups)}")

divergent = 0
for jp, occ in dup_groups.items():
    ens = collections.Counter(o[1][1] for o in occ)
    provs = [o[1][3] if len(o[1]) > 3 else "?" for o in occ]
    if len(ens) == 1:
        print(f"  OK   x{len(occ)}  {jp[:34]!r}  EN={occ[0][1][1][:30]!r}  routes={provs}")
        continue
    divergent += 1
    # canonical: most frequent EN; tie -> first occurrence (file order)
    first_line = {}
    for o, p in occ:
        first_line.setdefault(p[1], o)
    canon = sorted(ens.items(), key=lambda kv: (-kv[1], first_line[kv[0]]))[0][0]
    print(f"  DIVERGE x{len(occ)}  {jp[:34]!r}  ENs={dict(ens)} -> canonical {canon!r}")
    for o, p in occ:
        if p[1] != canon:
            print(f"        line {o+1}: {p[1][:40]!r}  ({p[3] if len(p)>3 else '?'})")
            if FIX:
                p[1] = canon

print()
if divergent == 0:
    print("RESULT: all duplicate groups carry identical EN — propagation consistent.")
elif FIX:
    with open(PATH + ".bak", "w", encoding="utf-8") as f:
        for _, p in rows:
            f.write("\t".join(p) + "\n")
    with open(PATH, "w", encoding="utf-8") as f:
        for _, p in rows:
            f.write("\t".join(p) + "\n")
    print(f"RESULT: {divergent} divergent groups normalized to canonical EN; .bak written.")
else:
    print(f"RESULT: {divergent} divergent groups — run with --fix to propagate canonical EN.")
    sys.exit(1)