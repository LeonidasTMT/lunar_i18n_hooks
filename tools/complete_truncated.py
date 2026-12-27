# -*- coding: utf-8 -*-
"""Complete truncated catalog keys from the decrypted bundle source literals.

For every catalog key that is a strict prefix of a longer source literal with a
small-tail signature (<=4 chars, or newline + <=4), set the owning unit line's
raw to the FULL source literal (newlines normalized to \n; the runtime auto-
aliases \r\n) and tag provenance 'completed-from-source'. EN is preserved as-is
(decorative-tail EN nuances left to QC). Idempotent: keys already equal to a
fuller literal are skipped.
"""
import UnityPy, glob, io, sys, json, os
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

CAT = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt"
UD = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\management\harness\project\units"
BUNDLES = glob.glob(r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\decrypted\*.bundle")

def walk(o):
    if isinstance(o, str):
        yield o
    elif isinstance(o, (list, tuple)):
        for v in o:
            yield from walk(v)
    elif isinstance(o, dict):
        for v in o.values():
            yield from walk(v)

lit = set()
for f in BUNDLES:
    try:
        env = UnityPy.load(f)
    except Exception:
        continue
    for obj in env.objects:
        try:
            tree = obj.read_typetree()
        except Exception:
            continue
        for s in walk(tree):
            if len(s) > 1:
                lit.add(s.replace("\r\n", "\n"))

def unesc(s):
    return s.replace("\\n", "\n").replace("\\r", "\r")

fixes = []
for line in io.open(CAT, encoding="utf-8"):
    p = line.rstrip("\n").split("\t")
    if len(p) < 2:
        continue
    jp = unesc(p[0])
    for sl in lit:
        if len(sl) > len(jp) and sl.startswith(jp):
            cont = sl[len(jp):]
            if len(cont) <= 4 or (cont.startswith("\n") and len(cont) <= 5):
                fixes.append((jp, sl))
            break
print("candidates:", len(fixes))

done = 0
for f in glob.glob(os.path.join(UD, "*.json")):
    d = json.load(io.open(f, encoding="utf-8"))
    changed = False
    for lid, ln in d["lines"].items():
        raw = ln.get("raw") or ""
        for jp, sl in fixes:
            if raw.replace("\r\n", "\n") == jp:
                ln["raw"] = sl
                note = ln.get("provenance_note") or ""
                if "completed-from-source" not in note:
                    ln["provenance_note"] = (note + " | completed-from-source (tail was in literal)").strip(" |")
                changed = True
                done += 1
                print("COMPLETED", lid, "@", os.path.basename(f), "::", sl[:52].replace("\n", "\\n"))
                break
    if changed:
        json.dump(d, io.open(f, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
print("completed lines:", done)