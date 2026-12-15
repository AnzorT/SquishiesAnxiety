# Bubble Scrub (prototype)

The bathroom's game, as a playable sketch. The point is each squishy's clean meter: pick who needs a bath (the dirty
ones are picked for you), scrub each spot with the right tool (sponge: mud, shampoo: a messy head, ear pick: earwax), take
the shower off its hook and rinse, and their meter fills up. Up to three sit in the tub at once (2026-12-08, the user:
"put them in the bath (total of 3)"), all one size ("they all need to be the same size in the bath": 220, where the
one being washed was 300 and the two beside it 165-170; its spots scaled to match), side by side clear of the taps'
spout: the one being washed in the middle, two soaking either side till it's their turn
(tap one to wash it now; what's scrubbed stays scrubbed), the rest wait on the mat. What to use is always on screen (the
user: "it needs to be more clear"): the next step under the tub, beside each tool what it cleans and how much is left,
the tool to use pulsing, the others dimmed while they've nothing to do; the tools are SPONGE, SHAMPOO, EAR PICK and WATER.
Picking WATER takes the shower off its hook at once: it follows the mouse (or sits over the squishy on a touch screen) on
its hose and sprays while you press. The shampoo pours from the upturned bottle, drips down
the fur and lathers pink; the ear swab makes no suds: it goes into the ear, twists, and its tip picks up the wax; the dirt sits in the fur (soft gradient smudges multiplied into it, kept on the face, off the eyes), and the dirt, suds and
shampoo ride on the drawn head through every wiggle and shake. How dirty each one is comes from its meter. No clock, no
levels, no stars, no Blitz and nothing to fail (2026-12-08, the user: "blitz mode is irrelevant and there shouldn't be
anything related to fails").
It moves like a bath (2026-12-03, the user: "its animations are not good"). The squishy sits in the water, not
behind it: a tint over its middle, a glinting waterline, a ring of foam that hugs it as it bobs, and rings on the
water. Between your scrubs it plays with its rig's own bath moves (it soaks, splashes, blows bubbles, plays with its
duck), and the last of a kind of dirt gone gets its own move once you let go: its ears rubbed after the swab, its head
after the shampoo, its face after the mud. It leans into the scrub and squishes with each stroke. Its jumps are real
jumps: a crouch, a stretch, its feet tucked, a splash and a bob landing in the water, a squash landing on the floor.
Clean, it shakes the water off, a shine sweeps its fur, and it jumps out dripping onto the towel by the tub, waves, and
goes off to the right. The sponge squashes against the fur and wipes the dirt off where it goes. The shampoo is a
see-through gel that lathers by itself if you leave it, piling a pink foam cap on the head. The shower's hose hangs
behind the squishy, its head sprays a full cone, and the suds slide down the fur as it rinses them. The suds are
shaded clumps that swell in and wobble. The dirt and suds stay behind its paws when it rubs its head.
Both its paws rest on the rim in front of the foam. The towel and the mat lie flat on the floor. The sponge comes back
to your hand when the next one jumps in. With three or more in the bath the water cools slowly, and cold water slows
the scrub a little, not a lot (2026-12-04); since 2026-12-08 cold water stops all washing till you warm it at the hot
tap (the user: "do not allow us to continue bathing them until we get it heated up again").
The squad's cards keep their faces after a bath (each card is a copy of the squishy's drawing, now with ids of its
own), and a squishy is dirty from the moment it splashes into the tub, not a second later.
There's always someone to bathe (2026-12-08, the user: "i can't play coz everyone is done, make it so i always have
players"): back on the first card with fewer than three who need a bath, the ones bathed longest ago go out to play and
come back muddy (the card says who), so there are always three for the tub.
Open `index.html` in a browser (one file, nothing to install). Not in the app. In the sketch the meters live in the
browser; "Muddy them up" on the first card makes the squad dirty again, "Show the tips again" brings back the one tip
(Duchess is ticklish).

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

Speed (a phone's): the squishies out of sight don't animate and those out of the tub animate every other frame; the
face's dirt, suds, shampoo and marks are drawn once in the face's own units on two layers the GPU moves onto the face
each frame; the paws are cut out of them only while a paw is raised over the face (resting on the rim, they're below all
the dirt); soft edges are gradients, not blurs; nothing is rewritten when it didn't change. Measured in Chromium at a mid
phone's speed (CPU 4x slower): scrubbing about 9 fps before, about 17 now; sitting still at full speed 36 fps before, 60 now.