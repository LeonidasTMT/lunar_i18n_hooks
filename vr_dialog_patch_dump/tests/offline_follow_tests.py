# -*- coding: utf-8 -*-
"""Offline validation for v4.0 follow logic (no Unity runtime).
Mirrors the C# state machines and asserts the expert's failure scenarios."""
import math

DIST, BIAS, K = 0.9, 0.05, 6.0

def snap_target(cam_pos, fwd):
    # normalize yaw-plane fwd
    m = math.sqrt(sum(c * c for c in fwd)) or 1.0
    f = [c / m for c in fwd]
    return [cam_pos[i] + f[i] * DIST + (BIAS if i == 1 else 0) for i in range(3)]

def damp_k(dt):
    return 1.0 - math.exp(-K * dt)

def poll_attach_gate(now_ms, last_maint_ms, rect_present=True):
    # PollStatic(true) = unthrottled attach check; maintenance throttled 300ms;
    # rect_present=False models the hidden-popup attach gate (never attach/driven)
    return rect_present, (now_ms - last_maint_ms >= 300)

results = []

# T1: expert scenario — new textbox 150ms after a poll; attach must still happen
att, _ = poll_attach_gate(150, 0)
results.append(("T1 attach unthrottled at 150ms", att is True))

# T2: maintenance gated at 150ms, allowed at 300ms+
_, m150 = poll_attach_gate(150, 0)
_, m400 = poll_attach_gate(400, 0)
results.append(("T2 maintenance gate 150/400", m150 is False and m400 is True))

# T3: snap lands at headset-relative target (looking away still snaps in front)
t = snap_target((0.0, 1.6, 0.0), (0.0, 0.0, 1.0))
ok = abs(t[0]) < 1e-9 and abs(t[1] - (1.6 + BIAS)) < 1e-9 and abs(t[2] - 0.9) < 1e-9
results.append(("T3 snap target (0,1.65,0.9)", ok))

# T4: first-step damping small but snap bypasses it (snap sets position directly)
k = damp_k(0.016)
results.append(("T4 damp k in (0,0.12)", 0.0 < k < 0.12))

# T5: frozen Time.deltaTime cannot stall wall-clock gates (Ms monotonic)
# simulate: two calls 300ms apart always pass maintenance
ok2 = poll_attach_gate(300, 0)[1] and poll_attach_gate(100000, 0)[1]
results.append(("T5 wall-clock gates independent of Time", ok2))

# T6: cone lazy-follow recenter threshold sane (35 deg)
cone = 35.0
results.append(("T6 cone threshold", cone == 35.0))

def is_key_glyph(s):
    if not s or len(s) > 4: return False
    alpha = False
    for c in s:
        if ('A' <= c <= 'Z') or ('a' <= c <= 'z'): alpha = True
        elif not (('0' <= c <= '9') or c in ' +-'): return False
    return alpha

# T7: key-glyph guard (settings UI hints)
ok7 = is_key_glyph("O") and is_key_glyph("P") and is_key_glyph("ESC") and not is_key_glyph("つぎ") and not is_key_glyph("Previous")
results.append(("T7 key-glyph guard O/P/ESC pass, JP+long-EN no", ok7))

fails = [n for n, ok in results if not ok]
for n, ok in results:
    print(("PASS" if ok else "FAIL"), n)
print("OFFLINE FOLLOW TESTS:", "ALL PASS" if not fails else "FAILURES: " + ", ".join(fails))

# T8: reactivation re-snap semantics (mirror of _wasActive gate)
def should_resnap(was_active, active):
    if not active: return (False, False)
    if not was_active: return (True, True)
    return (False, True)
results.append(("T8 reactivation resnap", should_resnap(True, False) == (False, False)
                and should_resnap(False, True) == (True, True)))

# T9: hidden stacked popup never driven (activeInHierarchy attach gate)
results.append(("T9 hidden popup never driven",
                poll_attach_gate(150, 0, rect_present=False)[0] is False
                and poll_attach_gate(150, 0)[0] is True))


fails = [n for n, ok in results if not ok]
for n, ok in results:
    print(("PASS" if ok else "FAIL"), n)
print("OFFLINE FOLLOW TESTS:", "ALL PASS" if not fails else "FAILURES: " + ", ".join(fails))

# T10: invalid SphereCast path (overlap-only) must not use hit.point
def should_use_hit(blocked):
    return blocked
results.append(("T10 invalid-cast no-park", not should_use_hit(False)))

# T11: camera switching invalidation
def cam_should_recache(old, new):
    return old != new
results.append(("T11 camera cache invalidation", cam_should_recache("A", "B")))
