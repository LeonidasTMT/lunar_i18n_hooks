#!/usr/bin/env python3
"""Trace one or more LN ids (or raw text) through the runtime [stack] telemetry.
Usage: python trace_ln.py LN-0041 LN-0032 ["some text"]
Joins LN -> EN text via 04. translations/master/lines.tsv, then greps the live
LogOutput.log [stack] lines for that content and prints slot state
(lp / d / an / adj / sd / v). d~0.9 = welded+visible; big d = stranded."""
import re, sys, os

HOOKS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LINES = r"C:/Users/User/Desktop/Docker_Containers/lunar_i18n/04. translations/master/lines.tsv"
LOG = r"C:/Users/User/Desktop/Docker_Containers/Lunar/BepInEx/LogOutput.log"

def load():
    jp_en = {}
    try:
        for ln in open(LINES, encoding="utf-8"):
            parts = ln.rstrip("\n").split("\t")
            if len(parts) >= 4:
                m = re.search(r"(LN-\d+)", parts[3])
                if m:
                    jp_en[m.group(1)] = (parts[0], parts[1])
    except OSError:
        pass
    return jp_en

def main():
    args = sys.argv[1:] or ["LN-0041"]
    jp_en = load()
    stacks = []
    try:
        for ln in open(LOG, encoding="utf-8", errors="replace"):
            if "[stack]" in ln:
                stacks.append(ln.strip())
    except OSError:
        print("no log"); return
    last = stacks[-40:]
    for a in args:
        if a in jp_en:
            jp, en = jp_en[a]
            needles = [en, jp]
        else:
            needles = [a]
        print(f"== {a} == EN: {needles[0][:60]!r}")
        hits = 0
        for sl in last:
            for nd in needles:
                if nd and nd[:40] in sl:
                    print("  ", sl[:230]); hits += 1; break
        if not hits:
            print("   (no [stack] slot carries this text - line never spawned as a popup slot in the recent window)")
        # latest vis context
    for sl in last[-2:]:
        pass
    try:
        for ln in list(open(LOG, encoding="utf-8", errors="replace"))[-400:]:
            if "[dist]" in ln:
                ctx = ln.strip()
        print("ctx:", ctx[:160] if 'ctx' in dir() else "no [dist]")
    except Exception:
        pass

if __name__ == "__main__":
    main()