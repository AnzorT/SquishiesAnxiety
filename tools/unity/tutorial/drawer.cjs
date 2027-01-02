// node tools/unity/tutorial/drawer.cjs <room.png> <outDir>: the living room with the house's drawer over it, closed and up
// (Resources/House/hud: the app's own pictures, placed by hud.json), 1704 x 786 px, for screens.py.
const fs = require('fs'), path = require('path');
const { chromium } = require('playwright');
const [room, out] = process.argv.slice(2);
const R = path.join(__dirname, '../../../unity/Assets/Resources/House');
const hud = JSON.parse(fs.readFileSync(path.join(R, 'hud.json')));
const svg = (n) => fs.readFileSync(path.join(R, 'hud', n + '.xml'), 'utf8').replace(/id="/g, `id="${n}-`).replace(/url\(#/g, `url(#${n}-`).replace(/href="#/g, `href="#${n}-`);
const piece = (n, turn) => { const [x, y, w, h] = hud.pieces[n]; return `<div style="position:absolute;left:${x}px;top:${y}px;width:${w}px;height:${h}px;${turn ? `transform:rotate(${turn}deg)` : ''}">${svg(n)}</div>`; };
(async () => {
  const b = await chromium.launch();
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 2 });
  for (const [name, ty, turn] of [['closed', hud.drawer.closedTy, hud.arrow.closedDeg], ['open', hud.drawer.openTy, hud.arrow.openDeg]]) {
    await p.setContent(`<body style="margin:0;overflow:hidden;background:url(data:image/png;base64,${fs.readFileSync(room).toString('base64')}) 0 0/852px 393px"><div style="position:absolute;left:0;top:${ty}px">${piece('panel')}${piece('tab')}${piece('arrow', turn)}</div></body>`);
    await p.waitForTimeout(300);
    await p.screenshot({ path: path.join(out, `drawer-${name}.png`) });
  }
  await b.close();
})();
