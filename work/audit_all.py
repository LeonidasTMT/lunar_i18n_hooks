# -*- coding: utf-8 -*-
# Exhaustive audit: replay the full typewriter frame sequence for EVERY key in
# FINAL_pairs.txt through the OLD (v2.0.0) and NEW (v2.1.0) render logic and
# classify each line. Output: work/audit_all_report.txt
import re, sys

PAIRS = r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\catalog\FINAL_pairs.txt"
MAP = {}
ORDER = []
def put(k, v):
    if k not in MAP:
        MAP[k] = v
        ORDER.append(k)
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

KEYS = sorted(MAP)

def bpk(s, prefer_non_ellipsis=True):
    best = None
    if prefer_non_ellipsis:
        for k in KEYS:
            v = MAP[k]
            if v and v.startswith("…"): continue
            if len(k) > len(s) and k.startswith(s) and (best is None or len(k) < len(best) or (len(k) == len(best) and k < best)): best = k
        if best: return best
    for k in KEYS:
        if len(k) > len(s) and k.startswith(s) and (best is None or len(k) < len(best) or (len(k) == len(best) and k < best)): best = k
    return best

def prop(key, s, completion_guard):
    en = MAP.get(key)
    if en is None or not s: return None
    n = max(1, min(len(en), round(len(s) * len(en) / len(key))))
    if completion_guard and n >= len(en): return en
    snap = -1
    for d in range(14):
        if snap >= 0: break
        for t in (n + d, n - d):
            if 0 < t <= len(en) and en[t-1] == " ": snap = t; break
    if snap < 0:
        best, bestd = -1, 10**9
        for t in range(1, len(en)):
            a = en[t-1].isascii() and en[t-1].isalpha(); b = en[t].isascii() and en[t].isalpha()
            if a != b:
                d = abs(t - n)
                if d < bestd: bestd, best = d, t
        if best >= 0: n = best
        else: return en
    else:
        n = snap
    return en[:n]

def mono(prev, nxt, extension_fix):
    if not prev or not nxt: return nxt
    i, m = 0, min(len(prev), len(nxt))
    while i < m and prev[i] == nxt[i]: i += 1
    if extension_fix and i >= len(prev): return nxt
    if i < 2: return prev
    if nxt[i-1] != " ":
        sp = nxt.rfind(" ", 0, min(i, len(nxt)-1) + 1)
        if sp > 2: i = sp
    return nxt[:min(i, len(nxt))]

def sim(line, exp, new):
    global pend
    pend = {}
    """new=True -> v2.9 logic (incl. unmapped-identity rule); False -> v2.0.0 logic."""
    # tail-mapping: unmapped identity = catalog core + <=3-char decorative tail
    tailkey = None
    if new and exp and exp not in MAP:
        best = None
        for k in MAP:
            if 2 <= len(k) <= len(exp) and exp.startswith(k) and len(exp) - len(k) <= 3:
                if best is None or len(k) > len(best):
                    best = k
        tailkey = best
    lastSet = lastJp = lastKey = None
    frames = [line[:i] for i in range(1, len(line)+1)] + [line, line]
    for cand in frames:
        if lastSet is None:
            if new and exp and len(exp) > len(cand) and exp.startswith(cand):
                if exp not in MAP:
                    if tailkey:
                        # core+tail identity: render the core key proportionally
                        pref = prop(tailkey, cand, True)
                        out = pref or cand; lastJp = cand; lastKey = tailkey; lastSet = out; continue
                    # expert rule: positively identified but UNMAPPED full line —
                    # never let an unrelated shorter key translate a compatible fragment
                    lastJp = cand; lastKey = None; lastSet = cand; continue
                pref = prop(exp, cand, True)
                out = pref or cand; lastJp = cand; lastKey = exp; lastSet = out; continue
            en = MAP.get(cand)
            if en is not None: out = en; lastJp = cand; lastKey = cand
            else:
                bk = bpk(cand); lastKey = bk
                pref = prop(bk, cand, new) if bk else None
                out = pref if pref is not None else cand
                if pref is not None: lastJp = cand
            lastSet = out; continue
        app = cand[len(lastJp):] if cand.startswith(lastJp) else None
        if app is None: lastSet = cand; lastJp = cand; continue
        candidate = lastJp + app
        # contamination adoption (both versions) — never adopt away from a compatible
        # identity (mirrors the C# ExpectedJp.StartsWith guards)
        compat = bool(exp) and (exp.startswith(candidate) or exp.startswith(app))
        if (candidate not in MAP and bpk(candidate) is None and app not in MAP
                and bpk(app) is None and not compat):
            candidate = app
        if exp and exp.startswith(candidate):
            if exp not in MAP:
                if tailkey:
                    pref = prop(tailkey, candidate, new)
                    out = pref or candidate
                else:
                    # unmapped identity: even a MAPPED intermediate key must not steal the
                    # compatible fragment — stay Japanese until incompatible (expert rule #1)
                    out = candidate
            else:
                ek = exp
                pref = prop(ek, candidate, new)
                if pref is None:
                    out = candidate
                elif new and lastKey is not None and ek is not None and lastKey != ek:
                    out = pref
                else:
                    out = mono(lastSet, pref, new)
            lastKey = ek if exp in MAP else None; lastJp = candidate; lastSet = out; continue
        exact = candidate in MAP; longer = bpk(candidate)
        settled = None
        if exact:
            if pend.get(0) == candidate: settled = MAP[candidate]
            else: pend[0] = candidate
        else: pend.pop(0, None)
        if settled is not None:
            out = settled; lastJp = candidate; lastKey = candidate; lastSet = out
        elif longer:
            rekey2 = new and lastKey is not None and longer != lastKey
            out = prop(longer, candidate, new) if rekey2 else mono(lastSet, prop(longer, candidate, new), new)
            lastJp = candidate; lastKey = longer; lastSet = out
        elif exact:
            out = MAP[candidate]; lastJp = candidate; lastKey = candidate; lastSet = out
        else:
            pinned = lastKey and len(candidate) <= len(lastKey) and lastKey.startswith(candidate)
            prevKey = lastKey
            if not pinned: lastKey = bpk(candidate)
            if lastKey:
                if new and prevKey is not None and lastKey != prevKey:
                    out = prop(lastKey, candidate, new)
                else:
                    out = mono(lastSet, prop(lastKey, candidate, new), new)
                if out is None: out = lastSet
                lastJp = candidate; lastSet = out
    return lastSet

def is_numeric(s):
    return bool(s) and all(c in "0123456789.%/ -" for c in s)

affected, still_broken, fixed = [], [], []
for k in ORDER:
    if is_numeric(k): continue
    want = MAP[k]
    # in-node run (EventEnter identity available)
    old_in = sim(k, k, False)
    new_in = sim(k, k, True)
    cls = []
    if old_in != want: cls.append("OLD-FAIL(in-node)")
    if new_in != want: cls.append("NEW-FAIL(in-node)")
    if cls:
        affected.append((k, want, old_in, new_in, cls))
        if "NEW-FAIL(in-node)" in cls: still_broken.append(k)
        else: fixed.append(k)

rep = open(r"C:\Users\User\Desktop\Docker_Containers\lunar_i18n\work\audit_all_report.txt", "w", encoding="utf-8")
rep.write(f"total keys audited: {len(ORDER)} (numeric skipped)\n")
rep.write(f"lines broken under OLD logic (in-node): {len(affected)}\n")
rep.write(f"  of which fixed by NEW logic: {len(fixed)}\n")
rep.write(f"  still broken under NEW logic: {len(still_broken)}\n\n")
for k, want, old_in, new_in, cls in affected:
    rep.write("== " + " | ".join(cls) + "\n")
    rep.write("  JP  : " + k.replace("\n", "\\n") + "\n")
    rep.write("  WANT: " + want.replace("\n", "\\n") + "\n")
    rep.write("  OLD : " + (old_in or "None").replace("\n", "\\n") + "\n")
    rep.write("  NEW : " + (new_in or "None").replace("\n", "\\n") + "\n\n")
rep.close()
print("affected:", len(affected), "fixed:", len(fixed), "still_broken:", len(still_broken))

# ---- Regression: unmapped identity with a MAPPED shorter prefix (expert review #1) ----
# derive keys from the live catalog (raws are true literals now, not hardcoded)
_cand = sorted((k for k in MAP if len(k) >= 2), key=len)
PREFIX_KEY = _cand[0]
UNMAPPED = PREFIX_KEY + "ッフフッフフッフフ"
while UNMAPPED in MAP:
    UNMAPPED += "ッ"
assert PREFIX_KEY in MAP, "regression needs a mapped prefix key"
mid = PREFIX_KEY + "ッフ"                 # intermediate typewriter frame
out_mid = sim(mid, UNMAPPED, True)
assert out_mid == mid, f"unmapped-identity leak: {out_mid!r} != Japanese {mid!r}"
out_full_partial = sim(PREFIX_KEY + "ッフフッフ", UNMAPPED, True)
assert out_full_partial == PREFIX_KEY + "ッフフッフ", f"unmapped leak2: {out_full_partial!r}"
# control: same shape but MAPPED identity must still render proportional EN
MAPPED = next((k for k in _cand if len(k) >= 6 and MAP[k] != k), None)
assert MAPPED, "control needs a mapped identity"
out_ctl = sim(MAPPED[:3], MAPPED, True)
assert out_ctl != MAPPED[:3], "mapped identity should render EN proportionally"
print("regression unmapped-identity: PASS (mid frames stay JP, mapped control renders EN)")
# ---- Regression #2: unmapped identity = mapped core + small tail (フッ) must render EN ----
TAIL_ID = MAPPED + "フッ"          # remainder 2 chars <= 3 → tail-mapped to MAPPED
assert TAIL_ID not in MAP
out_tail = sim(MAPPED + "フ", TAIL_ID, True)
assert out_tail != MAPPED + "フ", f"tail-mapping leak: {out_tail!r} stayed Japanese"
out_tail_full = sim(TAIL_ID, TAIL_ID, True)
assert out_tail_full != TAIL_ID, f"tail-mapping full-frame leak: {out_tail_full!r}"
print("regression tail-mapping: PASS (core+tail renders proportional EN)")
