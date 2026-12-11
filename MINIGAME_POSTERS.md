# Mini-game poster cards (2026-12-11)

The request: "instead of having widgets of text and play i want a simple image that has the name with the same text
format as the ones in the game park and the image of the game", for every mini-game.

Every house mini-game's card is now one picture, made like a Game Park card:

- the park card's wooden frame with gold rings;
- a moment of the game in the window;
- the game's name in the park's rainbow stitched lettering.

There is no other text, no chips and no PLAY button. The whole card is the button and shrinks to 92 % while held. A
locked game shows its greyed picture with a padlock on top, and a tap says what to buy, as before.

## The games

| Where | Games | Pictures |
|---|---|---|
| Bedroom | Shh! Sleepover (can be locked) | `Resources/Posters/sleepover(-lock)` |
| Kitchen | Feed the Squad | `Resources/Posters/feed` |
| Bathroom | Bubble Scrub | `Resources/Posters/bath` |
| Backyard | Hoop Shot, Bounce Dunk, Hoop Climb, Penalty Kick, Hopscotch, Bounce Up!, Slide & Splash!, Cornhole, Ping-Pong | `Resources/Yard/page/posters/<id>(-lock)` |
| Dance Club | Drop the Beat, Dance Machine, Air Hockey | `Resources/Posters/club-<game>(-lock)`, on branch `dance-club-games` |

The "NEW GAME UNLOCKED!" reveal shows the same pictures, cut to the card's window.

## What changed for the player

- The yard cards no longer draw the player's creature live: Mittens is part of each yard poster.
- The yard's ★ Best, New! and Locked labels and the club cards' NEW! label are gone.
- The Club Games page shows its three cards side by side, scaled to fit the page width.

## Code

- `unity/Assets/Scripts/Games/Shared/PosterCard.cs`: the card (487 x 286 page units, the park card's size), its
  picture's placement, the press shrink, the hit test and the padlock.
- Used by the Sleep, Feed and Bath FlowViews and Screens, `Games/Yard/View/YardPageModel.cs` + `YardScreen.cs`,
  `Screens/Unlock/UnlockPosters.cs`, and (on `dance-club-games`) `Games/Club/ClubGamesView.cs` + `ClubGamesScreen.cs`.
- The pictures are PNGs kept as `.png.bytes` TextAssets (1508 x 946), decoded off the main thread before the page
  opens and freed when it closes (OPTIMIZATION.md).
- Deleted: `Resources/Yard/page/card/`, `Resources/Yard/page/poster/`, `Sleep/poster(-lock).png`, `Feed/poster.png`,
  `Bath/poster.png`, `Club/<Game>/poster(-lock).png`.

## Making the pictures

`tools/unity/game-posters/` (its README has the details):

1. `export-yard-scenes.mjs`, `export-club-scenes.mjs` and `render-svg.mjs` shoot each game's scene.
2. `make-posters.py` puts each scene in the park frame and letters the name (`lettering.py`).

The scene settings (what part of the scene to show, where the name goes, how wide it may be) are in `make-posters.py`.

## Merging

`dance-club-games` has an identical copy of `PosterCard.cs` and `Resources/Posters.meta` (same guids), so those merge
cleanly. `Screens/Unlock/UnlockPosters.cs` differs on both branches: keep both sides (this branch's poster-card
Sleepover and Yard, and that branch's `Club()`).

## Checks

- Off Unity: feed-test flow passes; bedroom, bath and sleep shots; pages-test `yd` (the yard row at its start, middle
  and end); unlock-test (0 bytes allocated a frame on the hoop reveal); club-page-test (4 states, taps on open and
  locked cards).
- APK size: 388.8 MB before, 396.2 MB after (+7.4 MB: the pictures are kept at full size).
- A15: see below.

## A15 (Galaxy A15, release APK)

Before = develop 70313574, after = this branch. Tour: `tools/unity/perf/tours/posters.txt` (each room's games page
opened and left; the yard row dragged both ways).

Not measured yet: the phone went offline during the builds.
