# -*- coding: utf-8 -*-
"""Deterministic provenance documentation for EVERY catalog line.

For each unit line, resolve its raw against deterministic sources and record a
canonical provenance reference on the line + in a register CSV:

  bundle   : exact source literal in work/decrypted/*.bundle (UnityPy type-tree
             path recorded, e.g. sceneresourcesvol1.bundle|.Conv.What[0])
  scan     : present in catalog/RAW.txt (byte-scan extraction register)
  corpus   : present in work/runtime_corpus.txt (runtime-observed line)
  composed : multi-line block whose segments each resolve to bundle literals
  unresolved: nothing matched (kept loud, never silently accepted)

Idempotent: lines already carrying a source ref keep their historical note and
get the ref appended only once (provdoc: marker).
"""
import UnityPy, glob, io, sys, json, os, csv
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

ROOT = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n"
UD = os.path.join(ROOT, "management", "harness", "project", "units")
REG = os.path.join(ROOT, "management", "project_registers", "provenance_register.csv")
RAW = os.path.join(ROOT, "catalog", "RAW.txt")
CORPUS = os.path.join(ROOT, "work", "runtime_corpus.txt")

def norm(s):
    return s.replace("\r\n", "\n")

# ---- bundle literal -> (bundle, path) map ----
lit_ref = {}
for f in sorted(glob.glob(os.path.join(ROOT, "work", "decrypted", "*.bundle"))):
    bname = os.path.basename(f)
    try:
        env = UnityPy.load(f)
    except Exception:
        continue
    for obj in env.objects:
        try:
            tree = obj.read_typetree()
        except Exception:
            continue
        stack = [((), tree)]
        while stack:
            prefix, o = stack.pop()
            if isinstance(o, str):
                if len(o) > 1:
                    lit_ref.setdefault(norm(o), "%s|%s" % (bname, ".".join(prefix)))
            elif isinstance(o, dict):
                for k, v in o.items():
                    stack.append((prefix + (str(k),), v))
            elif isinstance(o, (list, tuple)):
                for i, v in enumerate(o):
                    stack.append((prefix + ("[%d]" % i,), v))
print("bundle literal refs:", len(lit_ref))

raw_set = set()
if os.path.exists(RAW):
    for l in io.open(RAW, encoding="utf-8", errors="replace"):
        raw_set.add(norm(l.split("\t")[0]))
corp_set = set()
if os.path.exists(CORPUS):
    for l in io.open(CORPUS, encoding="utf-8", errors="replace"):
        corp_set.add(norm(l.rstrip("\n")))
reg_map = {}
REGCSV = os.path.join(ROOT, "management", "project_registers", "line_register.csv")
if os.path.exists(REGCSV):
    for r in csv.DictReader(io.open(REGCSV, encoding="utf-8-sig", errors="replace")):
        lid = (r.get("LINE_ID") or "").strip()
        if lid:
            reg_map[lid] = ((r.get("FILE_ID") or "") + "|" + (r.get("SCENARIO_ID") or "")).strip("|")

# ---- pass 0: deterministic collapse of fragment/segment lines ----
# A goes away when the content is deterministically carried by one longer line:
#   rule A: A declares parent:X in provenance and A is a proper substring of X
#   rule B: A is a proper substring of B, and A resolves to NO independent
#           source literal (bundle exact / RAW exact) => A is a fragment artifact
all_lines = {}
for f in sorted(glob.glob(os.path.join(UD, "*.json"))):
    d = json.load(io.open(f, encoding="utf-8"))
    for lid, ln in d["lines"].items():
        all_lines[lid] = (f, ln)

def is_independent_source(raw):
    return raw in lit_ref or raw in raw_set

collapse = []
for lid, (f, ln) in all_lines.items():
    raw = norm(ln.get("raw") or "")
    if not raw.strip():
        continue
    note = ln.get("provenance_note") or ""
    drop = False
    if "parent:" in note:
        for px in note.split("parent:")[1].split():
            pid = px.split("|")[0].split()[0] if px.split("|")[0].split() else ""
            if pid in all_lines and all_lines[pid][1].get("raw"):
                praw = norm(all_lines[pid][1]["raw"])
                if len(praw) > len(raw) and raw in praw:
                    drop = True
    if not drop and not is_independent_source(raw) and len(raw) >= 4:
        for olid, (of, oln) in all_lines.items():
            oraw = norm(oln.get("raw") or "")
            # only fragment-of-COMPOSED-BLOCK collapses: the superstring must be
            # multi-line (a composed block); single-line superstrings are
            # independent lines that merely contain the child's text
            if olid != lid and len(oraw) > len(raw) and raw in oraw and "\n" in oraw:
                drop = True
                break
    if drop:
        collapse.append((lid, note))
for lid, anote in collapse:
    # merge the fragment's source refs into its declared parent for documentation
    f, ln = all_lines.pop(lid)
    pid = ""
    if "parent:" in anote:
        for px in anote.split("parent:")[1].split():
            t = px.split("|")[0].split()
            if t:
                pid = t[0]
                break
    if pid and pid in all_lines:
        pf, pln = all_lines[pid]
        pnote = pln.get("provenance_note") or ""
        seg = " | collapsed-segment=%s" % (ln.get("raw") or "")[:28].replace("\n", "\\n")
        if "collapsed-segment" not in pnote:
            pln["provenance_note"] = (pnote + seg).strip(" |")
            d0 = json.load(io.open(pf, encoding="utf-8"))
            d0["lines"][pid]["provenance_note"] = pln["provenance_note"]
            json.dump(d0, io.open(pf, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    d = json.load(io.open(f, encoding="utf-8"))
    d["lines"].pop(lid, None)
    d["line_order"] = [x for x in d["line_order"] if x != lid]
    json.dump(d, io.open(f, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
print("collapsed fragments:", len(collapse), collapse[:12])

rows = []
counts = {}
unresolved = []
for f in sorted(glob.glob(os.path.join(UD, "*.json"))):
    d = json.load(io.open(f, encoding="utf-8"))
    changed = False
    for lid in d["line_order"]:
        ln = d["lines"].get(lid) or {}
        raw = norm(ln.get("raw") or "")
        note = ln.get("provenance_note") or ""
        kind, ref = None, ""
        if raw in lit_ref:
            kind, ref = "bundle", lit_ref[raw]
        else:
            segs = [s for s in raw.split("\n") if s.strip()]
            if len(segs) > 1 and all(s in lit_ref for s in segs):
                kind = "composed"
                ref = ";".join(lit_ref[s] for s in segs)
            elif raw in raw_set:
                kind, ref = "scan", "catalog/RAW.txt"
            elif raw in corp_set:
                kind, ref = "corpus", "work/runtime_corpus.txt"
            elif lid in reg_map:
                kind, ref = "register", reg_map[lid]
            elif raw.startswith("<"):
                kind, ref = "unity-inspector", "inspector-string"
        if not kind and note:
            if "prov:vol1" in note or "prov:bundle" in note:
                kind, ref = "bundle-alt", "hash-prov"
            elif "byte:" in note:
                kind, ref = "byte-scan", note.split("byte:")[1].split()[0][:24]
        if kind:
            counts[kind] = counts.get(kind, 0) + 1
            if "provdoc:" not in note:
                ln["provenance_note"] = (note + " | provdoc:%s=%s" % (kind, ref)).strip(" |")
                changed = True
        else:
            counts["unresolved"] = counts.get("unresolved", 0) + 1
            unresolved.append((lid, raw[:40]))
        rows.append([lid, os.path.basename(f), raw[:60].replace("\n", "\\n"),
                     kind or "UNRESOLVED", ref, note[:120].replace("\n", "\\n")])
    if changed:
        json.dump(d, io.open(f, "w", encoding="utf-8"), ensure_ascii=False, indent=1)

with io.open(REG, "w", encoding="utf-8", newline="") as fh:
    w = csv.writer(fh)
    w.writerow(["LINE_ID", "UNIT", "RAW_HEAD", "PROV_KIND", "SOURCE_REF", "NOTE_HEAD"])
    w.writerows(rows)
print("kinds:", counts)
print("register:", REG)
for lid, r in unresolved[:15]:
    print("  UNRESOLVED", lid, r)