# snapshot_recon_320_bd1a0551 — decompiled-source reconstruction of v3.2.0

## What this is
A reconstruction of the v3.2.0 mod (owner-best-verified baseline, walk
2026-12-30) recovered from the binary itself, because the true source was
never committed anywhere (verified: pickaxe over full history of both repos,
on-disk copies, all 238 session transcripts).

- `LunarI18n_reconstructed.dll` — md5 `bd1a0551fa73ae9825cb8e7ed5bab173`.
  **NOT deployed.** Deploy slot holds the true original `30f11853…`.
- `DialogHeadFollow_Plugin_decompiled.cs` — ilspycmd output of the original
  `30f11853…`, with mechanical compile repairs only:
  34 `(ref x)` identity-cast artifacts unwrapped; 5 dropped-`isinst` ternaries
  restored (`GetValue … as T`, `componentInParent.transform as RectTransform`);
  assembly-attribute/RefSafetyRules clashes removed; `Object`/`Pointer`/`IList`/
  `IEnumerator`/`Logger` ambiguity aliases; 2 `out` keywords; 2 `op_Implicit`
  explicit calls unwrapped; 2 collection-reader sites rewritten
  reflection-faithfully (Count>0 + indexer[0] + `as string`) so they work for
  both CLR and Il2Cpp list flavors; `_rectF` MemberInfo union read via
  FieldInfo/PropertyInfo branch.
- `vr320.csproj` — single-file build project (machine-absolute HintPaths).
- `MD5SUMS.txt` — reconstruction + true-original hashes.

## Equivalence audit (reconstruction vs original binary)
- Method surface: 106 method declarations each side; signature diff EMPTY.
- Float-constant multiset (every margin/angle/dot/boost): IDENTICAL.
- Mechanism token counts: AlignFacing 2/2, NeutralizeInnerRot 3/3,
  ScaleDetSign 2/2, `_commitDir` 3/3, OverlapSphereNonAlloc 2/2, SphereCast 1/1,
  ReapplyPose 1/1.
- Byte-identity: IMPOSSIBLE (decompiled source ≠ original source; MVID/metadata;
  no compiler reproduces prior bytes). Stated as fact, not promised. The owner
  in-game verdict is the final behavioral gate.

## Role in the lineage
Base for the front-avoidance version (owner ask on 3.2.0: never land directly
in front of the NPC). If that build earns a verdict, it locks as its own
snapshot; this snapshot remains the provenance record for the reconstruction.