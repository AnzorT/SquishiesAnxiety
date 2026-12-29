# The unlock film (Snack Shack first)

40 seconds, 1560 x 720, 30 frames a second. Not in the app yet: waiting for an OK on the film itself.

Playtime on the lawn, Boba feels the tremor in their pearls, the quake, Corny bursts out, the house changes part by part,
the lawn, the island map, the squad in front of the new house.

- `film.js` the shots; `lib.js` camera, light, people, props; `clips.mjs` what each creature does; `mix.py` the sound (the game's own music and sounds, plus made booms, rumble and chords)
- `start.mjs`, `layers.mjs`, `prepL.mjs` the scenery cut into parts; `prepC.mjs` the creatures as pictures; `render.mjs` the frames

Run in an empty folder outside the repo (T = this folder; RIG = a folder with the prototype's creature scripts, `rive-rig.js` and the others listed in `rig/parity.mjs`):

    node $T/start.mjs && node $T/layers.mjs && node $T/prepL.mjs
    RIG=... node $T/prepC.mjs 0 3      (and 1 3, 2 3, at the same time; then once more with one small clip, so web/clips.json lists them all)
    MB=6 node $T/render.mjs F 0 3      (and 1 3, 2 3; MB = pictures blended for motion blur; a last argument "14.7-16.7" does only those seconds)
    python3 $T/mix.py
    ffmpeg -framerate 30 -i F/%04d.jpg -i mix.wav -vf scale=1300:600 -c:v libx264 -preset slow -crf 26 -pix_fmt yuv420p -c:a aac -b:a 112k -movflags +faststart film.mp4      (8.7 MB)
