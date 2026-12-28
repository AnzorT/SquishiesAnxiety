# Squish Squad: every sound file to get

Status column:
- **have** = a recorded file already exists under this exact name. Replace it with a better one under the same name and
  the game picks it up with no code change (put it in `assets/audio/` and `unity/Assets/Resources/Audio/`, same path).
- **made** = a new file, made 2026-12-28 from free recordings (CC0: no payment, no credit owed) by
  `tools/sound-gen/game.mjs`; where each comes from is in `tools/sound-gen/game-sounds.json`. To swap one for a better one,
  put it under the same name in `unity/Assets/Resources/Audio/` and take its recipe out of `game.mjs` (its next run would
  write over it). Some have several versions (`splash_1`, `splash_2`...), and the game picks another each time.
- **shares** = the game plays that other sound there, on purpose.
- **new** = nothing plays today.

File names for **new** rows are suggested names. Folders are under `Resources/Audio/`.

Format: short one-shots as mono WAV (44.1 or 48 kHz), longer stingers and music as OGG. Rows marked *(loop)* must loop
without a click.

**The old browser games' sound** (2026-12-28): every sound and song in the Unity app then goes through
`node tools/sound-gen/old-web.mjs`, which gives it the sound of an old Flash game (mono, 22,050 Hz, few bits). Put a new file in
clean and run it: only files not done yet are changed. The clean ones are in commit `84b0cd58`; to make all of them again softer
or stronger: `--from 84b0cd58 --how light` (or `strong`). (That commit doesn't know files added later: run those from their own.)

## Totals

| Status | Files |
|---|---|
| have (replace the ones you don't like) | 144 |
| made (230 sounds, 345 files with their versions) or shares | 239 |
| new (creature voices 6, music 3) | 9 |
| **All** | **392** |

The nine left out: the creatures' voices are already inside the sounds they'd be heard in (giggles, yawns, grumps, cheers),
and the menu's music stays in the menus only, so the house and the games have quiet background sound (`amb/`) and no music.

## 1. Shared UI and rewards (`sfx/`)

| File | Plays when | Status |
|---|---|---|
| `bubble_tap.wav` | any button tap | have |
| `sfx/blip.wav` | small tap, a light touch | have |
| `sfx/tick.wav` | a counter or list ticking | have |
| `sfx/popOpen.wav` | pop-up or sheet opens | have |
| `sfx/popClose.wav` | pop-up closes | have |
| `sfx/swoosh.wav` | page or card slides | have |
| `sfx/whoosh.wav` | screen transition | have |
| `sfx/swipe.wav` | swipe between pages | have |
| `sfx/bonk.wav` | blocked, "can't do that" | have |
| `sfx/fail.wav` | lose, out of tries | have |
| `sfx/win.ogg` | generic win | have |
| `sfx/ready.ogg` | something is ready to collect | have |
| `sfx/boost.ogg` | boost turned on | have |
| `sfx/coin.wav` | one coin lands | have (keep as it is) |
| `sfx/coinShower.ogg` | many coins land in the purse | have (keep as it is) |
| `sfx/spend.wav` | coins or gems spent | have |
| `sfx/sparkle.ogg` | gems land, something shiny appears | have |
| `sfx/unlock.ogg` | something unlocks | have |
| `sfx/achievement.ogg` | achievement earned | have |
| `sfx/adStart.ogg` | rewarded ad starts | have |
| `sfx/adDone.ogg` | rewarded ad reward given | have |
| `sfx/holdLoop.wav` *(loop)* | press-and-hold button charging | have |
| `sfx/holdStep.wav` | each step while holding | have |
| `sfx/boxBell.wav` | a bell ding (reward box, lift arriving) | have |
| `sfx/boxOpen.wav` | reward box opens | have |
| `sfx/boxThump.wav` | a box lands | have |
| `sfx/back.wav` | back button | made |
| `sfx/tab.wav` | tab switched | made |
| `sfx/toggleOn.wav` | a switch turned on | made |
| `sfx/toggleOff.wav` | a switch turned off | made |
| `sfx/gem.wav` | one gem lands | made |
| `sfx/purchase.wav` | a purchase goes through | made |
| `sfx/claim.wav` | a reward is claimed | made |

## 2. Spin wheel (`sfx/`)

| File | Plays when | Status |
|---|---|---|
| `sfx/wheelSpin.ogg` | the wheel is spun | have |
| `sfx/whirlLoop.wav` *(loop)* | the wheel turning | have |
| `sfx/reelLoop.wav` *(loop)* | reels rolling | have |
| `sfx/reelLand.ogg` | a reel stops | have |
| `sfx/jackpot.ogg` | jackpot | have |

## 3. Squish Time (the ASMR toy)

| File | Plays when | Status |
|---|---|---|
| `creatures/0.ogg` … `creatures/19.ogg` *(loop, 20 files)* | each creature's own squish sound while pressed | have |
| `slime.wav` *(loop)* | squish sound for any other creature | have |
| `pop.mp3` | finger lets go | have |
| `coin.mp3` | coin earned from a squish | have |
| `squish/angry.wav` | the creature gets annoyed | made |
| `squish/happy.wav` | the creature is delighted | made |

## 4. Squishdoku (`squishdoku/`)

All **have**. 38 files:

| File | Plays when |
|---|---|
| `sd_tap.wav` | tap a cell |
| `sd_select.wav` | select a creature / level |
| `sd_place.wav` | place a creature |
| `sd_wrong.wav` | wrong placement |
| `sd_x.wav`, `sd_xOff.wav` | cross mark on / off |
| `sd_hop.wav` | a creature hops |
| `sd_squeak.wav` | a creature squeaks |
| `sd_mode.wav`, `sd_modeOff.wav` | mode switched on / off |
| `sd_boardIn.wav`, `sd_boardOut.wav` | board arrives / leaves |
| `sd_pause.wav`, `sd_resume.wav` | pause / resume |
| `sd_count.wav`, `sd_go.wav` | countdown, go |
| `sd_tick.wav`, `sd_timeUp.wav` | timer low, time up |
| `sd_drain.wav` | timer bar draining |
| `sd_pip.wav` | progress pip fills |
| `sd_solve.ogg` | puzzle solved |
| `sd_perfect.ogg` | perfect solve |
| `sd_confetti.wav` | confetti |
| `sd_star1.wav`, `sd_star2.ogg`, `sd_star3.ogg` | 1st, 2nd, 3rd star |
| `sd_starEmpty.wav`, `sd_starLost.wav` | star not earned / lost |
| `sd_coinTick.wav` | coins counting up |
| `sd_xpFill.wav` | XP bar filling |
| `sd_levelUp.ogg` | level up |
| `sd_unlock.wav`, `sd_locked.wav` | level unlocks / locked level tapped |
| `sd_nodePop.wav` | map node pops |
| `sd_blitzNext.wav`, `sd_blitzWin.ogg`, `sd_blitzFail.ogg` | Blitz: next puzzle, win, fail |
| `sd_revive.ogg` | revive |

These are also the sounds every result card, level map and Blitz run in the other games use.

## 5. Sort, the fridge game (`sort/`)

All **have**. 16 files:

| File | Plays when |
|---|---|
| `fs_pick.wav` | pick up an item |
| `fs_drop.wav` | drop it |
| `fs_snap.wav` | it snaps into a slot |
| `fs_swap.wav` | two items swap |
| `fs_wrong.wav` | wrong shelf |
| `fs_mixed.wav` | shelf is mixed |
| `fs_impostor.wav` | impostor found |
| `fs_peek.wav` | peek |
| `fs_jump.wav`, `fs_land.wav` | item jumps / lands |
| `fs_tumble.wav` | items tumble |
| `fs_rattle.wav` | fridge rattles |
| `fs_pop.wav` | pop |
| `fs_heart.wav` | happy heart |
| `fs_doorOpen.wav`, `fs_doorClose.wav` | fridge door |

## 6. Stack (`stack/`)

All **have**. 9 files:

| File | Plays when |
|---|---|
| `st_lift.wav` | lift a creature |
| `st_land.wav` | it lands |
| `st_bounce.wav` | it bounces off |
| `st_cushion.wav` | soft landing |
| `st_ouch.wav` | squashed |
| `st_empty.wav` | empty column tapped |
| `st_undo.wav` | undo |
| `st_hint.wav` | hint |
| `st_news.wav` | announcement |

## 7. Hop (`hop/`)

Borrows Stack and Squishdoku sounds today.

| File | Plays when | Status |
|---|---|---|
| `hop/hp_lift.wav` | a creature is picked | made |
| `hop/hp_jump.wav` | it jumps over another | made |
| `hop/hp_land.wav` | it lands | made |
| `hop/hp_remove.wav` | the jumped creature pops away | made |
| `hop/hp_blocked.wav` | a move that isn't allowed | made |

## 8. Bath: Bubble Scrub (`bath/`)

| File | Plays when | Status |
|---|---|---|
| `bath/pick.wav` | a creature is picked for a bath | made |
| `bath/splash.wav` | it jumps into the water | made |
| `bath/plop.wav` | something drops into the water | made |
| `bath/squeak.wav` | sponge squeak | made |
| `bath/scrub.wav` | scrubbing | made |
| `bath/squirt.wav` | shampoo squirt | made |
| `bath/fizz.wav` | suds fizzing | made |
| `bath/clean.wav` | a spot comes clean | made |
| `bath/rinse.wav` | shower rinse | made |
| `bath/warm.wav` | hot water running | made |
| `bath/shiver.wav` | cold shiver | made |
| `bath/grump.wav` | grumpy at the wrong tool | made |
| `bath/giggle.wav` | ticklish giggle | made |
| `bath/boop.wav` | nose boop | made |
| `bath/hum.wav` | happy hum under the shampoo | made |
| `bath/boing.wav` | a jump | made |
| `bath/whoosh.wav` | the sponge on its way | made |
| `bath/tap.wav` | button tap | shares `bubble_tap` |
| `bath/star1.wav`, `star2.wav`, `star3.wav` | result stars | shares `sd_star1`-`sd_star3` |

## 9. Sleep: Shh! Sleepover (`sleep/`)

| File | Plays when | Status |
|---|---|---|
| `sleep/step.wav` | a footstep in the hall (the game changes its loudness) | made |
| `sleep/stepSoft.wav` | a slipper footstep | made |
| `sleep/creak.wav` | a floorboard creaks | made |
| `sleep/paw.wav` | the cat's paws | made |
| `sleep/meow.wav` | the cat meows | made |
| `sleep/handle.wav` | the door handle turns | made |
| `sleep/doorOpen.wav` | the door opens | made |
| `sleep/doorShut.wav` | the door shuts | made |
| `sleep/chime.wav` | the hall clock chimes | made |
| `sleep/alarm.wav` *(loop)* | the alarm clock rings | made |
| `sleep/click.wav` | a click (alarm off) | made |
| `sleep/lightsOn.wav`, `lightsOff.wav` | light switch | made |
| `sleep/thump.wav` | a pillow thump | made |
| `sleep/whoosh.wav` | a pillow thrown | made |
| `sleep/rustle.wav` | blanket rustle | made |
| `sleep/giggle.wav` | a giggle | made |
| `sleep/heart.wav` | heartbeat when she's close | made |
| `sleep/tick.wav` | score tick | made |
| `sleep/good.wav` | perfect: everyone asleep in time | made |
| `sleep/safe.wav` | a close one | made |
| `sleep/bad.wav` | caught | made |
| `sleep/tap.wav` | button tap | shares `bubble_tap` |
| `sleep/star1.wav`, `star2.wav`, `star3.wav` | result stars | shares `sd_star1`-`sd_star3` |
| `sleep/coins.wav` | coins on the result | shares `coinShower` |

## 10. Feed (`feed/`)

Borrows UI sounds today; has no eating sound.

| File | Plays when | Status |
|---|---|---|
| `feed/pick.wav` | a food is picked up | made |
| `feed/give.wav` | the food is given | made |
| `feed/eat.wav` | chewing | made |
| `feed/gulp.wav` | swallowed | made |
| `feed/love.wav` | it loves the food | made |
| `feed/no.wav` | it refuses the food | made |
| `feed/back.wav` | the food goes back on the plate | made |
| `feed/platter.wav` | a plate goes by as the platter turns | made |

## 11. Club games (`club/`)

**Drop the Beat** (`club/beat/`)

| File | Plays when | Status |
|---|---|---|
| `1A.wav` … `5B.wav` (10 files), `boom.wav`, `rough.wav`, `end.wav` | the song clips, the drop, a rough transition, the ending | have |
| `club/beat/tap.wav` | tap | shares `bubble_tap` |
| `club/beat/place.wav` | a song dropped in a slot | made |
| `club/beat/link.wav` | two songs join well | made |
| `club/beat/clash.wav` | two songs clash | made |
| `club/beat/cheer.wav` | the crowd cheers | made |
| `club/beat/star.wav` | result star | shares `sd_star1`-`sd_star3` |
| `club/beat/coins.wav` | coins on the result | shares `coinShower` |

**Dance Machine** (`club/machine/`)

| File | Plays when | Status |
|---|---|---|
| `song.wav` | the song | have |
| `club/machine/hit0.wav` … `hit3.wav` (4 files) | a note hit, one per lane | made |
| `club/machine/miss.wav` | a note missed | made |
| `club/machine/fever.wav` | fever starts | made |
| `club/machine/star.wav` | result star | shares `sd_star1`-`sd_star3` |

**Hockey** (`club/hockey/`)

| File | Plays when | Status |
|---|---|---|
| `club/hockey/clack.wav` | paddle hits the puck | made |
| `club/hockey/thud.wav` | puck hits a wall | made |
| `club/hockey/horn.wav` | goal horn | made |
| `club/hockey/cheer.wav` | the crowd cheers | made |
| `club/hockey/beepLow.wav`, `beepHigh.wav` | countdown beeps | made |
| `club/hockey/win.wav` | match won | made |
| `club/hockey/lose.wav` | match lost | made |
| `club/hockey/excited.wav`, `yay.wav`, `sad.wav` | the creature's reactions | made |
| `club/hockey/tap.wav` | button tap | shares `bubble_tap` |

## 12. Park games (`park/`)

All five borrow Squishdoku, Sort and Stack sounds today.

| File | Plays when | Status |
|---|---|---|
| `park/pk_go.wav` | a round starts | made |
| `park/pk_hurt.wav` | a life is lost | made |
| `park/pk_combo.wav` | combo bonus | made |
| `park/pk_newBest.wav` | new best score | made |
| `park/pk_over.wav` | game over | made |
| **Hug** | | |
| `park/hg_lift.wav` | a creature is picked up | made |
| `park/hg_drop.wav` | put down on the grass | made |
| `park/hg_hug.wav` | two creatures hug | made |
| `park/hg_heart.wav` | a happy heart | made |
| `park/hg_wrong.wav` | the wrong pair | made |
| `park/hg_bump.wav` | they bump apart | made |
| `park/hg_worry.wav` | a creature starts to worry | made |
| `park/hg_calm.wav` | a creature is calmed | made |
| `park/hg_ouch.wav` | a creature is upset | made |
| **Squeeze** | | |
| `park/sq_tall.wav`, `sq_flat.wav`, `sq_round.wav` | the creature changes shape | made |
| `park/sq_pass.wav` | it fits through a wall | made |
| `park/sq_gold.wav` | a golden wall passed | made |
| `park/sq_crash.wav` | it hits a wall | made |
| `park/sq_peel.wav` | it peels off the wall | made |
| `park/sq_warn.wav` | a trick wall is coming | made |
| `park/sq_rush.wav` | a wall speeds up | made |
| **Seesaw** | | |
| `park/ss_send.wav` | a sleeper is sent to the plank | made |
| `park/ss_land.wav` | it lands on the plank | made |
| `park/ss_hop.wav` | it hops to another seat | made |
| `park/ss_roll.wav` | it rolls along the plank | made |
| `park/ss_creak.wav` | the plank creaks when tilted | made |
| `park/ss_noRoom.wav` | no free seat | made |
| `park/ss_wake.wav` | a sleeper wakes and yawns | made |
| `park/ss_grr.wav` | a sleeper grumbles | made |
| `park/ss_tumble.wav` | it tumbles off | made |
| `park/ss_balanced.wav` | the seesaw is balanced | made |
| **Lift** | | |
| `park/lf_button.wav` | a floor button | made |
| `park/lf_doorOpen.wav`, `lf_doorClose.wav` | lift doors | made |
| `park/lf_move.wav` *(loop)* | the lift moving | made |
| `park/lf_bell.wav` | arrival bell | made |
| `park/lf_in.wav` | a passenger steps in | made |
| `park/lf_delivered.wav` | a passenger is delivered | made |
| `park/lf_closed.wav` | a floor is closed | made |
| `park/lf_upset.wav` | a passenger gives up waiting | made |
| **Guess** | | |
| `park/gs_thump.wav` | the mystery box lands | made |
| `park/gs_reveal.wav` | the answer is shown | made |
| `park/gs_right.wav` | right guess | made |
| `park/gs_wrong.wav` | wrong guess | made |
| `park/gs_slow.wav` | too slow | made |
| `park/gs_shuffle.wav` | the choices shuffle | made |

## 13. Yard games (`Resources/Audio/yard/`)

All **made** (2026-12-28, recordings, in place of the 12 generated beeps of `Resources/Yard/sfx/`). All the Yard games share
them; the ones heard often have 3 takes, one at random each time.

| File | Plays when |
|---|---|
| `yard/tap` | button tap |
| `yard/pop` (3) | a game is picked, a pop |
| `yard/boing` (3) | trampoline or bounce |
| `yard/thud` (3) | a landing |
| `yard/swish` (3) | a slide or swing |
| `yard/whoosh` (3) | a fast move |
| `yard/splash` (3) | into the pool |
| `yard/clang` (3) | a metal hit |
| `yard/score` | a point scored |
| `yard/miss` | a miss |
| `yard/tick` | timer tick |
| `yard/win` | win |

## 14. Chests and the gem jar (`chest/`)

Everything here is generated today. The game has 26 chest materials; in recorded form they fall into 8 families. Per
family: a light hit, a heavy hit, pieces bouncing on the floor, and the chest bursting open.

| File | Plays when | Status |
|---|---|---|
| `chest/paper_hit.wav`, `paper_hitHeavy.wav`, `paper_debris.wav`, `paper_burst.wav` | paper and card chests | made |
| `chest/plastic_*.wav` (4) | plastic, candy, shell | made |
| `chest/metal_*.wav` (4) | tin, iron, steel, gold | made |
| `chest/glass_*.wav` (4) | glass, crystal, sugar, and the gem jar | made |
| `chest/wood_*.wav` (4) | wood, pine, hardwood, moss | made |
| `chest/wicker_*.wav` (4) | wicker | made |
| `chest/stone_*.wav` (4) | stone, pebble, rock | made |
| `chest/soft_*.wav` (4) | velvet, puff, cake, frosting | made |
| `chest/fall.wav` | the chest drops in | made |
| `chest/fallHeavy.wav` | a heavy chest drops in | made |
| `chest/charge.wav` | the upgrade charging up | made |
| `chest/poof.wav` | the chest changes to a higher rarity | made |
| `chest/card.wav` | a card copy lands (the game raises its pitch each time) | made |
| `chest/fly.wav` | the new card flies out | made |
| `chest/full.wav` | the last copy is in | made |
| `chest/gather.wav` | the copies rush together | made |
| `chest/bam.wav` | the big reveal | made |
| `chest/land.wav` | the new creature lands | made |

## 15. Intro (`intro/`)

| File | Plays when | Status |
|---|---|---|
| `intro/land.wav` | the box lands | made |
| `intro/open.wav` | the box opens | made |
| `intro/press.wav` | the creature is pressed | made |
| `intro/squish.wav` | the creature is let go (the game raises its pitch each time) | made |
| `intro/chime1.wav`, `chime2.wav`, `chime3.wav` | the three rising chimes | made |
| `intro/dawn.wav` | the sunrise chord | made |
| `intro/start.wav` | tap to start | shares `intro/chime3` |

## 16. Other screens (`meta/`)

| File | Plays when | Status |
|---|---|---|
| `meta/streak.wav` | the daily streak goes up | made |
| `meta/dailyClaim.wav` | a daily reward is claimed | made |
| `meta/passTier.wav` | a Level Pass tier is reached | made |
| `meta/badge.wav` | an achievement badge is stamped | made |
| `meta/roadStep.wav` | a step on the Road is reached | made |
| `meta/jarTap.wav` | the gem jar is tapped | made |
| `meta/gemPour.wav` | gems pour into the jar | made |
| `meta/charSelect.wav` | a character is selected | made |
| `meta/charEquip.wav` | a character is set as yours | made |
| `meta/charMove.wav` | a move is previewed on the Characters page | made |

## 17. The house (`house/`)

Silent today apart from movie night and the squad gathering.

| File | Plays when | Status |
|---|---|---|
| `house/roomEnter.wav` | a room is entered | made |
| `house/roomLocked.wav` | a locked room is tapped | made |
| `house/step.wav` | a creature's footstep | made |
| `house/eat.wav` | a creature eats in the kitchen | made |
| `house/shower.wav` *(loop)* | a creature showers | made |
| `house/brush.wav` *(loop)* | teeth brushing | made |
| `house/yawn.wav` | a yawn | made |
| `house/snore.wav` *(loop)* | a nap | made |
| `house/pickUp.wav` | furniture picked up | made |
| `house/place.wav` | furniture placed | made |
| `house/rotate.wav` | furniture turned | made |
| `house/remove.wav` | furniture put away | made |
| `house/paint.wav` | wall or floor changed | made |
| `house/buy.wav` | furniture bought | shares `sfx/purchase` |
| `house/vacOut.wav` | the robot vacuum leaves its dock | made |
| `house/vacLoop.wav` *(loop)* | the vacuum running | made |
| `house/vacDock.wav` | the vacuum docks | made |
| `house/needAlert.wav` | a creature is hungry, sleepy or dirty | made |
| `house/needFilled.wav` | a need is filled | made |
| `house/projector.wav` | movie night: the projector whirrs up | made |
| `house/projClick.wav` | the picture comes on | made |
| `house/screenIn.wav`, `screenOut.wav` | the movie goes full screen and back | made |
| `house/friendPick.wav` | a friend is picked for the gathering | made |
| `house/friendFull.wav` | the house is full | made |
| `house/gatherGo.wav` | the squad is sent out | made |

## 18. Ambience (`amb/`), all loops

None exist today.

| File | Where | Status |
|---|---|---|
| `amb/park.ogg` | Game Park and the Park games (birds, breeze) | made |
| `amb/yard.ogg` | the Yard (garden, far-off play) | made |
| `amb/kitchen.ogg` | kitchen and Feed | made |
| `amb/bathroom.ogg` | bathroom and Bath (dripping, water) | made |
| `amb/bedroom.ogg` | bedroom and Sleep (night, clock) | made |
| `amb/beach.ogg` | the beach (waves, gulls) | made |
| `amb/club.ogg` | the club lobby (crowd murmur) | made |
| `amb/house.ogg` | the house map and living room | made |

## 19. Creature voices (`voice/`)

None exist today; the creatures only squish.

| File | Plays when | Status |
|---|---|---|
| `voice/happy.wav` | pleased | new |
| `voice/sad.wav` | sad | new |
| `voice/sleepy.wav` | sleepy | new |
| `voice/hungry.wav` | hungry | new |
| `voice/angry.wav` | annoyed | new |
| `voice/cheer.wav` | celebrating | new |

## 20. Music (`music/`)

| File | Where | Status |
|---|---|---|
| `music/velvet_map_study.mp3` | the one track played across the menus and puzzle maps | have |
| `music/house.ogg` | the house | new |
| `music/park.ogg` | Game Park, Yard and the mini games | new |
| `music/result.ogg` | a short win tune for result cards | new |
