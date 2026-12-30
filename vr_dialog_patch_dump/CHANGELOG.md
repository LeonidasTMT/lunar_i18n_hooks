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

| Retro SemVer | dll md5 | Lock / verdict event (local UTC+8) | Anchor |
|---|---|---|---|
| 3.0.1 | a34a41286519a16fd6ee32f21db8bae9 | "MY GOD THIS VERSION IS PERFECT STOP THE PRESSES… THIS IS THE LOCKED BUILD" — 29 Dec 00:00 | md5 row; weld-triad + throttle era |
| 3.0.2 | 5625e66a072ca94829e4492aba4b38fc | "12:43 AM verified" (MinCamClear 0.60 nose bubble + guarded front-park) — 29 Dec 00:43 | hooks a66a275; byte-identical archive pin |
| 3.1.0 | 3905ceeddb06809f0e99f809be0654de | "great fully fixed lets save this as a good version" (TL love route) — 30 Dec 00:48; this row IS the historical label alias "v3.1 love_fixed" | lunar_i18n 6f3e233 |
| 3.1.1 | ec766463b7d315647c1952cee32f2502 | owner-verified working VR restore locked on the 3.1 line; lock tag cut — 30 Dec 13:25 | tag lock-ec766463 + snapshot_lock_ec766463 |
| 3.2.0 | acb0ef09e289856cdff4731c6104b980 | restored baseline; first stamped release — 30 Dec 19:xx | tag v3.2.0 |