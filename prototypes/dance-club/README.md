# Drop the Beat (prototype)

The Dance Room's game, as a playable sketch (not in the app). The owner's design (2026-12-10): **the purpose is to build a
song from mini songs, add sound effects, then press PLAY** and watch the squad dance.

1. **WHO'S DANCING** (as before): every squishy with its fun meter, the least fun picked, up to six; the rest are the crowd.
2. **BUILD** on the **DJ booth** (the owner's sketch, 2026-12-10), a quarter of the stage high, in three parts: the **left wing**
   (20 %) is the list of the **10 songs** (clips, colour-coded by pair: 1A+1B ...; A the verse, B the chorus), a vertical list you slide
   (touch drag or mouse wheel; momentum, then it settles on a row, springs back at the ends); tap a song to hear a sample, tap it again
   (or another) to stop / switch; drag it toward the table into a slot. A rail of two tabs, **SONGS / FX**: FX lists the **8 effects**
   (air horn, clap, scratch, siren, woo, laser zap, riser, drum roll), dragged onto a slot (it lands on the nearest of the slot's 4
   beat dots). The **middle** (60 %, the table's top, a trapezoid) has **4 slots**: drag a song in, out (removes it), or between slots
   (they swap); a placed effect is tapped to take it off (or dragged to another dot). A song followed directly by its partner (A then B)
   **joins smoothly** and **scores** (a glowing bar links the slots); unrelated neighbours **clash** (a red zigzag). The **right wing**
   (20 %): a slim bar with the song score (0-100: songs in 24, pairs joined 16 each up to 32, different effects 8 each up to 32, effects
   placed up to 12, minus 5 per clash), then **PLAY** (greyed with no slot filled) and **STOP** (greyed until the song plays). Top left:
   back, sound, clear, how to play; the hint is a small pill at the top. There is no build card any more.
3. **PLAY**: the song plays start to end, sample-accurately scheduled on the AudioContext clock; placed effects fire at their spots.
   The left wing becomes the **8 live effect pads** (a 4 x 2 grid, keys 1-8): tap them to hype the crowd; the slots show the song's
   progress and the right wing's bar is the **hype**. The crowd's hype starts from the build (floor = 40 % of the score), each fired effect
   bumps it, a tap on the beat lifts it (a run of them more), a tap off the beat a little; it sags back to its floor. The lights, lasers,
   beams, the dance floor's tiles and the club's darkness lifting all follow the hype. **STOP** ends the song at once: lights off,
   everyone still again, back to the build.
4. **Result**: stars = 1 + 1 if 0.6 x build + 0.4 x average hype >= 45 + 1 if >= 70; the fun meters fill (WHO'S DANCING flow
   kept, the rewards are Shh! Sleepover's `SleepRewards.cs` at the MEDIUM rates: fun by stars +10 / +30 / +55 / +75 x 1.15;
   coins 0 / 10 / 15 / 20).

**Still before PLAY, photos during it.** Until the song starts nothing moves: no lights, no beams, no lasers, no glow, no frame
flipping (every squishy is one still rest frame; the dance floor's tiles are dim). The dancers and the crowd are **photos**, not live
rigs: each squishy's own rig is drawn into a sheet of stills by posing it at exact moments (`rig._pose(state, ms)`, no real-time wait).
A dancer's sheet: its own `dance` sampled at **36** evenly spaced moments over 15 s, in order. A crowd member's: **8 frames of the arms
only** (the rig held on its rest pose at t = 0 with `ext({armL, armR})` set to a height, the gaze and blink held: the body, head and feet
are the same pixels in every frame; heights low -> high -> low). During PLAY every frame change is a **hard cut** (no tweening, no
bounce), locked to the song's beat clock: the squad's frame changes **6 times a beat** (about 10-12 a second), the crowd's arms **4
times a beat** (about 7-8 a second; each member starts at its own frame). Cell 0 of each sheet is the rest pose.

The V of up to six dancers (point at the front, a little higher now that the booth is taller, sides going back) and the crowd (the other owned squishies, at most 20, on the floor tiles at the back in up to three rows, never nearer than 70 px behind the V, a step darker than the squad, a soft contact shadow) are placed as before.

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

The room is the house's own Dance Room (`RoomModel`: `cur == "dance"`, `roundRoom`), drawn by the house with the camera pulled back to
show the whole round room (`"view": [-177.8, -50, 1207.6]`, `shots/24-house-vs-game.jpg`). The club uses the **black-walled variant,
tier 2** (`src/rooms/tier2.jpg`; the other tiers' pictures are no longer packed, and the first card's room-tier row is gone). The
picture's checkered floor is **painted over in code** with a black one (`floorL`, following the round room's floor ellipse; the picture's
white trim stays), and a **dance floor of 8 x 6 light-up tiles** lies in the middle of it, in the floor's perspective, under the V of
dancers, with a metal trim and a clean edge (`tileL`; the front rows go under the booth). Before PLAY the tiles are dim; in the song they
light in the club's colours, a wave per beat, brighter with the hype. The club is laid over the picture: the dark (lifting with the
energy), the floor's back edge glowing, pools of light, beams, lasers. They're an accent, not a wash, rising from calm to HYPED to WILD.

The **speaker stacks** stand in the room's front corners, each turned 30 degrees toward the floor, about 1.3x a front dancer's height.
They are drawn in code (`speakerSVG` in `src/game.js`) in the room's rendered style: black wood cabinets with soft vertical gradients
and faint grain, the light from above and the middle of the room (top faces lightest, the outer side faces darkest), a soft contact
shadow on the floor, woofers with glowing rims; before PLAY they sit in the room's dark (a dim magenta rim), in the song the stage
lights wash them in the club's colours (rims, a tint, a glow on the floor), with a small pulse on the beat. (The old house-drawn art
`src/art` and `tools/speakers.mjs` are unused.) The sketch's roster is 40 of the house's squishies (`src/roster.json`: the other house games' squad of eight, then the
house roster's order): the Pet Shop rigs fetch their drawings (`export/tripo/<key>/<key>-front.svg`), and the build
serves those from the page, taken from the rig's own bundle (`unity/Assets/Resources/Rig/files.bytes`, all 122 drawings;
the 32 used add ~0.4 MB). Left out: the few whose rigs log errors in the console on some moves (Kiko, Teddy, Hoot, Leo,
Panko, Acorn, Fawn, Moss, Sprout, Dunkie: a negative or NaN ellipse inside the rig).


Open `index.html` in a browser (one file, nothing to install; landscape on a phone). In the sketch the fun meters and the
song live in the browser; on the first card "Squishies you own" (4 / 7 / 12 / 30 / all 40) sets how many the player has, "Bore
them" lowers the meters. Keys: in the build, a focused song or effect + 1-4 puts it in that slot (an effect on its first free
dot), Enter plays it, Delete empties a focused slot; in the song, 1-8 are the pads. Touch targets are 56 stage px or more each way
(list rows 56, slots 156 x 88, PLAY / STOP 96 x 74, the rail's tabs 56 x 60), except: the live pads (51 x 58, eight fit the wing), a
placed effect's tap target (its beat dot's 39 x 44 column). Drop targets are the whole slot.

| File | What it is |
|---|---|
| `src/engine.js` | the rules, no drawing or sound: the clips and effects lists, `plan` (the build as a timeline), the build score, `Hype`, stars, rewards |
| `src/music.js` | the 10 clips' synths, the 8 effects, the clip previews, the song's scheduler, the rough transition (Web Audio) |
| `src/game.js` | the drawing (the club over the room, the photos, the table), the build's drags, PLAY, the cards |
| `src/page.html` | the page's markup and styles (the app's fonts inlined by the build) |
| `src/art/` | the old house-drawn speaker stacks (unused now) |
| `src/roster.json` | the sketch's roster past the squad of eight (the house roster's order) |
| `src/rooms/tier<n>.json`, `.jpg` | the Dance Room at each tier (only tier 2, the black walls, is packed), drawn by the house (`tools/unity/house-test -- kitchenbg src/rooms/tier<n>.json <out.png>`, ~3 min each) |
| `tools/build.mjs` | packs it: `index.html` (one file) and `dist/` (the hosted page, `rigs.js`, `rooms/`, `fonts/` beside it); the rigs come from `../sleepover/index.html`, the roster's drawings from the rig bundle |
| `tools/bots.mjs` | simulated builds and tappers on the real rules (stars by build and by tapping): `node tools/bots.mjs 300` |
| `tools/shots.cjs` | the flow at 852 x 393 with real drags, the checks (the build is still, frames change in play, no console errors), pictures in `shots/`: `NODE_PATH=$(npm root -g) node tools/shots.cjs` |
