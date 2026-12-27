# Lunar VR dialog head-follow — expert repo (VR-only content)

Current problem: conversation UI (pink frame + text) is placed once by vanilla and
stays fixed in VR; patch must make it smoothly camera-follow. See
`vr_dialog_patch_dump/README_EXPERT.md` for the full brief (attempt timeline v2.9→v3.4,
ranked suspects, config knobs, repro). Everything below is VR-problem-related only.

## vr_dialog_patch_dump/
- `ConversationUIRectXController_full.cs` — vanilla class (fields+methods, dump.cs):
  `conversationRect` 0x20, `xrCamera` 0x50, `xrPlacementForwardMode`, `xrPlacementParent`
  0x60, `rootCanvas` 0x90; `SyncToCharacterWorldXR`, `SyncToCharacterScreenX`,
  coroutine `WaitXRCheckedThenRefreshXrCamera` (d__27); rotation helpers
  `OrthonormalRightTowardCamera`, `ApplyXrYawSignFromCurrentRotation`.
- `Plugin.cs` — full patch: Harmony wiring, `DialogXrPrefix` (prefix→false on Sync*),
  `TryPatchConvHooks` (lazy retry), `ConvStartPost`, `DialogFollowBinder` wiring,
  scan tick (~line 467).
- `DialogHeadFollow.cs` — follower (LateUpdate overwrite of Target rect, lazy cone,
  damped, sphere-cast clipping escape with self-collider parking) + `DialogFollowBinder`.
- `VR_DIALOG_PATCH.md` — original design doc.
- `NOTES.md` — placement paths + open questions.
- `README_EXPERT.md` — problem statement, timeline, suspects, what we need back.
- `runtime_dialog_log_excerpt.log` — filtered in-game log (20:41 run): proof hooks
  fire (`conv hooks installed via lazy retry`, `controller instance registered` ×3)
  and that attach/follow lines were absent pre-v3.4 (Debug.Log vs BepInEx log).

## Runtime evidence (current state)
Hooks fire, instances register; box still visually fixed. Suspects ranked in
README_EXPERT.md: (1) rootCanvas screen-space ⇒ rect transform writes visually inert;
(2) pink frame/text separate world roots; (3) per-frame vanilla rewrite / ParentLocal
parenting fight; (4) attach never happens (v3.4 logs will prove).
