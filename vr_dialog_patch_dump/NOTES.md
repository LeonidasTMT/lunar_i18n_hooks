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
1. Does `Start` postfix fire on the controller instance in the VR scene (log
   "[dialog] controller instance registered")? If not, instance registration fails and
   binder has nothing to poll — fallback would be scene-root walk.
2. Is `conversationRect` the object that actually renders the pink box + text, or are the
   pink frame/text separate roots (then _moves radius 1.4m must grow)?
3. ParentLocal mode parents the rect under xrPlacementParent — world-space
   SetPositionAndRotation should still win, but confirm no layout group rewrites it.

## Doctrine (added v3.9)
On IL2CPP, never ship a new carrier (MonoBehaviour, prefix tick, reflection field)
without a heartbeat log at creation + first success/failure. "Silence" is not
evidence of absence. Gates that can fail silently (stereoEnabled, GetField,
TypeByName lazy wrappers) must each log their exit reason, throttled.
