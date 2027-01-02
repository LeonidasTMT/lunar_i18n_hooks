# VR lock snapshot — v3.9.27 (md5 864b494cbe647f4b7a34b24e70c8acf9)

Owner-verified 2027-01-02: "working great and is the new baseline moving
forward." The one accepted residual: the dialog side is pinned at L for the
whole session (root cause: the vanilla side read falls back to the global
LastConvInstance — src=lci — whose screenOffsetX=-200; tracked for 3.9.28).

Composition: Plugin.cs + DialogHeadFollow.cs = 3.9.27 source from lunar_i18n
work/i18nmod (code L@88ca1ba, stamp a62705d). Mechanism: 2-D bias L/R placement
— the game's own screenOffsetX (x) + xrHeightOffset (y) bias the box toward the
sides/corners of the screen, camera-relative + FOV-clamped; push-out/occlusion
overrule the bias when the biased spot is infeasible. Built on the 3.9.25/3.9.26
throw regime (NeutralizeInnerRot interop throw load-bearing) with the halved
push-out margin (0.11).

Replaces lock-f2e0f7f9 (v3.7.0) as the verified-good lock for the dialog
placement lineage. dll md5 864b494cbe647f4b7a34b24e70c8acf9; code anchor
L@88ca1ba (40-char sha1 88ca1baffcf6d6edbb40eaced50d3724b09574e7).
