# -*- coding: utf-8 -*-
"""Truncation sweep: flag catalog keys that are strict prefixes of a longer
source literal in the decrypted bundles (extraction truncated at newline etc.).
Reproducible: UnityPy walk of work/decrypted/*.bundle vs catalog/FINAL_pairs.txt."""
import UnityPy, glob, io, sys, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

CAT = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt"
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
print("source literals:", len(lit))

def unesc(s):
    return s.replace("\\n", "\n").replace("\\r", "\r")

flagged = []
for line in io.open(CAT, encoding="utf-8"):
    p = line.rstrip("\n").split("\t")
    if len(p) < 2:
        continue
    jp = unesc(p[0])
    for sl in lit:
        if len(sl) > len(jp) and sl.startswith(jp):
            cont = sl[len(jp):]
            # truncation signature: small tail, or newline + small tail
            if len(cont) <= 4 or (cont.startswith("\n") and len(cont) <= 5):
                flagged.append((jp, sl))
            break
print("incomplete keys (prefix of longer literal):", len(flagged))
for jp, sl in flagged[:25]:
    print("  KEY:", jp[:44].replace("\n", "\\n"))
    print("  SRC:", sl[:60].replace("\n", "\\n"))