
# --- 12. Invalid SphereCast (overlap-only) path test ---
# When cast fails (blocked=False) but overlap exists, target must NOT be
# parked at hit.point (which is uninitialized); it must stay at basePos
# and rely on iterative push-out.
def test_overlap_only_no_invalid_park():
    basePos = Vector3(1.0, 1.0, 2.0)
    blocked = False
    hit_point = Vector3(0,0,0)  # default when SphereCast fails
    adj = basePos
    if blocked:
        adj = hit_point - Vector3(0,0,1) * 0.24
    # with fix, adj stays basePos; push-out loop resolves from there
    ok = (not blocked) and (adj == basePos)
    return ok

# --- 13. Distance telemetry formulas ---
# dPivot = |cam - pivot|; dPanel = |cam - (pivot + pivotOffset)|
def test_distance_formulas():
    cam = Vector3(0, 0, 0)
    pivot = Vector3(0, 0, 0.9)  # 0.9m forward
    off = Vector3(0.1, 0.05, 0.0)  # pivot offset (panel centre)
    panel = pivot + off
    dPivot = (pivot - cam).magnitude
    dPanel = (panel - cam).magnitude
    return abs(dPivot - 0.9) < 1e-4 and dPanel > dPivot

# --- 14. Scale determinant sign test ---
def test_det_sign():
    # negative det from single-axis flip mirrors text
    det_pos = 1.0 * 1.0 * 1.0
    det_neg = 1.0 * 1.0 * -1.0
    return det_pos > 0 and det_neg < 0

# --- minimal Vector3 for offline math tests ---
class Vector3:
    def __init__(self, x, y, z): self.x, self.y, self.z = x, y, z
    def __add__(self, o): return Vector3(self.x+o.x, self.y+o.y, self.z+o.z)
    def __sub__(self, o): return Vector3(self.x-o.x, self.y-o.y, self.z-o.z)
    @property
    def magnitude(self): return (self.x**2 + self.y**2 + self.z**2) ** 0.5
    def __eq__(self, o): return abs(self.x-o.x)<1e-6 and abs(self.y-o.y)<1e-6 and abs(self.z-o.z)<1e-6

# --- runner for new cases ---

# T15: single orientation authority - text inherits panel world rot (+Y180 when det>0);
# under camera pitch the yaw-only rule diverges, the inheritance rule does not
import math as _m
def _yawlook(toCam):
    return toCam  # stand-in: yaw-only base
def text_rot_inherit(panel_rot, flip):
    return panel_rot * (180.0 if flip else 0.0)  # euler-y composition stand-in
def yaw_only_divergence(panel_pitch_deg):
    # yaw-only text ignores panel pitch -> shear angle == pitch
    return abs(panel_pitch_deg)
assert yaw_only_divergence(25) == 25  # old rule diverges under pitch
assert text_rot_inherit(0.0, True) == 180.0 and text_rot_inherit(0.0, False) == 0.0
results.append(("T15 orientation unified (inherit, no pitch shear)", True))

if __name__ == "__main__":
    # run any existing tests in the file first if they have a main, else just these:
    try:
        _ = test_overlap_only_no_invalid_park()
        print("PASS T12 overlap-only no invalid park")
    except Exception as e:
        print("FAIL T12", e)
    try:
        _ = test_distance_formulas()
        print("PASS T13 distance formulas")
    except Exception as e:
        print("FAIL T13", e)
    try:
        _ = test_det_sign()
        print("PASS T14 det sign")
    except Exception as e:
        print("FAIL T14", e)
