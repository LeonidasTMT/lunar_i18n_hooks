# DEAD / INERT CODE REGISTER (confirmed by grep, no callers or gated off)

| Symbol | Where | Status |
|---|---|---|
| `ForceWorldSpace` knob | Plugin.cs:106/856 | READ-never-used; WorldSpace flip + rescale + RigidRoot + Harmonize run UNCONDITIONALLY (P:1919-1934). RETIRED — do not document as functional. |
| `EnsureVrPads` / `Pad` | Plugin.cs:1409+ | Gated on `CameraType.VR` which is editor-only in this player build → never activates on the rig. |
| `TryVanillaPlacement` + `SuppressVanilla` | DHF:874, P:2009-2012 | Removed from the continuous path; code remains (prefix still toggles the flag). `Public|Instance` lookup would fail for private WorldXR anyway. |
| `ResolveCam` (snap/CollectMoves) | DHF:845 | DIVERGENT precedence vs `ResolveCentralCam` (controller→stereo→main vs stereo→controller→main). Snap may use a different camera than the pump; `match=` on snap OK hints at it. |
| `DialogFollowBinder.Update` | DHF:1063 | Injected MonoBehaviour Update never pumped in IL2CPP trampoline; full attach body duplicated there — dead in practice. |
| `CompatibleJp` / `ReadWhatList` / `PrefixEnFull` / `PrefixEn` | Plugin.cs:1071/1260/1499/1512 | No callers (translation engine superseded). |
| `_expectedWhat` | Plugin.cs:342/1109 | Write-only, never read. |
| `ClearSpot` | DHF:455 | Superseded by snapshot push-out migration; no callers. |
| `OnEnable/OnDisable` Active registry | DHF:50-51 | Present despite "never rely on lifecycle" doctrine; harmless but scene-reload pruning relies on fake-null (see LIFECYCLE). |

Cleanup policy: keep for reference while debugging; delete only together with a
ledger entry so the revert anchors stay truthful.