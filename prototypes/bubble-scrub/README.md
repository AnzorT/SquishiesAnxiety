# Bubble Scrub (prototype)

The bathroom's game, as a playable sketch. One squishy at a time in the tub: pick the tool each spot asks for, rub it
clean, rinse the suds with the shower, and the next one hops in. No clock. Regular: six baths, stars by the oopses (a
wrong tool, a ticklish splash, cold water). Blitz: endless, three hearts, coins for the score.
Open `index.html` in a browser (one file, nothing to install). Not in the app.

The bathroom is the player's own at its renovation tier (in the sketch, pick Tier 1-5 on the first card): the house
draws its walls, floor, ceiling and that tier's pieces, every piece facing front (`"r": 0` in the specs; the house's
default turns floor pieces to 330), and the tub's look follows the tier.

| File | What it is |
|---|---|
| `src/game.js` | the rules, the drawing, the sounds and the cards |
| `src/page.html` | the page's markup and styles |
| `src/art/*.svg` | the tub, taps and shower (`tools/unity/bedroom-test -- bathart src/art`) |
| `src/rooms/tier<n>.json`, `.jpg` | the bathroom at each tier, drawn by the house (`tools/unity/house-test -- kitchenbg src/rooms/tier<n>.json <out.png>`) |
| `tools/build.mjs` | packs it: `index.html` (one file) and `dist/` (the hosted page, `rigs.js` and `rooms/` beside it); the rigs come from `../sleepover/index.html` |
