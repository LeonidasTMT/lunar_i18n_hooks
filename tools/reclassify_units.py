# -*- coding: utf-8 -*-
"""Robust unit reclassifier — no manual per-line identification.

For every line in pool_recovered, score every OTHER unit by how much of the
line's content is already represented there:

  exact segment match            +1.0   (segment == unit line raw, newline-normalized)
  substring tie (either direction)+0.5   (segment inside a unit raw, or unit raw inside segment)
  whole-line substring tie       +1.5   (line raw inside a unit raw, or vice versa)

Decision rules (all must hold to move):
  * best score >= 2.0
  * unique argmax (best strictly greater than second best)
  * substring-only whole-line tie requires len(raw) >= 4 (avoid noise ties)
Newline variants (\r\n vs \n) are normalized for matching; the stored raw keeps
its original separators. Idempotent: re-running with no ties changes nothing.
Prints a full decision report so placement is auditable, not guessed.
"""
import json, io, glob, os, re, sys

UNITS_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                         "..", "management", "harness", "project", "units")
RECOVERED = "pool_recovered.json"

def norm(s):
    return s.replace("\r\n", "\n")

def load(p):
    return json.load(io.open(p, encoding="utf-8"))

def save(p, d):
    json.dump(d, io.open(p, "w", encoding="utf-8"), ensure_ascii=False, indent=1)

def segments(raw):
    return [s for s in re.split(r"\r\n|\n", raw) if s.strip()]

def main():
    paths = sorted(glob.glob(os.path.join(UNITS_DIR, "*.json")))
    units = {os.path.basename(p): load(p) for p in paths}
    rec = units[RECOVERED]

    # index other units: normalized raw lists per unit
    idx = {}
    for name, d in units.items():
        if name == RECOVERED:
            continue
        idx[name] = [norm(ln.get("raw") or "") for ln in d["lines"].values()]

    moves = []
    for lid in list(rec["line_order"]):
        raw = rec["lines"][lid].get("raw") or ""
        segs = [norm(s) for s in segments(raw)]
        scores = {}
        for name, raws in idx.items():
            sc = 0.0
            for s in segs:
                if any(s == u for u in raws):
                    sc += 1.0
                elif any(s in u or u in s for u in raws if u):
                    sc += 0.5
            nraw = norm(raw)
            whole = 0.0
            if len(nraw) >= 4 and any(nraw in u or u in nraw for u in raws if u):
                whole = 1.5
            scores[name] = sc + whole
        ranked = sorted(scores.items(), key=lambda kv: -kv[1])
        best, bs = ranked[0]
        second = ranked[1][1] if len(ranked) > 1 else 0.0
        if bs >= 2.0 and bs > second:
            moves.append((lid, best, bs))
        elif bs >= 2.0:
            # tie: prefer the unit owning the TIGHTEST containing parent
            # (smallest parent_len - line_len among raws that contain the line)
            nraw = norm(raw)
            def tightest(name):
                d = None
                for u in idx[name]:
                    if nraw in u:
                        delta = len(u) - len(nraw)
                        if d is None or delta < d:
                            d = delta
                return d if d is not None else 10**6
            tied = [n for n, s in ranked if s == bs]
            best_t = min(tied, key=tightest)
            if tightest(best_t) < 10**6 and tightest(best_t) < min(tightest(n) for n in tied if n != best_t):
                moves.append((lid, best_t, bs))
                print(f"  tie-break {lid}: {best_t} (tightest parent)")

    if not moves:
        print("no ties found — pool_recovered placement is stable")
        return
    for lid, best, bs in moves:
        ln = rec["lines"].pop(lid)
        rec["line_order"] = [x for x in rec["line_order"] if x != lid]
        tgt = units[best]
        nl = lid
        if nl in tgt["lines"]:
            nl = lid + "_c"
            ln["line_id"] = nl
        tgt["lines"][nl] = ln
        tgt["line_order"].append(nl)
        print(f"MOVE {lid} -> {best} (score {bs}) :: {(ln.get('raw') or '')[:38]}")
    save(os.path.join(UNITS_DIR, RECOVERED), rec)
    for name in {b for _, b, _ in moves}:
        save(os.path.join(UNITS_DIR, name), units[name])
    print(f"done: {len(moves)} moved, {len(rec['lines'])} remain in recovered")

if __name__ == "__main__":
    main()