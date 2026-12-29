# The unlock films (one per house design)

1560 x 720, 30 frames a second. Not in the app yet.

- **Snack Shack** (40 s, approved): playtime on the lawn, Boba feels the tremor in their pearls, the quake, Corny bursts out, the house changes part by part, the lawn, the island map, the squad in front of the new house.
- **Fruit Patch** (44 s, waiting for an OK): the squad bakes in the kitchen, the lamps die, the star floats off the cake and out of the window, they run after it, a winged shadow rises in front of the moon: Tutti. Tutti turns the night into morning and changes the house, the lawn and the island.

Files, shared: `kit.js` the film machine (layers, light, title, frames), `lib.js` camera, light, people, props; `clips.mjs` helpers for what a creature does; `mixkit.py` the sound tools and the last mix; `start.mjs`, `layers.mjs`, `prepL.mjs` the scenery cut into parts; `prepC.mjs` the creatures as pictures; `render.mjs` the frames.
Files, per film: `snack.js` / `fruit.js` the shots, `clips-snack.mjs` / `clips-fruit.mjs` the acting, `mix-snack.py` / `mix-fruit.py` the sound (the game's own music and sounds, plus made booms and chords), `kitchen.mjs` the kitchen (fruit only).

Run in an empty folder outside the repo (T = this folder; FILM = snack or fruit; RIG = a folder with the prototype's creature scripts, `rive-rig.js` and the others listed in `rig/parity.mjs`):

    export FILM=fruit
    node $T/start.mjs && node $T/layers.mjs && node $T/kitchen.mjs && node $T/prepL.mjs
    RIG=... node $T/prepC.mjs 0 3      (and 1 3, 2 3, at the same time; then once more with one small clip, so web/clips.json lists them all)
    MB=6 node $T/render.mjs F 0 3      (and 1 3, 2 3; MB = pictures blended for motion blur; a last argument "14.7-16.7" does only those seconds)
    python3 $T/mix-$FILM.py
    ffmpeg -framerate 30 -i F/%04d.jpg -i mix.wav -vf scale=1300:600 -c:v libx264 -preset slow -crf 26 -pix_fmt yuv420p -c:a aac -b:a 112k -movflags +faststart film.mp4      (about 9 MB)

A new film: its own `<name>.js`, `clips-<name>.mjs` and `mix-<name>.py`; nothing in the shared files changes.
