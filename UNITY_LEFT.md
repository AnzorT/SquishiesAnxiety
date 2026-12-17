# Unity port: what's left (as of 2026-12-05)

The goal: the Unity app (`unity/`) matches the React Native app on `develop` exactly. Most of it is done. This file
lists what isn't, so it can be picked up item by item with Claude Code.

## Developer mode, full screen: wallet, level, test switches, reset (2026-12-17, branch `claude/eloquent-feynman-tmjvjm`)

The user's ask: Developer mode opens a full-screen page instead of the small popup, with coins, gems and level ("the
changing level doesn't work well, fix it"), a button to reset everything and see the tutorial again, a switch that
opens every level, god mode (no hearts lost), and a way to make sure nobody else can use it in production.

- **The page** (`Screens/Settings/DevDashboardView.cs`, host `DevDashboardScreen.cs`; Settings' "Developer mode" row
  opens it as Stats opens: `SettingsView.OnOpenDev`). Settings' look (the wood, the back orb, one cream sheet) in three
  columns: WALLET (Coins and Gems: a box to type a number in, +1K / +10K / 0 and +100 / +1K / 0; Level: − box + and 1 /
  5 / 10 / 20), TESTING (All levels open, God mode, FPS counter), REPLAY & RESET (the Deals streak's Next day / Start
  over, the level road's Claim prizes again, the tutorial's Play it again, RESET EVERYTHING: a second tap within 3 s).
  The header says whether the account is a tester. The old popup (`TestWalletView`) is left for the emulator test only.
  Render: `dotnet run -c Release --project tools/unity/screens-test -- render <dir> scr-dev` (`scr-dev-guest`: no claim).
- **The level fix.** testWallet wrote the level, but the app saw it only at the profile feed's next poll (up to 15 s):
  the panel showed the old level, so a second + set the same level again, and the menu and the house stayed behind.
  Now every call reads the profile again at once (`Feed.Refresh`), the page shows the function's answer, and the + / −
  count from it. On the server a level set is the level as reached and seen: `lvSeen` at it (no LEVEL UP card paying
  every level between: "Claim prizes again" brings the card back) and the road's prizes above it no longer claimed.
  `MenuScreen.DevLevelSet` lets the LEVEL UP card come again after a lower level (it waited for the highest level
  shown that launch). A lower level doesn't close rooms the house already opened (the house's own save).
- **RESET EVERYTHING**: testWallet `reset: 'all'` (functions/index.js) sets the profile as a new player's
  (`newProfile`, now shared with the OAuth sign-up: 0 coins, level 1, Nimbo and Mittens, `tut` "0"), keeping the
  email, age, nickname, provider, the phone's reminders token and what was paid for (Remove Ads, creation credits), and
  deletes `users/{uid}/crib` (the Crib and the Squad House). Creations (`customCreatures`) stay. Then the device:
  `App/DevReset.WipeDevice` drops every PlayerPrefs save but the sign-in, sound, FPS counter, developer mode and its
  switches; `DevReset.Restart` starts the app again (Android: `Intent.makeRestartActivityTask`, then the process ends;
  the Editor: play stops). Not tried on a phone yet: if the app only closes, open it again.
- **All levels open** (`DevTools.AllLevels`): every level on Squish Sort's, Squish Hop's, Squish Stack's and
  Squishdoku's maps can be played (`LevelMap.StateOf`: past the player's level they show as done) and the rooms' star
  gates hold nothing (`StarGate.Holds`). Winning a level past yours records its stars but doesn't move your level on.
- **God mode** (`DevTools.God`): no heart lost in Squish Sort (`Mistake`; its Blitz goes on), Squishdoku and its Blitz,
  Squish Stack's Blitz, the park games (`ParkRun.Hurt`), Shh! Sleepover (`Caught`) and the backyard games with hearts
  (Hoop Shot, Penalty Kick, Bounce Up through the page's `ctx.hearts`; Hopscotch's own count). The yard games are
  JavaScript compiled to C# (`Creatures/Js/Gen`); `webgame/build.mjs` needs the prototype zip, which isn't in the repo,
  so the same change is in the sources (`webgame/patches.mjs` hearts(), `webgame/app/yg-hop.js`: `window.__ygGod`, which
  `YardJs.Open` sets) and made by hand in `Gen/S_yard_games_js.cs` and `Gen/S_yg_hop_js.cs`.
- **Production safety.** Everything that changes the account (coins, gems, level, streak, road, reset) goes through
  the testWallet Cloud Function, which checks the `tester` custom claim in the caller's Firebase ID token on the server
  and refuses everyone else ("Not a tester account"). The claim is set only with the project's admin key
  (`tools/admin/tester.mjs <email>`), and the token is signed by Google, so the app can't give it to itself. The
  switches are on the phone only and count only for a tester (`DevTools.Tester`: the claim, or the Editor), so someone
  who finds the page (the version tapped 7 times) sees "Not a tester account" and nothing happens. A modified app
  could still turn the switches on for itself; that only changes its own play, never the server's numbers.
- **Deploy**: `firebase deploy --only functions:testWallet` (the level fix and reset are server-side). Galaxy A15:
  not measured (no phone in this session): `tools/unity/perf/lab.sh`, Settings → Developer mode.

## Banner ads under the end-of-level cards and on the Club Games page (2026-12-16, branch `claude/eloquent-davinci-h9b8cp`)

- The unit: `ca-app-pub-7039199253281427/5705124257` (`App/Ads.cs` `RealBannerUnit`; development builds use Google's
  test banner `.../6300978111`). The plugin's `BannerAds.java`: a 320 x 50 dp `AdView` at the bottom, in the middle,
  over the game (`addContentView`); `hide()` removes and destroys it, so it holds no WebView while it's not shown.
- Shown only while a screen asks for it every frame (`AdHook.AskBanner`; `Ads.BannerKeeper` takes it away 0.25 s after
  the last ask, and when the app goes to the background); never with Remove Ads (`AdHook.BannerAllowed`).
- Where: the result and fail cards of every level game (`GameCards.ResultCard` / `FailCard`: Squish Stack, Sort, Hop,
  Squishdoku) and Blitz's win / fail (`BlitzCards`): `Card.Banner` lays the card out above `AdHook.BannerRoom` (50 + 10
  dp) and scales it about its middle when it doesn't fit (the result card: ~0.94 on the A15's 384 dp); the buttons' taps
  follow the scale. The Club Games page: its cards' Foot keeps the room (`ClubGamesView`).
- Also (later the same day): the park and yard games' results card (`YardGameArt.Result`: kept above the ad's room),
  Dance Machine's and Air Hockey's results (in the middle), Drop the Beat's result (`AskBanner(-1)`: the ad at the
  bottom's left, as its card stands on the right; `BannerAds.show(side)` moves a shown ad).
- Not: the Yard Games page and the Game Park (their cards reach the bottom; the user agreed to one banner a screen and
  to put the effort into rewarded videos instead), gameplay, the Crib, the menus.
- The Shop's Rare chest for a video is now a real rewarded ad (`ShopScreen` sets `ShopView.ShowAd` / `AdReady`; it was
  never set, so WATCH only said "no video"). Every rewarded spot: the ×2 on the results, Blitz's revive, the hints,
  Squish Time's ×2 / ×3 / ×4 boosts, the Daily Spin's second spin, the Shop's Rare chest.
- Offline: `club-page-test` shot `5-banner` (the ad as a grey box; checks the page asks for it), `sort-test cards` with
  a card named `<card>-banner`. **Not run on a phone yet**: check the ad shows and goes, taps on the card's buttons,
  and lab.sh's memory and frame time while a banner loads and shows (OPTIMIZATION.md: an ad is a WebView).

## The first-run tutorial, steps 0-8, and Squish Time's tap / hold coins (2026-12-15/16, branch `claude/eloquent-feynman-tmjvjm`)

The plan, agreed with the user: `TUTORIAL_PLAN.md` (its "Built so far" lists the files). Built: steps 0 (Mittens says
hi; the menu shows 0 coins and 0 gems till the welcome gift, a treasure chest, bursts open in a white flash: then 200
and 600; new accounts start with 0 coins, the gift paying the first 200) and 1 (PLAY → the park's cards → Squish
Time, 2D only → earn 100 coins → back) and 2 (home from the park → the Shop on the Snack Shack's page, its chests and
rarities → a Snack Shack Common for 300 coins, its drop forced by the `squad` function: a Snack Shack common the player
hasn't got, 1 of 5, never upgraded, once: `tutPaid.chest` → the card and its copies' bar → COLLECT → home, Characters
lit) and 3 (2026-12-16: "This is your *level*", +200 XP written with `tutPaid.xp2` → LEVEL UP 1 → 2 over the menu,
its cards the level's 300 coins and **Cribfluf** (new card `room-cribfluf`), COLLECT claims them on the server as ever
→ the games collage, twelve games (`Resources/Tutorial/xp-games.png.bytes`, `tools/unity/tutorial/xp-collage.py`): XP
and coins → the gems: the menu's gems pill, then the Shop's Gems page (`gems-shop.png.bytes`, `tools/unity/tutorial/
gems-shop.py`) → CRIBFLUF lit) and 4 (2026-12-16: into Cribfluf → its rooms → the map and back to the living room →
"Fix up the living room": the wall LIV-001, floor LIV-005, ceiling LIV-009 bought and put up through the drawer,
the Catalog, its tab, BUY, Buy and Put it up, only what's lit tapping (`HouseScreen.TutorialRect` and its other tutorial
hooks; the house's input skips `Tutorial.Blocks`) → +300 XP (`tutPaid.xp3`) → LEVEL UP 2 → 3 over the house, held: its
cards the **Kitchen**, no prize, level 3's chest left on the Level Road →
`tut` = "5"; coins 300 → 155). **The living room's catalog levels moved**: its wall, floor and ceiling at 2, every
other living item at 3 at the least (`catalog.json`, `export-house.mjs` `tutorialLevel`). And 5 (2026-12-16: the map →
the kitchen, no fridge → the Mini Fridge KIT-015 bought in the Catalog (155 → 30 coins) → NEW GAME UNLOCKED! Feed the
Squad, LATER → Place it → Mittens in the kitchen (he comes along on the map's trip), tapped → his needs card, Food alone
(brought down to 40: a need opens full, `HouseScreen.TutorialLow`) → the food picture (`Resources/Tutorial/food-catalog.png.bytes`,
`tools/unity/tutorial/food-catalog.py`) → FEED SQUAD → a carrot (disliked: -5) → a free fish (loved: +22) → "Show me
more" (`tut` = "6") or **Skip**: +XP to level 5 (`tutPaid.skip`), LEVEL UP 3 → 5, the tub and bed free, NEW GAME
UNLOCKED! Bubble Scrub and Shh! Sleepover, the goodbye, `tut` = "done"). And 6 (2026-12-16: "Show me more" → +400 XP
(`tutPaid.xp4`) → LEVEL UP 3 → 4 over the house, its 400 coins collected (30 → 430) and the **Bathroom** → the map → the
bathroom, no tub → the Clawfoot Tub BTH-015 bought in the Catalog's Furniture (430 → 305) → NEW GAME UNLOCKED! Bubble
Scrub, LATER → Place it → Mittens (along on the trip) "got muddy", his Bath at 30, tapped → his needs card, Food and
Bath → BATHROOM GAMES → Bubble Scrub's card → BATH TIME → "the line under the tub says which tool" → the bath (the
player's own) → "All clean!" → back in the bathroom, `tut` = "7"). And 7 (2026-12-16: +500 XP (`tutPaid.xp5`) → LEVEL
UP 4 → 5 (30 gems, tier 1, the **Bedroom**) → the map → the bedroom, no bed → the Foam Mattress BED-015 in Furniture
(305 → 180) → NEW GAME UNLOCKED! Shh! Sleepover, LATER → Place it → Mittens "is yawning", his Sleep at 25, tapped → his
needs card, all three bars → BEDROOM GAMES → the card → LET'S GO → REGULAR → EASY → "hold for a pillow fight, let go
when you see feet" → PLAY → the night (the player's own; no star: AGAIN) → "What a night!" → back in the bedroom,
`tut` = "8"). And 8 (2026-12-16: the house's back orb → the menu → its Daily Challenges orb → the sheet, its parts lit
one line at a time (the games' column, the Crib's, a challenge's 100 coins, the chest's 500) → X → the goodbye,
`tut` = "done"). The whole tutorial is built. **New rooms no longer come with the fridge,
tub and bed** (`HouseSave.Bought`); Feed the Squad opens with any fridge, Bubble Scrub with any tub, Shh! Sleepover with
any bed, each first one showing NEW GAME UNLOCKED! (new `feed-lock` / `bath-lock` posters). **The needs are gated**: a
need is locked (full, off the needs card, no reminder planned or sent) until its game opens (`HouseNeeds.Gate`,
`NeedsPlan`); existing houses that own a fridge / tub / bed are unchanged. The kitchen's, bathroom's and bedroom's
catalog levels: KIT-015 3, BTH-015 4, BED-015 5, the rest one more at the least. LEVEL UP shows no house mini games
(they open with their item). Feed the Squad's Food meter now looks like the needs card's (`Ui/NeedArt`).
**The rooms' levels moved**: Cribfluf 2 (the menu's CRIBFLUF says "Cribfluf opens at level 2" below it), kitchen 3
(was 2), bathroom 4, bedroom 5 (was 6), in `house-cat.json`, `levelpass.json`'s rows, `HeadingNight.ROOMS` and
`export-house.mjs` (`ROOM_LEVELS`); a room once open stays open (`HouseSave.IsOpen` no longer checks the level). New accounts get `tut = "0"` (`UserData.CreateUserProfile`, the OAuth
profile in `functions/index.js`); existing accounts have none and never see it. **Squish Time coins** for everyone:
+1 a tap, +2 a hold (~0.5 s, once a press), taps counted at most 3 a second (`SquishRules.TapPay`); the jab
punishment is off during the tutorial. **Deploy the Cloud Functions** (`functions/index.js`: 0 coins at sign-up;
`functions/squad.js`: the tutorial's chest) for the server side to match. Left: the mini games' video
popup, and **no Galaxy A15 numbers yet** (measure with
`tools/unity/perf/lab.sh` and `tut=0` / `tut=2` / `tut=3` / `tut=4` / `tut=5` / `tut=6` / `tut=7` / `tut=8`; step 2 in the lab is offline: its chest can't be bought there).

## Daily Challenges: redesigned, 100 coins a challenge and 500 for all, the popup, the claim (2026-12-15, branch `claude/eloquent-davinci-h9b8cp`)

The user (2026-12-15): a new look for the daily challenges, 100 coins for every challenge and 500 once they're all done (first 500 each; changed the same day), a popup with an animation when
one is done (on the last one: "go to Daily Challenges to claim"), and a claim that adds the coins to the total with an
animation.
- **Rewards**: every challenge pays `CHALLENGE_COINS` = 100 (`Progression.cs`, `SquishRules.cs`, and `src/progression.js`
  for the RN app; its test expects 100). The chest, opened once all six are done and claimed, pays `CHEST_COINS` = 500
  (was 250) + 100 XP + the streak's reward.
- **The sheet** (`Screens/Daily/DailySheetView.cs`, rewritten, same API): a wood board with gold studs and a cream
  striped paper; a header with a medal, "Daily Challenges", the "New in" timer, the coin counter and the close button;
  two columns (In Squish Squad / In the Crib), each row a medal badge per challenge kind, its title, a candy bar, x / y,
  "+25 XP" and on the right a "100" coin chip, a glowing CLAIM, or a green CLAIMED stamp; the chest strip at the foot
  (the chest, 6 pips, OPEN / OPENED / n/6).
- **The claim**: CLAIM (or OPEN) bursts gold rays, "+100" rises off the row (the chest's "+500"), 10 coins burst out and arc one after another
  into the counter, which rolls up in round steps (5 for 100, 25 for 500) and bumps at each landing (`coin` dings,
  `coinShower`, haptics), the row flashes gold and the CLAIMED stamp thumps down. The counter never jumps when the
  write comes back (the claimed coins are counted as landed, `ShownCoins`); a write that never comes back is undone
  after 6 s.
- **The popup** (`Screens/Daily/ChallengePopupView.cs`, played by `App/DailyPopup` over every screen): a banner drops in
  at the top with a star medal, rays, confetti, "Challenge Complete!", the challenge, 6 pips and "+100"; on the last one
  "All Challenges Done!" with a trophy, "Go to Daily Challenges to claim your coins!" and CLAIM! on every screen (the
  user: "show the claim button on every screen"): Squish Time and the house leave their own way (`DailyPopup.Claim`;
  the house's games over it go with it), any other screen is left by the menu (`DailyPopup.Fallback` →
  `MenuScreen.ClaimFromAnywhere`: its `OnExit`, found by name, and the screen removed if it's still there; a Blitz run
  then its hub; given up after 6 s); then the menu opens the sheet (`DailyNotice.ClaimAsked`,
  `MenuScreen.OpenDailyIfAsked`). Played the achievements' way (the user: "play
  it no matter which screen we are ... do it like achievements"): its own world (x = 76000) and camera (depth 61, over
  every screen's, games' own cameras too), on only while it shows. Its taps: `ScreenHost.Read` gives the screens none
  on it (`OverlayHit` / `OverlayTap`), the menu, Squish Time and the house ask `DailyPopup.Hit` and pass them on
  (`Tap`); over games that read their own touches the banner sees its taps itself (`DailyPopup.LateUpdate`; the game
  under it may see that touch too). It waits for the start-up screens, LEVEL UP, NEW GAME UNLOCKED! and an achievement, and
  achievements wait for it (`AchievementUnlockHost.Holding`). (A centred achievements-style moment was tried the same
  day and dropped: the user kept the banner.)
- **The coin**: the sheet, its flying coins and the popup draw the game's coin, the cat coin of the menu's coin counter
  (`Menu/hud/pill-coins`, as the Shop and `PurseFly`), not the old star coin. The all-done banner's chip shows the
  chest's 500.
- The menu has no Daily Challenges button: the sheet opens from the streak intro (once a day) and as above. OPEN CRIB
  now opens the house.
- Checked offline (`screens-test render`: scr-daily, scr-daily-claim, scr-daily-chest, scr-popup, scr-popup-all; the
  Unity scripts compiled against UnityEngine 2021.3, only the known PerfLog / Handheld errors). `render` and the shots
  now list a view's pieces every 16 ms frame, as the app does (the sheet brings its pieces in over its first 4 frames).
- `OPTIMIZATION.md`, offline (`screens-test bench <preview> <from> <to>`, this PC, not the A15): open, old 0.55 ms and
  340 KB a frame of `Pieces()` → 0.004 ms and 2.4 KB; opening, old 11 pieces drawn in one frame (a whole-screen SVG dim)
  → at most 8 in a frame over 4 frames (the dim a solid); a claim at most 2 pieces drawn in a frame (the coins, burst,
  stamp and "+100" drawn ahead, unseen, one a frame); the popup at most 3. Left: the row list is one piece drawn again
  when a row changes (3 times in a claim, ~6 ms of layout and markup here).
- [ ] **Measure on the A15** (`tools/unity/perf/lab.sh`): the sheet open and a claim; the popup in Squish Time.
- [ ] **See it in the Editor / on the phone**: the popup over Squish Time, the house and a game with its own camera; CLAIM!
  from a park game, a Blitz run and a house game; the
  sheet opening after the day's last; the claim's sounds.
- **Every challenge counts now** (the user, same day: "hook up the crib and bonus video challenges"). One place takes
  the events, `App/DailyProgress.Note(ev, n)`: today's bump as `bumpDaily`, written with `cribCare` (a Crib event) and
  the XP (squishes), built on the profile feed's copy so bumps close together add up.
  - Squish Time: `squish`, `earn` (as before, now through it).
  - The house (`HouseActions.CARE` → `OnCare`, raised when a friend starts the act, from the wheel, a piece, a seat or
    the beach): bath (bath, sauna, shower, wash, splashing in the bathroom), feed (feed, snack, cook, dine, treat),
    sleep (nap), dance (dance, perform), tv (watching from a seat; a Movie Room film: each seated friend once a film,
    `MovieShow.Seen`), play (play, dig, bounce, slide, swing, ride, splash, build, surf, swim, fish, shell). Friends
    wandering on their own never count. Also the house's games: the feeding game (each meal eaten), the bath game
    (each friend washed, once a visit), Shh! Sleepover (one a friend rested), a yard game started (`YardScreen.Started`),
    the Dance Club's games (a round: each friend who played it, Beat Battle → dance, the others → play).
  - The bonus video: any rewarded video watched to the end (`Ui/AdHook.Earned`, raised by `App/Ads`): a revive, a hint,
    the spin. Not with Remove Ads (no video plays). The RN app counted only the ×N coin video, which Unity hasn't got.
  - Each act counts every time, the same friend too: the day's goals are random (up to 3 or so) and can be more than the
    squad has, so distinct friends aren't kept (as the RN app's bump).
- **The popup plays over every screen** (above). Offline (`screens-test bench scr-popup`): ~0.014 ms and ~5 KB a frame
  while it shows, at most 3 pictures drawn in a frame; nothing at all when it isn't; its pictures freed after.
- Checked offline: `house-test care` (each wheel room gives its event once, the living room's TV, two dances in a row =
  one, a minute of wandering = nothing; on the lv12 and decorated fixtures), `house-test needs`, the rules against
  `src/progression.js` (`squish-test rules`: 400 dates' challenges, 3000 bumps of all 9 events, 0 differ), the Unity
  scripts compiled (only the known errors). Not checked: a theater film (no fixture has one synced).
- [ ] **See it in the Editor / on the phone**: a Crib act or a video finishing a challenge, the popup over the house and
  a game.

## The user's HUD and polish list of 2026-12-15 (on `develop`)

- **Yard and park HUDs**: a coin pill whose coin bumps, 3 hearts in the top middle, counters with icons (Penalty Kick
  goals, Hopscotch / Bounce Up hops, Who's Squished right, Squish Elevator helped, Seesaw Snooze snoozes; `IParkCounter`).
  Hug It Out shows coins. Bounce Dunk's ball shrinks while held. Ping-Pong and Slide & Splash were restyled.
- **Sleepover**: wooden hearts plaque (Squishdoku's, drawn inline in `SleepArt.Hearts`), no clock and no "time" ending.
  The sleep-test JS parity no longer matches on that ending. **Bubble Scrub**: no "BATH n OF m" tag, no ear pick.
- **Club**: Beat's floor starts after the DJ booth (`BeatStage.DfSq`, re-baked `Resources/Club/Beat/room*.jpg`). Hockey:
  back orb top left, a goal LED run then strobe (`HockeyFx.LedAt`), the rail drawn over the rival's goal (`_bridge`), no
  LEDs over ours. Machine: lanes span the TV, bigger button arrows with a gap, the stage 14 dp up, back arrow, the score
  counts to 999,999 then the screen cracks and glitches and the arrows stop (`MachineGame.Maxed`).
- **Puzzle hints** (`Games/Shared/HintKit.cs`): in Hop, Stack, Sort and Squishdoku, the first hint of a level is a
  rewarded ad (free with Remove Ads), the rest 5 gems each (`squad` callable move `hintGems`: **deploy functions**). A hint
  no longer costs a star. The button: the gold ad button with the rocking TV, then the cyan gems button.
- **Squish Hop**: no LEVEL / tier / room banner; the goal is a wooden plaque at the top middle (CLEAR n > FRIENDS >
  FINISH), no stars meter, the board laid out under it. **Squish Stack**: the goal on the wooden plaque, bigger.
  **Squish Sort**: the hearts pill padded down like Squishdoku's.
  Later the same day (the user): Hop's goal plaque and Stack's MOVES | PAR counter moved from the top middle to the
  top right (`HopHud.GoalX(screenW, n)`, `StackGame.Hud`).
  Hug It Out and Squeeze Through's counters count their own (hugs given, gates squeezed through: `IParkCounter`)
  with their icons (`hug`, `gate` in YardGameArt's counter icons), no longer the coins.
  12-15: Hoop Shot counts baskets made with the `hoop` icon (yg-hoop.js: `noScore`, `ctx.timer(made, 'hoop')`), no
  coins pill. Seesaw Snooze: no level bar on its hearts pill, and no balance meter (the ball in a tube) at all. Squish Time's coins (pill, flying coins) are the
  game's cat coin, `Yard/game/coin` (`SquishPlayArt.Coin`), not the old star coin.
  Squish 2D, later (the user): the squish follows the hand - a held finger sliding over the body switches to that
  spot's hold move and the dent moves with it, no spinning (rive-rig `I.follow`, `NativeRig.Follow`; recompiled into
  Gen with `scripts.bytes`' rive-rig.js entry, native-host.js; check: rig-test `follow <dir> mittens` prints
  hold_head -> hold_nose -> hold_belly -> hold_sideL). The creature as tall as the screen allows: per creature from its
  rest frame's top / bottom in the rig box (`SquishFit.cs`, generated by `tools/unity/squish-test/fit.py`), from 8 under
  the top to just above the ad row (`SquishLayout.CreatureFit`); Mittens ~240 -> ~300 dp tall on a 384 dp screen.
  Then the ads' strip on the screen's bottom edge, open there (no bottom border: drawn past its box), the buttons 8
  above the edge (`SquishPlayArt.StripBottom`): 12 dp more for the creature (the user: "more room for the character").
  Hoop Climb starts as Bounce Dunk (the user): your creature dribbles on the lawn while the target already sweeps at the
  first hoop; the tap stops it, the creature takes the ball to its chest, up over its head and throws it there (Dunk's
  wind-up timing); a miss lands back on the lawn (yg-climb.js `phase`, `g0`; yard-test `climbshots <dir>`).
  Club: the back orbs in their games' own look (the user) - Dance Machine's a little BEAT STEP marquee (purple panel,
  gold bulbs, a gold chevron in pink neon: `MachineArt.Orb`, its pause orb too), Air Hockey's a little scoreboard (dark
  face, gold frame, dim lights, the chevron in amber: `HockeyArt.BackOrb`). Air Hockey's scoreboard and name sign on the
  back orb's line (stage y 48): the board at (85, 24), the sign's LEDs and words at y 29 (`HockeyFx.MQy`), and the sign's
  panel, baked into the five rooms (`Resources/Club/Hockey/bg-*.png`), moved 42 px down in the pictures (its old place
  filled from the rows above and below it).
  Dance Machine's crowd: three more each side (the user), a back row between and behind the front three - Biscuit,
  Ribbit, Duchess left, Truffle, Quill, Mango right (the sketch's rigs.js has only some creatures): added to the sketch
  (prototypes/dance-machine/demo.html CROWD, a little darker) and cut with `cut-art.mjs --crowd-new` (new members only,
  the six kept byte for byte; 144 stills); `MachineArt.Crowd` `Back`, drawn first, `BackK` the size, `BackLift` 38 higher.
  Its screen's receptors stay one size when lit (were 1.5 times: "not evenly sized", the user); the mat's four arrow
  panels are LED boards, always on (`MachineArt.MatLed`: dark glass, the arrow as a grid of lit dots, a glow; stepped on:
  washed in the lane colour, dots white), drawn over the baked panels; the flat pad-0..3 pictures are no longer loaded.
- **Penalty Kick redone (2026-12-15, the user: "his animations are very very bad"):** `webgame/app/yg-soccer.js` is the
  game's own copy now (the zip's v4 + its hearts patches, which left `webgame/patches.mjs`). A real penalty's pace (run-up
  440 ms, the ball in the goal 0.42-0.5 s after the kick: about 1 s from letting go, was 1.6 s); the keeper on his toes,
  then a load and a spring timed to meet the ball, laid out sideways with both arms over his head (no stretched paw),
  landing on his side; your creature runs (strides, arms pumping), plants, kicks, then turns round to you: a goal, jumps
  left and right with its hands up; no goal, `sob` (the whining cry). A remodelled ball (pentagons, seams, shading),
  drawn at 3/4 size (`BALLK`); a goal just says "Goal!" (no points on show) and no coins pill (`noScore`: the hearts
  and the goals pill only; the coins are still paid on the result card); no rocks on the pitch (`YG.yard` passes `bits` to
  the lawn now, Penalty Kick sends false).
- **Hopscotch redone (2026-12-15, the user):** `webgame/app/yg-hop.js` is the game's own copy now (the zip's v2 + its
  sidewalk and hearts / laps patches, which left `webgame/patches.mjs`). The camera pulled back (`YG.cam(2, 2.2, 95, 125)`)
  so the court and HOME sit under the backyard's fence, trees and sky (`YG.yard` hz 150, no stones); the creature 1.25x.
  It bounces to the beat and crouches for the press; Hop (a leg tucked), Split (lands legs apart, `sit`), Leap (a big
  tucked jump, no 360 spin), a stumble on a wrong move; the move in a bubble over its head with a ring closing on the
  beat; the judgements beside the court and no points ('Lap 2!'); no coins pill (`noScore`); a happy jump on HOME and a
  quick run back. Difficulty (the user: 'start easy and then boost up'): lap 1 a hop every 950 ms, 13 % faster a lap
  (min 420); the timing windows 110 / 200 / 280 ms on lap 1, tighter each lap; the stone from square 7 down to 1, so
  lap 1 never starts with a Leap. Endless (the user): laps till the 3 hearts are gone (was 6 laps and Champion!); past
  lap 5 the stone on an early square at random. `yard-test hopshots <dir> [step n miss]` films it played.
  An audience (the user): one more fan each lap, up to 6 (3 a side, all mounted hidden at the start: whole rigs, the A15),
  spread loose on the grass by the court; each walks in, keeps looking at your creature (a 3/4 front while it's before
  them, a 3/4 back once past, never side-on: flat snacks are a stick side-on), cheers a good move (bigger on a lap),
  gulps at a mistake (`surprised`). Game over: your creature turns round and cries, the fans `sob`, then the card. No
  stars on the end card (the user); its title goes by the laps (1 Nice!, 3 Great job!, 6 Amazing!).
  The fans turn their whole body to follow you (yaw smoothed over ~0.6 s; `update`'s dt is in seconds), and face
  the camera while they sob. The popups' lettering (`YardGameArt.Title` and games.js `sqTitle`, FILLS) got stronger
  tops: the gold and orange titles read white on the cream card (the user).
  On one leg (the user): on a single square it stands, bounces and lands on one foot (`footR` 22, a lean over the
  standing leg, arms out); the tucked leg comes down only for the split squares, HOME and the start (`ONE(row)`).
  The hopping leg (the user: 'each new run he changes the legs, if he wants'): a coin flip at the start and at each lap
  picks right or left foot up (`leg`), the lean flipping with it.
  The fans walk in from off the screen's side (the user), at a walking pace (~0.52 s a metre, at least 1.1 s).
  `yard-test soccershots <dir> [skill k a step n]` films a kick (`ONLY=zzz` skips the slow C# raster; then
  scratchpad-style: fix the markup for Chrome and `bath-test/shots.mjs`).
- **No coins pill** (2026-12-15, the user) in Hoop Climb, Bounce Dunk (`noScore` in their `webgame/app` copies) and
  Bounce Up (a `noScore` patch on yg-tramp.js); their own counters (hoops, bounces) stay.
- Not measured on the Galaxy A15 (no device in the cloud session): run `tools/unity/perf/lab.sh`.
- **Squish Time overhaul** (`Games/Squish`): PLAY asks first, "HOW DO YOU WANT TO SQUISH?", 3D or 2D character
  (`SquishPick.cs`, a wooden card over the menu; no switch inside the game, the user's call). 3D: the card on the sky.
  2D: the creature's own rig (`NativeRig` + `CreatureView` + `CreatureTouch`: a tap plays its poke, a long press its
  hold & squish, as V7) in the cozy playroom (`Rooms.Svg("living", …, full)`), coins for time held or rubbed. Both: the
  launch screen's squishies popping in as the cover (`LaunchLoading`, as the yard games; `SquishLoading` no longer
  used), the gear at the top right, the wooden coins plaque with the whole balance (coins pop out at the finger, one
  per coin, up to 8 a tick, and slide to it; it counts up and its coin bumps as each lands), the ×2 / ×3 / ×4 boosts as
  gold buttons with rocking TVs in one row at the bottom (wood strip in 2D, frosted glass in 3D), wired to the
  rewarded ad (`AdHook`) and 60 s of N x the coins (`SquishPlayArt.cs`). Rendered off Unity only (squish-test
  `playshot`; the picker and the 2D screen in a scratch mock with Mittens' still); HudTest's A15 comparison now differs
  by design. Not run in the Editor yet, no A15 numbers; Remove Ads' boost recharge not ported.

## The outdoor games in Squish Stack's look (2026-12-14, on `develop`)

The user asked for the outdoor games' scenery to match Squish Stack's. It was tried on Bounce Dunk until the user liked
it, then done for the rest: Hoop Climb, Cornhole, Hopscotch, Penalty Kick, Bounce Up, Ping-Pong, Hoop Shot and Squeeze
Through. The recipe, the shared pieces (`YG.ST` and `YG.yard`, added to `yard-games.js` by `webgame/patches.mjs`) and
where each game gets them are in **`YARD_SCENERY.md`**. Bounce Dunk's, Hoop Climb's and Hoop Shot's hoops are gold.
Bounce Up's trampoline boosts and Hoop Shot's gold hoop are no longer hand edits to the C#: they are in the JS now.
Checked off Unity: plain dotnet, yard-test `hudshots`, park-games `huds`. **Not run in Unity or on the A15** (no phone
here: no before / after numbers).
- Left: the menu icons and intro posters still show the old scenery and hoops. Slide & Splash's slide wasn't in the
  list. Hoop Shot's court, Ping-Pong's patio and Bounce Up's trampoline aren't outlined.

## Five new Game Park games from GAMES.md (2026-12-12, on `develop`; Unity only)

The user: add `prototypes/park-ideas/GAMES.md`'s five games to the Game Park, with no Blitz / regular modes: a level
counter, and new twists at set levels (as GAMES.md says); the yard games' look; the how-to opens as soon as the card
is tapped (like the backyard games); then better animation than the prototypes'.

- Games: Hug It Out (`hug`), Who's Squished? (`guess`), Seesaw Snooze (`seesaw`), Squish Elevator (`lift`), Squeeze
  Through (`squeeze`), in `Scripts/Games/Park/` (plain C#: `*Game.cs`, the shared `ParkRun` (hearts, level, pace,
  score x level), `ParkCanvas` (pieces, kept markup), `ParkArt` (text, chips, and the motion: `Jelly`, `Hop`, `Step`,
  `Shake`), `ParkGameView` (the yard model's how-to sheet, top bar, HUD of hearts and the level bar, the twist card,
  the results card), `ParkGameScreen` (the host: pictures preloaded and freed on close, best "score|level" in
  PlayerPrefs `parkgames.v1.<id>`)). One run each: 3 hearts; a level every 5-8 successes; each level faster; twists
  per GAMES.md (the card pauses the run 2.6 s). Coins = min(150, 4 x (level - 1) + score / 150), XP = min(45, 3 x level).
- **The ×2 on the results** (the user, 2026-12-14; park games and backyard games): a "×2" button in the coin's gold, with a TV and
  play mark in the buttons' row, between the two, all three one size (the user didn't want it green, purple or by the coins; `YardGameArt.Result`,
  `YardUi.Result.Ad` / `Paid`); watching a rewarded ad (`Ui/AdHook`) pays the round's coins once more and the coins
  line shows them doubled. Its TV rocks slowly side to side (±9°, 2.6 s; a piece of its own, only turned), and its
  white border is a countdown (`YardGameArt.AdMs`, 6 s, drawn again ~15 times a second as a small piece); when it runs
  out or the coins are doubled, the button fades and shrinks away while the other two grow back and the card narrows
  (0.5 s, the card drawn again in 14 steps, as the stars' pop-in). The row's buttons stay one size before and after; the park's PARK says PARK GAMES (as YARD GAMES). Park tool: `RESVID=1|2 ... shots` records it. The backyard games' card has no stars any more (as the park games'). Free with Remove Ads (as the
  other rewarded ads), dimmed while its ad loads. Park: `ParkGameView.Doubled` -> `ParkGameScreen.Earn`. The backyard
  games now **pay their coins** (they were "+N coins (preview)", never paid): `YardScreen.Coins` on the results ->
  `HouseScreen.Earn`, the card showing "+N" (the page's rates: max(1, round(score x coinK)) per game). Checked off
  Unity: the park tool's `shots` (`<game>-result-x2`, the ×2 paying exactly the run's coins, all five) and yard-test
  `shots` (`ONLY=result`: `-result`, `-result-x2`). Not run in Unity or with a real ad yet; the A15 `lab.sh` is still to do.
- **The ×2 on the puzzle games' results too** (the user, 2026-12-14: Squishdoku, Squish Sort, Squish Stack, Squish Hop; first
  Blitz only, then "add it also in the regular mode"): `Ui/Cards/AdRowItem.cs` (AdOffer, AdRowItem, IDoubles), in the shared
  result card (`GameCards.ResultCard`: MENU · REPLAY · ×2 · NEXT ▶, the four one size, narrower than the trio's 105 to fit the
  440 card) and Blitz's GAME OVER (`SdBlitzCards.Over`: QUIT · ×2 · PLAY AGAIN, 195 each). As the park's: the coin's gold
  (`CardArt.BTN["coin"]`), the TV left of ×2 rocking (±9°, 2.6 s), the border a 6 s countdown (from 0.4 s after the row is
  in), then it fades and shrinks away, the others close up and the card narrows (0.5 s, laid out again in 14 steps: `IShrinks`, `Card` / `BroadCard`; the user: "the game over popup doesn't change its width"); free with Remove Ads, dimmed while the ad loads. Paid
  by `AdOffer.Pay` (set in `MenuScreen.SeedGameProfiles`: signed in `GameSaves.AddCoins`, by increments, and the games' and
  the menu's profile copies; offline `OfflineWallet.Paid`); the coins line shows them doubled. Stress Squish has no results
  card (its coins are paid as you squish). Checked off Unity: sort-test `adcards <dir>` (`ADVID=1`: GAME OVER's last seconds as frames; the two cards through the countdown
  and doubled, the ×2 paying exactly the card's coins, once). Not run in Unity or with a real ad yet; the A15 `lab.sh` too.
- **Squeeze Through's runner** (the user, 2026-12-14: it didn't go through the doors; the animations; "their hands are static"): a live rig on the rig's `park_run` move (nothing of its own: the arms are free, `extOn`, where `idle` holds the paws by the shoulders), its own running gait (`HouseWalk.Step`, run mode) with its paws pumping in the step's rhythm, each shape's pose (tall: paws up, wide eyes; flat: paws out, squint; tiny: curled, eyes shut) and a colour puff on each change, a bonk's shock / frown / tears; it steps into the hole and stays behind that wall until it has passed. **The walls stand on its ground** (the user, 2026-12-14: "i dont want them to have something below them ... there is currently a gap between the character and the ground"): each wall ends at the runner's ground line and its hole is cut right through its foot (`make-art.py walls`; the rim is open along the ground), and the runner is drawn `FootDrop` (8) lower, its feet level with the walls' feet. **Its difficulty** (the user, 2026-12-14, "not sure about its difficulty"): its own even pace (`Pace`): speed 340 -> 780 px/s and the gap between walls 2.4 -> 1.2 s over levels 1-11 (the shared curve had it at ~705 px/s by level 5, then nothing new); new twists: level 7 curtains (the hole hidden behind a curtain with a "?" until ~1.2 s away, then it rolls up) and level 9 late switches (fake-outs switch at 0.9 s, not 1.15 s); then (the user: "that's not enough, i want to have more difficulties added") level 11 rushers (1.6x as fast, speed lines), 13 double switches (a fake-out switching twice, the last one counts), 15 wall trains (three close together), 17 sneaky walls (stops short ~0.65 s, shivering, "Wait for it...", then dashes in at 1.5x), and the speed on from 780 to 900 by level 19. A wall never closes up on the one in front (held back behind it). Checked in the park tool (`VLEVEL=7|11|17 ... video`). **A move lasts HoldS (1 s)** (the user: "there is a small time that he stays in this position and then returns to normal size"): then it springs back (not while in a hole), the same move again holds it longer, a bar in the shape's colour under it empties; the test player moves as a wall comes within 0.75 s. **The last bonk** (the user: smashes into the wall, flat, then dizzy with a halo): the world stops, SPLAT!, smeared flat on the wall up where it hit, face and body pressed into it (seen from behind, the user: "with the face and body to the wall, not toward us"), stuck there, not sliding (the user: "he is dripping down"), arms and legs flung out like a starfish so they show round it (the user: "his arms and legs streched abit out"; Mittens also gets its hands pulled out, its paws are short), a smear on the wall behind (0.95 s), peels off with a hop back, landing on the grass well in front of the wall (215 px back, on its shadow, a thump, a squash and a puff of dust; the user: "he does not land on the ground after he stops being stuck in the wall") and turns round, then sits swaying, eyes open with the pupils rolling round (the user: "their eyes need to be open"), a gold halo and four stars going round over its head; the results card waits for it (`IParkEnding.EndMs`, 2.9 s). Checked: `VRUNNER=mittens VPAUSE=5-60 ... video squeeze 24`.
- Park: `park.json` has the five (open) and their cards (`Park/cards/<id>`, made by `tools/unity/park-games/make-cards.py`).
  `MenuScreen.PlayGame` opens them with `OpenParkGame` (offline wallet or CribCoins; XP as the house's).
- Art: `Resources/Park/games/` (shadow cut-outs, eyes-closed bodies for Seesaw, Squeeze's walls and lawn, the lift's
  background), made by `tools/unity/park-games/make-art.py`.
- Animation: squash and stretch everywhere by transform only (no markup made a frame): jelly wobbles on every bump,
  landing, pick-up and hug; hops with a crouch first; footfalls; the press falls with weight and the squishy springs
  back on the reveal; shakes on a wrong pick; riders jiggle when the car stops; a knock-back on a bonk.
- Hug It Out's squishies are the Crib's **live creatures** (2026-12-13, the user: walk like the Crib's, happy faces
  in a hug, arms raised toward whoever they hug): `RigSlot` pieces (`ParkCanvas.Rig` / `RigFeet`), walking on the
  Crib's gaits (`ParkRoster.Walk` = `House/HouseWalk` from `House/walk.json`, loaded by `ParkGameScreen`) and turned
  the way they go (never past 64 degrees side-on, so the face shows); worried / teary / startled / happy faces and the
  arms by ext channels (sent only when the rounded numbers change); a hug plays the new rig move `park_hug`
  (`webgame/design-rig/rive-rig.js`: a slow breath, arms free to reach, regenerated into `Creatures/Js/Gen` by
  `tools/unity/rig/jsc.mjs`), facing you, the arm on the partner's side reaching out to it (armR ~100); crying plays `sob`. 4 in the room at
  levels 1-2, one more every 2 levels, up to 20 from level 33 (the user, 2026-12-13). Hug It Out's own rules since
  then: the score IS the hugs (the top counter reads "N hugs"; `IParkCounted`: coins = 2 x hugs, no cap; the best is
  kept apart in `parkgames.v1.hug.count`), 40 levels (`ParkRun.MaxLevel`: the bar stays full there and the run goes
  on), the pace eased evenly over the 40 (`HugGame.Pace`); twists: rain 3, **picky friends 5** (40% of new worries
  want one friend only: its face in a bubble by the cloud, a heart over that friend; anyone else is turned away,
  "Only X!"; a glowing passer-by only soothes it if it's that friend), panic 8; wandering picks the roomiest of 6
  spots across the whole floor, so they spread out. **Perf to check on the A15:** up to 20 rigs stepping (Bubble Scrub shows 8), and HouseWalk.Step
  makes a small dictionary per walking creature a frame (as in the Crib). The tool draws the rigs too (`RigSupport.cs`;
  `RIGS=0` leaves them out; `rigprobe <dir> <key>` draws one creature's poses).
- Who's Squished?'s squished one is its **live creature** too (2026-12-13): startled (wide eyes, paws up) as the
  glass falls, eyes screwed shut and paws pinned and wriggling under it (easing as the glass lifts), the spin twist
  is the rig's own 3D turn (`spin` channel), the shadow twist its tint (`RigSlot.Tint` 0: pitch black for the whole round, the reveal too; the curtains never open before the reveal, a 16-wide gap, the squishy squashed behind them too: the user, 2026-12-13), the rig's `happy` move
  when you get it, glum and teary when you don't. It stands on the cushion by its own body box (`ParkRigBoxes`, made
  by the tool's `rigboxes` mode: remake it when a creature's art changes). The next round's creature is mounted ahead,
  hidden, in a second slot (`sqA` / `sqB`), so 2 rigs at a time. It is never seen in its own shape first: hidden
  while the glass comes down, it shows up already squashed in a puff as the glass lands (the user, 2026-12-13). The answer faces are still the Squishdoku heads. Harder (the user, 2026-12-13: "it still doesn't look hard"): level 7
  flatter (flat 0.12, shadow 0.3, sideways 0.16) with the glass waiting 40% of the time before it lifts; level 8 two
  twists at once (`COMBOS`: shadow+spin, curtains+sideways, shadow+curtains, spin+sideways, shadow+sideways; half the
  rounds); level 9 the faces swap places twice while you choose (60% of rounds; keys go by place); level 10 six faces.
  Shown to the user as pictures (`twists <dir>`, `HARD=1`); the user agreed all four, 2026-12-13.
  Coins, no points (the user, 2026-12-13): the counter counts coins, 2 per right guess, 4 when the round has the
  curtains (combos with curtains too); the run pays what the counter shows, no 150 cap; the best is kept apart
  (`parkgames.v1.guess.count`). Streaks and SUPER QUICK are praise only now.
- Seesaw Snooze (the user, 2026-12-13): **coins, no points**: a finished nap pays the sleeper's weight (1-3), the
  counter is the coins and the run pays just that (best kept apart, `parkgames.v1.seesaw.count`); the level-plank
  point a second is gone. The sleepers are the Crib's **live creatures** (`RigSlot`, sized by `ParkRigBoxes` to the
  old picture heights) on the new rig move `park_sleep` (`rive-rig.js`: eyes shut, head dropped, a slow breath, arms
  free; regenerated into `Creatures/Js/Gen`): frowning and twitching in their sleep when their side is about to tip,
  half-waking with paws flung up when hopped over, a yawn and stretch on waking, the `happy` move leaving, wide-eyed
  then `sob` sliding off. Up to about 12 rigs at once (10 places on the plank, plus ones falling / leaving). The
  `Sleepy` pictures aren't used any more.
  Nightcaps fit each head and sit straight on it (the user, 2026-12-13: some were too small, some tilted):
  `ParkRigHeads` (the top of the head, a hat width from the ears / eyes, the head's tip, all with park_sleep played;
  made by the tool's `righeads` mode: remake it along with `rigboxes`); the cap pops off as a sleeper leaves. `caps <dir>`
  draws all 24 sleepers in rows to look at them. Harder levels (the user, 2026-12-13, picked 3 of the 5 ideas shown as videos, a level each;
  `ssidea <dir> light|grumpy|long` records each): 6 light sleepers (yellow cap, 22%: hopped twice they wake crying
  and run off, a heart), 7 grumpy ones (red cap, 18%: a neighbour next to them on their side for 3 s, a storm cloud
  growing, and they stomp off, a heart), 8 naps half as long again. Sleepwalkers and gusts of wind were left out.
  How hard a sleeper pushes is its weight times its spot from the middle (the user found it more complicated than
  they thought, 2026-12-13, but keeps it as it is for now; no spot marks or extra how-to line). The how-to sheet's demo sleepers were never added to the plank
  (fixed).
- Squish Elevator's squishies are the Crib's **live creatures** (2026-12-13): walking in and off on the Crib's gaits
  (`ParkRoster.Walk`), turned the way they go; waiting a little turned to the lift, crosser as patience runs down
  (frown, a tapping foot, teary near the end; in a hurry, fidgety); paws up hopping in; "whee" paws up while the lift
  moves, startled as it stops; beaming hopping out; `sob` then stomping off in tears. Sized by `ParkRigBoxes` to the
  old heights (54 / 66 / 80). **At most 16 squishies at once now** (`MaxPax`, the rigs' cost; it was up to 8 a floor).
  Garbage a frame 9.4 KB (was 8.3). Coins, no points (the user, 2026-12-13): a delivery pays 2, +1 quick (Speedy!),
  +1 while the combo is 3+; the counter is the coins and the run pays just that (best kept apart, `.count`).
  Harder levels (the user kept two of five ideas, 2026-12-13; changed-my-mind, VIPs and rush hour were dropped;
  `liftidea <dir> pair|closed` records each): 6 best friends (15%: a pair holding hands, a heart between them, same
  floor and patience, they board together or not at all, "Room for 2!", one heart if they go), 7 a floor closed for
  cleaning (every 12-18 s for 6 s: tape and a sign on its lift door, its plaque greyed, "Closed!" if sent there, and
  a cleaning scene on the floor: a mop sweeping with a wet shine and soap bubbles, a bucket of suds, a wet-floor sign,
  sparkles; fades in and out). Checked offline: level 6 / 85 coins, all good, 9.6 KB garbage a frame; the A15
  `lab.sh` run is still to do.
  Fixed (the user, 2026-12-13): a squishy hopping in started its hop from far off to the left (it was put on its
  place in the car before being moved into the car's units). The whole game is drawn 10% closer in (the user:
  rooms too long, lift and squishies too small): `IParkZoomed.View` (ParkGameView draws and touches through it),
  about (126, 715) so the plaques and the ground floor stay in; the top floor's name tag now sits under the title bar.
- **Not run in Unity or on the A15 yet.** Checked offline only: `tools/unity/park-games` (`dotnet run -c Release --
  shots <dir>`: a bot plays each game to its results card, all reach level 6-35; `alloc`: garbage a frame with the
  game playing, the yard frame alone 4.7 KB: hug 6.1, guess 13.5 (new name pills while names are new), seesaw 7.1, lift
  8.3, squeeze 7.6; `strip <dir> <game> <from> <n> <every>`: frames in a row, to look at motion). **Next:** build
  the APK, play each, and run `lab.sh` in each game (OPTIMIZATION.md section 2) for the before / after numbers.

## The user's fix list of 2026-12-12: in the code (branch `claude/dazzling-dirac-nas0zl`, on `develop`)

The user's list (intro, main screen, Game Park, Squishdoku, Sort, Stack, Hop, Characters, Shop, the crib, the
backyard), one commit per area, first made on `main`; then `develop` (65dda66d, what the user tests) merged in and
every fix redone on develop's code (its map bar, staged drawing, poster park cards, the Catalog's Food tab, no Fun
need, Bubble Scrub, Hoop Climb). Also fixed there: `AchievementUnlockHost` called `Music.Achievement()`, which
doesn't exist (`AppSounds.Achievement()`). **Not run in Unity or on the A15 yet**: checked by the offline compile against Unity
2021.3's reference assemblies, offline pictures and the games' offline tests. **Every changed screen still needs its
A15 lab.sh before / after** (OPTIMIZATION.md section 2): the menu and intro, the park, Characters, the Shop's Daily /
Chests, MY HOUSE (heading home, the Catalog and its page turn), Squishdoku, Sort, Stack and Hop levels and Blitz.
Shared: `Games/Shared/StarGate.cs` (a room opens with 2 stars for each level before it; `LevelMap.SetGates`, the
map's padlock, develop's MapHeader star pill reading have/need while a gate is ahead, `OnGated`); HOW TO PLAY is
develop's picture pages (`HowToStep`, `Ui/Cards/HowToCard`; each game's `*HowTo.cs`), built again when `GameDef.HowToKey`
changes (a twist met).

### Backyard: Hoop Shot's marker (yg-hoop.js v7)
- The moving white ring and its ticks are Hoop Climb's target now (`webgame/app/yg-hoop.js`, compiled to
  `Creatures/Js/Gen/S_yg_hoop_js.cs` by `tools/unity/rig/jsc.mjs`: the other 116 generated files came out byte for
  byte the same): red and white rings standing on the rim's line, as wide as the rim (Hoop Climb's 1.3 balls is small
  from here), behind the rim's front and the ball, sliding across the hoop as before; its red rings turn GREEN while a
  throw now goes in (v6's cue, kept). A tap stops it where it is (red with Hoop Climb's pop; not gold: the user, "change the orange color to red"); the ball comes down on it
  and it slides on once the ball is in or has hit something (at most 1.6 s); the next ball comes then (a little slower
  shooting than v6's 640 ms). Drawn once and moved by transform / visibility (v6 made its markup every frame).
  `yard-test tgtime` (desktop, ms a frame, hoop still / moving, sliding): before 0.77-0.95, after 0.73-0.86, the same.
  `yard-test shots <dir> hoop` adds hoop-green, hoop-stopped and hoop-after. Building needs the old zips (`git show
  9498f61b^:"Squish Squad Prototype Nov13.zip"`, `yard-mini-games.zip`) at the repo's root, then `node
  webgame/build.mjs --out webgame/test/out/unity-webgame`.

### Shop
- The Chests tab lists the season group (Spooky Squish) only while `config/roster` has it out, as the app's `allChests`
  does (before, Unity listed it always: a switched-off Spooky showed its name over no chests). If it still shows on the
  phone, the live `config/roster` has it on (`groups.spooky`), and the RN app shows it too.
- The group pages are headed by the group's name alone (no HOT TODAY / SEASON tag, no "x / y collected" chip: the
  Rainbow line below has the count). The daily deal's "-50%" stands still on the card's top-right corner, not on the
  bobbing chest. `shop-test`'s Chests / Daily shots now differ from the app on purpose.
- Open: the Shop takes the roster switches when it opens, not while it's open. Measure the Daily / Chests tabs (lab.sh).

### Squish Sort
- 100 levels in 10 kitchens of 10 (kitchen 1 the old one, 2-10 vector kitchens in `Games/Sort/SortKitchens.cs`:
  Cottage, Farmhouse, Diner, Modern, Sunny, Pastry, Chef's, Grand, Palace; on the map through `LevelMap.RoomSvg` and
  behind each level, kept on the device by BakedCache, ~10 MB each). Levels 51-100 go round the fridges again with
  bigger shelves and more twists (`Levels.LAP_TWO`); no server cap (firestore.rules checks nothing of Sort's); a save
  that won level 50 moves on to 51. The old RN app still stops at 50.
- Each kitchen opens behind a star gate (StarGate), held on the map (a toast), on NEXT (a NEXT KITCHEN card) and on a
  level opened from elsewhere (the one before it opens).
- The hearts and the clock in a glass pill at the top middle; the shelves start under it (the tallest fridges' spots
  ~24 dp; on the phone, check the pill over the fridge's top panel and screens narrower than 856 dp).
- HOW TO PLAY (`SortHowTo`'s picture pages): the basics and three squishies jumping, then only the twists met.
  Each twist (moving food 3, impostors 6, sneaky swap 8, mixed up 10) gets a NEW TWIST! card the first time
  (`sort.twists.<twist>`). The map's "+1 SHELF · N SHELVES" signs and the level's +1 SHELF chip are gone.
- Blitz: the clock top middle, no "1 MISTAKE = GAME OVER" chip, a rules card as it opens (not on PLAY AGAIN). A lost
  level offers Blitz's save first (an ad once, gems at the rising price; 1 heart back or +30 s).
- To do: lab.sh on the A15 (a kitchen's first draw behind a level, the map's kitchen strips aren't cached); new web
  captures for `sort-test`; the sort differential test matches the JS on 32,831 cases (its 50-only checks limited).

### House needs, room moves, Renovate's back
- Food, sleep and clean rise only from their games (Feed Squad, Shh! Sleepover, Bubble Scrub: `RaiseNeed`). The
  house's pieces and the beach still play their moves but raise nothing (`HouseCreatures.HouseRaise`,
  `NeedsByGamesOnly`; develop has no Fun need). The Catalog's "Restores energy / hunger" / "Gets them clean" lines are
  blanked in HouseData (catalog.json's long descriptions still say it). `house-test needs` checks it.
- Room moves (`HouseRoomActs.cs`): a free creature in the kitchen, bathroom or bedroom sometimes (40 % of its wanders)
  plays its rig's eat_<favourite food>, shower / brush / bath_*, or liein / sleep / idle_yawn instead of wandering;
  only moves its rig has (`NativeRig.MoveList`, kept per kind); a walk stops it; no need changes.
- Renovate: no back button; Android back closes a Catalog opened from it, else Renovate (as Done), never the house.
- Open: check the room moves on pets and snacks on the phone; MY HOUSE's lab.sh row.

### Intro, menu, park
- Intro: Mittens plays `idle_look` (a whole-body look left and right). The last 3 rooms light one at a time with their
  chimes (Tr+0 / +280 / +560 ms, 450 ms fades: lit6 cut-outs over lit3, `MenuView.Intro.cs` RestCut, measured on the
  current 2630 x 1174 exports: re-measure if export-intro.mjs changes the canvas). The logo and its music start as the
  dawn chimes end (`LogoAt = DawnAt + 1840`, 2.06 s earlier), the intro music's fade-in 1.5 s at power 1.5. Skip
  (and Android back) are off until `MenuState.IntroSeen` (set when TAP TO START shows).
- Menu: the seam tree group drawn past the park's right edge is cut off (`EnsurePark`): no tree pops in on PLAY. The
  HUD's gear (redrawn in the trophy's style, its hole centred) and the new daily-challenges button (opens
  DailySheetScreen) are drawn in code (`HudArt.Orb` / `OrbIcons`); the trophy and the pills moved one button left.
- Park: the carousel opens on the first card after PLAY; Squish Time is "Stress Squish" (park.json) with a poster
  card like the others (re-running export-park.mjs brings the old card back). `unity/Reference/menu-a15.png` and
  `park-a15.png` need refreshing.
- Not measured on the A15: the menu, the first PLAY (the park's cached picture is redrawn once), the intro's lights.

### Squish Stack
- No RESTART (HINT only; Blitz has neither). Levels are played in the map's forest picture (the tile for the level's
  stretch of road, reused from the map through `GameScreenHost.Decoded` when it's decoded, else decoded by the level
  and freed on exit; Blitz uses tile 0), a light veil over it. The cushions are tree stumps (`StackArt.Stump`, drawn
  once and kept between puzzles; same sizes, taps and landing bump).
- "Level n" with its tier chip sits by the back orb; the counter is a wooden MOVES | PAR plaque (Blitz: CLEARED | BEST,
  "Blitz Mode" + a PUZZLE n chip, no tier, no mistake line). Opening Blitz shows a rules card; START begins the countdown.
- HOW TO PLAY (`StackHowTo`'s picture pages): three of the game's squishies jump for joy on the stars page.
- Open: A15 numbers (Blitz's ~7 MB tile decode as it opens); `tools/unity/stack-test` needs updating (it already failed
  to build before: Games.Shared stubs; now also Counter.Tier, the restart button, its reference pictures).

### Characters
- CHOOSE keeps the page open: the live creature cheers (happy / love / cheer: the rig has no "happy" group, these are
  the page's happy greetings), IN USE moves at once, and the menu rebuilds with the new creature when the page closes
  (`MenuScreen.SetPlayer` waits while a page is open). Offline, the menu uses the device's saved choice.
- MOVES at the top right; its list is a vertical wooden panel down the right side, sticky group labels, keyed chips
  (`CharactersMoves`); CHOOSE / "Find it in chests" hides while it's open.
- The name plate is under the platform, the rarity under it at 0.7 scale in its colour; the group tag is gone. The
  spotlight is drawn 30 pu higher (`Lift`); the row's group labels sit 6 pu higher and IN USE 2 pu lower, so the badge
  no longer covers its group's label (it did in the web's own layout too).
- The platform's gold side is drawn as a disc's true side (the web's ellipse crossed the rim: a doubled edge).
- The loader's deck: 5 card backs, one fewer per card dealt (5, 4, 3, 2, 1); the cards landing over the deck are dealt last.

### MY HOUSE (crib)
- Heading home: the lights are drawn in the order they come on (SceneOrder+4, z-stepped), under the stars (+5) and the
  moon (+6); before, they shared one order and z, so an earlier light's picture could be drawn over a later one (a
  hard light / dark box hiding it). Each light waits for the earlier ones whose glow crosses its box's edge
  (`HeadingNight.Light.Wait / WaitTo / Under`); the flight waits for the door light (at most 300 ms).
- Catalog: 4 cards a spread (`HouseShop.PerSpread`; develop's Food tab too: 5 spreads of 4), 178 x 274 dp, bigger
  tabs (28 dp, 13.5 type) and paging (`HouseShopLook`, `HouseShopView`; `house-test foodcat` updated);
  next / prev turns the page (a 620 ms leaf of already-drawn pieces; two banks of cards, the next spread drawn ahead a
  card a frame: ~3.7 MB more textures). A card's BUY only opens the detail popup: the popup's Buy spends the coins.
  `tools/unity/house-test`'s Chrome "card" action and its 12-card `rc` traces no longer match the web page.
- Renovate: the stock ceiling light is highlighted like the pieces in every room (0.34 when picked).
- The house map's weather chip shows only with `SettingsScreen.Dev` (the Editor, debug builds).
- Not measured on the A15: the Catalog's opening and a page turn, MY HOUSE's opening, the heading.

### Squishdoku
- HUD: a wood plaque with 3 hearts (a mistake empties one), the level's stars and the plush timer bar (`SdArt.Bar`,
  also Sort's and Hop's). Tap places, hold (420 ms) marks ✕ (a bounce, a pop, a sound; no tap after it), a tap on a
  ✕ clears it; no PLACE / MARK buttons.
- Art: the buddy is one live rig (start / streak happy, wrong surprised, hurry look, solve happy, time-up cry), held
  while a card is open; the board's creatures are the current stills (`SdStillCache`: mipmapped, decoded one a frame,
  freed on destroy) moved by transform.
- Stars open rooms: StarGate rooms (a gate every 20 levels); NEXT, StartLevel and the map are held, with a NEXT ROOM
  card; the map bar's ★ pill reads have/need while a gate is ahead. The star rules are unchanged (`Levels.StarsFor`).
- Rescue: a SAVE card before the fail card (an ad once a level, gems at Blitz's rising price, NO THANKS): 1 heart back
  or +30 s; the loss is recorded only on NO THANKS, exit or Back.
- HOW TO PLAY (`SdHowTo`, 3 picture pages): the rules; tap to place / hold to mark ✕, 3 hearts, the save (AD /
  GEMS); PERFECT 3 ★ (no ✕, no mistakes), 3 or 2 ★ by the ticks with ✕ used, 1 ★ after a mistake, stars open rooms.
  Blitz shows its rules card at every run start; no "1 mistake = game over" line.
- To check on the phone: lab.sh on a level and Blitz (the buddy's rig, the stills' decode), the buddy's move names,
  the hold's feel, the save card with real ads and server gems, the gates on a real save.

### Squish Hop
- A regular level has no hearts or clock (it's lost by getting stuck): nothing to move there. RESTART is gone (HINT
  only); stuck, after 1.4 s an OOPS! card offers the save (an ad once a level, gems at Blitz's price through
  squad.blitzSave, NO THANKS → STUCK!): a save takes back hops to the last spot every cushion could still be cleared
  from, and counts as a takeback for the stars (★★★ with no RETRY or save, ★★ up to 3, ★ more; a HINT costs one).
- Rooms gated by StarGate.ByRooms (levels 15 / 31 / 47 / 63 / 81 need 28 / 60 / 92 / 124 / 160 ★): NEXT held by a
  NEXT ROOM card, padlocks on the map, the pill reads have/need.
- HOW TO PLAY (`HopHowTo`'s picture pages): the basics, the star rule, three creatures jumping, and only
  the twists met. Each twist (friends 8, arrows 15, bubbles 31, piles 47, ordered 55, beats 81) gets a one-time
  "NEW IN THE ..." card (`hop.intro.<twist>`) in place of the old news banner.
- Blitz: a rules card as it opens (not on PLAY AGAIN); the clock at the top middle, restyled as a Dance Room floor strip
  drawn once and moved by transform / opacity (cheaper than SdArt.Bar's rebuild each step); no "1 mistake", EASY or
  RESTART. The HUD and cards use the `still:` art.
- To do: lab.sh on the A15 (Hop was 43–48 fps); the ad and server save on the phone; `levelflow` / `blitzflow` in
  tools/unity/hop-test (all ok here). Minor: with the map's gate card open, Android back goes to the hub.

## No Fun need; the play games make the squad hungrier and sleepier (2026-12-11, branch `claude/no-fun`)

The user: "the fun meter will be too much for now, please remove it from all the repository, nothing will be related to
fun", and "make so that the game playing reduce even more the eat and sleep meter of the characters". The squishies have
three needs, as the crib always showed them: food `h`, clean `c`, sleep `e` (`HouseNeeds.Keys` = `Shown`). Gone: the
hidden fourth need `f` (its decay in the house and while away, the house actions and the beach / toy moves that raised it,
the "Bored..." line, its save slot: an old save's fourth value is left behind and not written back), the Dance Club
games' Fun (Drop the Beat's meters on WHO'S DANCING and its result rows, Dance Machine's and Air Hockey's "+N FUN"), the
"Restores fun" lines in the Catalog (`catalog.json` / `shop.json`; `tools/unity/house/needs-text.mjs` keeps them out when
the exporters run again), the reminder for `f` (`functions/reminders.test.js`), the prototype's bars, "Bore them" and
the pictures of them (`prototypes/dance-club/shots`: the old design's fun screens deleted, the current flow shot again).
Drop the Beat's picker now shows bigger portraits and names only and picks the last squad (else the first six).

**A round costs food and sleep** (`HouseNeeds.PlayH = 10`, `PlayE = 8`, `HouseScreen.Tired`): each squishy who played a
finished round loses 10 food and 8 sleep (clamped at 0; the house saves). Who played: a yard game, the player's squishy
(`YardScreen.Played`, from the save's `plays` going up: one per round, at most 3 at once; `yard-test plays` checks all nine
games count one play a round and none more on closing); Drop the Beat, the dancers (up to six, the crowd not); Dance
Machine, the dancer and an owned rival; Air Hockey, an owned rival. The feeding, bath and Sleepover games still raise
their need as before.

**Shh! Sleepover's pillow-fight bar is the party bar** (the user: "rename the sleepover bar"): `SleepGame.Party`,
`SleepArt.PartyBar`, the full bar's pop "WHAT A PARTY!" (was "ALL THE FUN!"); the prototype the same
(`prototypes/sleepover`, engine.js `party`), its HUD's label "PARTY" now inside the bar (the old "FUN" left of it ran
into a long night's name: "She Forgot Something"); `sleep-test parity` still the same line for line;
`bedroom-test shots` adds `9b-full` (the pop). The prototype's first mock-up pictures (`1-fight.png` ...) still say FUN.

Left as they are: speech lines like "So fun!", the generated copies of the old web house page
(`Creatures/Js/Gen`, from a page not in the repo), the Catalog's unused stat labels ("Fun & Mood"). Checks:
`house-test needs|notify|games|chrome`, `screens-test achcheck` (Happy Squad: all 3 needs over 90), `club-beat-test
shots|rules`, `club-machine-test shots`, `club-hockey-test shots`, `feed-test check`, `yard-test plays`, every test
project builds. **A15: not measured** (no phone here). The change is a few needs writes at a round's end, no new frame
work; to confirm: `bash tools/unity/perf/lab.sh nofun-beat menu:216,82 houseroom=dance clubopen=1 clubplay=beat` against
the table in the Dance Club section below, and a yard round's result frame.

## Achievements: redone, 138 of them, each its own badge, and the "achievement unlocked!" moment (2026-12-11, branch `claude/achievements`, merged into develop)

The user: "the achievements are out of date ... each achievement unique in its design, as many as possible, and an
animation for achievement unlocked". The old list (72) counted things the Unity app can't do (the Crib's counters,
Rainbow / Golden finishes, growth, the creator, ads, the boost, the daily chest and streak, levels 75 / 100) and showed
creatures as badges. Now (`unity/Assets/Scripts/Screens/Achievements`):
- `AchievementList`: **138**, every one earnable in the Unity app today, in 13 groups: Squish Time 12, My Squad 20
  (the 8 sets included), Treasure 15, Star Player 7, Squish Hop 6, Squish Sort 6, Squish Stack 6, Squishdoku 8,
  Shh! Sleepover 7 (a first star, a star on Hard, all 9 stars, 50 PERFECT hides, Blitz to night 5 and through all 10),
  Feeding Time 5, Bubble Scrub 5 (baths given, 5 in one bath, 10 different squishies), Yard Games 11 (each of the nine
  games: its 3-star score, or a good run's coins for Bounce Dunk and Hoop Climb, which have no stars; play all, unlock
  all), MY HOUSE 30. They read the profile (stats, ownership, chests, pulls, coins, the wheel, the level, the Level
  Pass, the puzzle games' records) and the device (`Achieve`, below). A house game the games config hides
  (`HouseGames.Hidden`, given to `AchievementList.Hidden`) takes its achievements off the list (and the yard's "all"
  ones count the games left).
- `BadgeArt` (+ `.Things`, `.Pictures`, `Pen`): every badge drawn in code, its own picture (138 compositions), its
  group's frame (jelly scallop, hexagon, reeded coin, star burst, shield for the mini-games, a little house), the step's
  metal (bronze, silver, gold, diamond, rainbow; gold for one of a kind), the number on a ribbon; locked: dimmed under the
  wood's tint, a padlock. Drawn once per badge and state, kept. The screen (`AchievementsView`) shows them and a chip
  with the current badge's group ("SQUISH TIME · 9 / 12").
- `Achieve`: the counters no save keeps (PlayerPrefs `ach.counts.v1`): the house (`HouseCreatures.Did`: baths, naps,
  cooking, dancing, TV, Robo-Vac, kicks, shells, fish, surfing, watering, the speakers, games, a whole movie, Catalog
  buys by room and tier, RENOVATE, the rooms visited; what an existing save already holds is counted once when the
  house opens, `HouseScreen.AchFromSave`), the feeding game (`FeedView.Ate`, the meter full), Shh! Sleepover
  (`SleepFlowView.Finished`: PERFECT hides; its record `sleepover.v1`: stars by difficulty, Blitz's furthest night),
  Bubble Scrub (`BathFlowView.Bathed`: the most in one bath; its record `bubblescrub.v1`: baths, who had one) and the
  yard games (`yardgames.v1`).
- `AchievementUnlockView` + `AchievementUnlockHost` (made by `Boot`, told the player by `AppFlow`): when an achievement turns done
  that the player hasn't been shown (`AchievementWatch`, per account: `ach.seen.v2.<uid>`; an account's first look is
  its starting point, silent), the moment plays over any screen: the screen dims (one colour), the badge pops out with a
  turn and a white flash of its shape, rays and a halo behind it, confetti and twinkles, "ACHIEVEMENT UNLOCKED!", the
  title on a plaque with its group's chip; 3.3 s (2.5 s when more wait; past three at once, the rarest three and "+N
  MORE!"), with the achievement sound (`Music.Achievement`, never called before). Its own world (x = 72000: LEVEL UP's
  is 40000, NEW GAME UNLOCKED!'s 46000, the Dance Club's games 52000-64000) and camera (depth 60), on only while it plays; every picture drawn ahead over a
  few frames, then only moved and faded. It takes no touches. It waits while LEVEL UP or NEW GAME UNLOCKED! is up
  (`LevelUpScreen.Up`, `UnlockScreen.Up`): theirs first, then the badge.
- Offline: `tools/unity/screens-test` `badges <dir>` (contact sheets, done and locked), `unlock <dir> <key>
  [backdrop]` (the moment's frames over a screen), `render <dir> scr-achievements-demo 2000`, `achcheck` (the counting
  and the watcher, the records, hidden games; 21 checks). (Screens/Unlock is left out of screens-test: it reads the
  Yard Games page; `unlock-test` draws it.)

**Left for the user: the Unity Editor and the A15** (no phone or Unity here):
- earn one (squish 25 times on a new account, or feed a squishy, or give a Bubble Scrub bath): the moment plays over
  the menu / the kitchen / the bathroom, the sound with it; a second one waits its turn; the trophy's screen shows it done
- a buy that opens a game (the Basketball Hoop, the first bed): NEW GAME UNLOCKED! comes first, any achievement the
  buy earns after it's closed
- an existing player: no flood on the first start (silent starting point); MY HOUSE's first open after the update may
  bring the house ones already earned (at most three shown, "+N MORE!")
- OPTIMIZATION.md's numbers, before / after (not measured here): `bash tools/unity/perf/lab.sh ach-before menu` on the
  old build and `bash tools/unity/perf/lab.sh ach-after menu` on this one (the menu at rest: the host costs nothing
  while idle), then the achievements screen (`menu:` + the trophy's tap) and the moment itself (squish to 25 on a fresh
  account). The list is ~1 ms on a desktop, looked at no more than once a second and only after a change.

## The Dance Club's three games, each opened by buying its machine (2026-12-11, branch `dance-club-games`, merged into develop)

From the user's `dance-club-games.zip` (`prototypes/dance-club`, `dance-machine`, `air-hockey`, `DANCE_CLUB_GAMES.md`):
**Drop the Beat** opens with any DJ decks (the "Turntables / Mixers" slot; the user's choice), **Dance Machine** with
CLB-051 (the dance-mat arcade), **Air Hockey** with CLB-071 (the hockey table). `House/HouseClub.cs` maps them; buying
one plays NEW GAME UNLOCKED! (its poster card's window), LATER flies into the club's
**CLUB GAMES** button (gold once one is open, grey + padlock before, NEW pulse), which opens the Club Games page
(`Games/Club/ClubGamesView`). Since 2026-12-11 its cards are Game Park poster cards like every room's games
(`Games/Shared/PosterCard`, `Resources/Posters/club-<game>(-lock).png.bytes` made by `tools/unity/game-posters` on branch
`minigame-posters`): three across, scaled to fit, the whole card the button, locked = greyed + padlock, a tap says what
to buy. Merging with `minigame-posters`: `Screens/Unlock/UnlockPosters.cs` conflicts; keep both sides (its poster-card
Sleepover / Yard and this branch's Club). The A15 table below is from before the poster cards. Games: `Games/Club/Beat|Machine|Hockey`
(world x 56000 / 60000 / 64000, the page 52000). The speakers' groove and the TVs are hushed while a game is up
(`HouseMovieView.Hush`). Drop the Beat leaves out the squishies the sketch leaves out (rigs with NaN ellipses, Dunkie's
photos jagged). Off-Unity checks: `tools/unity/club-*-test`, `house-test dancecat`. PerfLab: `clubopen=1`,
`clubplay=beat|machine|hockey`, `unlock=beat|machine|hockey` (with `houseroom=dance`).

| A15 release APK (FPS counter on) | fps / p95 | GPU work | PSS (GL) |
|---|---|---|---|
| Dance Club room, before | 60 / 16.7 | 1.9 ms | 1.05 GB (268 MB) |
| Dance Club room, after | 60 / 16.7 | 2.1 ms | 1.05 GB (266 MB) |
| Club Games page | 60 / 16.7 | 1.7 ms | 1.12 GB (312 MB) |
| Drop the Beat: WHO'S DANCING / booth / song playing | 59-60 / 16.7-16.8 | 2.4 / 1.2 / 4.9 ms | 1.36-1.43 GB (410-440 MB) |
| Dance Machine: title / song with taps | 60 / 16.7-16.8 | 3.4 / 2.5 ms | 1.09-1.11 GB (283 MB) |
| Air Hockey: menu / match | 59-60 (match start: one 56 fps window, p95 33) | 8.0 / 7.5 ms | 1.24-1.26 GB (390-407 MB) |
| NEW GAME UNLOCKED! (each game) | 59-60 (one 33 ms frame at the start) | 2.1 ms | 1.05-1.07 GB |

**Left:** Drop the Beat's memory: its own render targets ~80 MB (atlas 12, six photo sheets 8.9 each, card, booth)
and Mono's reserve 560-620 MB (the room 446); 4 cells compiling at a time instead of 12 changed nothing measurable.
The house's layers (48 MB) and the menu's park (24 MB) stay under every game. Air Hockey is the heaviest on the GPU
(7.5-8 ms). Not seen on device: PLAY NOW from the reveal, a whole Air Hockey match to its end, Dance Machine's battle.

**Dance Machine, the owner's second round (2026-12-11, same branch, pushed).** One wide BEAT STEP cabinet drawn in code
(`MachineArt.Cabinet`, its screen 288 x 134 stage px against the old 78 x 82), one mat in front for SOLO, two side by side
for 1 VS 1 (`mat.png`, cut from the old `cab.png`; `cab`, `bulbs-*`, `barrier` deleted). The arrows also come down four
lanes onto the round buttons (`FallPieces`), 3 dp more between each corner's two buttons. The crowd stands on the dancers'
floor line at the dancers' size, minus whoever dances. First card: SOLO PLAY / 1 VS 1 only. SOLO: a spinning wheel of the
squad (`MachineFlowView.Pick.cs`) + EASY / MEDIUM / HARD (on-beat only and slower / the sketch's chart / off-beats filled and
faster), the HUD the score only. 1 VS 1: the squad's wheel and the ladder's (`MachineRivals`: Air Hockey's five, each hitting
more often and closer: 70 % / 80 / 88 / 94 / 98.5 %), both dancing the same chart at once (the sketch's turns are gone), the
HUD a tug of war at the top (faces, the bars meeting where the scores say, the scores). Rewards (`MachineRewards`): coins and
XP by chart and stars, or by rung and win / draw / loss; XP goes `HouseScreen.EarnXp` -> `MenuScreen` (pxp and level, as the
park games write them; nothing offline). Off Unity: `club-machine-test rules` (MEDIUM = the sketch, 0 differences) and
`shots` (12 frames: the pages, a HARD song, a 1 VS 1 song, the results; the ladder's scores). PerfLab `machinebot=1`: the
sketch's bot plays the songs. The crowd's pictures were cut again (`cut-art.mjs --crowd`: each member posed away from the
sketch's edges; Pina and Kiwi had been cut off at x 0 / 852, which shows now that they stand in full view). The old CLUB
GAMES poster (`Club/Machine/poster*.png`) is gone: the club page's poster cards use `Posters/club-machine*.png.bytes`.

| A15 release APK, 2026-12-11 (FPS counter on, `machinebot=1`) | fps / p95 | GPU work | PSS (GL) |
|---|---|---|---|
| before (the 07:37 APK, the same day, 2 runs): title | 59-60 / 16.7-16.8 | 3.4-3.5 ms | 1.15-1.36 GB (304-458 MB) |
| after: title | 60 / 16.7 | 4.0 ms | 1.29 GB (459 MB) |
| after: SOLO PLAY page (wheel + difficulties) | 60 / 16.7 | 5.0 ms | 1.19 GB (335 MB) |
| after: SOLO song (Dunkie, MEDIUM; 2 runs) | 60 / 16.7 | 3.7-4.3 ms | 1.21-1.25 GB (327-344 MB) |
| after: 1 VS 1 page (two wheels) | 60 / 16.7 | 6.7 ms | 1.24 GB (396 MB) |
| after: 1 VS 1 song (Dunkie vs Mittens; 3 runs) | **43-60 / up to 33.3** | 5.2-5.9 ms | 1.21-1.31 GB (351-423 MB) |
| the same with `guard=1` (not allowed: OPTIMIZATION.md) | 59-60 / 16.7 | 4.2 ms | 1.19 GB (353 MB) |

PSS moves ~200 MB between fresh starts of the same APK (the old title: 1.15 and 1.36 GB), so compare runs of the same
day. Garbage: ~460 KB a frame before, ~610 after on the title. That's the dancer: the old title always danced Mittens,
the new one dances the player's own character (Dunkie here), and rig garbage depends on the creature (OPTIMIZATION.md).
The view itself allocates nothing in the median frame (`shots`: p99 69 KB). **The 1 VS 1 dips:** 50 ms frames, all of them
rig work (rig step 11-14 ms, shapes 9-16, creature GPU draw 7-15), in bursts. Both dancers dance the same chart, so they
reach combo 10 / 20 / 30 on the same notes and start SPIN / STAR / SHIMMY together. On average two dancers cost rig step
6.7 ms, shapes 6.4, GPU draw 4.7, against 6.1 / 2.3 / 2.1 for one. **Fix built, not yet measured on the phone:**
the rival holds its special back while the player's dancer is in one (or in FEVER's) and dances it on its next note
after that (`MachineGame._rivalSpecialDue`). The APK is `ubk/Builds/Android/SquishSquad.apk` (10:50). The A15 went offline in adb
(another session's Unity build restarted the adb server) before it was installed; it needs a replug. **Next:** install that
APK (or a new build of this branch) and run `lab.sh` on the 1 VS 1 song 3 times (`menu:216,82;1170,706;1170,409`,
`houseroom=dance clubopen=1 clubplay=machine machinebot=1`, STEP=10); if it still dips, the next lever is the two rigs'
shapes and draw (6.4 + 4.7 ms on average), not the guard.

## Every mini-game's card is a Game Park poster card (2026-12-11, branch `minigame-posters`, merged into develop)

The user: "instead of having widgets of text and play i want a simple image that has the name with the same text format
as the ones in the game park and the image of the game". Each room's games page and the Yard Games row now show one
picture per game: the park card's frame (`Park/cards/hop.png`), a moment of the game in its window, and the name in
the park's rainbow stitched lettering. There's no other text and no PLAY; the whole card is the button (shrinks to .92
while held), and a locked game is greyed with a padlock (a tap says what to buy, as before).

- Code: `Games/Shared/PosterCard.cs` (487 x 286 page units, as the park). It's used by Sleep/Feed/Bath FlowViews,
  `Games/Yard/View/YardPageModel.cs` (the row by index; the live creature, the ★ Best / New! chips and the poster
  creature work in YardScreen are gone: Mittens is in the pictures), and `Screens/Unlock/UnlockPosters.cs` (the
  reveal shows the card's window).
- Pictures: `Resources/Posters/{sleepover,feed,bath}` and `Resources/Yard/page/posters/<id>`, with `-lock` twins, as
  `.png.bytes` (decoded off the main thread, freed on close). The old `Yard/page/card|poster`, `Sleep|Feed|Bath/poster`
  are deleted. Made by `tools/unity/game-posters` (README there).
- The Dance Club's three came with `dance-club-games` (same tools, `Resources/Posters/club-*`); merged with this branch,
  `UnlockPosters.cs` keeps both (the club's posters through the same `Card`).
- Checked off Unity: feed-test, bedroom/bath/sleep shots, pages-test `yd`, unlock-test, club-page-test.
- **A15 owed:** release APKs before (70313574) and after are built (this session's scratchpad `apk-before.apk`,
  `apk-after.apk`; after = +7.4 MB). Tour: `tools/unity/perf/tours/posters.txt`. The phone went offline during the
  builds (Unity's build restarts adb), so it needs a replug.

## Chest room speed + the fullscreen landscape keyboard (2026-12-10/11, branch `chest-smash-speed`, not pushed)

**Chest smash** (973de222): the room is drawn in pieces drawn once and then only moved, turned, scaled or faded
(ChestEngine `Split`): the chest layer split into still segments and one per swinging part, every particle its own small
picture, the burst / charge / vignette / light pillar as overlays. Upgrade effects drop "lighter" (`_flatFx`), which cost
200-400 ms of GPU a frame. Canvas2D reuses path text and writes without allocating (RenderLayer 13 → 7.5 ms on desktop).

| A15 release APK | before (9dc5eae8 / 074685fa) | after (`apk-chest-kb6`) |
|---|---|---|
| punching | 4-9 fps | Common 42-55, Epic 35-47 |
| reveal and after | 2-6 fps | 60 fps |
| garbage | 15-45 MB a frame, heap 560-790 MB | ~1 MB a frame, heap 370-490 MB flat |
| 4-5 chests in a row | app killed (lmkd) after the 4th | 5, no kill |

Left: a hitch on each hit (Common ~50 ms, Epic 80-200 ms: the layer re-raster + RenderLayer's C#); the burst's additive
glare is a bit weaker for ~0.2 s; the upgrade path after the "lighter" fix is not re-measured on the phone (none rolled);
the gem jar can't be opened on the phone without a real gem purchase (desktop only: 92 → 56 KB a frame). Desktop check:
`tools/unity/shop-test -- jarframes - 40` with `CHEST_DIR`, `CHEST_WHOLE=1` (old drawing), `CHEST_SIZE`, `CHEST_TIMING=1`.

**Keyboard** (1395a606): on Android, App/TextEntry opens `Plugins/Android/KeyboardInput.androidlib` (FullscreenKeyboard):
a single-line EditText with IME_ACTION_DONE and no NO_EXTRACT_UI / NO_FULLSCREEN, so the IME shows its fullscreen
extract editor in landscape. While it is up, AuthView and ScreenViewHost (`Covered`, Settings) draw nothing; Done / Enter /
hide-keyboard / Back put the text in the field. Back is caught with an OnBackInvokedCallback at PRIORITY_OVERLAY (the
manifest's `enableOnBackInvokedCallback=true` means views never see a Back key). A15: login email 0x21, password 0x81,
Settings name and feedback all imeOptions 0x6 (Done); Settings 60 fps with the editor open and after, no slow frame.

## The owner's seven issues of 2026-12-08, done overnight: on the A15 (develop a339c47a, pushed 2026-12-09)

The owner's list (away; decisions left to Claude): the Sleepover picker and choreography, the kitchen's games page, Slide &
Splash's freezes and flashes, the kitchen catalog's Food, the needs notifications, the bathroom game, the Shop's two deal
tabs as one. All merged into local `develop`; release APKs (`scratchpad/apk-night4.apk`, `apk-night5.apk`) through
`tools/unity/perf/tour.sh` on the A15 (`RF8Y80NPS1B`), tour files in the session scratchpad (`tours/`).

| # | What | A15 before | A15 after |
|---|------|-----------|-----------|
| 1 | Shh! Sleepover: owned squishies only in the picker; fight, reactions, Mama ported from the prototype | night's card one 750 ms frame; night 50-60 fps, 108 missed / 28 s, worst 150 ms | card 333-350 ms; night 47-60 fps (mostly 56-60), 108 missed / 29 s, worst 83 ms |
| 2 | Kitchen: PLAY → KITCHEN GAMES page → Who's hungry? picker; meter arrows gone | games page 150 ms, picker 133 ms | games page 133 ms, picker 33 ms; feeding 60 fps, 0 missed |
| 3 | Slide & Splash: flashes, holes, the sled vanishing, the landing | elements vanished 346 / 300 frames; app killed at the landing (lmkd, 1.94 GB) every run; the kiddie pool never drawn (tubes: no paint; back: 1-2 s blank) | vanished 25-29 / 300 frames; lives through the landing, peak 1.72 GB; the pool and its tubes from the first frame after the flash; ride 33-58 fps (worst 400 ms), landing 24-39 fps (was 13-36) |
| 4 | Kitchen catalog: a Food tab, foods unlocked by their fridge, coins, counts in the game | - | catalog 67 ms, Food tab / BUY / page 2 17 ms each, 60 fps |
| 5 | The squad's needs as the phone's own notifications | - | "Dunkie is hungry! 🍎" shown 10 s after leaving (PerfLab `needsoon=10`); real ones armed for 09:00 and 11:00 |
| 6 | Bubble Scrub, the bathroom's game | - | BATHROOM GAMES 150 ms, picker 200-300 ms, tub 55-57 fps, scrubbing 47-59 fps (p95 33) |
| 7 | Shop: Deals + Special offers one tab | Deals 42 fps, scrolling 43-60, 206 missed | Deals 83 ms to open, scrolling 59-60 fps, 3 missed |

- **Slide & Splash's pool (a339c47a)**: its gradients sit in a `<defs>` inside the back layer, which the front layer's tubes
  use too; each layer saw only its own nested defs, so the three tubes were drawn with no paint (on the phone since the
  pool scene was ported). YardSprites now shares every layer's nested defs. And elements made in the same frame stay one
  still group up to 64 ids (was every 8th): the pool scene was ~40 tiled pictures, ~130 tiles at 3 a frame (1-2 s blank
  on the A15, ~130 MB of tiles); now 16 pictures, 60 tiles (sim: blank frames 46 → 21, inside the white flash). The ride
  is unchanged (the sim's vanished elements identical). PerfLab `borngroup=0`: as before. Sim:
  `YARD_FIND=<text> YARD_FINDAT=<landing frames> YARD_DUMP=<dir> ... -- sprites 85 4000 1` lists and dumps the pictures
  that hold a text.
- **Notifications on this phone**: the app asks for Android's permission once ever (after a daily chest, or on leaving MY
  HOUSE); on the A15 it had been refused (`POST_NOTIFICATIONS: granted=false`: Android dropped the first test's
  notification, "Suppressing notification ... by user request"), so it was granted with `adb shell pm grant` for the test.
  A player who said no never sees them and is never asked again: open (a Settings switch, or asking again later).
  `functions/reminders.js` (the server leaving `local` needs to the phone) still has to be deployed.
- **Still open**: Slide's ride still has 400-930 ms freezes and ~500 missed frames a ride (unchanged tonight), the mono
  heap is 640-750 MB at the landing; Bubble Scrub's openings (150-300 ms) and scrubbing (47-59 fps); the Sleepover's
  single 33-83 ms frames; the Kitchen Games page still 133 ms to open.

## The Kitchen catalog's Food section (2026-12-08, branch `kitchen-food-catalog`, not merged)

The owner: "in the catalog of the kitchen we need to add a section of food, the food items will be there to purchase and
each food item will be unlocked after we purchased the specific fridge for it ... and of course they cost money".
- **A Food tab** in the Kitchen's catalog, after Electronics (Walls, Floor, Ceiling, Furniture, Electronics, Food, All),
  only in the kitchen and hidden with Feed Squad (config/hiddenGames kitchen feed), as the yard's Games tab. The 20 foods
  of `HouseFood` tier by tier over two pages (tiers 1-3, then 4-5); paging runs into it from Electronics and on to All.
  Not in All, Renovate, storage or the room: a food is no catalog row (card ids `food:<key>`).
- **A food's card**: the furniture card's frame, badge, fonts and price row; the badge says "Pack of 5", the food's own
  picture (Resources/Feed/foods), its name, "You have N" (green; 0 in red), the price (50 / 100 / 175 / 275 / 400 by
  tier) and BUY. **Locked** (its fridge or a bigger one not owned): the food washed out with a padlock, a grey badge,
  "Needs the French-Door Fridge (Lv 17)" in two lines and a grey LOCKED button; its tap toasts "Buy the French-Door
  Fridge (Lv 17) to unlock this".
- **BUY** buys a pack at once (no detail opens): the coins the way BuyR spends them (FreeShop, Spend, "Not enough
  coins"), +5 (`HouseFood.Add`), saved, the coins pill told, toast "+5 Apple"; the card's count is redrawn. Again and
  again: no owned state. The picture opens a simple detail ("Pack of 5", Kitchen · Food, what it's for, which fridge
  opens it and where, "You have N", Buy · price that stays for another pack, or the locked bar).
- **Fixed in `HouseFood`**: a saved stock was dropped on every load (HouseSave builds H of the page's keys only), so the
  packs bought were gone; `Stock` now takes the loaded save's `food`.
- Files: `House/HouseShop.cs` (the tab, the cards, `FoodDet`, `BuyFood`, CardAct / BuyR / Rd / PlaceR for food ids),
  `House/HouseShopLook.cs` (new, plain C#: the cards, the detail's body and the tabs, moved out of
  `View/HouseShopView.cs` unchanged, plus the food card), `View/HouseShopView.cs` (uses it; a food's picture read once a
  session; the cards' model made again when `HouseFood.Version` changes), `House/HouseFood.cs` (the load fix),
  `tools/unity/house-test` `foodcat` (32 checks: tabs, locks, buys, coins, detail, paging, the save, Feed Squad hidden;
  then the spread drawn to PNGs at the A15's scale: `dotnet run -c Release --project tools/unity/house-test -- foodcat
  <dir>`, ~2 min a picture).
- Speed (OPTIMIZATION.md): a card is drawn once and again only when its texts change (count, lock, held); a food's
  picture is ~400 bytes; the locked wash is one shape (no layer); the fridge rows are found once per change (Bump), not per
  card or frame; the food detail is kept between frames.
- [x] **A15: measured 2026-12-08 night** (the table at the top: 17-67 ms, 60 fps). As measured: MY HOUSE → the kitchen → the drawer's tab → CATALOG → Food; BUY a
  few, page to the second page and back, open a food's detail.
## The squad's needs as the phone's own notifications (2026-12-08, branch `needs-local-notifications`; Unity only)

"Mittens is hungry! 🍎", "Mittens needs a bath 🛁", "Mittens is so sleepy 😴" (the server's words) now come from the
phone itself: Android alarms, so no internet, no deployed function, app closed or not.
- **The rule** (`House/NeedsPlan.cs`, plain C#): as the app goes to the background (`AppFlow.OnApplicationPause(true)`,
  quit) `App/LocalReminders.cs` takes the squad as MY HOUSE last saved it (`HouseCreatures.SquadSaved` ->
  `NeedsPlan.Capture`, kept on the phone between runs), drops its needs at the away rates to now, and for hungry (`h`),
  smelly (`c`) and sleepy (`e`) picks the first squishy to fall under 30 (`HouseNeeds.NextLow`, push.need's rule; one
  already low: an hour after leaving). In the order they fall due, at least 2 h apart, moved into 9:00-21:59
  (`PushFields.WakingAt`), at most 2 a day counting the ones already shown that day (the rest wait for 9 the next
  morning). At most 3 armed. Back in front (and at start) all are cancelled and the shown ones cleared.
- **Phone:** `Push.androidlib` `Needs.java` (arms them on its own thread: `setAndAllowWhileIdle` on Android 12+, no
  exact-alarm permission, so up to an hour late; exact before 12, which needs none there; keeps the plan and the squad
  in its preferences), `NeedAlarm.java` (shows it on a new "Squad needs" channel with the game's picture, a tap opens the
  game; one that comes at night is moved to 9:00; the 2 a day counted here), `NeedBoot.java` (`BOOT_COMPLETED`: the
  kept plan armed again). Strings cross JNI as ASCII (`NeedsPlan.Esc` / `Needs.unesc`).
- **Never twice:** push.need is still written, marked `push.need.local: true` when the phone reminds itself;
  `functions/reminders.js` `plan` skips a local need (tests added, `cd functions && node reminders.test.js`). Not deployed.
- **Permission:** Android 13+ asks the same once-ever question as before (`Reminders.Asked`), now also on leaving MY
  HOUSE if it was never asked.
- **Also fixed:** the house left open in the background now drops its needs for that time when the app comes back
  (`HouseCreatures.Away`); before they stood still, so a tapped "hungry" found the squishy full.
- **Test:** PerfLab `needsoon=N`: each time the app goes to the background one more reminder N s later (the plan's first
  words, else the squad's first squishy hungry), outside the hours and the count; with it (and in debug builds) the log
  has `[Needs] armed: ...`. Off Unity: `dotnet run -c Release --project tools/unity/house-test -- notify`.
- [ ] **A15: not checked yet.** `needsoon=10`, leave the app: a notification ~10-20 s later; its tap opens the game;
  back in the app before it: none; then the pause's cost (`OPTIMIZATION.md`; nothing runs per frame).
- Not covered: a phone that never opened MY HOUSE has no squad, so no reminders; play on another device isn't known here
  until the house is opened on this one.

## The Shop's Deals and Special offers: one tab (2026-12-08, branch `shop-deals-offers-merged`, not merged)

The owner: "in the shop we have special deals and offers, maybe we should merge them together because they are the
same thing? (i am talking about the table where we have 60% off and the one where we see the streak and the gem jar)".
- **Four tabs again: Daily, Chests, Deals, Gems** (each at least 124 wide, the four-tab design's width before
  2026-11-16; the five were 112). Special offers is gone; its bundles are in the Deals row.
- **The Deals row**, in config/offers' `order` (the negative ones, then the streak, then the rest, as the row was before
  the bundles got their own tab on 2026-11-16): NO MORE ADS, DAILY STREAK, Gem jar, Starter pack (80% OFF), Collector
  bundle (60% OFF), Mega bundle (66% OFF), the season pass while one runs; "Ads are off" at the end once bought. The
  admin can reorder it in config/offers without an update. Each bundle keeps its index among the bundles (0 the first),
  so its piece ids, heap mix and shine delay are what they were in Special offers.
- **Kept**: buying (`OnBuyProduct`, `offer:<id>`), the streak's claim and its days, the gem jar's BREAK IT and smash, the
  prices, the enabled / once / window / pass-ended rules, the tab's red badge (today's streak gift), Test wallet's "Next
  day ready in Deals", the Shop loading tip and the reminder push ("Deals streak"). A tab `special` from any caller (none
  in Unity today; the menu opens Daily, the pills Gems) opens Deals (`ShopView.TabKey`). No tutorial step points into the
  Shop in Unity (`c_offers` is only an old tutorial value `ScreenWrites.StreakIntroDue` reads).
- **Changed**: a one-time bundle's window (the Starter's "One time only · 48 h") now starts the first time Deals shows,
  not Special offers. "No special offers right now." went with its tab (Deals always has the streak).
- Files: `Screens/Shop/ShopView.cs` (the tabs, `TabKey`), `Screens/Shop/ShopDeals.cs` (`Deals(list)`: one row),
  `ShopScreen.cs` (comment); `tools/unity/shop-test`: `render` shots `scroll-<dp>` (Deals scrolled to the bundles) and
  `owned-<dp>` (ads off, the Starter bought), the `special*` app comparisons dropped from `shots.mjs`, and its build
  fixed (broken since the unlock reveal: `Screens/Unlock` needs Games/Yard, now left out).
- Checked on the PC: `dotnet run -c Release --project tools/unity/shop-test -- render <dir> deals scroll-700 scroll-1400
  owned-0 owned-9999 jar-40`. The RN app (`src/screens/ShopDeals.js`, Preview.js) still has both tabs.
- Garbage: `Deals()` still builds its offer lists with LINQ every frame (as both tabs did; OPTIMIZATION.md "Most
  `Screens/` views still do it"); nothing new is drawn per frame (the bundles are Special offers' same pieces).
- [x] **A15: measured 2026-12-08 night** (the table at the top: scrolling 59-60 fps after the streak tiles' fix). As measured: SHOP → Deals, drag the row to its end and back (the Collector
  bundle, 60% OFF, is the fifth card), BREAK IT and CLAIM DAY as before.

## The bathroom's game, Bubble Scrub: in Unity (2026-12-08, branch `bathroom-bubble-scrub`; Unity only, A15: not measured yet)

The owner's approved sketch (`prototypes/bubble-scrub`, its rules in the section further down: "The bathroom's game,
Bubble Scrub: a web sketch only") ported in the Sleepover's frame. Not run in Unity or on the phone yet (another session
had the build copy and the A15): it was checked off Unity with `tools/unity/bath-test` (the Unity code itself, the
squad on the compiled rig, every page and moment drawn to PNG and compared with the sketch's own screenshots).
**A15: not measured yet** (OPTIMIZATION.md's measure is owed: `tools/unity/perf/lab.sh` with the tour below).

- **The way in** (`House/View/HouseScreen.cs`, a small block: `_bath`, `DrawBathBtn`, `OpenBath`): in the bathroom a
  gold BATHROOM GAMES pill where the bedroom's BEDROOM GAMES sits, open from the start (no lock: every bathroom has its
  tub). It opens `Games/Bath/BathScreen` over the house (its own camera, the house's off and its squad frozen under it,
  as the Sleepover's). The squad = the owned ones `RosterConfig.InGames` lets in; their clean meters = the house's `c`
  need (`_sim.NeedOf(k, "c")`, written with `_sim.RaiseNeed(k, "c", ...)`); the room's look = the bathroom's renovation
  tier from its wall (BTH-001..100, 20 a tier; none bought: tier 1).
- **The pages** (`Games/Bath/BathFlowView.cs`, plain C#): Bathroom Games (the Yard Games' wood page, one wide card:
  "Bubble Scrub", its poster the tub with three in it, a "New!" / "★ n baths" chip, PLAY) -> WHO NEEDS A BATH? (the
  sketch's first card over the room moved aside: the squad as tiles with their still, their dirt and their meter, the
  dirty ones under 60 % picked for you, at most 5; "X is already squeaky clean!", "Only 5 at a time!"; the sketch's
  "came back muddy" news when fewer than three need a bath) -> BATH TIME -> the game -> "All clean!" (each one's meter
  filling from where it was, a tip, DONE back to the squad). Android back: game / result -> the squad -> the games
  page -> the house. The record on the device: PlayerPrefs `bubblescrub.v1` (baths, tips seen, when each was bathed).
- **The game** (`Games/Bath/BathPlay.cs`, plain C#; `BathArt.cs` the boxes and the few SVG pieces; `BathSounds.cs`
  the sketch's WebSynth sounds on `Snd.Synth`; `BathRigPoints.cs` the face's points read from the rig): the sketch's
  rules line for line: three in the tub (the one being washed in the middle, two soaking, tap one to wash it now), the
  rest on the mat; mud / earwax / a messy head by the meter; SPONGE, SHAMPOO (the bottle squeezed, the pink stream, the
  lather), EAR PICK (twist, flecks), WATER (the shower off its hook on its hose, rinsing); the next step under the tub,
  each tool's "MUD ×2" and tick, the right tool pulsing; the wrong tool a grumpy moment; Duchess's ticklish spot; the
  water cooling on a bath of three or more, cold stopping the washing, TAP! the hot tap; squeaky clean, the towel, the
  next one in. Every squishy is its real rig (`SlotCreature`) playing the rig's own bath moves (bath_belly, bath_shampoo,
  bath_face, bath_ears, bath_shake, bath_splash, tub ...); the dirt, suds and shampoo ride on the face read after the
  rig's step each frame (`NativeRig.AfterStep`, one cached call; the rig's floor shadow hidden once, as the sketch's
  CSS does).
- **Speed (OPTIMIZATION.md section 1)**: the room, tub, taps, shower, mat, towel and every moving thing are pictures
  cut once at 2x (`Resources/Bath`, `tools/unity/bath-test/cut-art.mjs`, `art.json` their boxes; import rule in
  `Editor/ProjectSetup.cs`: no mipmaps, no power-of-two resize, ASTC 4x4) and moved by transform; the SVG pieces (HUD
  words, tool buttons and labels, the guide bar, the water at each one's waist, the cards) are rebuilt only when their
  text or state changes (compared as numbers or the same string, not built each frame); no garbage in a steady frame
  (reused lists, arrays and clip boxes, picture names made once, cached delegates, the rig's reads with no params
  arrays; a pop word or a new spot allocates when it happens); the rigs mount one a frame on the rig's thread (`RigSlot.Later`, new: `Ui/Screens/Pieces.cs`,
  `App/ScreenHost.cs`, `Creatures/SlotCreature.cs`; `RigSlot.Mounted`, the rig's id, for the reads); the pictures
  are freed when the screen closes (`ScreenHost.ForgetPictures("Bath/")`).
- **Not as the sketch** (yet): the dirt is drawn normally, not multiplied into the fur, and has no paw cut-outs; a wiped
  dab fades and shrinks instead of being rubbed away; the waterline doesn't ripple; splash drops aren't clipped to the
  rim; the tub's near rim clips the water as a rect under an ellipse; the picker's tiles are the stills (their dirt at
  about where the face is, not on the rig); the back orb sits on the picker too (the title moved right for it); no tier
  buttons, notes or sound orb (the app has its own); at most 5 picked (the sketch: any number); the tiles scroll
  up and down when more than five are owned. `room-1..4.jpg` came from the sketch's room specs drawn by the house's
  own drawing at 2x (`tools/unity/bath-test/rooms.mjs`, about 10-20 min a tier); `room-5.jpg` is still the sketch's own
  1x picture (its 2x render was stopped for time: `node tools/unity/bath-test/rooms.mjs <playwright node_modules> 5`).
- **Files**: `unity/Assets/Scripts/Games/Bath/` (BathScreen, BathFlowView, BathPlay, BathArt, BathRigPoints,
  BathSounds), `unity/Assets/Resources/Bath/` (66 pictures + `art.json`), `tools/unity/bath-test/` (`probe`,
  `shots <dir> [tier]`, `shots.mjs`, `cut-art.mjs`, `rooms.mjs`), `tools/unity/perf/tours/h-bath.txt`.
- **To see it on the phone**: PerfLab `houseall=1 houseroom=bathroom` opens MY HOUSE in the bathroom; the tour
  `tools/unity/perf/tours/h-bath.txt` then taps BATHROOM GAMES (2085, 87), the card's PLAY (506, 860), BATH TIME
  (1720, 914), scrubs and goes back (the A15's taps worked out from the layout, not tried on the phone yet).
- **Compiled, not run**: every script in `unity/Assets/Scripts` and `unity/Assets/Editor` builds against Unity
  6000.3's own DLLs (`Editor/Data/Managed/UnityEngine/*.dll`, C# 9, netstandard2.1; with `UNITY_ANDROID`, with
  `UNITY_STANDALONE_WIN` and with `UNITY_EDITOR`), as one project (so not across the asmdefs' lines; the Bath code
  uses the rig assembly only through what it already shows the game's). Not run in the Editor: `BathScreen.cs`'s
  camera and its reads after the step, the `HouseScreen.cs` button, `SlotCreature`'s later mount.

## Shh! Sleepover: the pillow fight, the reactions and Mama as the prototype has them (2026-12-08, branch `sleepover-choreography`; Unity only)

The owner: the fight, the squishies' reactions and Mama coming to check didn't move 100% as in the web prototype
(`prototypes/sleepover`). Now ported line by line, `SleepEngine` untouched (a dive's progress is still the rules' cover).
- **The squad** (`squad.js` -> new `SleepSquad.cs`, a part of `SleepPlay`): the fight's director (who's free, who swings
  at whom, the move mix per place), the 10 moves with their wind-ups, strikes, hits and 60 ms hit-stops, the hit
  reactions (duck, stagger, plop, reel, laugh), thrown pillows, the floppy pillow held at its end (its bend spring, in
  the rig's own paws: `SleepRigs.cs` `SleepLink`), swooshes (pictures of a triangle, sheared), hit lines, the words
  that pop, feathers, each squishy's own dive into bed and its sleeping quirks. Squad of 1..5: squishy i of n takes
  the prototype's place `i + (5 - n) / 2`, each on its own rig.
- **The quilt** (`drawQuilt`): one top line through the five places on the prototype's springs (rising, flapping over
  somebody sliding in, rippling, the dips between places), drawn as 10 pictures sheared onto that line, the turned-down
  sheet with them, the front under the hem fixed, the sides stretched to the mattress's corners, the puffs' highlights.
  (It was five separate strips: steps where they met, and a flat front covering the sheet.)
- **Mama and the door** (`view.js`): her springs, slide-in, looks round (turn, look, tilt, squint, ears, smile at
  the end), cross when she caught somebody (stamping, steam); the door swung in perspective as 12 strips, each in two
  halves sheared so its top and bottom edges are straight (each strip its own small picture: no strip drawn over the
  whole door and cut, about a tenth of the old fill), darkened by the night as the prototype darkens it (black, not
  the night's blue), its frame too; the light under the door and the feet; the camera closing in.
- **Setup**: the rigs mount one a frame behind the night's card (not all in one frame); the night's pictures are read
  in the background when the games' page opens (`SleepPlay.Pictures`, `SleepScreen`); the quilt is pictures now (6
  SVG drawings fewer at a night's start).
- Files: `unity/Assets/Scripts/Games/Sleep/` `SleepPlay.cs`, `SleepSquad.cs` (new), `SleepRigs.cs` (new), `SleepArt.cs`,
  `SleepScreen.cs`; `unity/Assets/Resources/Sleep/` new pictures (`quilt-*`, `door-s*`, `door-nosign-s*`,
  `door-nosign`, `door-noknob`, `knob`, `frame`, `fx-*`); `tools/unity/bedroom-test/` `cut-art.mjs` (draws them all),
  `scenes.json` + `proto.mjs` + `Scenes.cs` (the same moments from the prototype and from Unity, for a side by side:
  `node tools/unity/bedroom-test/proto.mjs <dir>` and `bedroom-test scenes <dir>`).
- **Still differs from the prototype**: the quilt's top line is 10 straight stretches (a corner at a place that's up
  while its neighbours are down; the prototype's is a smooth curve); Mama isn't cut to the doorway (a rig can't be):
  in her first ~0.15 s she's up to 23 px left of where the prototype has her, so her ear doesn't show past the door's
  side; the night is a blue veil, not the prototype's multiply, and the hall's glow has harder edges (both as before);
  feathers hang in the air as long as the rules count them (the prototype's fall); the bed itself doesn't bounce (it's
  in the room picture: the pillows and the quilt do); quilt paws only for the five prototype squishies; random picks
  (reactions, words, blinks) differ run to run, as in the prototype.
- **A15: not measured yet.** Risks: up to ~25 quilt pieces + 24 door halves (+2 darks) placed each frame (transforms
  only, small quads); a rig-realm round trip per frame for the squad's channels and pillows; the pillow's bend steps.

## Today's merges checked on the A15 (2026-12-08, local develop 7499cf29, APK of 04a23db3)

Release APK, `tools/unity/perf/tour.sh` (tour files in the session scratchpad: `sleep1..6`, `unlock3`, `chars3`).
- **NEW GAME UNLOCKED!** bed (Shh! Sleepover) and hoop ("3 NEW GAMES UNLOCKED!", the three posters): 60 fps, 0 missed
  frames, opens in 17 ms; LATER flies the cards into YARD GAMES. (PerfLab `unlock=` ends at the card: PLAY NOW there
  returns before opening the games, `HouseScreen` `if (test)`; the real path is untested on the phone.)
- **Frybo**: the round bundle on the Characters still and card, and on Shh! Sleepover's picker; Characters 60 fps.
- **App icon**: the launcher shows "Squish Squad" with its own icon.
- **Shh! Sleepover, first A15 numbers** (`sleepopen=1`, BEDROOM GAMES ~2085 87): Bedroom Games page opens in 133 ms,
  WHO'S SLEEPING OVER 183 ms (one 167 ms frame: `slf pick title` 31 ms of picture redraws), the hub and PICK A
  DIFFICULTY 33 ms. **The night's card opens in one 750 ms frame** (the game's five rigs and Mama set up behind it:
  creature shapes 116 ms + the three how-to strips; most of it untimed). **The night plays at 50-60 fps: 108 missed
  frames in 28 s, worst 150 ms** (rig step 15-87 ms + creature shapes 12-126 ms on several frames). Not from today's
  merges (the game has never been measured before); open.
- Web sketches in the A15's Chrome (empty page 88-90 fps): the four mashups play (Squeeze level 1 solved in par by its
  Hint, Claw Run's machine 1 cleared, Wash Day, Choir), 90 fps idle; the Soundboard's PLAY was dead (its songs 404'd:
  fixed in 7499cf29, 40/40 sounds decode, the board plays) but runs at 15-18 fps, 10 playing; Bubble Scrub 13 fps,
  Drop the Beat 8, the Sleepover sketch 25 (opening screens).

## Yard games: the HOW TO PLAY card, PLAY AGAIN and PLAY (2026-12-08, fixed on develop, pushed 2026-12-09)

Found playing Bounce Dunk and Hoop Climb on the A15 (release APKs, `tools/unity/perf/tour.sh`). "Lost" = the frames'
time over 16.7 ms in a step's first 3 s, from SurfaceFlinger's present times (the tour's `.present` file).
- **The card stayed see-through and small, and Bounce Dunk's PLAY didn't answer** (0445d4b0). `YardScreen.Prepare`
  draws the game behind the card as if it were playing; that draw set the model's phase to play and back each frame,
  so the card's pop started over every frame. `YardGameModel.Behind`: such a draw leaves the card's and the score's
  clocks alone. After: the card opaque and full size, one tap on PLAY starts Bounce Dunk. For tours: PLAY is now
  where the card draws it, which depends on the how-to text (on the A15's 2340 x 1080: Dunk and Climb y ~870,
  Bounce Up ~777, Penalty Kick ~797; x 1785).
- **PLAY AGAIN: ~1.4 s at 15 fps.** Its intro has no stage (Opening's is closed by then), and the poster, posed
  again, was drawn whole each frame (~65 ms of GPU). Now its newer picture waits its turn on a stage of its own
  (`_posterStage`), the old one shown meanwhile. Bounce Dunk: 19 slow frames, 1135 ms lost → 2, 221 ms. Hoop Climb:
  22, 1185-1234 ms → 2, 150-240 ms.
- **Hoop Climb's PLAY: 0.4-0.6 s frozen** (frames of 230-320 ms, ~300 ms of GPU each; `yardsprites=0` had none).
  Two causes in YardSprites, found with a temporary `[SpriteDiag]` log in the build copy: Prepare stopped after 4
  frames, while a new element counts as changing for `Settle` (45) frames, so every run was drawn under its
  "changing" key (`L0m1-2` ...) and PLAY found its still runs (`L0s1-2` ...) new; and `EndFrame` let go of what
  wasn't drawn for 8 frames, so the pictures made behind the card were gone long before PLAY. Prepare now runs
  `Settle + 3` frames for a game with moving pictures, and while the card is up `EndFrame(keep: true)` hides what
  it doesn't draw without letting it go. Hoop Climb's first PLAY: 451-668 ms lost (worst 417-600) → 69-134 ms
  (worst 83-100).
- **Checked not worse:** Bounce Dunk's PLAY 70 ms lost before and after. Bounce Up plays, PLAY 50 ms worst,
  57-60 fps. Slide & Splash 24-49 fps and 220 frames missed before, 32-56 and 200 after: it's slow on develop either
  way (its main thread 16-25 ms a frame walking its layers; round 3's and 4's work isn't in develop).
- **Open:** in Hoop Climb, PLAY after PLAY AGAIN still loses 720-1150 ms (worst 350-800) in every build: nothing is
  prepared behind the card again, and the pictures kept from the run before don't match the new start. Idea: on
  PLAY AGAIN prepare again, with YardSprites' pieces under a child of `_root` and a `PieceStage` on it, so they're
  drawn a few a frame behind the card. And PLAY AGAIN's first frame is 150-250 ms: the game's reset
  (`YardJs.Click("res")`, on the main thread after the step; a first open runs `YardJs.Open` on the rig thread).

## MY HOUSE showed empty rooms: the trip in's fade never ended (2026-12-08, fixed on develop, pushed 2026-12-09)

On the A15 with develop's latest merges, every room opened with its walls and floor only: no furniture, no squad.
`HouseScreen.Fill` gave the fade's bezier `(t - 500) / 350` unclamped; past 1 that curve falls (0.66 at 2, 0 near 3,
-7.5 at 10), so `f >= 1` never came, and ~1.5 s in the items' opacity went to 0 and below. The curve now gets 0..1
only: the crib worktree's fix (PlushCrush-crib, branch `house-room-games-and-care`, uncommitted there), copied word for
word. Found with a temporary `[HouseDiag]` log in the build copy (fillT0 set, never cleared; nothing returning early).
On the A15 after it (release APK, `tools/unity/perf/tour.sh`): the living room's couch, window and robot vacuum, the
kitchen's and the bedroom's pieces all show; opening 60 fps, the worst opening frame 33-50 ms (33-100 before, the same
work). No squishy stood in those rooms on this account (the build without the bug showed none there either), so the
squad's fade wasn't seen.

## The park games' level maps: one top bar for all four (2026-12-08, branch `park-levels-header`, merged into develop; Unity only)

The user: entering a park game's levels screen, "they all show at the top something different, either they show in a
box the name of the game and the levels, or just the name of the game or just the levels ... what is best to show at
the top of the level screen? once decided make sure they all have the same thing". Before: Sort and Hop had the name
over "n / N levels" on a cream plaque and the ★ pill; Stack the same two lines in white on its sky (the small line
easily missed); Squishdoku "LEVELS" and the player's XP level ("LV 1", which read as the level being played).
- **Decided:** every map shows Sort's and Hop's bar: the back orb, the game's name over "n / N levels" on the cream
  plaque (the name says which game: Hop's and Squishdoku's maps stand in the same Crib rooms; the plaque reads the same
  over sky, rooms and kitchen), and the stars won in that game in the white ★ pill (the stars under the levels).
- **Code:** `Games/Shared/MapHeader.cs` lays the bar out and draws its two pictures; `GameScreen` (Stack, Sort, Hop) and
  `SdScreen` (Squishdoku: SQUISHDOKU, "n / 600 levels", `Levels.DoneOf` / `StarsOf`, new) both use it. `GameDef.Plaque`
  and `TitleColor` are gone. The back orb stays at (14, 6) on the hub and the map (it moved down 4 dp on Sort's and
  Hop's maps). `GameScreen` lays the bar out once a view (again after a level) instead of building its texts twice a
  frame. Squishdoku's map starts under the bar (56 dp; was 48).
- **Checks:** pictures of the four maps before / after from the Unity code: `maps-test -- heads <dir>` (Stack, Sort,
  Hop) and `squishdoku-test -- mapshot <dir>`; every runtime script compiled against the Editor's engine DLLs;
  squishdoku-test `flow` / `blitzflow`, maps-test `fling` pass. hop-test `blitzflow` fails one check ("saved: the hop
  taken back, the clock running on") on develop as well: not this change. A15 tour: `tools/unity/perf/tours/maps.txt`
  (each game's hub, map opening, map held, scrolled, back to the hub). A15 numbers: below once measured.

## NEW GAME UNLOCKED!: buying what opens a game shows it (2026-12-08, branch `game-unlock-reveal`; Unity only)

The user's ask: "an animation that shows that after purchasing a bed the game was unlocked ... something dynamic so
that we can use it in the other rooms as well and not just something custom".
- **One screen for any unlock** (`Screens/Unlock/`, plain C# but `UnlockScreen`): `UnlockInfo` is the data (cards,
  each a name and a poster; the line over them, `Because`; the line under, `Where`; the buttons' words; where the cards
  fly on LATER). `UnlockView` plays it: the dim; the cards come in locked (the greyed poster, a padlock), the lock
  rattles and the card shivers, then each bursts open in turn (flash, shock ring, sparks and confetti, the shackle
  springs, the lock tumbles off, NEW! pops on its corner), rays behind the row, "NEW GAME UNLOCKED!" (or "3 NEW GAMES
  UNLOCKED!"), the Where line, then LATER and PLAY NOW. A tap skips ahead; back = skip, then LATER. PLAY NOW: it fades
  and the room's games open (Sleepover's card / the yard page / the feeding game). LATER: the cards dip and fly on a
  curve into the room's games button, shrinking, and a gold ring springs from it as the last one lands. Sounds:
  swoosh, sd_locked, sd_unlock / popOpen per card, sd_confetti, sparkle. One to three cards (more fit: they shrink).
- **Posters** (`UnlockPosters.For`): Sleepover's `Sleep/poster` / `poster-lock`; a yard game's from the yard page's own
  card pictures (`yardpage.json`: the card's poster window and its title overs, the locked card's shorter window
  stretched to the same size). No player creature on them (the yard page draws it live).
- **The house** (`House/HouseUnlocks.cs`): the Catalog's BUY says what it opened (`GameUnlock`: room, item, games;
  `HouseShop.GameUnlocked`) instead of the old toasts (still said when nothing shows it: `HouseUnlocks.ToastOf`). Today:
  the first bed past the starter → Shh! Sleepover in BEDROOM GAMES; a yard toy → its games in YARD GAMES (the hoop's
  three at once). **A new room's game**: its name in `HouseUnlocks.NameOf` / `RoomOf`, its button in `ButtonOf`, its
  poster in `UnlockPosters.For`, and the place that opens it fills a `GameUnlock`. Anything else (a level, an event)
  can show it with its own `UnlockInfo`: `UnlockScreen.Create(parent, info)`, `OnDone(play)`, `Remove()`.
- Over any screen as the LEVEL UP screen: its own world (x 46000) and camera (depth 38: over the screens, under LEVEL UP
  and the start-up screen); the house under it is still (no touches, no back) till it's gone.
- Speed (`OPTIMIZATION.md`): every piece drawn once, then moved, scaled and faded; brought in two a frame; posters
  decoded off the main thread as it starts and let go when it's gone; the dim a 64 x 32 picture stretched. Nothing
  allocated a frame (`unlock-test alloc`: 0 bytes; the buttons' sizes are worked out once, since `ButtonLook` measures
  its words on every W / H).
- **In Chrome, no Unity**: `dotnet run -c Release --project tools/unity/unlock-test -p:TargetFramework=net10.0 --
  serve`, then http://localhost:8091/ (bed, the hoop's three, a slide, pong, no PLAY, no target; replay, slow motion,
  sizes, back); `?case=hoop&at=3000` (`&later=4000`, `&play=4000`) one moment, still. Offline: `-- frames <dir> bed
  300 1500 later:3000 3400`, `-- alloc hoop`. PerfLab: `unlock=sleepover|hoop`, `unlockat=N`, `unlockrepeat=1`.
  The tool finds pictures only as Unity's `Resources.Load` does (`<path>.png` / `.jpg` / `.bytes`) and prints
  "MISSING picture" otherwise: it used to try `<path>.png.bytes` too, which hid that the yard posters' paths lacked the
  ".png" the yard page adds (fixed: `UnlockPosters.Pic`).
- Checked in Unity: the release APK builds with it (2026-12-08, no C# errors); every sound it plays and its world
  (x 46000) checked against the app's.
- [ ] A15 numbers: not measured (the user, 2026-12-08: "no need to wait for the phone"; checked on the web). When
  the phone's free: `house.sh before houseroom=bedroom` vs `house.sh after houseroom=bedroom unlock=sleepover
  unlockrepeat=1`, and the same with `backyard` / `unlock=hoop`.
- [ ] Not wired: the hidden-games config branch (`house-room-games-and-care`, unmerged) should skip hidden games.
## Every creature card drawn from its rig (2026-12-08, branch `cards-from-rigs`; Unity only)

The user: "the character cards are not updated with the new designs of the characters". The cards' creatures were the
designer's and the prototype's art, older than the rigs (V7, the model fixes): Bunbun's cheese, Cakey's icing,
Chronoshade's cape, Phantasm's robe, Octo, Jelli, Toco and others looked different on the card than on the stage.
- `tools/unity/rig-card-art.mjs` writes `tools/cards/art/<key>.svg` for 118 creatures from the compiled rig (rig-test
  `svgdump`, now a list of keys in one run), then `export-creature-cards.mjs` makes the Characters row, locked, the
  loading deal and the chest reveal again. Frybo stays with frybo-stills.mjs. The kit's art: 19 -> 5.1 MB (SVG, no PNGs).
- **Speed:** pictures only, the same sizes and count (Characters/card 3.80 -> 3.78 MB, gs/card 3.73 -> 3.75,
  CreatureCards 12.31 -> 12.32 over the same files), no code path changed: nothing to measure on the A15 for this.
- Still on the old art: the other still pictures (Characters still + silhouette, Chests/look, the Level Pass marker,
  the mini-games' pieces). Offered, not done.

## The crib: games hidden per room from Firebase, and a ring under the picked squishy (2026-12-08, branch `house-room-games-and-care`)

The user's asks (focusing on the house crib): "in firebase add an option to hide games in each room (each room will
have its own list of games that you can decide to hide or not to hide)"; and, the start of the tamagotchi feature,
"when you press a character i want below the character to be a ring where we know that now we are with this character
(remove the icon that pops up above his head and remove all the other stuff that button had once pressing it)".

- **Games hidden per room** (`House/HouseGames.cs`): Firestore `config/hiddenGames`, one switch per game named by the
  game (the user: "give them their full names"), true = hidden: `{ backyard: { Hoop Shot, Bounce Dunk, Hoop Climb,
  Penalty Kick, Hopscotch, Bounce Up, Slide & Splash, Cornhole, Ping-Pong }, kitchen: { Feed Squad }, bedroom:
  { Shh! Sleepover } }` (short ids like `dunk`, a list of the hidden ones, and "yard" work too). Read when the menu opens,
  signed in (`App/AppFlow.cs`, with config/weather), and kept on the phone (PlayerPrefs `squishsquad.hiddenGames.v1`), so
  it holds offline. No doc: every game shown. Hidden means: the yard game's card is off the Yard Games page, the cards
  after it moving up (`YardPageModel.Without`; "n of m ready" counts the shown ones); its toy off the Backyard catalog
  once every game the toy opens is hidden (the hoop opens three), and buying a toy names and marks NEW only its shown
  games; all nine hidden: no YARD GAMES button and no Games tab. Kitchen: no FEED SQUAD button. Bedroom: no BEDROOM GAMES
  button, and the first bed bought doesn't announce Shh! Sleepover. Admin: `tools/admin/house-games.mjs` (`--seed` writes
  every switch off, `--hide backyard:dunk`, `--show kitchen:feed`). Checked off Unity: `tools/unity/house-test -- games`.
  The doc was created 2026-12-08 (every switch false: all shown), with the user's key.
- **The picked squishy** (`House/View/HouseSquadView.cs`, `HouseScreen.cs`): a tap on a squishy picks him (another tap lets
  go, as before); the quick-action wheel over his head (the "…" button and its seven room buttons) is gone
  (`HouseWheel.cs` deleted; `HouseCreatures.QaGo` and the `hud/qa-*` pictures are unused now, kept for the care
  feature's moves). Under him, a bolder ring than the page's thin gold line: a gold glow and fill, a brown rim, the gold,
  a light line on top; it pops in (0.8 -> 1, 0.26 s) and breathes (1 -> 1.04 every 1.6 s), by the floor piece's
  transform only (drawn once when he's picked). His name tag stays.
- **His needs card** (the user, the same day: "when i press the character i dont see his food, bath and sleep meter";
  `House/HouseNeedsCard.cs`, `HouseScreen.DrawNeeds`): while a squishy is picked, a cream card at the frame's bottom
  right (the back orb's 12 px margin) with his name and three meters, Food / Bath / Sleep = HouseNeeds `h` / `c` / `e`,
  green from 60, yellow from 30, red under `HouseNeeds.Low` (its label red too), the Sleepover's meter look. Hidden while
  the map, Catalog, Renovate, a detail or a party covers the room; a press on it isn't the room's. One picture, drawn
  again only when his name or a meter's whole number changes (~one need a 20 s while open); pops in by its transform.
  Looked at off Unity: `tools/unity/house-test -- needscard` (full, mixed, low, empty, a long name, to PNGs).
- **Measuring switches** (`App/PerfLog.cs`): `housesel=1` (MY HOUSE opens with the room's first squishy picked; commit
  e898d449 on its own, the "before" build), `hidegames=backyard:dunk,kitchen:feed` (that rule for the run only, not kept).
- **Fixed on the way: the squad's shadows, name tag and speech bubbles were never drawn (since 2026-11-24, db9c37ca).**
  The trip in (`HouseScreen.Fill`) gave its bezier curve inputs past 1: it ran off its end (-53 on the A15), so the fade
  never reached 1 and never ended; `_squad.Fade` stayed -53, and every piece drawn at that opacity was switched off (the
  furniture's shader clamps it, so the room looked right). Now the curve gets 0..1 only. Also: the flat pieces (shadows,
  ring, tag, bubbles, beach gear) were children of the creature's moved and scaled root, placed twice; they sit in a
  child (`One.Flat`) that undoes the root's move, turn and size. Found with `rwho` (below).
- **Measuring switches** also `rwho=floor,tag` (with `rlist`): the named renderers, drawn or not (opacity, waiting,
  texture, bounds).
- **A15** (release APKs, living room, Bao picked with `housesel=1`; before = develop b124ee09 + the switch, e898d449):

  | | before | after |
  |---|---|---|
  | frame rate (lab.sh) | 60 fps, p95 16.7 ms, worst 17 | 60 fps, p95 16.7 ms, worst 17 (two runs) |
  | GPU work per frame | 2.0 ms | 2.0 / 1.9 ms |
  | renderers drawn | 12 | 15 (his shadow, ring and tag, drawn now) |
  | memory (PSS, two runs) | 1,029,995 / 978,697 KB | 1,078,431 / 993,113 KB (within the runs' spread) |
  | MY HOUSE opening (house.sh) | slowest picture 29 ms to the GPU's end; PSS 1,004,422 KB | slowest 50 ms (the ring, 537 x 231, two blurs, drawn once when he's picked); 59-60 fps, worst frame 33 once; PSS 1,043,791 KB |

  Yard Games page with three games hidden: 60 fps, p95 16.7 ms, GPU 3.1 ms, PSS 999,925 KB.
- [ ] **Open:** the care feature's next steps (the picked squishy's needs and what to do for them); local notifications
  for the needs when the phone has no internet (proposed, not built: on pause, schedule Android alarms from
  `HouseNeeds` for when each need runs low, in `Push.androidlib`; cancel on resume, set again after a reboot; the FCM
  `push.need` path stays as the server's backup and still needs `firebase deploy --only functions:pushReminders`); the ring's picture (two blurs) is
  drawn the first time each squishy is picked: a tap's frame not measured yet (one blur-free picture, or one shared by
  all, if it shows).

## The intro: out of the box, the whole Look around, the music after the lights (2026-12-08, branch `intro-box-jump`; Unity only)

The user's asks: once the box is tapped the character jumps out of it and stands in front of it, the box behind him;
the "look around" he did was broken: use the latest Look around; play the music only after the sound of the lights
turning on has finished entirely.
- **The box** stands set back from intro.js's spot (`Menu/IntroArt.cs` `SY` 402, `D` 0.86: its bottom 30 units up the
  lawn, 86 % of its size) so he lands in front of it at his own place (feet at ~422). Tapped, it shakes and its flaps
  burst open as before; it no longer squashes flat and fades: it stays, open, behind him till the intro fades (from his
  leap on it's drawn under him: shadow, day back, night back, day front, night front at the creature's order − 6 ... − 2).
  Its art is drawn for the night (intro.js's brightness .62 saturate .85), so its own colours are drawn once while he
  looks around (`BoxBack(1, night: false)`, `BoxFront(night: false)`, 300 ms apart) and the night's fade off them over
  the dawn (2.8 s, as the house's pictures). The "Tap the box!" ring, its hit area, the confetti and the landing puff
  follow it (`IntroArt.Sx / Sy`).
- **The leap** (`IntroArt.Leap`, ms after the tap): he grows up inside the box from its floor (300-560, 0.35 → 0.78 of
  his size, his head and shoulders over its edge), crouches (the rig's `surprised` squash), leaps at 680 (its stretch)
  in a gravity arc whose top is 52 units over the box's edge, coming forward to full size, and lands at his place at
  1190 (its landing squash), with a puff and the box's landing thud. He's drawn between the box's back and front until
  his feet clear its edge.
- **Look around**: the rig's `look` is already the latest (V7 v1207c, the same in the compiled Gen); the intro cut it
  to idle 1.5 s in (it was timed for an older, shorter look). Now it plays whole, from 1830 ms after the tap, and
  squishing ("Squish Mittens!" and its ring) opens when the rig goes back to idle: read from its states
  (`NativeRig.Events`, every 6th frame after its step), as its length is the creature's own (6.59 s; pet-anims.js
  retimes it per card); 12 s at most, 6.59 s for a recording. The first squish now comes ~8.4 s after the tap (was 3.3).
- **The music** comes in once the lights' chimes have rung out (`MenuView.MusicAt`): the third room's chime, the rest
  of the house's three and the dawn's four notes, their lengths from `MenuSynth.Seconds` (a dry run of the synth table,
  checked against a real render: dawn 1.84 s), + 150 ms: 3.19 s after the rest of the house starts lighting (it was
  5.1 s, with the logo's first letter). Still the 4 s eased fade-in.
- Offline look: `dotnet run -c Release --project tools/unity/auth-test -- leap <dir>` (frames of the leap over the
  night and the morning, the menu's still in place of the live rig; needs Pillow). `lab.sh` taps the box at its new
  middle (1170, 826) and has a `leap` step; `tours/screens.txt` waits for the look before squishing.
- **Not checked yet**: on the A15 (lab.sh `box` / `leap` / `intro`, before and after) and the live rig's look in the
  Editor or a build.

## A look for every level, and the LEVEL UP screen (2026-12-08, branch `level-art-and-level-up`, merged into develop; Unity only)

The user's ask: each of the levels 1-50 its own art style; levelling up plays an animation ending on the new level,
which then moves up the screen with what was unlocked shown under it, in a row you can scroll sideways when there are
too many.
- **The looks** (`Menu/LevelLooks.cs`, plain C#): 50 crests made from parts (frame shape, side pieces, topper, the orb's
  pattern, back glow / rays, colours), each with a name: 1 Cardboard, 2 Twig, 3 Felt ... 25 Golden Wings (the old crest)
  ... 40 Diamond ... 50 Legend; easy at first, richer as the levels go up. `Crest(level, scale, parts)` draws one in the
  crest's 120 x 104 box, medallion at (60, 58) (the XP ring's r 27.2 and the LEVEL ribbon match `HudArt.CrestText`,
  which still draws the number and ring over it). Contact sheet: `dotnet run -c Release --project
  tools/unity/levelup-test -p:TargetFramework=net10.0 -- crests <out.png> [muted]`.
- **The menu's crest** is now drawn live in the player's level's look (`MenuView.Hud.cs` `_crestArt`, drawn again only
  when the level changes, floating with the number); the exported `hud/crest` and its 28 flourish frames aren't loaded.
- **The LEVEL UP screen** (`Screens/LevelUp/LevelUpView.cs`, `LevelUpFlow.cs`, `LevelUpScreen.cs`): over whatever
  screen is up (dim; its own world at x 40000 and its own camera, depth 40, not clearing: the house, the yard games,
  the feeding game and Sleepover draw with cameras of their own), the old level's crest charges up and shakes, bursts (flash, shock
  ring, rays, 26 stars and confetti) into the new one, LEVEL UP! and the look's name; at 2.7 s the crest rises and
  shrinks to the top, YOU UNLOCKED and the cards pop in under it: each level's road prize and its unlocks
  (`Menu/LevelUnlocks.cs`: the Level Pass's own card pictures), centred, or a row that scrolls with a drag and a glide,
  with arrows at the ends with more, when they don't fit. A tap skips ahead. Sounds: sd_xpFill, sd_levelUp,
  sd_confetti, sparkle, sd_unlock, popOpen.
- **COLLECT** (the user, 2026-12-08: coins and gems "like in the spin wheel", chests through "the loading animation to
  the chest room", then back "to the last screen we were"): the server pays the levels' prizes (squad `levelClaim` for
  one level, `levelClaimAll` for more, as the Level Road's CLAIM / CLAIM ALL), the button pressed and pulsing till it
  answers (an error: a line over it, COLLECT again); everything but the dim fades and the coins and gems fly into their
  counters at the top right (`Screens/Common/PurseFly.cs`: the Daily Spin's Collect, moved out of `SpinView` unchanged:
  the spin's 17 offline frames are the same to the byte), the gems a moment after the coins; then the chests it rolled
  open over it ("To the treasure vault", the smash: `ChestOpening`, one after another); after the last one's COLLECT, or
  with no chest, the dim fades and the screen that was up is back as it was. AWESOME! (no prize waits) and back just
  close it. `LevelUnlocks.Prizes` (what the road shows: the counters' drawings made ahead, hidden), `TestClaim` /
  `FakeRoll` (a test pays nothing: its chests made-up rolls).
- **When**: on any screen (a game, the shop, the house, a page, the park), once the intro, the day's spin and streak
  are done, if the player's level is past `max(3, profile.lvSeen)` (App.js's rule); it waits while a game is built
  under its stand-in, a screen's closing cover plays, or the menu walks somewhere. The screen under it is switched off
  (no touches, no back, its clock stopped, drawn as it was) and switched on again when it's gone; a park card's play
  waits for it. `markLevelSeen` writes the level as it comes up (the first Unity caller of `UserData.MarkLevelSeen`).
  Dev panel (over any screen, nothing claimed): "Level up!" and "Level up! (a chest)"; PerfLab `levelup=N`
  (`levelupfrom=M`).
- Speed (`OPTIMIZATION.md`): every piece drawn once and moved; brought in one a frame while the old crest charges; the
  dim is a 64 x 32 picture stretched; the card pictures decoded off the main thread (`ScreenHost.DecodeAhead`, Ui/PngAhead)
  from the screen's first frame and made into textures one a frame; nothing made per frame.
- Offline check: `... levelup-test ... -- frames <dir> 7 8 1200 1900 4200` (the screen at those ms), `frames <dir> 1 12
  4200 drag:4300:-500 5400` (the scrolling row).
- **In Chrome, no Unity** (the user's ask, 2026-12-08: check it on the web): `dotnet run -c Release --project
  tools/unity/levelup-test -p:TargetFramework=net10.0 -- serve`, then http://localhost:8090/: the screen live, run by
  the C# above (the tool ticks the view, Chrome draws each frame's SVG, taps and drags go back to it), any from → to,
  slow motion, the A15's / 16:9 / 21:9 shapes, Android's back, all 50 crests, and COLLECT (a test claim: the coins
  and gems fly, the chests' vault and smash; the wallet made up); `?from=3&to=12&at=4500` (and `&drag=6000:-500`,
  `&collect=5000`) one moment, still, for a headless screenshot.
- [ ] A15 numbers (release APK, `levelup=8 levelupfrom=7` and `levelup=12 levelupfrom=3` vs the menu without it; the
  phone wasn't plugged in on 2026-12-08). On the phone also: COLLECT signed in (the server's claim), a level coming in
  a game (the screen under it paused, back as it was).
- [ ] Maybe: each level's crest in the Level Pass (its panel or its row), greyed until reached (`LevelLooks.Crest(...,
  muted: true)`).

## Design drop 2026-12-15: hold & squish for every creature, held too long -> breaks free, arms kept in the frame (branch `design-v7-holds-all`, merged into develop)

The user: "please make sure that these updated character designs and animations are in the develop branch".
`webgame/design-rig` (README: the 2026-12-15 drop): pet-holds v1215c, rive-rig v1215c, rive-generic v1215b. Compiled into
`Creatures/Js/Gen` (the three files); `scripts.bytes` gets only these three scripts again (a full re-bundle still takes the
house's reno lists back to an older state, so the other 95 are kept as committed).
- What it does in the app: a long press on any creature plays that spot's hold move (or the nearest spot it has); the
  protest repeats while held; let go = the let-go part; held past ~3.5-4.5 s = it gets angry and shoves the finger off,
  the finger then doesn't count until it lifts. The Characters screen's MOVES shows "Hold & squish" for every creature.
- **Parity** (`rig-test/run.mjs`): Mittens, Frybo, Boba, Teddy, Kernel, Duchess x hold, holdtouch (a press held 6.6 s:
  past the break-free), touch, look = 1,104/1,104; all 118 x touch, holdtouch (every creature held past its break-free), look = 15,340/15,340.
- **Cost on the PC** (`RIG_LOOK=3`): hold_head Mittens / Duchess / Quill 17.02 -> 16.04 layers a frame (Duchess and Quill
  had no hold move before: they idled), garbage Mittens 108.2 -> 99.3 KB, Duchess 206.6 -> 218.2, Quill 994.0 -> 1000.0;
  look (Mittens, Frybo, Avo, Choco) 9.60 -> 9.60 layers, garbage +0.1 KB each; the new hold_head_mad Frybo 3.45 / Kernel
  4.17 layers, 358.6 / 70.5 KB. **Not measured on the A15 yet** (no phone here).

## Design drop 2026-12-14: Mittens' hold & squish, paws and feet centred when turned (branch `design-v7-holds-sides`, merged into develop)

The user: "please update the designs in the develop". `webgame/design-rig` (README: the 2026-12-14 drop): `pet-holds.js`
(new, Mittens' 12 long-press reactions) and rive-rig / rive-generic v1214a (paws and feet under the middle of a turned
creature, every creature). Compiled into `Creatures/Js/Gen` (`S_pet_holds_js.cs`, rive-rig, rive-generic, Scripts.cs);
`scripts.bytes` gets only these three scripts (a full re-bundle would have taken the house's reno lists back to an older
state than the committed bundle, so the other 95 scripts were kept as committed; `S_yg_slide_js.cs` too).
- **Parity** (`rig-test/run.mjs`): all 118 creatures x look, looklr, moves = 13,079/13,080 snapshots equal (one at
  0.016 % of pixels); Mittens, Duchess, Quill, Avo, Frybo, Choco, Pico, Shelly x look, looklr, moves, intro = 1,200/1,200;
  new scenarios `hold` (hold_head, hold_nose played) and `holdtouch` (a long press on Mittens' head held 6.6 s, past
  the loop, and let go) + `touch` on Mittens, Duchess, Avo, Frybo = 596/596.
- **Cost on the PC** (`RIG_LOOK=3`, look, Mittens Duchess Quill Frybo Avo Choco): layers 11.69 a frame before and
  after (each creature the same); garbage the same (Mittens 101.4 -> 101.5 KB, Choco 1198.9 -> 1199.0). Mittens'
  hold_head: 18.63 layers a frame (his look: 19.85), 108.2 KB. **Not measured on the A15 yet** (no phone here).

## The creatures checked against the design; Frybo's pictures from his rig (2026-12-08, branch `frybo-round-fries`, merged into develop)

The user (2026-12-08): "make sure that the characters models are up to date ... frybo did not look the way I wanted him
... make sure the animations are updated as well (all of this is on develop)".

- **Checked, nothing to change: the live creatures and their moves are the design's.** The design project (artifact "ASMR
  Creature Squash Game", version 1796646414-d3ee, its last change 2026-12-07 12:26 UTC) against develop (ee88e0e8): the 7
  files in `webgame/design-rig` byte for byte the same as the design's; every other file the webgame build takes from the
  two zips (804 of them: the creatures' art, the move and def scripts) the same; only 5 differ, pages the rig doesn't use
  (Main Menu, Squad House v6, main-menu.js, yard-games.js, yg-intros.js). The build + `jsc.mjs` + `bundle.mjs` run again on
  develop give the committed `Gen/` (116 files) and bundles exactly (the bundles' gzip header differs by its OS byte only).
  The Characters screen's MOVES are grouped as the V7 page groups them (`native-host.js` HG, Bathing + the bathroom, Beach).
  Unity's own drawing of Frybo turning (rig-test, the reference rasteriser) shows the round bundle from every side.
- **What was wrong: Frybo's still pictures.** The design gave Frybo a new model on 2026-12-05 (a round bundle of 17 fries
  with a dome, rive-generic v1205b) and drew his V7 card from his rig; his art (`export/tripo/frybo`, the thumbs, the card
  hand-off's `frybo.svg`) still has the old 5 straight fries, and every Unity picture of him came from that art. Now drawn
  from his live rig (`tools/unity/frybo-stills.mjs`, new; rig-test `svgdump`, new): his card's creature
  (`tools/cards/art/frybo.png`, the card kit; the row, locked, the loading deal and the chest reveal made again), his
  `Chests/look` still (Roster.Picture: the chest smash, achievements, stats, the house squad, Squish's loading; look 3, the
  old one's framing), the Characters still and silhouette (the menu, the Sleepover) and his Level Pass marker picture, with
  their places in `characters.json`. Run `frybo-stills.mjs` again after `export-chest.mjs` or `export-pages.mjs --stills`
  (they take his old art; both say so).
- **The start-up screen's ten squishies drawn again** (`Launch/squad`, all 280 frames; `sit.mjs` now finds the repo itself):
  they were drawn on 2026-11-30 with the old rig. Frybo has his round bundle; in all ten the paws sit where the V7 rig puts
  them (Mittens 5 further out, the others 2 closer), and **the "hands up" moment of the jump is lower**: the V7 rig lets no
  arm stretch in a jump (the design's rule, as in every jump in the game). The boxes in `LoadingScreens.cs` follow.
- **Not changed (the design keeps his old fries there too):** the mini-games' pieces drawn from his art with their own faces
  (Squishdoku bodies / heads, Hop heads, Stack, the house map's face). Say if they should get the bundle too.
- **Speed:** pictures only, the same sizes and count (Resources 34.95 -> 34.60 MB over 289 files), no code path changed:
  nothing to measure on the A15 for this.

## Park UI fixes from the PC build: on the A15, merged into develop (2026-12-08, branch `park-ui-fixes`)

The user's 11 screenshots of the Windows build (2026-12-08). Branch `park-ui-fixes` from origin/develop ee88e0e8,
worktree `PlushCrush-parkui`; commits 75ee93f6 and e6abeff2 (the snack pictures and the jar's character gems), merged into
develop 2026-12-08. **On the A15** (release APK of the merge, tour.sh `screens`, `maps`, `g-doku`, `g-sort`, before = the
park-levels-header build of develop): every fix seen working (the walker on the Squishdoku / Sort / Hop maps, the minimal
HUD with level 29's clock 2:06 -> 1:01, the door bins, the 300 dp pause card, Developer mode by 7 taps, the Rare snack
tile's handle, the gem vault and jar; the user checked the smash). Menu, park, Characters: as before (59-60 fps, p95
16.8). Squishdoku level: opening worst 83 -> 50 ms, missed 2 -> 1. Squish Sort level: 58-60 fps but missed frames 1 -> 6,
worst 33 -> 67 ms (the door slabs? one run each: repeat before acting). Maps' opening worst frame: Squishdoku 33 -> 117 ms,
Hop 33 -> 67 (the walker's rig mounting; Stack's, which had it, was 117 before): over the 100 ms one-off budget, open.
The branch is from ee88e0e8, one before develop's flat-picture fix (e49d6587): a build of the branch alone has no icon and
blank Sleepover pictures (the PC build on the Desktop, `SquishSquad-PC-2026-12-08-parkui`, had the fix put in its build
copy only). PC (Mono) builds log `InvalidProgramException: Invalid IL code in S_rive_generic_js … b__1258` from the rig
(develop's PC build too, so not from this round; the APK is IL2CPP): not looked into.

- **The character stands on the level, on every map** (images 1, 5, 6, 11: "have the character appear on the level just
  like in squish sort"). Squish Stack's forest walker (the player's selected creature standing on the current node,
  walking to the next after a win) now draws on every LevelMap: `LevelMap.Walker` / `WalkerAr` for any map, `NodeX` /
  `RoadAt` (the forest's road, or a line between the wave map's node centres). The old head bubble (`Mascot`) shows only
  when there is no walker. GameScreenHost sets `def.Walker ??= ChosenKey(profile)` (moved there from StackScreen: the
  Characters page's selected id → its rig key, "mittens" by default); Squishdoku's SdScreen takes `Walker` the same way.
  Check: `dotnet run -c Release --project tools/unity/maps-test -- walkers <dir>` (sort / hop / stack maps, the walk
  after a win).
- **One narrower pause card** (image 3: "its width should be smaller, make sure that all the mini games … share the same
  popups"). Every game's pause (Hop, Sort, Squishdoku, Stack, both Blitz hosts) already was `GameCards.PauseCard`; it is
  now 300 wide (`GameCards.PauseW`, `Card.ColumnMaxW`) instead of the result card's 440.
- **Developer mode in Settings** (image 7: "set my gems, coins and my level"). The DEVELOPER section's Test wallet row is
  "Developer mode" (Coins, gems and level; the panel's title too). The section now shows in debug builds, for an account
  with the `tester` claim (`AuthUser.Tester`, read from the ID token: REDESIGN_V6 ruling 5, every build), and once the
  version line is tapped 7 times (`SettingsScreen.DevMode`, PlayerPrefs `squishsquad.devmode`; the host rebuilds the
  view: `ScreenViewHost.Rebuild`). The testWallet function still refuses accounts without the claim ("Not a tester
  account"): `GOOGLE_APPLICATION_CREDENTIALS=<key.json> node tools/admin/tester.mjs <email>`.
- **The menu's top row on narrower windows** (image 8: SHOP over the coin pill). The tabs are anchored left and the pills
  and orbs right, each sized by the height, so a narrower window pushed them together. `MenuView.HudFit` scales the
  whole top row down evenly when the tabs, a 16 px gap and the right group don't fit (1 on the A15; about 0.84 at 16:9).
  Other screens at other widths (`SCREEN_W=683` or `512 dotnet run … screens-test -- render …`): 16:9 holds (a few
  labels shortened: Stats' tiles, Streak's days); 4:3 breaks Settings, Stats, Daily Spin and Streak. Phones are all 18:9
  or wider; tablets and narrow PC windows would need a minimum stage width with the stage centred (proposed, not done).
- **The snack chests' backs** (image 9: the handle behind the red square, the back corners missing). chest-models.js:
  Takeout's handle is drawn last (over the top-right guard), the lid's flap band replaces the front zig-zag, and
  `corner3Back` puts red guards on the back corners (Takeout) and iron ones (Crate). models.json made again with the new
  `node tools/unity/export-chest-models.mjs` (only the chest models, the same as export-shop.mjs's).
  **The pictures too** (the user, after the PC build: "it still not fixed"; image 9 was the Shop's Rare tile, a picture,
  not the smash's model): `tools/shop-art/groupchests.mjs` now draws from the app's chest folder (its v6 design folder
  is gone), takes groups (`node tools/shop-art/groupchests.mjs snack`: only their chests, backdrops and
  groupChestArt.js kept) and draws a chest that would stand out of its picture just small enough to fit (the Takeout's
  handle was cut off at the Rare tile's top; the Rainbow Treasury's crown and the deal's sides a little too). The snack
  webps (assets/squad/gchests, the RN app's too) and Unity's Resources/Shop/img/gc PNGs made again; the Level Pass's
  Rare and Epic snack chest cards cut again (`export-pages.mjs --no-build --only lp`: needs a web build in
  webgame/test/out/unity-webgame and node_modules; it rewrites every LevelPass AND Characters picture, a little
  differently from the committed ones, and deletes their .meta files, so only those two cards were kept).
- **Squishdoku's minimal HUD** (image 2; the user approved the mockup, artifact "Squishdoku HUD: minimal layout
  proposal"): Regular levels and Blitz. The room name, tier / HEAD START chips, DAYTIME, the lines of text and the glass
  panels are gone; the score creatures (Blitz: CLEARED | BEST), the clock and the hearts are one pill at the top centre;
  PLACE / MARK are two round buttons on the right edge; the buddy stands on the floor bottom left. SQUISHDOKU.md "The
  minimal HUD". squishdoku-test `flow` and `blitzflow` pass; `play` / `blitz` no longer match the app's pictures (on
  purpose: the app keeps its columns).
- **The gem jar opening** (image 10: "a gems vault and with a loading animation … the mini game that we did for smashing
  the chest only that here it will be smashing a glass container"). Buying the Shop's gem jar now goes to the gem vault
  (VaultView's gem look: "To the gem vault", a gem walking the map, gem tips), a glass jar smash in the gem vault room
  (ChestSmashView.StartJar: 16 taps, cracks, glass slivers, KO into shards and 26 gems, SMASHED!), then a "+N GEMS" card
  and COLLECT back to the Shop with a toast. The gems were already granted by the purchase. Drawn as pieces
  (`ChestEngine.DrawSplit`; OPTIMIZATION.md) and checked on the PC (`shop-test jarframes <dir>`); the jar model is
  `android/app/src/main/assets/chest/chest-jar.js` (`export-chest-models.mjs`). PerfLab `gemjar=N` opens one over the
  menu (MenuScreen.LabIdle / OpenLab). **A15 numbers owed.** Next speed step for chests: the chest smash on DrawSplit
  too (one whole-screen picture a frame today: 4-11 fps).
  The jar holds the characters' crystal gems (the user, after the web page of the opening: "replace the gems in the jar
  with the characters … with gems in the shape of the characters"): the Shop jar's 24 gem pictures (`Shop/img/gem-N`,
  Mittens to Scoop) in the Shop's places and order, the same pictures that burst out. chest-jar.js gives them as `img`
  shapes; `ChestModels.DrawShape` puts each in the layer as an `<image>` in the glass's clip (no paths drawn).
- **Fridge doors with thickness, and door bins you play** (image 4: "the fridge's door looks like a piece of paper … i
  also want the fridge door to be part of the game so that we will be able to put the characters there as well"). Unity
  only (the RN app's fridge is unchanged). Every door is a slab turning about the back of its hinge edge: the inside a
  door's depth back with its gasket, the free edge a face of its own, each bin a back, floor, clear lip and end; only the
  faces turned to the player draw; open up to 120° (was 106°). Door bins are spots: (rows+1)/2 a door, 1 to 4 (Mini 3+1
  spots at level 1, French-door and Restaurant 2 × 4); squishies are dealt into them, ride the door as it shuts, tumble
  out of them and can be dropped back (drag or tap, the bin lights up). Door clutter from the second band. Squishy
  counts, twists, clocks and coins unchanged. SQUISH_SORT.md "Door bins". Two fixes on the way: at a win with rigs on,
  each squishy's deal picture was drawn again under its rig (a double whenever a rig hopped); the ✓ and "?" on a bin
  squishy sit on the lip so the face shows. Code: `SortGeometry.cs` (door slab, bins, hit test), `SortLevel.Doors.cs`
  (new), `SortDoorPiece.cs` (each face re-projected only when its view changes), `SortArt.Fridge.cs`, `Levels.cs` /
  `Board.cs` (door spots), `SortHowTo.cs`. Checked: `sort-test doors <dir> 12 28 36` (deal to win, 0 mistakes), SortDiff
  33,068 cases same as the JS, stage-test `sortlevel` levels 12 and 36 (every rig 0 dp from its spot; SortLevelCheck
  now knows bin spots; a worktree needs `webgame/test/out/unity-webgame`, else the cast fails "ok False"). **Owed:** A15
  numbers, the Editor / APK, and the bin hand-off on the phone (a rig hops in front of the lip, its picture takes over
  behind it ~700 ms later: a small pop is possible). sort-test's `Level` / `cards` / `blitz` pictures need new captures.
- **Shorter Squishdoku clocks** (the user: "2 minutes for the level i think is too much"): every Regular clock halved,
  3% more a point of effort instead of 5% (`TIME_SCALE`, `EFFORT_TIME`), in levels.js and Levels.cs together; level 30
  2:40 → 1:15, the longest 17:30 → 6:40. SQUISHDOKU.md "Shorter clocks"; levels.test.js, the differential test (82,252
  cases) and squishdoku-test `flow` pass.

## The creatures as the design's Characters & Animations V7 has them: in the code, not measured on the phone yet (2026-12-07, branch `unity-v7-characters`)

The user (2026-12-07): "take all the characters and animations v7 and put them into the game repository" (picked: the rig
and the Characters screen, on top of round 4, the user builds and measures on the A15). Branch `unity-v7-characters`, from
`unity-a15-performance-round-4` (15ba5fca).

- **The rig.** Unity's compiled rig came from the Nov 13 prototype zip with the yard zip's rig (rive-rig v1117b) over it;
  none of the design's work since Nov 17 was in it. `webgame/design-rig/` (README there) holds the 7 rig files the design
  project has changed since (rive-rig v1207c, rive-generic v1207h, mittens-moves v1207c, pet-anims, pet-defs, pet2-defs,
  whip-spin; every other rig file and all the creatures' art compared byte for byte: the same); `webgame/build.mjs` lays it
  over both zips (`lib/prototype.mjs` `DESIGN_RIG`). One `webgame/patches.mjs` patch moved: the ellipse patch's
  `toD(ellAx(` count 7 -> 8 (the paw fade draws a paw's shine the same way); the other 24 rig patches still match. Then
  `jsc.mjs` (Gen: the 7 scripts + the host changed, the other 106 byte for byte the same) and `bundle.mjs` (scripts.bytes;
  files.bytes the same). What it brings: the Pet Shop paws fading through the body edge, ears sliding out from behind the
  head, tails fading, feet under the body, the outline fixes, every creature's paws 2 closer, the arm extensions 3 further
  from the shoulder and shown only in the pokes / baths (not Rubber duck, Blow bubbles, Sauna) / house stand fidgets (not
  the 3rd), the yawn's arms out and a little up, every creature's new Look around (below), Dunkie's bite staying open.
- **The Characters screen** (`tools/unity/rig/native-host.js` `movesOf`, compiled into Gen): V7's tabs: Bathing with the
  house bathroom's moves (21), the beach / water moves in their own Beach tab (12), no House Kitchen / Play / Games / Stage
  & club tabs (those moves still play in MY HOUSE). Mittens: 124 moves in 13 groups.
- **Look around for every creature (2026-12-07, the design's v1207c):** the user: 'the look around updated animation, I see
  that it was not updated for all the characters', then on Mittens 'look at the body and the hands' (too still next to Look
  left and right). Only the 11 Pet Shop creatures had the new one; the other 107 played the old full-body turn. Now everyone
  plays the same curious look round (mittens-moves.js `around()`, registered as the shared `look`; rive-rig.js's copy is the
  same timeline), the body and paws following the head (chest twist 0.22, body turn 0.2, a bend, the look-side paw round the
  body, the arms trailing). Marina / Sugarplum / Pixie turn the head less (rive-generic.js `LOOKYAW`: their face art shows a
  hard edge when the head turns). New parity scenario `look` (the whole move).
  - parity: all 118 x look, intro, moves: 13,920 / 13,924 snapshots the same markup as the JS; the other 4 are the known
    outline points (seaturtle, toco; worst 0.017 % of the pixels). Run it in chunks of ~30 creatures on an 8 GB box: a
    whole-roster run's C# side was stopped twice around the 50th run (no error printed; the box near its memory - stop the
    idle compiler server first: `dotnet build-server shutdown`).
  - PC costs, Look around, every creature, before (the Pet Shop's head-only one, the old full turn for the rest) -> after
    (look 3): **layers a frame 8.34 -> 8.40** on average, no creature's worst frame higher (Leo 12.5 -> 13.5 on average,
    the paw tucked behind the body edge fades through it for longer; Chilla / Clover / Mimi ~1 fewer); **garbage a frame
    median 247 -> 248 KB** (`allocall look`; Pitaya 1,184 -> 1,267, Corny 833 -> 875, Maki 2,172 -> 2,122, the rest
    within a few KB). So nothing for the A15 to watch beyond the to-do below.
- **Avo's arms turn with her like Mittens' (2026-12-07, the design's v1207g, then v1207h for Look around):** the user, on the fruits' look moves: 'only
  avocado had the issue' ('far paw slides onto her skin'); v1207f held that paw still - 'now her arms are not moving at all,
  compare her to Mittens'. (A paws-at-the-sides change for every generic rig was tried and reverted: 'the before was
  better'.) Avo's paws ride on the front of her body (zv 22, the others' 5). rive-generic mitArm, Avo only (`I.av`): the near
  paw's depth goes 30 back as she turns (from ~5 deg, full by ~9: drawn behind her, out at her edge like Mittens' tucked
  paw), the far paw comes round in front 40 % as far in; the full 3D turn back by ~60 deg (spins). Parity scenario `looklr`
  (idle_look) added.
  - parity: all 118 x look, looklr, moves on v1207f: 12,979 / 12,980 (Pixie: one outline point, 0.000 %); v1207g: Avo x
    all 17 scenarios 787 / 787, 10 other generic creatures x look, looklr, moves 1,100 / 1,100.
  - Avo's costs, before (v1207c) -> after (PC, look 3): Look left and right 4.93 -> 4.94 layers a frame, Look around 4.94 ->
    4.98, dance 3.34 -> 3.34; garbage 375.0 / 376.6 / 415.5 KB a frame, unchanged.
  - v1207h (the user: 'in the look around animation avo's hands are literally not moving at all'): her paws moved ~6 px in
    400 in Look around (Mittens' ~14): they turned only with her body (~11 deg; twist turns this rig's body 12 deg a unit).
    Now they also turn with the twist at 40 deg a unit like his, and the far paw's sideways move is eased to at most ~8
    (8 tanh(d / 8)) instead of cut to 40 %: ~25 px in both look moves. Parity: Avo x 17 scenarios 787 / 787, 10 other
    generic creatures 1,100 / 1,100. Avo's layers a frame: Look around 4.98 -> 4.95, Look left and right 4.94, dance 3.34;
    garbage unchanged.
- **Checked off the phone (2026-12-07):** `node tools/unity/rig-test/run.mjs` on every roster creature (118) x moves,
  touch, idle: 12,742 / 12,744 snapshots the same markup as the JS; the other two are outline points on a straight edge
  (seaturtle, toco: 0.015 / 0.017 % of the pixels), none over the 0.5 % line. Mittens, Duchess, Biscuit, Frybo, Dunkie,
  Lumi x all 15 scenarios: 4,320 / 4,320 the same. (.NET 8 came from Ubuntu's apt here; nuget.org is off in the cloud
  sessions, so restore with an empty local source.)
- **What it costs, PC (this cloud box, look 3, 1 run each; the A15 is ~7x slower):**
  - garbage a frame, dance (`rig-test -- allocall`): the roster's median 272 -> 288 KB; only **Dunkie 210 -> 453 KB** and
    **Frybo 162 -> 365 KB** grew (both now mid-roster; Maki is 2.1 MB). `jsalloc` (a JSC_PROF=1 Gen): Frybo's round fries
    (rive-generic.js `ring` in the fries' draw, line ~4737 of the web build: ~85 points a fry a frame for its hull, 214 KB),
    Dunkie's bite (lines ~4327-4347: its edge points, hulls and occluders, ~240 KB).
  - the rig's step alone: Frybo 0.62 -> 1.30 ms, Dunkie 0.95 -> 1.56 ms; Mittens, Duchess, Bao, Maki within the noise.
  - **layers a frame** (new: `rig-test -- layers [move] [keys]`, `LAYERS_AT=N` lists why each one is a layer): the Pet Shop
    creatures with standing ears +4 (Mittens 14.4 -> 18.4, Duchess 13.9 -> 17.9, Poppy 9.1 -> 13.3, Truffle 17.1 -> 21.9 in
    Look around): each ear and its shading group are masked by the head shape (`earSlide`), every frame; Dunkie +3 (his
    bite's mask and two clip groups); the generic rigs +0.1 (a paw fading through the body edge, a few frames). The rest
    the same.
- [ ] **To do (the user, on the PC with the A15): build the release APK from this branch and measure** (OPTIMIZATION.md
  section 2): `bash tools/unity/perf/alltours.sh v7 screens house` (Characters with MOVES, the menu, MY HOUSE), plus the
  Characters screen on Mittens, Dunkie and Frybo, then `node tools/unity/perf/compare.mjs --before out/tour-<APK 71's
  runs>.log --after out/tour-v7-*.log`. Watch: GPU work on Characters / the menu (the ear masks), the main thread's
  "waiting for the step" and the GC count with Dunkie or Frybo on screen. If a number is off: the ear masks could be
  left off while an ear's root is fully clear of the head (a rig patch, checked pixel for pixel), Frybo's fries could
  reuse their points (a patch, checked byte for byte with `--test` Gens).
- Also not looked at in the Unity Editor.

## Slide & Splash, the user's version: in the code (2026-12-07/08, branch `claude/clever-johnson-caz58a`, merged into develop; rounds 3-5 merged 2026-12-08)

The game the user shaped in a play-test copy (lanes, the start in the sky, the landing by speed: the splash in the pool
under 80, drops on the screen at 80-89, the free fall and the wave at 90+, the two pool friends thrown at 100+; no arm
tubes on any creature). What it is and how it's made: `webgame/README.md`, "Slide & Splash, the user's version". In
Unity it is `Creatures/Js/Gen/S_yg_slide_js.cs` (jsc.mjs; the only generated file that changed), plus:
- its falling layer is a `.yg-crl` layer, so `YardScreen.DrawStage` draws it; with no WebAudio its beeps play the named
  clips (whoosh, pop, boing);
- its two lane arrows (a `.ygs-pad` on the stage, which Unity doesn't draw) are read by yard-host.js (`ui().pad`, found
  among the stage's own children, not with a per-frame search) and drawn by `YardGameArt.Pad` at the stage's left and
  right edges, halfway up; a press is `pad:i` in `YardScreen.GameInput` (`YardJs.PadPress`, the button's pointerdown).
  `Gen/S_yard_host_js.cs` regenerated with them;
- PerfLab `slidekmh=N` (measuring only): the ride held at N km/h (`YardJs.HoldSpeed`), and
  `tools/unity/perf/tours/yard-slide-end.txt` rides to the landing.

Checked off Unity (`dotnet run -c Release --project tools/unity/yard-test -- slideend <km/h> [dir]`): at 60, 72, 85,
95 and 105 km/h the ending plays to its results card with no host errors. The free fall comes at 95 and 105, TIDAL WAVE
at 105. Up to 5 creatures on the stage (you and 4 friends), 2-3 SVG layers, nothing on the stage that Unity skips but
the HUD's own divs and the arrows' pad (drawn by Unity itself). The arrows: 2 while you ride, right then left then
left moves the rider 0 -> 0.66 -> 0 -> -0.66; drawn as Unity draws them at the edges. The Unity scripts touched compile
against Unity 2021.3's reference assemblies (only the known PerfLog / Handheld / BakedCache errors). Drawn as Unity draws it (`slideend` with a dir), the 105 free fall shows the creature among the
clouds, paws up by the face, as in the browser. The realm's work per frame on a PC (warm, against the game before): ride avg 2.0 ms / p95 3.6 ms
(before 2.3 / 3.6), landing at 105 avg 8.3 / p95 8.8 ms (before 6.5 / 8.2; a longer, busier landing). The ride's
layers hold about twice the markup (195K + 75K chars, before 89K + 37K: the sky, the clouds, the wider chute), with
3 + 13 tags changing a frame (before 2 + 31).
Since: the chute wider with taller walls; the camera no longer slides sideways with the lane you're in (the ride framed
a little right and lower so the rider clears the left arrow and the title in the edge lanes); the speed meter back, bottom
left (an SVG gauge in the HUD group, redrawn only when the rounded speed changes): `S_yg_slide_js.cs` again.
Then (2026-12-08) round 4: the chute 15% wider again, the ride 3 km (the end tour's waits doubled), new art for what's on the
slide (all in the chute's plane), ramps 1-3 lanes + a log after each, boosts that stay + a 1 s nitro (its streaks a path in the
front layer's speed group, only during that second), the end arrows, and in the landing the water level drop (90+ / 100+)
and the grass friends' panic run at 100+. Unity's own code unchanged: `S_yg_slide_js.cs` again.
The realm's work per frame on a PC (yard-test `slideend 105`, warm, 3 runs alternating with the version before): ride avg
2.1-2.5 ms (before 2.1-2.8), the 105 landing avg 5.7-6.0 ms, max 73-96 (before 10.4-11.6, max 435-524). The A15's drawing
of the wider chute, the new art and the nitro streaks is not measured yet (same tours as above).
Then (2026-12-08) round 5: the ramps 20% bigger and taller (the hop over the log higher); the speed no longer pulled
back to the slide's pace after the first stretch (a hit leaves you as slow as it made you, never under 30); every puddle /
strip picked up (the frame's whole sweep checked, the next row at least 1150 px after a log); the end's arrows run to the
chute's edge (no striped lip) and the lip's front no longer covers the rider; at 90+ everyone looks up-left (head tilted)
where the rider now falls from; at 100+ the grass friends run off before the landing and come back after the water, their
rigs held still (`sqHold`) while they're off the screen. Unity's own code unchanged: `S_yg_slide_js.cs` again.
The yard test now warms through a landing too (the landing's .NET compiling had been a 450-600 ms frame inside the
numbers), pins the four pool friends (`YARD_FRIENDS`; they are drawn at random as you leave the slide, after a ride that
uses a different count of random numbers in each build, and they are most of the landing's cost), and prints the
slowest frame's GC / compile share and each phase's time and allocation a frame.
The realm's work per frame on a PC (yard-test `slideend`, warm, the same 4 friends, 2 runs each alternating with round 4):
ride avg 0.9-1.4 ms in both; the landing avg at 72: 5.83-5.89 ms (before 5.86-6.28), 85: 5.65-6.03 (5.93-6.05),
95: 5.87-6.17 (5.82-5.98), 105: 5.64-7.19 (5.39-6.70), the slowest frames 76-105 ms in both (.NET GC pauses, which
the phone's Unity GC doesn't share). With the rigs held off the screen the 105 pool phase allocates 1156 KB a frame
(1469 before the hold).
Merged with `develop` (2026-12-08: the V7 characters, Ping-Pong) and checked again on the merged tree: the web build and
its smoke test pass; jsc.mjs and bundle.mjs give back exactly the committed files (the slide's code compiled the same with
the V7 rig); the slide's landing in the built menu page (over http: the V7 creatures fetch their art) draws the four V7
friends, no arm tubes, the look up-left and the run-off at 105; Unity's yard test plays 72 / 85 / 95 / 105 to their cards,
the same allocation a frame as before the merge (72: 1684 / 1413 KB, before 1682 / 1411), the times within run-to-run noise.

**Left: the A15 numbers (CLAUDE.md).** No phone was reachable from the session. Build the release APK, then:
`bash tools/unity/perf/tour.sh tours/y-slide.txt slide-after` (the ride, against the last APK's `slide-before`) and
`tour.sh tours/yard-slide-end.txt s105 slidekmh=105`, `s85 slidekmh=85`, `s72 slidekmh=72` (the landings); plus
`lab.sh` for the GPU work and memory. Watch the 105 landing (the wave, the 4 friends, the two
pool friends drawn up to 430 of the stage's 360 units tall as they hit the screen, the drops on the screen) and the
first seconds of the ride (the sky): fix whatever goes past the budget in OPTIMIZATION.md.

## Squish Hop: quick hops when tapped ahead, a slower win joy, the fail card keeps crying (2026-12-05, branch `hop-jump-timing`)

Merged into `develop` 2026-12-05. A hop tapped ahead (queued, or within 120 ms of the last landing) takes 200 ms with a
short wind-up (`HopLevel` QUICK_LEG_MS / QUICK_WIND); single hops 270 ms, the boing 195. The win's joy runs 1800 ms (was
1150). The fail card's crier no longer goes back to a plain face between sobs: `tools/rig/result.html` makes `resSob`
(the sob without its closing rest), played by `SadBodyItem`. Checked off-Unity only (a 30 s cry: plain face 1.1-1.5 s a
loop -> 0; 28 hops tapped every 150 ms: 10.0 -> 6.1 s); the generated `S_hop_stage_js.cs` / `S_result_states_js.cs` were
made again with round 4's `jsc.mjs` at the merge.
- [ ] **Seen on the phone, and A15 numbers** (`OPTIMIZATION.md`): not yet.

## Loading screens: the last card turns last, the vault's coin walks with the loading (2026-12-05, branch `loaders-flip-and-walk`)

The user (2026-12-05), on the PC build:
- **Characters ("Gathering your squad")**: "the last card (the card that stays in the middle) flips before the other
  cards finish to go left right and flip". The middle card turned over at 860 ms, before the two on its right. Now
  it's the deck's last card: dealt after the four outer ones, at once and whole, since it's the deck's top card in the same
  box. It turns over once the last outer card has finished turning (1510 to 1960 ms after the deal starts). The cards
  then rest 190 ms face up, as before, and fly off at 2150 ms (was 1900). `CharactersModel.Deal`.
- **The treasure vault ("To the treasure vault")**: the coin's progress should follow the screen's loading, play the
  regular animation when the loading is fast, and not "jump really fast to the end" for its last half. It used to
  creep toward 90 % over 5.2 s, ease out, so by the 1.6 s the smash was ready at the earliest it was ~60 % of the
  way, then ran the last 40 % in 260 ms. Now it walks Home to the X in 1860 ms when the smash is ready in time. It
  speeds up over the first 15 %, keeps an even pace, and slows over the last 15 %. Meanwhile it may only go as far as
  the loading allows: half the way with nothing in, ~80 % with the smash drawn but no server answer yet, creeping a
  little while it waits. It slows smoothly into that point and walks on at its own pace once ready. "Ready" is now
  the smash drawn under the vault AND the server's answer in (`ChestOpening.Loaded`; it was the smash's `OnShown`,
  two frames after it was made). An answer later than 10 s isn't waited for (the smash holds the first tap, as
  before). The coin moves on the frames, at most a 34 ms step a frame, so a slow frame doesn't jump it. The map is
  drawn again only when a trail dot appears, not every frame of the walk. `shop-test vaultwalk` checks it.
- **The Shop's loading screen**: "the same thing", the chests' pictures "not highly detailed", and the chests 7 %
  bigger. A chest now pops no sooner than 110 ms after the one before (the regular pace; it was 60 ms), so a fast
  Shop plays the regular animation and the last ones never rush in. Chests are `Bigger` = 1.07x. Their 12
  pictures (`Shop/img/gc/{pet,fruit,snack}-*-grow`) get the `chest-art-quality` branch's import settings: their own
  size, trilinear, RGBA32 on PC, ASTC 4x4 on Android. Those `.meta` files are byte for byte the ones on that branch,
  so the two merge cleanly. Its `ProjectSetup` rule covers the rest of `Resources/Shop/`.
- Checked off Unity: `pages-test deal` (the deal frame by frame), `shop-test vaultwalk` (ready fast: at the X at 1888
  ms, done at 2560; answer at 3.2 s: waits at ~75 %, at the X at 3824; a 300 ms frame: a 34 ms step; never ready:
  ~81 % at 8 s), `loading-test screens` (the bigger chests fit their shelves), `loading-test alloc` (0 bytes a frame).
- [ ] **Measure on the A15** (`OPTIMIZATION.md`): the A15 wasn't connected on 2026-12-05. Shop opening, a chest
  opening (the vault), Characters' opening; expected no change (the vault does less a frame now).

## The Game Park's cards: only the poster, the whole card is the button (2026-12-04, branch `park-card-posters`)

The user (2026-12-04): no level and no white text on the park's cards; PLAY at the bottom right looked out of place, so
the whole card is clickable. `webgame/app/menu.js` showGames: the `.info` row (description, level pill) and the PLAY
button are gone; a card is its framed window (286 tall, was 318; the same middle), a tap anywhere on the middle card
plays it, and held it shrinks to .92 (`:active`, every button's press). Squish Time keeps its title row (its name). The
pill was baked into the Unity cards from a new player's record anyway ("Level 1 / 600" for everyone).
- Unity: `ParkModel` (no PLAY pieces; `HitTest` is the whole card; the card's press eased in .1s, out on its own .6s
  curve; `CardH` / `CardMt`), `MenuScreen.HandlePark` (a drag of 12 pu lets the press go: a swipe), art re-exported.
- `park-test`: Squish Time 0.002 % of pixels at rest, the four posters 0.21-0.25 % (was <0.005 %): Chrome's full-page
  screenshot draws the slid-in card ~0.1-0.2 px lower than Chrome's own cut of it, which Unity matches exactly (it
  depends on the card's height and place, not on Unity). `bridge.mjs`: 49/49.
- A15, release APKs from the same copy, develop vs this, back to back (park, Squishdoku in the middle): 59-60 fps both,
  p95 16.7-16.8 ms both, GPU work 8.9-9.9 vs 9.1-9.2 ms, PSS 0.89-0.95 vs 0.94-0.98 GB (run-to-run spread), GL
  mtrack 338-346 vs 348-349 MB. Hold + release on the phone: the card shrinks, the game's hub opens.
- Found: on develop the menu's weather is snowy on the A15 (December's rule), though config/weather says sunny only;
  the chest-art build of 2026-12-04 02:03 (other unmerged work in it) showed sunny. Not looked into.

## The chests' and the Shop's pictures at full quality (2026-12-04, branch `chest-art-quality`)

The user: the chests looked "as if it's medium settings". `Resources/Shop/`, `Resources/Chests/` and `Resources/Screens/`
(395 pictures) had no import rule, so Unity resized them to powers of two (chest art squeezed or stretched: the Shop
drew the chest tiles 1.56x and the chest cards 1.2x too tall), capped the 2340 x 1080 vault rooms and the wood
backdrop at 2048 x 1024, and stored them as ETC on Android. Now they're imported as Stack/art is (own size, mipmapped
but the screen-sized ones, ASTC 4x4 on Android): `Editor/ProjectSetup.cs` and the 395 `.meta` files.

A15, the same code with and without it (round 3 + the start-up change, APK 54's), two runs each:

| | before | after |
|---|---|---|
| Shop storefront | 59 fps, p95 16.7, GPU work 1.2 ms, 867 MB (GL 261) | 59 fps, p95 16.7, 1.3 ms, 867 MB (GL 263) |
| Chests tab / a chest's sheet | 60 / 60 fps | 60 / 60 fps |
| the smash screen opening (worst frame) | 367, 417 ms | 416, 417 ms |
| pictures in memory (`texdump`, Shop) | 36 MB | 48 MB |
| APK | 341 MB | 398 MB |

**The smashed chest is smaller** (the user, same day: "decrease the size of the chests in the chest vault by 15%", then
"make it smaller by 8% more"): `ChestEngine.BIG` 1.5 → 1.5 × 0.85 × 0.92 = 1.173, still standing on the rug. On the
A15 it changed nothing measurable (the smash below is just as slow and as hungry at 1.5, 1.275 and 1.173).

**Found on the way, not fixed (both builds): the chest smash runs at 4-11 fps and its memory runs away.** Each hit
adds dents, cracks and holes to the chest's vector picture, redrawn every frame: `picture redraw (chest)` grows from
~7 ms to 40-90 ms a frame, the reveal plays at 3-6 fps, and the app's memory climbs from ~0.9 GB to 1.75-2.0 GB (GL
mtrack ~1 GB: render targets) over one Common chest. Android's low-memory killer closed the app in the foreground
once at the reveal (`am_proc_died ... fg TOP`). Tour: Shop → Chests → Paper Snack Bag → Open · 300 → 25 taps.

**The gems and the gem jar (2026-12-05, same branch).** The user, on a build without this branch: the Daily tab's chests
looked "stretched" taller and blurry (the power-of-two import above: this branch is the fix); the Gems tab's bigger
packs had their side gems cut off by the card; the gems' creatures must be only Pet Shop's and Snack Shack's, with
Jinni (the lamp) allowed only as an Easter egg in the $99.99 pack; the gem jar "doesn't look like a jar at all, and
there should be more gems inside it".
- Gems: `tools/unity/export-gems.mjs` (the v6 design's `gem()` from `squish-currency.js`, copied in since
  `tools/design-v6` is git-ignored) made `Shop/img/gem-1..7` (Dunkie, Prickle, Frybo, Waffles, Boba, Biscuit, Scoop;
  gem-0 stays Mittens, the currency's own picture) and `gem-jinni`. `ShopArt.Gem` cycles eight; `export-shop.mjs` no
  longer writes gems (it would bring back Jelli, Twinkle, Pip, Boo and Jinni).
- Packs (`ShopDeals.Pack`): a heap inside the card (`HEAP`: up to 3 in front, 2 over them, 1 on top; a pack shows
  max(`icons`, its place + 1) gems: 1-6), the gems chosen per place (`HEAP_GEMS`: Dunkie, a ring when half hidden, only
  in front), Jinni peeking from behind the top gem of the last pack.
- Jar (`ShopDeals.JarArt`): a gold screw lid with ridges, the glass lip, shoulders, a round glass body, shine; up to
  24 gems in staggered rows, as many as the jar is full. Drawn once with its card (clip paths only, no layers).
- Seen on the PC: `dotnet run -c Release --project tools/unity/shop-test -- render <dir> gems jar-100 jar-40 daily`
  (new: the Shop from the Unity code alone, to PNGs). Not yet on the A15 (unplugged 2026-12-05): measure the Gems tab
  (the tagged packs, Pouch and Treasure, are redrawn every frame for their rays; Treasure now has 4 gems, was 3) and
  the Deals tab.

## The Daily Spin's Collect: the coins fly into their counter (2026-12-04, branch `spin-collect-fly`; Unity only)

The user's ask: Collect on a coins or gems prize closes the card, and the prize flies from where the button was into
a counter at the top right (`Screens/Spin/SpinView.cs`, "Collect: the prize flies into its counter"). The card shrinks
and fades (180 ms), the counter drops in from above (the menu's wood pill, `HudArt.PillBody` / `PillDigits`, with the
menu's coin or gem picture, starting at the wallet before the prize: the host's profile), 5 to 10 coins or gems burst
out round the button, hover, and fly into it one after another on a curve; each landing counts the number up and bumps
the pill (the last one more), `coinShower` (gems: `sparkle`) as the first lands, `coin` as the last does; "+500" rises
under it; then (the user's second ask) it holds 0.9 s and goes back up off the screen. ~2.6 s in all. The Mystery Box
is as before (Open: the chest smash).
- Speed (`OPTIMIZATION.md`): the coins and the pill's coin are pictures shown as they are (`ScreenPiece.Picture`:
  nothing drawn); the pill and its number are drawn ahead, hidden, one a frame while the card is up; while counting,
  only the number is drawn again (once a landing); the sounds load 600 ms after the card's pop-in, not in its frame. No
  strings or markup made per frame.
- Measuring: PerfLab `spin=N` opens the Daily Spin at every start (offline, the wheel lands on slice N: 6 = 500
  coins, 7 = 50 gems); `spinfly=0` collects the old way, for an A/B on the same APK.
- Offline check: `dotnet run -c Release --project tools/unity/screens-test -- render <dir> scr-spin <ms> 1000:216:189
  7400:416:258` (Collect at 7.4 s; `scr-spin-gems` for the 50 gems).
- A15 (release APK, 2026-12-04 03:25; same APK, `spinfly=0` = before, run alternately, thermal status 0): the 4.3 s
  from Collect: 60 fps, p95 16.7-16.8 ms, worst 17 ms, before and after (gems the same); GPU work 4.9-5.0 ms a frame
  both, at most 7.0-7.5 after vs 6.8-7.0 before (gems 8.1); memory 1.02-1.08 GB after vs 1.03-1.05 before (noise). The
  card's pop-in has one 33 ms frame before and after (not this). The first build loaded the sounds in that frame
  (12 ms of a 50 ms frame): now 600 ms later.
- [ ] **The user to see it on the phone** (`Desktop/SquishSquad-unity-spin-collect.apk`; with PerfLab `spin=6` in
  perflab.txt the Daily Spin shows at every start). Merged into `develop` 2026-12-05.

## The creature cards: the designer's "Shiny Collector" cards (2026-12-04, branch `creature-cards-v3`)

Merged into `develop` 2026-12-05. On the way `ScreenPiece.Clip` became round 3's (x, y, w, h, corner radius): the
cards' (x0, y0, x1, y1) + `ClipRadius` went, and the reveal's shine band passes (x, y, w, h, r).

The user: "use this for the new card designs, replace the current ones ... delete the old ones entirely". The hand-off
(`squish-squad-creature-cards.zip`) is in `tools/cards` (`README.md` there): the designer's generator, spec, fonts and
art. The old cards v6 (`cards4`) are gone from Unity: `Resources/Chests/card/` (frames, backgrounds, names) and
`cards4.json` deleted, the Characters row's, its locked look's and its loading deal's pictures redrawn.
- **Where:** the Characters row (owned and locked), "Gathering your squad"'s dealt cards, Chest Smash's reveal card and
  the unlock's ring of copies. `node tools/unity/export-creature-cards.mjs` makes every picture (PNG bytes, 256 colours);
  `export-pages.mjs` calls it for the Characters page; `export-chest.mjs` makes only the looks now (`Chests/looks.json`).
- **Not the designer's:** the 8 groups the hand-off didn't draw (Ocean, Forest, Sky, Dreamland, Bakery, Spooky and the
  two hero groups) got a scene and a medallion in the same style (`creature-cards.js` v3c: `sceneMore` / `emblemMore`);
  the locked card's padlock moved to the silhouette (the old corner is the new ribbon).
- **The reveal** is pieces drawn once and only moved: the card's picture, its sparkles' layer pulsing, the light band
  sliding under a rounded-rect clip (`ScreenPiece.Clip`, new). The old one redrew the whole card every frame (its
  creature's bob, which is gone: the creature is in the picture).
- **A15, release APKs built from develop 1ad32fe4 with and without this (2026-12-04):**
  - The APK is 428 → 415 MB.
  - Characters: 59–60 → 60 fps, p95 16.7–16.8 both, GPU work 5.6 → 5.5 ms/frame, PSS 1.10 → 1.01 GB.
  - Chest Smash: the same in both. Smashing runs at 3–16 fps, and memory climbs 0.9–1.0 → 1.8–2.2 GB while smashing
    (GL mtrack to 1.0–1.3 GB). Android killed the app as the reveal opened in 3 of 5 runs: the baseline's Common chest,
    and a Rare and an Epic chest with the new cards.
  - A Common reveal with the new card ran at 4 fps. Over its 11 s, vlog showed 39 whole-screen renders (2340 x 1080,
    1,357 fills, 63 layers, ~155 ms each): the chest scene behind it, drawn again every frame. The card itself is one
    725 x 996 render (its glow, 55 ms) at the start, and nothing after. **The chest smash's per-frame redraw and its
    memory are the next fix** (see the chest-art-quality notes); until then rare and better reveals rarely show on the
    A15.
- **Still on the old cards:** the React Native app's own pages (`webgame/app/menu.js` Characters, the chest page
  `tools/chest/host.html` / `android/.../chest/host.html`), so `pages-test` / `shop-test` comparisons now differ in the
  cards. The deck's gold card back is unchanged.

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

## The basketball yard games: in the code (2026-12-07, branch `claude/beautiful-noether-yjfrey`, merged into develop)

The Basketball Hoop opens three yard games (webgame/README.md "The basketball yard games"): Hoop Shot v4 (6 spots, a
walk to the next one every 3 baskets), Bounce Dunk and Hoop Climb (coins, no stars). In Unity:
- the two new games are compiled with the others (`jsc.mjs` YARD_SCRIPTS: `S_yg_dunk_js.cs`, `S_yg_climb_js.cs`), and
  drawn as moving pictures (YardSprites) like Bounce Up and Slide & Splash: their world slides under a camera;
- `HouseYard`: the hoop opens hoop, dunk and climb (`Sibs`), the toast names all three, all three get NEW;
- the Yard Games page has nine cards (`export-yardpage.mjs` re-run: Resources/Yard/page);
- the results card leaves the stars row out when the game has none (yard-host.js `stars: -1`, YardGameArt);
- a stage layer's own CSS transform and opacity are applied (yard-host.js `layer`, YardScreen `LayerFx` / `LayerPlace`): Hoop Shot
  v4's walk slid and faded its two courts this way (no game does since v5, below; it stays for any layer that has one);
  layers are named by their element, so a layer put in or taken out doesn't redraw the others, and a layer gone takes
  its pieces with it.
- **Hoop Shot v5's walk is one camera move** (the user, 2026-12-07: "the map just fades away which is weird, it needs to
  be seamless like a movie scene"): the yard is drawn again from the camera every frame of the walk (~1-1.4 s), its
  `<svg>` with the class `yg-cam` meanwhile. A shifted / scaled picture can't stand in for it (the camera circles the
  hoop: near things move much more than far ones; a picture made 1 deg back is 6 px of 780 off at its edges, 12 for 2
  deg), so YardScreen draws such a layer whole each frame as one piece of its own (`CamLayer`: not in runs, which would
  all be new each frame and wait on the live stage for ever), at half the px, and the game draws its lighter yard
  meanwhile (`YardJs.CamLite` → yard-host.js `open(id, key, lite)` → `YardGames.camLite` → yg-hoop.js `drawCourt(sv, lo)`).
  When the camera stops the yard is drawn as before (its runs, in tiles on the live stage); the camera's last picture
  stays till they're all there, then fades out over them in 8 frames (`CamAfter`). PerfLab `camlite=0`: the whole yard at
  the stage's px every frame, to compare. The yard has no layers left while it moves (each cloud one path at 0.9, the roof
  outlines and line groups with stroke-opacity, the rack balls' seams `fill: none`), and the still one 2 (the grain and the
  oil stain's blur) where it had 14; the flower beds 5 shapes each, not 14. Measured here (yard-test `camtime lite|full`,
  this machine's CPU, not the phone's): a walk frame's yard is 416 fills, 0 layers, 1095 x 505 px (lite) / 727 fills, 2
  layers, 2190 x 1011 (full); the realm's frame ~2.4 ms still, ~4-6 ms walking (the yard drawn in JS); reading the markup
  ~0.7 ms (main thread), its parse ~0.8 ms and scene ~4-5 ms (on a worker on the phone, UiPiece's later drawing).
  **Not measured on the A15** (no phone here): `tools/unity/perf/lab.sh` on a Hoop Shot walk, with and without
  `camlite=0`; the walk's frames are what to look at (frame time p95, GPU work, the rig thread).
  With develop's staged drawing (merged 2026-12-07): a moved layer's runs go through the same `Draw` / live stage
  (`PieceStage.Put1` for a big run), drawn wide when the layer is moved (`RunPiece.Wide`), placed by `LayerPlace`.
- the Bounce Dunk picture (its card and intro) without the upper arms joining the raised paws to the body (the user,
  2026-12-07): a pose channel `noArm` in the rig (webgame/patches.mjs, rive-rig.js: `E.armT` not drawn), set in the
  poster's pose (yg-dunk.js) and so in yardpage.json's slot, which Unity's poster creature gets as an Ext channel.
  The same for Hoop Shot's and Hoop Climb's pictures (the user, later that day: "remove the arm extensions from hoop
  shoot and hoop climb images as well"): `noArm: 1` in Hoop Shot's poster pose (yg-intros.js, by a patch) and Hoop
  Climb's (yg-climb.js); yardpage.json re-exported (only those two slots changed).
- **Hoop Shot v6: tap when the target is green, no aiming** (the user, 2026-12-08: "maybe we change it to a target moving
  ... when it's the right place to hit to get the hoop it turns green and the hoop continues to go so you continue to do
  shots ... instead of having to aim"). All in yg-hoop.js (`S_yg_hoop_js.cs` recompiled; no C# changed): a ring with
  four ticks slides across the hoop at the rim's height, green while a tap's throw goes in; the slingshot band and the
  dotted path are gone. Each frame it's within 0.5 m of the hoop's middle, the throw a tap would make is simulated till
  its outcome is known (in, the ground or 2.4 s; the old aiming simulated the whole 3.2 s each frame of a pull), and
  the ring's 4 shapes are drawn again (in the bg layer's moving run, with the held ball). Measured here (yard-test
  `tgtime`, 300 frames a row, this machine's CPU, noisy, two runs): the realm's frame 0.7-1.2 ms with the target sliding
  (its first row, still warming, 1.5-2.4), 0.7-1.3 held over the hoop (simulated every frame), 0.6-1.1 held 0.59 m off (not
  simulated); before (v5.1) 1.1-2.2 ms idle, 1.2-1.4 with a pull held: no difference here that stands out of the noise. **Not measured on the A15** (no phone here): `tools/unity/perf/lab.sh` on Hoop Shot in play.
Checked here: the scripts compile against Unity's reference assemblies (no new errors), `yard-test smoke` and `shots`
for hoop / dunk / climb. **Not measured on the A15 yet** (no phone here): build the release APK and run
`tools/unity/perf/lab.sh` on Bounce Dunk, Hoop Climb and a Hoop Shot walk; and look at them in the Editor.

**On the A15 (2026-12-08, merged into develop locally, release APK; `tools/unity/perf/tour.sh`, one run each):** Hoop
Shot v6 played by taps (18 taps, 17 baskets, two walks): the target slides and goes green, baskets score, the camera
walks to the next spot. Between walks 59-60 fps, p95 16.8 (the throw simulated each frame costs nothing seen). Each
walk: 2-3 slow frames of 50-100 ms (`yard: pictures` 26-81 ms with the rig step 20-25 ms on the same frames), its 2 s
at 45-49 fps. The step in all: 2177 frames shown, 43 missed, worst 117 ms. Before (develop's APK, v5 aiming, 4 throws,
no basket, so no walk): 59-60, 1 missed, worst 83. `camlite=0` (the whole yard each walk frame): one walk was ~10 slow
frames up to 117 ms, one at 132 ms of GPU, 4 s at 46 fps: the lighter yard is the better of the two, but the walk
still misses frames. **Open:** the walk's `yard: pictures` (the CamLayer drawn whole each frame) and the rig step
landing on the same frames. Yard Games page: Hoop Shot's and Bounce Dunk's cards show the cat with no upper arms.
Bounce Dunk and Hoop Climb not played on the phone here (played later that day: "Yard games: the HOW TO PLAY card,
PLAY AGAIN and PLAY" at the top).

## What each item opens, round 2: hoops, run lengths, trampoline boosts, beds and tubs (2026-12-13, branch `claude/eloquent-feynman-tmjvjm`, on develop)

The user: "hoop shot- unlocked by purchasing the gold basketball item; bounce dunk, hoop climb - regular hoop";
"Slide & Splash - ... in the game we will have an option to choose how long we want the sled run to be"; "Bounce Up -
the old one will have regular high boost added and the sports one will give us a major boost"; the beds 1 to 6 players
("the 1st bed unlocks then with 1 player only ... support max 6"); the tubs 1 to 6 in the bath, "more luxury (you can
take the designs from the tubs we buy)", and "the characters must be the same size" in the bath. This replaces parts of
the section below (Hoop Shot's Gold style, the length per slide). Checked off Unity with plain dotnet; **not run in
Unity or on the A15** (no phone here: no before / after numbers).

- **Hoops.** Hoop Shot opens with the Gold Hoop (YRD-126) only, and is always drawn gold (in `webgame/app/yg-hoop.js`
  since 2026-12-14, first hand-edited into `S_yg_hoop_js.cs` as `GOLD_ = true`; no options); Bounce Dunk and Hoop Climb with the regular hoop (YRD-102) only (`House/HouseYard.cs` Items and
  the name rules, `webgame/app/games.js` YARD_ITEMS / YARD_RE). Hoop Shot has no style picker any more.
- **Run lengths.** The slide styles stay looks only; the run is picked on its own row of the how-to sheet
  (`HouseYard.SlideRuns` / `Lens`): 1,500 m free with any slide, 2,300 m with Wooden, Gold or Rainbow, 3,100 m with Gold
  or Rainbow (a locked one greyed with a padlock, a tap says what to buy). The longest open is picked by default.
  `yard-host.js` lens() / len(i) (recompiled `S_yard_host_js.cs`) puts it in `ctx.G._len`; **hand-edited
  `S_yg_slide_js.cs`** reads `G._len` (14.4 units a metre; none: 43,200) in make and reset instead of the look: in the
  zip's `yg-slide.js`, `LEN = G._len || 43200`, then RS and SECT from it as before; the mow stripes to `44640 + 3000`.
  `YardJs.Lens` / `PickLen`, `YardScreen` ("len:i"), `YardGameArt` (option rows: styles, then lengths).
- **The choosing screen** (later the same day, the user: the style and distance choices don't belong on the how-to
  sheet, a screen of their own). The how-to sheet now has only the rules, PLAY and the best. On a game with choices
  (Slide & Splash: slide and run length; Bounce Up: trampoline) PLAY opens "Choose & go!": the poster dimmed, a card
  with a row of big tiles per choice (a swatch of the toy and its name; the distance with short / medium / long), the
  picked one gold with a tick, one not owned greyed with a padlock badge (a tap: what to buy, at the foot), GO at the
  bottom, the back orb (and Android back) to the sheet. `YardGameModel.Picking` / `Pick` / `Picker` ("go", "pback"),
  `YardScreen.GameInput`. yard-test `styleshots` draws the sheet and the choosing screen and checks their taps. Bounce Up's tiles show the trampolines' own
  Catalog drawings (2026-12-14, the user): `Resources/Yard/game/tramp-old.png` / `tramp-sport.png`, made by
  `tools/unity/yard-test/tramp-pics.mjs` from the draw host (`__house.variant`, as the Catalog's cards); the slides still
  show a colour swatch.
- **The two trampolines remodelled** (2026-12-14, the user: the old one rusty with holes in it, the sport one shiny,
  sturdy, clean and strong; the legs showing on top of the trampoline). `reno-plus32.js` (in `Resources/Rig/scripts.bytes`,
  compiled to `Gen/S_reno_plus32_js.cs`): `tramp32` builds by band. Patched Hand-Me-Down (junk): eight rusted legs (one
  short), a rusted frame, a faded patched and stained pad, a dull mat torn through in eight places. Round Sport: eight
  chrome legs on black feet, a chrome frame, a thick glossy blue pad, a black mat with a white target. The legs: the
  in-room split put every solid nearer than the bouncer's spot in the front layer, drawn over the pad, so the near legs
  showed on top (the old model too); they carry a depth bias (`zb`) now, and the holes one forward, with the mat. The
  catalog cards, the room and Bounce Up's choosing screen (tramp-pics.mjs) all show the new models. house-test:
  `pieceid <id>` (the compiled host's picture name, to compare with the JS's) and `ROOM_PUT` for `roompics`.
- **The slides' pictures on the choosing screen, and the Gold slide's roof gone** (2026-12-14, the user: the slides'
  real pictures instead of colours; "why the gold slide has sort of a house on top of it?"). Slide & Splash's tiles show
  `Resources/Yard/game/slide-wood / slide-gold / slide-rainbow.png` (the catalog drawings) and `slide-orange.png` (no
  catalog toy: the Gold slide tinted orange), by tramp-pics.mjs. The royal band's slide (YRD-124) had a pointed roof and a
  jewel over its platform; `slide32` in reno-plus32.js now gives it an open platform with gold rails and posts, and the Wooden and Rainbow the same rails (wood; white with pastel knobs) (the room,
  the catalog and the picture).
- **Bounce Up.** (First hand-edited into `S_yg_tramp_js.cs`; since 2026-12-14 patches in `webgame/patches.mjs`, `yg-tramp.js`.) A timed bounce's boost x BOOST and the top speed VCAP, set at
  start from the look: Old 1.25 / 24, Sport 2 / 30 (before: 1 / 24 for both). 15 s of good taps: Old 13.1 high,
  Sport 18.9.
- **Shh! Sleepover.** Open from the start (`House/HouseBedroom.cs` SleepoverOpen); the best Primary Bed owned, by price,
  sets how many sleep over (MaxPlayers: Foam Mattress 1, Pine 2, Queen 3, Canopy 4, Sleep Pod 5, Royal Canopy 6);
  `SleepScreen.Cap` / `SleepFlowView.Cap` stop the picks there, the full squad's toast names the next bed
  (NextBedText); buying a bigger bed says how many it fits now (`HouseShop`). The "Sleepover Ready" achievement still
  needs a bed bought (BedsBought). `SleepGame.MaxSquad` 6. Six: their own six places on the same bed
  (`SleepSquad.cs` QX6 / SpotF6 / SpotB6, each playing one of the five's places, Sty6), 70 px apart, a touch smaller;
  the quilt's top line 13 points / 12 stretches (the five's pictures again, QPic), `Resources/Sleep/pillows6.png`
  (six pillows, made from pillows.png), a sixth pillow colour (lavender: `SleepArt.PC[5]`, `fx-pillow-5.png`, Pc6).
  The bed is wider for six (the user: "increase the size of the bed to fit 6 players"): `Sleep/room6.jpg` is room.jpg
  with x 340..937 stretched to 310..987, the left of it 30 left, the right (the door's wall) 50 right; `SleepPlay` BX
  moves every place the same way (pieces keep their size), the quilt, the pillows and the lights over the bed are
  stretched with it (_zone / Mz), the door's own transforms by Md, the clips through BX. So the six are 79 apart at the
  five's size. On a 16:9 screen the door is cut a little more than before (the A15 is 20:9: whole).
  The quilt's top line no longer dips 5 px between two places when it's down (a zigzag along its white edge) and only
  3 px when they're under it (11 before). Alone (or the last one up): Solo() - bouncing, now and then a whirl, a slam on the mattress (feathers, the bed
  bounces), a swing, a pillow tossed up, a laugh. bedroom-test `play <dir> 0 mittens` / six keys draws it.
- **Bubble Scrub.** The best Primary Tub owned, by price (`House/HouseBath.cs` TubOf: Clawfoot 1, Bathtub 2, Egg 3,
  Onsen 4, Infinity Pool 5, Royal 6) sets how many a bath takes (`BathPlay.Tub` / Cap) and the tub drawn: six new
  front-view tubs after the catalog's (`tools/unity/bath-test/tubs.mjs` -> `Resources/Bath/tub-back-1..6` /
  `tub-front-1..6`, boxes in art.json and `BathArt.Boxes`), wider the more they hold (half width 262 .. 380). The room is
  still by renovation tier. Everyone in the water at the washed one's size, shoulder to shoulder (`BathPlay.Seats`); the
  taps and the thermometer move with the rim's left end; the rings, the waist water and the rim cut follow each tub's
  width and rim shape. `bath-test -- tubs <dir>` draws each tub full and checks it takes as many as it holds.
- **Checks:** house-test `games` (beds, tubs, hoops), yard-test `styles` / `plays` / `slideend 105` / `styleshots`,
  sleep-test `parity`, bath-test `tubs`, the scripts compiled against Unity 2021.3 (only the known 13 errors).

## The yard games' styles, the slide's lengths and the gold hoop: in the code (2026-12-13, branch `claude/eloquent-feynman-tmjvjm`, on develop)

The user: "slides you haven't bought show greyed with a padlock and what to buy. The best slide you own is picked by
default ... same for all the other yard games that you can choose the style in the game"; each slide its own length, the
dearest the longest; one more basketball hoop, "same item but with gold", and the gold hoop as a style in Hoop Shot.
Not run in Unity or on the A15 yet: checked off Unity with plain dotnet.

- **The gold hoop.** YRD-126 "Gilded Driveway Basketball Hoop" (short "Gold Hoop"): the driveway hoop at tier 4
  (lv 23, 6,800 coins), drawn gold by hoop8 for the royal band (`reno-plus32.js` in `Resources/Rig/scripts.bytes`,
  recompiled; `catalog.json`, `house-cat.json`, `shop.json`, `edit.json`, `webgame/data/game-config.json`). Like the
  Driveway Basketball Hoop (YRD-102) it opens Hoop Shot, Bounce Dunk and Hoop Climb (`HouseYard.Items`, games.js
  YARD_ITEMS; the user: any of a game's toys opens it).
- **Styles.** Three yard games have a style picker on their how-to sheet (`House/HouseYard.cs` Styles, best first):
  Slide & Splash (Rainbow / Gold / Wooden: YRD-125 / 124 / 123; and Orange, the slide the user shaped, which is no
  catalog toy: free to anyone with a slide, last), Bounce Up (Sport / Old: YRD-121 / 120) and Hoop Shot (Gold / Classic:
  YRD-126 / 102; Bounce Dunk and Hoop Climb have no styles). A game still opens with any of its toys; a style with its
  own (StyleLocks). `tools/unity/rig/yard-host.js` locks() takes them before open() (on the rig's thread, with the
  open), which picks the first owned style in that order each time, and ui() marks the others;
  `Games/Yard/View/YardGameArt.cs` greys them with a padlock, and a tap on one shows what to buy for 2.4 s at the
  frame's foot (`YardScreen` / `Note`) instead of picking it. The catalog sells each style on its own
  (`House/HouseShop.cs`: owning one slide no longer takes the others off sale; buying a style of a game already open
  says where to pick it).
- **The slide's lengths.** Rainbow 43,200 (as before: 3,000 m, about 2:07 unsteered), Gold 34,000 (2,361 m, 1:43),
  Wooden and Orange 25,000 (1,736 m, 1:12); the end ramp and the five sections scale with it. **Hand-edited in the
  compiled `Creatures/Js/Gen/S_yg_slide_js.cs`**: the zip's `yg-slide.js` isn't in the repo. Before jsc.mjs is run
  again from `yard-mini-games.zip`, make the same change in its `yg-slide.js`: `LEN`, `RS` and `SECT` from `const` to
  `let`, and a `setLen()` called right after make reads `look` and first thing in `reset()` (start reads the style
  again: one picked on the sheet):
  `LEN = look === 'rainbow' ? 43200 : look === 'gold' ? 34000 : 25000; RS = LEN - 370; SECT = [[0, 'meadow'], [7400, 'garden'], [16500, 'farm'], [26000, 'sprinkle'], [35000, 'final']].map(([s, n]) => [s * LEN / 43200, n]);`
  and the lawn's mow stripes (drawn once in make) to `43200 + 3000` rather than `LEN + 3000`. Otherwise the next
  compile silently puts every slide back to 43,200.
- **Hoop Shot's Gold.** Its options `[classic, gold]`; Gold draws the pole (its gradient), its base, the arm, the
  backboard's square and foot strip, the bracket and the rim in gold. **Hand-edited in
  `Creatures/Js/Gen/S_yg_hoop_js.cs`** (`GOLD_`, set as the game is made) for the same reason; in the zip's
  `yg-hoop.js` the same colours behind `ctx.G._opt === 'gold'`.
- **Checks:** `dotnet run -c Release --project tools/unity/yard-test -- styles` (the picks, the locks, each slide's
  length, a style picked on the sheet before PLAY, each run finishes, the hoop drawn gold only in Gold), `-- plays`,
  `-- slideend 105` and `-- styleshots <dir>` (the sheets drawn as Unity draws them); `node
  tools/unity/house/draw-check.mjs`; `node tools/unity/rig-test/house.mjs`; every script in `unity/Assets/Scripts`
  compiled against Unity 2021.3's reference assemblies (only the known PerfLog / Handheld / BakedCache errors). The
  test tools need the web build's files: with no zips here, unpack `Resources/Rig/files.bytes` (gzip of JSON
  { path: text }) into `webgame/test/out/unity-webgame` first.
- **Left:** the A15 numbers (`tools/unity/perf/lab.sh`); with `yardall=1` (the perf tours) every style is open too and the best
  picked, so the tours ride Rainbow, 43,200 long as before; yard-test's `slideend` hands over no locks, so it rides Orange, now 25,000 (its numbers above
  were at 43,200); the web app (`webgame/app/games.js`) still opens every style.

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
  `Resources/Sleep/mode-regular|blitz.png`) -> PICK A DIFFICULTY (regular) / BLITZ -> the night's card -> the game ->
  its result (since 2026-12-03: three difficulties, no nights to unlock; Blitz runs through the ten nights, below). Rewards (`Games/Sleep/SleepRewards.cs`, a first tuning): a night gives each
  squishy that played energy by its stars and difficulty (`HouseCreatures.RaiseNeed(key, "e", ...)`); Blitz pays a
  coin per 50 points (5..500) into the wallet (`HouseScreen.Earn`, set by `Menu/MenuScreen.cs`: `CribCoins` online,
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
  hunger falls 7 an hour, energy 6, clean 4.5 (from the save's `nt`, at most 3 days); in the house they still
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

### Shh! Sleepover: three difficulties, and Blitz through the ten nights (2026-12-03, branch `claude/blissful-noether-kapl0z`)

The user's request (2026-12-02/03): ten nights on each of easy, medium and hard was too much. Regular mode is EASY /
MEDIUM / HARD only, each one night of its own (no grid, nothing to unlock); the ten nights' twists move to Blitz as
"gates": a night is passed when its bar is full, and before the next one a pop-up shows its new twist with a picture;
the speed steps up too (easy for nights 1-3, medium 4-7, hard 8-10, then a little faster every night). Not run in Unity
or on the A15 yet (as the rest of the bedroom's games, above).

- **Regular** (`SleepLevels.Regular(SleepDiff)`, `SleepFlowView` section 4): PICK A DIFFICULTY, three tiles (green,
  gold, red) with their best stars, what the night has, its sleep and coins for three stars (from `SleepRewards`). Easy
  is Lights Out with the cat (the prototype's night 2), medium adds the walker (night 3), hard adds Mama coming back
  (night 5); each at its difficulty's speed (`SleepLevels.Diffs`, unchanged). The night's card is a picture pop-up
  (below: easy the basics, medium the walker, hard the come-back) with what three stars bring as two chips; the result
  has BACK / AGAIN / HARDER (with stars, below hard). Rewards unchanged (sleep +75 / +86 / +98 and
  coins 0 / 20 / 30 for three stars). The record (`sleepover.v1`): `r` the best stars by difficulty, `d` the last one
  played, `b` Blitz's best points, `n` its furthest night, `p` the squad; the old `s`, `s0`, `s2` are dropped (the nights
  are gone).
- **Blitz** (`SleepLevels.BlitzNight(n)`, `SleepGame.NextNight`, `SleepFlowView` section 5): 3 hearts for the whole run,
  no clock; night n is the prototype's night n at easy (1-3), medium (4-7) or hard (8-10); past 10, Pillow Riot at hard
  x0.92 a night faster (Mama's steps, the handle, the gaps, the alarm's fuse; floors keep it playable). A full bar:
  "NIGHT n DONE!", then the gate's pop-up (the game waits, HUD hidden; below), its chips the points so far and the speed
  step when it changes ("MEDIUM now"), GO!. GO
  puts the squad back in bed, keeps hearts and points, and the next night starts; Back there ends the run and pays its
  points so far (Back during a night still drops the run, as in regular mode). The run's first card is night 1's pop-up
  (BACK / PLAY). Points: 10 a point of the party bar, banked each night (a full night is 1000). Coins: a coin per 50 points (about
  20 a night passed, as a medium night's three stars). The HUD shows NIGHT n, the moon bar (no stars) and the points.
  The prototype's own Blitz (engine.js blitzAt) isn't played by the app any more; `sleep-test parity` checks the ten
  nights only.
- **The picture pop-ups** (2026-12-03, the user: "very minimum text and more images, i think 3 images will be enough
  ... this popup can go on the whole screen"; `SleepFlowView` section 5, StripPieces): Blitz's start and gates,
  regular mode's night and How to Play are the whole screen over the darkened room: small pills, the title, three
  numbered pictures in a row (1 › 2 › 3, as big as the screen lets them, 5 : 4) with two or three words under each
  ("Little paws?" / "Don't hide…" / "…keep fighting!"), the buttons, at most two chips. Pieces: the title, three pictures,
  three frames of one size (the number, the words), two arrows, the buttons' row; drawn once per pop-up
  (OPTIMIZATION.md: no per-frame drawing, few picture sizes; the backdrop is the flat veil). How to Play is night 1's
  three (hold to fight, feet: let go, hidden in time).
- **The twist pictures** (`Resources/Sleep/twist-01..10-a|b|c.jpg`, three a night, 704 x 563, ~75 KB each; ASTC 4x4 by
  `ProjectSetup`, ~250 x 200 dp on the A15): real moments of each night, with a sign or two (a finger holding, letting
  go, tapping; ✓ / ✗; Zz over the sleepy one; no sound; watch), made by `dotnet run -c Release --project
  tools/unity/bedroom-test -- twists <dir> [nights]` (the night played by a scripted player until each moment shows,
  then cropped; night 6's catch is staged: a long fight's feathers and a quick squad, so only the feathers give them
  away) then `node tools/unity/bedroom-test/twists.mjs <dir>`. Memory: the next night's three are loaded in the
  background while a night plays (`ScreenHost.PreloadPictures`), the last gate's three freed at the next
  (`ScreenHost.ForgetPictures`, by the set's start), all of `Sleep/` when the screen closes: at most six in memory
  (~2.4 MB).
- **The squad's fright** (2026-12-03, the user: "in the image of \"feet? let go\" the character do not look scared",
  then "remember in the game itself? when the door is about to open they hold the pillow close to their mouths";
  `SleepPlay.Animate`): feet at the door while they still fight ("scared") is now the prototype's own pose
  (squad.js idlePose, scared): paws up at the mouth hugging the pillow, eyes wide on the door, ears up, shivering, and
  a little more so it reads in a picture (worried lids `sl`, teary; trembling marks each side, `SleepArt.Tremble`,
  drawn once). The pillow is drawn by the rig itself, as the prototype's: `RigSlot.SetHug` → `NativeRig.Hug` /
  `RigHost.Hug` gives rive-rig an `I.propFn` that puts `SleepArt.HugPillow` (the prototype's floppy pillow) at the
  paws every frame, from the rig's own `W.pawL / pawR` (any creature: all 117 checked to have them), its top kept
  under the eyes, in the prop part under the front paw (`propArm`, `propK` -1.5), and snaps the upper arms fully on
  or off (a half-faded one smudged the pillow). Letting go ("dive") plays "surprised" with a fright on top (`Diving`:
  wide eyes, worried lids, teary, mouth turned down); back up from sleep they stay drowsy. The fight's leftover hit
  bursts fade at once when the fight stops (`StepPops(dt, hush)`). Twist pictures 01-b ("Feet? Let go!") and 03-c
  ("Feet stop? Hide!") now show that moment (feet stopped, the squad still up hugging their pillows, the let-go
  finger); all 30 made again (06-a "Feathers fly" and 10-a now wait for nobody at the door, Shots.cs `Calm`, so they
  show the fight they name, not the fright). Cost to check on the A15: while they're scared each rig re-parses its pillow's markup
  every frame (5 small paths; the rig re-parses its effects layer every frame anyway); the rig is told only on a
  change of mode.
- **Numbers** (`dotnet run -c Release --project tools/unity/sleep-test -- diff`, 200 games; `-- blitz`, 200 runs):
  regular, a careful player (READER) gets 3 stars on easy 100 %, medium 27 % (2 stars 59 %), hard 14 % (2 stars 59 %);
  a tired squad of five fails hard 43 %. Blitz: READER reaches night 10 in 72 % of runs (median night 10, 9312 points,
  186 coins, 7.5 minutes), the quick one (EXPERT) median night 11, the player's own rested squad night 9, a tired squad
  night 6, a player who holds till the handle turns night 5.
- **Checked off Unity:** `sleep-test parity` (227 runs equal to engine.js), `sleep-test diff`, `sleep-test blitz`,
  `bedroom-test shots` (`4b-how-to-play`, `5-difficulty`, `6-night-easy|hard|medium`, `10*-result*`,
  `11-blitz-night1`, `12-gate-night2|4`, `13-blitz-result`, `13b-blitz-stopped`), `bedroom-test twists`; the runtime assembly compiled against UnityEngine
  2021.3's reference assemblies, with and without `UNITY_EDITOR` (only the known PerfLog / Handheld differences).
- [ ] **In the Editor and on the A15:** PICK A DIFFICULTY (each tile starts its night), a night on each, HARDER; a
  Blitz run through a few gates (the pop-up's pictures show at once: they were loaded ahead), past night 10; coins after;
  How to Play; the pop-ups on a narrower and a wider phone (the row shrinks to fit). The A15 numbers (`OPTIMIZATION.md`,
  `tools/unity/perf/lab.sh`): the game with five rigs and Mama (unchanged), and a gate opening: three pictures, three
  frames, the title and the buttons, drawn once per gate; no per-frame drawing added.

## The bathroom's game, Bubble Scrub: a web sketch only (2026-12-01, `prototypes/bubble-scrub`)

Picked by the user from three ideas (mock-ups: `tools/unity/bedroom-test -- bathmock`). The point is each squishy's
clean meter (the user: "the whole point of the game is to fill up the character clean meter"), so no levels and no
stars: pick who needs a bath (their meters shown, the dirty ones picked); how dirty each one is comes from its meter
(mud always; earwax under 60 %; a messy head under 38 %; up to six spots); the right tool on each spot (sponge: mud,
shampoo: a messy head, swab: ears) fills the meter to 90 %, the rinse with the shower (taken off its hook, on a hose)
to full. The shampoo is squeezed from the upturned bottle (a pink stream, drops that land and drip down the fur)
and rubbed into pink lather; the ear swab makes no suds (it goes into the ear from outside the
head, twists, its cotton tip picks up the wax, flecks flick out). The dirt is soft gradient smudges multiplied into the fur, kept on the face and off the eyes;
the dirt, suds and shampoo ride on the face as it's drawn each frame (from its two eyes: where they are, their tilt,
their spacing; the rig redraws its shapes and its W points stay at rest, and in a splash the face slides across the
head as it turns), the earwax on each ear's own shape, so they follow every wiggle, turn, shake and squash. For speed (the sketch on a phone: about 9 fps scrubbing at a mid phone's
CPU, now about 17; sitting still 36 fps at full speed, now 60): those out of sight don't animate, those out of the tub
animate every other frame, the face's things are drawn once in the face's units on two layers the GPU moves onto the
face each frame, the paws are cut out of them only while raised over the face, and no blur. For the port: the same
idea, the face's things as children of a transform that follows the face, not re-placed one by one. What to use is
always on screen (2026-12-08, the user: "it needs to be more clear"): the next step under the tub ("Scrub the MUD off
with the SPONGE"), beside each tool what it cleans and how much is left ("MUD ×2", a tick when it's gone), the tool to
use pulsing, the ones with nothing to do dimmed; the tools are SPONGE, SHAMPOO, EAR PICK and WATER. The wrong tool only
makes them grumpy for a moment (and pulses the right one). The shower comes off its hook as soon as WATER is picked and
follows the mouse or finger on its hose, spraying while pressed. Up to three in the tub at once (the user: "put them in
the bath (total of 3)"), all one size (the user: "they all need to be the same size in the bath"; 220 against the
old 300 in the middle, the spots scaled with it), clear of the taps' spout: the one being washed in the middle, two
soaking either side (tap one to wash it now; what's
scrubbed stays scrubbed), the rest on the mat. Never nobody to bathe (the user: "i can't play coz everyone is done, make it so i
always have players"): back home with fewer than three below 60 %, the ones bathed longest ago come back muddy (12-50 %)
and the card says who; in the app the `c` need's own decay should do this, but a bath with nobody dirty must not happen. Duchess is ticklish (a marked pink spot: slowly); on a bath of three or
more the water cools (the hot tap glows), and cold water stops all washing till it's warmed up (the user). No timer, no
Blitz, nothing to fail (the user, 2026-12-08: "blitz mode is irrelevant and there shouldn't be anything related to
fails"). The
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
down. Each kind of move is taught once, the set waiting on the tip. The flow is the house games': WHO'S DANCING (up to
six) -> the hub (REGULAR / BLITZ plaques, HOW TO PLAY) -> HOW HARD (EASY / MEDIUM / HARD) -> the booth -> the result;
coins on medium and hard, Blitz the coin mode (the mix never stops, faster and harder each track; a coin per 20 points,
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
  what? a guess: the first DJ Booth or Turntables piece bought past the room's starters), the squad pick,
  `ModeHub` with `Resources/Dance/mode-regular|blitz`, the difficulty as Sleepover's tabs (here a card; the tracks are the
  "levels", picked on the booth itself), the coins to `HouseScreen.Earn`; the record in PlayerPrefs (`dropbeat.v1`:
  stars by difficulty and track, best Blitz, the last squad).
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

## The kitchen feeding game: plays on the phone (2026-12-01, branch `round-3-with-develop`)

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
- **On the phone (2026-12-01, APK 54, `tours/h-feed.txt`):** opens with a worst frame of 67 ms, 59–60 fps while feeding, p95 16.8,
  worst 33. First run in Unity, and fixed: its kitchen came in as a cubemap and didn't show (so did the start-up screen's 280
  frames, +64 MB in the APK: `ProjectSetup` sets `textureShape` for both now); its creature was never shown (`ScreenHost`
  only showed the slot called "mittens"); Back left MY HOUSE too (the same press reached the room); the back orb's shadow was
  cut to a square; the house map's Kitchen tap opened another room (`HouseMapView.RoomAt`: the labels, then the outlines'
  shapes). It's made behind the kitchen (`FeedScreen.Up`: its pictures a few a frame, its creature mounted off the main
  thread), and a creature picked with the arrows is too (the one before stays till it's there).
- [ ] **To see:** the other foods and creatures in play, the arrows, the sounds.

## The start-up loading screen: in the app (2026-11-30, branch `startup-loading-screen`)

Instead of the brown launch screen (`App/SplashView` -> `Ui/Screens/LoadingScreens.cs` LaunchLoading): the user's
picture's background and ten squishies (facing front), centred (no SQUISH SQUAD over them since 2026-12-01, the user: the
animation without the text; the intro keeps its own), popping in with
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
  frames loaded in the background, nothing drawn when a frame changes.
- The jump starts as each squishy pops up (the rig's crouch left out); the eyes are open again once it stands.
- [ ] **On the phone:** the start-up now lasts at least ~4.3 s (the squishies one at a time, the fade), even when the
  app is ready at once (the brown screen ended as soon as it was). The first frame draws the background (~2000 dots,
  the rays, the glow); measure it on the A15 (`lab.sh`).
- Without the letters (2026-12-01, the Galaxy A16, release, APK 54 and the same with this change, 10 and 13 launches): the
  letters' slow frame in the first second (50-167 ms, in all 10) is gone; the squishies at 58-60 fps, p95 16.7-16.8 (56-60
  before). One launch of the 13 ran at 30 fps (cause not found; none of the 12 of APK 54).

## The Shop's loading screen: in the app (2026-11-30, branch `shop-loading-screen`)

Opening the Shop (any way: SHOP, the coin / gem pills, Characters' "Find it in chests") now shows the storefront
(`Ui/Screens/LoadingScreens.cs` ShopLoading) while the Shop's pictures are drawn behind it, about 8 ms of drawing a
frame (`ScreenViewHost.MakeCover`, `ScreenHost.ShowSome`). Progress = the Shop's pieces drawn / all of them; chest k
of 18 pops in at k/18 (at least 110 ms after the one before, the first at 250 ms at the earliest: the regular pace
since 2026-12-05, it was 60 ms); once all are in it holds 250 ms and fades away over 600 ms, eased.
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

## Speed on the phone, round 4: measured (2026-12-05)

The same goal as round 3 (below). Stopped by the user on 2026-12-04 before any phone numbers; **measured on 2026-12-05** (the
user: "re run the optimization task on the phone"), and one new fix: MY HOUSE's 1.5 s opening.

**Committed 2026-12-07 on top of 1474a886, on this branch only (`develop` has round 4 up to 1474a886):** `Vector/SvgScene.cs` (`Folded`, `ConvexTurn`, `StrokeOf`: the
opacity fold, OPTIMIZATION.md "A shape's opacity is no layer…"), `App/PerfLog.cs` (`opfold=0`), `tools/unity/house-test`
`foldcheck`, `tools/unity/rig-test` `foldrig` (+ the reference rasteriser in RigTest.csproj), `tools/unity/perf/compare.mjs`
(steps named `<tour>:<step>`, the "shown" columns), `alltours.sh` (the battery line).

**What was measured** (release APKs on the A16, `alltours.sh`, one run a screen, thermal status 0 throughout, the phone on USB):
APK 60 = 86c23044 (round 3 + develop, this round's base), round 4 = 1474a886 (the 2026-12-05 01:52 build; APK 70 is the same
code), APK 71 = round 4 + the opacity fold. "Shown" = SurfaceFlinger's present times (what the screen really showed). Steps left
out: those under 34 ms on opening with no frame missed in all three.

| step | opening worst ms, shown (60 / r4 / 71) | in use: worst ms · frames missed, shown (60 / r4 / 71) |
|---|---|---|
| intro | 33 / 33 / 17 | 50·1 / 50·1 / 67·1 |
| characters | 117 / 84 / 167 | 17·0 / 17·0 / 17·0 |
| park | 17 / 17 / 17 | 33·3 / 17·0 / 34·2 |
| **MY HOUSE (opening)** | **1684 / 1617 / 100** | 17·0 / 17·0 / 17·0 |
| house beach (from the map) | 67 / 33 / 33 | 50·7 / 67·13 / 33·4 |
| house catalog | 183 / 67 / 50 | 117·8 / 67·6 / 33·4 |
| feeding game | 67 / 50 / 50 | 33·2 / 17·0 / 17·0 |
| Squish Time | 133 / 150 / 134 | 17·0 / 34·2 / 17·0 |
| Squishdoku (level) | 117 / 83 / 83 | 50·2 / 34·2 / 50·2 |
| Sort (level) | 100 / 117 / 100 | 50·4 / 50·2 / 50·2 |
| Stack (level) | 50 / 67 / 83 | 33·1 / 33·1 / 17·0 |
| Hop (level) | 67 / 50 / 83 | 50·14 / 33·5 / 167·4 (a GC) |
| Hoop Shot | 67 / 50 / 50 | 33·3 / 67·2 / 17·0 |
| Penalty Kick | 67 / 67 / 50 | 67·12 / 34·9 / 33·2 |
| Hopscotch | 50 / 67 / 83 | 67·1 / 84·3 / 67·1 |
| Bounce Up | 50 / 50 / 67 | 34·2 / 33·1 / 17·0 |
| Slide & Splash (sheet / play) | 83 / 100 / 133 · 50 / 50 / 100 | 50·29 / 50·24 / 33·18 |
| Cornhole | 67 / 67 / 67 | 33·3 / 33·1 / 17·0 |
| Ping-Pong | 67 / 50 / 33 | 33·4 / 67·7 / 34·4 |
| **every step** | | **missed 98 / 79 / 46** |

- **MY HOUSE's 1.5 s opening (found and fixed this round).** Not an install-only thing: a room's big layers are kept on the device
  (`BakedCache`) by their markup, and a room's markup differs by day and by night, so the first opening by day (and by night) drew
  them again. The living room's plaid couch (LIV-006) was 2,192 layers in one 618 x 558 picture: 1,629 ms of GPU (`vlog`), GL
  memory 270 → 680 MB, the phone down to ~200 MB free. With the fold: 35 layers, no frame of 100 ms or more (worst 67–83, A/B on
  APK 71 with `opfold=0`, uncached, 2 runs each: 1567 / 1583 ms without), GL ~290 MB, ~700 MB left free. Pixel-identical by the
  reference rasteriser: house-test `foldcheck all` (2 min) finds 6 of the 94 house pictures changed, all of them 0 px off, worst
  difference 0: the couch LIV-006 (src / srcF / whole: 2,192 / 228 / 2,420 layers → 35 / 5 / 40) and LIV-046 (1,358 / 109 / 1,467
  → 57 / 0 / 57). The creatures have no such shape (rig-test `foldrig`: 118 creatures dancing, 98,023 layers either way).
- **The yaw patch is proven** (was the open item): 118 creatures x moves / idle / touch / feed, unpatched vs patched `--test` Gen,
  12 chunks of 40 scenarios a process: 472 of 472 identical (11 min; one process for all had crawled for 11 hours).
- Garbage a frame now (`garbage.mjs` on round 4): Hop ~1.16 MB, Ping-Pong ~1.1, Penalty Kick ~0.9, the Dance Room ~1.5, Slide
  ~0.46, the menu ~0.18; Hop's 167 ms frame in APK 71's run was a collection. APK 60 writes no `gc:` lines, so the round's
  garbage before / after needs `scenepool=0 picpool=0` on one APK (not run yet).
- p95 16.8 against the 16.7 bar on most steps is Unity's clock, as round 4 found: the shown frames are 16.7–17.1.

**Next** (after the steps below, from 2026-12-04):
- Hop / Ping-Pong / Penalty Kick garbage (1–1.2 MB a frame, two collections every 2 s): `jsalloc` on Hop's stage, the yard games'.
- Slide & Splash (18–29 frames missed a run): the moving pictures redrawn (OPTIMIZATION.md, "A picture redrawn because the camera
  moved past it").
- Openings still over 100 ms in one run or more: Squish Time (~117–134, no timed part: GPU), Sort's level (100–117: "open: level
  made" ~98 ms in one frame: sort first draw 38, start 25, bg 15, audio clip 13), Characters (84–167, noisy).

### Round 4 as it stood on 2026-12-04

The round goes after the garbage collector's pauses, the cause of most of round 3's remaining 50–67 ms frames.

**Where the code is:** worktree `C:\Users\R6 Siege\AndroidStudioProjects\Vs code Projects\PlushCrush-perf3`, branch
`unity-a15-performance-round-4` (pushed and merged into `develop` 2026-12-05; the round's phone numbers and the MY HOUSE opacity fold came after it: 15ba5fca, on the branch only, not in `develop`): 86c23044 = round 3 merged with `develop` 1ad32fe4 (Shh! Sleepover, the
house's needs, Bubble Scrub's sketch), then one commit with this round's work. The worktree's `webgame/test/out/unity-webgame`
is a real folder now (its junction removed), so the rig patches don't touch the main tree's build.

**What's in it** (rules and switches: this worktree's `OPTIMIZATION.md`):
- **Scenes from a pool.** `SvgScene.Compile`, path flattening and outlines take their objects from the frame's `Vec2Pool`
  (polylines, path builders, shapes, fills, layers, paints, shape lists, scenes; styles kept per thread), freed after the
  draw. `UiPiece` pictures redrawn every frame lend their own pool. `Affine.Parse` allocates nothing. `VectorRenderer`
  keeps a copy of a ramp's paint, not the pooled object. Checked on the PC: `rig-test -- scenecheck` (pooled vs fresh
  scenes, 7 creatures x 300 frames): 0 differ.
- **The rig's garbage cut where it's made** (`webgame/patches.mjs`, then `node tools/unity/rig/jsc.mjs`): ellipses
  (`ellS1` / `ellAx1`), the ears' points (rive-rig and rive-generic), snack-3d's yaw, rive-generic's `yawH` / `yawB`
  pair; `Natives` Hull reuses its points. Garbage a creature frame on the PC (`rig-test -- allocall dance`): Mittens
  245 → 104 KB, Lumi 217 → 92, Poppy 228 → 93, median ~270; ~30 creatures still 0.5–2 MB (Maki 2144 KB, Jinni 1924,
  Noodle 1479, Nori 1382: path text built each frame). **Proven the same to the byte:** the ellipse and ear patches
  (8 creatures x 15 scenarios), the snack patch (the 16 snack / heaviest creatures x 15). **Not proven yet: the yaw
  patch** (the last one; it is in the committed `Gen`). The whole-roster check (118 creatures x moves / idle / touch /
  feed) was stopped half way and never compared: one `RigTest.dll run` process grows to ~10 GB over hundreds of
  scenarios and crawled for 11 hours. Run it in chunks of ~40 scenarios a process, unpatched `--test` Gen vs patched.
- **Measuring:** PerfLab switches `gcdiv=N` (Boehm's free-space divisor), `picpool=0`, `scenepool=0`, `sleepopen=1`
  (Shh! Sleepover playable without a bed). A `[Perf] gc:` log line a window (collections, heap, KB allocated a frame
  from Boehm's `GC_get_total_bytes`; the long `[Perf]` line gets cut past logcat's ~4 KB) and `tools/unity/perf/garbage.mjs`
  to sum it per tour step. `tour.sh` samples SurfaceFlinger's present times (`PRESENT=1`, `sfpresent.sh`) and `tour.mjs`
  adds "shown" columns (frames really shown, p95, worst, missed). Found with it: **p95 16.8 is Unity's clock, not
  dropped frames** (the menu: 461 frames shown, 0 missed, worst 17.0). `tools/unity/perf/alltours.sh <prefix>` runs every
  screen's tour.

**Where it stopped (2026-12-04):** APK 60 (this round's base, 86c23044, none of the changes) was on the phone (2026-12-05: APK 71, the build copy in session 937895471169's scratchpad `ub4`). Its baseline tours
(`alltours.sh a60`) were stopped on the 2nd tour. APKs 61–65 were built (65 = everything except the yaw patch, which was
added to `Gen` after it) in my scratchpad, which may be gone: build the branch again.

**Next:**
1. **Before a Unity build with the phone plugged in:** start adb from Unity's own SDK
   (`"C:\Program Files\Unity\Hub\Editor\6000.3.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" kill-server`,
   then `start-server`). A batch build kills any adb server started from another SDK ("Multiple ADB server instances
   found … terminated", at its start) and the A15 then stays "offline" until it's replugged. Both are adb 36.0.0, so the
   usual `adb` keeps working with Unity's server.
2. (done 2026-12-05, the table above) Build the branch, then the baseline tours on APK 60 and the same on the new APK (`SERIAL=RF8Y80NPS1B bash
   tools/unity/perf/alltours.sh <prefix>`): the table with fps, p95, worst, frames shown, opening.
3. A/B on one APK: `scenepool=0 picpool=0`, `gcdiv=1` / `2`, `gcoff` on Slide, Hop, a house room, the menu; `garbage.mjs`
   per screen.
4. New tours: Shh! Sleepover (`sleepopen=1`; its button is where the yard's is, in the Bedroom: ~2085 87) and the feeding
   game (`h-feed.txt` exists, not run yet).
5. (the roster check: done 2026-12-05, identical) The long tail: the creatures over 0.5 MB a frame.

## Speed on the phone, round 3: paused here (2026-12-01)

The goal: every screen, room and game at 60 fps on the Galaxy A15, no 2 s window under 58 fps, p95 16.7 ms or less, no
frame over 33 ms in use, none over 100 ms on opening. **Close, not met; paused by the user** ("this actually looks good").

**Where the code is:** worktree `C:\Users\R6 Siege\AndroidStudioProjects\Vs code Projects\PlushCrush-perf3`, branch
`unity-a15-performance-round-3`, on top of round 2 (548ca074, pushed, not merged). **Committed there as 88282d1c, and merged
with `develop` (8bdbcca4) on `round-3-with-develop`, APK 54; both are in round 4's branch, merged into `develop` 2026-12-05.** Before removing the worktree, take out its junctions with `rmdir` (`node_modules`,
`webgame/test/out/unity-webgame`, `webgame/test/out/unity-house`): they point into the main tree.
The rules and switches that go with it are in the worktree's `OPTIMIZATION.md`.

Measured with `tools/unity/perf/tour.sh` (release APK, build 49; one run a screen, Slide / Ping-Pong / Squishdoku
re-run) against APK 29. "–": not measured then. The phone says SM-A165F: it's a Galaxy A16, with the A15's chip.

| Screen | fps before | fps now | p95 before | p95 now | worst before | worst now | opening before | opening now |
|---|---|---|---|---|---|---|---|---|
| Intro | – | 60 | – | 16.8 | – | 17 | – | 33 |
| Menu | – | 60 | – | 16.8 | – | 17 | – | 50 |
| Game Park (first open) | – | 60 | – | 16.8 | – | 17 | 367 (build 41) | 17 |
| Characters | 55–60 | 60 | 16.8 | 16.7 | 117 | 17 | 233 | 67 |
| Squish Time | 60 | 59–60 | – | 16.8 | – | 33 | 367 | 83 |
| Squishdoku | 58–60 | 58–60 | 16.8 | 16.8 | 50 | 50 | 183 | 100 (250 once) |
| Sort | 41–60 | 58–60 | 50 | 16.8 | 117 | 33 | 167 | 83 |
| Stack | 60 | 60 | – | 16.8 | – | 17 | 133 | 83 (road), 67 (level) |
| Hop | 34–49 | 57–60 | 66.7 | 16.8 | 83 | 50 | 167 | 83 |
| Yard games page | – | 59–60 | – | 16.8 | – | 50 | 550 (build 45) | 67 |
| Yard games' sheets | – | – | – | – | – | – | 533–934 | 33–67 |
| Hoop Shot | 50–53 | 59–60 | 33.4 | 16.7 | 50 | 33 | 383 | 50 |
| Penalty Kick | 37–45 | 58–60 | 50 | 16.8 | 50 | 67 | 183 | 67 |
| Hopscotch | 54–59 | 58–60 | 33.3 | 16.8 | 67 | 50 | 167 | 33 |
| Bounce Up | 36–47 | 59–60 | 50 | 16.8 | 67 | 33 | 150 | 50 |
| Slide & Splash | 15–18 | 54–59 | 100 | 33.3 | 100 | 50 | 217 | 33 |
| Cornhole | 49–58 | 59–60 | 33.4 | 16.8 | 83 | 33 | 167 | 33 |
| Ping-Pong | 40–46 | 59–60 | 33.4 | 16.8 | 83 | 33 | 333 | 50 |
| MY HOUSE opening | – | 60 | – | 16.7 | – | 17 | 883 | 167 (first after an install; 67 on build 45) |
| House map (first open) | – | – | – | – | – | – | 883 | 17 |
| Bedroom / Dance / Bathroom | – | 60 | – | 16.7–16.8 | – | 17 | 517 / 617 / 417 | 17 / 83 / 33 |
| Living room / Backyard | – | 60 | – | 16.7 | – | 17 | – / 133 | 17 / 17 |
| Beach | – | 59–60 | – | 16.7 | – | 33 | – | 33 |
| Kitchen / Movie Room | – | 60 | – | 16.8 | – | 17 | 150 / 200 | 50 / 50 |
| Catalog | 51–60 | 58–60 | 33.3 | 16.7 | 233 | 67 | 217 | 50 |
| Renovate | – | 60 | – | 16.8 | – | 17 | – | 33 |

**Left for the goal:**
- **The garbage collector's pauses** are most of the remaining single 50–67 ms frames (Slide, Hop, Penalty Kick, Hopscotch,
  Squishdoku, the Catalog). With it off (`gcoff=62`) Slide holds 59–60 fps, p95 16.7, worst 33 in nearly every window; it
  makes ~0.9 MB of garbage a frame. What helps is less garbage: the pictures redrawn each frame (parse + compile),
  DomKeep's markup of moved elements, the rig's small arrays (`Rt.Arr` under `JsFunction.Boxed`). Tried, no gain: slices of
  2 and 3 ms; more tries before the pause (`GC_set_max_prior_attempts`, worse: each stop is ~10 ms); fewer (noise).
- **p95 16.8 where the bar is 16.7**: on screens whose worst frame is 17. Unity's own frame times wobble about the
  vsync (Swappy is off); `tools/unity/perf/present.sh` (new, not run yet) reads the times the frames were really shown.
- **Hop** 57–60 fps. **MY HOUSE's first opening after an install** 167 ms. **Squishdoku's level** once 250 ms (a collection).
- **The app's launch** (splash → menu): frames of 50–130 ms behind the splash; it was two of ~450 ms.
- **Memory**: yard games 1.1–1.2 GB, Slide 1.39 GB (the budget is ~1.0; as before this round).

**Not checked yet:** APK 51 (on the phone) is build 49 plus a tweak added and removed again, and wasn't measured itself. Seen
on the phone and the same as before: the yard games page, the menu; the living room, Catalog and Renovate to the pixel on
build 37, before the later tile changes. Still to compare by eye: the other rooms, the map, the beach, the yard games in
play, the bones' shine, Characters, Squish Time, Squishdoku, Sort. Done: the PNG / JPEG decoders against PIL (196 of 196
the same), the SVG parser against the old one (352 files the same), the rig against the JS for mittens / kiko / chester
(not `--all`), Squishdoku's `flow` and `blitzflow` tests (before the bones changed).

**For the user to know:** live creatures have no anti-aliasing on this GPU (it has no 2x MSAA; 4x would cost GPU time). The house
map's taps opened other rooms (Kitchen the Living Room): fixed in the merge. The yard page's poster creatures aren't posed as the app poses them (older too). In a tour, name the
phone when an emulator is attached too (`SERIAL=RF8Y80NPS1B`), and after midnight spin the daily wheel first: it covers
the menu and the taps miss. Samsung's software-update prompt can open over the game and switch the screen to 90 Hz.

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
- **Ping-Pong fixed (2026-12-07):** every shot reachable, easier to hit, a beatable opponent, outs scored right, no dust
  on the table, the paddle held in the paw, the paddle handed across to the side you move to (the body turning, never jumping) for both players, a bigger ball, point reactions (the winner jumps for joy, the loser cries)
  (`webgame/patches.mjs` on `yg-pong.js`, `S_yg_pong_js.cs` regenerated;
  what changed: `webgame/README.md` "Ping-Pong"). Desktop (`yard-test rafprof pong`): a step 2.0-2.5 ms before, 2.1
  after (1.8-2.4 with the paddle following your moves), 614-615 KB a step. Not measured on the A15 yet.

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
