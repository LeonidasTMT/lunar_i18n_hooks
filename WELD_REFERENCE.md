# WELD REVERT REFERENCE — verbatim from working build (md5 1eaebe07…)

## 1. Multi-root weld cache + [weld] log (PumpFromGameUpdate)
```csharp
            if (_uiCaches == null || now - _uiCacheMs > 2000)
            {
                _uiCacheMs = now;
                _uiCaches = new System.Collections.Generic.List<Transform>();
                foreach (var f in Active)
                {
                    if (f == null || f.Owned == null) continue;
                    for (Transform p = f.Owned.parent; p != null; p = p.parent)
                    {
                        bool hasConv = false;
                        foreach (Transform ch in p)
                            if (ch.name.StartsWith("Canvas - Conv")) { hasConv = true; break; }
                        if (hasConv)
                        {
                            bool dup = false;
                            foreach (var u in _uiCaches) if (u == p) { dup = true; break; }
                            if (!dup) _uiCaches.Add(p);
                            break;
                        }
                    }
                }
                var names = new System.Text.StringBuilder();
                int n = 0;
                foreach (var ui in _uiCaches)
                    foreach (Transform ch in ui)
                        if (ch.name.StartsWith("Canvas - Conv")) { n++; names.Append(ch.name).Append(' '); }
                _log.LogInfo(string.Format("[weld] uiCaches={0} convRoots={1} [{2}]", _uiCaches.Count, n, names));
            }
```

## 2. Weld pose loop
```csharp
            if (_uiCaches != null)
                foreach (var ui in _uiCaches)
                {
                    if (ui == null) continue;
                    foreach (Transform ch in ui)
                        if (ch.name.StartsWith("Canvas - Conv"))
                            ch.SetPositionAndRotation(_sharedPos, _sharedRot);
                }

```

## 3. Consumer gating
```csharp
            // three visual consumers, one authoritative pose — no independent math
            foreach (var f in Active)
                if (f != null && f._snapped && f.Owned != null &&
                    f.Owned.gameObject.activeInHierarchy) f.ApplyCentralPose(cam);
```

## 4. ApplyCentralPose (position + rigid moves, TMP rotation skipped)
```csharp
        internal void ApplyCentralPose(Camera cam)
        {
            var own = Owned;
            if (own == null) return;
            own.SetPositionAndRotation(_sharedPos, _sharedRot);
            _lastPos = _sharedPos; _lastRot = _sharedRot;
            _nWrites++;
            if (!_collected) CollectMoves();
            foreach (var mv in _moves)
            {
                var t = mv.Item1;
                if (t == null) continue;
                t.position = own.TransformPoint(mv.Item2);
                // A: TMP rotation authority is AlignFacing ONLY — replaying a stale
                // Item3 here fights the 1Hz align (oscillation -> mirrored/rolled
                // text, 14:40 shots). Non-text visuals keep rigid Item3 replay.
                if (t.GetComponent<TMPro.TMP_Text>() == null)
                    t.rotation = own.rotation * mv.Item3;
                _nWrites++;
            }
            if (Ms() - _faceCheckMs > 1000) { _faceCheckMs = Ms(); FixFacingRecheck(cam); }
```

## 5. AddMove capture filters
```csharp
        private void AddMove(Transform own, Transform vis, System.Collections.Generic.HashSet<Transform> seen)
        {
            if (vis == null || vis == own || seen.Add(vis) == false) return;
            if (vis.GetComponent<Renderer>() == null && vis.GetComponent<TMPro.TMP_Text>() == null) return;
            if (vis.IsChildOf(own)) return;  // children follow the rect rigidly already
            // canvas-scoped: text belonging to a DIFFERENT canvas (sibling dialog
            // popups under the shared UI root) must not be dragged by this
            // follower's stale offsets (floating/mirrored text, 14:38-14:40)
            var ownC = own.GetComponentInParent<Canvas>();
            var visC = vis.GetComponentInParent<Canvas>();
            if (ownC != null && visC != null && ownC != visC) return;
            // D: anything under the welded canvas root rides parenting — a replayed
            // Item2 would push it sideways/into scene under the rotated rect (shot 4)
            Transform rootT = ownC != null ? ownC.transform : own;
            if (vis.IsChildOf(rootT)) return;
            _moves.Add(System.Tuple.Create(vis,
                own.InverseTransformPoint(vis.position),
                Quaternion.Inverse(own.rotation) * vis.rotation));
        }
```

## Invariants
- Weld poses EVERY Canvas - Conv* child of EVERY cached UI parent (one per LilyAsset clone).
- _sharedPos/_sharedRot = single authoritative pose; followers never compute independently.
- TMP: position-only replay (TransformPoint(Item2)); rotation authority = AlignFacing (1 Hz).
- Non-TMP visuals keep rigid own.rotation * Item3 replay.
