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