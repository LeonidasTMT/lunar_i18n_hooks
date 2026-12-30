# LunarI18n release changelog (SemVer)

Scheme (owner directive 2026-12-30): `MAJOR.MINOR.PATCH` — MAJOR = feature /
translation era, MINOR = mechanism / behavior round, PATCH = parameter /
telemetry / log tweak. Stamp source before build with
`lunar_i18n/tools/vr_stamp.py <semver>` (writes `BuildInfo.g.cs`, bumps the
BepInPlugin attribute); the dll then logs `[build] v… git… built…` at load.

Scope: ONE SemVer per build artifact — the single deployed `LunarI18n.dll`
and everything compiled into it. Source files never carry individual versions;
the row's git sha1 pins the exact tree (every file at once, retrievable via
`git show <sha1>:<path>`). Per-file history lives in git, per-build identity
lives in the SemVer row.

Pointer discipline: known-good CODE = 40-char sha1 (git tag, `v<semver>` at
locks plus `lock-<dllmd5>`); binaries = 32-char md5 (MD5SUMS rows + the row
below). An md5 is never a git pointer. `vr_gate.py` traceability FAILs when
the deployed dll's md5 lacks a SemVer row here.

Pre-SemVer builds (≤ 2026-12-30 noon local) are content-addressed by MD5SUMS
rows only; retroactive version labels for them were never assigned and are
not reconstructed here.

| SemVer | git sha1 (lunar_i18n) | dll md5 | date (local UTC+8) | changes | verdict |
|---|---|---|---|---|---|
| 3.2.0 | 6f845e4fe7187bd8cf304a20d0905197efcd8dcd | acb0ef09e289856cdff4731c6104b980 | 2026-12-30 | restored locked baseline (519c9ef) + lock-era gate guards (6f845e4); candidate13–15 lineage (opposite-side clearance, GetChild loop, _selfDriving); version stamp effective from next build | in test loop — left-pinning fix awaiting owner verdict |

## Retroactive assignments (owner-directed 2026-12-30, 12:16 UTC)

Builds the owner verbally locked before the SemVer scheme existed keep their
md5/sha1/tag anchors; the labels below map them into the version line in
chronological artifact order. Anchors remain authoritative; a retro label is
an alias, never a replacement for the anchor.

Shorthand legend: `H:` = folder under `lunar_i18n_hooks/` · `H@`/`L@` = git
commit in lunar_i18n_hooks / lunar_i18n · `md5:` = binary content address
(MD5SUMS row or archive filename). Chat-quoted 32-hex strings are md5s, never
git pointers.

| Retro SemVer | dll md5 | Locate (folder / commit) | Verdict / lock event (local UTC+8) | Reason owner asked for the next change |
|---|---|---|---|---|
| 3.0.0 | 86c845b8… | `H:archive/snapshot_94_opt/` + `H@94d3923` | "great good job it works" — live build, re-quoted 29 Dec 13:33 | parallelogram/roll + clip symptoms → weld-triad + throttle port |
| 3.0.1 | a34a41286519a16fd6ee32f21db8bae9 | `H@f3f5df9` | "MY GOD THIS VERSION IS PERFECT STOP THE PRESSES… THIS IS THE LOCKED BUILD" — 29 Dec 00:00 | "turn off debugging optimise etc? dont break anything via optimisation" |
| 3.0.2 | 1ad65a3f… | `H@1645327` | shipping pass (telemetry stripped, zero behaviour change) | "textbox a little more forgiving or a preference to go right/left… prefers to jump above/in front" |
| 3.0.3 | d55225748fbb… | `H@1a89907` | lateral-preference dodge live — 29 Dec 00:21 | "if it is already lateral then need to be far off before it repositions… boundary critical point" |
| 3.0.4 | 30f11853638b… | `H@ff579fb` | commit-hysteresis dodge — 29 Dec 00:22 | "very good" + "make the margin of safety bigger so it prefers the side more than right in front" |
| 3.0.5 | 1d814a0f3ed4… | `H@16b7634` | margin 0.10→0.25, side-over-front — 29 Dec 00:28 | "side-by-side must NOT widen the gap" → directional step |
| 3.0.6 | e9095bcb436d… | `H@5c563a3` | directional step: tight 0.32 side / wide 0.47 front — 29 Dec 00:29 | "still attempts to position in front even when there is no space… minimum front-on clearance or text box pushed right to my face" |
| 3.0.7 | 5625e66a072ca94829e4492aba4b38fc | `H@a66a275` + `H:archive/LunarI18n_5625e66a_1243AM_verified.dll` | "12:43 AM verified" + 29 Dec 13:36 "still correct behavior for collision physics" | "box should be fixed-or-follow depending on FOV exit" → FOV placement model |
| 3.1.0 | 3905ceeddb06809f0e99f809be0654de | `L@6f3e233` | "great fully fixed lets save this as a good version" (TL love route) — 30 Dec 00:48; this row IS the historical label "v3.1 love_fixed" | love-route evidence flips kept missing; unique-key route |
| 3.1.1 | ec766463b7d315647c1952cee32f2502 | tag `lock-ec766463` + `H:archive/snapshot_lock_ec766463/` | owner-verified working VR restore locked — 30 Dec 13:25 | candidate loop resumed: speaker identity + avoidance feel |
| 3.2.0 | acb0ef09e289856cdff4731c6104b980 | tag `v3.2.0` + `L@6f845e4` + `H:vr_dialog_patch_dump/next_candidate/` | restored baseline; first stamped release — 30 Dec | left-pinning clearance fix awaiting owner verdict |

Searchability (closed 2026-12-30): every retro label above is now an annotated
git tag at its mapped commit — hooks `v3.0.0`..`v3.0.7`, lunar_i18n `v3.1.0`,
`v3.1.1` (plus the born-real `v3.2.0`). Resolve with `git tag -l "v3.*"`,
`git checkout v3.0.6`, or `git show v3.0.6`; tag messages mark them retro and
owner-directed. The md5→commit mapping is inferred from hooks-reflog timestamps
aligned to the deploy reports — high confidence, recorded as inference.

Supersession note: an earlier draft of this table labelled 5625e66a as 3.0.2;
inserting the full midnight chain (3.0.2–3.0.6) renumbers it to **3.0.7**.
Anchors (md5/commit/tag) are unchanged by any renumber.