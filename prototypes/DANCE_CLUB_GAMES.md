# Dance Club mini games (web prototypes)

Open `index.html` in a browser for all three in tabs, or open each game on its own:

- Drop the Beat: `dance-club/index.html` (source in `dance-club/src/`, rebuild with `node dance-club/tools/build.mjs`)
- Dance Machine: `dance-machine/demo.html` (`dance-machine/index.html` is the older version, `mockup.html` the still mockups)
- Air Hockey: `air-hockey/index.html` (`air-hockey/ideas.html` holds the feature samples)

The built files (`index.html`, `demo.html`, `rigs.js`, `cab.js`) run on their own, with no server needed.
The `tools/build.mjs` scripts read files from the full SquishiesAnxiety repo (`unity/Assets/Resources/...`),
so rebuilding only works inside that repo, under `prototypes/`.
