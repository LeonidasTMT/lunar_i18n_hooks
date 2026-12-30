# VR lock snapshot — v3.7.0 (md5 f2e0f7f9ac5ecb34746e571681198519)

Owner-verified 2026-12-30: "best of both worlds so far".
Composition: Plugin.cs = working_build_2026-12-30_v3.1_love_fixed VERBATIM
(verified-good love/hate route implementation); DialogHeadFollow.cs = repaired
decompile of LunarI18n_30f11853_original.dll (3.2.0-original VR behavior).
VR-side wiring of the snapshot Plugin verified wire-identical to the 3.2.0
Plugin (patch targets, pump schedule, DialogXrPrefix, SweepTickPost,
EnsureXrFlag, config bindings).
Replaces lock-ec766463 as the verified-good lock.
