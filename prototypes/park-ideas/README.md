# Park game ideas (prototypes)

Five small playable sketches of new Game Park games, so the user can see and feel them before picking one (asked for
on 2026-12-12: "build me small prototypes in web so I can see how they look, and then I will think about which one of
them to add"). The ideas came out of the same chat: the park's five games are all thinking games (sudoku, memory,
Tower of Hanoi, a path puzzle, squishing), so these are quick, one-thumb, endless games for a high score.

| Page | Game | The idea in one line |
|---|---|---|
| `hug.html` | Hug It Out | Worry spreads through the room like a yawn; drag a calm squishy onto a worried one to hug it better |
| `guess.html` | Who's Squished? | A squishy is squashed flat under glass; guess who it is before the glass lifts |
| `seesaw.html` | Seesaw Snooze | Sleepy squishies drop onto a giant seesaw; tap one to hop it across and keep the seesaw level |
| `lift.html` | Squish Elevator | Run the lift in the squishies' building: who gets in, who gets off, don't go over the weight limit |
| `squeeze.html` | Squeeze Through | Walls with holes rush in; swipe to stretch tall, squash flat or shrink tiny to fit through |

Open `index.html` from a checkout (it loads the art and sounds from `/assets`, so it has to stay where it is), or the
packed copy: `node tools/build.mjs` writes `dist/` (the pages with the art and sounds they use beside them).

Nothing here is new art: the squishies are Squish Stack's full-body cut-outs (`assets/stack`) and Squishdoku's faces
(`assets/squishdoku/heads`: idle, happy, sad), the rooms are the Crib's (`assets/crib/rooms`), the sounds are the
mini-games' (`assets/audio`, WAV and MP3 only). Walls, seesaws, lifts and props are drawn with CSS / SVG.

## Shared (`kit.js`, `kit.css`)

- A 1280 x 720 stage scaled to fit the screen (the app plays sideways; in portrait a "Turn your phone sideways" pill).
  Everything is placed in stage pixels; `Kit.pt(e)` turns a pointer event into stage pixels.
- The top bar: the Crib's round back button (to `index.html`), the title with the Crib's brown outline, hearts, BEST,
  the score, sound on / off.
- Cards like the mini-games' (purple ring, pink fill, outlined title, pill buttons): `Kit.intro` (how to play, PLAY),
  `Kit.over` (the score, a new best, PLAY AGAIN / ALL IDEAS). The best score is kept in the browser.
- Pop-ups: `Kit.float` (+10), `Kit.burst` (hearts, stars, sparks, dots), `Kit.banner` (COMBO x3), `Kit.shake`.
- `Kit.loop(fn(dt, t))`, `Kit.swipe(target, cb)` (swipes, taps, arrow keys), `Kit.sfx(name, { rate, vol })`.
- Art: `Kit.body(key)`, `Kit.head(key, mood)`, `Kit.room(file)`, `Kit.asset(path)`, `Kit.ROSTER` (72 squishies with a
  body and faces), `Kit.name(key)`.

## The pace: no levels, it just gets faster (the user, 2026-12-12: "like subway surfer that gets harder")

Every game shares one endless climb (`Kit.pace`): it starts at PLAY, `pace.p` eases from 0 to 1 as 1 - e^(-t / 85 s)
(about half speed-up at 1 minute, near top speed from 4), and each game reads its knobs with `pace.at(easy, hard)`.
Every 30 s survived the score multiplier goes up (x1 .. x10, "SPEED UP!"; the purple pill by the score with a bar to
the next one); points and "+N" pop-ups are multiplied by it, and the game over card shows the top speed reached.

| Game | What the pace turns up (start -> top) |
|---|---|
| Hug It Out | squishies in the room 5 -> 10; a new worry every 5.5 s -> 1.1 s; first cloud to tears 13 s -> 4.8 s |
| Who's Squished? | the glass lifts in 6 s -> 2.6 s; look-alike wrong answers 30 % -> 90 % (twists still come in by round) |
| Seesaw Snooze | a sleeper every 4.2 s -> 1.25 s; heavy ones 0 -> 48 %; falling 1.7 s -> 1 s; rolling over from 30 % pace, more often |
| Squish Elevator | an arrival every 3.4 s -> 0.95 s; patience 28 s -> 11 s |
| Squeeze Through | wall speed 340 -> 860 px/s; gap 2.4 s -> 1.05 s; double walls from 30 % pace, fake-outs from 45 % |

## The games

Every game: the intro card, then play; three hearts unless said otherwise; gets harder over time; game over card.
Desktop: mouse and keys. Phone: touch.

### Hug It Out (`hug.html`)
- The Crib's living room (day), the squishies walking about on the floor and the rug (they wander, stop, turn).
- Every few seconds one gets worried: a little grey storm cloud over its head, it shivers, its colour dulls.
  Worry grows; past half the cloud darkens and rains, and calm squishies who bump into it catch a small cloud.
  At full worry it bursts into tears: a heart is lost, it cries for a moment, then settles.
- Drag any squishy onto another: if one of them is worried, they hug (both squash together, the cloud pops into hearts),
  and both glow happy for a while (they can't catch worry, and a glowing one walking past a worried one soothes it).
  Two worried ones can't help each other ("They need a calm friend!").
- Points per hug, more when the worry was high ("Just in time!"), a combo for quick hugs in a row.
  Over time: more squishies in the room (5 up to 10), worry comes faster and grows faster.

### Who's Squished? (`guess.html`)
- A squish press on a little stage: a squishy is squashed flat under a glass plate, so it's hard to tell who it is.
- Four face buttons below (idle faces); tap the right one. The glass slowly lifts and it puffs back into shape, so the
  sooner you guess, the more points. Right: it pops up happy, points; wrong: its sad face, a heart lost, the answer shown.
- Later rounds: squashed sideways, spinning, only its shadow, only a sliver peeking out, look-alikes as the wrong answers.
  A streak bonus.

### Seesaw Snooze (`seesaw.html`)
- The Crib's bedroom at night. A giant seesaw (a plank on a pivot) across the room.
- Sleepy squishies (Zzz) drift down onto the plank; where each will land is shown a moment before. Small, medium and
  big ones weigh 1, 2, 3 (shown by size and a badge). The plank tilts by the weights times their distance from the middle.
- Tap a squishy: it hops (still asleep) to the same spot on the other side. Tilted too far for too long: the low side's
  sleepers slide off and wake up crying, a heart lost.
- Each squishy naps a while, then yawns and hops away happy: points. Over time: more at once, heavier ones,
  sleepers who roll over in their sleep (move a step outward).

### Squish Elevator (`lift.html`)
- A cut-away building, five floors (each a slice of a Crib room), the lift shaft in the middle.
- Squishies turn up on the floors, each with a bubble saying the floor it wants and a patience ring.
  Each weighs 1, 2 or 3 (size); the lift holds 6 (a meter on the car).
- Tap a floor's button to send the lift there. When it stops: the ones going to this floor hop out (points, happy), and
  tapping a waiting squishy boards it. Too heavy: the cable boings, it won't fit ("Too heavy!").
- Patience runs out: it stomps off grumpy, a heart lost. Quick deliveries pay more. Over time: more arrive, faster.

### Squeeze Through (`squeeze.html`)
- The Crib's yard, side view. A squishy runs on the spot on the left; walls (a hedge, a fence, a pillow fort) slide in
  from the right, each with a hole at the bottom: tall and thin, low and wide, or tiny.
- Swipe up: stretch tall. Swipe down: squash flat and wide. Tap: shrink tiny. (Arrow keys / space too.) It springs back
  to normal after each wall.
- The right shape when the wall arrives: it squishes through (schlup), points, and more for a late change.
  The wrong shape: it bonks flat against the wall, a heart lost.
- Over time: faster walls, two close together, fake-outs (the hole changes shape on the way), golden walls for bonus.

## Files

| File | What it is |
|---|---|
| `GAMES.md` | how to play each game, its scoring, and how it gets harder (start -> top speed) |
| `index.html` | the list of ideas, a poster for each |
| `kit.js`, `kit.css` | the stage, the top bar, cards, sounds, pop-ups |
| `<game>.html` | each game: its page, its look and its rules in one file |
| `posters/*.jpg` | the lobby's cards: screenshots of each game in play |
| `tools/build.mjs` | packs `dist/` (pages + only the assets they use). Published as the artifact "Park game ideas" (two uploads: one holds at most 256 files) |
