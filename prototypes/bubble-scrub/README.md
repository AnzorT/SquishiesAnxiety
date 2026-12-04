# Bubble Scrub (prototype)

The bathroom's game, as a playable sketch. The point is each squishy's clean meter: pick who needs a bath (the dirty
ones are picked for you), scrub each spot with the right tool (sponge: mud, shampoo: a messy head, swab: earwax), take
the shower off its hook and rinse, and their meter fills up. The shampoo pours from the upturned bottle, drips down
the fur and lathers pink; the ear swab makes no suds: it goes into the ear, twists, and its tip picks up the wax; the dirt sits in the fur (soft gradient smudges multiplied into it, kept on the face, off the eyes), and the dirt, suds and
shampoo ride on the drawn head through every wiggle and shake. How dirty each one is comes from its meter. No clock, no
levels, no stars; each tool is taught by a tip the first time its dirt shows up. Blitz is the coin mode (it leaves the
meters alone): dirty squishies keep arriving, three hearts, over when the line on the mat is full.
Open `index.html` in a browser (one file, nothing to install). Not in the app. In the sketch the meters live in the
browser; "Muddy them up" on the first card makes the squad dirty again, "Show the tips again" brings the tips back.

The bathroom is the player's own at its renovation tier (in the sketch, pick Tier 1-5 on the first card): the house
draws its walls, floor, ceiling and that tier's pieces, every piece facing front (`"r": 0` in the specs; the house's
default turns floor pieces to 330), the ceiling light moved to the right (`"lx"`, so it doesn't hang by the squishy's
head), and the tub's look follows the tier. Tier 5's marble walls are slow to draw: it's drawn as four tiles at once and
joined.

| File | What it is |
|---|---|
| `src/game.js` | the rules, the drawing, the sounds and the cards |
| `src/page.html` | the page's markup and styles |
| `src/art/*.svg` | the tub, taps and shower (`tools/unity/bedroom-test -- bathart src/art`) |
| `src/rooms/tier<n>.json`, `.jpg` | the bathroom at each tier, drawn by the house (`tools/unity/house-test -- kitchenbg src/rooms/tier<n>.json <out.png>`) |
| `tools/build.mjs` | packs it: `index.html` (one file) and `dist/` (the hosted page, `rigs.js` and `rooms/` beside it); the rigs come from `../sleepover/index.html` |

Speed (a phone's): the squishies out of sight don't animate and those waiting in line animate every other frame; everything
on the face (dirt, suds, shampoo, marks) is drawn once in the face's own units on two layers that the GPU moves onto the
face each frame. Measured in Chromium at a mid phone's speed (CPU 4x slower): scrubbing 10 fps before, 33 fps now.
