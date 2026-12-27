# glossary_lint.py — proactive terminology consistency for Lunar i18n
# Checks:
#  A. TWIN CONSISTENCY: identical JP raw (normalized) must ship identical EN ed.
#     Route reuse (chapterN/_love/_ura) and duplicate labels make this exact.
#  B. GLOSSARY TABLE: every recurring JP term must render within its allowed EN set.
# Run: python tools/glossary_lint.py [--fix-report]
import json, io, os, re, sys, collections

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
UD = os.path.join(ROOT, "management", "harness", "project", "units")

def norm(s):
    return (s or "").replace("\r\n", "\n").replace("\r", "\n").strip()

# JP term -> allowed EN fragments (case-insensitive substring match; variants
# listed are all legal; anything else = drift). Possessive 's tolerated.
GLOSSARY = {
    "ルナ":        ["lunar", "luna"],
    "マスター":    ["master"],
    "ご主人様":    ["mister", "customer", "master"],
    "ご主人":      ["mister", "customer", "master"],
    "ごしゅじん":  ["mister", "customer"],
    "ロリコン":    ["lolicon"],
    "童貞":        ["virgin"],
    "ペニス":      ["penis"],
    "おちんちん":  ["cock", "bare", "dick"],
    "おちんぽ":    ["cock"],
    "ちんちん":    ["cock", "bare", "dick"],
    "ちんこ":      ["cock"],
    "膣":          ["pussy", "inside", "outside"],
    "犯":          ["rape"],
    "挿入":        ["insert", "pussy-fucked", "let it in", "take it in", "inserted", "inside", "let", "thrust", "cock"],
    "射精":        ["cum", "se-men"],
    "ザーメン":    ["cum", "semen", "se-men"],
    "精液":        ["cum", "semen", "se-men"],
    "孕":          ["impregn", "knock", "baby"],
    "フェラ":      ["fellatio", "blowjob"],
    "喘":          ["pant", "gasp"],
    "子宮":        ["womb"],
    "ポルチオ":    ["cervix"],
    "乳头":        ["nipple"],
    "乳":          ["breast", "nipple", "boob", "areola", "milk", "milking"],
    "おまんこ":    ["pussy", "pump", "pumped", "cunt"],
    "まんこ":      ["pussy", "pump", "pumped", "cunt"],
    "素股":        ["thigh job", "thigh-job", "plain thrust"],
    "足コキ":      ["footjob", "foot job"],
    "本指名":      ["booking by name", "booking me by name", "main order", "by name", "booking"],
    "ゴム":        ["condom"],
    "コンドーム":  ["condom"],
    "ご奉仕":      ["serve", "service"],
}

def main():
    try:
        sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
    except Exception:
        pass
    files = sorted(f for f in os.listdir(UD) if f.endswith(".json"))
    data = {}
    twin = collections.defaultdict(list)
    drift = []
    for f in files:
        d = json.load(io.open(os.path.join(UD, f), encoding="utf-8"))
        data[f] = d
        for lid, ln in d["lines"].items():
            raw = norm(ln.get("raw"))
            ed = (ln.get("ed") or ln.get("tr") or "")
            if raw:
                twin[raw].append((lid, f, ed))
            low = ed.lower()
            for jp, allowed in GLOSSARY.items():
                if jp in raw and not any(a in low for a in allowed):
                    drift.append((lid, f, jp, ed[:70].replace("\n", "<NL>")))
    # twin divergence
    div = 0
    print("== TWIN DIVERGENCE ==")
    for raw, rows in sorted(twin.items()):
        eds = set(norm(r[2]) for r in rows)
        if len(eds) > 1 and len(rows) > 1:
            div += 1
            for lid, f, ed in rows:
                print("  %s [%s] %s" % (lid, f, norm(ed)[:80].replace("\n", "<NL>")))
    print("twin divergent groups:", div)
    print("== GLOSSARY DRIFT ==")
    for x in drift:
        print("  %s [%s] term=%s ed=%s" % x)
    print("drift flags:", len(drift))
    return div, drift

if __name__ == "__main__":
    main()