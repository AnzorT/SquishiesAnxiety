// Step 2 of sit.mjs: each pose's SVG drawn by Chrome on a clear page with the fabric grain in (Resources/Creatures/
// grain-tile.png tiled 8 x 8 as grain1024.png, which the rig's feImage href="grain" names), saved as cut-<key>.png.
// The pictures in Resources/Shop/img/sit are these cropped to the creature (alpha > 8) and scaled to 240 px tall.

const { chromium } = require('playwright'); const fs = require('fs');
(async () => {
  const grain = 'data:image/png;base64,' + fs.readFileSync('grain1024.png').toString('base64');
  const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: 900, height: 900 } });
  for (const [key, file] of process.argv.slice(2).map(a => a.split('='))) {
    const svg = fs.readFileSync(file, 'utf8').replace(/href="grain"/g, 'href="' + grain + '"');
    await p.setContent('<html><body style="margin:0;background:transparent"><div style="position:absolute;left:212px;top:212px;width:475px;height:475px">' + svg + '</div></body></html>');
    await p.waitForTimeout(50);
    await p.screenshot({ path: 'cut-' + key + '.png', omitBackground: true });
  }
  await b.close();
})();
