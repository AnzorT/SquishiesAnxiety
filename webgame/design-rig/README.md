# The design's creature rig, as of 2026-12-07

The user (2026-12-07): "take all the characters and animations v7 and put them into the game repository". These are the
files of the design project's creature rig (its Characters & Animations V7 page; the design project's version 460) that
differ from what the game was built from until now: the prototype zip (`Squish Squad Prototype Nov13.zip`) with the yard
games' zip (`yard-mini-games.zip`, rive-rig v1117b) laid over it. `webgame/build.mjs` lays this folder over both (a file
here wins; `webgame/lib/prototype.mjs` `DESIGN_RIG`).

| file | was (yard zip / prototype) | now |
|---|---|---|
| rive-rig.js | 221,226 bytes (v1117b) | 245,781 bytes (v1207d) |
| rive-generic.js | 847,106 | 885,752 (v1207d) |
| mittens-moves.js | 65,809 | 74,741 (v1207d) |
| pet-anims.js | 68,125 | 79,492 |
| pet-defs.js | 22,952 | 27,844 (v1206e) |
| pet2-defs.js | 34,105 | 34,924 |
| whip-spin.js | 9,698 | 9,768 |
| snack-anims.js | 50,884 (v1109z, the same as the design's until Dec 7) | 51,034 (v1207d) |

Every other file the rig uses was compared byte for byte with the design (2026-12-07) and is the same: the other move and
def scripts (house, the rest of snack, fruit, ocean, second pet group), every creature's `export/tripo/<key>/<key>-front.svg` and the
roster CSVs. So the creatures' art doesn't change, only how the rig draws and moves them.

What the design did to the rig between Nov 17 and Dec 7, as its notes list it (the design project's `CLAUDE.md` and
`docs/Character Model Fixes.md`): the Pet Shop paws fade through the body edge when a creature turns (`armOcc`), ears
that slide out from behind the head (`earSlide`), tails that fade in front of / behind the body (`tailFade`), feet kept
under the body, the outline fixes (tail shine, ghost rings, the arm's shadow, the tail root), Mittens and Duchess's paws
and their own jumps, every creature's paws 2 closer together (`armGap`), the arm extensions (the stretch tube) starting 3
further out from the shoulder and shown only in the pokes, the bath moves but Rubber duck / Blow bubbles / Sauna, and the
house stand fidgets but the 3rd (`extOn`), the yawn's arms out and a little up, Look around rebuilt for every creature
(a curious look round, the body and paws following the head; Marina, Sugarplum and Pixie turn the head less), the
paws kept at the body's sides in the look moves on the generic rigs (`pawF`: they used to vanish behind the body), Dunkie's bite staying open as he turns.

To take a newer design drop: put the design's changed rig files here, then
`node webgame/build.mjs --out webgame/test/out/unity-webgame`, `node tools/unity/rig/jsc.mjs`,
`node tools/unity/rig/bundle.mjs`, and check with `node tools/unity/rig-test/run.mjs --all` (markup for markup against the
JS). A `webgame/patches.mjs` patch that no longer matches stops the build and says which one.
