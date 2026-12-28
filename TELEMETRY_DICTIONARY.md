# TELEMETRY DICTIONARY — current emitted lines (live build 1eaebe07…)

All gated by `dialogDebug=true` except where noted.

| Line | Emitter | Fields / meaning |
|---|---|---|
| `[dialog] follow` | ApplyCentralPose (1 Hz/pose-change) | `rect= rectPos= camPos= dist= snap= wr=` — wr≈0 proves write-back. (Legacy `cone/cy/ay/blocked/tp/dt/carrier` exist ONLY in ≤13:2x evidence logs.) |
| `[dialog] dossier` | attach | canvas map at attach (name/mode/sort/root/chain/wscale). |
| `[dialog] poll hb` / `sync hook fired` / `binder tick` | poll/attach carriers | attach-path liveness. |
| `[dialog] DIAG #n` / `snap FAIL` | attach diagnostics | failure branches. |
| `[dialog] animators disabled` | AttachDialogFollower | animator kill on rect+parent. |
| `[canvas] attach` | DumpCanvases one-shot | per-canvas mode/sort/wpos/wscale. |
| `[weld] uiCaches=N convRoots=M [names]` | weld cache refresh (2 s) | coverage proof; N < instance count = escaped instance. |
| `[facetext]` | proof window (attach + 2 s ×3) | per TMP: localRot, fwd, toCamDot, root, detSign, inMoves, item3. |
| `[camcheck]` (1 Hz) | PumpFromGameUpdate | `sel= xr= cyc= coll= writes= scans= act=` — coll ≤10/s; sel must track HMD. |
| `[camcensus]` | ResolveCentralCam one-shot | candidate table (stereo/controller/main). |
| `[vrdbg] CLICK/ENTER/route/conv/voiceAdvance` | input/voice hooks | input arbitration + convo state (conv every 600 setter calls). |
| `[identity]` / `[xr]` / `[freecam]` | identity/xr/freecam | identity pin, XR gate state, frecam toggle. |
| `UNROTATE` / `UNROTATE-PARENT` / `FLATTEN` | UnrotateAndWiden | canvas hierarchy normalization steps. |
| `MISS:` | translation/render audit | unmatched JP key. |
| `render_audit.txt` / `match_log.txt` | AuditRender / match log | MISMATCH/STALL pairs; match_log path is FRAGILE (relative `plugins/../../../lunar_i18n/work/`). |

Legacy-format note: any excerpt containing `tp=`/`dt=`/`cone=` predates the
14:10 centralisation; do not use them to validate current builds.