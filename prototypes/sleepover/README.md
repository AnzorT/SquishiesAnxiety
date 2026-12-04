# Shh! Sleepover (prototype)

A bedroom mini-game sketch. Hold to pillow fight, let go to hide, be under the quilt when Mama Paws opens the door.
Open `index.html` in a browser (one file, nothing to install). Not in the app.

| File | What it is |
|---|---|
| `src/engine.js` | the rules and the 10 levels (no drawing) |
| `src/squad.js` | how the squishies, pillows and quilt move |
| `src/view.js`, `src/page.html` | the page: the house's bedroom, the live rigs, sounds made in the browser |
| `src/room.jpg` | the bedroom, captured from the house page (tier 2 wall and window, tier 3 floor) |
| `tools/bots.mjs` | simulated players on the real rules: `node tools/bots.mjs 300` |
| `tools/build.mjs` | packs everything into `index.html` (needs the web build in `webgame/test/out/unity-house`) |
| `1-fight.png`, `2-hide.png`, `3-caught.png`, `all-three.png` | the first mock-up pictures |
