# Squish Squad creature cards: hand-off

These are the creature card designs for Squish Squad. The style is **B "Shiny Collector"**, picked by the owner on Dec 4 2026. They are trading cards: a foil frame, a full-art scene, the creature, and a dark name panel.

The set covers **3 groups × 5 rarities** (Pet Shop, Snack Shack, Fruit Patch × Common, Rare, Epic, Legendary, Rainbow). That makes 15 designs, plus a finished card for each of the 59 creatures in those groups. The other groups have no designs yet.

Open `cards/all-cards.jpg` to see everything, `layers/stack-guide.jpg` to see how one card is built, and `web/preview.html` to see the cards live with their animations.

## What's in here

| Path | What |
|---|---|
| `cards/<group>/<rarity>_<slug>.png` | Every creature's **finished card**, 680 × 982 PNG (no animation). |
| `cards/all-cards.jpg` | Overview of all 59 cards. |
| `layers/png@2x/` | The card split into **stackable layers**, all on the same 1360 × 1964 canvas (2× of 680 × 982). |
| `layers/svg/` | The same layers as static SVG (vector). The text uses Fredoka from `web/fonts`. |
| `layers/masks/` | `card_mask` (the card silhouette) and `window_mask` (the art window), as SVG and PNG@2x. |
| `layers/stack-guide.jpg` | Picture of the stacking order. |
| `art/<slug>.svg/png` | The creature art used on the cards. It is copied from the design project (`export/tripo/...`). |
| `roster.json` | The 59 creatures: `id`, `slug`, `name`, `group`, `rarity` (0 common … 4 rainbow), `no` (card number) and `art`. |
| `spec/card-spec.json` | All measurements, colours, text styles, the layer list and the animation specs. **Use this for exact numbers.** |
| `web/creature-cards.js` | The generator and the source of truth. `CreatureCards.svg(group, rarity, { name, art, no, layer?, static? })` returns an SVG string. `CreatureCards.mount(el)` builds the design page. |
| `web/preview.html` | Open it in a browser. Shows all 15 designs with real creatures, the ‹ › picker and animations. Works offline. |
| `web/fonts/` | Fredoka 600 and 700 (woff2) and the OFL licence. |

## Three ways to use it

1. **Ready-made images.** Use `cards/<group>/<rarity>_<slug>.png` as-is. This is the simplest option and fine for lists and thumbnails. The cards have no animation, and any new creature or new art needs a re-render (see "Re-rendering" below).
2. **Build each card from layers.** This is recommended for the game, because it covers any creature, sharp text and animation. Stack these at (0,0) on the same canvas:
   1. `back_<rarity>`: the aura behind the card. It exists only for epic, legendary and rainbow, and reaches past the card edge.
   2. `bg_<group>_<rarity>`: the scene inside the window.
   3. The **creature art**, fitted (keep aspect) into the rect **x 80, y 142, w 520, h 558**, aligned to the bottom centre (canvas px at 1×; double them for @2x).
   4. `fg_<group>_<rarity>`: the frame, ornaments, name panel, stars, rarity and group labels, medallion and rarity sash. The window area is transparent.
   5. **Text:**
      - The name is centred at (340, 776) in Fredoka Bold, white, with a 4 px dark `#0a0418` outline. Font size is `min(64, 440 / (max(4, len) * 0.56))`.
      - The number is the text `No. 026`, left-aligned at x 98 and vertically centred at y 882, in Fredoka SemiBold 17, white at 70 % opacity.
   6. `fx_<rarity>`: the sparkles, for epic, legendary and rainbow. Pulse their alpha.
   7. **Shine sweep**, drawn in-engine and clipped to `card_mask`. Its spec is in `card-spec.json → animation.shine`.

   `layers/stack-guide.jpg` shows this order. I checked that stacking the layers reproduces the finished card (largest difference 15/255, only on anti-aliased edges).
3. **On the web,** load `web/creature-cards.js` and call `CreatureCards.svg(...)`:
   - `layer: 'back' | 'bg' | 'creature' | 'fg' | 'text' | 'fx' | 'shine'` returns one layer.
   - `static: true` strips the SMIL animations.

## Rarity and group at a glance

- **Rarity sets the foil and its ornaments.**
  - Pearl Foil (common): pearl studs.
  - Sapphire Foil (rare): silver curls, blue gems, diamonds.
  - Amethyst Foil (epic): gold curls, purple gems, star jewel, glitter.
  - Gold Foil (legendary): big gold curls, ruby and sapphire gems, heart jewel, sunburst.
  - Rainbow Holo (rainbow): holo foil, crystals, rainbow star jewel, bubbles.

  Stars lit = rarity + 1. Each rarity also sets the scene lighting: day, cool day, twilight with stars, golden hour with rays, pastel dream with a rainbow.
- **Group sets the scene and the medallion.**
  - Pet Shop: a cosy room, with a paw medallion.
  - Snack Shack: a diner, with a fries-cup medallion.
  - Fruit Patch: an orchard, with a strawberry medallion.
- **Card number** (`No.`) is the creature's position in `SquishSquad.ROSTER` + 1. It is already in `roster.json` as `no`.

## Notes for the Unity app

- **Fonts:** the app already has the two weights the cards use: `unity/Assets/Resources/Fonts/Fredoka_700Bold.json` (name) and `Fredoka_600SemiBold.json` (No.). The rarity and group labels are already drawn into the `fg` layer.
- **Memory:** a 1360 × 1964 RGBA layer is about 10.7 MB once decoded. Stacking 2–4 of them per card adds up quickly in scrolling lists. Two options:
  - Use the finished 680 × 982 cards (or a smaller size) for lists, and the layers only for big views such as a chest reveal or a card detail screen.
  - Use GPU texture compression (ASTC or ETC2) and downscale the layers to the size actually shown.
- **Performance rules:** the repo's `CLAUDE.md` asks that every new Unity feature, screen or effect follows `OPTIMIZATION.md`. It also asks that the release APK is measured on the Galaxy A15 with `tools/unity/perf/lab.sh`, with before and after numbers. That applies when these cards go in.
- **Where they could go:** the cards aren't used anywhere yet. In the design project, All Creatures, Squad Select, the shop and Chest Smash still use the older `cards4` look. In Unity, `Roster.cs` and `ChestSmashView.cs` read `Resources/Chests/cards4.json`. Swapping in the new cards is a decision for the owner.

## Re-rendering (new creatures, art changes, other sizes)

`web/creature-cards.js` is the source of truth. To get any card or layer as an image, render `CreatureCards.svg(group, rarity, { name, art, no, static: true })`, optionally with `layer`, in a headless browser. For example, use Playwright on a 680 × 982 viewport with `deviceScaleFactor` 1 or 2, and load the Fredoka font from `web/fonts` first. The PNGs in this zip were made exactly that way, then palette-compressed with libimagequant (256 colours, which looks the same and is about 5× smaller).
