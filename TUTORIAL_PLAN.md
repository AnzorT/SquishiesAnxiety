# The first-run tutorial and the mini games' video popup: the plan (2026-12-15)

Agreed with the user step by step (2026-12-15). **Built: steps 0-8 (the whole tutorial), the game changes and the Squish Time tap / hold
coins** (see "Built so far" below); the video popup is not built yet. Mockups: the tutorial look (the real
animated Mittens at the side of the screen, the bubble by his mouth, his mouth moving as the text types, the rest of the
screen dimmed with the target lit, a hand tapping it) and the "video is coming" popup in the mini games.

## Who gets it

- New accounts only, the first time the app runs after the intro's START. Existing players never get it.
- Progress is saved on the profile (`tut`, `UserData.SetTutorialStep`) at every step: closing the app, a crash, a new
  phone or a reinstall with the same account all continue from the saved step (the step starts again from its own
  screen; a step inside a mini game starts that game again).
- Every reward (the gift, each XP grant, each level up, the free tub and bed on skip) is given once only, marked on
  the server, so a restart can never pay twice.
- No connection: the tutorial waits with a "no connection" message (the chest and the purchases need the server).
- Settings "Replay tutorial": developer mode only.

## While it runs (tutorial mode)

- Only the lit target can be tapped; the rest of the screen is dimmed and blocked. After ~8 s idle the hand bounces
  again and Mittens repeats the line. The Android back button does nothing; leaving a game early brings the player
  back to the step.
- The player can only do and buy what the step says (shop, catalog, rooms, games). No other purchases until the
  tutorial ends or is skipped.
- Held until it ends: the daily spin, the streak intro, achievements, the daily challenge popup, NEW GAME UNLOCKED
  (except the tutorial's own), the notifications permission ask, every ad (Squish Time's "watch ad" buttons, the
  mini games' video popup) and the level 3 prize chest.
- The guide is Mittens (the starter creature from the welcome chest), the live rig, idle with his paws moving and his
  mouth talking.

## The steps

0. **Hi** — Mittens walks in: "Hi, I'm Mittens! Let me show you around." Then the **welcome gift**: until it's opened
   the menu shows **0 coins and 0 gems** (the user, 2026-12-15). A treasure chest of coins and gems drops in; tapped,
   it shakes, light leaks from under its lid and it bursts open in a white flash; as the flash clears the chest stands
   open, heaped with coins and gems, "+200" and "+600" under it and by the counters, which now show 200 and 600 (a new
   account starts with no coins: the gift's 200 are its first; the 600 start gems. The user, 2026-12-15).
1. **Squish Time** — tap PLAY; when the Game Park's animation ends and the cards show, explain the game cards (only
   Squish Time can be opened now). Open Squish Time; the 2D / 3D popup: only 2D can be picked. Explain how to squish
   and earn coins (tap, hold, rub). Objective: **earn 100 coins** (a progress bar). The "ouch" punishment for fast
   jabs is off in the tutorial.
2. **The Shop** — back to the menu, into the Shop. Explain the chests: each group (Snack Shack, Fruit Patch, ...) has
   its own chests with its own creatures, in rarities (Common, Rare, Epic, Legendary). Buy a **Snack Shack Common chest
   (300 coins)**. The drop is forced: a Snack Shack common creature the player doesn't have, no upgrade. On the card
   and its progress bar (1/5): to unlock a creature, collect its number of cards (Common 5, Rare 10, Epic 12,
   Legendary 14); unlocked creatures appear in Characters — back on the menu, Mittens points at CHARACTERS.
3. **Level 2** — back on the menu, the tutorial gives the XP for level 2 (+200 XP): the LEVEL UP animation, its
   reward cards show **Cribfluf unlocked** (and the level's 300 coins). On the menu, explain levelling up and how to get
   XP, with a new screen: a collage of the game cards (Squish Time, the park, the yard, the club, the puzzle games).
4. **Cribfluf** — into the house. Explain the house and its rooms; open the **map** and explain it; back to the living
   room (Mittens takes them). Objective: **buy a floor, walls and a ceiling** for the living room (the cheapest:
   wall LIV-001 30, floor LIV-005 45, ceiling LIV-009 70). Then **level 3** (+300 XP): the reward cards show the
   **kitchen** (the game opens with the fridge, step 5).
5. **The kitchen** — go to the kitchen. Objective: **buy the fridge** (KIT-015, 125). It unlocks the feeding game
   (the NEW GAME UNLOCKED animation). Mittens is in the kitchen (he came along): tap him, and his needs card comes up;
   explain the need bars (only Food shows now). Explain the food: the kitchen comes
   with 5 of each starter food, and to buy more food you go to the catalog — show where the food is in the catalog.
   Play **Feed Squad**: explain how it works and that each creature likes some foods and dislikes others (Mittens
   dislikes every starter food; a free fish, his favourite, shows a "like").
   **Then ask: finish the tutorial, or skip it?**
   - **Skip**: the player is levelled up to level 5 (what they would have reached), gets the **tub and the bed free**,
     sees the unlock animations of the bath game and Shh! Sleepover, and goes to the menu: "Have fun exploring! There
     are hidden secrets in every place... Happy squishing!"
6. **The bathroom** — **level 4** (+400 XP): reward cards show the bathroom (and level 4's 400 coins). Go there; **buy the tub**
   (BTH-015, 125); NEW GAME UNLOCKED: Bubble Scrub; the Bath bar appears; play Bubble Scrub.
7. **The bedroom** — **level 5** (+500 XP): reward cards show the bedroom. Go there; **buy the bed**
   (BED-015, 125); NEW GAME UNLOCKED: Shh! Sleepover; the Sleep bar appears; play it.
8. **The end** — a short intro to the Daily Challenges (open since level 3), then the same goodbye as the skip.

## What changes in the game

- **Room levels**: Cribfluf 2 (it has no lock today), kitchen 3 (was 2), bathroom 4, bedroom 5 (was 6). Rooms a player
  already has stay open.
- **Catalog levels**: in each of those rooms the tutorial's items open at the room's level (living: wall, floor,
  ceiling at 2; the fridge at 3; the tub at 4; the bed at 5) and every other item of that room needs at least one level
  more.
- **Starter furniture**: a new kitchen, bathroom and bedroom no longer come with the fridge, the tub and the bed (the
  tutorial buys them; a skip gives them).
- **Level up rewards** show the rooms a level opens, with Cribfluf at level 2. Not the house's mini games (2026-12-16,
  the user: "take the minigames unlocked from the level up reward (it only unlocks when the fridge is bought)"): Feed
  the Squad, Bubble Scrub and Shh! Sleepover open when their fridge, tub or bed is bought (NEW GAME UNLOCKED!).
- **Need bars and their reminders** show only once the game that fills them is unlocked (Food: the feeding game,
  Bath: Bubble Scrub, Sleep: Shh! Sleepover); until then that need stays full and no reminder (phone or server) is
  sent for it.
- **Squish Time coins** (all players): +1 coin a tap, +2 for a hold (a press kept ~0.5 s; once a hold), on top of the
  rubbing's 5 coins every 1.5 s. Taps count at most 3 a second (so spamming doesn't beat rubbing; the jab punishment
  stays outside the tutorial).
- **XP**: the tutorial grants the exact XP for each level (buying furniture gives no XP).

## The coins (today's prices and level prizes; the sign-up's coins 0)

| step | coins |
|---|---|
| sign-up 0 + welcome gift 200 | 200 |
| Squish Time goal +100 | 300 |
| Snack Shack common chest −300 | 0 |
| level 2 prize +300 | 300 |
| living room wall + floor + ceiling −145 | 155 |
| level 3 prize (a chest, held) | 155 |
| fridge −125 | 30 |
| level 4 prize +400 | 430 |
| tub −125 | 305 |
| level 5 prize (+30 gems) | 305 |
| bed −125 | 180 |

New accounts start with no coins (was 250; the user, 2026-12-15: the gift's 200 are the first). The chest takes
exactly what the player has (Squish Time pays at least 100); the lowest point is 0, after it, and 30 after the fridge.
A skip after the feeding game: level 5 with 430 coins, the tub and bed free.
(Buying a food pack, 50 coins, is shown in the catalog but not required.)

## The mini games: the "video is coming" popup

- No dim and no tutorial in the mini games.
- Each time a game steps up its difficulty (Hopscotch: each lap; the others: their own step-up points, to be listed
  game by game), the game pauses: a popup "LAP 2! It gets faster from here. A short video is coming..." with a 3-2-1
  ring, then a video ad (a between-levels ad unit, next to today's rewarded one), then GO! and the game carries on.
- No ad loaded: the countdown ends and the game goes on. Not during the tutorial, not in a player's first game, not in
  the first minute of a game, at most one every 2 minutes (to confirm).

## Built so far

**Phase 1 (2026-12-15): the tutorial base, step 0 (hi + gift) and step 1 (Squish Time, earn 100).**
- `App/Tutorial.cs`: the host (its own world x = 80000 and camera, depth 62, on only while it shows; the DailyPopup
  way). `Tutorial.Blocks` (a press that starts outside the lit target is swallowed until lifted), `BlocksBack`
  (Escape), `NoPunish`, `Holding` (holds the daily spin, the streak intro, achievements, the challenge popup and
  LEVEL UP while a tutorial step is due). The steps run as phases; each step saves `tut` on the profile, so a restart
  goes back to the start of its step. The gift is paid once (`tutPaid.gift`: +200 coins; the 600 gems are the
  server's start grant).
- `Screens/Tutorial/TutorialView.cs`: the dim with the lit hole (4 solids), the pulsing ring, the tapping hand,
  Mittens (the live rig, idle, mouth and paws moving while he talks), the bubble with the typed line, the goal bar,
  the welcome gift (a treasure chest that shakes and bursts open in a white flash; the menu's wallet shows 0 and 0
  till then: `HudValues.Shown`, `TutorialSteps.GiftWaiting`).
- `Screens/Tutorial/TutorialSteps.cs`: `tut` → step; `LastBuilt` (8 since phase 8, the last step: a player saved past it plays on
  as before and picks the tutorial up at that step once it's built). Accounts with no `tut` never get it.
- Settings → developer → "Replay tutorial" (writes `tut = start`).
- Lab: `tut=0` / `tut=1` in the PerfLab params starts that step without the profile.
- Offline previews: `scr-tut-hi`, `-gift`, `-play`, `-cards`, `-goal`, `-back`, `scr-tut-all` (the whole of steps 0-1).

**Phase 2 (2026-12-15): step 2, the Shop.**
- `App/Tutorial.cs`: step 1 goes straight on into step 2: the park's back lit (`MenuScreen.ParkBackRect`), then SHOP;
  the Shop opens on the Snack Shack's page (`ShopView.ShowGroup`), its chests lit and explained (groups, rarities),
  OPEN on the Common lit (`ShopView.BoxOf`, the Shop's own hit boxes), the smash tapped anywhere (it says how itself),
  the card lit with its name, then its copies' bar ("Collect 5 cards...", the rarities' counts), COLLECT lit, the Shop's
  back, and on the menu CHARACTERS lit (any tap ends the step). `tut` = "3" once the card shows; a restart before that
  goes back to SHOP (the chest bought already: straight to the Shop's back / Characters).
- The forced drop is the server's (`functions/squad.js` `tutorialPick`): a `groupChest` for Snack Shack Common while
  `tut` is "2" holds a Snack Shack common the player has neither unlocked nor found a copy of, no upgrade, once
  (`tutPaid.chest`, written with it). Tests: `functions/squad.test.js`.
- Every screen of `Screens/` (ScreenViewHost) now skips the tutorial's presses (`Tutorial.Blocks`) and Android's back
  (`BlocksBack`); `ScreenViewHost.Settled` (built, its loading screen gone). `ShopScreen.Current` / `.Opening`,
  `ChestSmashView.Result` / `CardBox` / `SideBox` / `CollectReady` for the tutorial to read.
- The guide's bubble can sit over his head at the screen's edge (`Say(..., high: true)`), clear of the card.
- Offline: `dotnet tools/unity/shop-test/bin/Release/net8.0/ShopTest.dll tut <dir> [every ms] [scale]` runs step 2 on
  the real Shop and chest code (frames and a still of each part; `TUT_LAYER` / `TUT_RIGLOG` as screens-test's, for the
  live rig).

**Phase 3 (2026-12-16): step 3, level 2.**
- `App/Tutorial.cs`: Characters' tap goes on into step 3: the level crest lit ("This is your *level*. Here's a bonus:
  *200 XP*..."), the XP written (`GiveXp`: what reaches `XpToReach(2)`, with `level` 2 and `tutPaid.xp2`, in one write,
  never twice), then once the write is back LEVEL UP 1 → 2 over the menu (`MenuScreen.TutorialLevelUp`: claimed on the
  server as ever, `levelClaim` paying level 2's 300 coins; a test offline and in the lab). Its cards: the 300 coins and
  **Cribfluf** (`levelpass.json` row 2 `room-cribfluf`, its card picture made with `shop-test card`). After it: the crest
  again ("Every new *level* brings *prizes*..."), the games collage with Mittens at the right ("Earn *XP* and *coins* by
  playing games!", twelve games' cards, then "There are over *12 games* to explore in *Squish Squad*!"), the gems (the menu's gems pill lit: "Use them to open *Epic* and *Legendary*
  chests, or swap them for *coins*"; then a picture of the Shop's Gems page: "Need more *gems*? Get them in the *Shop*,
  on the *Gems* page!"), CRIBFLUF lit ("level 2 opened *Cribfluf*"), a tap goes on into step 4 (`tut` = "4"). A restart: before the XP, from the crest;
  after it, LEVEL UP again (`levelGot.2` not set) or the crest after it.
- The pictures: `Resources/Tutorial/xp-games.png.bytes` (1240 x 760, twelve game cards: `tools/unity/tutorial/
  xp-collage.py`) and `gems-shop.png.bytes` (1160 x 560, the Shop's Gems page as the Unity code draws it for a new
  player, `shop-test render <dir> gems-tut`, framed, its Gems tab ringed: `tools/unity/tutorial/gems-shop.py`), each
  decoded off the main thread before it shows and let go as it leaves (OPTIMIZATION.md).
- The rooms' levels (done): Cribfluf 2 (the menu's CRIBFLUF is locked below it, a toast), kitchen 3, bathroom 4,
  bedroom 5; a room once open stays open. The living room's exported shell is keyed with the new door locks.
- Offline previews: `scr-tut-xp`, `scr-tut-games`, `scr-tut-gems`, `scr-tut-gemshop`, `scr-tut-house` (screens-test render), `scr-tut-step3` (the whole step on
  one clock, LEVEL UP included: screens-test movie; `TUT_BG1` / `TUT_BG2` a menu screenshot at level 1 / 2); LEVEL UP 1 → 2:
  `levelup-test frames <dir> 1 2 <ms>`.

**Phase 4 (2026-12-16): step 4, Cribfluf and level 3.**
- `App/Tutorial.cs`: CRIBFLUF lit ("Tap *CRIBFLUF* to go in!"), the walk in; once the house is settled
  (`HouseScreen.Settled`): the welcome ("This is the *living room*"), its rooms ("New *levels* open them!"), the map's
  button lit, the map ("Tap a room to go there. A room with a *lock* opens at a new *level*"), its living room lit
  (back to it), then the goal "Fix up the living room" 0/3: for the wall LIV-001 (30), the floor LIV-005 (45) and the
  ceiling LIV-009 (70) in turn, the drawer's tab, its Catalog button, the Catalog's tab (Floor, Ceiling), the card's
  BUY, the detail's Buy, Put it up (the room shows it), each lit in turn and only it taps. Then "Your living room looks
  great! Here's *300 XP*..." (`GiveXp(3, "xp3")`), LEVEL UP 2 → 3 over the house **held**
  (`MenuScreen.TutorialLevelUp(2, 3, held: true)`: the level's unlocks only, the Kitchen, AWESOME!;
  its road prize, a chest, is neither shown nor claimed: it waits on the Level Road), the Catalog sells at level 3 at
  once (`HouseScreen.SetLevel`), "Level 3 opened your *kitchen*! Let's go and see it.", then `tut` = "5".
  Coins: 300 → 155. A restart: CRIBFLUF again; in the house, on from what's up (the XP paid: level 3's line).
- The house's side: `HouseScreen.TutorialRect(what)` (the map button, the drawer's tab and Catalog button, the map's
  rooms, the Catalog's tabs, card buttons, Buy and Put it up, in screen px), `Settled`, `MapOpen` / `MapUp`,
  `DrawerOpen`, `CatalogOpen` / `CatalogCat` / `CatalogDetail`, `Owns` / `IsUp`, `SetLevel`; its touches skip a press
  `Tutorial.Blocks` takes (and the latch while a room comes in), its back is off (`BlocksBack`). `MenuScreen.House`;
  `TutorialLevelUp` comes up over the house too (the house stands still under it).
- The catalog's levels (done for the living room): its wall, floor and ceiling LIV-001 / 005 / 009 at 2, every other
  living room item at 3 at the least (`catalog.json`; `tools/unity/house/export-house.mjs` `tutorialLevel`).
- (Level 3's card for Feed the Squad, `game-feed`, was taken out again in phase 5: the game opens with the fridge.)
- The bubble's lines no longer break between a highlighted word and what follows it with no space ("*walls*, a"):
  `Ui/Screens/TextFlow`, as Chrome.
- Offline: `house-test tutshots <dir>` draws the house as the step sees it (the living room bare and with each surface
  up, the map at level 2, the Catalog's spreads and details as .svg, `boxes.json` its taps); `scr-tut-step4` (screens-test
  movie, `TUT_HOUSE`: those composed with the house's HUD at 2340 x 1080) films the step.

**Phase 5 (2026-12-16): step 5, the kitchen, Feed the Squad and the question.**
- `App/Tutorial.cs`: after level 3's line, the map's button lit ("Let's go to your new *kitchen*!"), the map's kitchen,
  then "This is your *kitchen*!... no *fridge* yet" (goal "Buy a fridge"), "A fridge opens a new game: *Feed the
  Squad*!", and step 4's Catalog phases for the Mini Fridge (KIT-015, Electronics, 125: coins 155 → 30). Its Buy opens
  Feed the Squad: NEW GAME UNLOCKED! (`HouseShop.BuyR` → `HouseScreen.ShowUnlock`), its LATER lit ("We'll play it in a
  moment"), then the detail's **Place it** (a bought piece of a start slot goes to its start spot: `HouseSave.PlaceStart`,
  the Catalog closes). Mittens is in the kitchen (he came along on the map's trip, not picked: `HouseCreatures.CarryKey`
  / `HouseScreen.TutorialCarry`; brought in should he be elsewhere: `BringSquishy`), lit: "Tap *Mittens* to see how
  Mittens is doing." (only he taps: `TutorialRect("squishy:<key>")`); picked, his needs card comes up, lit with Food
  alone ("This is *Mittens*'s *Food* bar...", "The *Bath* and *Sleep* bars come later"), the food picture (`Resources/Tutorial/food-catalog.png.bytes`: the Catalog's Food tab ringed,
  `tools/unity/tutorial/food-catalog.py`; "Your kitchen came with *5* of each starter food..."), FEED SQUAD lit, the
  game's card, Mittens on WHO'S HUNGRY?, then the carrot (the starter he likes least: "Yuck! ... dislikes others", "One
  it dislikes takes a little *off*!": the lowest level takes 5 off), a free fish (his favourite, once: "Give it a
  try"), "Mittens *loves* it! See how much the bar went up?" (+22), the game closed, and the question: **Show me
  more** (`tut` = "6": step 6) or **Skip tutorial** (the game's gold and white buttons, `CardArt.ButtonLook`): "Here's a head start: *level 5*, a free *bathtub* and
  a free *bed*!" (`GiveXp(5, "skip")`), LEVEL UP 3 → 5 (level 4's 400 coins, level 5's 30 gems, the bathroom, tier 1,
  the bedroom), the tub and bed given at their start spots (`HouseScreen.GiveStarters`),
  NEW GAME UNLOCKED! for Bubble Scrub and Shh! Sleepover ("A gift: a bathtub for your bathroom!"; LATER lit), the
  goodbye, and `tut` = "done". A restart: the kitchen (the fridge bought: the needs card on), a skip already paid goes
  on from the gifts.
- The house: a new kitchen, bathroom and bedroom no longer get the fridge, tub and bed (`HouseSave.Bought`: their start
  slots are skipped; `GiveStart` / `PlaceStart` put them at their spots). Feed the Squad opens with any fridge owned
  (`HouseFood.FeedOpen`), Bubble Scrub with any tub (`HouseBath.Open`), Shh! Sleepover with any bed; buying the
  first fridge or tub shows NEW GAME UNLOCKED like the bed's and the yard's (`feed-lock` / `bath-lock` posters). The
  catalog's levels: KIT-015 3, BTH-015 4, BED-015 5, everything else in those rooms one more at the least.
- The needs: a need is locked until its game opens (`HouseNeeds.Gate`: Food by a fridge, Bath by a tub, Sleep by a bed);
  locked, it stays full, it's not on the needs card (its height follows its rows, `HouseNeedsCard.HeightFor`) and no
  reminder is planned for it (`NeedsPlan` skips it: the server's reminders come from the app's plan, so it sends none).
- Feed the Squad's Food meter is drawn as the house's needs card draws Food (`Ui/NeedArt`: the apple, "Food", the
  green / yellow / red bar; it was a pink heart), the same value (the house's need).
- Offline: `house-test tutshots` also draws the kitchen (bare, the fridge in), its Catalog, the map at level 3, FEED
  SQUAD and the needs card; `feed-test video` with `FEED_TUT=1` (the tutorial's foods, `FEED_AT` / `FEED_FISH`) and
  `feed-test tutflow`; `unlock-test seq` (a reveal's frames over a picture: cases `fridge`, `tubgift`, `bedgift`);
  `scr-tut-step5` (screens-test movie: the step end to end over those).
- (2026-12-16) A need opens full (its game wasn't open: it stayed full), so the tutorial brings the one it shows down
  first: Food to 40 as Mittens is lit (`HouseScreen.TutorialLow`, kept: never raised), so the bar has room to fill.

**Phase 6 (2026-12-16): step 6, level 4, the bathroom's tub and Bubble Scrub.**
- `App/Tutorial.cs`: **Show me more** goes on into step 6 (`tut` = "6"): "Let's keep going! Here's *400 XP*..." (`GiveXp(4,
  "xp4")`), LEVEL UP 3 → 4 over the house, not held (`MenuScreen.TutorialLevelUp(3, 4)`: its cards level 4's 400 coins and
  the **bathroom**; COLLECT claims them: coins 30 → 430), the Catalog sells at level 4 at once (`SetLevel`), "Level 4
  opened your *bathroom*!", the map's button (Mittens carried along: `TutorialCarry`), the map's bathroom, "This is your
  *bathroom*!... no *tub* yet" (goal "Buy a tub"), "A tub opens a new game: *Bubble Scrub*!", step 4's Catalog phases for
  the Clawfoot Tub (BTH-015, Furniture, 125: 430 → 305), NEW GAME UNLOCKED! Bubble Scrub (LATER), **Place it**, Mittens
  lit ("Uh oh, Mittens got *muddy*!": his Bath brought down to 30, `TutorialLow`), tapped: his needs card with Food and
  Bath ("Now there's a *Bath* bar too!...", "A bath in *Bubble Scrub* fills it up"), BATHROOM GAMES lit
  (`TutorialRect("bathbtn")`), Bubble Scrub's card, BATH TIME (Mittens picked for him: he's dirty; else his tile first),
  "The line under the tub says which *tool* to pick...", then the bath is the player's (nothing dimmed or blocked),
  "All clean!": "Mittens is squeaky clean! See the *Bath* bar fill up?", the game closed, "Give your squad a *bath*
  whenever they get muddy", `tut` = "7" (step 7, not built yet). A restart: the house, then on from where it was (the XP,
  LEVEL UP, the way to the bathroom, the tub, Mittens' bath). Steps 5 and 6 share the Catalog's and the reveal's phases
  (`Cur`, `ItemNext`).
- Bubble Scrub's side: `BathFlowView.BoxOf` ("card", "tile:<key>", "go", "done") and `Picked`; `BathScreen.Page` /
  `BoxOf` / `Leave`; the house's `BathOpen` / `BathUp` / `BathPage` / `BathBoxOf` / `BathPicked` / `CloseBath`, `Level`.
- Offline: `house-test tutshots` also draws the bathroom (bare, the tub in), its Catalog (Furniture, the tub's detail,
  bought), the map at level 4, BATHROOM GAMES and the needs card with Food and Bath; `bath-test tutvideo <dir>` (Mittens
  alone at 30 in the starter tub: the games page, WHO NEEDS A BATH?, the whole bath played at a person's pace to "All
  clean!", every frame; its boxes and moments); `unlock-test seq` case `tub` (the bought tub's reveal); `scr-tut-step6`
  (screens-test movie: the step end to end over those).

**Phase 7 (2026-12-16): step 7, level 5, the bedroom's bed and Shh! Sleepover.**
- `App/Tutorial.cs`: step 6's goodbye goes on into step 7 (`tut` = "7"): "You're doing great! Here's *500 XP*..."
  (`GiveXp(5, "xp5")`), LEVEL UP 4 → 5 over the house (`MenuScreen.TutorialLevelUp(4, 5)`: its cards level 5's 30 gems,
  tier 1 and the **bedroom**), `SetLevel(5)`, "Level 5 opened your *bedroom*!", the map's button (Mittens carried along),
  the map's bedroom, "This is your *bedroom*!... no *bed* yet" (goal "Buy a bed"), "A bed opens a new game: *Shh!
  Sleepover*!", the Catalog's phases for the Foam Mattress (BED-015, Furniture, 125: 305 → 180; it holds one), NEW GAME
  UNLOCKED! Shh! Sleepover (LATER), **Place it**, Mittens lit ("Mittens is *yawning*!": his Sleep brought down to 25,
  `TutorialLow`), tapped: his needs card with all three bars ("Now there's a *Sleep* bar too!...", "A night in *Shh!
  Sleepover* fills it up"), BEDROOM GAMES lit (`TutorialRect("sleepbtn")`), the game's card, LET'S GO (Mittens picked
  for him: the sleepiest; else his tile first), REGULAR MODE, EASY, then on the night's card (its three pictures say it
  too) "*Hold* anywhere for a pillow fight! When you see *feet* under the door, *let go* and hide before Mama Paws looks
  in!", PLAY, then the night is the player's (nothing dimmed or blocked; HOW TO PLAY too). The result: with a star,
  "What a night! A sleepover fills up Mittens's *Sleep* bar." and the game closed; caught out with none, AGAIN lit ("Oops,
  Mama Paws caught you!... Tap *AGAIN*!") and the night again. Then "Have a *sleepover* whenever your squad gets sleepy.
  Sweet dreams!", `tut` = "8" (step 8, not built yet). A restart: the house, then on from where it was (the XP, LEVEL UP,
  the way to the bedroom, the bed, Mittens' night). Steps 5, 6 and 7 share the Catalog's and the reveal's phases (`Cur`,
  `ItemRoom`, `ItemPre`, `ItemNext`).
- Shh! Sleepover's side: `SleepFlowView.BoxOf` ("card", "tile:<key>", "go", "regular" / "blitz" / "rules", "easy" /
  "medium" / "hard", "back" / "play", "again" / "harder") and `Stars`; `HubButton.Box`; `SleepScreen.Page` / `BoxOf` /
  `Picked` / `Stars` / `Leave`; the house's `SleepOpen` / `SleepUp` / `SleepPage` / `SleepBoxOf` / `SleepPicked` /
  `SleepStars` / `CloseSleep`.
- Offline: `house-test tutshots` also draws the bedroom (bare, the bed in), its Catalog (Furniture, the bed's detail,
  bought), the map at level 5, BEDROOM GAMES and the needs card with all three; `bedroom-test tutvideo <dir>` (Mittens
  alone at 25 on the 1-player bed: the games page, WHO'S SLEEPING OVER?, then every frame of the hub, EASY, the night's
  card, the night played by the careful player (3 stars, the party bar full) and the result; its boxes and moments);
  `unlock-test seq` case `bed` (the bought bed's reveal); `scr-tut-step7` (screens-test movie: the step end to end).

**Phase 8 (2026-12-16): step 8, the Daily Challenges and the goodbye.**
- `App/Tutorial.cs`: step 7's goodbye goes on into step 8 (`tut` = "8"): the house's back orb lit ("That's your whole
  house! Let's go back to the *menu*. Tap here."), the menu, its Daily Challenges orb lit ("One last thing! Tap the *Daily
  Challenges* button."), the sheet, then its parts lit one line at a time (a tap goes on, nothing in it tapped): "These
  are your *Daily Challenges*! There are new ones every day.", the In Squish Squad column ("Some are done in the
  *games*..."), In the Crib ("...and some in your *Crib*..."), the first challenge ("Finish one, then tap *CLAIM*: every
  challenge pays *100 coins*!"), the chest's strip ("Claim all *6* to open the *daily chest*: *500 coins* more!"), X lit
  ("Come back every day for new ones!"), then the skip's goodbye ("Have fun exploring! There are hidden secrets in
  every place... Happy squishing!") and `tut` = "done": the tutorial is over. A restart at step 8: the menu's orb again.
- The sheet's side: `DailySheetView.BoxOf` ("board", "close", "game", "crib", "row", "chest"), `DailySheetScreen.BoxOf`;
  the menu's `DailyOpen` / `DailyUp` / `DailyBox`; the tutorial's "daily:" and "menu:" targets.
- Offline: `scr-tut-step8` (screens-test movie) over the A15 menu screenshot made over as the menu is now (the daily
  orb where the trophy was, the trophy and the pills one orb left, the level 5 crest; `screens-test menu8 <dir>` writes
  the orb and the crest as the game draws them).

## Still open

- The real ad unit ids (today: Google's test unit).
- Each mini game's step-up points.
