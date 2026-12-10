# Drop the Beat (prototype)

The Dance Room's game, as a playable sketch (not in the app). The owner's design (2026-12-10): **the purpose is to build a
song from mini songs, add sound effects, then press PLAY** and watch the squad dance.

1. **WHO'S DANCING** (as before): every squishy with its fun meter, the least fun picked, up to six; the rest are the crowd.
2. **BUILD**: a row of **8 timeline slots** on the DJ table; a library of **10 clips** (5 related pairs, colour-coded: 1A+1B,
   2A+2B ...; A the intro / verse, B the chorus / drop); a palette of **8 effects** (air horn, clap, scratch, siren, woo,
   laser zap, riser, drum roll). Tap a clip to hear a short loop; drag it (mouse or finger: pointer events) into a slot;
   drag a slot to another (they swap) or out (it's removed). Drag an effect onto one of a slot's **4 beat dots**; tap a placed
   effect to take it off (or drag it to another dot). A clip followed directly by its partner (A then B; empty slots are
   skipped) **joins smoothly** (the build's riser lands on the drop) and **scores** (a glowing bar links the two slots);
   unrelated neighbours still play but **clash** (a closing filter sweep and a record-stop squeal; a red zigzag). The card
   shows the song score (0-100): clips in (20), pairs joined (10 each, up to 40), different effects (8 each, up to four kinds),
   effects placed (up to 8), minus 4 per clash.
3. **PLAY**: the song plays start to end, sample-accurately scheduled on the AudioContext clock; placed effects fire at their
   spots. The table's 8 slots become **8 live effect pads** (keys 1-8): tap them to hype the crowd. No prompts, nothing is
   missed. The crowd's **hype** starts from the build (floor = 40 % of the score), each fired effect bumps it, a tap on the
   beat lifts it (a run of them more), a tap off the beat a little; it sags back to its floor. The lights, lasers, beams, floor
   glow and the club's darkness lifting all follow the hype.
4. **Result**: stars = 1 + 1 if 0.6 x build + 0.4 x average hype >= 45 + 1 if >= 70; the fun meters fill (WHO'S DANCING flow
   kept, the rewards are Shh! Sleepover's `SleepRewards.cs` at the MEDIUM rates: fun by stars +10 / +30 / +55 / +75 x 1.15;
   coins 0 / 10 / 15 / 20).

**Still before PLAY, photos during it.** Until the song starts nothing moves: no lights, no beams, no lasers, no glow, no
frame flipping (every squishy is one still rest frame; `tools/shots.cjs` checks the room is pixel-identical a second
apart). The dancers and the crowd are **photos**, not live rigs: when a screen opens, each squishy's own rig is drawn into a
sheet of stills by posing it at exact moments (`rig._pose(state, ms)`, no real-time wait). A dancer's sheet: its own `dance`
sampled at 10 evenly spaced moments over 15 s, in order. A crowd member's: 6 frames of its arms-up `happy`, taken at the
arms-up moments of its first 5 s, in order. During PLAY one frame shows at a time and the next replaces it on each beat
(each half beat when hyped), no tweening; the squad has a tiny scale bounce on the switch, the crowd none (it only throws its
hands up). Cell 0 of each sheet is the rest pose.

The V of up to six dancers (point at the front, sides going back) and the crowd (the other owned squishies, at most 20, on the floor tiles at the back in up to three rows, never nearer than 70 px behind the V, a step darker than the squad, a soft contact shadow) are placed as before.

Dropped from the old game: the rhythm prompts, the energy drain and fizzle, the pads / faders / crossfader / turntable / BASS
knob, the first-time tips, HOW HARD (the three difficulties) and BLITZ (it needed the prompts and the drain; the hub that
held it went too). The rules text is `HOW TO PLAY` on the first card.

## Music, and swapping a clip for a recording

`src/music.js`: 10 placeholder clips made in code (oscillators and noise, nothing loads): five pairs, each with its own key,
tempo and sound: Bubblegum Bounce (100 bpm, happy pop, C), Neon Paws (108, synthwave, Am), Jelly Jam (116, disco funk, D
dorian, swung), Laser Kitty (124, rave, Fm), Moon Mochi (92, lo-fi, F, swung). Clip A is 4 bars (intro, 2 groove, a build);
clip B 6 bars (the drop): 8-14 s each. Slots join on the beat because each starts at the end of the one before it.

The clips are entries of `DropBeat.TRACKS` (`src/engine.js`), `{ id: '1A', pair, side, name, part, color, cols, bpm, bars,
form, src?, synth? }`. `synth` (set by `music.js`) renders a clip a sixteenth at a time. **To use the owner's recordings**: cut
each song into its two clips, put the files in `audio/` and give each entry `src: 'audio/1A.mp3'` (and `bpm` / `bars` of the
recording, so the slots, the beat dots and the dancers' beat all line up). `DropMusic.load()` (called at boot) fetches and
decodes them with `decodeAudioData`; a clip with a decoded buffer plays it (scheduled on the same clock) instead of the synth,
and its tap preview plays its first 8 s. Untested with real files so far (the build serves no `audio/` yet); `build.mjs`
would need to copy or inline them.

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
the speakers bigger than the characters"), pulsing a little on the beat once the song plays. They are each tier's own Club Audio piece drawn
by the house's 3D drawing code (`tools/speakers.mjs` -> `src/art`): the house caps a speaker at 1.5x in a room, so they
are pieces of their own here, not in the room picture. Tier 1: the PA on its tripod (taller, the cabinet on top);
tier 2: the pair of monitors on their riser (partly past the screen's edge); tier 3: one line-array tower on its sub, cut
from the set; tier 4: the gold horn stack; tier 5: one obsidian tower, cut from the pair. The sketch's roster is 40 of the house's squishies (`src/roster.json`: the other house games' squad of eight, then the
house roster's order): the Pet Shop rigs fetch their drawings (`export/tripo/<key>/<key>-front.svg`), and the build
serves those from the page, taken from the rig's own bundle (`unity/Assets/Resources/Rig/files.bytes`, all 122 drawings;
the 32 used add ~0.4 MB). Left out: the few whose rigs log errors in the console on some moves (Kiko, Teddy, Hoot, Leo,
Panko, Acorn, Fawn, Moss, Sprout, Dunkie: a negative or NaN ellipse inside the rig).


Open `index.html` in a browser (one file, nothing to install; landscape on a phone). In the sketch the fun meters and the
song live in the browser; on the first card "Squishies you own" (4 / 7 / 12 / 30 / all 40) sets how many the player has, "Bore
them" lowers the meters. Keys: in the build, a focused clip or effect + 1-8 puts it in that slot (an effect on its first free
dot), Enter plays it, Delete empties a focused slot; in the song, 1-8 are the pads. Every control is hit in a box of 56 stage
px or more each way, with one exception: a placed effect's tap target is its beat dot's column (29 x 66 stage px), as 4 dots
fit a slot (118 px); drop targets are the whole slot.

| File | What it is |
|---|---|
| `src/engine.js` | the rules, no drawing or sound: the clips and effects lists, `plan` (the build as a timeline), the build score, `Hype`, stars, rewards |
| `src/music.js` | the 10 clips' synths, the 8 effects, the clip previews, the song's scheduler, the rough transition (Web Audio) |
| `src/game.js` | the drawing (the club over the room, the photos, the table), the build's drags, PLAY, the cards |
| `src/page.html` | the page's markup and styles (the app's fonts inlined by the build) |
| `src/art/speaker<tier><L|R>.svg`, `speakers.json` | the speaker stacks, each tier's Club Audio piece drawn by the house's code turned in toward the floor (`node tools/speakers.mjs`) |
| `src/roster.json` | the sketch's roster past the squad of eight (the house roster's order) |
| `src/rooms/tier<n>.json`, `.jpg` | the Dance Room at each tier, drawn by the house (`tools/unity/house-test -- kitchenbg src/rooms/tier<n>.json <out.png>`, ~3 min each) |
| `tools/build.mjs` | packs it: `index.html` (one file) and `dist/` (the hosted page, `rigs.js`, `rooms/`, `fonts/` beside it); the rigs come from `../sleepover/index.html`, the roster's drawings from the rig bundle |
| `tools/bots.mjs` | simulated builds and tappers on the real rules (stars by build and by tapping): `node tools/bots.mjs 300` |
| `tools/shots.cjs` | the flow at 852 x 393 with real drags, the checks (the build is still, frames change in play, no console errors), pictures in `shots/`: `NODE_PATH=$(npm root -g) node tools/shots.cjs` |
