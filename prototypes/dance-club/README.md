# Drop the Beat (prototype)

The Dance Room's game, as a playable sketch: the user's mock-up of 2026-12-02 ("this is basically the game as you see it
here"). You're the DJ. At the bottom, a low, slim DJ table (the user, 2026-12-02: "it needs to look like it's a table",
then "make it bigger, and if you need, minimize the DJ booth but make the room bigger"): its top seen in perspective with
the gear standing on it as boxes in one row (the soundtrack: ◀ PLAY ▶, with its screen standing at the back showing the
track, its stars and the difficulty; the mixer: the ARP fader, four pads, the MELODY fader, the crossfader; a turntable;
the BASS knob, with the ENERGY meter's screen standing behind it), its lip and a thin front panel with the controls'
labels below. The table is a fifth of the screen (104 of 540 px), the room the rest; every control is hit in a box of
40 px or more each way on a phone held sideways (852 x 393). Above it, up to six of the squad dance on the floor in a V (the user: "a triangle
shape ... the 2 legs of the triangle"): the point at the front by the table, the sides going back-left and back-right,
smaller and higher the further back; an odd count has one at the point, an even count two side by side there; each
with a glowing ring and footprints in its colour (its pick badge's on the first card; no tags over their heads). Behind them the crowd: the player's other squishies
(owned and not dancing, at most 20, picked at random when there are more), lit by the club; lasers and stage lights over
the room. Pick a track, press PLAY, and keep the crowd's energy up: prompts land on the beat on the
booth's controls, a ring closing on each (tap the pad; slide the fader the way the arrow points; swipe the crossfader;
rub the record to scratch; on the drop, turn the BASS knob: a 3-2-1 counts it in). Every move does something to the
music (the pads play stabs, zaps, claps and a "woo" in the track's key, the faders bring the arpeggio and the melody in
and out, the crossfader swaps decks, the build thins the bass out and the knob slams it back). Good timing fills the
energy: the squad bounces bigger and pops on good hits, the lights lift, the crowd bobs harder, at HYPED the lasers
come on, at WILD the crowd jumps with its arms up, the confetti falls and the squad spins; misses drain it (a dancer stumbles), and at zero the record winds
down: the party fizzled. Each kind of move is taught by a tip the first time it comes (the set waits on it).

The point is the squad's fun meter, the house's `f` (the one need no game raised yet: the bedroom fills `e`, the
kitchen `h`, the bathroom `c`). The flow is the house games': WHO'S DANCING (every squishy with its fun meter, the least
fun picked, up to six) -> the hub (REGULAR MODE / BLITZ MODE plaques and HOW TO PLAY, as `Games/Shared/ModeHub`) ->
REGULAR: HOW HARD (EASY / MEDIUM / HARD) -> the booth (◀ ▶ through the four tracks, each with its stars on that
difficulty, a tap on the screen to change the difficulty, PLAY) -> the result (stars, each dancer's fun meter before and after). The rewards are Shh! Sleepover's as of
today (`SleepRewards.cs`, commit ee77e76), with fun for sleep: fun by stars 0-3 on easy +10 / +30 / +55 / +75, medium
x1.15, hard x1.3; coins only on medium (0 / 10 / 15 / 20) and hard (0 / 15 / 23 / 30). Stars: a set finished is one, 70 %
of a perfect set two, 88 % three (PERFECT 1, GREAT 0.8, OK 0.5, a miss 0; the drop counts three). BLITZ is the coin mode
and leaves the fun meters alone: the mix never stops, each track straight to its drop, a little faster and harder each
time, the crowd tiring faster; it ends when the energy runs out; a coin per 20 points (5..500).

Open `index.html` in a browser (one file, nothing to install; landscape on a phone). Not in the app. In the sketch the
fun meters and the stars live in the browser; on the first card "Squishies you own" (4 / 7 / 12 / 30 / all 40) sets how
many the player has (the first N of the sketch's roster: so own 7 with 6 dancing leaves 1 in the crowd, own 4 none, all
40 a crowd of 20 of the 34 others), "Bore them" lowers the meters, "Tips again" brings the tips back. Keys: 1-4 the pads, Q / A the ARP fader up / down, P / L the MELODY fader, the arrows the crossfader, space
the record, enter the BASS knob.

The room is the house's own Dance Room (`RoomModel`: `cur == "dance"`, `roundRoom`: the round wall band and the curved
floor `M-174 400 A600 300 0 0 1 1026 400`; its renovated floor the perspective plane of `HouseFlat`), drawn by the house
with the camera pulled back to show the whole round room (`"view": [-177.8, -50, 1207.6]` in the house frame's px, where
the room box sits 50 px down, so the room box x -177.8..1029.8 from y -100: the glass dome's elliptical top with its
panes, the curved wall band, the whole floor ellipse, its front edge just behind the DJ table; the user: "make the room
bigger", "the mirror glass is not in its elliptical shape". The first framing, `[0, 0, 852]`, is the house's own (box
y -50..343) and shows the dome's ellipse only as a thin strip at the top; and the game mapped the room to the stage
without the frame's 50 px, so its floor edge, its floor glow and its dome / room darkening sat ~68 px too high: the
crowd stood on the wall and the darkening cut across the dome. `shots/24-house-vs-game.jpg` sets the house's framing
beside this one) at the player's renovation tier (in
the sketch, Tier 1-5 on the first card): each tier's wall and floor (CLB-001/005 ... CLB-081/085) and a few of that
tier's pieces, every piece facing front (`"r": 0`): wall art and a sign, the ceiling light, the centerpiece light (tier
3-4's on stands, tier 5's hologram dais). No ceiling renovation: the round room's glass dome shows the sky as the house
draws it (`gls`: the weather and night, here a clear night, `"season": "sunny", "night": true` in the specs; in the
house a renovated ceiling covers the dome, so the user's "I don't see the glass" was the specs' ceiling). The light-up
floors show their first moment, as the house's room view does (`kitchenbg` now loads `disco.json` for that). The club is
laid over the picture here: the dark (lifting with the energy; only a little over the dome), the floor's back edge
glowing in the track's colours, pools of light, beams from the ceiling, lasers from the top corners. They're an accent,
not a wash (the user: "we need to make the lights dimmer in each screen"): rising from calm to HYPED to WILD, WILD at
about half its old strength.

The speaker stacks stand in the room's front corners, each turned in toward the floor (the left one 30 degrees, the
right one 330: a 3/4 view, the front and one side, the two mirrored), about 1.4x a front dancer's height (the user: "make
the speakers bigger than the characters"), pulsing a little on the beat. They are each tier's own Club Audio piece drawn
by the house's 3D drawing code (`tools/speakers.mjs` -> `src/art`): the house caps a speaker at 1.5x in a room, so they
are pieces of their own here, not in the room picture. Tier 1: the PA on its tripod (taller, the cabinet on top);
tier 2: the pair of monitors on their riser (partly past the screen's edge); tier 3: one line-array tower on its sub, cut
from the set; tier 4: the gold horn stack; tier 5: one obsidian tower, cut from the pair. The dancers are the squad on their live rigs
(RiveRig, from `../sleepover/index.html` as Bubble Scrub takes them), each dancing its own `dance` (the Pet Shop ones
their own: Bao's Steamer Shuffle, Mallow's Toasty Twirl...; the others the signature dance), bounced on the beat; `hop`
on the drop, `spin` in the wild, `idle` when the energy is low, `happy` at the end. The crowd has no live rigs (the
user: "the crowd looks like they are hovering, and they look like simple PNG pictures"): each member is drawn once in
the page from its own rig (mounted off-screen, a sheet of 12 frames: 8 of its dance 0.14 s apart, 4 of its arms-up
`happy`; its rest pose for the pick card's portrait; the rig dropped), and the sheet is played: back and forth through
the dance frames, each at its own speed and offset, the `happy` frames at WILD. They stand on the floor tiles at the back of the
floor (the user: "as far, far away from the characters as possible", then "they need to be on the floor"): up to three
rows following the floor's curved back edge, the back row 30 px in front of it (the tiles show behind their feet) and
filled first, the next ones 15 px forward each, never nearer than 70 px behind the V's back-most dancers, so an empty
stretch of floor lies between them; a row only reaches as far to the sides as the floor is that deep; packed, so a row
hides the legs of the one behind. Each is anchored where its own picture's feet are
(the lowest paint in its rest frame), with a soft contact shadow; on the beat a jump that lands on the same spot (none
when the energy is low, small in the groove, every beat when hyped, high at WILD; the shadow shrinks and fades in the
air), squash on landing, stretch in the air, a sway. Their own colours, a step darker than the squad (x0.8 in front,
x0.66 at the wall), the stage lights' pools and beams washing over them (drawn over the crowd, under the squad). Drawing the 20 sheets takes ~10 s in the
background at load (four rigs at a time, ~2 s each in real time); until its sheet is ready a member shows its rest
pose.

The sketch's roster is 40 of the house's squishies (`src/roster.json`: the other house games' squad of eight, then the
house roster's order): the Pet Shop rigs fetch their drawings (`export/tripo/<key>/<key>-front.svg`), and the build
serves those from the page, taken from the rig's own bundle (`unity/Assets/Resources/Rig/files.bytes`, all 122 drawings;
the 32 used add ~0.4 MB). Left out: the few whose rigs log errors in the console on some moves (Kiko, Teddy, Hoot, Leo,
Panko, Acorn, Fawn, Moss, Sprout, Dunkie: a negative or NaN ellipse inside the rig).

The music is made in code (`src/music.js`: oscillators and noise, no samples, nothing loads), four original tracks:
Bubblegum Bounce (100 bpm, happy pop, C major), Neon Paws (108, synthwave, A minor), Jelly Jam (116, disco funk, D
dorian, swung), Laser Kitty (124, rave, F minor). A track is intro 2 bars, groove 4, build 2, drop 6, break 2, build 2,
drop 6, outro 2: 50-62 s. The notes are scheduled ahead on the audio clock, and the moves are judged on that clock
(what's heard: minus the output latency; a touch at its event's time stamp).

How hard each is, from `node tools/bots.mjs` (simulated players with a person's timing spread, slips and finger speed;
a sloppy kid +-85 ms, a careful player +-45 ms): EASY gives a kid 2 stars (3 for the careful); on MEDIUM a kid fizzles
9-16 % of sets (2 stars otherwise), a careful player gets 3; on HARD a kid always fizzles, a casual player gets 2 stars
(fizzling 5-10 %), a careful one 3 stars two times in three. BLITZ: a kid ~60 s and ~23 coins, a careful player ~100 s
and ~76 coins (Sleepover's Blitz: about 80-90 for a good player).

| File | What it is |
|---|---|
| `src/engine.js` | the rules: the tracks' forms and charts (by difficulty), judging, the energy, Blitz's mix, the stars and rewards (no drawing) |
| `src/music.js` | the four tracks and the booth's sounds (Web Audio), and what the booth does to the music |
| `src/game.js` | the drawing (the club over the room, the crowd, the squad, the booth), the fingers, the tips and the cards |
| `src/page.html` | the page's markup and styles (the app's fonts inlined by the build) |
| `src/art/speaker<tier><L|R>.svg`, `speakers.json` | the speaker stacks, each tier's Club Audio piece drawn by the house's code turned in toward the floor (`node tools/speakers.mjs`) |
| `src/roster.json` | the sketch's roster past the squad of eight (the house roster's order) |
| `src/rooms/tier<n>.json`, `.jpg` | the Dance Room at each tier, drawn by the house (`tools/unity/house-test -- kitchenbg src/rooms/tier<n>.json <out.png>`, ~3 min each) |
| `tools/build.mjs` | packs it: `index.html` (one file) and `dist/` (the hosted page, `rigs.js`, `rooms/`, `fonts/` beside it); the rigs come from `../sleepover/index.html`, the roster's drawings from the rig bundle |
| `tools/bots.mjs` | simulated players on the real rules: `node tools/bots.mjs 300` |
| `tools/shots.cjs`, `shots/` | the main moments at a phone's landscape size (852 x 393): the cards, the table, the V of 6 / 5 / 4 / 3 with crowds of 6 / 1 / 7 / 20 / 0, play, the drop, WILD with 20, results, Blitz: `NODE_PATH=$(npm root -g) node tools/shots.cjs`; `00-before-after.jpg`: the booth and WILD before and after the room was made bigger; `00-wild-lights-before-after.jpg`: WILD before and after the lights were dimmed and the crowd moved to the back wall |
| `tools/crowd-gif.py` | after `shots.cjs`: `shots/22-crowd-moving.gif` and `23-crowd-3-frames.jpg` (the crowd at WILD); `20`, `21` are 2x close-ups of the crowd, `19` of the dome |
