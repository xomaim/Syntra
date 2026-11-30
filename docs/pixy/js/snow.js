// Christmas snow: on from 1 December to 6 January. Light, and stops when the tab is hidden.
(() => {
  const d = new Date();
  if (!(d.getMonth() === 11 || (d.getMonth() === 10 && d.getDate() >= 30) || (d.getMonth() === 0 && d.getDate() <= 6))) return;
  if (matchMedia("(prefers-reduced-motion: reduce)").matches) return;
  const c = document.createElement("canvas");
  c.setAttribute("aria-hidden", "true");
  c.style.cssText = "position:fixed;inset:0;width:100%;height:100%;pointer-events:none;z-index:40";
  document.body.appendChild(c);
  const g = c.getContext("2d");
  const dark = getComputedStyle(document.body).backgroundColor.match(/\d+/g)?.slice(0, 3).reduce((a, b) => a + +b, 0) < 200;
  const ink = dark ? "255,255,255" : "150,170,190";
  let W, H, flakes;
  function size() {
    const r = devicePixelRatio || 1;
    W = c.width = innerWidth * r; H = c.height = innerHeight * r;
    const n = Math.min(160, Math.round(innerWidth * innerHeight / 11000));
    flakes = Array.from({ length: n }, () => ({ x: Math.random() * W, y: Math.random() * H, s: (1 + Math.random() * 2.6) * r, v: (.3 + Math.random() * .9) * r, w: Math.random() * 6.28 }));
  }
  size(); addEventListener("resize", size);
  let t = 0;
  (function tick() {
    if (!document.hidden) {
      g.clearRect(0, 0, W, H); t += .01;
      for (const f of flakes) {
        f.y += f.v; f.x += Math.sin(t * 2 + f.w) * .4;
        if (f.y > H + 5) { f.y = -5; f.x = Math.random() * W; }
        g.fillStyle = `rgba(${ink},${.35 + f.s / 8})`;
        g.beginPath(); g.arc(f.x, f.y, f.s, 0, 6.283); g.fill();
      }
    }
    requestAnimationFrame(tick);
  })();
})();
