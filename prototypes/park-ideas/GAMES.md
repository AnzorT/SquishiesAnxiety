# Park game ideas: how to play, and how they get harder

Five quick, endless games for the Game Park. Each one is a single run: press PLAY and keep going until your three
hearts are gone. There are no levels to pass. The game starts calm and gets harder smoothly the longer you last,
like Subway Surfers. Every game plays sideways; on a phone, turn it.

To play: open `index.html` and pick a game. In the zip, open the `games` folder's `index.html` in a browser.

## The speed-up (all five games)

- **It never stops getting harder.** From the moment you press PLAY, everything eases toward top speed: about halfway
  there after 1 minute, about 85 % after 2 min 40 s, and flat out from about 4 minutes.
- **Score multiplier.** Every 30 seconds you survive, it goes up by one: x1, x2, x3 ... up to x10. A small
  "SPEED UP! x2" pops up in the top corner. The purple pill next to the score shows it, with a bar filling up to the
  next one. Every point you earn is multiplied by it, so lasting longer pays much more.
- **Three hearts.** Each game says below what costs a heart. The game over card shows your score, your best (kept in
  the browser), what you did, and the top speed you reached.

| Time survived | 0:00 | 0:30 | 1:00 | 1:30 | 2:00 | 3:00 | 4:00 | 5:00+ |
|---|---|---|---|---|---|---|---|---|
| How hard (0 % = start, 100 % = top speed) | 0 % | 30 % | 51 % | 65 % | 76 % | 88 % | 94 % | 97 % |
| Score multiplier | x1 | x2 | x3 | x4 | x5 | x7 | x9 | x10 (max from 4:30) |

The tables below give each game's numbers at the start and at top speed; in between they move smoothly with the row
above.

---

## 1. Hug It Out

Squishies wander around the living room. Worry spreads between them like a yawn, and hugs make it go away.

**How to play**
- Now and then a squishy gets worried: a grey storm cloud over its head, and it shivers.
- **Drag** any calm squishy onto a worried one (or a worried one onto a calm one). They hug, the cloud pops into hearts,
  and both glow happy for a while.
- The worry grows. Past halfway the cloud turns dark and rains, and a calm squishy who bumps into it catches a cloud too.
- A glowing squishy can't catch worry, and walking past a worried one slowly soothes it (+5).
- Two worried squishies can't help each other: "They need a calm friend!"

**Losing a heart:** a squishy's worry fills up and it bursts into tears.

**Points:** a hug scores 10, plus up to 30 more the more worried it was, plus 25 for a "Just in time!" save (worry over
75 %). Hugs less than 3 seconds apart build a combo (x2, x3 ...) that multiplies the hug.

**How it gets harder**

| | Start | Top speed |
|---|---|---|
| Squishies in the room | 5 | 10 |
| A new worried squishy every | 5.5 s | 1.1 s |
| From first cloud to tears | 13 s | 4.8 s |

---

## 2. Who's Squished?

A squishy is stuck under the Squish-O-Matic's glass plate, squashed out of shape. Guess who it is before the glass lifts.

**How to play**
- Look at the squashed squishy, then **tap** its face among the four below (keys **1-4** on a computer).
- The glass slowly lifts and the squishy puffs back into shape, so it gets easier to tell, but the sooner you guess
  the more points.
- Right: it pops up happy. Wrong: the face you picked looks sad and the right one lights up.
- The twists come in one by one at the start: squashed flat, then squeezed sideways, spinning, only its shadow, and
  only a sliver peeking out from behind the curtains. After that they're mixed.
- Later, the wrong answers are look-alikes (squishies of a similar colour).

**Losing a heart:** a wrong guess, or the glass lifting all the way before you guess ("TOO SLOW!").

**Points:** up to 100 for an instant guess, down to 20 at the last moment; more for the harder twists (sideways x1.2,
spinning x1.4, shadow and sliver x1.5) and x1.2 with look-alikes; a streak bonus of +10 per answer in a row (up to +50).

**How it gets harder**

| | Start | Top speed |
|---|---|---|
| Time until the glass is up | 6 s | 2.6 s |
| Chance the wrong answers are look-alikes (from the 5th squishy) | 30 % | 90 % |
| Pause before the next squishy | 0.95 s | 0.55 s |

---

## 3. Seesaw Snooze

Sleepy squishies in nightcaps keep landing on a giant seesaw in the bedroom at night. Keep it level so nobody slides off.

**How to play**
- A dashed mark and an arrow show where the next sleeper will land.
- Bigger squishies are heavier: their badge says **1**, **2** or **3**. The further from the middle, the more they tip it.
- **Tap** a sleeper to hop it (still asleep) to the same spot on the other side.
- The meter at the top shows the tilt: keep the ball in the green.
- After their nap (about 12-20 s) sleepers yawn, wake up and hop away happy.
- Later on, some roll over in their sleep and move one step further out.

**Losing a heart:** the seesaw stays tilted too far for too long (the low side glows red and creaks), and the sleepers on
the low side slide off and wake up crying.

**Points:** a finished nap scores 10 x its weight (10, 20 or 30), and +1 every second the seesaw is level with someone
sleeping on it.

**How it gets harder**

| | Start | Top speed |
|---|---|---|
| A new sleeper every | 4.2 s | 1.25 s |
| Heavy (weight 3) sleepers | none | 48 % of them |
| Time to drift down | 1.7 s | 1.0 s |
| Rolling over in their sleep | from 30 % of top speed | about twice as often |

---

## 4. Squish Elevator

You run the lift in the squishies' five-floor building: living room, kitchen, bathroom, bedroom and the dance club.

**How to play**
- Squishies turn up on the floors. Their bubble says which floor they want, and the ring around it is their patience.
- **Tap a floor** (its number button, or keys **1-5**) to send the lift there.
- When the doors open, riders going to this floor hop out. Then **tap** waiting squishies to hop them in.
- The lift holds 6. Squishies weigh 1, 2 or 3 (by size), shown on the meter on the car. Too heavy and the cable boings:
  "Too heavy!"
- Riders lose patience too, but half as fast.

**Losing a heart:** a squishy's patience runs out and it stomps off grumpy.

**Points:** a delivery scores 10, plus up to 20 for a quick trip ("Speedy!"). Deliveries less than 3.2 seconds apart
build a combo, up to x5.

**How it gets harder**

| | Start | Top speed |
|---|---|---|
| A new squishy every | 3.4 s | 0.95 s |
| Patience | 28 s | 11 s |

---

## 5. Squeeze Through

A squishy runs through the yard, and walls with holes keep coming. Squish into the shape of the hole to get through.

**How to play**
- **Swipe up:** stretch tall and thin, for a tall arched hole (blue).
- **Swipe down:** squash flat and wide, for a low wide hole (pink).
- **Tap:** shrink tiny, for a little round hole (gold).
- Arrow keys and space work on a computer. After each wall it springs back to normal, so every wall needs a move.
- Walls are hedges, fences and pillow forts. Golden walls are worth triple.
- Later: two walls close together, and fake-outs where the hole wobbles and changes shape on the way in.

**Losing a heart:** the wrong shape when the wall arrives: bonk!

**Points:** 10 per wall, +2 per wall in a row (up to +20), +5 for a last-moment change ("Close one!"), x3 on a golden
wall. Every 10 in a row gets a STREAK banner.

**How it gets harder**

| | Start | Top speed |
|---|---|---|
| Wall speed | 340 px/s | 860 px/s (2.5x) |
| Time between walls | 2.4 s | 1.05 s |
| Two walls close together | from 30 % of top speed | half the walls |
| Fake-out holes | from 45 % of top speed | 45 % of walls |
| Golden walls (from the 8th wall) | 13 % | 13 % |

---

These are prototypes: the numbers are first guesses, made to be tuned after playing. They all live in each game's
page, and the speed-up itself is `Kit.pace` in `kit.js`.
