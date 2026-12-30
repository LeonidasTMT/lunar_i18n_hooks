# BUILD & DEPLOY — LunarI18n.dll

## Source of truth
`lunar_i18n/work/i18nmod/` (Plugin.cs, DialogHeadFollow.cs, i18nmod.csproj) is
AUTHORITATIVE. `vr_dialog_patch_dump/*.cs` mirrors are synced snapshots;
`next_candidate/` carries the dated snapshot + its own MD5SUMS. After every
build: copy the two .cs into both dump locations and refresh MD5SUMS.

## Toolchain
- .NET SDK (any recent) · `dotnet build -c Release` → `bin/Release/netstandard2.1/LunarI18n.dll`.
- Target framework netstandard2.1 (BepInEx 6 / Il2CppInterop player).
- csproj `HintPath`s are MACHINE-ABSOLUTE (BepInEx.Core, 0Harmony,
  BepInEx.Unity.IL2CPP, Il2CppInterop.Runtime + interop stubs under
  `Lunar/BepInEx/`). Build breaks on any other machine until paths are remapped.

## Deploy
1. `cp bin/Release/netstandard2.1/LunarI18n.dll Lunar/BepInEx/plugins/LunarI18n.dll`
2. RESTART the game (no hot reload).
3. Sibling plugins in `plugins/`: `LunarDump.dll` (runtime dump helper),
   `LunarKeyDump.dll` (il2cpp metadata/key dump feeding `work/keydump/keydump.txt`
   field offsets). Neither is part of the dialog mod.

## Verify deployed binary
`certutil -hashfile Lunar\BepInEx\plugins\LunarI18n.dll MD5` must equal the single
entry in `vr_dialog_patch_dump/MD5SUMS.txt` (filename-tagged). Current LIVE (walk rollback 2026-12-30): `30f11853…` = true original v3.2.0,
byte-identical from `vr_dialog_patch_dump/archive/LunarI18n_30f11853_original.dll`
(git-extracted at its deploy commit `ff579fb`). Reconstruction `bd1a0551…`
(decompiled v3.2.0 source, equivalence-audited, pinned
`archive/snapshot_recon_320_bd1a0551/`) is NOT deployed. Superseded
historical hashes: full append-only log in `vr_dialog_patch_dump/MD5SUMS.txt`;
the pre-3.x `1eaebe07…` line is long dead.

## Offline tests (no game needed)
- `python vr_dialog_patch_dump/tests/offline_follow_tests.py` — cone/damping math (mirrors cone=35; shipped binding default is 20).
- `python vr_dialog_patch_dump/next_candidate/offline_central_tests.py` — centralised op-counts + weld variance.

## Config
`Lunar/BepInEx/config/lunar.i18n.cfg` [dialog]; edit + restart. Live values at
audit time: distance 0.9 · bias 0.05 · K 6 · cone 20 · pitch 0.15 · debug true ·
ForceFollow true · debugFreeCam true · WorldSpaceForce false (RETIRED knob —
WorldSpace flip + rescale + RigidRoot run unconditionally; see DEAD_CODE.md).
VR gameplay profile: ForceFollow false, debugFreeCam false.

## Source recovery paths (2026-12-30 audit)

1. **Git-extract the original dll** from its deploy commit
   (`git show <commit>:vr_dialog_patch_dump/next_candidate/LunarI18n_deployed.dll`),
   verify md5 against the ledger, pin to `archive/`, deploy. This is the
   standing recovery path for any walk version.
2. **Mirror-lag precheck before any rebuild-from-source:** the `.cs` mirror
   must have been touched by the same-or-later commit than the dll it claims
   to describe. A stale mirror compiles the wrong era (produced the
   perpendicular-box 3.2.0 rebuild failure).
3. **Decompile last resort** (`ilspycmd <dll>`): repairs are mechanical only
   (ref-wrap identity casts, dropped isinst ternaries, assembly-attribute
   clashes, name-ambiguity aliases, out keywords, op_Implicit calls). Verify
   with the equivalence audit: method-signature surface, float-constant
   multiset, mechanism-token counts. Byte-identity across compilers is
   impossible; the owner verdict in VR is the final behavioral gate.