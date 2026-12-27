import re, os, json
pat = re.compile(rb'((?:[\x8e-\x9f][\xa1-\xfe]|[\xe3-\xe9][\x80-\xbf][\x80-\xbf]|[\x20-\x7e]){2,})')
CJK = lambda c: ('\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff'
                 or '\u3000'<=c<='\u303f' or '\uff00'<=c<='\uffef' or c in '「」『』・〜～…―ー・！＂＃＄％＆＇（）＊＋，－．／０１２３４５６７８９：；＜＝＞？＠ＡＢＣＤＥＦＧＨＩＪＫＬＭＮＯＰＱＲＳＴＵＶＷＸＹＺ［］＾＿｀ａｂｃｄｅｆｇｈｉｊｋｌｍｎｏｐｑｒｓｔｕｖｗｘｙｚ｛｜｝～')
def is_text(t):
    has_kana = any('\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' for c in t)
    has_kanji = any('\u4e00'<=c<='\u9fff' for c in t)
    has_latin = any('A'<=c<='Z' or 'a'<=c<='z' for c in t)
    if not (has_kana or has_kanji):
        return False
    # pure-kanji strings allowed only if no latin/digits/ascii-punct (filters random binary garbage)
    if not has_kana:
        kanji_n = sum(1 for c in t if '\u4e00'<=c<='\u9fff')
        # relaxed UI rule: short strings with >=2 kanji and >=0.5 kanji ratio are
        # real UI labels even with latin/digits/punct (ON推奨, DLC未導入, 度/秒, 例: 肌、胸、髪)
        short_ui = len(t) <= 10 and kanji_n >= 2 and kanji_n / len(t) >= 0.5
        if (has_latin or any(c.isdigit() for c in t)) and not short_ui:
            return False
        if len(t) < 2:
            return False
        if not all('\u4e00'<=c<='\u9fff' or '\u3000'<=c<='\u303f' or '\uff00'<=c<='\uffef'
                   or (short_ui and c in ':/.,!?%()~- ')
                   for c in t):
            return False
    good = sum(1 for c in t if CJK(c) or c in ' \u3000-・！＂＃＄％＆＇（）＊＋，－．／：；＜＝＞？＠［］＾＿｀｜｛｝～0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz')
    if good/len(t) < 0.75:
        return False
    # JP-dominance: drop English engine-string blobs (mostly ASCII with stray kana)
    cjk = sum(1 for c in t if '\u3040'<=c<='\u309f' or '\u30a0'<=c<='\u30ff' or '\u4e00'<=c<='\u9fff')
    if cjk/len(t) < 0.34 and len(t) > 6:
        return False
    return True
# FULL registry source list (audit 2026-12-27 rec#1): level0, sharedassets0/3,
# globalgamemanagers (plain) and GameAssembly.dll were previously never scanned
files = [r"Lunar\Lunar_Data\level0", r"Lunar\Lunar_Data\level1", r"Lunar\Lunar_Data\level2",
         r"Lunar\Lunar_Data\level3",
         r"Lunar\Lunar_Data\resources.assets", r"Lunar\Lunar_Data\globalgamemanagers",
         r"Lunar\Lunar_Data\globalgamemanagers.assets",
         r"Lunar\Lunar_Data\sharedassets0.assets", r"Lunar\Lunar_Data\sharedassets1.assets",
         r"Lunar\Lunar_Data\sharedassets2.assets", r"Lunar\Lunar_Data\sharedassets3.assets",
         r"Lunar\Lunar_Data\il2cpp_data\Metadata\global-metadata.dat",
         r"Lunar\GameAssembly.dll"]
seen=set(); rows=[]
for p in files:
    if not os.path.exists(p): continue
    b=open(p,'rb').read()
    for m in pat.finditer(b):
        try: t=m.group(1).decode('utf-8').strip()
        except: continue
        if len(t)<2 or t in seen: continue
        if not is_text(t): continue
        seen.add(t); rows.append({"src":os.path.basename(p),"jp":t})
os.makedirs(r"lunar_i18n\catalog",exist_ok=True)
with open(r"lunar_i18n\catalog\RAW.jsonl","w",encoding="utf-8") as f:
    for i,r in enumerate(rows):
        r["id"]=i; f.write(json.dumps(r,ensure_ascii=False)+"\n")
with open(r"lunar_i18n\catalog\RAW.txt","w",encoding="utf-8") as f:
    for r in rows: f.write(r["jp"]+"\n")
print("catalog rows:",len(rows))
