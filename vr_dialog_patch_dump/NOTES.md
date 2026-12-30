# VR dialog placement — expert dump notes

## Vanilla placement paths (dump.cs, ConversationUIRectXController, TypeDefIndex 1694)
- `SyncToCharacterScreenX()` — flat: worldCamera screen-projection + screenOffsetX.
- `SyncToCharacterWorldXR()` — XR: xrCamera + xrPlacementForwardMode (AnchorToXrCamera |
  ParentLocal via xrPlacementParent), xrForwardDistance, xrHeightOffset, xrYawSign,
  one-shot `ResolveXrPenetrationPosition` escape.
- `WaitXRCheckedThenRefreshXrCamera()` — coroutine (d__27): may perform/refresh placement
  AFTER our prefix window; runtime evidence (no `[dialog]` attach lines in the 20:00
  v2.9 log) says the Sync* prefix may never fire in VR → placement happens here or in Start.
- Rotation helpers: `OrthonormalRightTowardCamera`, `ApplyXrYawSignFromCurrentRotation`,
  `GetVisualForwardForEscape` — these are the "rotate the box" vanilla code.

## Our patch (patch_plugin_excerpt.cs + DialogHeadFollow.cs)
- `DialogXrPrefix` (prefix→false on both Sync*): attach follower + skip vanilla.
- `DialogFollowBinder` (NEW, v3.0): does NOT trust the prefix. Polls every 0.3s over
  `Plugin.ConvInstances` (registered via postfix on controller `Start`), reads private
  `conversationRect`, attaches `DialogHeadFollow` straight onto the rect. Follower's
  LateUpdate overwrites the rect transform every frame regardless of who placed first.
- Follower drives `Target` (= conversationRect): damped position (cam + lazy-cone fwd ×
  Distance + HeightBias), yaw billboard + PitchBlend, rigid `_moves` copy for the pink
  frame/text siblings, sphere-cast corridor escape with self-collider parking
  (`_self`), iterative push-out.

## Debug flags (BepInEx cfg [dialog])
- `dialogDebug=true` → attach events + 1Hz `[dialog] follow rect=… dist=… cone=… blocked=…`
- existing: dialogDistance/HeightBias/FollowK/ConeDeg/PitchBlend.

## Open questions for expert
1. ~~Does `Start` postfix fire on the controller instance in the VR scene?~~
   **ANSWERED YES** — "[dialog] controller instance registered" fires (×3 at 20:41,
   ×6 at 01:00). Instances register fine; scene-root walk fallback not needed.
2. Is `conversationRect` the object that actually renders the pink box + text, or are the
   pink frame/text separate roots (then _moves radius 1.4m must grow)? — OPEN,
   dossier line (`children=`, `rootCanvasField=`) will answer on next run.
3. ParentLocal mode parents the rect under xrPlacementParent — world-space
   SetPositionAndRotation should still win, but confirm no layout group rewrites it.
   — OPEN, only reachable after attach succeeds.
4. **NEW (Dec 28):** does `GetField("conversationRect")` resolve on the il2cpp
   interop wrapper of `ConversationUIRectXController`, or is a raw offset read
   (0x20) / `AccessTools.Field` required? The `sync prefix: … rf=… rectVal=…`
   diagnosis line answers this in one run.

## Doctrine (added v3.9, extended Dec 28)
On IL2CPP, never ship a new carrier (MonoBehaviour, prefix tick, reflection field)
without a heartbeat log at creation + first success/failure. "Silence" is not
evidence of absence. Gates that can fail silently (stereoEnabled, GetField,
TypeByName lazy wrappers) must each log their exit reason, throttled.
**Dec 28 additions:**
- `new ManualLogSource(name)` is an ORPHAN in BepInEx 6 — never reaches the log
  manager. Always `Logger.CreateLogSource(name)`. (This voided every
  DialogHeadFollow telemetry line for the entire v3.4→v4.x history.)
- XR detection must not rely on engine camera flags alone in this game: use the
  game's own `GameDataStore.XRSubsystemsStarted` / `.XR` static props (see
  FLIPXR_AND_XR_GATE.md §4).
- `Time.*` does not advance in the DMD trampoline; wall-clock everything.

## Source-mirror staleness banner (2026-12-30 audit)
The `.cs` mirrors in this folder (and next_candidate/) lag the deployed-binary
lineage: the dump mirror's DialogHeadFollow.cs was last synced pre-weld-triad
while later commits carried newer dlls built from unmirrored source.
Authoritative source snapshots live in `../archive/` (snapshot_94_opt,
snapshot_lock_ec766463, snapshot_recon_320_bd1a0551) and pinned dlls in
`../archive/` + `archive/` (this dir). Before ANY rebuild-from-source: run the
mirror-lag precheck (hooks AGENTS.md). Recovery order: git-extract original
dll -> pin -> deploy; decompile (ilspycmd) only as last resort with the
equivalence audit (method surface + constants + mechanism tokens).
