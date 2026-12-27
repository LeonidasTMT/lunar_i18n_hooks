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
        print("no ties found - pool_recovered placement is stable")
    for lid, best, bs in moves:
        ln = rec["lines"].pop(lid)
        rec["line_order"] = [x for x in rec["line_order"] if x != lid]
        tgt = units[best]
        nraw = norm(ln.get("raw") or "")
        multi = "\n" in nraw
        # locate the canonical line(s) in the target that carry this content
        canon = None
        for olid, oln in tgt["lines"].items():
            oraw = norm(oln.get("raw") or "")
            if not oraw:
                continue
            if multi:
                segs = [s for s in nraw.split("\n") if s.strip()]
                if all(any(s == o or s in o or o in s for o in [oraw]) for s in segs) or oraw in nraw or nraw in oraw:
                    canon = (olid, oln)
            else:
                if nraw in oraw or oraw in nraw or any(
                        s and (s in oraw or oraw in s) for s in nraw.split("\n")):
                    canon = (olid, oln)
                    break
        others = [n for n, s in scores.items() if s >= 2.0 and n != best]
        if multi and canon is None:
            # genuine composed block not present as a single line: keep as entry
            nl = lid if lid not in tgt["lines"] else lid + "_c"
            if nl != lid:
                ln["line_id"] = nl
            if others:
                note = ln.get("provenance_note") or ""
                tag = "prov:multi-scene|also-in=" + ",".join(others)
                if "multi-scene" not in note:
                    ln["provenance_note"] = (note + " | " + tag).strip(" |")
            tgt["lines"][nl] = ln
            tgt["line_order"].append(nl)
            print(f"MOVE {lid} -> {best} (composed block, score {bs})")
        else:
            # content already extracted elsewhere: drop the import, update canonical
            # tr/ed only if the canonical line needs it (empty EN)
            if canon is not None:
                olid, oln = canon
                upd = []
                for f in ("tr", "ed"):
                    if not (oln.get(f) or "").strip() and (ln.get(f) or "").strip():
                        oln[f] = ln[f]
                        upd.append(f)
                if upd:
                    oln["provenance_note"] = ((oln.get("provenance_note") or "") +
                                              f" | updated-from={lid}({'+'.join(upd)})").strip(" |")
                    print(f"UPDATE {olid} @ {best} <- {lid} ({'+'.join(upd)})")
            print(f"DROP {lid} (already extracted in {best}" +
                  (f" + {','.join(others)}" if others else "") + ")")
    save(os.path.join(UNITS_DIR, RECOVERED), rec)
    for name in {b for _, b, _ in moves}:
        save(os.path.join(UNITS_DIR, name), units[name])
    print(f"done: {len(moves)} resolved, {len(rec['lines'])} remain in recovered")

    # ---- pass 3: purge redundant single-line imports (LN-9xxx) ----
    # a 9xxx line goes away when another line in the SAME unit already carries
    # the content (exact dupe, or the 9xxx raw is a proper substring of it).
    # multi-line composed blocks are kept (needed as render keys).
    for name, d in units.items():
        drop = set()
        lids = list(d["lines"].keys())
        for lid in lids:
            if not lid.startswith("LN-9"):
                continue
            ln = d["lines"][lid]
            nraw = norm(ln.get("raw") or "")
            if not nraw.strip() or "\n" in nraw:
                continue
            for olid in lids:
                if olid == lid:
                    continue
                oraw = norm(d["lines"][olid].get("raw") or "")
                if oraw and (nraw == oraw or nraw in oraw):
                    drop.add(lid)
                    break
        if drop:
            for lid in drop:
                d["lines"].pop(lid)
                d["line_order"] = [x for x in d["line_order"] if x != lid]
                print(f"PURGE {lid} @ {name} (already carried by unit line)")
            save(os.path.join(UNITS_DIR, name), d)

    # ---- pass 2: multi-scene backfill for EVERY line, everywhere ----
    # a line whose normalized text appears (segment or substring) in another
    # unit gets prov:multi-scene|also-in=<units> so reuse is visible, not hidden
    touched = set()
    for name, d in units.items():
        for lid, ln in d["lines"].items():
            nraw = norm(ln.get("raw") or "")
            if not nraw.strip():
                continue
            seen = set()
            for oname, od in units.items():
                if oname == name:
                    continue
                for oln in od["lines"].values():
                    oraw = norm(oln.get("raw") or "")
                    if not oraw:
                        continue
                    if nraw in oraw or oraw in nraw or any(
                            s and (s == oraw or s in oraw or oraw in s)
                            for s in segments(nraw)):
                        seen.add(oname.replace(".json", ""))
                        break
            if seen:
                note = ln.get("provenance_note") or ""
                tag = "prov:multi-scene|also-in=" + ",".join(sorted(seen))
                if "multi-scene" not in note:
                    ln["provenance_note"] = (note + " | " + tag).strip(" |")
                    touched.add(name)
    for name in touched:
        save(os.path.join(UNITS_DIR, name), units[name])
    print(f"pass2: multi-scene provenance added to {len(touched)} unit files")

if __name__ == "__main__":
    main()