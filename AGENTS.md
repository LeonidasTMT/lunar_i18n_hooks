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

## Current verified baseline: v3.2.0 (owner-best verdict, walk 2026-12-30)

Walk verdicts (see `vr_dialog_patch_dump/CHANGELOG.md` walkthrough log):
3.6.0-era binary FAIL · 3.5.0 passable (vertical-FOV gap, body clip) ·
3.3.0 decent (good H+V follow, body clip) · **3.2.0 = BEST** (weld correct,
no clip, proper FOV H+V; single ask: never land directly in front of the NPC).

v3.2.0 mechanism set (verified against the decompiled original, not prose):

- Weld triad (AlignFacing / ScaleDetSign / NeutralizeInnerRot) + clamp-weld
  Validate postfix + ReapplyPose last-writer.
- Commit hysteresis: `_commitDir` kept while `Dot(new, _commitDir) > 0.25`,
  zeroed on clear; dodge step multiplier ×0.32.
- Lateral preference weighting (vertical ×0.35 present in source).
- Dodge hits scoped to the active Conv (ff579fb).
- NOT in 3.2.0 (do not expect them here): MinCamClear nose-bubble clamp,
  directional 0.32/0.47 split, character-unit avoidance, FOV hold-in-cone
  model, perf de-churn.

Deployed slot = current CANDIDATE v3.8.2 `ad080357…` (tight side-hug
iteration, unverified). VR behavior reference = true original `30f11853…`
(pinned `vr_dialog_patch_dump/archive/LunarI18n_30f11853_original.dll`,
git-extracted at its deploy commit). Reconstruction `bd1a0551…` (decompiled
v3.2.0 source, equivalence-audited) pinned at
`archive/snapshot_recon_320_bd1a0551/`. Lock is `lock-f2e0f7f9` (v3.7.0,
owner-verified 30 Dec "best of both worlds": 3.2.0 VR + working love/hate route).
Front-avoidance became the tight side-hug line (3.7.1-3.8.x, characterAnchor-based,
margin only in front/reverse facing cones) - still candidate, unverified.

## Rules

- Build/deploy headless; never steal foreground focus.
- Any constant change → ledger row + CHANGELOG + new deploy MD5 + push.
- Feature ports = feature-scoped delta + dependency closure from the decompiled pair,
  proven by decompile round-trip pre-test; whole-file verbatim is a stopgap, not the method.
- Game-side facts: read game_surface_3.2.0/ (or ilspycmd fresh) before designing; never
  design object-graph assumptions from memory (ledger S9 rules 4-5).
- Translation identity/route decisions live in `lunar_i18n` (AGENTS.md there);
  harness gates in `i8n`.
## VR lock & regression gate (2026-12-30, after the weld-regression incident)
- **Lock procedure:** owner-verified VR build → `lunar_i18n_hooks/archive/snapshot_lock_<dllmd5>/`
  (Plugin.cs + DialogHeadFollow.cs + LunarI18n.dll + MD5SUMS.txt + README.md), then
  `git tag lock-<dllmd5>` in BOTH repos and `git push origin lock-<dllmd5>`.
  Current lock: `lock-f2e0f7f9` (snapshot_lock_f2e0f7f9ac5ecb34746e571681198519, v3.7.0).
  Prior lock `lock-ec766463` stays in history; never rewrite over any lock tag.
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
- **Mirror-lag hazard (2026-12-30):** hooks `.cs` mirrors can lag the committed
  dll (dll committed, `.cs` not). NEVER rebuild from a mirror without verifying
  the mirror was touched by the same-or-later commit than the dll it describes
  (the 3.2.0 rebuild failure compiled pre-weld mirror source = perpendicular
  box build). Recovery order: (1) git-extract the original dll from its deploy
  commit (`next_candidate/LunarI18n_deployed.dll`) and pin it; (2) decompile
  last resort (`ilspycmd`) with equivalence audit (method surface + float-
  constant multiset + mechanism-token counts). Byte-identity across compilers
  is impossible — state that, never promise it.
