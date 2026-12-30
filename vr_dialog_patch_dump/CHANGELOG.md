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