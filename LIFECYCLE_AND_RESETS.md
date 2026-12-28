# LIFECYCLE & RESETS — what a scene transition / restart does

## Harmony patches
Patched ONCE per process (`_convHooksPatched`, `_identityHookPatched` guards);
patches PERSIST across scene loads. Re-patch path P:1976-1982 re-installs the
Sync/Validate/Start hooks only if the first pass missed (type not yet loaded).

## Registries (never pruned — Unity fake-null carries correctness)
- `ConvInstances`, `DialogHeadFollow.Active`: stale entries fail
  `!= null` / `activeInHierarchy` checks; `ScanInstances` (2 s cooldown)
  re-discovers live controllers after a reload.
- One-shot HashSets (`_attachLogged`, `_animsKilled`, `_harmonizedCanvases`):
  a reloaded scene's objects are NEW instances → one-shots re-fire correctly;
  old entries leak (bounded, harmless).
- `_uiCaches` (weld UI parents): rebuilt every 2 s from live Active followers →
  self-heals after reload; a destroyed cache entry is fake-null-skipped.

## Per-dialog lifecycle
attach gate `activeInHierarchy` → poll 300 ms re-attach → OnDisable removes from
Active → reactivation re-snaps (`_wasActive` read in Step). Hidden popups are
never driven; re-shown popups re-snap to the authoritative pose.

## Freecam / VR toggles
- Freecam: `` ` `` (backquoteKey) in-game; `debugFreeCam` cfg must be true.
- VR vs desktop profile: edit `lunar.i18n.cfg` [dialog] (ForceFollow /
  debugFreeCam false for VR gameplay) then RESTART the game.
- `dialogWorldSpaceForce` is RETIRED (dead knob; flip+rescale+RigidRoot run
  unconditionally) — do not rely on it for VR.

## Known open verification item
NotificationManager/NotificationStacking bodies are native IL2CPP (no managed
DLLs): their coroutine re-pose cadence is inferred, not proven. Empirical
silence (`wr=0.00` across thousands of cycles) + per-pump overwrite cover it.