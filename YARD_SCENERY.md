# The outdoor games' scenery: Squish Stack's look

On 2026-12-14 the user asked for the outdoor games to match Squish Stack's forest. It was tried on Bounce Dunk first, and
after a few rounds of changes the user said "now this looks good!!!!!! can you record what we did here and do it for the
rest". This file records what was done. Follow it for every outdoor scene: a new game, a new backdrop, or a change to one.

## What the look is (from Stack's forest, `Resources/Stack/forest/*.jpg.bytes`)

- **Sky.** A deeper blue at the top fading to pale near the horizon (`#5f9fd5` > `#9dcff0` > `#d6edf2`). A soft sun:
  a pale disc (`#fbefbd`) in a wide warm glow. No warm wash over the whole scene.
- **Clouds.** White puffs (`#f5f6fa`) with a flat bottom, over a grey-blue underside (`#d5e3ef`).
- **Trees.** The main element of the look.
  - Round canopies made of circles, with a thick dark-brown outline (`#4b3b22`) all round.
  - Three greens: dark `#3f9e37`, mid `#6cc24f` (offset up-left), light highlights `#aee87c`, plus small leaf marks.
  - Brown trunks (`#7c5333`), also outlined.
  - White or pink blossom dots, or red apples (outlined `#8f1f18`).
  - Not many: it's a backyard, not a forest (the user, 2026-12-14). A sparse pale far row (no outline, washed greens)
    and a few near trees with gaps between them (about one every 150-170 px of the 780 px stage), none in front of a house.
- **Houses.** The crib's backyard house: clapboard walls (`#f6e7cf` with `#e2cca6` boards, or lavender), an orange trim
  under the eaves (`#d8691f`), white-framed windows with blue shutters (`#7cb6d3`), and a roof with lighter tile lines.
  All outlined.
- **Fence.** The crib's: weathered wooden pickets (`#ecdcbc`, outline `#6e5236`) on two rails (`#d8bf94`), faint grain
  lines, a green hedge behind (`#5daa45`) and round outlined bushes peeking over it.
- **Lawn.** A light green gradient (`#b2df8a` > `#8ccc66`) with:
  - grass blades in small three-blade fans (strokes, `#5fae46`), not filled tufts;
  - flowers;
  - no mushrooms (the user took them out, 2026-12-14);
  - grey stones with a light top line.
  - Things lower on the screen are drawn bigger.
- **Sidewalk / court.**
  - Concrete slabs (`#eee8dd` > `#dbd2c3`) under a curb (`#f8f4ec`) with a dark outlined edge (`#7d7262`).
  - Joints cut with a bevel: a dark line `#9f9483` next to a light line `#faf6ef`.
  - Speckles, a few hairline cracks, and grass blades growing over the edge.
- **Toys and props.** The same dark-brown outline. Bounce Dunk's, Hoop Climb's and Hoop Shot's hoops are gold:
  - pole and base `#e9b23a` / `#d99a1c`, with a light stripe;
  - back of the rim `#c98f14`, front `#ffcf33` with a pale shine;
  - the board white in a gold frame.

## The pieces: `YG.ST` (in `yard-games.js`, added by `webgame/patches.mjs`)

| piece | what |
|---|---|
| `ST.sky(g, y0, y1, sunX, sunY, k)` | the sky, and the sun with its glow |
| `ST.cloud(g, x, y, k)` | a cloud |
| `ST.tree(g, x, y, k, pal, seed, dots)` | a tree, its foot at (x, y), about 140 k tall. `pal`: `ST.LIVE` / `ST.MID` / `ST.PALE`. `dots`: `'white'`, `'pink'`, `'apple'` or none |
| `ST.trees(g, x0, x1, y, step, k, pal, seed, skip)` | a row of them about `step` apart (gaps, sizes and dots seeded). `skip(x)` leaves gaps, e.g. behind a house |
| `ST.house(g, x, y, k, ST.HOUSES[i])` | the crib's house, its wall's foot at y (it goes 30 px further down, behind the fence) |
| `ST.fence(g, x0, x1, fy, fh, skip)` | the crib's fence, its tops at fy, fh tall, with the hedge and bushes |
| `ST.lawn(g, x0, x1, y0, y1, o)` | blades, flowers, stones (`o.blades`, `o.flowers`, `o.bits`, `o.seed`) |
| `ST.C`, `ST.P`, `ST.rnd` | a circle as a subpath, a path, a seeded random |
| `YG.yard(p, { hz, sky, trees, fence, flowers })` | the whole shared backdrop: sky, clouds, a few trees (pale far, sparse near), fence and bushes, lawn |

The gradients are in the shared defs: `ygSkyS`, `ygSunS`, `ygGrassS`, `ygPaneS`, `ygWalkS`.

## Where each game gets it

| game | source | how |
|---|---|---|
| Bounce Dunk | `webgame/app/yg-dunk.js` | its own copy of the pieces, sliding in tiles (the first one made). Houses, fence and sidewalk; gold hoops |
| Hoop Climb | `webgame/app/yg-climb.js` | `YG.ST`: rows, houses, fence, lawn; gold hoops |
| Cornhole, Hopscotch, Penalty Kick, Bounce Up | the zip's `yg-*.js` | `YG.yard` (patched). Hopscotch's sidewalk and Bounce Up's sky and clouds are patches too |
| Ping-Pong | the zip's `yg-pong.js` | patches: sky, sun, clouds, lawn, the far row and houses, outlined trees, the crib's fence, the shed outlined, no wash |
| Hoop Shot | `webgame/app/yg-hoop.js` | colours and outlines in its camera scene (sky, clouds, hills, trees, hedges, house, fence); the gold hoop |
| Squeeze Through (park) | `Games/Park/SqueezeGame.cs` | `Resources/Park/games/squeeze-yard.png`, drawn from `YG.yard` (hz 196) by `tools/unity/park-games/squeeze-yard.mjs` |

## How to change one

- **The zip's games (and `yard-games.js`).** Their source is the old `yard-mini-games.zip`, in git history at
  `9498f61b^`, plus `webgame/patches.mjs`. Change them by adding patches, not by editing the C#.
  - To regenerate: apply the patches to the zip's file (`applyPatches(name, text)`), then
    `compileScript(name, text)` from `tools/unity/rig/jsc.mjs` into `unity/Assets/Scripts/Creatures/Js/Gen/`.
  - Check that a file you didn't mean to change comes out byte for byte the same.
  - Bounce Up's and Hoop Shot's hand edits to the C# are now in the JS. `S_yg_slide_js.cs` is still hand-edited: change it
    by hand and mirror the change in `webgame/app/yg-slide.js`.
- **`webgame/app/yg-*.js`.** Edit the JS, then recompile.
- **Rules (OPTIMIZATION.md).**
  - Draw the scenery once, then only slide it (rows in tiles, moved by transform).
  - One path per colour per piece. No group opacity: use pale colours instead.
  - Hoop Shot's yard is redrawn every frame while you walk between spots, so keep it light there (`lo`).
- **Checking.**
  - `yard-test hudshots <dir> <ids>` for the yard games.
  - `park-games huds <dir> 5 squeeze`, then `shots.mjs`, for Squeeze Through.
  - Speed is measured on the Galaxy A15 with `tools/unity/perf/lab.sh`. **Not measured yet** for this change (no phone
    was reachable).
