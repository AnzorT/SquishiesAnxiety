# Unity port: what's left (as of 2026-11-27)

The goal: the Unity app (`unity/`) matches the React Native app on `develop` exactly. Most of it is done. This file
lists what isn't, so it can be picked up item by item with Claude Code.

## The house (MY HOUSE / the crib): finished in code (2026-11-26)

Every house item in `HOUSE_PORT_PLAN.md` is ported, or confirmed not shown in the shipped app (the swings' sway,
house4's moving parts, the dev "House level" popup, the 10 s ad). Branch `ccr-5d87b564-vqdyo7`: 25fadc33 (the robot
vacuum, the kicked toy's spin), 93c53de6 (map faces and frozen weather, bUse, dozing, sounds, piece redraws), 2f388ee3
(the Movie Room's film filters, hair, speaker notes, holo pop-outs, confetti), e50c25ef (per-layer redraws, the
toolbar's inset light, the tray's wheel), 4f9d8aca (checks against the app). Checked offline against the app: the house
map (`map-frozen.mjs` + `house-test mapframe`, 0.8–2.3 % of pixels; Unity's markup is the page's to the pixel), the
house sounds (`sound-test`, within 0.5 dB).

**Left for the user: see it in the Unity Editor and on the A15** (the user, 2026-11-26: skip it here, commit). Not run
in Unity yet, so check:
- MY HOUSE opens, the rooms, the creatures walking and using things (washing, brushing, digging on the beach: their
  own house states now)
- the robot vacuum (tap the Robo-Vac's dock: it cleans, a tap again sends it home) and a kicked ball (it spins as it
  rolls)
- a fridge opening / a stove turning on changes its picture; the room doesn't stutter when it does
- the house map: the faces in the room labels, the clouds / rain / snow where the app has them
- the Movie Room: the film's look per screen tier (the old film's hair), the speakers' rings and notes on the beat, the
  holo screen's star leaping out and its confetti, the projector's whir and click, the full-screen whoosh, every TV's
  channel playing, the Dance Club playing the groove
- the beach and the yard games: how smooth they are on the phone

## The bedroom's games, Shh! Sleepover, and the squad's needs: in the code (2026-12-01, branch `ccr-4d97c36d-5fded9`)

The user's request (2026-12-01): the bedroom's button top right opens a list of the bedroom's games, as the backyard's
YARD GAMES does; picking Shh! Sleepover (the prototype on `prototype/sleepover`) asks which squishies sleep over (up to
5, each with its sleep meter), then REGULAR MODE (the nights: they get their sleep) or BLITZ MODE (coins), as Squish
Stack's and Squishdoku's hubs; the game opens only once a bed is bought; reminders when they're hungry or too tired;
and in the crib you see who's hungry or smelly. Not run in Unity or on the A15 yet: all of it is checked off Unity
(below), and the Unity-side files compile against UnityEngine's reference assemblies (2021.3; only the existing
`App/PerfLog.cs` FrameTiming calls differ there).

- **The bedroom's button** (`House/View/HouseScreen.cs` DrawSleepBtn / OpenSleep): BEDROOM GAMES where FEED SQUAD and
  YARD GAMES sit, as wide as its words; grey with a padlock until a bed is bought, gold after, NEW pulsing from the
  first bed bought until the page is opened. "A bed bought" (`House/HouseBedroom.cs`): the Bedroom's Primary Beds owned
  are more than the starter mattress the room comes with (BED-015, counted in `owned` like a bought one), so any other
  bed or a second starter. Buying the first one toasts "Shh! Sleepover unlocked! Play it in BEDROOM GAMES" (`House/HouseShop.cs`).
- **The screen** (`Games/Sleep/SleepScreen.cs`, Unity: its own camera over the house as the feeding game's;
  `Games/Sleep/SleepFlowView.cs`, plain C#): BEDROOM GAMES (the yard page's wood, "Bedroom Games", one wide card: the
  game's own pillow fight as its poster; locked: greyed with "Buy a bed in the Bedroom catalog (from N coins)") ->
  WHO'S SLEEPING OVER (every owned squishy as a card with its picture and its energy meter, the house's `e` need; the
  last squad, else the five sleepiest, picked; at most 5) -> the hub (`Games/Shared/ModeHub` with
  `Resources/Sleep/mode-regular|blitz.png`) -> the nights (10, each opened by a star on the one before) / BLITZ -> the
  night's card -> the game -> its result. Rewards (`Games/Sleep/SleepRewards.cs`, a first tuning): a night gives each
  squishy that played 10 / 35 / 60 / 100 energy for 0-3 stars (`HouseCreatures.RaiseNeed(key, "e", ...)`); Blitz pays a
  coin per 20 points (5..500) into the wallet (`HouseScreen.Earn`, set by `Menu/MenuScreen.cs`: `CribCoins` online,
  `OfflineWallet` offline). The record (stars, best Blitz, the last squad) is on the device: PlayerPrefs `sleepover.v1`.
- **The game** (`Games/Sleep/SleepEngine.cs`: engine.js's rules, line for line, checked by `tools/unity/sleep-test`;
  `SleepPlay.cs`: the drawing; `SleepArt.cs`; `SleepSounds.cs`): the player's squad on their own rigs (any creature;
  a tired one dives slower: dive x (1 + 0.6 x (1 - energy / 100))), the quilt as five strips that rise per squishy, the
  door, the feet in the light under it, Mama Paws (`mamapaws`) in her nightcap with her candle, the night, the lamp and
  the alarm clock, feathers, bursts, the HUD, the prototype's sounds on WebSynth. The pillow fight's choreography is
  simpler than the prototype's director (hops, swings, bursts). The bedroom's pictures were cut from the prototype at
  2x (`Resources/Sleep`, `art.json`: their boxes); `Editor/ProjectSetup.cs` imports them as the kitchen's (ASTC 4x4).
  Several driven creatures on one screen: `ScreenPiece.Rig` (`Ui/Screens/Pieces.cs` RigSlot) -> `App/ScreenHost.cs`
  -> `Creatures/SlotCreature.cs`. ScreenHost also shows pictures kept as bytes now (`.png.bytes` / `.jpg.bytes`).
- **The squad's needs in real time** (`House/HouseNeeds.cs`, `HouseSave` / `HouseCreatures`): while the app is closed
  hunger falls 7 an hour, energy 6, clean 4.5, fun 5 (from the save's `nt`, at most 3 days); in the house they still
  fall at the page's own rates. In the crib, a squishy standing about with a need under 30 shows it at the "Hungry..."
  line's cadence: smelly -> the rig's `stinky` loop, hungry -> `feed_want5` (no hungry / tummy move exists in the rig or
  the moves lists in git: the closest is the feeding game's "can't wait"; replace it if the newer design zip has one),
  sleepy -> `idle_yawn`. The kitchen feeding game's meals now feed the house's hunger too (`FeedScreen.MeterChanged` ->
  `RaiseNeed(key, "h", ...)`).
- **Reminders** (`App/Reminders.cs`, `Backend/PushFields.cs`, `functions/reminders.js`): the phone writes
  `push.need = { at, kind, key, name }` (the next squishy to get hungry / smelly / sleepy, moved into 9:00-21:59);
  `pushReminders` sends "Mittens is hungry! 🍎", "Mittens needs a bath 🛁", "Mittens is so sleepy 😴" once per need,
  in the two-a-day budget, not if the app was opened since. Tests: `cd functions && node reminders.test.js`.
- **Checked off Unity:** `dotnet run -c Release --project tools/unity/sleep-test -- parity` (366 runs, every event equal
  to engine.js), `tools/unity/house-test -- needs`, and `tools/unity/bedroom-test` (`shots <dir>`: every page and
  moments of the game, the squad on the compiled rig; `play <dir> <level> <keys> <energies>` + `node
  tools/unity/bedroom-test/frames.mjs <dir>`: a played night as a video; `button <room.png> <dir>`, `needs <room.png>
  <dir>`: the bedroom's button and the crib's need moves over house-test's `roompics`).
- [ ] **In the Editor and on the A15:** the button in the bedroom (both looks, NEW after buying a bed), the page, the
  squad's cards (their stills), the hub's plaques, a night and a Blitz run (holding, the five rigs, the door, Mama, the
  sounds), the energy back on the squad's meters after a night, the coins after Blitz; the crib's `stinky`,
  `feed_want5`, `idle_yawn` on every roster creature; `push.need` in Firestore; then the A15 numbers (`OPTIMIZATION.md`:
  the game with five rigs and Mama is the screen to watch).
- [ ] **Deploy** `firebase deploy --only functions:pushReminders` (with the feeding game's functions).
- [ ] **Open:** the user's real "hungry" animation, if it's in the newer design zip; the nights as a map like the other
  games (here a card of ten); the rewards' numbers.

### Shh! Sleepover's difficulties (2026-12-02, branch `develop`)

The user's request (2026-12-02): regular mode in easy, medium and hard; each a little more boost to the squad's sleep
meter than the one before; coins only on medium and hard. Not run in Unity or on the A15 yet (as the rest of the
bedroom's games, above).

- **The nights' card** (`SleepFlowView` LevelsPieces): EASY / MEDIUM / HARD tabs over the ten nights (green, gold, red);
  each difficulty has its own stars (a star opens its next night); under the grid, what the picked one does and pays
  (from `SleepRewards`, so it follows the numbers). The night's card, the HUD and the result show the difficulty's pill.
  The record (`sleepover.v1`): `s` medium's stars (yesterday's record reads as medium's), `s0` easy's, `s2` hard's, `d`
  the difficulty picked (new players: medium).
- **How each plays** (`SleepLevels.At(night, SleepDiff)`, factors in `SleepLevels.Diffs` on each night's own numbers):
  medium is the night as the prototype plays it (parity unchanged); easy gives more warning (Mama's steps x1.2, her stop
  at the door x1.35, the handle x1.35), a little more quiet between visits, half the come-backs and slippers, a longer
  alarm fuse, and 15 % more fun a second (without it easy's longer visits made its stars harder than medium's); hard
  gives less (steps x0.93, stop x0.88, handle x0.9, quiet x0.95), 25 % more come-backs and slippers, a shorter fuse.
  `dotnet run -c Release --project tools/unity/sleep-test -- diff` (200 games a night): a careful player (READER) is
  never out of hearts on easy (night 10: 2 %), on medium 53 %, on hard 82 %; the quick one (EXPERT) 0 / 40 / 73 %; a
  tired squad of five fails night 6 0 / 38 / 77 % of the time.
- **Rewards** (`SleepRewards`): sleep by stars 0-3 on easy +10 / +30 / +55 / +75, medium x1.15 (+12 / +35 / +63 / +86),
  hard x1.3 (+13 / +39 / +72 / +98); before the difficulties a night gave +10 / +35 / +60 / +100. Coins by stars:
  easy none, medium 0 / 10 / 15 / 20, hard 0 / 15 / 23 / 30 (the other games' star factors 0 / 1 / 1.5 / 2), into the
  wallet as Blitz's (`HouseScreen.Earn`). Blitz is unchanged (no difficulty; about 80-90 coins a run for a good
  player) and stays the coin mode.
- **Checked off Unity:** `sleep-test parity` (C# and engine.js the same), `sleep-test diff`, `bedroom-test shots`
  (`5b-nights-easy`, `5c-nights-hard`, `6b-night-card-hard`, `10b-result-hard`, `10c-result-easy`).
- [ ] **In the Editor and on the A15:** the tabs (tap each, the stars and the line change), a night on each, the coins
  in the wallet after a medium / hard night and none after an easy one. The tabs are drawn into the nights' card once
  per change (no per-frame drawing): no new cost expected, to be measured with the rest of the bedroom's games.

## The bathroom's game, Bubble Scrub: a web sketch only (2026-12-01, `prototypes/bubble-scrub`)

Picked by the user from three ideas (mock-ups: `tools/unity/bedroom-test -- bathmock`). The point is each squishy's
clean meter (the user: "the whole point of the game is to fill up the character clean meter"), so no levels and no
stars: pick who needs a bath (their meters shown, the dirty ones picked); how dirty each one is comes from its meter
(mud always; earwax under 60 %; a messy head under 38 %; up to six spots); the right tool on each spot (sponge: mud,
shampoo: a messy head, swab: ears) fills the meter to 90 %, the rinse with the shower (taken off its hook, on a hose)
to full. The shampoo is squeezed from the upturned bottle (a pink stream, drops that land and drip down the fur)
and rubbed into pink lather; the ear swab makes no suds (it goes into the ear from outside the
head, twists, its cotton tip picks up the wax, flecks flick out). The dirt is soft smudges multiplied into the fur and masked by the squishy's own body;
the dirt, suds and shampoo ride on the face as it's drawn each frame (from its two eyes: where they are, their tilt,
their spacing; the rig redraws its shapes and its W points stay at rest, and in a splash the face slides across the
head as it turns), the earwax on each ear's own shape, so they follow every wiggle, turn, shake and squash. Each tool is taught by a tip the first time its dirt shows up; the wrong tool only makes them grumpy for a
moment (and pulses the right one). Duchess is ticklish (a marked pink spot: slowly); on a bath of three or more the water
cools (the hot tap glows). No timer (the user). Blitz is the coin mode and leaves the meters alone: dirty squishies keep
arriving, faster as you go; three hearts (a wrong tool, a splash, cold water), over when the mat's line is full. The
bathroom is the player's own at its renovation tier (the user: "the bathroom needs to match the room's texture level"):
in the sketch, five pictures drawn by the house (`house-test kitchenbg src/rooms/tier<n>.json`, each tier's surfaces and
pieces, every piece facing front, the ceiling light moved off the squishy's head with `lx`), the tub's colours by the
tier. Not in Unity yet. For the port: the room from the player's own save (their bathroom's `rtex` and pieces, as the
kitchen game's), the same flow as the bedroom's (a bathroom button, unlocked by the first tub bought, squad pick with
the clean meter `c`, BATH TIME / BLITZ), the bath's result `RaiseNeed(key, "c", ...)`, the "smells bad" reminder opening
it.

## The dance room's game, Drop the Beat: a web sketch only (2026-12-02, `prototypes/dance-club`)

The user's mock-up (2026-12-02: "this needs to have exact structure of the dance room and this is basically the game as
you see it here"): you're the DJ. A low, slim DJ table across the bottom (a fifth of the screen; its top in perspective
with the gear standing on it as boxes in one row: ◀ PLAY ▶ with the soundtrack's screen standing behind them, the mixer:
the ARP fader, four pads, the MELODY fader, the crossfader; a turntable; the BASS knob with the ENERGY meter's screen
behind it; its lip and a thin front panel below; every control 40 px or more each way on an 852 x 393 phone), up to six of the squad dancing
on the floor above it in a V (the point at the front by the table, the sides going back-left and back-right, smaller the
further back; a ring and footprints under each in the colour of its pick badge, no tags over their heads), the crowd behind them (the player's other squishies),
lasers and stage lights. The table, the V and the crowd are the user's second round (2026-12-02: "the disco table needs
to look like a real table", "ordered in a triangle shape ... the 2 legs of the triangle", the crowd made of the player's
other squishies), then the room made bigger (the user: "make it bigger, and if you need, minimize the DJ booth but make
the room bigger": the table cut from ~200 to 104 of 540 px, the house's framing kept, so the floor that was under the
table now shows; the V and the crowd spread deeper and wider over it). Pick a track, PLAY, and keep the crowd's energy up: prompts land on the beat on the booth's controls (a
ring closing: tap the pad, slide the fader the arrow's way, swipe the crossfader, rub the record, and on the drop turn
the BASS knob, counted in 3-2-1); each move does something to the music (stabs and zaps, the arpeggio and the melody in
and out, deck B's groove, the bass slammed back after the build). Good timing fills the energy (the squad bounces bigger,
the lights lift, lasers at HYPED, arms up, confetti and spins at WILD), misses drain it, and at zero the record winds
down. Each kind of move is taught once, the set waiting on the tip. It fills the fun need `f` (the one no game raised
yet). The flow is the house games': WHO'S DANCING (the `f` meters, up to six, the least fun picked) -> the hub (REGULAR
/ BLITZ plaques, HOW TO PLAY) -> HOW HARD (EASY / MEDIUM / HARD) -> the booth -> the result; the rewards are Shh!
Sleepover's of today with fun for sleep (`SleepRewards`: +10/30/55/75 by stars on easy, x1.15 medium, x1.3 hard; coins
on medium and hard only), Blitz the coin mode (the mix never stops, faster and harder each track; a coin per 20 points,
5..500; the meters untouched). Four original tracks synthesized in the page (`src/music.js`), 50-62 s each; the rules
(`src/engine.js`) are separate from the drawing and `tools/bots.mjs` plays them (README: how hard each difficulty is).
The room is the house's own Dance Room (the round room: `RoomModel` `roundRoom`, the curved floor, `HouseFlat`'s
perspective floor) at the player's renovation tier: five pictures drawn by the house (`house-test kitchenbg
src/rooms/tier<n>.json`, the camera pulled back to the whole round room, `view [-177.8, -50, 1207.6]` in frame px (the
box 50 px down: box x -177.8..1029.8 from y -100, the dome's elliptical top and panes, the whole floor ellipse); each tier's wall, floor and a few of its pieces
facing front; no ceiling, so the glass dome shows the house's sky: `gls` by weather and night, `kitchenbg`'s new
`season` / `night` spec fields, here a clear night; a renovated ceiling covers the dome in the house too); `kitchenbg` now loads `disco.json`, so the light-up floors draw their first moment as the house's
room view does (without it tier 2's checkerboard came out black). The club (the dark, the floor's glowing edge, the
beams, the lasers) is laid over it. The dancers are the squad's live rigs on their own dances (`dance`, the Pet Shop
ones' own; `hop` on the drop, `spin` when wild). The speaker stacks stand in the front corners, turned in toward the
floor (30 / 330 degrees, 3/4 views, mirrored), ~1.4x a front dancer, each tier's Club Audio piece drawn on its own
(the user, 2026-12-02). The crowd is owned minus dancing, at most 20, picked at random when there are more, with no live
rigs: each is drawn once from its own rig as a sheet of 12 frames (8 of its dance, 4 of its arms-up `happy`) played
out of sync; standing on the floor tiles at the back of the floor, 30 px and more in front of its back edge, an empty stretch of
floor between it and the V (rows following the floor's curved back edge, the back one filled first, a row hiding the
legs of the one behind), anchored at its picture's feet with a contact shadow, a beat jump that lands on the same spot, squash and
stretch, a sway; its own colours, a step darker than the squad and darker toward the wall, the stage lights washing
over it (the user: "hovering ... simple PNG pictures", then "as far, far away from the characters as possible"). The
club's lights are an accent, dimmer on every screen (the user: "make the lights dimmer in each screen"). The sketch carries 40 of the
roster: the build serves the Pet Shop rigs' drawings from `Resources/Rig/files.bytes`, and "Squishies you own" on the
first card (4 / 7 / 12 / 30 / all) shows each case. Not in Unity yet. For the port:
- **The flow and the rewards** as the bedroom's: a DANCE ROOM GAMES button where the room's game buttons sit (unlocked by
  what? a guess: the first DJ Booth or Turntables piece bought past the room's starters), the squad pick with `f`,
  `ModeHub` with `Resources/Dance/mode-regular|blitz`, the difficulty as Sleepover's tabs (here a card; the tracks are the
  "levels", picked on the booth itself), `DanceRewards` = `SleepRewards`' numbers, the result `RaiseNeed(key, "f", ...)`
  and Blitz's coins to `HouseScreen.Earn`; the record in PlayerPrefs (`dropbeat.v1`: stars by difficulty and track, best
  Blitz, the last squad). `f` isn't shown in the crib nor reminded yet (`HouseNeeds.Shown`): a "bored" move and reminder
  could open this game as the others' do.
- **The rules**: engine.js to C# (`DanceEngine`), checked event for event against engine.js as `sleep-test parity` does.
- **The music**: the tracks on `WebSynth` (as Sleepover's sounds), but scheduled sample-accurately ahead on the audio clock
  (`AudioSettings.dspTime`), and the moves judged on that clock less the output latency, at the touch's own time.
- **The room** from the player's own save (their Dance Room's `rtex` and pieces, as the kitchen game's), drawn once when
  the screen opens, framed as the sketch's (the whole round room: room box x -177.8..1029.8 from y -100, at 0.969 stage
  px a room px; mind the frame's 50 px box offset (`HouseFrame.BoxTop`) when mapping room points to the screen, as the
  sketch's `RV` does), with the glass dome's sky (`gls`: the save's weather and the bedroom's night, as `RoomModel` does)
  and without their Club Audio pieces (drawn as the stacks below). Whether the game hides a renovated ceiling to show
  the dome, as the sketch does, is the user's call.
- **The speaker stacks**: the player's own Club Audio piece (else the tier's) drawn once by the house's code
  (`HouseDraw` / `__house.variant(id, st, null, 30 | 330)`, as `tools/unity/house/draw-front.mjs` does; tiers 3 and 5
  cut to one unit as `prototypes/dance-club/tools/speakers.mjs` does) into a resolved texture each, ~1.4x a front
  dancer's height, standing in the front corners; the beat's pulse as `UiPiece.Transform` (a scale from its base).
- **The table**: one vector picture of the table and the gear (the plan, 130 deep, projected as the sketch's `PJ`: the
  top's back edge at 0.92 of its width, depth squashed to 0.6; its back edge at 436 of 540, the room's framing the
  house's own), drawn once into a resolved texture; only the moving parts are pieces of their own (the fader caps, the
  crossfader cap, the record's label and grooves turned with `Transform`, the knob's face, the pads' glow with
  `Opacity`, the two screens' contents). Hit areas are the plan's boxes at their middle depth, bigger than drawn: at
  least 56 stage px each way (40 dp on the A15 held sideways); keep that when laying it out in Unity's units.
- **The V**: the slots from the count (`vSlots`: odd, one at the point; even, two side by side there; each step 152 px
  across and 50 back from the point at y 424, sized by the floor's perspective), the back ones drawn first; the first picked at the point.
- **The crowd**: the owned list minus the dancers, shuffled, the first 20 (no repeats). No live rigs: one atlas of
  frames drawn when the screen opens, 12 cells a member (8 of its `dance` and 4 of `happy`, stepped by the rig's own
  clock: no need to wait in real time as the sketch does), ~128 px each, the size shown (20 x 12 cells of 128 px: four
  2048 x 2048 ASTC pages at most, freed when the screen closes); drawn a member a frame over the first second or two,
  as `HouseShopView` draws its cards one a frame, each showing its first cell until its own are in. Each member is then
  a quad: its cell switched (back and forth through the dance cells at its own speed, the `happy` cells at WILD), its
  `Transform` the beat's jump, squash and sway about its feet (the lowest painted row of its rest cell, measured when
  drawn). Rows following the floor's back edge, 30 px and more in front of it (feet on the tiles, never on the wall),
  filled back first, at least 70 px behind the V's back dancers, each only as wide as the floor is that deep, as the
  sketch's `setCrowd`; row darkening x0.66 / 0.73 / 0.8 from the wall forward. A contact shadow per
  member as a small quad of one shared soft-ellipse texture (scaled and faded in the air). Its colours as drawn, the row's
  darkening as the quad's vertex colour, the stage lights' pools and beams drawn once over the crowd as faded additive
  pieces; no filters, no outlines. All 20 quads and shadows from one atlas: a draw call or two.
  Live rigs for the nearest row instead: each costs what a dancer costs (the rig's step on the CPU, a texture redrawn
  every frame); with six dancers already live (Squish Hop with three is CPU-bound at 43-48 fps on the A15), even three
  more would put this screen well under 60 fps, so the sheet is the way.
- **Speed (OPTIMIZATION.md; the A15 numbers before / after are owed when it's built):** six live rigs is the screen to
  watch (Squish Hop with three is CPU-bound at 43-48 fps): cap the live ones (four?) or step two rigs a frame. Everything
  else must not redraw per frame: the booth drawn once with its moving parts (fader knobs, the record, the knob, the
  pads' glow) as pieces moved by `UiPiece.Transform` / `Opacity`; the rings, beams, lasers and the floor's glow drawn
  once and scaled / turned / faded; the crowd as above (up to 20 quads from one atlas: one draw call); the dim as
  `SetColor`; no blend-mode layers (the sketch's multiply / screen) and no filters on anything repeated.
- **Open:** the unlock, the track names and number (four here, the user's to change), whether the light-up floor should
  flash with the beat (its four moments are there). Some rigs log errors on some moves (a NaN or negative ellipse inside
  the rig: Kiko, Teddy, Hoot, Leo, Panko, Acorn, Fawn, Moss, Sprout; Dunkie's dance), left out of the sketch's roster;
  the compiled rig should be checked for the same before the crowd draws them.

## The kitchen feeding game: in the code (2026-11-30, branch `claude/jolly-goodall-tr97gn`; not on develop yet)

The kitchen's FEED SQUAD button (where the backyard's Yard Games button sits; `House/View/HouseScreen` OpenFeed) opens
`Games/Feed`: one of the squad in the middle of an eye-level kitchen made of the catalog's own pieces
(`tools/unity/house/kitchen-front.mjs`: the house's 3D drawing code with the camera at 0 degrees, every piece facing
front; the user's design), all of the rig's 20 foods round it on plates (two curved columns of five a side), arrows by
the title to switch creature. Pick a food up and the creature reacts by the food's level in its list (5 can't wait .. 1
doesn't want it: the rig's new `feed_want5..1`, `tools/unity/rig/feed-moves.js`), its eyes and head following the food
(the rig's own gaze layer: `NativeRig.Gaze`, a pointer on its box); let go over it and it eats it, whatever the level
(the user: "even the food they don't like, we need to make them eat it"): the rig's `eat_<food>`, marked with the level
(`FeedScreen.Mark`: ext's feedAfter; 1-2 with a reluctant face on top), and every meal ends smoothly by it (the user: "should
be smooth"; a hook at the meal's `done` hands over between two rig ticks, blended from the pose drawn): `feed_joy` (5),
`feed_content` (4, 3), `feed_meh` (2), `feed_yuck` (1); a hot pepper's "fire fire" / a lemon's shiver only for those who
don't like it (then `feed_settle`), those who do turn red and beam (`feed_hot`) / pucker once and smile (`feed_tart`).
`tools/unity/feed-test video` writes the move at each frame (moves.txt) to check the handovers. A meter in place of the title (the user, later the same day): each meal moves it by the food's level (`FeedView.Gain`: +22, +14, +8, +3, -5), the bar filling over 0.7 s with the gain floating under it; kept per creature on the device (PlayerPrefs `feed.meter.<key>`, 25 to start), 0..100. The disliked endings and the reluctant face leave the eyes open (their whites back after the grimace: the user).
- The lists (the user, 2026-11-30: 2 favourites, then 4 / 5 / 5 / 4; nobody eats its own kind) are the admin's in the
  Firebase console: `gameCreatures/{key}.foods` (seeded by `tools/firebase/seed-game-config.mjs`, keeping edits),
  folded into `config/foods` by the existing `rebuildGameConfig` (`functions/foods.js`, its test `foods.test.js`), read
  once at sign-in (`Games/Feed/FoodLists`), the design's lists shipped as the fallback (`Resources/Feed/food-lists.json`).
- The pictures: `node tools/unity/export-feed.mjs` (the kitchen, the 20 foods as the rig draws them, the lists).
- The rig: `feed-moves.js` is compiled with the rig (`jsc.mjs`, `bundle.mjs`; `node tools/unity/rig-test/run.mjs <keys>
  --scn feed`: markup for markup with the JS). jsc needs the web build: the design zips came back from git history
  (9498f61b^) for it, kept out of git (`.git/info/exclude`).
- Checked off Unity: `tools/unity/feed-test` (`check`: the lists and every level's moves; `alloc`: 0 bytes a frame
  holding a food and idle; `video <dir>` + `frames.mjs`: a session played on the compiled rig).
- [ ] **To do by hand (the user, 2026-11-30): deploy the functions and seed the food lists.** The cloud sessions have no
  Google login or service-account key, so this is done from a computer logged in to Firebase (project
  `squishy-app-61445`, `.firebaserc`), from the repo root on `develop`:
  1. `git checkout develop && git pull`
  2. `cd functions && npm install && cd ..`
  3. `firebase deploy --only functions` — it sends everything in `functions/` on develop: `foods.js` and the
     `rebuildGameConfig` that now also writes `config/foods`, and the push reminders (`pushReminders`) if they weren't
     deployed yet. (`cd functions && node foods.test.js` first: the lists' rules, no Firebase needed.)
  4. `gcloud auth application-default login` (or `GOOGLE_APPLICATION_CREDENTIALS=<service-account key.json>` on the
     next two commands)
  5. `node tools/firebase/seed-game-config.mjs --dry` — what it would write (`config/foods: 118 lists, e.g. mittens: ...`)
  6. `node tools/firebase/seed-game-config.mjs` — puts each creature's `foods` on `gameCreatures/{key}` (keeping any
     edited already; `--reset` puts the design's back) and writes `config/game` and `config/foods` at once.
  After that the lists are edited in the Firebase console (`gameCreatures/{key}.foods`: "5" .. "1", the food names);
  `config/foods` follows within a minute (the scheduled `rebuildGameConfig`), and the app reads it at the next sign-in.
  Until then the app uses the lists it ships (`Resources/Feed/food-lists.json`). Doing it from a cloud session instead
  needs the service-account key's JSON in the environment's settings as a variable (`FIREBASE_SERVICE_ACCOUNT`, read in
  a new session; anyone using that environment can read it).
- [ ] **On the phone:** not measured yet (`lab.sh`): the opening frame draws ~45 small pictures (20 plates, 20 foods,
  the buttons) and mounts one rig; the kitchen is a 2342 x 1082 texture (ASTC 4x4, freed on close).

## The start-up loading screen: in the app (2026-11-30, branch `startup-loading-screen`)

Instead of the brown launch screen (`App/SplashView` -> `Ui/Screens/LoadingScreens.cs` LaunchLoading): the user's
picture's background, the game intro's plush SQUISH SQUAD dropping in, and ten squishies (facing front) popping in with
a jump drawn frame by frame (28 of the rig's own frames, one every 48 ms: crouch, take-off, hands and face up, fall,
squashed landing, rebound; `tools/unity/loading-test` sit.mjs POPJUMP=1 LIFT=4 + frames.py), each frame a texture shown
as it is (`ScreenPiece.Picture`: nothing drawn), loaded in the background as the app starts and freed when it ends
(~30 MB at ASTC 6x6; 34 MB of PNGs in the repo). Squishy k pops in at k x 10 % of the loading (at least 170 ms after the one before). The loading's progress
grows with the time (2.2 s for all of it) but stops at 20 % until sign-in is known and at 90 % until the profile is here.
Once all ten have landed and the app is ready it holds 300 ms, the next screen goes up under it (the menu with its
intro, or log in) and it fades away over it (600 ms; the user: as the Shop's, not through black). Over the menu, which
has its own camera, AppFlow's camera draws it alone on layer 5 ("UI", unused otherwise) after the menu's, without
clearing (`AppFlow.SplashOverMenu`); over log in, the same camera draws both, it on top (sorting order 30000). Sounds:
each squishy pops in with `fs_pop`, its pitch moving gradually (1.0 to 1.18, more towards the end); no landing sound.
Android 12+'s own launch screen is black (`Editor/LaunchTheme`, the user): the screen fades in from black (300 ms) and out
to it.
- Optimized (2026-11-30): 0 bytes of garbage a frame (`loading-test alloc`); the background (the biggest drawing: the
  glow, ~1900 dots, the rays) kept on the device after the first launch (`UiPiece.KeepOnDevice` -> `App/BakedCache`); the
  letters drawn 300 ms ahead of their drop, the frames loaded in the background, nothing drawn when a frame changes.
- The jump starts as each squishy pops up (the rig's crouch left out); the eyes are open again once it stands.
- [ ] **On the phone:** the start-up now lasts at least ~4.3 s (the squishies one at a time, the fade), even when the
  app is ready at once (the brown screen ended as soon as it was). The first frame draws the background (~2000 dots,
  the rays, the glow) and the first letters; measure it on the A15 (`lab.sh`).

## The Shop's loading screen: in the app (2026-11-30, branch `shop-loading-screen`)

Opening the Shop (any way: SHOP, the coin / gem pills, Characters' "Find it in chests") now shows the storefront
(`Ui/Screens/LoadingScreens.cs` ShopLoading) while the Shop's pictures are drawn behind it, about 8 ms of drawing a
frame (`ScreenViewHost.MakeCover`, `ScreenHost.ShowSome`). Progress = the Shop's pieces drawn / all of them; chest k
of 18 pops in at k/18 (at least 60 ms after the one before); once all are in it holds 250 ms and fades away over
600 ms, eased.
- **Leaving the Shop** (back orb, Android's back): the storefront fades in over the Shop (250 ms) with every chest on
  its shelf, the Shop closes under it, the chests shrink away one by one (the last in, the first out), the OPEN sign flips
  to CLOSED, and it fades onto the menu (`ShopLoading(leaving: true)`, `ScreenViewHost.MakeExitCover`, played on by
  `App/CoverRunner` after the Shop is gone; the menu takes no touches meanwhile). ~2.4 s in all, set times (nothing to
  load on the way out). The way in's pieces are kept hidden for it (~10 MB while in the Shop), so nothing is drawn again.
- **Sounds** (2026-11-30): each chest popping in plays `fs_pop` (Squish Sort's deal pop) a little higher each time
  (rate 0.9 to 1.5); each shrinking away plays `popClose`, a little lower each time (1.3 to 0.75). Preloaded when the
  cover is made; Settings' "Sound effects" switch turns them off. Listen on the phone: one voice each, so a pop restarts
  the one before when they come closer than its length (fs_pop 90 ms, popClose 125 ms).
- **The sign** (2026-11-30): CLOSED on the way in until the last chest has landed (the Shop drawn), then flipped to
  OPEN; on the way out OPEN flipped to CLOSED. The flip: lifted a little, turned over (narrowing to its edge with a tilt,
  the other side widening out of it, a `swoosh`), set down, then a swing on its nail that dies away
  (`ShopLoading.SignPieces`). The way in is ~0.6 s longer for it.
- The covers' sorting order is 24000 (it was 100000: past a sortingOrder's 16 bits, every piece of the cover was put at
  32767, in no order among themselves).
- Checked against `OPTIMIZATION.md` (2026-11-30): no garbage a frame (`loading-test alloc`: 0 bytes), the Shop's
  pieces switched off under the cover until drawn, the windows' shine as two window-sized pieces (not a whole-screen
  one), the chests drawn ahead two a frame (a pop never draws). Not done: the storefront kept on the device
  (`BakedCache`): only if the A15 shows its first frame is slow.
- [ ] **Measure on the A15** (`OPTIMIZATION.md`): the Shop's opening with and without it (`PerfLab covers=0` opens it
  the old way, everything in the first frame). How long the storefront shows depends on how long the Shop takes to draw.
- The start-up loading screen (LaunchLoading) is designed but not in the app yet.

## Push reminders and the app icon: Unity only (2026-11-29, branch `unity-notifications`)

**The reminders** (the React Native app has none). At most one at a time and two a day (the 7 pm one can always go):

| when (player's time) | what | the rule (`functions/reminders.js`) |
|---|---|---|
| 7 pm | "Your 5-day streak ends at midnight! 🔥" | the daily streak is alive, today's chest not open |
| 7 pm | "Day 4 of your Deals streak is waiting! 🔥" | else: the Shop's 7-day streak, today's reward not claimed |
| 7 pm | "Today's daily chest is still closed 🎁" | else: challenges started today, the chest not open |
| noon | "Your squad misses you! 🧸" | 3 days without opening the app (once per time away) |
| noon | "Your 6-day streak ended 💔" | else: the daily streak (2+ days) ended at the last midnight, app not opened today (once per streak) |
| noon | "New season: Spooky Squish! ✨" | else: `SEASON` in `functions/squad.js` changed since the phone last heard |
| noon | "Your free Daily Spin is waiting! 🎡" | else: not spun and the app not opened today |
| 9:00–21:59 | "Your free chest is ready! 🎁" | the free chest's 4-hour timer ran out in the last hour, app not opened since (one a day) |

Firebase console messages (Messaging) reach every phone too (announcements, no code).

- **Phone:** `Assets/Plugins/Android/Push.androidlib` (Firebase Cloud Messaging 24.1.0; Firebase starts from
  `res/values/squish_firebase.xml`, since the Unity build doesn't run the google-services plugin). The reminders are
  data messages, shown by `SquishMessaging` with the game's picture (`drawable-nodpi/squish_large.png`), the white cat
  (`squish_notify`) or the flame for streaks (`squish_notify_streak`), and not while the game is on screen.
  `App/Reminders.cs` writes `users/{uid}.push` (`Backend/PushFields.cs`: the token, time zone, the UTC hours of 7 pm
  and noon, and `open`, the last time the app was opened, at most every 30 minutes); signing out deletes the token.
  After the first daily chest, closing the Daily Challenges sheet asks for notifications once (Android 13+).
- **Server:** `pushReminders` in `functions/index.js`, every hour on the hour (three queries: `push.hour`,
  `push.noon`, `freeAt` in the last hour). Tests: `cd functions && node reminders.test.js`.
- **The app icon:** `Assets/Icons` (from the user's Squish Squad picture), set by `Editor/ProjectSetup.cs` AppIcons:
  the adaptive icon (the art on the background layer, a clear foreground), round and square.
- [ ] **Deploy** the functions (`firebase deploy --only functions:pushReminders`).
- [ ] **Register `com.plushcrush.unity` in the Firebase console** and put its `mobilesdk_app_id` in
  `squish_firebase.xml` (`google_app_id`). Until then the plugin uses the React Native app's id; FCM should still give
  a token, but if the API key is restricted to Android apps it won't.
- [ ] **Try it on the phone:** open the project once (ProjectSetup sets the icon; check Player Settings > Icons),
  build, sign in, check `users/{uid}.push` in Firestore, then a test message from the Firebase console with the app
  closed. Then the A15 numbers (`OPTIMIZATION.md`; nothing runs per frame).
- [ ] **Not covered:** a season's end (there's no end date to read); a switch in Settings (Android's own app settings
  turn them off); a sign-out while offline leaves the token on the old account until the next start; a console message
  sent while the app is in the background shows without the big picture (add an image in the console for that).

## Where it stopped (2026-11-27): continue from here

- **Characters: MOVES (2026-11-27, the user's request; uncommitted, not yet seen in the Editor or on the A15).** A MOVES
  button left of the platform (CHOOSE's box mirrored; DONE on gold while open) swaps the card row for the creature's
  animations as the zip "ASMR Creature Squash Game-project-1-of-2"'s All Creatures Animations page lists them (its
  `RiveRig.GROUPS` filtered to what the creature has and config/roster allows, its own names from `RiveRig.DESC`, the
  Squad House's moves from `RiveRig.HS`, walks and runs on the spot, the standing fidgets): 168-173 moves in 15-16
  groups per creature (all 118 checked in Node). Chips in two packed lines, dragged sideways, sticky group labels,
  the arrows jump a group; a tap plays it on the live rig, the playing one lit gold; "Sit down" goes on into "Sit" as
  on that page. Code: `Menu/CharactersMoves.cs` (plain C#; `tools/unity/pages-test -- shape 2340 1080` draws it open:
  `shape-chmv*.png`), `CharactersModel` / `CharactersPage`, `NativeRig.MoveList / PlayMove / MoveNow`,
  `tools/unity/rig/native-host.js` (`moves`, `playMove`, `moveNow`; only `Gen/S_native_host_js.cs` changed when
  regenerated). Speed: the chain and the walk step run on the realm's own animation frame (no per-frame call from C#);
  `MoveNow` is asked every 200 ms; every chip is one SVG made and drawn once, kept by its key
  (`PageDraw.Keyed`), and `CharactersPageView` now drops the least recently drawn past 64 instead of all of them;
  the chips are freed when MOVES closes. Seen working on the A15 (build 17, release, run by the Hop
  session): MOVES opens, chips play, the playing one lit, the drag reaches the House groups. **A15 numbers** (lab.sh,
  no error lines): Characters with MOVES closed 59-60 fps, p95 16.7 ms, GPU work 3.0 ms, 0.90 GB; MOVES open with a
  dance playing 59 fps, p95 16.7, GPU 3.9 ms, 0.92 GB; MOVES dragged (4 swipes) 59-60 fps, p95 16.7-16.8, GPU 4.0 ms,
  0.87 GB. Main thread's work 8-12 ms in all three. Not yet looked at in the Editor.

- **MY HOUSE: the map, the missing labels, Renovate / Catalog opening slowly (2026-11-27, the user: "the crib is not
  good, I don't see the map, the text for the renovation and store are missing, and they take plenty of time to
  load"; uncommitted).** Found on the A15 (release APK of 08:36):
  - **The map opened invisibly**: `HouseMapView` drew at sortingOrder 33000+, and Unity's sortingOrder is 16 bits:
    it wrapped to −32536 (PerfLab `rlist`), under the room. The map button and back orb hid, the house froze, nothing
    showed. The house's toast (34000) and veil (34500) had the same bug. Now map 32100–32150 (its button 31000), toast
    32600, veil 32700; `UiPiece.SafeOrder` keeps any order in range and logs once.
  - **Blank labels**: the exported pieces write text as one `<image href="data:image/png;base64,…">` a letter (107
    files: the drawer's RENOVATE / CATALOG, the map button's room name, Renovate's labels and tabs, the Catalog's
    headings), and `UiPiece` asked Resources.Load for them. It decodes `data:` hrefs now (`DataPicture`).
  - **Slow to open** (adb tap → app touch-up → the frame it shows; `[Perf]` worst frame, `vlog`): the Catalog froze
    1984 ms in one frame (book 374 ms of GPU: three blurs of 22–42 px over a whole-screen piece; 12 cards, each its
    furniture's whole SVG, ~1.3 s of CPU; a whole-screen dim 69 ms); Renovate 517 ms; the map's first open 1050 ms;
    MY HOUSE itself 1150 + 400 ms. Changes: blurs of 8 px or more at a quarter of the resolution in pictures drawn once
    (`VectorRenderer`; live creatures stay at half; PerfLab `bigblur=0` = before); whole-screen dims / veil / the map's
    sea as 1 x 1 / 1 x 256 textures (`UiPiece.SetColor` / `SetVGradient`); the Catalog draws its book, header, tabs and
    paging the frame it opens, then one card a frame, each fading in over 140 ms (`HouseShopView.Drawn(..., card)`);
    Renovate's tray puts only the cards in view in its markup (it drew every owned item's card, also on every step of
    a drag).
  - **Renovate's tray looked empty** (older than this work): the tray and the opaque well were both at order 31011,
    and the A15 drew the well over the cards (`hide=edit rv-well` showed them). The tray is at O + 2 now.
  - **Measured on the A15** (release APKs; the house touch / the button's touch-up → the `[Perf]` windows' worst
    frame; seen on screen in each run, no error lines):

    | | before (APK of 08:36) | after (APK 2, 16:36–16:44) |
    |---|---|---|
    | map | 1050 ms, then nothing shown | one 200 ms frame, the map shown (sea, rooms, labels, faces) |
    | Catalog opening | one 1984 ms frame | worst 150 ms (p95 117), the book at once, the cards over ~1.4 s |
    | Renovate opening | 517 ms | 183–250 ms (three runs) |
    | Renovate's tray | the owned pieces hidden under the well | shown (APK 3, 17:02) |
    | labels, toast | blank, hidden | drawn |
    | MY HOUSE opening | 983–1817 ms + ~200–400 ms | 950–1349 ms + ~220 ms (unchanged: not the blurs) |
    | MY HOUSE idling | 58–60 fps | 53–58 fps (the Hop session's guard off: the house's rigs at full rate) |

    APK 2 is on the Desktop (`SquishSquad-unity-2026-11-27-house.apk`; the working tree incl. the Hop session's rig
    changes); APK 3 adds the tray order. **Left**: MY HOUSE's ~1 s opening frame (look with `vlog` from the house
    tap); the Catalog's cards still cost ~60 ms of CPU each besides their drawing (`PicInBox`: the furniture's SVG
    from Resources and, for pieces the export didn't have, `HouseDraw.Variant` in the realm), now one a frame; off
    the main thread needs the text / font caches made thread-safe first. The A15 went "offline" in adb at ~15:29 and
    needed a replug by the user.

- **The Editor Play-through (step 1 below) is still to do:** the user skipped it on 2026-11-27 (it's theirs, with the
  A15 check, item 7). The Editor opened on the 2026-11-27 code and compiled with no errors (32 s).
- **Item 6 decided and done** (the user, 2026-11-27): Android back in the house matches the app (out of the house at
  once; the map back to the room), a new house's living room gets its starter couch, table and TV
  (`HouseSave.SeedStarters`, `house-test starters`), and there's no tutorial to port (what was left of the old one in
  Squish Time is gone: its x10 coins and the hints it hid). See item 6.
- **The rig makes less garbage** (the work started 2026-11-26 after ff356065, finished and committed): small-array
  returns as tuples, small arrays inline, pooled string locals (`UNITY_TODO.md`, the bench there). `Gen/` regenerated
  (72 of 114 files). Rig parity (`tools/unity/rig-test`, `--all`) got through 850 of its 1652 frames before it was
  stopped (the user asked to stop the checks, 2026-11-27): no new differences; Twinkle and Seaturtle differ as
  before (the same with the old compiler: known failures). The other 802 frames weren't run.
- **The androidlibs pin build-tools 36.0.0** (`buildToolsVersion`, next to d59dcf40's manifest fix): Unity 6000.3's own
  Android SDK has only 36.0.0, and without the pin Gradle asked for 35.0.0 and stopped (the first local APK, 2026-11-26).
- **Speed on the A15 (2026-11-27).** The user's first look at the APK: 4 fps from the first tap in the intro, every
  screen, while the React Native app ran ~60. Measured on the phone (release IL2CPP build, Vulkan) and fixed, one cause
  at a time:

  | | before | now |
  |---|---|---|
  | intro, "Tap the box!" | 45 fps (the 90 Hz screen), GPU busy | 59–60 fps, p95 16.7 ms, ~0.8 GB |
  | intro, after the first tap | 4 fps, Android closed the app for memory (1.4 GB) | 58–60 fps, p95 16.7 ms, ~0.95 GB |
  | menu / park / Characters | (not measured: the intro never got there) | 57–59 fps, p95 16.7 ms, 0.8–0.97 GB |
  | Settings (redesigned 2026-11-28: the wood, one sheet of rows; FPS counter + Test wallet in DEVELOPER, debug builds only) | 59–60 fps, 5 GCs in 2 s (+29 MB), 0.83–0.86 GB | 60 fps, p95 16.7 ms, 0 GCs in 2 s (+2 MB), 0.76–0.82 GB; with DEVELOPER hidden (release, evening build): 59–60 fps, p95 16.7 ms, 0–1 GCs, 0.75–0.77 GB, GPU work 3.3 ms (2.2 in the 09:03 build: the working tree's VectorShow / renderer changes, not Settings: 18 pieces drawn vs 22, same fill) |
  | MY HOUSE | opening froze 8–30 s, ~2 GB (closed by Android once) | opens in ~0.5 s; 51–57 fps, p95 33 ms, ~1 GB |

  Measured with `PerfLab` `log=1` (below), the final build of the night (Desktop
  `SquishSquad-unity-2026-11-27-60fps.apk`).

  - **The creatures' vector drawing** (`Vector/Gpu/VectorRenderer.cs`): every clip-path was a whole-target 4x MSAA
    layer (Mittens: 31 a frame; on a tiled GPU each switch moves the whole target through memory). Clips are now drawn
    in place with stencil levels (one stencil material per level; with PassFront/PassBack Unity ignores plain `Comp`:
    spell CompFront/CompBack). A single fill under a group opacity takes the opacity itself.
  - **4x MSAA was the GPU's cost**: the live creature now draws with 2x (`PerfLab.Msaa`; 46 → 13.6 ms of GPU a
    frame, 1x would save little more). Pictures drawn once (`UiPiece`, the door, the headings, the Characters texts,
    Sort's doors) are drawn with 4x into a pooled scratch target and kept resolved (`VectorRenderer.RenderBaked`):
    the intro alone held 476 MB of 4x targets. The intro's sparks layer is cut to the sparks' box; its nine house
    lighting pictures are freed when it ends; a picture faded to 0 isn't drawn.
  - **MY HOUSE's patterns** (`House/PatternTex.cs`): PatternExpand copied each `<pattern>`'s content into every tile
    over every shape, so a room's base layer was 22,149 shapes, 203 layers and 107 blurs (a blurred highlight in every
    wallpaper tile), one render of 15.9 s on the A15's GPU (`vlog`, below). Each pattern's tile is now drawn once into
    a small repeating texture and the shapes sample it (an image paint, `SvgScene`): 145 shapes, 5 layers, 3 blurs,
    0.3 s. It also draws the floors PatternExpand gave up on (past its 6,000 tiles: the bare gold floor). Only
    userSpaceOnUse patterns (all the house's); others are still expanded. `patterns=0` brings back the old way.
  - **Filters** (the house's shadows, the creatures' grain): every primitive was a pass over the whole target in a
    float texture (a room: 2758 x 1275) and the blur ran 97 taps whatever its size. Each filter now works in textures
    the size of its SVG filter region, in a few shared sizes (`VectorFilter.shader` `_MainMap`, `_Valid`;
    `VectorRenderer.Bucket`: one size per region made the house's temporary textures pile up, 2.1 GB, closed by
    Android), the blur only over its own radius, and a blur of 2 px or more at half resolution (`halfblur=0`: full).
  - **The intro's ring** ("Tap the box!"): its two waves are each one circle drawn once and scaled and faded, not the
    whole ring drawn again every frame (hiding it saved ~3 ms of GPU work a frame; with the filter changes, the
    intro after the first tap went from 12.7 to 7.1 ms of GPU work a frame at its top clock).
  - **60 Hz**: the A15's screen runs at 90 Hz and a 60 fps game there gets 45 (two vsyncs a frame). `App/Display60.cs`
    asks Android for 60 Hz as the React Native app's MainActivity does (Unity's own frame pacing asked and wasn't
    heard). `Boot.cs` asks 60 fps (it was 120).
  - **Display rotation**: the game is sideways on a portrait screen, so Android turned every frame on the GPU
    (SurfaceFlinger "CLIENT ROT_90"). Player setting `vulkanEnablePreTransform` on: Unity draws it turned.
  - **Strip Engine Code off**: it stripped MonoScript (class 115), so every `AddComponent` of a script logged an error
    with a stack trace (1590 in the first 12 s) and IMGUI's default skin failed to load, so every `OnGUI` threw, ~125
    errors a second on the menu (the FPS pill and the toasts never showed on the phone). The app makes its objects in
    code, so no scene told the build it needs scripts.
  - **CPU**: a creature's next frame is read at the end of the frame (`NativeRig.FrameEnd`), so its shapes are made
    on the shape threads while Unity draws (the main thread waited 6.6 ms for them); the gradient table is kept and
    sent only when it changes (it was 256 KB of garbage a frame); the frame's mesh goes up in one call; ads start on
    first use (`Ads.cs`), not at launch.
  - **Measuring** (`App/PerfLog.cs` `PerfLab`): a `perflab.txt` in the app's files folder switches things on a phone
    without a build: `log=1` (a `[Perf]` line every 2 s: fps, p50/p95, CPU main/render, GPU, memory, where the main
    thread's time went), `texdump=N`, `rlist=N` (every renderer drawn and how much of the screen), `hide=a,b`,
    `vlog=N` (from N s after start, every vector render but the live creatures', timed to the GPU's end, with its
    shapes, layers and filters; `vfilters=1` each filter too), `msaa=`, `scale=`, `filters=0`, `masks=0`,
    `creatures=0`, `halfblur=0`, `patterns=0`, `fps=`. Delete the file to run as shipped. Unity's GPU ms isn't the
    work: the A15's GPU clock follows the load. Busy share × clock (`/sys/kernel/gpu/gpu_busy`, `gpu_clock`) is.
  - **Left**:
    - **MY HOUSE's CPU**: 51–57 fps, the main thread waiting for the rig's step (12–23 ms a frame on its thread: the
      room's three creatures, the house's scripts, and most likely the menu's Mittens, still mounted under the house:
      his step is ~3.5 ms a frame on the menu; not checked in the house). Next: unmount the menu's creature while a screen covers the menu (or a pause in the live host),
      then profile the house scripts' step.
    - The live creature is still about half of the intro's GPU work (80 shapes, stencil then cover); the house pictures
      are decoded JPEGs (uncompressed; compressed textures would save memory and bandwidth).
    - Not yet measured on the phone: the games (Squishdoku, Stack, Sort, Hop, Squish Time) and the yard.
- **Squish Hop's animations (2026-11-27, the user: the jump has no "physics", and the STUCK card shows "just an image
  of him crying").**
  - **The jump** (`tools/rig/hop.html` leg / land, compiled into `Gen/S_hop_stage_js.cs`): a wind-up on the cushion
    (crouching low, arms back, leaning away), the launch (springing up tall, arms up), a ballistic flight (the stretch
    easing off toward the top), a heavier landing; a boing off a bubble has no wind-up. `HopLevel.LEG_MS` 340 /
    `BOING_LEG_MS` 230 (were 220 / 195: the crouch was over in 3 frames), the first leg's arc 0.6 of a tile (0.5).
    Checked frame by frame in Chromium (the page Unity runs, a fake clock): Mittens, Bao, a boing. Every character
    plays it (the pose goes through the rig's own squash, arms and lean). The Android app's copy of hop.html
    (android/app/src/main/assets/rig) wasn't updated (it was already behind tools/rig).
  - **The STUCK card** (`Ui/Cards/SadBodyItem.cs`, every game's fail card): the live rig now cries as the app's:
    the design's quiet `cry` for 2.2 s, then its heavy `sob`, again each time it ends (`CardCreature.Again`), with
    room round it for the arms and gushing tears (`MarginTop` / `MarginSide`, CreatureView's new `marginSide`).
    Before, it played the result card's sigh and held a sad pose: a still crying face. Seen on the A15 (Bao).
    `PerfLab` `hopstuck=N` brings the card up N s into a board, to check it.
  - **Squish Hop's frame rate on the A15**: 35–42 fps while hopping (three live characters: their frames read,
    shapes and draws ~19 ms of the main thread) → 43–48: an idling character is drawn every other frame
    (`StageView`, the stage host's `drawn` 2), unchanged pieces aren't re-sent (`UiPiece` / `HopMesh` Apply), the
    page's messages polled every 4th frame, its boxes and clip read in one call. **Left**: the rig's step (the
    characters' JS) takes ~13 ms a frame on its thread and the main thread waits ~7 ms for it; the next step is the
    rig itself (an idling rig stepped every other frame too, in rive-rig), then 60.
  - **Toward 60 (2026-11-27, the user: "keep going on hop fps until 60")**, measured on the A15 (APK 20, same build,
    PerfLab A/B):
    - `app/perf.js`'s WebView frame-rate guard ran inside Unity's realm and judged its clock (Unity's frames): under
      ~55 fps it made every rig tick every other frame for the session, so Hop's jumps drew at ~22 fps. Off in Unity
      (`live-host.js unguard`, `RigHost.Unguard`; `guard=1` brings it back).
    - A hidden view's rig holds still (`IRigHold`: `CreatureView` OnDisable / OnEnable → `NativeRig.Hold` →
      `live-host.js hold`, rive-rig's `sqHold`): the menu's Mittens ticked under every game and under MY HOUSE.
    - Hop's / Sort's idling characters take turns ticking every other step (`stage-host.js read`'s flags: 1 drew,
      2 idles, 4 held in the last step, 8 held in the next; a call to the page lets them all tick; each one its own
      turn), and `StageView` draws a character only when its rig drew. Desktop: 3 idling 3.0 → 1.5 ms a step.
    - Result: standing 46–48 → **53–54 fps**, hopping 36–46 → **40–43** (the hopper now at the full rate; before, at
      the guard's half). The step: ~11 ms standing, ~15 ms hopping: **~7 ms per character tick on the A15, ~7x the PC**;
      the rig makes ~620 KB of garbage a frame (61 % JS arrays: point lists built every frame).
    - Tried and dropped: the step posted at the end of the frame (`pipe=1`): worse (28–48 fps); below 60 there's no
      vsync wait to fill and it lost the overlap with the draws.
    - **Open** (build 23, waiting for the A15: it went offline in adb at 15:29 and needs a replug): `overlap=1` (the
      step and the next frame's tree reads on the rig's thread from LateUpdate to the next Update: CreatureView's
      second frame set), `bigcore=1` (the rig's thread on the big cores, `App/Cores.cs`; "[Perf] cores" says where it
      ran), `gcslice=N`, and a profiling build (`JSC_PROF=1` Gen + `jsprof=1`: the JS functions' own time on the phone).
      jsc's number-helper inlining (clamp, r2, SM, lerp... as static C# methods; parity 3360/3360) is written, not yet
      in a build: rive-generic gets its helpers from rive-rig at run time, so it isn't inlined there yet.

## Where it stopped (2026-11-25, second session)

- **Done and pushed** (branch `ccr-5d87b564-vqdyo7`, on top of `develop` at af7a904; merge it into `develop`):
  - items 1–4 below (first session: 6a1d8b3, 7705f86, c265b47, a73b319, 5301a53)
  - `saves-test` builds and passes again: 142 / 142 against the emulators (item 5)
  - the chest smash's upgrade glow is additive, as the page's canvas 'lighter': `smash-up` 1.0–1.7 % (was up to
    17.4 %); the other smash shots unchanged or better (item 5)
  - Squish Time's loading beat (`SquishLoading.cs`) and sky (`SquishSky.cs`): `loading-test` mean 1.4 %, sky 0.00 %
    (item 5)
  - the game intro's rain and snow (`Menu/IntroRain.cs`): `auth-test rain` 0.10 % rainy and snowy (item 8)
  - the chest unlock's creature after BAM was already live (1aeeaa3); its motion is now `Creatures/HeroPop.cs`
    (Unity-free), and `shop-test unlockframes` draws the whole unlock frame by frame with the rig (item 8)
  - **Unity's own look, on purpose** (the user, 2026-11-25: "we are focusing now only on unity"): the chest reveal has
    a soft breathing glow behind the card instead of the app's turning light beams. The reveal's pixel tests
    (`shop-test smash*`) differ from the app there from now on. The same beams on the Characters screen and the
    "Gathering your squad" loading screen are unchanged (the user: the chest reveal for now)
  - the house's runtime drawings on the compiled realm (`HouseDraw.Eval`: the beach, the house map, pieces the export
    didn't have), Renovate's signs (their text, the Aa editor; handwritten signs in Dancing Script, as Android draws
    `cursive`) and a shell's own wall text (none in the current app) (items 3 and 4)
  - the whole-screen stand-in a game opens under (`Games/Shared/ScreenBones.cs`, MenuScreen OpenUnder), every game
    on its hub's shape, the title's spot centred where the hubs' title is, and the build time logged (item 5)
- **Not checked yet:** none of it has been seen in the Unity Editor or on a device. Checked offline only: the pixel
  tests and a compile of every script in `unity/Assets/Scripts` against Unity 2021.3's reference assemblies
  (NuGet `UnityEngine.Modules`, with `UNITY_5_3_OR_NEWER` defined): it builds.
- **The Editor's first Play (2026-11-25, evening) found two things the offline checks couldn't:**
  - It didn't compile: the rig runtime is its own assembly (`Creatures/Js/SquishSquad.Rig.asmdef`), and
    `RigTree`, `RigStage` and `YardJs` use its `internal` members (`JsArray.Len`, `JsObject.N`). A single-project
    compile doesn't see the line between the two. Fixed: `Creatures/Js/AssemblyInfo.cs` (InternalsVisibleTo
    `SquishSquad.Runtime`).
  - Play froze the Editor (no picture, Stop dead): a stack overflow on the first creature mount. Unity's main thread
    has 1 MB (Unity.exe), and a few compiled functions have huge frames (rive-generic.js's biggest: 600 KB under
    .NET's JIT; see `UNITY_TODO.md`). Fixed: `Creatures/Js/RigThread.cs`, one thread with a 64 MB stack that every
    call into the realm runs on (RigHost, RigStage, YardJs, the tree reads), the caller waiting.
- **Played in the Editor (2026-11-26), and fixed on the way** (uncommitted until the user says so):
  - **Frame rate.** `App/PerfLog.cs` writes a `[Perf]` line to the log every 2 s under 50 fps (Editor and development
    builds): the frame, each timed part, each screen's update, "the rest" (Unity's own work and the Editor's), the GCs.
    - The rig's clock (`NativeRig.Advance`) caught up in 16 ms steps, up to 250 ms; a slow frame asked for more steps
      next time and never recovered (Hop's result card: 15 steps a frame, 4 fps). Now one step a frame, 12–50 ms, the
      rest dropped (12, not 16: at 60 Hz a frame at 15.9 ms got no step and the next a double one, a hitch).
    - The step runs on the rig thread while Unity draws: `RigFrameBegin` (first LateUpdate) has every live creature
      read its frame (`CreatureView.Prefetch`) and posts the step; `RigFrameEnd` (last LateUpdate) waits for it. What's
      drawn is one step behind. Each creature's shapes are made on `Vector/ShapeWorkers.cs` threads (not .NET's pool:
      its jobs waited 10–30 ms for a thread in the Editor). Hop's result card: 4 fps → about 48 in the Editor.
    - MY HOUSE ran at 1 fps: the house's pictures (data: URIs of whole SVGs) go through `encodeURIComponent`, which
      called System.Uri, and Unity's Mono refuses strings over ~65,000 characters there. `Rt.Builtins.cs` encodes and
      decodes as the spec says now (48 / 48 the same as Node, a 300 KB string among them).
  - **Exceptions.** A card layer with no markup yet (the result card's "trio edge") threw every frame in Hop and
    Squishdoku; `UiPiece.SetSvg(null)` now draws nothing. `RosterConfig` read config/roster before any screen had set
    the Resources loader, so the roster wasn't applied; it sets them itself now.
  - **One set of popups for every game (the user: Squish Hop's, reused).** The win card was already shared
    (`GameCards.ResultCard`). The fail card is Hop's STUCK! now everywhere (`GameCards.FailCard`, `Ui/Cards/
    SadBodyItem.cs`: the character whole and sad, its live rig sighing over the cut-out once it draws); each game keeps
    its title, line and buttons. Squishdoku drew its cards' layers itself and dropped their live characters
    (`SdLayer.Mirror`), so its win card's three never came alive: `SdLayer.Creature` and `SquishdokuScreen` draw them as
    `CardPieces` does (`CardPieces.Init` for any host).
  - **Squishdoku (the user).** Only Mittens: the app's roster.js takes only the player's own creatures (one owned =
    every piece that one). Now the player's own first, then the others (`SdCreature.Pick`). Its level map is the games'
    `LevelMap` as Squish Hop's: every level in one row through the chapters' rooms, a banner (the room's card,
    CHAPTER n · ROOM) opening each chapter; `SdMap.cs` is gone (`squishdoku-test flow` / `blitzflow` pass).
  - **Squish Hop's jump (another session).** The hops' height was inside the rig, past its texture (the hopper's head
    cut off in 8–13 % of play frames, friends in ~60 % of pickup frames). `tools/rig/hop.html` now lifts the `.ch` box
    (the rig still gets `ext.lift` for its springs, `ext.sk` sinks its drawing back) and draws its own `.sh` shadow;
    the legs' curves are continuous; a hop arriving mid-air lands the last one first. `HopLevel` LEG_MS / BOING_LEG_MS
    220 / 195; `StageView` gives its views more room on top (`CreatureView.Create(..., marginTop: 0.45)`), no shadow
    dimming. `Gen/S_hop_stage_js.cs` regenerated. Offline over 7 levels to the win: nothing cut off.
  - **Still to look at in the Editor:** Squishdoku (the mixed cast, the new map, its win and fail cards), the fail card
    in Sort and Stack, the Hop jump. In the Editor "the rest" is 10–16 ms a frame (Unity's rendering and the Editor
    itself); at the start the menu builds the house under it in a coroutine, which isn't timed.
- **The creatures' border looks (2026-11-26, the user: "i want all of them to have the number 3"; uncommitted, not
  seen in the Editor yet).** Unity ignored config/roster `look` (it's 3), and only the Pet Shop rigs (Mittens...) had
  the rig's own built-in look 4 shading (the "border" Mittens alone showed on Hop's PERFECT HOPS! card); no rig had a
  line: the rig's outline (rive-rig.js outlineEls) needs browser geometry the stand-in didn't have.
  - `tools/unity/rig/dom-shim.js`: computed style (presentation attributes, inheritance, rgb()), getCTM,
    getBoundingClientRect for SVG shapes, getTotalLength / getPointAtLength / isPointInFill (curves flattened),
    DOMPoint. `native-host.js`: every RiveRig.mount gets its creature's look (`__native.looks(n, over, keys)`; a mount
    with its own look keeps it; no look pictures = none) and a change redraws the creatures on screen;
    `__native.look(id, n)` for one creature (the yard posters: 3, as develop). The rig draws the look itself (MODES:
    3 = a bold line in the house ink round each part), so it matches the look pictures, not the app's outer-edge filter.
  - `Creatures/Js/RigLooks.cs` holds the looks (pushed at boot); `Screens/Common/RosterConfig.cs` reads `look` /
    `looks` (ids or keys) and keeps the last ones in PlayerPrefs (`squish.looks`) for the next start.
  - `Vector/SvgScene.cs`: `paint-order: stroke` on shapes. `Vector/Outline.cs`: a round join is the wedge the turn
    opens, not a whole circle per vertex (same stroke; vector-test against Chrome 5,773 vs 5,778 px without the look).
  - Stills: `export-chest.mjs --look 3 --looks-only` re-exported Resources/Chests/look in look 3 (one look only: all
    four as textures would add some 70 MB); `Roster.Picture` uses them (Achievements, Stats, Squish Time's loading),
    as the app's thumbnails. The games' pieces stay cut-outs, as in the app.
  - Checked offline: rig-test 435/435 frames the same JS vs C#; every one of the 118 creatures draws its line with
    no error; Chrome's rig and the stand-in pick the same parts; Unity's vector core vs Chrome on look-3 frames at
    0.2–0.35 % visible px (the lines' antialiasing). Cost on this PC (rig-test bench): Mittens 1.02 → 1.44 ms a
    frame, three creatures 3.33 → 4.45 ms; not measured on the A15 (MY HOUSE's squad is the heaviest).
    stage-test / yard-test pin look 0 (the app's pages draw their rigs without one).
- **The first APK on the phone (2026-11-26) closed at once, a black screen** (logcat: FATAL EXCEPTION main, "Unable to
  get provider com.google.android.gms.ads.MobileAdsInitProvider: IllegalStateException: Missing application ID",
  play-services-ads-lite 23.1.0). The AdMob app id was in `Plugins/Android/RewardedAds.androidlib/AndroidManifest.xml`,
  but an androidlib with its own build.gradle is read by Gradle's standard layout (`src/main/AndroidManifest.xml`), so
  the root manifest was skipped without a word while the Java (`src/main/java`) and play-services-ads still went in.
  Fixed: both androidlibs' build.gradle set `sourceSets.main.manifest.srcFile 'AndroidManifest.xml'`, and the
  manifests lost their `package` attribute (the build.gradle `namespace` names them). Not built yet: the next APK
  should open; the app id is still Google's test id (item 7).
- **Next, in this order:**
  1. **Press Play in the Editor and go through what changed:** Squish Sort (the map's fridges, a level, the win's
     doors), Squish Hop (a level: the rigs take over once the page has drawn the cast, then hop, bump, stuck, win),
     each of the seven yard games (intro poster, how-to sheet, play, result card), MY HOUSE ("Heading home" while
     the house loads), a chest upgrade and unlock (the glow), Squish Time (the loading beat, the sky), the intro on a
     rainy / snowy day, opening each game from the Game Park (the stand-in; the log's "opened in N ms"), and MY HOUSE:
     the map, the beach, a sign written in Renovate (Aa, typing on the phone's keyboard), and the chest's sounds on
     the phone (each tap's crack and thump, the bounces, the upgrade's rise and poof, the burst; the unlock's bells,
     whoosh, chord, rush, BAM and the creature's landing): how soon a tap's sound comes. Watch for: the rigs' timing, Sort's doors clipping the rigs, the frame rate with many rigs on the
     screen. Fix what's off.
  2. ~~**Item 6:** ask the user to decide~~ (done 2026-11-27). **Item 7** is the user's (the A15 test, deploying
     `functions/`, the release setup).
- **Known failures that are older than this work:** Bunbun's park walks differ at 0.000 % (item 4, "Found on the
  way"). Twinkle's `moves` differs in one frame (#41, one path, 0.017 % of pixels), but only after the 19 creatures
  before it in one process (alone: 43/43 equal); the committed compiler of 2026-11-26 does the same (checked
  2026-11-27), so some state carried from run to run, not the compiler's tuples. `rig-test --all`'s stack overflow about 110 runs in had the same cause as the Editor's freeze; the tests now
  run on the rig thread, and it got past 550 of 1,652 runs with no overflow (that run was then stopped from outside;
  a whole run is still to do).
- **.NET:** the tests target .NET 8 (`apt-get install dotnet-sdk-8.0` on Ubuntu). Where only .NET 10 is installed,
  run them with `DOTNET_ROLL_FORWARD=Major`, or build them with `-p:TargetFramework=net10.0`.
- **What the tests need running:** the Expo web app (`npx expo start --web --port 8081`), the built web game
  (`node webgame/build.mjs --out webgame/test/out/unity-webgame`), and for `saves-test` / `shop-test emu` the
  emulators (`WORK=<scratch> tools/unity/backend/start-emulators.sh`).

## Read first

- `UNITY_SYNC_DEVELOP.md`: every screen with its status (✅ done, 🔧 partly done (the row says what's left), ⬜ to do,
  ❓ to decide) and where the Unity code for it lives. Update its row when you finish something.
- `unity/README.md`: the tools, one per screen:
  - An exporter (`tools/unity/export-*.mjs`) cuts the fixed art out of the running app. Start the app with
    `npx expo start --web --port 8081`, or for some exporters use the built web game in
    `webgame/test/out/unity-webgame`.
  - A pixel test (`dotnet run -c Release --project tools/unity/<test> -- ...`) draws the Unity code's screen next to
    the app's and counts the pixels that differ. About 1–3 % is a match; more than that means something is off.
- `UNITY_TODO.md`: longer-term notes (performance next steps, sounds, etc.).

## How to work

- Work and commit on `develop`. Commit only the files you changed (`git commit -- <paths>`), and don't force-push.
- Every new file under `unity/Assets` needs a `.meta` file with a fresh GUID.
- Check that it compiles: open the project in the Unity editor (or use the CI workflow `.github/workflows/unity.yml`).
  Offline, compile the scripts as Unity's four assemblies (the `.asmdef` files: `SquishSquad.Rig` =
  `Scripts/Creatures/Js/**` with no engine; `SquishSquad.Runtime` = the rest of `Scripts/**`, referencing Rig;
  `SquishSquad.Editor` = `Assets/Editor/**`; `SquishSquad.Audio.Editor` = `Scripts/Audio/Editor/**`), with
  `UNITY_EDITOR` defined and again without it. One project for everything misses access across them.
- Anything that calls into the compiled realm from Unity goes through `RigThread.Run` (RigHost's calls already do).
  Unity's main thread doesn't have the stack the compiled functions need.
- Rules tests for the games: `tools/unity/games/<game>` compares Unity's rules with the app's JS. Keep them all
  passing.
- The creatures are animated by `Creatures/NativeRig.cs` (the app's rig compiled to C# by `tools/unity/rig/jsc.mjs`).
  If the creature designs change, re-run `jsc.mjs`, then `node tools/unity/rig-test/run.mjs --all` (the parity test
  against the app).

---

## 1. Squish Sort: the realistic fridges (biggest) ✅ done 2026-11-24

- **App:** `src/sort/Container.js` and `src/sort/models.js` (about 1,470 changed lines; all SVG). The fridge is drawn
  on the map (the fridge pictures) and on the play screen.
- **Unity now:** develop's seven fridges (`Games/Sort/SortModels.cs`, `SortArt.Fridge.cs`), on the map and in play.
  `sort-test` levels 1, 6, 12, 19, 26, 33, 42 (every fridge): 1.5–2.3 %; `sort-test blitz` about 2 %.
- **Also done:** the win as develop: the doors swing shut over the bounce wave, the impostors spin away, and the
  stills' other moves (happy hop, head shake with a sweat drop, droop and sway on a loss, the GAME OVER droop).

## 2. Yard games (big) ✅ done 2026-11-24

- **App:** the seven yard games are landscape (yard-games.js v4–v6 in `yard-mini-games.zip`, laid over the prototype
  by `webgame/build.mjs`; hoop, soccer, slide and pong were rewritten). Each opens with a poster intro and a how-to
  sheet (`yg-intros.js`) and ends with the app-look result cards. `webgame/app/games.js` wires the Yard Games page.
- **Unity now:** the app's own game code runs: `yard-games.js`, `yg-intros.js` and the seven `yg-*.js` are compiled
  with the rig by `tools/unity/rig/jsc.mjs` (bridge: `tools/unity/rig/yard-host.js`) and run on the rig's clock
  (`Games/Yard/YardJs.cs`); `Games/Yard/View/YardScreen.cs` draws the stage's layers and creatures, and
  `YardGameArt.cs` the top bar, pills, toasts, intro sheet and result card from the page's CSS. The old portrait
  `Yard*.cs` games are gone; the saved bests live in PlayerPrefs (`YardSave.cs`).
- **Test:** `tools/unity/yard-test` (`capture.mjs` shoots the app's intro / play / result per game, `YardTest shots`
  draws Unity's): mostly 2–5 %; what's left is the intro poster's creature (look 3's ink line, the fabric grain on
  the still), the games' random parts (opponents, obstacles), and the ★'s fallback font on the result card.

## 3. House: "Heading home" and Renovate

- **"Heading home":** ✅ done 2026-11-24. The loading screen while the house opens (`webgame/app/menu.js`
  M.headingHome, REDESIGN_V9): night falls on the house, its rooms light up as it loads, the moon and stars, the
  lettering and a tip (no bar since the user's ruling). Unity: `Menu/MenuView.Heading.cs` with the night made by
  `Menu/HeadingNight.cs` (Unity-free); `MenuScreen` loads the house under it. Test: `tools/unity/heading-test`
  (`capture.mjs` holds the app's night with every room lit; lv12: 1.04 %).
- **Renovate:** ✅ signs done 2026-11-25. The house's runtime drawings now run in Unity (item 4's "Also"), so a sign's
  saved text is drawn, and **Aa** opens the sign editor (`House/SignPanel.cs`, `HouseEdit` Sign / SignSet /
  SignToggle / SignDone, `HouseEditView` DrawSign): WRITE YOUR SIGN and the sign's name, the text (the phone's
  keyboard, TouchScreenKeyboard; the computer's in the Editor), the sign's presets (a renovation sign's row `texts`, up
  to 26 letters; a House3D sign's SIGNP, up to 16), Done; the text saved on the piece (`txt`) and the piece redrawn.
  A shell's own HTML text (`sh.texts`) is drawn too (2026-11-25, `RoomCompose.TextBox`: the page's box put on its
  baseline, text-shadow glows as blurred copies); the current app writes none (the doors' plates are off, the neon wall
  art became a renovation piece), so it only shows if the page turns them back on (`house-test roompics` with
  `ROOM_TEXTS=1` draws two test texts). `house-test signframes`
  draws a sign being written. Not seen in the Editor yet.

## 4. Sort and Hop: animated creatures on the play screens ✅ done 2026-11-24 (but the "Also")

- **Unity now:** the app's own stage pages run in the rig's realm: `jsc.mjs` takes each page's script out of
  `tools/rig/sort.html` / `hop.html` (STAGE_PAGES, in a `window` of its own with its own `#board`) and
  `tools/unity/rig/stage-host.js` is the bridge; `Creatures/RigStage.cs` makes the calls and reads each squishy back,
  `Creatures/StageView.cs` draws them (CreatureView got `Place`: any 2D box, cut to a band). The games make the app's
  calls: `Games/Sort/SortLevel.Rigs.cs`, `Games/Hop/HopLevel.Rigs.cs` (and their call sites, as Game.js), and
  `SortGame` / `HopGame` step the page's clock and draw it. The stand-in learned what the pages need (`dom-shim.js`:
  `svg.getElementById`, getBBox leaving out `display: none` children, the sort page's CSS rule through `__cssHidden`).
- **Tests:** `tools/unity/stage-test`: `capture.mjs` + scenes (the page in Chromium vs compiled: sort-rest 3.6 % of
  the squishies' pixels, hop-rest's boxes equal but Mittens' design), `sortlevel` / `hoplevel` (real levels on the
  compiled pages: the rigs take over and stand exactly where the stills / cut-outs stand).
- **Left:** see them in the Editor and on a device (timing, the doors' clip, how many rigs a frame the A15 can draw).
  Mittens on the Hop page is the web build's design (as Unity's menu), not the app page's design-v6 copy.
- **Found on the way (older than this work):** `node tools/unity/rig-test/run.mjs --all` (run with
  `DOTNET_ROLL_FORWARD=Major` where only .NET 10 is installed) stops about 110 runs in with a stack overflow in the C#
  side (deep in rive-generic.js, from a promise), right after Bunbun's park walks, whose outline point lists differ
  from the JS's at 0.000 % of pixels; both happen the same with the stand-in before this work. Bunbun and Jelli alone
  run clean. The overflow is fixed (2026-11-25): the test called the realm on its 1 MB main thread, where
  rive-generic.js's two biggest closures (600 + 341 KB frames) didn't fit; the tests' Main now runs on
  `RigThread`.
- **Also:** ✅ done 2026-11-25. The house's drawings made at runtime run on the compiled realm: the Squad House page's
  drawing scripts (house4.js on) and `tools/unity/house/draw-host.js` are compiled with the rig (`jsc.mjs`
  houseScripts: +13.8 MB of C#, 20.8 MB in all), `RigHost.HouseEval` takes HouseDraw's calls and NativeRig wires it
  as `HouseDraw.Eval`. Before, Unity had none: the beach wasn't drawn, the house map didn't open ("The map needs the
  drawing engine"), and a piece, shell or surface the export didn't have couldn't be drawn. `rig-test house.mjs`: 148 /
  148 calls answer as the JS (every exported variant and render, shells, textures, the beach in every season by day
  and night, the map). Two compiler fixes on the way (a Set's spread, an arrow's `this`); `rig-test` 1680/1680 still.
  `house-test housepics` draws the map and the beach with it. Watch on the A15: a runtime piece costs ~0.1 s to draw
  (once, then kept), the first call boots the house's part of the realm.

## 5. Small items

- [x] **Chest smash's additive glow** (2026-11-25): canvas `'lighter'` draws are now added, not laid over:
  `Canvas2D` wraps them in `mix-blend-mode: plus-lighter` and the canvas in `isolation: isolate` (so they add onto the
  canvas's own pixels, not the vault behind, as a canvas does); `Vector/SvgScene.cs` reads both (`FillNode` /
  `LayerNode.Additive`, an isolated group is a layer), `VectorRenderer` draws them with additive copies of
  VectorCover / VectorComposite (`Blend One [_DstBlend]`), and the reference rasteriser adds too. `shop-test smash-up`:
  1.0–1.7 % at every moment (it was 1.2–17.4 %). Not seen in the Editor yet.
- [x] **Squish Time's loading moment** (2026-11-25): `Games/Squish/SquishLoading.cs` (LoadingScreen.js: wood, the warm
  halo, the creature's still moving as CreatureThumbnail's 'ready' mood, "Getting ready" with the three hopping dots
  while its card is fetched, "I AM READY!" popping in with the 'ready' sound, the eased fade), over the screen as
  `SquishTime` opens (a `ScreenHost` above the HUD; touches wait for it). `loading-test` (`capture.mjs`: the page on the
  virtual clock): 0.4–2.0 %, 6.4 % at one moment of the fade's steepest part.
- [x] **Squish Time sky** (2026-11-25): `Games/Squish/SquishSky.cs`, SkyBackground.js's pieces for the screen's size
  (gradient, the two glows sized from the screen, the puffs solid to 52 %, the dot grid), not the stretched `hud/sky`.
  `loading-test` sky: 0.00 %.
- [x] **Whole-screen placeholder** (2026-11-25): `Games/Shared/ScreenBones.cs` (ScreenBones.js: the background, the
  back orb's and title's spots, the view's bones with the shine). `Menu/MenuScreen.cs` OpenUnder shows it the frame a
  game is asked for (`hub` on the warm page, Squishdoku on the wood; Hop `hub` too, though App.js still asks for
  `map` from before Hop had a hub), builds the game
  under it the next frame, then fades it out in 160 ms, and logs the build ("[Menu] Squish Stack opened in N ms": read
  it on the A15). The header's spots where the hubs have them (the user): the circle on the back orb, the title's
  bar centred (the app's sits next to the orb). `loading-test bones`: the background and bars as the app's; the app's two hub cards are
  14 dp bars (Bone's default height when `h` is undefined), Unity draws them as full cards like its in-game bones.
  `maps-test bonesframes` draws a game opening frame by frame. Not seen in the Editor yet.
- [x] **`tools/unity/saves-test` builds and passes again** (2026-11-25): `SavesTest.csproj` takes `Games/Hop/Blitz.cs`,
  and both sides play develop's games: the endless Blitz (`afterBlitz(profile, { cleared })` / `AfterBlitz(P, cleared)`
  for Stack, Sort and now Hop, paid on every run's end as payOut), Hop's stars by `takebacks`, Sort's fridge only.
  Against the emulators (`tools/unity/backend/start-emulators.sh`): 142 passed, 0 failed.
- [x] **No Mittens fallback in the menu** (2026-11-25, the user: remove it): `Menu/MenuView.cs` no longer swaps in
  Mittens when the player's creature can't be animated. Its rig runs for every creature now; if one ever can't start
  (or fails), the menu shows that creature's own still (`Characters/still/<key>`, at Mittens' scale with its feet
  where his are) and its own name plate, hidden through the intro's night like the live one. Not seen in the Editor.
- [x] **The chest's sounds** (2026-11-25): the pages synthesize them (chest-sfx.js for the smash, host.html's SND for
  the unlock), so Unity does too: `Audio/WebSynth.cs` is a small offline Web Audio (oscillators, noise, biquads,
  the gain ramps, the WaveShaper bus, the room's convolver, Chrome's own DynamicsCompressor)
  and `Audio/ChestSounds.cs` the two pages' recipes on it (every material, accent and voice; each chest's own `sfx`
  from models.json, now in `ChestMat.Sfx`). `ChestEngine` plays the hit, bounce, charge, poof and burst where
  chest-models.js does; `ChestSmashView` the unlock's card, fly, full, gather (stopped at the BAM or by a tap) and
  bam; `HeroPop.Landed` the landing. `Snd.Synth` renders off the main thread and `Audio/SynthPlayer.cs` plays the
  clip, off with "Sound effects". `tools/unity/sound-test` (its `web.mjs`: the pages' own scripts in Chrome's
  OfflineAudioContext): every sound within ~0.5 dB of Chrome's over its first 300 ms, the peaks alike; a hit renders
  in ~12 ms, a KO in ~40 ms on the desktop (the room's spectra made ahead as the smash opens: watch the delay on the
  A15). The chest page has no haptics. Not heard in Unity yet.
- [x] **The creatures react to touch** (2026-11-26, the user: on the main menu, in the Game Park and on the
  Characters screen): `Creatures/CreatureTouch.cs` hands a finger to the rig's own handlers (native-host.js `pointer`
  on the 0-100 box, `CreatureView.BoxPoint`): a tap plays that creature's poke for the spot (head, ear, nose, eye,
  cheek, belly, side, foot, tail, left / right), a 170 ms hold squeezes and lets go, a drag sideways turns it. The menu
  and the park take it inside the design's `.mm-hit` ellipse when the HUD / carousel didn't (`Menu/MenuView.Touch.cs`,
  `MenuScreen.HandleInput` / `HandlePark`); the Characters page now draws the picked creature's live rig in place of
  its still (`CharactersPage` TickLive: sqPop, hidden under the loader, `.sil` as tint .78 / saturation .3 without its
  glow, happy / love / cheer or look / surprised 350 ms after it mounts, its whole box takes touches). **Found on the
  way:** the design's rive-rig.js (Nov 13 zip) had swallowed its tap branch in a `//` comment (the let-go reaction
  added on the same line), so a tap poked nothing anywhere; `webgame/patches.mjs` makes it a block comment and
  `Gen/S_rive_rig_js.cs` is regenerated (the only Gen file that changed). The phone app's web game gets the same fix
  the next time it's built. Checked offline: a headless tap / hold / drag on 12 creatures of 10 groups (every tap a
  `poke_<spot>` state), `rig-test --scn touch,intro` 325/325 equal. Not seen in the Editor yet.
- [x] **Sounds and haptics** in the other ported screens (see `UNITY_TODO.md`); the stale "Not ported: sounds" notes
  at the top of the game and screen files are corrected. **Left:** the house's own sounds (with the house, item 1).

- [x] **The house's moving pieces** (2026-11-26): what the app moves and Unity didn't. The robot vacuum (LIV-136): a tap
  sends it out of its dock to clean for 5 minutes, wandering to free spots with its turn wiggle, jitter and dust
  sparkles, brushes and lidar turning; a tap again (or the 5 minutes) drives it home; edit mode or leaving the room
  takes it away (`House/HouseVac.cs`, `House/View/HouseVacView.cs`, `__house.vac` in the draw host). A kicked toy now
  spins as it rolls and scales for its depth (its shadow a layer of its own). The SMIL sampler is shared
  (`House/Smil.cs`, the beach's before). `house-test vacframes` draws them frame by frame. The swings, clocks, fish
  and the pieces' own animations aren't moved in the app either (it strips them for the phone's speed), so they stay
  still. Not seen in the Editor yet.

- [x] **The house, finished** (2026-11-26): the last of `HOUSE_PORT_PLAN.md`. The house map's faces
  (`export-faces.mjs`, the creatures' pictures cropped as the page does) and its weather frozen where the app freezes
  it (the map's SMIL sampled at its first moment: the clouds, the rain cloud and the snow in place); `bUse` (washing,
  brushing, digging and the rest play their own house state); a dozing friend's pose at movie night; the room redrawn
  when a piece's state changes (a fridge open, a stove on), and only the layers that changed; every TV's channel, the
  groove in the Dance Club (its own track is off in the app: `club.mp3` gone, 4.2 MB), the projector's whir and click
  and the full-screen whoosh (`Audio/HouseSounds.cs`); the film's filter per screen tier (`HouseShaders/MovieFilm`),
  the old film's hair, the speakers' rings and notes, the holo pop-outs and confetti; the toolbar's inset light, the
  tray's mouse wheel. Not needed (dead in the app): the swings' sway, house4's moving parts, the dev level popup, the
  10 s ad. Checked against the app offline: the map (`node tools/unity/house/map-frozen.mjs` then `house-test
  mapframe`: the page's own map frozen at the app's moment against Unity's, five houses and the three seasons) 0.8-2.3 %
  of pixels (it was 2.3-4.6 % with the weather unfrozen); Unity's frozen markup drawn by Chrome is the page's to the
  pixel (0.00 %), so what's left is the offline rasteriser's own difference; `house-test map` (the markup) identical; the
  house sounds (`sound-test`) within 0.5 dB of movie-night.js's own in Chrome. Not seen in the Editor or on the phone
  yet (the Movie Room's look, the faces in the labels, the robot and the ball, the beach's and yard games' redraw cost).

## 6. Decide ✅ decided 2026-11-27

- [x] **Android back over the house's Catalog:** the app leaves the house at once (`webgame/app/bridge.js` clicks
  `.mm-hback`). The user: match the app. `House/View/HouseScreen.cs`: back on the house map returns to the room (the
  app's map Back); anywhere else in the house (the Catalog and its detail, Renovate, a focused friend, a piece's menu)
  it leaves the house at once, saved, as the app's back orb does. The yard games keep their own back.
- [x] **A new player's living room has no starter furniture** (checked 2026-11-25, app and Unity the same:
  `house-test roompics <dir> fresh-lv1` vs the app's page on a fresh profile): the page's RSTART (a couch, a centre
  table, the TV) never lands, because initH's migrations make `rooms.living` first (tvFix an empty list, win31 its
  window, LIV-012) and unlockRooms' `rnStart` only seeds a room with no list. The user: seed them in Unity.
  `HouseSave.SeedStarters` (on in the app): a room opening for the first time with no floor piece gets its starters
  (`StartFloor`, rnStart's floor half), so a new house's living room has LIV-006 / LIV-016 / LIV-011 by its window.
  Only new houses: a saved house has `open.living` already. `house-test starters`: fresh-lv1 and lv12 get the three,
  every other room as the page's, saved and loaded back with no second set. The page-exact checks (`house-test save`,
  `markup`, `pixels`, `chrome`) load with it off (`LoadFixture`); `roompics` draws Unity's (with it). The app's own
  page still has the bug (the same save is read by both: a house Unity made shows the starters in the app too).
- [x] **The new-player tutorial:** gone from develop's app (App.js, 2026-11-20: "the guided tutorial ... gone; a new
  player goes straight to the menu"); nothing to port. What was left of it in Unity's Squish Time is gone too (2026-11-27):
  coins were x10 when `profile.tut` was 'goal', and the gesture and settings hints were hidden while `profile.tut` was
  set and not 'done' (an old player's leftover step hid them for good). Now the multiplier is the streak's alone and
  the hints show on every visit until the first touch, as SquishScreen.js (`SquishRules.CoinMultiplier`,
  `SquishTime.Init`). Squish Time's one-time gesture hints are the app's only tutorial, and Unity has them.

## 7. Outside the code

- [ ] **Test in the Unity editor and on the Galaxy A15:** frame rate (the creature rig: `NativeRig.LastFrameMs`; the
  result card has three at once), start-up time on Android, build size of the generated rig code under IL2CPP. If it
  stutters, the next performance steps are in `UNITY_TODO.md` (the rig still allocates about 480 KB per creature per
  frame in look 3, 2026-11-27; the biggest part is still small `[x, y]` point arrays kept or passed on).
- [ ] **Deploy the server functions for `develop`** (`functions/`). Until then the daily spin pays 150 coins and
  chests roll the old way.
- [ ] **Release setup** (`UNITY_TODO.md`): the real AdMob ids (`App/Ads.cs` has Google's test ids), the Unity license
  secrets in GitHub for CI, the Unity app's Android id in Firebase (`com.plushcrush.unity`) or the old app's id, the
  app and its products in the Play Console, a test purchase and a rewarded ad on the phone.

## 8. From the screen table (`UNITY_SYNC_DEVELOP.md`)

- [x] **The game intro's rain / snow** (2026-11-25): `Menu/IntroRain.cs` (intro.js rainBuild), on the frame over the
  house, under the captions, from the night into the morning; `auth-test rain` 0.10 % (capture-intro.mjs
  `WEATHER=rainy|snowy`). Left there: a run in the Editor for timing and placement.
- [x] **The chest unlock's creature after BAM** comes out live on its native rig: done on 2026-11-24 (1aeeaa3,
  `Creatures/HeroCreature.cs`); the screen table still said otherwise. 2026-11-25: its motion (popAt: the grow out of
  the burst, the spin, the hop, the landing's dust and sparkles, 'happy') moved into `Creatures/HeroPop.cs` (no
  UnityEngine), which `shop-test unlockframes` uses to draw the whole unlock frame by frame with the rig.
- [x] **Blitz cards' unit** (board / round / puzzle): the code already said the right word per game (`StackBlitz`
  puzzle, `SortBlitz` round, `HopBlitz` board); its row in `UNITY_SYNC_DEVELOP.md` is ✅ now.
