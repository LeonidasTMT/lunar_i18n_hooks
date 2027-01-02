# LunarI18n release changelog (SemVer)

Scheme (owner directive 2026-12-30): `MAJOR.MINOR.PATCH` — MAJOR = feature /
translation era, MINOR = mechanism / behavior round, PATCH = parameter /
telemetry / log tweak. Stamp source before build with
`lunar_i18n/tools/vr_stamp.py <semver>` (writes `BuildInfo.g.cs`, bumps the
BepInPlugin attribute); the dll then logs `[build] v… git… built…` at load.

Scope: ONE SemVer per build artifact — the single deployed `LunarI18n.dll`
and everything compiled into it. Source files never carry individual versions;
the row's git sha1 pins the exact tree (every file at once, retrievable via
`git show <sha1>:<path>`). Per-file history lives in git, per-build identity
lives in the SemVer row.

Pointer discipline: known-good CODE = 40-char sha1 (git tag, `v<semver>` at
locks plus `lock-<dllmd5>`); binaries = 32-char md5 (MD5SUMS rows + the row
below). An md5 is never a git pointer. `vr_gate.py` traceability FAILs when
the deployed dll's md5 lacks a SemVer row here.

## Bump rules (change-derived, owner directive 2026-12-30)

Every commit in an artifact's boundary is reviewed and classified; the
boundary's bump is the max severity present:

- **MINOR** — ≥1 `feat:` commit, or a mechanism added/removed, or an
  observable behavior-model change (dodge policy, placement model, route
  detection, weld/pose authority).
- **PATCH** — max severity is `fix:`/`tune:`/`perf:` code change that
  corrects or parameterizes existing behavior (margin values, tag stripping,
  build-scope fixes, telemetry).
- **no bump** — `docs:`/`test:`/`chore:`/harness-only boundaries.
- **MAJOR** — era / incompatible redesign (none in the current line).

SemVer is assigned at **owner-verdict artifacts**. Unverified candidate builds
stay md5-only dev builds (no SemVer) until a verdict attaches to them; this
keeps the experimental candidate loop out of the release line.

## Release line (current)

| SemVer | git sha1 (lunar_i18n) | dll md5 | date (local UTC+8) | changes | verdict |
|---|---|---|---|---|---|
| 3.6.0 | 6f845e4fe7187bd8cf304a20d0905197efcd8dcd | acb0ef09e289856cdff4731c6104b980 | 2026-12-30 | verbatim restore of locked baseline (519c9ef) + lock-era gate guards (6f845e4) | **FAIL** (owner 30 Dec): horizontal lock — box never moves unless camera moves vertically; follows head exactly; text box not welded to pink box. Provenance: binary under test was the candidate-13-era build (predates restore source); the 3.6.0 source tree itself is untested in VR |

Provenance note for the 3.6.0 row: the deployed binary `acb0ef09…` is the
candidate-13-era build (zero-telemetry run); it predates the restore commits.
The stamped 3.6.0 source lands in the dll at the next build; until then the
row maps the deployed md5 to the source tree that defines 3.6.0.

## Change-derived retro line (reviewed 2026-12-30, supersedes verdict-order aliases)

Shorthand legend: `H:` = folder under `lunar_i18n_hooks/` · `H@`/`L@` = git
commit in lunar_i18n_hooks / lunar_i18n · `md5:` = binary content address.
Chat-quoted 32-hex strings are md5s, never git pointers. Every label below is
an annotated git tag at its mapped commit (`git tag -l "v3.*"`,
`git checkout v3.2.0`, `git show v3.2.0`); tag messages mark them change-
derived and owner-directed.

| SemVer | dll md5 | Locate | Commits reviewed in boundary (classification) | Bump | Verdict / event (local UTC+8) | Reason for next change |
|---|---|---|---|---|---|---|
| 3.0.0 | 86c845b8… | `H:archive/snapshot_94_opt/` + `H@94d3923` | base artifact (pre-review) | — | "great good job it works" — re-quoted 29 Dec 13:33 | parallelogram/roll + clip → weld triad |
| 3.1.0 | a34a41286519a16fd6ee32f21db8bae9 | `H@f3f5df9` | 559b9e2 fix anti-clip rig-push · 5b92504 fix hardening+throttle · 78cf21a fix rename (build) · 0cf1fa9 feat clamp-weld postfix · f3f5df9 feat weld-triad port | MINOR (feat mechanisms) | "MY GOD THIS VERSION IS PERFECT STOP THE PRESSES… LOCKED BUILD" — 29 Dec 00:00 | "turn off debugging optimise etc? dont break anything" |
| 3.1.1 | 1ad65a3f… | `H@1645327` | 9852270/5b5e18a/692e0f4 docs · cdbf290/b797a4c chore strip · 1645327 fix build-qualify | PATCH (chore/perf/build-fix) | shipping pass verified satisfied | "textbox a little more forgiving… prefers above/in front" |
| 3.2.0 | 30f11853638b… | `H@ff579fb` | 1a89907 tune lateral dodge policy · cd18b05 tune hysteresis policy · ff579fb fix hits-scope | MINOR (behavior model) | "very good" — 29 Dec 00:27 | "margin of safety bigger… prefers the side" |
| 3.2.1 | 1d814a0f3ed4… | `H@16b7634` | 16b7634 tune margin 0.10→0.25 + lateral boost | PATCH (parameter) | verified in flow | "side-by-side must NOT widen the gap" |
| 3.2.2 | e9095bcb436d… | `H@5c563a3` | 5c563a3 tune directional split 0.32 side / 0.47 front | PATCH (parameter) | tested: still fronts when no space | "minimum front-on clearance… pushed right to my face" |
| 3.3.0 | 5625e66a072ca94829e4492aba4b38fc | `H@a66a275` + `H:archive/LunarI18n_5625e66a_1243AM_verified.dll` | a66a275 fix→mechanism MinCamClear 0.60 + guarded front-park | MINOR (mechanism) | "12:43 AM verified" + 29 Dec 13:36 "still correct collision physics" | "box should be fixed-or-follow depending on FOV exit" |
| 3.4.0 | 3905ceeddb06809f0e99f809be0654de | `L@6f3e233` | TL identity rebuild: feat evidence route detection + Il2Cpp list reads | MINOR (feat) | "great fully fixed lets save this as a good version" — 30 Dec 00:48; supersedes ad-hoc label "v3.1 love_fixed" | evidence flips kept missing → unique-key route |
| 3.5.0 | ec766463b7d315647c1952cee32f2502 | tag `lock-ec766463` + `H:archive/snapshot_lock_ec766463/` | e779dc6 perf de-churn · f5324ad feat weld re-port · 02ad4f4 verbatim restore · 5a98da7 test gate | MINOR (feat restore) | owner-verified working lock — 30 Dec 13:25; **rolled back + deployed 30 Dec as retest after 3.6.0 FAIL** (bin mirrored to lock dll) | verdict pending |
| 3.6.0 | acb0ef09e289856cdff4731c6104b980 | tag `v3.6.0` + `L@6f845e4` + `H:vr_dialog_patch_dump/next_candidate/` | 519c9ef feat verbatim restore · b125ba0/5962acc/01143c4/6f845e4 gate+chore+fix | MINOR (feat restore) | restored baseline; stamped release line — 30 Dec | left-pinning clearance fix awaiting verdict |
| 3.7.0 | f2e0f7f9ac5ecb34746e571681198519 | `L@8efb86e` | 3.2.0-original VR restored from repaired decompiled source (unconditional park + commit hysteresis + cone 35 intact) + love/hate route selection ported from 3.4.0/3905ceed: _routeSaysLove route/scenario evidence + What/WhatLove readers via System IList + Count/Item (r3: Plugin.cs = snapshot working_build_2026-12-30_v3.1_love_fixed VERBATIM per owner directive - verified-good love/hate implementation whole, no hand-porting; DHF = repaired 3.2.0-original decompile) | MINOR (feat port) | VERIFIED owner 30 Dec: best of both worlds so far - 3.2.0 VR + working love/hate route | re-locked archive/snapshot_lock_f2e0f7f9 + tags lock-f2e0f7f9/v3.7.0 both repos |
| 3.7.1 | baeac7f95a4a7b4832fcd3246bf75bc4 | `L@d56c46b` | (never verified - superseded) constant side-bias commit; the build actually shipped no bias code because the repair script existed at two paths (bash /tmp vs C:/tmp) and the stale copy ran; path split fixed from 3.7.2 on | PATCH | SUPERSEDED by 3.7.2 | lineage honesty note |
| 3.7.2 | a22db061a001e6cdbf517cba8e1bdeee | `L@7e95b80` | conditional deterministic side-escape (owner constraint): keep min distance from head AND NPC; when the head-forward point is sandwiched (trigger-aware OverlapSphere probe - girl collider is a trigger, ledger S8 - or head distance < CamMinDist) step EscapeShift laterally on the COMMITTED side; side commits with strict-improvement deadband so it never springs frame-to-frame, exact ties fall to +1 (deterministic tie-break); escape applied BEFORE the unconditional push-out so it never gates it (ledger S8 rule); committed side resets per attach | PATCH (tune) | verdict pending - owner in-game test | push-out untouched and unconditional; knobs dialogEscapeShift/dialogCamMinDist |
| 3.8.0 | ed17f50ef64122c53045c7cceb732dc8 | `L@66ea48f` | tight side-hug (owner: box right next to her, never in front of her face): target anchored to the game's own characterAnchor + TightShift 0.22 to her side; lateral margin applied ONLY inside her front/reverse facing cones (FrontConeDeg 60), side sector stays tight; side = toward camera with committed deadband (deterministic, no springing, no left/right bias); min distance from camera preserved; unconditional push-out still runs after the hug (ledger S8); fallback to camera-forward point when characterAnchor unresolved | MINOR (mechanism) | verdict pending - owner in-game test | knobs dialogTightShift/dialogFrontConeDeg/dialogCamMinDist |
| 3.8.1 | 9e2075f63880b5ddf6d962bdd77a07dd | `L@a84188e` | 3.8.0 side-hug never fired: ResolveCharAnchor walked the rect ancestors but the controller lives outside that chain (silent null -> fallback). Fix: DialogXrPrefix passes its own __instance controller to attach; ReadCharAnchor reads characterAnchor off it; ancestor walk kept as fallback; attach log now prints anchor name for verification | PATCH (fix) | verdict pending - owner in-game test | verify via 'anchor=' in attach log line |
| 3.8.2 | ad080357c45905034ea3ed76e96f7ef9 | `L@f9bac5a` | 3.8.1 still anchor=NULL: DialogHeadFollow's internal carrier=late attach path (DHF 1263/1369) re-attaches every poll via the 1-arg overload and clobbered CharAnchor to null. Fix: 1-arg attach preserves an existing anchor (?? ResolveCharAnchor fallback); ReadCharAnchor now logs prop/field/val probe per attach | PATCH (fix) | verdict pending - owner in-game test | verify via 'charAnchor probe' + 'anchor=' log lines |
| 3.9.0 | 39e39afa9a7a021b2803849320624a51 | `L@4ab5ee9` |
| 3.9.1 | d3ec6a877e1e9eef1fea57bf6a7d1d13 | `L@183ed80` |
| 3.9.2 | 3d4bd508cb5cba7dd9321b225a4c44ec | `L@e58caf8` |
| 3.9.3 | 7323db5ec78dececeebc19a3bcfa34a7 | `L@0eadd8b` |
| 3.9.4 | a796432f2f1a57dad78a7ae491ed684e | `L@677901d` |
| 3.9.5 | a9a0213d1631000e2bef0317919efdd5 | `L@2187426` |
| 3.9.6 | 814301df9e84bb1ef3128eb63cc821c2 | `L@690f725` |
| 3.9.7 | 246416f736d3b28c6a467abaecfcbcbd | `L@48b3453` |
| 3.9.8 | b408979fe23b7d2247a8c7a299a4a7be | `L@d26a71c` |
| 3.9.9 | cd8fb68f1a17640f31967fd60f782fd5 | `L@9df2bd6` | regression fix: binder attach sites (:1390/:1496) used 1-arg AttachDialogFollower (ctrl null -> LastCtrl null -> anchor retry dead -> anchor-NULL fallback side-commit = opposite-to-camera + bounce); now pass convInstance + LastCtrl set in 2-arg overload; banner reads BuildInfo.Version; csproj includes BuildInfo.g.cs | PATCH (fix) | verdict pending - owner restart+test | probe lines + anchor= non-NULL + no bounce | audit-driven: per-path sync telemetry (which=XR/SCREEN + Validate()/UsesXrCameraForPlacement() reflectively read, 2s dedup) + anchor probe2 (name/hierarchy path/collider inventory under CharAnchor.root) converting RE-audit UNSUPPORTED verdicts Q3c/Q5b to facts; ResolveCharAnchor IsAssignableFrom + NonPublic field symmetry | PATCH (diag+hardening) | verdict pending - owner restart+test | sync fired which= lines; anchor probe2 line | (a) anchor retry moved before gate exclusion (exclusion read CharAnchor pre-retry = always null); (b) IL_04bc unconditional val3=_lastAdjPos (unblocked evals discarded SideHug/sweep output -> distance occlusion dead + front<->side bounce on gate flips); (c) load banner v3.9.7 proves running build (log showed zero charAnchor probes = stale pre-3.9.2 process during owner tests) | PATCH (fix+diag) | verdict pending - owner MUST RESTART GAME then test | banner line + probe lines + [occ] best=0 at distance | full-body occlusion samples 6->12 (hips/knees/feet/wider shoulders): distance partial-occlusion residual = wide panel covering legs between upper-body-only samples, score read 0, sweep idle; 'fully clears' now = whole silhouette | PATCH (fix) | verdict pending - owner in-game test | distance: [occ] best=0 reachable; close range unchanged (legs already clear there) | occlusion step width-proportional: step=max(0.18, W*0.15), bound 8 steps (owner: 3.9.4 minimal diff; close range fine, distance straight-on still occluded - wide panel center spans view axis); telemetry step= added | PATCH (fix) | verdict pending - owner in-game test | [occ] step= shows scaled step; box clears at distance | occlusion lateral sweep: while covered, evaluate both sides at extra 0.18/0.36/0.54/0.72m beyond TightShift, commit least-occluded (owner: 3.9.3 works but still partially occluded); ties keep current side (stable); telemetry [occ] sc0/best/tries/side | PATCH (tune) | verdict pending - owner in-game test | expect box fully clears her silhouette at close range | flow correction: gate-blocked branch already routes to SideHug+escape (3.2.0 design); freeze was SideHug anchor-NULL neuter; SideHug now falls back to view-relative side axis while anchor unresolved (no freeze at camera-forward park); occlusion stays anchor-gated | PATCH (fix) | verdict pending - owner in-game test | expect lateral move at close range even pre-anchor; [occ] once anchor resolves | arming fixes from 3.9.1 diag evidence: (a) [gate] log proved park cast self-hits NPC Head/Chest (layer 9) at close range -> exclude CharAnchor subtree from blocker set, world geometry (Bed/Env) still blocks; (b) anchor=NULL proved characterAnchor assigned post-attach -> retry ReadCharAnchor(LastCtrl) at gated eval; hug+occlusion now arm at range | PATCH (fix) | verdict pending - owner in-game test | expect [occ] lines + lateral move at close range; anchor= non-NULL | diagnostics: log what the park SphereCast gate hits ([gate] blocked by name/layer/parent/dist once per attach) + hit name appended to follow debug line; root cause of no-op placement = blocked=1 gate early-return before SideHug/occlusion/push-out | PATCH (diag) | verdict pending - owner repro | read [gate] line to pick the precise gate fix | occlusion acceptance folded into SideHug (owner: build on current impl): analytic ray-vs-rect (local-space containment, WorldSpace-canvas gated) over 6 whole-body samples (head/eyes/chest/shoulders); if hugged spot covers body from headset and mirrored side clears, flip committed side (same deadband/state); bias before unconditional push-out (S8); fallback = current behavior; [occ] telemetry on change; knob dialogOcc | MINOR (mechanism) | verdict pending - owner in-game test | diff base 3.8.2 per owner; verify via [occ] + anchor= log lines |
| 3.9.10 | d46fde21c6f66022a26c172590793075 | `L@bc5f975` | regression fix (owner: box invisible): canvas WorldSpace conversion + rigid-root drive made UNCONDITIONAL (was gated on ForceWorldSpace=false -> fresh Popup instances stayed in overlay space; follower Lerped the box toward the far-field popup world pos, dist froze ~74.6 m); NeutralizeInnerRot rewritten index-based (decompiled foreach cast threw InvalidCastException 3127x/session under IL2CPP-to-Managed marshalling, killing the weld tail -> box unrotated) | verdict pending - owner in-game test |
| 3.9.11 | ea6cc75003b8faf7d270370412141a08 | `L@d979984` | REVERT to exact 3.9.3 (f8862da), the owner-verified-good baseline (Dec 30: "3.9.3 is good, the occlusion passes"). The 3.9.4-3.9.10 stack caused two consecutive regressions: 3.9.9 invisible box (dist froze 74.66 m) and 3.9.10 pump-death (box frozen at 6 snaps = 3.6.0-style "fixed horizontal / not welded"). DialogHeadFollow Step/LateUpdate/pump logic was byte-identical 3.9.3->HEAD; 3.9.10 pump death correlates with the NeutralizeInnerRot fix finally letting ApplyMoves run (causality unproven). Clean revert re-establishes the verified baseline; anchor + weld fixes to be re-applied one-at-a-time, owner-verified. | verdict pending - owner re-test |
| 3.9.12 | 984fc9cebee19fdbf18185e221ba315c | `L@e94c930` | occlusion Option 1 (RE_DIALOG_PLACEMENT_394 §8.2): fix the characterAnchor read path so the analytic occlusion sweep can run. Bug A: GetField adds NonPublic (characterAnchor is a private [SerializeField] field, dump.cs:159760; Public|Instance never bound it). Bug B: log member-resolution (prop/field) BEFORE the value-read + de-dup probes (SideHug retries ReadCharAnchor ~125 Hz while CharAnchor==null). Bug C: DiagErr throttle was inverted (`<` with _diagErrT=0 is never true post-boot → every swallowed exception invisible for 3 versions). Probe now decides: val=null (prefab never assigns the anchor → Option 2 decouple) vs val=<Transform> (sweep runs as-designed). Placement logic UNCHANGED — read path only. | PATCH (diag+fix) | verdict pending - owner restart+test | charAnchor probe line (prop/field/val) + DiagErr now logs; if val=Transform then [occ] lines appear + side-flip arms |
| 3.9.13 | 1864c4be3677e31af796090c681bd7ae | `L@a9bbdf0` | Re-apply the 3.9.9 binder wiring (2d9003e hunk ONLY) on the owner-verified 3.9.4 baseline: both binder attach sites (DHF:1367/:1473) pass convInstance to 2-arg AttachDialogFollower + LastCtrl set inside the overload BEFORE the weld-throw point. 3.9.12 log proved ReadCharAnchor unreachable (zero probes despite probe code string-verified in the dll: all 7 XR-prefix attaches hit inactive rects → comp==null → LastCtrl never set; binder attached ctrl=null and the InitializeAndSnap→NeutralizeInnerRot throw killed its ConvController line). Worst case (read null/throws) = placement byte-identical to 3.9.4 + log lines only; best case = anchor arms → BodyOcclusion sweep runs for the first time. NOT re-applied: 3.9.10 canvas-unconditional + weld fix (pump-death risk), 3.9.7 eval rewrite (inversion suspect), 3.9.8 IsAssignableFrom (unneeded — ctrl passed directly). | PATCH (wiring) | verdict pending - owner restart+test | charAnchor probe line at attach (val=Transform vs val=null vs DiagErr exception); [occ] only if sweep fires; placement unchanged while anchor unresolved |
| 3.9.14 | 5e4e6ed3afcf4d255621625354765bb4 | `L@785ddd5` | REVERT of 3.9.13 → restore owner-verified 3.9.4/3.9.12 behavior. 3.9.13 in-game test: "completely broke collisions." Log root cause: characterAnchor RESOLVED (val=Transform via property; probe prop=y field=n) → SideHug flipped reference frame camera-relative→NPC-relative (head=CharAnchor.position) AND armed the never-exercised occlusion sweep, which oscillates (commits winning side but not the 0.18·tries offset → box snaps back to occluded base every eval; side=±1 flip-flop; cone=41.3 over-correction outlier). Not placement math — reference-frame flip + dormant-sweep exposure. Fix-forward (separate iteration): verify characterAnchor semantics, persist sweep offset, side-flip hysteresis. | REVERT | deployed - owner restart+test | == 3.9.4/3.9.12 (collisions fixed); charAnchor probe must NOT fire |
| 3.9.15 | e807b704e569ba706ba6f24cbfe39402 | `L@6540be4` | Collider-driven occlusion avoidance - fixes the inert occlusion the 3.9.14 log exposed (blocked=1 hit=Head/Chest yet zero [occ]/charAnchor/SideHug lines: BodyOcclusion early-returns 0 when CharAnchor==null, so the 3.9.4 lateral sweep never committed -> box stayed sandwiched camera<->NPC). Step now hands the centre-SphereCast NPC collider to SideHug as NpcCollider; new NpcCoverage samples its world bounds (centre + 6 face offsets) through the SAME ray-vs-rect test as BodyOcclusion; OccScore = anchor path when CharAnchor resolves, else collider path. Winning lateral offset is PERSISTED (_pushExtra; both-sides bounded sweep <=6 tries, <=1.0m) with committed-side tie-break hysteresis -> box settles beside the NPC instead of recomputing from base every frame (fixes the 3.9.13 snap-back). Placement stays CAMERA-RELATIVE (no reference-frame flip); when no NPC collider is in view the push clears and behaviour is byte-identical to 3.9.4/3.9.14. | PATCH (fix) | deployed - owner restart+test | [occ] ref=collider lines fire when the box covers the NPC; box steps fully to her side and STAYS (no snap-back/oscillation); with NPC not in view placement == 3.9.14; charAnchor probe still absent |
| 3.9.16 | 4d8c63c30a2d7e5d83b33dc29ccfdb97 | `L@55f0416` | Oscillation fix for 3.9.15's collider-driven avoidance. Owner test log: box jittered aside<->center and flip-flopped sides ([occ] side 1/-1 flip, extra 0.16..0.96 jump; _pushExtra cycling 0->0.48->0->0.64). Root cause: the park SphereCast intermittently misses the small Head/Chest collider at the 0.9 m range edge (VR head motion) and 3.9.15 nulled NpcCollider on every miss -> hasOccRef false -> _pushExtra reset -> box re-centered -> re-push (often opposite side). Fix: NpcCollider is now a STICKY latch (captured on first hit, held for the dialog; InitializeAndSnap still resets per attach) so the STABLE NpcCoverage (independent of the flaky per-frame cast) drives avoidance -> box settles beside the NPC and stays. Destroyed collider -> Unity null-check yields 0 (safe). No placement/reference-frame/constant change vs 3.9.15. | PATCH (fix) | deployed - owner restart+test | box steps fully to her side ONCE and STAYS (no aside<->center jitter, no side flip-flop); [occ] commits once per dialog then quiet; NPC-not-in-view still == 3.9.14 |
| 3.9.17 | 7af7a13ce797c8a5a3cb16c0a2fcee27 | `L@7c4319e` | Geometric hug (owner spec) - fixes the large distance 3.9.15/3.9.16 fled to. Owner: the side-hug must use the MINIMUM distance (0.22 gap from the panel inner PLANE EDGE, not centre, to the NPC), keep the WHOLE npc visible (face/body/hands/legs), and be dead-stable (no too-close judder, no left-right bounce). The 3.9.15 sweep demanded OccScore==0 (zero coverage of all 7 collider-BOUND sample points) - a conservative proxy that over-reached to ~1.2 m lateral even when the NPC was clearly visible much nearer. Fix: replace the stop-test with a geometric hug - project the NPC collider AABB extent and the panel rect corners onto the camera side axis, commit the smallest offset putting the panel inner edge HugGap (0.22) past the NPC near silhouette. Sticky committed side + 0.02 deadband hysteresis = no left-right bounce, no boundary judder. CharAnchor screen-space sweep preserved in else branch (no gated token removed). 0.22 push-out (3.9.11-stable) untouched. New constant HugGap=0.22. | PATCH (fix) | deployed - owner restart+test | box hugs her side at a 0.22 edge-gap (minimum distance); WHOLE npc visible; dead-stable (no judder/side flip); [occ] hug lines show gap=0.22; NPC-not-in-view == 3.9.14 |
| 3.9.18 | 174abbced382e391ea942472942cd394 | `L@5fd0a63` | De-gate + charAnchor reliability + world-unit occlusion. Owner test 3.9.17 FAILED at conversation range (box still blocked the NPC). Log diagnosis: the SideHug lateral sidestep was committed only `if (_lastBlocked)` - the 0.9 m park SphereCast - so at 1-3 m the cast cannot reach the NPC, the sidestep (_lastAdjPos) was computed then DISCARDED, and the box parked head-on (blocked=0 -> dist~0.9). This inverts Ledger S8 (front-avoidance is a bias, never a gate). Second defect: the 3.9.17 hug mixed canvas units (rr.rect.width ~250) with world metres (npcRel/npcReach/HugGap), pinning Clamp(rawExtra,0,1) to extra=1 on 1182/1182 lines (constant 1.22 m shove, never adaptive); BodyOcclusion/NpcCoverage carried the SAME bug (world lx/ly tested against a canvas-unit rect -> never rejects -> OccScore pinned ~1 -> sweep inert). Fix (owner-approved Option A + charAnchor): (1) DE-GATE - commit _lastAdjPos unconditionally so the side-park applies at ANY range; the 0.9 m cast now serves only the very-near push-out. (2) charAnchor reliability - the binder attaches 1-arg (ctrl=null) and sets ConvController after, while the sync-prefix 2-arg path bails on the inactive-rect guard before ReadCharAnchor, so CharAnchor resolved null all session (zero probes); SideHug now resolves from LastCtrl ?? ConvController (probe returns to the log). (3) world units - rect.width/height x lossyScale in hug + BodyOcclusion + NpcCoverage so all occlusion math is in metres. InitializeAndSnap resets _lastProbeMs/_lastBlocked so the de-gated val3 reads a fresh _lastAdjPos on the first frame. Push-out (0.22 OverlapSphere) + Distance=0.9 untouched. | PATCH (fix) | deployed - owner restart+test | box sits to the NPC's side at ANY range (not only when the cast hits); charAnchor probe logs val=Transform; [occ] hug extra adapts in world units (not pinned 1); NPC fully visible; no head-on blocking at range |
| 3.9.19 | d771e615b075ae5c657d7f4d7eea56d9 | `L@80f386f` | Controller-chain unblock + vanilla per-line side + true billboard + gaze-follow park + close-range ramp. Root cause of the all-session-dead controller chain (3.9.18 log: 18,760 Neutralize exception lines, 0 charAnchor probes, 0 poll-attached, 38x head-follow-attached all anchor=NULL): NeutralizeInnerRot's decompiled enumerator loop hard-cast enumerator.Current (Il2CppSystem.Object) to Transform under Il2CppInterop and threw on the first child - killing ApplyMoves every frame, the snap SetPositionAndRotation, and EVERY AttachDialogFollower return (callers lost the follower; ConvController/LastCtrl never set; CharAnchor null all session; permanent camera-relative fallback). The 3.9.13 row documented this exact death; deferred as unrelated, it was the root blocker. Fix: (1) childCount/GetChild loop (same semantics, no cast); (2) try/catch around the attach snap (DiagErr attachSnap, defense in depth); (3) SideHug controller chain LastCtrl ?? ConvController ?? Plugin.LastConvInstance (ConvStartPost registry). New placement source: the game's own screenOffsetX (0x38, px, negative=left of character) + xrMetersPerScreenPixel (0x68), read every step via cached FieldInfo - when configured, the vanilla per-line side WINS (sign+magnitude, screenRight=Cross(up, horizontal gaze), clamp 1.5 m, FrontCone/CamMinDist steps kept) and the hug/sweep demotes to else-if fallback (3.9.18 extra~0.98 existed to clear the ~1.2 m conversation trigger -> dist 1.51, out of FOV). Rotation: true billboard LookRotation(boxPos-camPos, up) = yaw+pitch facing the player, no roll, old PitchBlend 0.15 blend kept as degenerate fallback (same rule in InitializeAndSnap). Park: full camera forward (pitch included) so the box follows the gaze along the vertical plane; _anchorFwd stays horizontal for side/cone/cast math. Close range: hug extra scaled by clamp((npcDist-0.55)/0.45, 0, 1) when camera-relative - encodes the owner 3.9.4 profile (<=0.55 m no occlusion possible, ~0.9 m partial, >=1 m full). Diagnostics: [side] vanilla px= per line, [dialog] vanilla-side sx=/mppx= on change, charAnchor probe returns, [occ] hug npcDist=/ramp=. ApplyMoves weld + snap + inner-rot neutralization REVIVED (all dead at runtime since the interop throw). Frozen tokens/constants unchanged. | PATCH (fix) | deployed - owner restart+test | charAnchor probe val= lines appear (chain alive); [dialog] vanilla-side sx= logs on each line change + [side] vanilla px= sign flips L/R across lines (sx=0 stays -> hug fallback); box yaws toward the player as it sits further right; box rises/falls when looking up/down; dist stays ~0.9-1.1 (no 1.51 FOV ejection); no big shove at <=0.55 m; Neutralize exception spam = 0 lines; watch the revived ApplyMoves weld for pose/animation deltas (first suspect if it misbehaves) |

## Baseline revert decision (2027-01-01, owner)

After the 3.9.9 (invisible box, dist froze 74.66 m) and 3.9.10 (3.6.0-style
pump-death: box frozen at 6 snaps) regressions, the owner chose **3.9.4** as the
revert baseline — over the briefly-deployed 3.9.11 (= exact 3.9.3 revert).
Rationale from the commentary recheck: 3.9.4 = 3.9.3 (owner-confirmed good,
"occlusion passes") + the occlusion lateral sweep, and it **predates** the 3.9.7
"SideHug output is THE target" change where the "moves opposite the camera"
physics regression entered (observed by the owner on 3.9.8). 3.9.6/3.9.7 have no
clean verdict (the 02:34 negative test ran against a stale process — verified
zero `charAnchor probe` lines). Deployed **byte-identical** `a796432f…` recovered
from hooks commit `2187426` (no rebuild drift; Plugin.cs stamp 3.9.4 matches).
Caveat: 3.9.4 still carries the `NeutralizeInnerRot` foreach that threw
InvalidCastException (3127x) in the 3.9.9 session and killed the `ApplyMoves`
weld tail; if "not welded"/weld-death recurs on this build, that is the cause and
the fix is the known index-based single change (re-apply owner-verified).

## Owner walkthrough log (30 Dec — verdict per locked version)

- **3.6.0 — FAIL.** Owner: "very basic, it is fixed on the horizontal layer
  (i.e. does not move at all unless you move the camera vertically), follows
  head position exactly, but the text box is not welded to the pink box."
  Provenance note: the binary under test was the candidate-13-era build
  (predates the restore source); the 3.6.0 source tree is untested in VR.
- **3.5.0 — passable, not ideal.** Owner: "doesnt follow on the vertical axis
  looking up and down doesnt keep it within FOV, clips through the body of the
  object, weld is correct in this version, a bit floaty."
  Mechanism map (why the gaps are structural here): vertical FOV hold-in-cone
  (2156edb / 7542c1c, candidate 1–2 era) and character-unit avoidance
  (speaker identity c8, one-unit lateral yield c11/c12) both POSTDATE this
  lock, so neither can act in it; floaty = follow application-layer smoothing.
  Weld correct ⇒ weld triad (3.1.0+) intact in this lineage.
- **Rollback deployed: 3.5.0** (lock dll `ec766463b7d315647c1952cee32f2502`,
  byte-identical from `archive/snapshot_lock_ec766463/`; bin mirrored so the
  lineage gate stays consistent). Gate note: rollback deploys a frozen
  tag-verified binary and is gate-exempt by design; the gate guards stamped
  builds.
- **3.3.0 — very decent (good).** Owner: "good horizontal and vertical follow,
  it stays within the FOV, only thing is that it clips into the body, weld is
  correct." Confirms 3.3.0's follow/FOV is the best baseline in the line;
  body-clip remains (character-unit avoidance postdates it).
- **3.2.0 rebuild WITHDRAWN — owner called it correctly on both counts.**
  The rebuild (`03d97210…`) was built from the hooks `.cs` mirror at `ff579fb`,
  but that mirror was **stale**: its DialogHeadFollow.cs was last synced at
  `08d0f4f` (pre-weld-triad era), while the dll committed at `ff579fb` was
  built from newer authoritative source that was never mirrored. The rebuild
  therefore lacked the weld triad and the lateral/hysteresis dodge policy —
  exactly the owner-observed symptoms (pink box and text box perpendicular,
  no clamping, no head follow). The original binary **was in git all along**:
  `git show ff579fb:vr_dialog_patch_dump/next_candidate/LunarI18n_deployed.dll`
  = md5 `30f11853638b8730e397892c7ecaa1d1`, byte-identical.
- **Correction:** original `30f11853…` deployed byte-identically from git and
  pinned as `archive/LunarI18n_30f11853_original.dll`. Verdict pending.
- **Hazard rule (new):** rebuilds-from-pinned-source are PROHIBITED unless the
  mirror is first verified against the committed dll (mirror-sync check: the
  `.cs` mirror must have been touched by the same commit or a later one than
  the dll it claims to describe). Recovery path for any walk version = extract
  the original dll from its commit (`next_candidate/LunarI18n_deployed.dll`),
  pin to archive, deploy. The mirror-lag class of failure (dll committed,
  `.cs` not) is now documented; gate traceability does not catch it, so the
  mirror-sync check is a manual pre-step for any rebuild.

- **Recon snapshot pinned + folder doc audit (2026-12-30):**
  `archive/snapshot_recon_320_bd1a0551/` holds the decompiled-source
  reconstruction of v3.2.0 (dll `bd1a0551fa73ae9825cb8e7ed5bab173`, repaired
  decompiled source, csproj, MD5SUMS, provenance README). Equivalence audit vs
  original: 106/106 method signatures identical, float-constant multiset
  identical, mechanism-token counts identical; byte-identity impossible across
  compilers (stated, not promised). NOT deployed. Whole-hooks-folder doc audit
  brought in line with v3.2.0: AGENTS baseline section + mirror-lag hazard,
  BUILD_AND_DEPLOY live hash + recovery paths, ledger §7 (3.2.0 rows verified
  against the decompiled source), dump MD5SUMS + staleness banner, NOTES
  banner.

Supersession: the earlier verdict-order aliases (3.0.1–3.0.7, TL "3.1.0",
3.1.1, mirror-side 3.2.0) are void; tags were deleted and re-cut change-derived
the same day (2026-12-30). Candidate builds c1–c15 carry md5s only (dev
builds, no verdict attached) and never enter the release line.