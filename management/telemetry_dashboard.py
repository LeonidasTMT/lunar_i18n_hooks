#!/usr/bin/env python3
"""Lunar VR dialog telemetry dashboard - headless loopback server.
Serves latest N lines per telemetry tag from BepInEx LogOutput.log.
Open http://127.0.0.1:8765 while the game runs. No desktop focus."""
import http.server, json, os, re

LOG = r"C:/Users/User/Desktop/Docker_Containers/Lunar/BepInEx/LogOutput.log"
TAGS = ["[dist]", "[camcheck]", "[weld]", "[dialog] attach", "[dialog] snap OK",
        "[facetext]", "[dialog] dossier", "[canvas] attach", "Exception"]
PORT = 8765

def tail_tags(n=6):
    out = {t: [] for t in TAGS}
    try:
        with open(LOG, "r", encoding="utf-8", errors="replace") as f:
            lines = f.readlines()
    except OSError:
        return out
    for ln in reversed(lines):
        for t in TAGS:
            if t in ln and len(out[t]) < n:
                out[t].append(ln.split("]", 1)[-1].strip()[:220] if ln.startswith("[Info") or "[Warning" in ln or "[Error" in ln else ln.strip()[:220])
        if all(len(v) >= n for v in out.values()):
            break
    return out

PAGE = """<!doctype html><html><head><meta charset="utf-8">
<title>Lunar telemetry</title><style>
body{font:12px/1.5 Consolas,monospace;background:#111;color:#ddd;margin:12px}
h3{margin:14px 0 4px;color:#8fd3ff;font-size:13px}
pre{white-space:pre-wrap;margin:0 0 8px;color:#9f9}
</style><script>
async function refresh(){
  const r = await fetch('/data'); const d = await r.json();
  for (const k in d){ const el=document.getElementById(k.replace(/[^a-z]/gi,''));
    if(el) el.textContent = d[k].join('\\n') || '(none)'; }
}
setInterval(refresh, 2000); window.onload=refresh;
</script></head><body>
<h1>Lunar VR dialog telemetry (2s refresh)</h1>
""" + "".join(f"<h3 id='{t.replace('[','').replace(']','').replace(' ','')}'>{t}</h3><pre id='{t.replace('[','').replace(']','').replace(' ','')}'></pre>" for t in TAGS) + "</body></html>"

class H(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        if self.path == "/data":
            body = json.dumps(tail_tags()).encode()
            self.send_response(200); self.send_header("Content-Type", "application/json")
            self.send_header("Content-Length", str(len(body))); self.end_headers(); self.wfile.write(body)
        else:
            body = PAGE.encode()
            self.send_response(200); self.send_header("Content-Type", "text/html")
            self.send_header("Content-Length", str(len(body))); self.end_headers(); self.wfile.write(body)

if __name__ == "__main__":
    http.server.HTTPServer(("127.0.0.1", PORT), H).serve_forever()