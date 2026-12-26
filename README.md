# Lunar JP→EN text hook — engine render path, replacement logic, issues

## 1. How the engine renders JP
`engine/TMP_Text.cs` — there is NO separate typewriter component: the dialog
system calls `TMP_Text.set_text` (the property setter) once per frame with the
progressively-appended JP string (`…ルナです` → `…ルナで` → `…ルナです`).
Everything (font metrics, wrapping, `<rotate=>/<voffset=>` rich tags) lives in
TMP_Text; our hook is a Harmony prefix on `set_text` that rewrites the value
before the engine renders it.

`engine/ScenarioController.cs` — `OnEventEnter(EventStateBehaviour)` fires when
the AnimatorController activates a conversation node: the full JP line identity
(`ConvData.What[0]` / `WhatLove[0]`, see `engine/ConvData.cs`) is known HERE,
before the first character is typed. This is the call-time identity hook.

`engine/AnimatorManager.cs` — protected `bool Love` (0x40) is the engine's own
scene-wide love-route flag; when true the engine renders the `WhatLove` half.

## 2. How we find & replace
- Catalog: 1222 JP→EN pairs (FINAL_pairs.txt + 86 edit overrides) loaded into `Map`.
- Per-TMP_Text state: `LastSet` (EN written), `LastJp` (JP seen), `LastKey`.
- Call-time identity: `ExpectedJp` from OnEventEnter (Love-aware). If
  `ExpectedJp.StartsWith(candidate)` render THAT key's EN from frame 0.
- Incremental: `stripped.StartsWith(StripTags(lastSet))` → appended chars;
  `candidate = lastJp + appended`; longest-exact-key-prefix walk prevents
  splash fragments exact-matching mid-render; hold-frame settle snaps to the
  full EN when candidate == a complete map key.
- `Monotonic(prevEn, nextEn)`: common-prefix to first divergence, word-aligned
  via `LastIndexOf(' ', i)` (clamped), so the typewriter never shows a partial
  English word mid-growth.

## 3. Issues faced
- **Word-boundary sudden switch**: proportional EN of the growing JP diverges
  from the pinned word boundary → box shows previous word until settle.
- **Carry-over bleed**: pinned fallback kept the PREVIOUS line's EN over the
  new line's first chars. Fix attempt = compatibility gate (reset carry-over
  when candidate shares no opening) — but that FROZE the typewriter at char 1:
  the incremental `stripped.StartsWith(StripTags(lastSet))` test then compares
  JP against a stale EN, falls into the pinned path, and word-alignment returns
  only the first EN char. Reverted. Candidate real fixes:
  (a) hook the full-string `SetText` overload and only run incremental on
      property-setter sets;
  (b) use ExpectedJp prefix test as authoritative line-reset signal;
  (c) bump per-instance epoch in OnEventEnter prefix, clear state on change.
- **Love variant ambiguity**: plain vs WhatLove halves share node; without the
  Love flag the mid-line first chars can exact-match the wrong half.
- **Monotonic crash**: `LastIndexOf(' ', i)` with i==length threw inside the
  setter, aborting the whole dialog update chain (clamped now).

## 4. Worked example (catalog lines 5 / 377 / 44)

```
L44  は？自己紹介しろ…？            → Huh? You want me to introduce myself?
L5   …池袋セクサロイド女学園所属、フルインテリジェンス級アンドロイド
                                  → …A full-intelligence-class android of the Ikebukuro Sexaroid Girls Academy
L377 …池袋セクサロイド女学園所属、フルインテリジェンス級アンドロイドです
                                  → …A full-intelligence-class android of the Ikebukuro Sexaroid Girls Academy. That's me.
```

Frame flow for the L5/L377 pair: both keys share the 33-char opening, so a
mid-typing candidate (`…池袋セクサロイド女学園所属、フルインテリジェンス級アンドロイ`)
prefixes BOTH. The longest-prefix walk would pick L377 from frame 0 and flash
"That's me." before JP ever reaches `です`. The OnEventEnter `ExpectedJp`
(the node's full field value) decides deterministically: node carries L377 →
render L377 EN; node carries L5 → render L5 EN. `Monotonic` then hides the
word-boundary jump while the proportional EN grows. L44 shows the carry-over
case: its first char `は` also starts no other active key, so exact-match is
safe; the bleed risk there was the PREVIOUS line's EN riding the pin, not a
sibling key.
