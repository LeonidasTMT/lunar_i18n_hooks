# -*- coding: utf-8 -*-
import re
PAIRS = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt"
MAP = {}
def put(k, v):
    if k not in MAP: MAP[k] = v
for line in open(PAIRS, encoding="utf-8"):
    line = line.rstrip("\n")
    if not line.strip(): continue
    p = line.split("\t")
    if len(p) < 2: continue
    jp = p[0].replace("\\n", "\n")
    en = re.sub(r"\t[UDSE](?=\n|$)", "", p[1]).replace("\\n", "\n")
    put(jp, en)
    if "\n" in jp: put(jp.replace("\n", "\r\n"), en)
    if jp.startswith("…") or jp.startswith("…"):
        a = jp.lstrip("…" + "…")
        if len(a) > 1:
            put(a, en)
            if "\n" in a: put(a.replace("\n", "\r\n"), en)

def bpk(s):
    best = None
    for k, v in MAP.items():
        if v and v.startswith("…"): continue
        if len(k) > len(s) and k.startswith(s) and (best is None or len(k) < len(best) or (len(k) == len(best) and k < best)): best = k
    if best: return best
    for k in MAP:
        if len(k) > len(s) and k.startswith(s) and (best is None or len(k) < len(best) or (len(k) == len(best) and k < best)): best = k
    return best

def prop(key, s):
    en = MAP.get(key)
    if en is None or not s: return None
    n = max(1, min(len(en), round(len(s) * len(en) / len(key))))
    if n >= len(en): return en
    snap = -1
    for d in range(14):
        if snap >= 0: break
        for t in (n + d, n - d):
            if 0 < t <= len(en) and en[t-1] == " ": snap = t; break
    if snap > 0: n = snap
    return en[:n]

def mono(prev, nxt):
    if not prev or not nxt: return nxt
    i, m = 0, min(len(prev), len(nxt))
    while i < m and prev[i] == nxt[i]: i += 1
    if i >= len(prev): return nxt
    if i < 2: return prev
    if nxt[i-1] != " ":
        sp = nxt.rfind(" ", 0, min(i, len(nxt)-1) + 1)
        if sp > 2: i = sp
    return nxt[:min(i, len(nxt))]

def sim(line, exp, label):
    lastSet = lastJp = lastKey = None
    frames = [line[:i] for i in range(1, len(line)+1)] + [line, line]
    for cand in frames:
        if lastSet is None:
            if exp and len(exp) > len(cand) and exp.startswith(cand):
                pref = prop(exp, cand); out = pref or cand; lastJp = cand; lastKey = exp; lastSet = out; continue
            en = MAP.get(cand)
            if en is not None: out = en; lastJp = cand; lastKey = cand
            else:
                bk = bpk(cand); lastKey = bk
                pref = prop(bk, cand) if bk else None
                out = pref if pref is not None else cand
                if pref is not None: lastJp = cand
            lastSet = out; continue
        app = cand[len(lastJp):] if cand.startswith(lastJp) else None
        if app is None: lastSet = cand; lastJp = cand; continue
        candidate = lastJp + app
        if exp and exp.startswith(candidate):
            ek = candidate if (candidate in MAP and exp not in MAP) else exp
            rekey = lastKey is not None and ek is not None and lastKey != ek
            pref = prop(ek, candidate)
            out = pref if rekey else mono(lastSet, pref)
            lastKey = ek; lastJp = candidate; lastSet = out; continue
        exact = candidate in MAP; longer = bpk(candidate)
        if longer:
            out = mono(lastSet, prop(longer, candidate)); lastJp = candidate; lastKey = longer; lastSet = out
        elif exact:
            out = MAP[candidate]; lastJp = candidate; lastKey = candidate; lastSet = out
        else:
            pinned = lastKey and len(candidate) <= len(lastKey) and lastKey.startswith(candidate)
            prevKey = lastKey
            if not pinned: lastKey = bpk(candidate)
            if lastKey:
                repin = prevKey is not None and lastKey != prevKey
                pp = prop(lastKey, candidate)
                out = pp if repin else mono(lastSet, pp)
                if out is None: out = lastSet
                lastJp = candidate; lastSet = out
    ok = lastSet == MAP.get(line)
    print(("[PASS] " if ok else "[FAIL] ") + label)
    print("   final:", repr(lastSet))
    print("   want :", repr(MAP.get(line)))

A = "…もういいでしょう\n始めますよ\nマスター"
B = "本日は40分お試しのフェラ抜きコースです。"
print("A in map:", A in MAP, "| B in map:", B in MAP)
sim(A, A, "LINE_A in-node (identity)")
sim(B, B, "LINE_B in-node (identity)")
sim(B, None, "LINE_B no identity (worst case)")