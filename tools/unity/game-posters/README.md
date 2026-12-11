# Mini-game poster cards

Every house mini-game's card looks like a Game Park card: one picture with the park card's wooden frame, a moment of the
game in its window, and the game's name in the park's rainbow stitched lettering. There is no other text and no PLAY
button. The whole card is the button. Unity draws it with `Games/Shared/PosterCard.cs`.

## What makes what

| Step | Tool | Output (gitignored, `webgame/test/out/game-posters/`) |
|---|---|---|
| Yard scenes | `export-yard-scenes.mjs` (yg-intros.js `YardGames.POSTER`, Mittens posed, old title hidden) | `yard/<id>.png` + `<id>.json` (old title box) |
| Club scenes | `export-club-scenes.mjs [repo] [beat machine hockey]` (the club sketches in `prototypes/`, HUD and words hidden) | `club/<game>.png` |
| Room scenes | the room games' tests' SVG shots drawn by `render-svg.mjs <shot.svg> <out.png> 4` | `sleep.png` (bedroom-test 7-fight), `feed.png` (feed-test video f-0600), `bath.png` (bath-test poster) |
| Posters | `python -I make-posters.py [ids...]` (+ `lettering.py`) | see below |

`make-posters.py` writes 1508 x 946 PNGs (the park card's picture size), kept as TextAssets (`.png.bytes`) and decoded
off the main thread:

- `unity/Assets/Resources/Posters/<id>.png.bytes`: sleepover, feed, bath, club-beat, club-machine, club-hockey.
  The club ones go into `$CLUB_REPO` when that is set.
- `unity/Assets/Resources/Yard/page/posters/<id>.png.bytes`: the nine yard games.
- `<id>-lock.png.bytes` for games that can be locked: the window greyed (saturate .3, brightness .78). Unity adds the
  padlock.

A new `.png.bytes` needs a `TextScriptImporter` meta (copy an existing one with a fresh guid).

## Running

```sh
export NODE_PATH=<a node_modules with playwright>
node tools/unity/game-posters/export-yard-scenes.mjs
node tools/unity/game-posters/export-club-scenes.mjs
python -I tools/unity/game-posters/make-posters.py
```

The posters' settings live in `make-posters.py` (`POSTERS`): the scene, the part to show, the name, where the name's
middle goes and its widest. The lettering (colours, stitches, outline) is in `lettering.py`.

## Checking

- Room pages: feed-test (flow) and bath-test, bedroom-test shots; yard row: pages-test `yd`; club page:
  club-page-test + `bath-test/shots.mjs`; unlock reveal: unlock-test.
