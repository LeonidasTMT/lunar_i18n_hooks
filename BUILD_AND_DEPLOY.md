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
entry in `vr_dialog_patch_dump/MD5SUMS.txt` (filename-tagged). `1eaebe07…` is the LIVE verified hash (live plugin == live build ==
next_candidate copy; contains PumpFromGameUpdate/ApplyCentralPose/AnyControlled).
Superseded historical: `d82dde40…` (13:07-era), `fba2f272…` (review-era).

## Offline tests (no game needed)
- `python vr_dialog_patch_dump/tests/offline_follow_tests.py` — cone/damping math (mirrors cone=35; shipped binding default is 20).
- `python vr_dialog_patch_dump/next_candidate/offline_central_tests.py` — centralised op-counts + weld variance.

## Config
`Lunar/BepInEx/config/lunar.i18n.cfg` [dialog]; edit + restart. Live values at
audit time: distance 0.9 · bias 0.05 · K 6 · cone 20 · pitch 0.15 · debug true ·
ForceFollow true · debugFreeCam true · WorldSpaceForce false (RETIRED knob —
WorldSpace flip + rescale + RigidRoot run unconditionally; see DEAD_CODE.md).
VR gameplay profile: ForceFollow false, debugFreeCam false.