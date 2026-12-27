# Squish Squad: every sound file to get

Status column:
- **have** = a recorded file already exists under this exact name. Replace it with a better one under the same name and
  the game picks it up with no code change (put it in `assets/audio/` and `unity/Assets/Resources/Audio/`, same path).
- **beep** = the game makes this sound from tones and noise in code today. A file is needed, then a small code change
  to play it.
- **new** = nothing plays today (or a sound from another game is borrowed). A file is needed, then code to play it.

File names for **beep** and **new** rows are suggested names. Folders are under `Resources/Audio/`.

Format: short one-shots as mono WAV (44.1 or 48 kHz), longer stingers and music as OGG. Rows marked *(loop)* must loop
without a click.

## Totals

| Status | Files |
|---|---|
| have (replace the ones you don't like) | 144 |
| beep (generated in code, needs a real file) | 132 |
| new (nothing of its own today) | 116 |
| **All** | **392** |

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
| `sfx/back.wav` | back button | new |
| `sfx/tab.wav` | tab switched | new |
| `sfx/toggleOn.wav` | a switch turned on | new |
| `sfx/toggleOff.wav` | a switch turned off | new |
| `sfx/gem.wav` | one gem lands | new |
| `sfx/purchase.wav` | a purchase goes through | new |
| `sfx/claim.wav` | a reward is claimed | new |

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
| `squish/angry.wav` | the creature gets annoyed | new |
| `squish/happy.wav` | the creature is delighted | new |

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
| `hop/hp_lift.wav` | a creature is picked | new |
| `hop/hp_jump.wav` | it jumps over another | new |
| `hop/hp_land.wav` | it lands | new |
| `hop/hp_remove.wav` | the jumped creature pops away | new |
| `hop/hp_blocked.wav` | a move that isn't allowed | new |

## 8. Bath: Bubble Scrub (`bath/`)

| File | Plays when | Status |
|---|---|---|
| `bath/pick.wav` | a creature is picked for a bath | beep |
| `bath/splash.wav` | it jumps into the water | beep |
| `bath/plop.wav` | something drops into the water | beep |
| `bath/squeak.wav` | sponge squeak | beep |
| `bath/scrub.wav` | scrubbing | beep |
| `bath/squirt.wav` | shampoo squirt | beep |
| `bath/fizz.wav` | suds fizzing | beep |
| `bath/clean.wav` | a spot comes clean | beep |
| `bath/rinse.wav` | shower rinse | beep |
| `bath/warm.wav` | hot water running | beep |
| `bath/shiver.wav` | cold shiver | beep |
| `bath/grump.wav` | grumpy at the wrong tool | beep |
| `bath/giggle.wav` | ticklish giggle | beep |
| `bath/boop.wav` | nose boop | beep |
| `bath/hum.wav` | happy hum under the shampoo | beep |
| `bath/boing.wav` | a jump | beep |
| `bath/whoosh.wav` | the sponge on its way | beep |
| `bath/tap.wav` | button tap | beep |
| `bath/star1.wav`, `star2.wav`, `star3.wav` | result stars | beep |

## 9. Sleep: Shh! Sleepover (`sleep/`)

| File | Plays when | Status |
|---|---|---|
| `sleep/step.wav` | a footstep in the hall (the game changes its loudness) | beep |
| `sleep/stepSoft.wav` | a slipper footstep | beep |
| `sleep/creak.wav` | a floorboard creaks | beep |
| `sleep/paw.wav` | the cat's paws | beep |
| `sleep/meow.wav` | the cat meows | beep |
| `sleep/handle.wav` | the door handle turns | beep |
| `sleep/doorOpen.wav` | the door opens | beep |
| `sleep/doorShut.wav` | the door shuts | beep |
| `sleep/chime.wav` | the hall clock chimes | beep |
| `sleep/alarm.wav` *(loop)* | the alarm clock rings | beep |
| `sleep/click.wav` | a click (alarm off) | beep |
| `sleep/lightsOn.wav`, `lightsOff.wav` | light switch | beep |
| `sleep/thump.wav` | a pillow thump | beep |
| `sleep/whoosh.wav` | a pillow thrown | beep |
| `sleep/rustle.wav` | blanket rustle | beep |
| `sleep/giggle.wav` | a giggle | beep |
| `sleep/heart.wav` | heartbeat when she's close | beep |
| `sleep/tick.wav` | score tick | beep |
| `sleep/good.wav` | perfect: everyone asleep in time | beep |
| `sleep/safe.wav` | a close one | beep |
| `sleep/bad.wav` | caught | beep |
| `sleep/tap.wav` | button tap | beep |
| `sleep/star1.wav`, `star2.wav`, `star3.wav` | result stars | beep |
| `sleep/coins.wav` | coins on the result | beep |

## 10. Feed (`feed/`)

Borrows UI sounds today; has no eating sound.

| File | Plays when | Status |
|---|---|---|
| `feed/pick.wav` | a food is picked up | new |
| `feed/give.wav` | the food is given | new |
| `feed/eat.wav` | chewing | new |
| `feed/gulp.wav` | swallowed | new |
| `feed/love.wav` | it loves the food | new |
| `feed/no.wav` | it refuses the food | new |
| `feed/back.wav` | the food goes back on the plate | new |
| `feed/platter.wav` | a plate goes by as the platter turns | new |

## 11. Club games (`club/`)

**Drop the Beat** (`club/beat/`)

| File | Plays when | Status |
|---|---|---|
| `1A.wav` … `5B.wav` (10 files), `boom.wav`, `rough.wav`, `end.wav` | the song clips, the drop, a rough transition, the ending | have |
| `club/beat/tap.wav` | tap | beep |
| `club/beat/place.wav` | a song dropped in a slot | beep |
| `club/beat/link.wav` | two songs join well | beep |
| `club/beat/clash.wav` | two songs clash | beep |
| `club/beat/cheer.wav` | the crowd cheers | beep |
| `club/beat/star.wav` | result star | beep |
| `club/beat/coins.wav` | coins on the result | beep |

**Dance Machine** (`club/machine/`)

| File | Plays when | Status |
|---|---|---|
| `song.wav` | the song | have |
| `club/machine/hit0.wav` … `hit3.wav` (4 files) | a note hit, one per lane | beep |
| `club/machine/miss.wav` | a note missed | beep |
| `club/machine/fever.wav` | fever starts | beep |
| `club/machine/star.wav` | result star | beep |

**Hockey** (`club/hockey/`)

| File | Plays when | Status |
|---|---|---|
| `club/hockey/clack.wav` | paddle hits the puck | beep |
| `club/hockey/thud.wav` | puck hits a wall | beep |
| `club/hockey/horn.wav` | goal horn | beep |
| `club/hockey/cheer.wav` | the crowd cheers | beep |
| `club/hockey/beepLow.wav`, `beepHigh.wav` | countdown beeps | beep |
| `club/hockey/win.wav` | match won | beep |
| `club/hockey/lose.wav` | match lost | beep |
| `club/hockey/excited.wav`, `yay.wav`, `sad.wav` | the creature's reactions | beep |
| `club/hockey/tap.wav` | button tap | beep |

## 12. Park games (`park/`)

All five borrow Squishdoku, Sort and Stack sounds today.

| File | Plays when | Status |
|---|---|---|
| `park/pk_go.wav` | a round starts | new |
| `park/pk_hurt.wav` | a life is lost | new |
| `park/pk_combo.wav` | combo bonus | new |
| `park/pk_newBest.wav` | new best score | new |
| `park/pk_over.wav` | game over | new |
| **Hug** | | |
| `park/hg_lift.wav` | a creature is picked up | new |
| `park/hg_drop.wav` | put down on the grass | new |
| `park/hg_hug.wav` | two creatures hug | new |
| `park/hg_heart.wav` | a happy heart | new |
| `park/hg_wrong.wav` | the wrong pair | new |
| `park/hg_bump.wav` | they bump apart | new |
| `park/hg_worry.wav` | a creature starts to worry | new |
| `park/hg_calm.wav` | a creature is calmed | new |
| `park/hg_ouch.wav` | a creature is upset | new |
| **Squeeze** | | |
| `park/sq_tall.wav`, `sq_flat.wav`, `sq_round.wav` | the creature changes shape | new |
| `park/sq_pass.wav` | it fits through a wall | new |
| `park/sq_gold.wav` | a golden wall passed | new |
| `park/sq_crash.wav` | it hits a wall | new |
| `park/sq_peel.wav` | it peels off the wall | new |
| `park/sq_warn.wav` | a trick wall is coming | new |
| `park/sq_rush.wav` | a wall speeds up | new |
| **Seesaw** | | |
| `park/ss_send.wav` | a sleeper is sent to the plank | new |
| `park/ss_land.wav` | it lands on the plank | new |
| `park/ss_hop.wav` | it hops to another seat | new |
| `park/ss_roll.wav` | it rolls along the plank | new |
| `park/ss_creak.wav` | the plank creaks when tilted | new |
| `park/ss_noRoom.wav` | no free seat | new |
| `park/ss_wake.wav` | a sleeper wakes and yawns | new |
| `park/ss_grr.wav` | a sleeper grumbles | new |
| `park/ss_tumble.wav` | it tumbles off | new |
| `park/ss_balanced.wav` | the seesaw is balanced | new |
| **Lift** | | |
| `park/lf_button.wav` | a floor button | new |
| `park/lf_doorOpen.wav`, `lf_doorClose.wav` | lift doors | new |
| `park/lf_move.wav` *(loop)* | the lift moving | new |
| `park/lf_bell.wav` | arrival bell | new |
| `park/lf_in.wav` | a passenger steps in | new |
| `park/lf_delivered.wav` | a passenger is delivered | new |
| `park/lf_closed.wav` | a floor is closed | new |
| `park/lf_upset.wav` | a passenger gives up waiting | new |
| **Guess** | | |
| `park/gs_thump.wav` | the mystery box lands | new |
| `park/gs_reveal.wav` | the answer is shown | new |
| `park/gs_right.wav` | right guess | new |
| `park/gs_wrong.wav` | wrong guess | new |
| `park/gs_slow.wav` | too slow | new |
| `park/gs_shuffle.wav` | the choices shuffle | new |

## 13. Yard games (`Resources/Yard/sfx/`)

All **have**, but they are recordings of generated beeps, and all the Yard games share them. 12 files:

| File | Plays when |
|---|---|
| `tap.wav` | button tap |
| `pop.wav` | a game is picked, a pop |
| `boing.wav` | trampoline or bounce |
| `thud.wav` | a landing |
| `swish.wav` | a slide or swing |
| `whoosh.wav` | a fast move |
| `splash.wav` | into the pool |
| `clang.wav` | a metal hit |
| `score.wav` | a point scored |
| `miss.wav` | a miss |
| `tick.wav` | timer tick |
| `win.wav` | win |

## 14. Chests and the gem jar (`chest/`)

Everything here is generated today. The game has 26 chest materials; in recorded form they fall into 8 families. Per
family: a light hit, a heavy hit, pieces bouncing on the floor, and the chest bursting open.

| File | Plays when | Status |
|---|---|---|
| `chest/paper_hit.wav`, `paper_hitHeavy.wav`, `paper_debris.wav`, `paper_burst.wav` | paper and card chests | beep |
| `chest/plastic_*.wav` (4) | plastic, candy, shell | beep |
| `chest/metal_*.wav` (4) | tin, iron, steel, gold | beep |
| `chest/glass_*.wav` (4) | glass, crystal, sugar, and the gem jar | beep |
| `chest/wood_*.wav` (4) | wood, pine, hardwood, moss | beep |
| `chest/wicker_*.wav` (4) | wicker | beep |
| `chest/stone_*.wav` (4) | stone, pebble, rock | beep |
| `chest/soft_*.wav` (4) | velvet, puff, cake, frosting | beep |
| `chest/fall.wav` | the chest drops in | beep |
| `chest/fallHeavy.wav` | a heavy chest drops in | beep |
| `chest/charge.wav` | the upgrade charging up | beep |
| `chest/poof.wav` | the chest changes to a higher rarity | beep |
| `chest/card.wav` | a card copy lands (the game raises its pitch each time) | beep |
| `chest/fly.wav` | the new card flies out | beep |
| `chest/full.wav` | the last copy is in | beep |
| `chest/gather.wav` | the copies rush together | beep |
| `chest/bam.wav` | the big reveal | beep |
| `chest/land.wav` | the new creature lands | beep |

## 15. Intro (`intro/`)

| File | Plays when | Status |
|---|---|---|
| `intro/land.wav` | the box lands | beep |
| `intro/open.wav` | the box opens | beep |
| `intro/press.wav` | the creature is pressed | beep |
| `intro/squish.wav` | the creature is let go (the game raises its pitch each time) | beep |
| `intro/chime1.wav`, `chime2.wav`, `chime3.wav` | the three rising chimes | beep |
| `intro/dawn.wav` | the sunrise chord | beep |
| `intro/start.wav` | tap to start | beep |

## 16. Other screens (`meta/`)

| File | Plays when | Status |
|---|---|---|
| `meta/streak.wav` | the daily streak goes up | new |
| `meta/dailyClaim.wav` | a daily reward is claimed | new |
| `meta/passTier.wav` | a Level Pass tier is reached | new |
| `meta/badge.wav` | an achievement badge is stamped | new |
| `meta/roadStep.wav` | a step on the Road is reached | new |
| `meta/jarTap.wav` | the gem jar is tapped | new |
| `meta/gemPour.wav` | gems pour into the jar | new |
| `meta/charSelect.wav` | a character is selected | new |
| `meta/charEquip.wav` | a character is set as yours | new |
| `meta/charMove.wav` | a move is previewed on the Characters page | new |

## 17. The house (`house/`)

Silent today apart from movie night and the squad gathering.

| File | Plays when | Status |
|---|---|---|
| `house/roomEnter.wav` | a room is entered | new |
| `house/roomLocked.wav` | a locked room is tapped | new |
| `house/step.wav` | a creature's footstep | new |
| `house/eat.wav` | a creature eats in the kitchen | new |
| `house/shower.wav` *(loop)* | a creature showers | new |
| `house/brush.wav` *(loop)* | teeth brushing | new |
| `house/yawn.wav` | a yawn | new |
| `house/snore.wav` *(loop)* | a nap | new |
| `house/pickUp.wav` | furniture picked up | new |
| `house/place.wav` | furniture placed | new |
| `house/rotate.wav` | furniture turned | new |
| `house/remove.wav` | furniture put away | new |
| `house/paint.wav` | wall or floor changed | new |
| `house/buy.wav` | furniture bought | new |
| `house/vacOut.wav` | the robot vacuum leaves its dock | new |
| `house/vacLoop.wav` *(loop)* | the vacuum running | new |
| `house/vacDock.wav` | the vacuum docks | new |
| `house/needAlert.wav` | a creature is hungry, sleepy or dirty | new |
| `house/needFilled.wav` | a need is filled | new |
| `house/projector.wav` | movie night: the projector whirrs up | beep |
| `house/projClick.wav` | the picture comes on | beep |
| `house/screenIn.wav`, `screenOut.wav` | the movie goes full screen and back | beep |
| `house/friendPick.wav` | a friend is picked for the gathering | beep |
| `house/friendFull.wav` | the house is full | beep |
| `house/gatherGo.wav` | the squad is sent out | beep |

## 18. Ambience (`amb/`), all loops

None exist today.

| File | Where | Status |
|---|---|---|
| `amb/park.ogg` | Game Park and the Park games (birds, breeze) | new |
| `amb/yard.ogg` | the Yard (garden, far-off play) | new |
| `amb/kitchen.ogg` | kitchen and Feed | new |
| `amb/bathroom.ogg` | bathroom and Bath (dripping, water) | new |
| `amb/bedroom.ogg` | bedroom and Sleep (night, clock) | new |
| `amb/beach.ogg` | the beach (waves, gulls) | new |
| `amb/club.ogg` | the club lobby (crowd murmur) | new |
| `amb/house.ogg` | the house map and living room | new |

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
