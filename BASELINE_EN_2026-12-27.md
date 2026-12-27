# BASELINE — JP→EN linguistic expectations (Lunar i18n)
Adapted from the i8n repo (LeonidasTMT/i8n), which outranks any local note:
- `TRANSLATION.md` — doctrine (faithful transfer beats "better" writing)
- `prompts/EDITORIAL_PROMPT.md` — full editorial pass method
- `prompts/EDITORIAL_CHECKLIST.md` — per-line parse/context/voice/English questions
- `prompts/EDITORIAL_REFERENCE.md` — reference glossary/decisions
- `unity/` (FORMAT/ENCODING/QC) — engine-specific marker & QC mechanics

Project-local additions (sec 8) cover only what the doctrine can't know.

## 1. Ground truth & authority
- Author's JP script is ground truth; source oddities (typos, odd spacing,
  repeated words) are assumed intentional — flag, never silently fix.
- Faithful transfer beats better writing. Do not tighten, re-flow, deduplicate.
- Pacing is craft: short lines stay short; never re-break or re-wrap.

## 2. Character voice (character bible)
- Build/keep a per-project character doc: formality, word choice, tone,
  quirks, catchphrases — and the pre-decided EN mapping of each quirk.
- Render a quirk ONLY where the source JP has it; carry ALL of its quirks
  where they occur; never invent one.
- Preserve RELATIVE register differences between speakers.

## 3. Terms, names, labels
- Same JP term → same EN translation everywhere (glossary-swept from RAW,
  not memory). No variation for variety.
- Translate meaning, not register: bare label → bare noun ("観客" → "Onlookers",
  NOT "The Onlookers"); no added articles/possessives/honorifics/capitalization
  the source lacks. Full formal title in source → title in EN.

## 4. Honorifics (i8n rule — supersedes local drafts)
- Keep -san/-kun/-chan/-sama/-senpai ROMANIZED; never Mr./Ms./Sir/Ma'am.
- Same honorific for same person throughout; an in-source honorific CHANGE is
  a relationship shift — preserve the change.

## 5. Speech mechanics (spoken lines)
- Pause structure: count pause points (ellipsis clusters, internal 、);
  target must have the SAME count at corresponding positions. Demoting an
  ellipsis to a comma is a deletion.
- Flatness is meaning: no gained emphasis (really/just/so/simply); function
  words (ここで, ～まで, ～ように) keep their grammatical function.
- Verb form: bare imperative = one-shot; continuative te-form (〜てて) =
  ongoing — render the form, not just the verb.
- Terminal punctuation mirrors raw: complete particle (よ/ね/です) → terminal
  mark; trailing-off (…/と/けど/なんて/もう/て) → trailing form.
- Elongation (ぅぅ/ー/やぁ): repeat the word's own final vowel letters
  (pleeease, haaaah); mirror the raw's vowel, not mora count.
- Span quotes: open/close on the lines the raw opens/closes on.

## 6. Ambiguity & reference
- Pro-drop ambiguity resolvable from context → resolve (faithful); record the
  resolved antecedent in the character doc for consistency.
- Intentional devices (cutoffs, ■■■ censor, ellipsis-as-silence, withheld
  words) → preserve exactly.
- "You" trap: verify referent from scene; a "you're" line about a thing is
  "it's". Undecidable → scene-logic reading + flag.

## 7. Structure & markers (Unity)
- Preserve rich tags (<color>, <size>, <rotate>…), escapes (\n), placeholders,
  speaker labels, line-break structure. Never restructure beyond engine need.
- Multi-line blocks: line count and order match JP; segments translated on
  their own lines; never merge/drop.

## 8. Project-local additions (Lunar)
- UI length budget: buttons/labels ≤ 24 chars where possible; flag over-budget
  EN unless JP source is over-budget too.
- NSFW seed glossary (corpus-established; consistency governs, variation OK):
  膣→pussy · 犯す→rape (挿入→insert) · 喘ぐ→pant/gasp · 乳→breast/nipple
  (UI stat "Nipple length") · フェラ→mouth service.
- **Person split (user-confirmed)**: マスター (owner) → "Master";
  ご主人様/ご主人/ごしゅじん (customer) → vocative "Mister",
  noun phrases "customer"; never render customer terms as Master,
  never render owner terms as you/your. No honorific in ED unless the
  raw carries one (hiragana ごしゅじん counts).
- **Loanword directness**: ペニス→penis (never cock/dick/shaft); native
  terms おちんちん/おちんぽ→cock may stay cock; 射精→cum/se-men.
- Interjection family: ちっ/フッ→ Tch./Hmph./Fufu (established mappings);
  ♡/♥ glyphs preserved.
- Love-route (WhatLove) lines keep the same voice as their What twin.

## 9. Audit severity & adjudication
- critical: meaning error, omission, tag/escape loss, wrong voice/referent.
- major: register mismatch, glossary inconsistency, honorific violation.
- minor: pause-count slip, tense slip, punctuation mirror failure, flatness gain.
- polish: rhythm/word-choice only.
- Every finding ends in fix or dismissal-with-reason (adjudicate, don't
  accumulate). Unchanged-but-reviewed lines are certified, not left open.

## 10. Audit focus (user directive — every lane must run these)
- **Katakana loanwords translate directly**: フェラ→fellation/felatio family,
  ペニス→penis, and similar loanword acts/terms keep their direct English
  loanword — never soften to generic verbs ("oral", "touch") when the raw is
  an explicit loanword. Direct, unembellished, in the explicit register the
  target audience expects.
- **♡/♥ preservation (mechanical lint)**: every ♡/♥ in RAW must appear in ED
  (same count, same position-in-segment). Missing/replaced hearts = major.
  Lint: per line, count(♡)+count(♥) raw vs ed; mismatch flags.
- **Terminology standardisation (mechanical lint)**: 主/address → "Master"
  (capitalized, consistent); no lowercase "master" for addressed 主; glossary
  sweep per TRANSLATION.md sec on glossaries (grep RAW inventory, one gloss).
- **Author intent + audience register**: natural English a character would
  actually say to an adult-audience line — explicit where JP is explicit,
  softened where JP is soft; never sanitize, never escalate.

## 11. NOT defects
- Idiomatic restructure keeping meaning + pauses + register.
- Missing JP honorifics in EN where register carries it (see sec 4 for the
  romanization rule when an honorific IS romanized).
- JP fragments (UI truncation) with plausible EN fragments.