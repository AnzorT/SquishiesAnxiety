# Creature cards: the design kit

The creature trading cards the Unity app shows, style B "Shiny Collector", which the owner picked on 2026-12-04. They
replaced the old "cards v6" (`cards4`) cards, which were deleted from the Unity app.

`HANDOFF.md` is the designer's hand-off note, kept as delivered. It covers the layers, the measurements and the motion.
`card-spec.json` has the exact numbers.

## What's here

| Path | What |
|---|---|
| `creature-cards.js` | The generator and the source of truth: `CreatureCards.svg(group, rarity, { name, art, no, layer?, static? })`. Runs in a browser and in node. |
| `card-spec.json` | Measurements, colours, the layer stack and the animation specs, from the designer. |
| `fonts/` | Fredoka 600 and 700 (woff2) and the OFL licence. |
| `art/<key>.svg\|png` | The creature in each card: a still of its rig (see below). |
| `HANDOFF.md` | The designer's note. |

## What isn't the designer's

- **8 groups had no design.** The hand-off drew Pet Shop, Snack Shack and Fruit Patch. `creature-cards.js` v3c adds
  `sceneMore` and `emblemMore`, which give the app's other groups a scene and a medallion in the same style. Those groups
  are Ocean Pals, Forest Friends, Sky & Stars, Dreamland, Sweet Bakery, Spooky Squish, Masked Heroes and Elemental
  Heroes. To use the designer's versions when they arrive, swap those functions; the frame, rarity and panel code stay.
- **Art for the other 60 creatures.** The designer's `art/` covered the 59 creatures of their three groups. The others
  come from the design prototype (`export/tripo/<key>/<key>-card.png`, else `<key>-front.svg`), which is the same rule
  the designer's own files follow. File names use the app's keys (`mamapaws`, `chefbun`), not the hand-off's slugs.
- **The locked look** (a creature not owned yet, in the Characters row): the frame and scene are greyed, the creature
  is a dark silhouette, and the padlock sits on it. The ribbon at top right, where the old padlock went, stays visible.

## Making the app's pictures

```bash
npm i --no-save playwright upng-js
node tools/unity/export-creature-cards.mjs            # every creature, ~2 min
node tools/unity/export-creature-cards.mjs --keys mittens,bao --only reveal
```

It writes:
- `Resources/Characters/card/<key>[-locked].png.bytes`: the Characters row.
- `Resources/Characters/gs/card/<key>.png.bytes`: the loading screen's deal.
- `Resources/CreatureCards/reveal/<key>.png.bytes`: the chest reveal.
- `Resources/CreatureCards/fx/<rarity>.png.bytes`: the sparkles.

It also updates `Characters/characters.json`. `tools/unity/export-pages.mjs` calls the same code when it exports the
Characters page. A new creature needs its art in `art/` and a run of the tool.

**Every creature's `art/` is drawn from its live rig** (2026-12-08, the owner: "the character cards are not updated with
the new designs of the characters"). The designer's and the prototype's pictures were older than the rigs (the V7
characters, the model fixes), so a card showed a creature that no longer looked like the one on the stage.
`node tools/unity/rig-card-art.mjs` writes each one as the compiled rig's markup (at rest, facing you, no border look, no
ground shadow, with the old art's fabric grain) and makes the cards again. Run it after a rig changes. It needs
`webgame/test/out/unity-webgame` (the webgame build's output, which `tools/unity/rig-test` reads).

**Frybo's `art/frybo.png` is drawn from his live rig, not from his art** (2026-12-08). The design gave him a round bundle
of 17 fries on 2026-12-05 and drew his V7 card from his rig the same way; his art (`export/tripo/frybo`, the hand-off's
`frybo.svg`) still has the old 5 straight fries. `node tools/unity/frybo-stills.mjs` draws it again (and his other still
pictures) and makes his cards.
