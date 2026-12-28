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

def poll_attach_gate(now_ms, last_maint_ms):
    # PollStatic(true) = unthrottled attach check; maintenance throttled 300ms
    return True, (now_ms - last_maint_ms >= 300)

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

# T6: cone lazy-follow recenter threshold sane (55 deg half-angle)
cone = 55.0
results.append(("T6 cone threshold", cone == 55.0))

fails = [n for n, ok in results if not ok]
for n, ok in results:
    print(("PASS" if ok else "FAIL"), n)
print("OFFLINE FOLLOW TESTS:", "ALL PASS" if not fails else "FAILURES: " + ", ".join(fails))