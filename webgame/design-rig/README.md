# The design's creature rig, as of 2026-12-07

The user (2026-12-07): "take all the characters and animations v7 and put them into the game repository". These are the
files of the design project's creature rig (its Characters & Animations V7 page; the design project's version 464) that
differ from what the game was built from until now: the prototype zip (`Squish Squad Prototype Nov13.zip`) with the yard
games' zip (`yard-mini-games.zip`, rive-rig v1117b) laid over it. `webgame/build.mjs` lays this folder over both (a file
here wins; `webgame/lib/prototype.mjs` `DESIGN_RIG`).

| file | was (yard zip / prototype) | now |
|---|---|---|
| rive-rig.js | 221,226 bytes (v1117b) | 250,541 bytes (v1215c) |
| rive-generic.js | 847,106 | 887,755 (v1215b) |
| mittens-moves.js | 65,809 | 74,589 (v1207c) |
| pet-anims.js | 68,125 | 79,492 |
| pet-defs.js | 22,952 | 27,844 (v1206e) |
| pet2-defs.js | 34,105 | 34,924 |
| whip-spin.js | 9,698 | 9,768 |
| pet-holds.js | (new) | 34,764 (v1215c) |

Every other file the rig uses was compared byte for byte with the design (2026-12-07) and is the same: the other move and
def scripts (house, snack, fruit, ocean, second pet group), every creature's `export/tripo/<key>/<key>-front.svg` and the
roster CSVs. So the creatures' art doesn't change, only how the rig draws and moves them.

What the design did to the rig between Nov 17 and Dec 7, as its notes list it (the design project's `CLAUDE.md` and
`docs/Character Model Fixes.md`): the Pet Shop paws fade through the body edge when a creature turns (`armOcc`), ears
that slide out from behind the head (`earSlide`), tails that fade in front of / behind the body (`tailFade`), feet kept
under the body, the outline fixes (tail shine, ghost rings, the arm's shadow, the tail root), Mittens and Duchess's paws
and their own jumps, every creature's paws 2 closer together (`armGap`), the arm extensions (the stretch tube) starting 3
further out from the shoulder and shown only in the pokes, the bath moves but Rubber duck / Blow bubbles / Sauna, and the
house stand fidgets but the 3rd (`extOn`), the yawn's arms out and a little up, Look around rebuilt for every creature
(a curious look round, the body and paws following the head; Marina, Sugarplum and Pixie turn the head less),
Avo's arms turning with her like Mittens' (the near paw tucked behind her, the far one partway round in front), Dunkie's bite staying open as he turns.

**2026-12-15 drop** (design version 478; the user: "please make sure that these updated character designs and animations are in the develop branch"):
- **Hold & squish for every creature** (`pet-holds.js` v1215c): all 118, 1,001 hold moves, each only on the spots that creature has
  (ears, nose, feet, tail where it has them), at its own tempo, pressed where its pokes land. Each has a **held-too-long**
  twin (`hold_<spot>_mad`): hold past two rounds of protest (~3.5-4.5 s) and the face turns angry, it shoves the finger off
  by force, huffs with folded arms, then can't stay cross. pet-holds now waits for every group's pokes before building.
- **Rig** (rive-rig v1215c, rive-generic v1215b): a long press past `hold[2]` jumps to `<move>_mad` and ignores the finger
  until it lifts; `sl < 0` = an angry eye slant; a long press on a spot the creature has no hold move for takes the nearest
  one it has; KIN keeps a stretched paw 11 in from the frame's left / right edge while arm extensions show.

**2026-12-15, ours (not the design's): the squish follows the finger** (rive-rig, on top of v1215c; the user, for Squish's
2D game): `I.follow` (the returned `follow(on)`, Unity's `native-host.js follow`) - a held finger that stays ~90 ms over
another spot turns the hold into that spot's hold move, blended in at its protest loop with the hold's clock (and so the
break-free) running on from the press; the dent goes with the finger; no drag-spin. Off (every other screen): unchanged.
Carry it over when the next drop's rive-rig.js replaces this one.

**2026-12-14 drop** (design version 473; the user: "please update the designs in the develop"):
- **Hold & squish for Mittens** (`pet-holds.js`, new; loaded after `pet-pokes.js` by a `webgame/patches.mjs` patch of the
  Main Menu page and listed in `tools/unity/rig/parity.mjs` RIG_SCRIPTS): 12 long-press reactions, `hold_<spot>@mittens`
  (head, ears, cheeks, nose, belly, sides, feet, tail). The rig (v1213a) plays the spot's hold move on a long press when the
  creature has one, repeats its protest part while the finger stays down, and plays the let-go when it lifts; his first
  face stays for the whole hold and is always a happy one. Other creatures keep the old squeeze. The Characters screen's
  MOVES shows them as "Hold & squish" (RiveRig.GROUPS, `only: mittens`).
- **Paws and feet in the middle when a creature turns** (rive-rig + rive-generic v1214a, every creature): only 30 % of a
  paw's / foot's resting depth shows as it turns (`sideK`), so from the side and 3/4 they sit under the middle of the body
  instead of hanging off its front. In the renderer, so every move that turns a creature gets it.
- Two patches re-pointed at the new setState (`KS(name)`) and REST (`prs`) text.

To take a newer design drop: put the design's changed rig files here, then
`node webgame/build.mjs --out webgame/test/out/unity-webgame`, `node tools/unity/rig/jsc.mjs`,
`node tools/unity/rig/bundle.mjs`, and check with `node tools/unity/rig-test/run.mjs --all` (markup for markup against the
JS). A `webgame/patches.mjs` patch that no longer matches stops the build and says which one.
