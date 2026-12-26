# Lunar VR i18n runtime hook logic — dump for expert review

All runtime text flows through one Harmony prefix on `TMP_Text.set_text`.
Files here: `Plugin.cs` (hook + state machine), `DialogHeadFollow.cs` (VR placement),
`make_registers.py` (offline chapter/scene attribution, provenance side).

## 1. Offline attribution (make_registers.py)

- Bundles AES-CTR decrypted; fields extracted with UnityPy into `text_provenance.json`
  (entries `{path_id, class, field, text}`; classes `Conv`, `ConvRoute2`, …).
- **Chapter = AnimatorController membership** (`AC_CH`): every conv state index in each
  vol1 AC (`Chapter1/2/3`, `Cien202602`) → node `path_id` → chapter. AC-first always;
  filename/heuristic keywords only for nodes no AC owns.
- **Variant routing on the same node**: `Conv.*` → base unit; `Conv.WhatLove` → `_love`
  unit; `ConvRoute2.*` → `_ura` (ch2/ch3) or `chapter1_alt` (ch1).
- `AC_ORDER` state index = true in-game order; units sort by it (monotonic audit: True).
- Asset-pool exclusions (motion/IK/settings/facial override strings) never enter
  scenario lines (`Conv.MotionDetail`, `ArmIk*`, `FacialOverride*`, `Settings`, …).

## 2. Runtime translation state machine (TranslateText prefix)

Per-TMP_Text state keyed by instance id: `LastSet` (EN we last wrote),
`LastJp` (JP we last saw), `LastKey` (map key of LastJp).

Call-time identity (better than heuristics):
- `ScenarioController.OnEventEnter` prefix caches the AC node's full line:
  `ExpectedJp` = `Conv.What[0]` / `ConvRoute2.What[0]`; if `AnimatorManager.Love`
  (protected bool, scene-wide love flag) is true → `WhatLove` half primary,
  plain half cached as `ExpectedJpLove` fallback.
- Incremental frame: if `ExpectedJp.StartsWith(candidate)` (or the Love fallback),
  render THAT key's EN immediately (`ProportionalFromKey`), monotonic-clipped to the
  previous EN so the typewriter never regresses mid-line.

Family/incremental path (when no call-time identity):
1. `stripped.StartsWith(StripTags(lastSet))` → game appended chars onto what we set:
   `candidate = lastJp + appended`.
2. Prefer longest exact key the candidate still prefixes (`ProportionalFromKey` walks
   exact → longest-prefix) so splash fragments can't exact-match mid-render.
3. Hold-frame settle: if candidate exactly equals a map key, snap to full EN.
4. Pinned fallback (candidate is a fragment of lastJp): word-align the shared prefix
   and return `Monotonic(prevEn, proportionalEn)`.

`Monotonic(prev, next)`: common prefix up to first divergence; if <2 chars hold prev;
else word-align (`LastIndexOf(' ', i)`, clamped) and cut next to that point.
This is what keeps the typewriter from showing partial words; it is ALSO the source
of the "sudden switch" flaw: when the proportional EN of the growing JP diverges
from the pinned word boundary, the box can show the previous word until settle.

Known regression (current build reverted it): a "new-line compatibility gate" that
reset `lastSet/lastJp` when candidate shared no opening with LastJp FROZE the
typewriter at char 1, because the incremental branch's
`stripped.StartsWith(StripTags(lastSet))` test then compares JP against a stale EN
and falls into the pinned path whose word-alignment returns only the first EN char.
Expert question: how to detect true line boundaries WITHOUT breaking the incremental
append test — candidates:
  a) hook `TMP_Text.SetText` overload that takes full string (if game uses SetText
     with complete line) and only run incremental on `set_text` property sets;
  b) use `ExpectedJp`/`ExpectedJpLove` prefix test as the authoritative line-reset
     signal (set `lastSet=null` ONLY when the AC-entry identity is known and the
     candidate is not a prefix of it);
  c) track `ScenarioController` current node changes via the OnEventEnter prefix and
     bump a per-instance epoch; reset carry-over state when epoch changes.

## 3. VR placement (DialogHeadFollow + pads)

- `SyncToCharacterWorldXR/ScreenX` prefixes attach `DialogHeadFollow` (log
  `[dialog] head-follow attached`) and return false (skip vanilla anchor).
  **In the field this never fires (0 log hits)** → placement lives elsewhere;
  `[vrdbg] conv` telemetry dumps `conversationRect` pos/dist, canvas enabled,
  xrCamera binding every ~10 s to find the real path.
- Dialog cluster (pink frame mesh + TMP text are separate GameObjects): on first
  LateUpdate, 1.4 m sphere scan captures every Renderer/TMP_Text (camera rig excluded)
  as rigid offsets; anchor (head-forward damped) + companions all re-placed per frame.
- `VRPad` children on clickable scene-select icons widen the raycast target for VR
  pointer (`EnsureVrPads`, blanket `IPointerClickHandler/EnterHandler` debug taps
  log `[vrdbg] ENTER/CLICK <path> pad=Y|N`).

## 4. Mapping sources

`Map` built from `FINAL_pairs.txt` (1222 pairs) + 86 `edit_map.py` overrides;
`Map.ContainsKey` exact wins; prefix walk for fragments; `StripTags` removes
`<rotate=…>`/`<voffset=…>`/`<size=…>` before matching; `StripStrayCJK` strips
leftover CJK from EN after translate.