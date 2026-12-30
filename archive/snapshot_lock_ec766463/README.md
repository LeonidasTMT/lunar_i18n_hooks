# LOCK — ec766463 (2026-12-30)

VR-verified dialog head-follow build, locked after owner verification of the
12:43AM-feel restore. Base: DialogHeadFollow.cs verbatim from hooks `a66a275`
(triad + hysteresis + MinCamClear nose-bubble + guarded front-park);
Plugin.cs = same lineage + perf de-churn (e779dc6: cached member resolution
with not-found sentinel, no per-tick duplicate Poll, one-shot attach log) +
Validate last-writer ReapplyPose hook.

Deployed dll md5: ec766463b7d315647c1952cee32f2502

## Regression gates (run BEFORE any deploy / AFTER any edit)
    python lunar_i18n/tools/vr_gate.py            # static mechanism guards + lineage
    python lunar_i18n/tools/vr_gate.py --postrun  # + BepInEx log churn audit

## Anti-reversion
Diff live source against this directory; any removed/renamed mechanism token
listed in vr_gate.py is a regression until proven otherwise in VR first.
