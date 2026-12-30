# Lunar VR i18n Mod — VR/dialog-behavior worktree

BepInEx plugin + dialog billboard follow / collider-dodge work for the Lunar VR
build. **Source lives in `lunar_i18n/work/i18nmod/`** (Plugin.cs,
DialogHeadFollow.cs, i18nmod.csproj) — this repo owns the *knowledge ledger*
and deploy pipeline, not the C# sources.

## Routing table (read the owning doc before editing behaviour)

- `BUILD_AND_DEPLOY.md` — build commands, deploy paths, DLL MD5 lineage.
- `DIALOG_BEHAVIOR_LEDGER.md` — every tuned constant + the reason it is set
  (Distance 0.9 m; anti-clip margin Radius+0.10; probe cadence 10 Hz,
  motion-gated otherwise).
- `GAME_PLACEMENT_SPEC.md` — where dialog boards anchor per scene.
- `LIFECYCLE_AND_RESETS.md` — spawn/destroy/reset semantics (Conv objects,
  route mirrors).
- `MASTER_OVERRIDE_MAP.md` — global override knobs vs per-dialog config.
- `TELEMETRY_DICTIONARY.md` — probe/telemetry field names.
- `INVESTIGATION_REPORT.md` — camera resolution (`Camera.main`/xrCamera),
  collision-guard history.
- `CHANGELOG.md` — append every behavioural change with the shipped MD5.

## Shipped tuning snapshot (2026-12-29, MD5 lineage tail: 1ad65a3f → d5522574 →
30f11853 → 1d814a0f → e9095bcb → 5625e66a)

- `Safety = Radius + 0.25` for the gate only; directional step uses tight
  `Radius + 0.10` (~0.32 m) when push >70% lateral, ~0.47 m otherwise.
- Gate: commit only when `dist > extents + Radius + 0.10`; hysteresis keeps
  last side while `dot > 0.25`.
- Lateral preference: camera-space right/up; vertical ×0.35, lateral ×2 when
  vertical dominates; lateral boost 3.0 / vertical 0.25.
- `MinCamClear = 0.60` front-clearance clamp (camera-space).
- Perf: TMP-ness cached in `_tmpMoveIds`; no 1 Hz pose dump; `poll hb` behind
  `DialogHeadFollow.DebugLog` (default false).

## Rules

- Build/deploy headless; never steal foreground focus.
- Any constant change → ledger row + CHANGELOG + new deploy MD5 + push.
- Translation identity/route decisions live in `lunar_i18n` (AGENTS.md there);
  harness gates in `i8n`.
## VR lock & regression gate (2026-12-30, after the weld-regression incident)
- **Lock procedure:** owner-verified VR build → `lunar_i18n_hooks/archive/snapshot_lock_<dllmd5>/`
  (Plugin.cs + DialogHeadFollow.cs + LunarI18n.dll + MD5SUMS.txt + README.md), then
  `git tag lock-<dllmd5>` in BOTH repos and `git push origin lock-<dllmd5>`.
  Current lock: `lock-ec766463` (snapshot_lock_ec766463).
- **Anti-loss:** tags are the durable anchor — history rewrites/reflog expiry must
  never drop a lock tag. **Never force-push or rewrite history over a lock tag**;
  if a rewrite is unavoidable, verify `git tag -l 'lock-*'` and `git fsck` before
  and after, and re-push tags. Lost-era hunt: search BOTH repos (`git log --all
  --grep=<feature>`) — VR source lineage lived in hooks history (a66a275) while
  lunar_i18n's rewritten history lacked it.
- **Deploy gate:** `python lunar_i18n/tools/vr_gate.py` BEFORE copying any dll into
  `Lunar/BepInEx/plugins/` (static mechanism guards + lineage: deployed==bin==lock,
  source==lock==dump mirrors). After a VR session: `python lunar_i18n/tools/vr_gate.py
  --postrun` (log churn audit: type-scan/RTLE < 50, attach logs bounded by snaps).
- **Single edit site:** `lunar_i18n/work/i18nmod/` is the only place mod source is
  edited; every deploy re-mirrors to hooks `vr_dialog_patch_dump/` + `next_candidate/`
  (the gate enforces identity across all mirrors).
- Any edit that removes/renames a gated token is a regression until proven in VR
  first; update vr_gate.py expectations deliberately, never silently.
