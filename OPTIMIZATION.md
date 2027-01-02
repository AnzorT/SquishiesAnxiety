# Optimization: keep the Unity app at 60 fps on the phone

**Follow this for every new feature, screen, animation or effect in `unity/`, before calling it done.** Section 0 is
how to work; Claude Code reads it first, every time. Section 1 holds the rules, section 2 the measuring, section 3 what
to look at when a number is off, section 4 the report, and sections 5 to 9 the latest rounds' results.

On 2026-11-27 the APK ran at 4 fps and Android closed it for running out of memory; the React Native app ran at ~60.
Every rule below is a cause found and measured on the phone since then (rounds 1–5). The phones: the Galaxy A15 (Mali-G57
MC2 GPU, 90 Hz screen, the app asks for 60 Hz, 3.6 GB RAM) until round 4; the team's Galaxy A16 SM-A165F (`RF8Y80NPX2A`,
3.7 GB RAM) from round 5 on. "The A15" in older rules means the phone of that time. The budget is the same on both.

## 0. For Claude Code: how to build anything new so it stays at 60 fps

**This applies to every new feature, screen, popup, animation, effect or game in `unity/`, and to every change to one.**
It isn't done until it's measured on the phone and within the budget below. The user asked for this (2026-11-27,
again 2026-12-19): new work must not bring back the lag that rounds 1–5 removed. Nothing here is optional. If a rule
can't be kept, say so to the user before building, with the reason and what it will cost.

### 0.1 The steps, in order

1. **Read before writing code.** Read the budget (next section) and section 1's groups for what you're adding (table
   0.2). Find the closest thing the app already does (a screen with a cover, a popup, a moving effect, a live
   creature) and copy its pattern. The rules name the files. Don't invent a new way to draw, load or animate.
2. **Measure the "before"** on the phone, before changing anything: a release APK of the commit you start from, and
   `tour.sh` (0.3) on the screens you'll touch, plus the screen you open them from. For a new screen, measure the one it
   opens from now, and write a tour file for the new screen as you build it (`tools/unity/perf/tours/`).
3. **Build it with the patterns of 0.2**, keeping every "never" in 0.2.
4. **Check it on the PC as you go** where a harness exists (`screens-test`, `shop-test`, `yard-test`, `rig-test`,
   `loading-test alloc`: garbage and markup per frame). That catches per-frame allocation and redraws early, but it
   says nothing about speed: the PC is ~7x faster than the phone.
5. **Release build, install, run the tours twice** (0.3). Never judge speed in the Editor, on the PC, or from a debug
   build.
6. **Compare with "before" against the "done" bar (0.4).** A number off: section 3's table, fix the biggest measured
   cost first, A/B a suspicion with a PerfLab switch on the same APK before changing code. A fix that makes something
   else worse is reverted, and the revert's commit says so.
7. **Report** (0.5) and update this file: a new cause found gets a rule in section 1, and a screen whose numbers moved
   gets its row updated.

### 0.2 What to use for what you're adding

| you're adding | use | rules to read in section 1 |
|---|---|---|
| a new screen or page | a `Screens/` view on `ScreenViewHost` with `MakeCover` (built a few ms a frame under its cover), or `IStagedScreen` + `PieceStage` stepped in `Frame()` (`Games/Park/ParkGameScreen.cs`). `Pieces()` keeps each piece's markup in a field and remakes it only when what it shows changes (`Kit.Staged(list, k, cache)`). Its pictures decoded ahead (`PngAhead`, `Jpeg`), a few a frame under the cover. Its big background kept on the device (`BakedCache`). Its pieces freed when it closes. | "Opening work goes behind a cover", "What's drawn while a screen opens waits its turn", "A screen's hub opens staged too", "A screen view's `Pieces()` runs every frame", "Free big pictures" |
| a popup or overlay | the same, as `App/DailyPopup`: its `ScreenHost` disposed when it's gone and made again for the next one. One shown again within a screen is kept, not freed. | "Free big pictures", "A cover shown again is kept, not freed" |
| something that moves, turns, scales or fades (a button, a card flying, a pulse, a shine) | drawn **once**, then `UiPiece.Transform` / `Opacity`. Press = shrink to 92 % about its centre. Faded to 0 = switched off. | "Something that only moves… is drawn once", "A picture faded to 0 is switched off" |
| something whose drawing changes (a counter, a bar filling, a card narrowing) | the unchanging part and the changing part as separate pictures. Only the changing one is redrawn, and only when its markup changes. Cut it to its content's box. | "A picture that changes in steps keeps what doesn't change apart", "A picture redrawn every frame is as small as its content" |
| particles, confetti, coins flying, a burst | each thing drawn once, then moved. The small particles go in one cropped piece on a grid. Pieces are reused by slot, and many appearing at once are spread over a few frames (`ChestEngine.DrawSplit`). No `lighter` blending. | "An effect with many moving things is pieces" |
| a character animating | the full-body rig (`CreatureView` / `NativeRig`), never a flat still. Its texture is the size shown, at 2x MSAA. Mounted later while a screen opens (`CardPieces.MakeLiveLater`, `NativeRig.CreateLater`). Held (GameObject off) when not shown. Calls into the rig go through `NativeRig.AfterStep` / `RigThread.PostLong`, never per frame in `Update`. | "Live creatures", "A hidden creature holds still", "Live characters made while a screen opens are mounted later", "Calls into the rig's realm", "Mounting a rig…" |
| a new creature or rig design drop | count its layers and garbage off the phone first, old against new (`rig-test layers`, `allocall`, `jsalloc`) | "Layers cost a target each", "The rig's garbage depends on the creature" |
| something turning in 3D | each face drawn flat once and projected on a mesh grid (`SortDoorPiece`) | "A thing that turns in 3D is drawn flat once" |
| a whole-screen colour, dim or vertical gradient | `UiPiece.SetColor` / `SetVGradient`, not an SVG | "A whole-screen solid or top-to-bottom gradient" |
| a list, grid or row of many small pieces | made once and kept by a key (`PageDraw.Keyed`), moved by its `M`. Only what's in view is in the markup, and its background scrolls with it. | "Many small drawn pieces on a page" |
| a big or detailed picture (a room, a backdrop) | drawn in tiles, a few a frame (`BakePlan` / `BakeJob`), kept on the device (`BakedCache`). Check its layers with `vlog=N`: hundreds is a spike. | "A big picture is drawn in small tiles", "Big pictures drawn from the same markup", "A shape's opacity is no layer" |
| a yard game or scene | Squish Stack's look (`YG.ST` pieces). Layers followed as elements (`YardScreen.LayerRuns`), sparse pictures as tiles, a moving camera as `yg-cam`. | "A yard game's layer", "A yard layer whose whole picture changes every frame", "A sparse picture is drawn as its tiles" |
| new pictures in `Resources/` | an import rule in `Editor/ProjectSetup.cs` (`MenuArtImport`); check with `texdump=N` | "A new folder of pictures under `Resources/` gets an import rule" |
| sounds | `loadInBackground`, set in `Audio/Editor/AudioImport.cs` | "Sounds a screen loads when it opens" |
| an SDK (ads, analytics…) | started when first used, destroyed when nothing uses it | "SDKs start when first used" |
| a new camera | `allowHDR = false; allowMSAA = false;`, and the menu's camera switched off while it's up | "One camera draws a screen", "New cameras" |

**Never:**
- In `Update` / `LateUpdate` / `OnGUI` or `Pieces()`: allocating (`new` arrays, lists or strings, LINQ, string
  building, `new GUIStyle`) or `Debug.Log`. Measuring logs go behind `PerfLab` switches.
- An SVG redrawn every frame when it only moves, or a whole-screen picture redrawn for a small change.
- A `mask`, `filter`, group `opacity` or `plus-lighter` in anything repeated or drawn every frame (each one is a layer).
- A filter inside a pattern tile or a list.
- A `RenderTexture` with `antiAliasing > 1` kept alive, or temporary textures of ever-new sizes.
- `ReadPixels` / `GetPixels` of a render texture while a screen opens.
- `NativeRig.Create` for several creatures in one frame, or `RigThread.Run` in a per-frame loop.
- Turning the rigs' frame-rate guard back on, or undoing a setting `ProjectSetup.cs` enforces ("Settings that must stay").

### 0.3 Build, install and measure

- **Phone:** the team's Galaxy A16 SM-A165F, serial `RF8Y80NPX2A` (3.7 GB RAM; rounds 5 and 6 were measured on it).
  Pass `SERIAL=RF8Y80NPX2A` to every script: `alltours.sh` defaults to the older A15 `RF8Y80NPS1B`, which is flaky
  (`adb kill-server`, then `wait-for-device`, or replug it). Wake the phone first. The user may be using it and is
  signed in. Check battery and thermal before a long run (`dumpsys battery`, `dumpsys thermalservice`: status 1 =
  warm, ~1.5x slower, so let it cool). **Never tap an ad.**
- **Build:** never in `unity/` itself (the Editor holds its lock). Use a copy outside the repo, synced with
  `robocopy unity\<Assets|Packages|ProjectSettings> <copy>\<same> /MIR` from PowerShell. Never pipe robocopy into
  `Select-Object`; keep the copy's `Library` for ~6–10 min builds. First `adb kill-server`, then
  `"<Unity>/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe" start-server`. Then
  `"C:/Program Files/Unity/Hub/Editor/6000.3.0f1/Editor/Unity.exe" -batchmode -quit -projectPath <copy> -buildTarget
  Android -executeMethod SquishSquad.EditorTools.CiBuild.BuildAndroid -customBuildPath <copy>/Builds/Android/SquishSquad.apk
  -logFile <log>`. Success is `[CiBuild] Android build: Succeeded` in the log; a Gradle failure shows as "What went
  wrong". Never kill a build in its C++ stage (stale objects: delete the copy's `Library/Bee/artifacts/Android/d8kzr`
  and `il2cppOutput`, then a ~30 min rebuild). One build at a time on this PC, even across sessions (they share the
  Gradle daemon). Never build while a tour runs (the build restarts adb). Keep every APK under its own name to A/B
  and reinstall.
- **Install:** `adb -s RF8Y80NPX2A install -r <apk>` (keeps the sign-in).
- **Tours** (`tools/unity/perf/`): `SERIAL=RF8Y80NPX2A bash tour.sh tours/<tour>.txt <name> [switch=value …]` runs a
  tour file's steps and writes `out/tour-<name>.txt` (the table) and `.log`. `alltours.sh <prefix> [tours…]` runs every
  screen's tour. `node compare.mjs --before out/tour-a.log … --after out/tour-b.log …` gives the before/after table.
  `node garbage.mjs <log>` gives the KB of garbage a frame per step. Tour file format: tour.sh's header (`start`,
  `step <name> [open=S]`, `tap X Y` in the phone's sideways px 2340 x 1080, `wait`, `swipe`, `hold`, `drag`, `back`,
  `shot`). `lab.sh` / `house.sh`: a single screen's `[Perf]` lines, GPU work and memory.
- **Read the "shown" columns** (SurfaceFlinger: what the screen really showed), not Unity's fps alone. Run every
  measurement twice: one run can be noise. Switches (section 2's table) go after the tour's name: `allocparts=1` for who
  makes garbage, `vlog=N` for slow pictures, `creatures=0` / `hide=` / `filters=0` for what a part costs, `gcdiv=N` for the
  collector.
- **Leave the phone as found:** no `perflab.txt` in `/sdcard/Android/data/com.plushcrush.unity/files/`, and
  `settings get global stay_on_while_plugged_in` back to what it was (15). Tell the user which APK is installed now.

### 0.4 Done means

On every step of the feature's tours, and the screens around it, release APK, both runs:
- **frames missed** ("shown", intervals over 25 ms): 0 while in use, and never more than "before"
- **p95**: 16.8 ms (one vsync); **fps** while used ≥ 58
- **opening** (the worst frame right after the tap that opens it): ≤ 100 ms, with a cover or the screen before kept up
  until it's ready (no blank or half-drawn frame)
- **garbage**: no new per-frame allocation (`allocparts=1` / `garbage.mjs` no higher than "before" on the screens around
  it; a still screen ~0)
- **memory** (`TOTAL PSS`): no more than "before" plus what the feature really needs (say how much), and freed when it closes
- **0 errors** in the log while measuring
- **no screen around it got worse.** If one did, fix it or revert, and say so.

A goal it can't meet (the phone's limit, a design that needs a whole-screen redraw) is told to the user with the
numbers and the options. It's never left out of the report.

### 0.5 Report to the user

A table per screen the feature touches: **fps min, p95, worst frame, frames missed, opening ms, memory**, before → after,
with both runs ("a / b"). Below it: what improved, what got worse, what was tried and reverted, and which APK is on the
phone. Numbers measured on the phone only, never estimated. Never promise a frame rate without measuring it.

## The budget

| | must stay under | why |
|---|---|---|
| frame time | p95 16.7 ms, ~60 fps | a frame that misses 16.7 ms shows for 33 ms: a stutter |
| main thread's work (`[Perf]` "main thread's work") | ~12 ms | the rest of the frame is Unity's own and the vsync wait |
| GPU work (lab.sh "gpu work … at top clock") | ~10 ms | the GPU clock rises to cover more, then it can't |
| app memory (lab.sh "TOTAL PSS") | ~1.0 GB | Android closed the app at 1.4–2.1 GB, in the foreground |
| one-off hitch (opening a screen) | 100 ms (2026-12-01; it was ~0.5 s) | MY HOUSE once froze 15–30 s |
| errors in the log while measuring | 0 | each one costs ms: Android writes its stack trace |

**Where every screen stands now: the round-3 table that was in `UNITY_LEFT.md` (removed 2026-12-18; see git history, "Speed on the phone, round 3", 2026-12-01).** Where they
stood on 2026-11-27, with GPU work and memory:

| screen | fps | p95 | GPU work | memory |
|---|---|---|---|---|
| intro, "Tap the box!" | 59–60 | 16.7 ms | ~4 ms | ~0.82 GB |
| intro, after the first tap | 58–60 | 16.7 ms | ~7 ms | ~0.95 GB |
| menu | 59–60 | 16.7 ms | 3–6 ms | ~0.75–0.8 GB |
| park | 57–59 | 16.7 ms | ~9 ms | ~0.8 GB |
| Characters | 59–60 | 16.7 ms | ~3 ms | ~0.90 GB (build 17, 2026-11-27) |
| Settings (2026-11-28 redesign) | 60 | 16.7 ms | ~2 ms | ~0.76–0.82 GB; 0 GCs in 2 s (was 5, +29 MB of garbage in 2 s) |
| Settings, release (DEVELOPER hidden; 2026-11-28 evening build, ub0c 18:55) | 59–60 | 16.7 ms | 3.3–3.5 ms (the 09:03 build: 2.1–2.3 on the same day; same pieces less the FPS switch's 4, same fill: the change came with the working tree's VectorShow / renderer changes, not Settings) | 0.75–0.77 GB; 0–1 GCs in 2 s |
| Characters, MOVES open / scrolled | 59–60 | 16.7 ms | ~4 ms | ~0.87–0.92 GB |
| Daily Spin, Collect (the coins flying into their counter; 2026-12-04, `spin=6`) | 60 | 16.7–16.8 ms | ~5 ms, at most 7.5 (gems 8.1) | ~1.02–1.08 GB (the same with `spinfly=0`) |
| MY HOUSE | 51–57 | 33 ms | ~3 ms | ~1.0 GB (CPU-bound: the rig's step; open issue) |
| MY HOUSE, opening its Catalog / Renovate / map (one-off, worst frame) | 150 / 183–250 / 200 ms (were 1984 / 517 / 1050) | | | MY HOUSE's own opening: ~1 s, open issue |
| Squish Hop, playing (3 characters) | 43–48 (was 35–42) | 33 ms | — | CPU-bound: the rig's step, 13 ms on its thread; open issue |
| other games, yard | not measured yet | | | |

## 1. While writing the feature

### Vector drawing (`Vector/Gpu/VectorRenderer.cs`, `Ui/UiPiece.cs`)
The A15's GPU draws in tiles: every switch of render target moves that whole target through memory. Most of the 4 fps
came from that.

- [ ] **A picture drawn once is kept resolved, never as an MSAA target.** Use `UiPiece.SetSvg`, or
  `VectorRenderer.Plain(...)` + `RenderBaked(scene, rt)` for your own texture. Never keep a `RenderTexture` with
  `antiAliasing > 1` alive. Check: `grep -rn "antiAliasing = [248]" unity/Assets/Scripts` should list only a temporary
  that's released at once, and the live creatures (`PerfLab.Msaa`).
- [ ] **Something that only moves, turns, scales or fades is drawn once** and moved with `UiPiece.Transform` /
  `Opacity` (the intro's ring, drawn again every frame: ~3 ms of the GPU's work a frame, and a picture redraw on the
  CPU every frame). Set `UiPiece.Mipmapped` if it's shown
  much smaller than drawn. Only content that really changes is redrawn, and only when its markup changes (`SetSvg`
  skips unchanged markup).
- [ ] **A picture redrawn every frame is as small as its content**, not a whole-screen piece (the intro's sparks were a
  2813 x 1294 texture redrawn every frame; now cut to the sparks' box, on a grid so the texture isn't remade each frame).
- [ ] **Live creatures**: their texture is the size shown on screen (`CreatureView` logs "drawing live: texture … quad
  size …": they should match), 2x MSAA (`PerfLab.Msaa`), no more.
- [ ] **Layers cost a target each.** A `mask`, a `filter`, `opacity` on a group of several shapes, or `plus-lighter`
  forces a layer: a target of its own, and a reload of the target it's put back on. A `clip-path` alone doesn't (drawn
  in place with the stencil). Keep layers out of anything repeated or drawn every frame. `vlog` (section 3) counts them.
  A new design drop of the creature rig: count its layers a frame off the phone first, old rig against new
  (`dotnet run -c Release --project tools/unity/rig-test -- layers dance <keys>`, a build on each Gen with `-p:GEN=<dir>`;
  `LAYERS_AT=N` names each layer and why). 2026-12-07, V7's rig: the Pet Shop creatures' ear masks (`earSlide`) +4 a frame.
- [ ] **Filters** (blur, shadows, colour matrix) work over their SVG filter region: keep it tight (the default is the
  element's box -10 % / 120 %). Never put a filter inside something repeated (a pattern tile, a list).
- [ ] **SVG `<pattern>` fills** go through `House/PatternTex.cs` (each tile drawn once into a repeating texture), not
  `PatternExpand`, which copies the content into every tile: a house room came to 22,149 shapes and 107 blurs, one
  render of 15.9 s. A new screen that renders markup with patterns calls `PatternTex.Prepare` before compiling (as
  `HouseRoomView.RenderNew` does) and gives `Used` to the renderer's `Images`.
- [ ] **Many small drawn pieces on a page (chips, list rows) are made once and kept by a key**, not by their markup:
  build the SVG once, give the `PageDraw` a key starting with `PageDraw.Keyed`, and move it each frame by its `M`
  (Characters' MOVES, `Menu/CharactersMoves.cs`). `CharactersPageView` keeps 64 and drops the least recently drawn;
  free a group of them when its part closes (`DropSvgs`).
- [ ] **Temporary textures come in repeating sizes.** `RenderTexture.GetTemporary` / `GetTemporaryRT` with a new size
  each time (a region, a box) makes a new texture each time, and they pile up within the frame (2.1 GB in the house:
  Android closed the app). Round sizes up as `VectorRenderer.Bucket` does.
- [ ] A big vector render (a whole room at 4x) is fine **once**, when the screen opens, never per frame. Time it with
  `vlog` if the screen opens slowly.
- [ ] **A screen that opens with many drawn pieces doesn't draw them all in one frame.** Draw what frames it first and
  the rest one a frame, fading in (`HouseShopView`: the book, header and tabs the frame the Catalog opens, then a card a
  frame). Before, the Catalog drew its book and 12 cards (each card its furniture's whole SVG, 50–150 ms of the A15's
  CPU) in one frame: a 2 s freeze. Only what's in view goes into a scrolled strip's markup (Renovate's tray).
- [ ] **A whole-screen solid or top-to-bottom gradient** (a dim, a veil, the map's sea) is `UiPiece.SetColor` /
  `SetVGradient` (a 1 x 1 / 1 x 256 texture stretched), not an SVG: as an SVG it goes through a 4x MSAA target the
  screen's size (~70 ms of the A15's GPU, a 12 MB texture) for one colour.
- [ ] **Big blurs**: `VectorRenderer` draws a blur of 8 px or more at a quarter of the resolution in pictures drawn
  once (half for the live creatures). Each pass costs (region / div)² × 6σ / div taps: the Catalog's book (three blurs
  of 22–42 px over a whole-screen piece) was 374 ms of GPU at half. `bigblur=0` brings back half.

- [ ] **A big picture is drawn in small tiles, a few a frame** (`Vector/Gpu/BakeJob.cs`: `BakePlan.Of` on a worker, then
  `BakeJob.Step`; 2026-11-30). One 4x target the screen's size, or one kept over several frames, costs ~37 ms of the A15's GPU
  each time it's left and come back to; 448 px tiles in tile memory don't. `slicework` is a frame's share (default 3, in millions).
- [ ] **What's drawn while a screen opens waits its turn** (`Ui/PieceStage`): under a cover, pieces given their picture queue,
  their markup is parsed and compiled on `Vector/SceneWorkers`, and `Step` draws a few a frame. Keep the cover (bones, the loading
  beat, the screen before) up until `Step` says done, and give the pieces their markup a few ms a frame too
  (`SquishdokuScreen.Sync`, `GameScreenHost.Draw`). `UiPiece.NeverStaged` for the cover's own pieces.
- [ ] **A cover is drawn once too.** The bones were one 2340 x 1080 picture redrawn every frame for the shine in it (~15 ms of GPU,
  over the frames the view behind them was being made in): now the boxes are one picture and the shine a band moved over them,
  cut to each box by `UiPiece.ClipDp` (`Games/Shared/ViewSwitch` Bones, `Bones.Live`).
- [ ] **A big picture that only changes colour or state between two phases is drawn for both ahead** (the yard's frame: its shadow's
  blur over the whole screen was ~220 ms of GPU in PLAY's first frame; `frame-play` is drawn behind the sheet).
- [ ] **A yard game's layer: its children are followed as elements and cuts between runs stay** (`YardScreen.LayerRuns`): one child
  coming or going made the whole layer one picture again (~115 ms of GPU each time). A big run is drawn in tiles on a piece of its
  own, the layer as it was shown till then (`UiPiece.SetSvgSoon`). Many small moved things are each a picture (`YardSprites.Smalls`).
- [ ] **An effect with many moving things is pieces, not one whole-screen picture redrawn each frame** (2026-12-08, the gem jar:
  `ChestEngine.DrawSplit`, not `Draw`). Each thing drawn once, then only moved, turned or faded; only what changed is drawn
  again; the small particles in one cropped piece on a 48 dp grid (no `lighter` blending); piece ids reused by slot; many
  pictures appearing at once spread over a few frames at a markup budget each. On the PC: `shop-test jarframes` prints the
  markup drawn per frame (the jar 96 KB a frame, worst 600 KB; a Common chest's smash, one whole-screen picture, 324 KB).
- [ ] **A thing that turns in 3D is drawn flat once, then projected** (2026-12-08, Squish Sort's thick doors: `SortDoorPiece`).
  Each face (front, inside, free edge, bin lips, ends, the hover) is drawn once a deal into its own texture and laid on a
  mesh grid; while the door swings only the grid's corners move, and a face is projected again only when its view changed.
  What rides on it (squishies, clutter in the bins) is pictures moved by their transforms, not drawn into the face.
- [ ] **A yard layer whose whole picture changes every frame** (a camera moving round a drawn world: Hoop Shot's walk) has the class
  `yg-cam` while it does: YardScreen draws it as one piece each frame at half the px (`CamLayer`), and the game draws a lighter world
  meanwhile (`YardGames.camLite`). No layers in it (no group opacity: one path at that opacity, or `stroke-opacity` on lines that
  don't cross; a shape with a stroke and a fill, black by default, at an opacity is a layer). Not for something that only moves:
  that's drawn once and moved.

### Correctness traps that look like speed or "missing" bugs
- [ ] **`sortingOrder` is 16 bits** (−32768..32767): 33000 wraps to −32536 and the piece is drawn *under* everything
  (the house map opened invisibly, its toast and veil too, 2026-11-27). `UiPiece` keeps orders in range and logs
  `[UiPiece] sorting order … past 16 bits` once. Check: `grep -rnE "\b(3[3-9]|[4-9][0-9])[0-9]{3}\b" unity/Assets/Scripts | grep -i order`.
- [ ] **Exported text can be pictures**: the export scripts write each letter as `<image href="data:image/png;base64,…">`.
  `UiPiece` decodes `data:` hrefs since 2026-11-27 (before, every such label was blank: RENOVATE / CATALOG, the map
  button's room name, Renovate's labels, the Catalog's headings). No offline test drew these pieces through `UiPiece`,
  so nothing caught it: look at the screen on the phone.

### Pictures and memory
- [ ] **A new folder of pictures under `Resources/` gets an import rule** in `Editor/ProjectSetup.cs` (`MenuArtImport`),
  and its `.meta` files say the same. Without one Unity's defaults apply: resized to a power of two (a 600 x 384
  chest tile became 512 x 512, and the Shop, fitting pictures by the texture's size, drew it 1.56x too tall), capped at
  2048 (the 2340 x 1080 vault rooms and wood backdrop came out 2048 x 1024) and ETC on Android: the Shop's and the
  chests' art looked "medium settings" until 2026-12-04. Check on the phone with `texdump=N`: a picture should show
  its own size and `ASTC4X4` (or what its rule says), not a power of two and `ETC`.
- [ ] **Free big pictures when their part is over** (the intro's nine 2630 x 1174 house pictures stayed for the
  session: ~110 MB). JPEGs decoded with `LoadImage` are uncompressed on the GPU: ~12 MB each at screen size. Load only
  what's shown. An overlay shown a few times a day lets its pieces go once it's gone (`App/DailyPopup`, the challenge
  popup: its banner, rays and confetti are a few MB; its `ScreenHost` is disposed and made again for the next one).
- [ ] **A picture faded to 0 is switched off** (`forceRenderingOff`, or `Visible = false`): Unity still draws a sprite at
  alpha 0 (the intro's second house picture was a whole-screen blend every frame).
- [ ] **Big pictures drawn from the same markup every time are kept on the device** (`App/BakedCache`: the Game Park's
  backdrop, MY HOUSE's room layers of 512 x 512 px and more; their pixels by build, markup and size). The park's first
  visit drew a 2630 x 1174 picture with 1482 fills, 50 layers and 17 filters, ~0.6 s of GPU in one frame: kept, the
  Park opens in 50 ms (367 before). The first time after an install or an update still draws it. `baked=0`: off.
- [ ] **A sparse picture is drawn as its tiles that hold anything** (`UiPiece.Tiles`, Crop pieces: the yard games'):
  Slide & Splash's runs of 100-260 tufts and flowers spread over the frame were each a frame-sized blend. `tiles=0`: one quad.
- [ ] **A picture redrawn because the camera moved past it is a GPU spike** (Slide & Splash's world: each moving
  picture is "what the frame shows and 20 % round it", redrawn when the view leaves it: 2600-3200 px pictures with
  layers and blurs, 50-150 ms of GPU each). Open: a scrolling world wants fixed tiles drawn as they come into view.
- [ ] **One camera draws a screen.** The menu's camera draws every screen at the menu's place (the games have none of
  their own). A screen with its own camera there switches the menu's off while it's up (`HouseScreen`: both drew all
  of MY HOUSE every frame, and the menu's drew the room under the yard games too). `rlist=N` lists every renderer
  with its share of the screen: a hidden screen still in it costs.
- [ ] **New cameras**: `allowHDR = false; allowMSAA = false;` (as `MenuScreen`, `HouseScreen`, `YardScreen`): otherwise
  a float or multisampled screen is drawn into and copied out.
- [ ] **Keep pictures' px sizes to a few values, and their count bounded.** `RenderBaked` draws into a pooled
  temporary target per size (4x MSAA colour + depth: ~30 bytes a px, 100+ MB at screen size). Pictures sized from a
  moving camera's view, a new size each frame, plus 64 pictures a layer, each kept 120 frames after use, took the
  A15 to 2.1 GB on Slide & Splash's sheet, and the low-memory killer closed the app (2026-11-28, APK 12).
  `YardSprites` now rounds sizes up to 128 px, keeps at most 16 pictures a layer, and frees unused ones after 8
  frames.
- [ ] **Sounds a screen loads when it opens: `loadInBackground`, set in `Audio/Editor/AudioImport.cs`**, not in the clip's
  `.meta`: that postprocessor sets every clip's settings at import, so a `.meta` edit did nothing (Squish Time's `slime.wav`,
  ~135 ms of its opening frame decoding, found 2026-11-30; bump its `Version` when a setting changes).
  (2026-12-28: a game's own sounds, `Audio/MadeFiles.g.cs`, are Vorbis in the build, 345 files that would be 25 MB as PCM, and
  are kept loaded only while it's open: `Snd.Open("bath/")` when it's built makes their players one every 40 ms, `Snd.Shut` lets
  them go; `SfxCore.MaxMade` caps them at 44, apart from the app's budget of 8. A new sound: a recipe in
  `tools/sound-gen/game.mjs`, then `node tools/sound-gen/check.mjs`. A sound made in code names its file with `SoundAsk.File`:
  played then with nothing rendered. Not measured on the phone yet.)
- [ ] **PNGs and JPEGs a screen needs are decoded off the main thread** (`Ui/PngAhead`, `Ui/Jpeg`; `LoadImage` is 8–110 ms a picture
  where it's called): start them before the screen, make one texture a frame (`Make`). Their pixels are outside the garbage
  collector's heap: as managed arrays ten big ones were ~120 MB of garbage. `Drop` what isn't taken. Decode for the state that's
  really shown: the boot decoded the month's weather while `config/weather` was still on its way, ten pictures for nothing.
- [ ] **Solid convex fills in a row are one draw** (`VectorRenderer.Batch`, the cover shader's pass 2: each fill's
  colour and opacity on its vertices, flat). A picture made of thousands of small circles and rects (the Dance Room's
  wall stipple: ~7,500) was a draw call each. Keep runs of them together: a gradient, a clip, a layer or an
  additive fill between them ends the run. (`batch=0`: a draw each, for an A/B.)
- [ ] **A picture drawn in one pass gets a memoryless scratch target** (`RenderBaked`: no layer on a target of its
  own, `OnePass`): its 4x samples and stencil stay in the Mali's tile memory, not 32 bytes a px of RAM. Keep new
  pictures one-pass where you can (clips in place, no group opacity over several shapes, no filters, no masks).
- [ ] **A shape's opacity is no layer when its fill and stroke are one opaque colour** (`SvgScene.Folded`, 2026-12-05). A
  layer is a target of its own: each one costs a target switch and a pooled scratch target of its size. MY HOUSE's plaid
  couch (LIV-006: ~2,200 tartan threads, each `fill` = `stroke` with `opacity`) was 2,192 layers in one 618 x 558 picture:
  1.6 s of the A15's GPU and ~380 MB more GL memory the first time it was drawn (the phone down to ~200 MB free), so MY
  HOUSE's opening stood still 1.5 s. Now each such shape is one Union fill (the stroke's pieces + the fill's convex
  contours) painted once at the opacity: 35 layers, the opening's worst frame 67–83 ms, GL ~290 MB. The same pixels
  (`dotnet run -c Release --project tools/unity/house-test -- foldcheck all`, 2 min: every house picture the fold changes drawn both ways by the
  reference rasteriser, 6 of 94 on 2026-12-05, all 0 px off; `rig-test -- foldrig`: the creatures have no such shape). Check new art's layers with `vlog=N`
  ("…, N layers, …" per render): a picture with hundreds of layers is a GPU and a memory spike. `opfold=0`: layers again.
- [ ] **A big picture kept on the device is drawn again when its markup changes**, not only after an install: a house room's
  markup differs by day and by night (`house-test markup` checks both), so its first opening by day and its first by night
  each draw its big layers (`BakedCache` keys by markup). What a first draw costs is what a player sees now and then.
- [ ] **SDKs start when first used**, not at launch (`App/Ads.cs`: a loaded ad keeps Chrome's renderer process
  running beside the app). The banner (2026-12-16) is made when a screen asks for it and destroyed when none does (`BannerAds.hide`):
  never keep an `AdView` alive hidden.

### CPU and garbage
- [ ] **Nothing allocated every frame** in `Update` / `LateUpdate` / `OnGUI`: no `new` arrays, lists or
  dictionaries, no strings built each frame (cache them; rebuild only when the value changes, as `MenuScreen.OnGUI`'s
  fps text), no LINQ, no `new GUIStyle` in `OnGUI`. A buffer used every frame is a field, reused (the renderer's
  gradient table was 256 KB of garbage a frame).
- [ ] **A save per tap is a bill per tap** (2027-01-01; Firestore charges every read and write). What a game saves again
  and again goes through `UserData.Later` (`Backend/UserDataLater.cs`): shown at once, sent as one write a minute, on
  leaving, with any other write, when the app goes to the background and before any Cloud Function call. Squish Time made
  ~3 writes a squish. The profile is read only when the server may know more (`ProfileFeed.cs`'s top), never on a short
  timer; a config document the app reads at its start goes through `ReadConfig` and into `APP_CONFIG` (functions/index.js).
  No transaction to keep a best (`FieldValue.Maximum`), and no whole `creatures` list for one creature (`GetCreature`).
  Squish Time's coins go once a visit to the `squishEnd` function, which checks them
  against the time and the boosts: a change to what it pays (`SquishRules.cs`) is made in `functions/squishPay.js` too, and
  deployed first. The other games' coins are added only by `FieldValue.Increment` through `UserData` (`UpdateProfile`, `SaveGame`, `AddCoins`…): it keeps
  the day's count `firestore.rules` checks (`coinsOk`). A game that can pay more than 100,000 coins a day needs
  `dayCoins` raised. Check: `shop-test lateremu` on the emulators.
- [ ] **A screen view's `Pieces()` runs every frame** (`ScreenViewHost` → `ScreenHost.Show`): keep each piece's
  markup in a field and remake it only when what it shows changes, and stage with `Kit.Staged(list, k, cache)` (the
  plain `Staged` copies every piece's markup again each frame). The old Settings built all its SVG every frame:
  ~15 MB of garbage a second, 5 collections in 2 s on the A15; `SettingsView` now: 0. (2026-12-27: Stats, Achievements,
  the streak, the spin and the tutorial keep theirs too: `screens-test bench`.) The daily sheet no longer does (2026-12-15, `DailySheetView`, offline
  `screens-test bench`: 0.004 ms and 2.4 KB a frame, it was 0.55 ms and 340 KB). Kit's `CandyButton` FaceW / FaceH / H
  measure the caption again at every read (a new text style): read them once, not each frame.
- [ ] **The FPS counter** (`App/FpsCounter`; its switch is in Settings → DEVELOPER, debug builds only, and on Squish
  Time's settings card) is one IMGUI box and label at Repaint, disabled when off. Measure a new screen with it off, as
  shipped (its PlayerPrefs key survives `adb install -r`, and a release build's Settings has no switch for it).
- [ ] **Heavy work off the main thread, ahead of time.** A creature's shapes are made on the shape threads
  (`Vector/ShapeWorkers.cs`), started at the end of the frame before (`NativeRig.FrameEnd` → `CreatureView.Prefetch`),
  so the main thread doesn't wait for them. Do the same for any new per-frame computation.
- [ ] **Calls into the rig's realm** (`RigThread.Run`: anything on `NativeRig`, `RigHost`, a stage) wait for the rig's
  step while it runs. Keep them out of per-frame loops where possible.
- [ ] **The rig's step overlaps the frame** (`NativeRig.FrameBegin` posts it at the start of LateUpdate with the next
  frame's tree reads; `RigFrameStart`, before every Update, waits for it): it runs while the creatures draw, Unity
  renders and the vsync is waited for. A view keeps two frame sets (`CreatureView` ReadNext / TakeNext) and a rig three
  trees (`RigTreeRing`: a tree is refilled by its next build; one refilled under the shape threads threw "Collection was
  modified" and the view fell back to its still). Anything new that reads a rig's tree off the main thread needs the
  same. A15, Squish Hop: the main thread's work 17 → 8 ms a frame. (`overlap=0`: waited for at the end of LateUpdate.
  Posting the step only at the end of the frame was worse: 28–48 fps.)
- [ ] **The garbage collector's slice is 1 ms a frame** (`Boot`; Unity's default 3). The rig makes ~600 KB of garbage
  a frame and a collection is nearly always under way; 3 ms slices were on the main thread every frame.
- [ ] **A hidden creature holds still.** A mounted rig ticks every step on the rig's thread, shown or not, unless it's
  held (rive-rig's `sqHold`). `CreatureView` holds its rig while the view is disabled (`IRigHold`: `NativeRig`,
  `ResultRig`), so hide a screen's creatures by deactivating their GameObjects (the menu's root, a hub), not by
  covering them. A rig that's drawn some other way must be held by its owner. (Until 2026-11-27 the menu's Mittens
  ticked under every game and under MY HOUSE.)
- [ ] **No frame-rate guard on the rigs.** `app/perf.js`'s SquishPerf guard (a WebView's: below ~55 fps every rig
  ticks every other frame, for the rest of the session) is switched off in Unity (`live-host.js unguard`): it judged
  the realm's clock, which moves with Unity's frames, so one slow screen halved every creature's motion (Squish Hop's
  jumps drew at ~22 fps on the A15). Don't turn it back on; cut the cost instead (PerfLab `guard=1` measures the old way).
- [ ] **Find a rig cost with the profiler, not by guessing.** `JSC_PROF=1 node tools/unity/rig/jsc.mjs --out <dir>`
  compiles the rig with each JS function timed (`Gen.Prof`: calls, own time and inclusive time; names in
  `<dir>/prof-sites.json`). Build a desktop harness on that Gen (as `tools/unity/stage-test`) and print the top
  functions, or put it in a phone build (`jsprof=1`, below): the PC is ~7x faster than the A15 and the ranking does
  NOT always hold (the A15's sort was 20 % of the step, the PC's 9 %). Measure on the phone.
- [ ] **A rig function that costs a lot on the phone can be done natively** (`tools/unity/rig/jsc.mjs` NATIVE →
  `Creatures/Js/Natives.cs`): rive-rig's `hull` (a sort with a JS comparator, ~5,000 comparator calls a frame) now
  gives the same points from C#. It must give exactly what the JS gives (the same sort, the same arithmetic); check with
  `node tools/unity/rig-test/run.mjs` (markup for markup against the JS). jsc also calls tiny number helpers (clamp,
  r2, SM, lerp) as static methods and caches each `o.name` read's slot (`Rt.GetC`); both checked the same way.
- [ ] **Nothing sent again that didn't change.** A piece placed every frame re-sends only what moved (`UiPiece.Apply`
  and `HopMesh.Apply` skip an unchanged placement: they re-uploaded their mesh and material block twice a frame).
- [ ] **Few trips to the rig's realm a frame.** Each `RigThread.Run` is a hand-off to the rig's thread and back: read
  what you need in one call (`RigStage.ReadWithClip`), poll rare things (a page's messages) every few frames.
- [ ] **A stage character that only idles ticks every other step** (`stage-host.js read`: the idle ones take turns,
  so a step ticks about half of them; a call to the page lets them all tick in the next step) and is drawn only when
  its rig drew (`StageView`: its picture stays between). Any move, every step. Squish Hop's two friends standing
  about cost as much as the hopper; desktop, 3 idling characters: 3.0 → 1.5 ms a step.
- [ ] **The A15 has 2 big cores (6, 7) and 6 little ones.** The main thread, the rig's thread and the creatures'
  shape threads all run on the big ones (`log=1`: "[Perf] cores"). Pinning the shapes to the little cores
  (`shapecores=1`) slows them ~2.5x (Hop waits for them: worse). Lowering their priority (`shapenice=10`, the rig
  `rignice=-8`) looked like Ping-Pong 21-25 → 33-41 fps in one run, but alternated back to back with the defaults on
  the warm phone both gave 21-27: no measured gain, so the defaults stay. **A/B on the A15 back to back, alternating,
  and note `dumpsys thermalservice`'s status: a warm phone (status 1) is ~1.5x slower** (the rig step's CPU time 15 →
  23 ms) and once capped the whole app at 30 fps for a tour.
- [ ] **A screen's loading beat starts its clock on its first frame**, not when the screen was made (`SquishLoading`):
  Squish Time's opening frame (~0.4 s) ate its whole 450 ms "ready" hold, so the HUD staged behind it was built in one
  170 ms frame as it faded.
- [ ] **A page with a loading cover decodes its pictures a few a frame under it** (`CharactersPageView.DecodeBudget`:
  the cover's own pictures at once, the page's 4 a frame while the cover is opaque; one not decoded isn't drawn).
  Characters' first frame decoded every picture in view: ~300 ms on the A15. Mount a live creature on the second
  frame, not the first (57 ms).
- [ ] **Never read a texture back from the GPU while a screen opens** (`ReadPixels`, `GetPixels` of a render
  texture): it waits for everything queued before it. The Dance Room's floor tiles waited ~0.9 s behind the room's
  base layer (157-1479 ms a tile). A texture whose pixels code needs is imported readable (`isReadable: 1`: the 24
  floor tiles) and read with `GetPixels32`.
- [ ] **Work that gives the same result every time is kept, across sessions if it's slow** (`Creatures/HouseDrawCache`:
  the house's JS drawings, per build, keyed by the call and its room; the Dance Room's walls took ~0.7 s of JS).
  Only for calls that depend on nothing but their arguments.
- [ ] **A rig helper that walks a whole outline per point, thousands of times a mount, is done natively**
  (`Natives.InsideFn` / `SegDistFn` for snack-3d.js, the last outline's points kept: a snack's mount nori 101 → 58
  ms on the PC) or memoized when its arguments repeat (snack-3d.js `halfW` per outline and height, a
  `webgame/patches.mjs` patch: 7 of the rig's 35 ms a frame with a snack on screen). Check with `node
  tools/unity/rig-test/run.mjs <keys> --scn idle,moves` (markup for markup).
- [ ] **A game that picks a random creature measures differently each run** (Ping-Pong's opponent: a snack costs far
  more than a pet). Profile with `jsprof=1` and look at which creature is on screen before comparing runs.
- [ ] **"frames whose step was late" in the `[Perf]` line is the creatures' and games' real smoothness**: the screen's fps counts a
  frame whose rig step wasn't done (the creatures show the same picture again). Keep it near 0. Anything that asks the rig for
  something in `Update` waits for the running step: hand it to `NativeRig.AfterStep` (Sort's calls in `Update`: 41–60 fps).
- [ ] **Mounting a rig, opening a game, making a still: on the rig's thread while the frames go on** (`NativeRig.CreateLater`,
  `StillLater`, `RigThread.PostLong` / `RunLong`). Then don't call into the realm while `RigThread.Busy`: it waits for it.
- [ ] **A tree read off the main thread isn't refilled while a late reader may still hold it** (`RigTreeRing`: 7 trees; with 3,
  "Collection was modified" swapped a creature for its still in the intro).
- [ ] **What's read of the realm's DOM each frame is checked in place and comes back as the same string** (`Creatures/Js/DomKeep`),
  so an unchanged thing is seen by reference. Parsing: `SvgMarkup.Part` (short strings made once a thread), no `Split` /
  `Substring` per property, colours read once (`Colors`).
- [ ] **The collector's final pause is 25–50 ms on this heap and comes from the garbage a frame** (measured with `gcoff=N`:
  Slide & Splash at 0.9 MB a frame drops frames with it on and none with it off). Tried without gain: bigger slices, more or
  fewer stop-the-world tries (`GC_set_max_prior_attempts`). Make less garbage.
- [ ] **Nothing a scene is made of is new each frame** (2026-12-04). A live creature's frame lends its view's `Vec2Pool`
  (`Vector/Geometry.cs`) while `SvgScene.Compile` runs: the scene, its layers, fills, shapes, outlines, gradients and point
  lists come from the pool and are made again in place after `pool.Recycle()` (each `Vec2Pool.NewX` sets every field it
  hands out). A creature's frame was ~140 KB of garbage (PC, Mittens dancing), now ~0. A `UiPiece` picture redrawn frame
  after frame lends its own (`SetNow`, `_runDraws >= 2`), only around the compile. Styles are the thread's own while the
  scene is made; a colour's solid paint, `url(#id)` and `#id` are worked out once a thread; `Affine.Parse` makes no list or
  substring. Anything that keeps a scene past its draw must not get it from a lent pool (`Vec2Pool.Lend(null)`), and
  anything that compares paints between frames keeps a copy (`VectorRenderer` UploadRamp: `Paint.CopyRamp`), never the
  object. Check: `dotnet run -c Release --project tools/unity/rig-test -- scenecheck` (pooled scenes vs fresh ones, point
  for point, 7 creatures x 300 frames).
- [ ] **The rig's garbage depends on the creature on screen: measure it, and cut it at the source** (2026-12-04, PC, with
  the patches below): median ~270 KB a frame, Mittens ~107, Lumi ~92, but ~30 creatures over 0.5 MB (Maki ~2.2 MB: its
  rice grains, Jinni, Noodle, Nori, the snacks): `dotnet run -c Release --project tools/unity/rig-test -- allocall dance`
  ranks them all; `jsalloc dance <key>` (a `JSC_PROF=1` Gen: `-p:GEN=<dir>`) names the functions, `cntalloc` (a
  `JSC_COUNT=1` Gen) the allocation sites. A rig function that builds arrays only to write them out at once can reuse
  kept ones (a `webgame/patches.mjs` patch, then `node tools/unity/rig/jsc.mjs`): `toD(ellS1(...))` / `ellAx1` (an
  ellipse: ~75 KB a creature a frame), the ears' points (`e.__pt` / `q.__pt`, ~60 KB), snack-3d's yaw, rive-generic's
  `yawH` / `yawB` pair. **Prove a patch changes nothing:** compile the rig with `--test` before and after, run both
  (`RigTest.dll run <list.json> -`, the scenario list `run.mjs` writes) and compare the outputs byte for byte (2026-12-04:
  the ellipse and ear patches 8 creatures x 15 scenarios, the snack patch 16 creatures x 15, identical; the yaw patch not
  checked yet). One `run` process grows to ~10 GB over hundreds of scenarios: give it ~40 at a time.
- [ ] **The main thread's priority is asked again** (`App/Boot` MainPriority): Android puts nice −10 back to 0 a few seconds in.
- [ ] **The house's values, drawings and layers are made on its own thread** (`HouseRoomView.Job`, "house room"): nothing there may
  touch Unity; the room is put up whole (`Put`) when all of it is drawn.

- [ ] **No log lines per frame in a release build** (`Debug.Log` writes a stack trace on Android). Measuring logs go
  behind `PerfLab` switches (`PerfLab.Log`, `VLog`).

- [ ] **Opening work goes behind a cover, a few pictures a frame.** When a screen opens under a full-screen opaque
  loading view, build its pieces over the frames that view is shown (Squish Time: `BuildHud` is an iterator,
  `BuildSome` runs ~14 ms of it a frame and finishes the rest when the cover starts fading). Never stage pieces
  that are already on screen: they would pop in. A `Screens/` screen gets this from `ScreenViewHost.MakeCover` (the
  Shop's storefront, 2026-11-30): ~8 ms of its pictures a frame (`ScreenHost.ShowSome`), kept switched off under the
  cover (`ScreenHost.Hold`: drawn, not shown, so the GPU doesn't draw what can't be seen), the cover told the share
  drawn. The cover's own pieces are kept objects in a reused list (`loading-test alloc`: 0 bytes a frame).
- [ ] **A rig call Unity shouldn't wait for** (a cast that mounts new rigs: 0.6-0.9 s for Squish Sort's deal):
  `RigStage.CallLong` / `RigThread.PostLong`. While it runs, the frames go on with the rigs' last pictures, and
  the step after it is long once too. Only that one step: a step that marked the next step long again kept Sort at
  30 fps (APK 12). `NativeRig` tells its own step from a game's call by `RigThread.LongSeq`.
- [ ] **Live characters made while a screen opens are mounted later** (round 5): `NativeRig.Create` waits for a 20–60 ms
  mount on the rig's thread, and a view that makes several in one frame stops for all of them (a Squishdoku level's
  board: 220 ms). Under a stand-in, make them with `CardPieces.MakeLiveLater` / `ResultRig.ForLater` (over
  `NativeRig.CreateLater`) and keep the stage up while one is `Pending` (Squishdoku's `Sync`: `_syncLeft`).
- [ ] **A screen's hub opens staged too** (round 5): a `ScreenViewHost` that draws all its pictures in its first frame
  cost the A16's GPU 100–170 ms (the park games' hubs, 200–333 ms openings): `IStagedScreen` with a `PieceStage`
  stepped in `Frame()` (`Games/Park/ParkGameScreen.cs`), so the menu keeps its stand-in up while it draws.
- [ ] **A picture that changes in steps keeps what doesn't change apart** (round 5): the yard result card narrows in 14
  steps when the x2 offer ends, and each step redrew the whole card (15–43 ms). Its box, its content and its buttons
  are three pictures now (`YardGameArt.Result`): only the box is redrawn at the new width. Key a cached picture by
  what's in it, not by the size of what's around it.
- [ ] **A border that runs out is the shader's, not redrawn** (2026-12-23): the ×2's countdown border was drawn again in 90
  steps over 6 s: ~15 pictures a second, and still ~10 px a jump ("very laggy", the user). `Ui/Sweep` draws the border
  once and `VectorShow`'s `SHOW_SWEEP` colours what's gone every frame (`UiPiece.Sweep`, `CardLayer.Sweep`,
  `ScreenPiece.Sweep`, `YardDraw.Sweep`; warmed in `GpuWarm`). Use it for any countdown round a pill. Not measured on a
  phone yet.
- [ ] **A cover shown again is kept, not freed** (round 5): freeing the yard's loading cover when it was done saved 9.6 MB,
  but every PLAY then made it again and redrew its pictures in the game's opening frames (Hoop 100 → 150–283 ms);
  reverted. Free a big picture when its screen closes, not between two showings of it.
- [ ] **No `Regex` on a per-frame path** (round 6): `YardDefs.For`'s reference regex was 2.2 ms of the A16's main thread a
  frame on Slide, and the PC's timings didn't show it. A hand scan with `IndexOf` (and the answer cached) took Slide's
  "sprites drawn" from 6.2 to 2.1 ms. A regex in a screen's opening or a save file is fine; in anything a frame calls,
  scan by hand, and time it on the phone.
- [ ] **No `Object.name` (or `.tag`) read every frame** (round 6): it is a native call that makes a new string each time.
  `UiPiece.Order`'s setter read it for a warning nobody saw, on every piece of every screen each frame.
- [ ] **A big blurred shadow is a picture of its own, drawn small** (round 6): the yard result card's 12cqh drop shadow
  made its box 122 ms of the A16's GPU (a filter over 1526 x 880 px), again at each step of the card's narrowing. A
  blur has no detail: draw it once at a quarter of the size and stretch it (`YardGameArt.CardSoftQuarter`); keep the
  hard edges in the sharp picture. Check a new card's filters with `vlog=N vfilters=1`.
- [ ] **Don't cut a bake's tiles smaller to shorten its steps** (round 6): quartering the tiles of the yard's back layer and
  the Dance Room's floor (448 → 112 px) gave four times as many steps of about the same length: reverted. The yard's
  slow tile was the shaders' first use (below), the Dance Room's what was drawn outside its clips (next rule).
- [ ] **What's under a clip costs nothing past the clip's box** (round 6, `VectorRenderer.ClipBox`): the Dance Room's side
  wall is the whole wall 16 times, each clipped to a 57 px strip, and every tile drew all of it with its blurs: 241 M px
  of layers where 29 M were enough, 383–550 ms for the first opening (67 now). Art repeated under clips is fine now;
  see what a picture's tiles draw with `house-test layerscan <svg> W H` (the yard's layers: `yard-test layers <dir>`).
  `clipbox=0` = as before.
- [ ] **A hidden element still costs its markup** (round 6, `YardSprites`): Slide & Splash's grass world has `display: none`
  until the hill's end, and its ~85 KB were written, parsed and drawn to nothing every frame. With it skipped, 123–160
  frames missed became 61–87. `hiddenskip=0` = as before.
- [ ] **Draw ahead what the next tap opens** (round 6, `YardScreen.Prepare`): the CHOOSE & GO screen was drawn in the frame
  PLAY was tapped in (150–167 ms; 83 drawn behind the sheet before it). A player reads a how-to sheet for seconds:
  what its button opens belongs in that time, a slice a frame. `pickahead=0` = as before.
- [ ] **Use a shader once before a screen needs it** (round 6, `Vector/Gpu/GpuWarm.cs`): the first draw with a shader costs
  its pipeline, up to ~80 ms on the A16, and it landed in whichever opening came first. They are drawn once into a
  small picture under the launch screen now. Add a new shader (or a new blend / keyword of one) to it. `gpuwarm=0` = off.
- [ ] **Timers set at a script's boot run at the first step, on the main thread's wait** (round 6, `RigHost.SettleMs`): the
  rig's boot left a timer that read 1,416 clips, a 1.0–1.2 s freeze as the menu came up, in every launch. The boot's own
  thread runs the clock on before it reports ready. `bootsettle=0` = off.
- [ ] **Data kept for the whole session is packed into plain number arrays** (2026-12-21, `Natives.PackTracks`): the
  collector marks every object that can hold a reference at each collection, the ones that never change too. Every move of
  every creature (rive-rig.js STATES: 107,106 tracks, 1.3 million keyframes after the settled boot, each keyframe its own
  JsArray) was most of the realm's 1.7 million objects. Each track is now one `double[]` (`JsArray.TryPack`: an array of
  numbers is allocated pointer-free, its inside never looked at), read as it is by rive-rig's `kv` (`Natives.KvWrap`,
  jsc.mjs WRAP). Any other read of a packed track gets its keyframes back first (`JsArray.Unpack`), so the JS never
  sees a difference. Check: `rig-test packcheck` (every move as JSON: the same hash with `PACK=0`), `run.mjs` (frames),
  and the run's "unpacked" count, which should stay 0: a script that reads tracks itself every frame unpacks them for good.
  `packs=0` = as before.
- [ ] **Garbage depends on the creature** (round 6): dancing, one makes a few KB a frame and another 2.1 MB (maki, jinni,
  noodle the most). Compare two builds with the same creatures (`rig-test allocall`), not with whoever the game picked.
- [ ] **Check that a comparison compared something** (round 6): "IDENTICAL" was printed over two empty outputs, as both
  sides had crashed. Print the sizes and the number of runs beside the verdict.
- [ ] **The collector's divisor can follow the screen** (round 6, `GcTune.Roomy`): 6 saves memory where the heap grows
  big (the yard games), 3 suits a game whose garbage comes in bursts and whose heap doesn't grow for it (Hug It Out:
  same PSS, 22-31 → 13-16 frames missed). A/B both the frames and the PSS before choosing.
- [ ] **A moving picture is shown only once all of it in view is there** (round 6, `YardSprites`, `YardWorldPic.Blank`): Slide
  & Splash put a wall's old picture away when the new one's first tiles were in, so walls and trees vanished for 1-60
  frames, about 25 times a minute. Three parts, each needed: the old picture stays until every tile in view is in; a part
  is known by its own id, not by its turn among its neighbours (the turn shifts as one leaves the screen, and the wrong
  picture is thrown away); tiles in view are drawn before any drawn ahead. `halfshown=1`, `bigturn=1` = as before.
- [ ] **Film a moving game and step through the frames** (round 6): the vanishing showed in no frame time, no counter and no
  tour screenshot. `ride.sh <name>` films a whole sled ride and lists what went from the screen; cut the film into
  frames with ffmpeg and look at them one by one.
- [ ] **Spread what's drawn ahead too** (round 6, `YardScreen.Prepare`): the CHOOSE & GO screen drawn behind the sheet was
  first begun in the sheet's own opening frame, which made that opening slower (Bounce Up 117-183 ms, 100-117 spread).
  One part a frame. `prepspread=0` = all in the first.
- [ ] **A PC gain that the phone doesn't show isn't one** (round 6): moving the sled's shadow instead of redrawing it halved
  Slide's redrawn pictures on the PC and changed nothing on the phone in four pairs of runs: taken out again.
- [ ] **Look at the screenshots of every tour, every time** (round 6): the yard page grew from 6 to 9 cards and round 3's yard
  tours tapped other games (round 5's yard rows measured the wrong ones), and the "before" run of four house tours had
  measured the Daily Spin lying over the menu: three regressions were reported that never were.
- [ ] **A tour never taps an ad** (round 6): a yard tour tapped where the result card's banner comes up, and the phone's browser
  opened on it. With `log=1` the app shows no banner and no video and says so ("[Ads] held back"); `tour.sh` taps nothing
  before that line, and stops when another app is in front. A new tap script needs the same. `ads=1` shows them
  (to measure a screen with its banner: then no taps).

- [ ] **Measure a moving game at a good player's speed** (sled round, 2026-12-20): round 6's `y-slide` tour missed
  65–82 frames, worst 67 ms. With the speed held at 110 km/h, develop missed 269 of 2,021, worst 583 ms. Use `slidebot=1` or `slidekmh=110`
  (`tours/slide-bot.txt`, `slide-fast.txt`), and give a new game a bot that plays it well.
- [ ] **Small things that move and don't change are stamps** (sled round, `Games/Yard/View/YardStamps.cs`): each look drawn
  once into a shared texture, every copy a quad of it, the quads of a layer one mesh. Spray, stars, trees and clouds had
  been one picture as big as what they cover, drawn again every frame (70–143 ms of GPU). A look's size is measured with
  `url()` paints as solid and its clips off, or it's cut to its thin lines. A `filter` or `href` in it: too big, drawn as before.
- [ ] **A big group that fades has `data-fade: 'each'`** (sled round): its opacity is then given to each child, so nothing is
  redrawn. The near lawn's fade was one 25 KB picture redrawn for 4 s. Only where the children don't overlap visibly.
- [ ] **Clips and gradients go inside `<defs>`** (sled round): a piece drawn as a picture of its own finds `url(#…)` only
  there. The pool's clip shapes were outside, so its front water covered everyone in it.
- [ ] **A creature that didn't tick isn't read, shaped or drawn** (sled round, `IRigStill`): it keeps its picture. The
  pool's friends are held until they're seen, then take turns. Ask a resting one again after every step: one build
  froze them after their first rest.
- [ ] **A game opened twice leaves nothing ticking** (sled round): the yard page's own unseen hub made a live creature at each
  opening, for good. Count the rigs after the third opening, not the first.
- [ ] **After a cut to a new scene, wait for its pictures** (sled round, `unflash` in `webgame/app/yg-slide.js`): the white flash
  stays up while `window.__ygBusy` is true (0.7 s at most). On a timer, the pool came in without its pool.
- [ ] **Look for a node where it is, not over the whole stage** (sled round, `qo` in `tools/unity/rig/yard-host.js`): the result
  card's parts cost 44–73 ms to find. Save a result's bests later, a part every few frames, and don't write the whole house
  for one need that changed (~90 ms).
- [ ] **Good numbers can come from a broken picture** (sled round): frozen creatures measured as a near-perfect pool. Run
  `tours/slide-look.txt` (screenshots, not for numbers) on every build before trusting its table.
- [ ] **A tour says which screen it expects** (sled round, `expect <text>` in a tour file): two runs had measured the Daily
  Spin, all at 60 fps. `tour.sh` also sets `daily=0` now.

### Settings that must stay (ProjectSetup.cs enforces them; don't undo them)
- `stripEngineCode: 0`. The app makes its objects in code, so engine stripping removed MonoScript: an error with a
  stack trace for every `AddComponent`, and IMGUI's skin failed, so every `OnGUI` threw (~125 errors a second).
- `vulkanEnablePreTransform: 1` (else Android turns every frame on the GPU: the game is sideways), and
  `enableFrameTimingStats: 1` (PerfLog's CPU / GPU times).
- `Boot.cs`: `targetFrameRate` 60; `App/Display60.cs` asks Android for 60 Hz (else 45 fps on the A15's 90 Hz screen).
- `androidUseSwappy: 0` (Player settings' Optimized Frame Pacing off, 2026-11-29). With it on, Android's frame pacer
  dropped a screen to a 2-vsync interval after a few late frames and kept it there: Stack, Squish Time, Hop, Hopscotch,
  Cornhole and the house ran at a flat 30 fps with ~1 ms of main-thread work (A/B on the A15: Stack 30 → 60 fps, worst
  frame 33 → 17 ms). Off, a 60 fps screen's p95 reads 16.8 ms (Unity's own pacing: the frame times wobble a few tenths
  of a ms about the vsync), not 16.7.

## 2. Measure on the phone (every feature)

Never judge speed in the Editor, on a PC, or from a debug build: build the release APK (memory
`reference_unity_apk_build`: build from a copy of the project, ~8 min), install it, and measure on the A15.
**Start adb from Unity's own copy before a build** (`"<Unity>/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/
platform-tools/adb.exe" start-server`, after `adb kill-server`): the build's Android extension kills an adb server run
from another SDK ("Multiple ADB server instances found"), and the A15 then stayed "offline" until it was replugged.
Both are adb 36.0.0, so the SDK's `adb` talks to Unity's server. (The build still stops its server when it exits: the
next `adb` call starts one again; a tour running then loses its log stream and reads the phone's buffer.)

```bash
adb install -r <the APK>
bash tools/unity/perf/lab.sh base menu                     # the screen you changed, or the one that opens it
bash tools/unity/perf/lab.sh park "menu:339,942"           # a screen opened from the menu (taps in screen px)
bash tools/unity/perf/house.sh new                         # MY HOUSE: also times its vector renders
```

**Frames really shown (2026-12-04):** `tour.sh` also samples SurfaceFlinger's present times of the app's layer on the phone
(`sfpresent.sh`, every ~1.7 s, its last ~127 frames; `PRESENT=0` to leave it out) and `tour.mjs` adds "shown" columns per
step: frames, p95 and worst interval, intervals over 25 ms ("missed"), the worst opening one. Unity's own `[Perf]` p95 reads
16.8 on a screen that never misses a vsync (its clock wobbles a tenth of a ms; the menu: 461 frames shown, 0 missed, worst
17.0); judge "no frame missed" by the shown columns.

`lab.sh` / `house.sh` restart the app with `PerfLab` switches, reach the screen, and print:
- `[Perf] N fps: frame … (p50, p95, worst)`: p95 must be 16.7 ms; a worst of 33 now and then is a missed frame
- `main thread's work` (the CPU's real work in the frame), `render thread`
- the main thread's time by part (`creature shapes wait`, `waiting for the step`, `picture redraw`, `vector: record`
  …), the garbage collections and the heap
- `gpu work N ms/frame at top clock` (busy share x clock: **Unity's "gpu ms" is not the work**: the GPU's clock goes
  down until it's ~90 % busy, so it always looks nearly full)
- `TOTAL PSS` (the app's memory) and `GL mtrack` (the GPU's)
- `[Perf] slow frame N ms: …` (a frame over 50 ms, its timed parts) and `[Perf] slow frame (Unity's timing …)`: a frame
  whose render thread, GPU or present wait was long (a slow frame with no timed part over 1 ms is usually one of these)
- any error lines written while measuring (should be none)

Measure the feature's screen, and the screens around it (opening it, coming back). Run twice: one window can be noise.
A/B a suspicion with a switch on the same APK (the second argument onwards: `msaa=1`, `filters=0`, `hide=intro ring`
…) rather than a new build.

**The `PerfLab` switches** (`App/PerfLog.cs`; the scripts write them to
`/sdcard/Android/data/com.plushcrush.unity/files/perflab.txt` and delete it after; with no file, the app runs as shipped):

| key | what it does |
|---|---|
| `log=1` | the `[Perf]` line every 2 s in any build |
| `texdump=N` | N s after start: every texture in memory by size ("[PerfLab] tex"; a target's samples as the Mali really keeps them, "ml" = memoryless, nothing in memory) and the meshes' total |
| `heapcensus=S` | S s after start: what the managed heap holds, by root (the rig's globals, RiveRig's first, then statics) and by class ("[heap]"; `App/HeapCensus.cs`, a read-only walk). The same on the PC: `rig-test globalsize [path] [name.name]` |
| `allocparts=1` | with `log=1`: each timed part's allocated bytes too, "[Perf] alloc parts (KB a frame)" every window (Boehm's count of every thread: a part is charged what the rig's thread allocates meanwhile) |
| `rlist=N` | N s after start: every renderer drawn, its order, shader and share of the screen ("[PerfLab] draw") |
| `rwho=a,b` | with `rlist`: the renderers named a, b (drawn or not): parent, enabled, forced off, order, bounds, a UiPiece's opacity, waiting and texture; and the cameras. Why something isn't drawn |
| `housesel=1` | MY HOUSE opens with the room's first squishy picked (his ring and name tag) |
| `hidegames=room:game,...` | that config/hiddenGames rule for the run only (`backyard:dunk,kitchen:feed`), not kept |
| `vlog=N` | from N s: every vector render but the live creatures', timed to the GPU's end, with its shapes, layers, filters |
| `vfilters=1` | with vlog: each filter's region and blur too |
| `hide=a,b` | renderers whose GameObject name starts with these aren't drawn: what each one costs |
| `msaa=1\|2\|4`, `scale=0.5..1` | the live creatures' samples and resolution |
| `filters=0`, `masks=0`, `inplace=0`, `creatures=0` | leave those out of the vector drawing / every clip a layer again / no live creatures |
| `halfblur=0`, `patterns=0` | full-resolution blurs / the house's patterns copied into tiles again (the old way) |
| `hopstuck=N` | N s after a Squish Hop board's characters are up: stuck, the STUCK card (its crying hopper) |
| `spin=N`, `spinfly=0` | the Daily Spin opens on the menu at every start, its wheel offline (nothing sent to the server) landing on slice N (6: 500 coins, 7: 50 gems) / its Collect as before 2026-12-04 (the card just goes: no counter, no coins flying) |
| `levelup=N`, `levelupfrom=M` | the LEVEL UP screen comes up on the menu once the intro is over, at every start, as for going up to level N from M (default N − 1; `levelup=12 levelupfrom=3`: 16 cards, the row scrolls); its COLLECT a test's (the coins and gems fly, a chest prize opens a made-up roll); nothing written to the profile |
| `holds=0`, `guard=1` | hidden views' rigs and idle stage characters tick every step / app/perf.js's frame-rate guard on (the old ways); with `log=1`, each hold is logged ("[Perf] rig … held") |
| `bigcore=1` | the rig's thread kept on the CPU's big cores (`App/Cores.cs`); with `log=1`, "[Perf] cores" counts the frames the main thread and the rig's step ran on each core (the A15: both already on cpu 6 and 7, its two big cores) |
| `overlap=0`, `gcslice=N` | the rig's step waited for at the end of LateUpdate (the old way) / the garbage collector's slice a frame, ms (default 1) |
| `jsprof=1` | with a rig compiled with `JSC_PROF=1` (a measuring build: copy that Gen into the build copy only, with a `link.xml` keeping `Gen.Prof`): the compiled JS functions that took the rig's time, with each `[Perf]` line ("[Perf] js") |
| `shapenice=N`, `rignice=N`, `shapecores=1\|2` | the shape threads' / the rig's thread's nice (default 0: as made) / the shape threads kept on the little / big cores; with `log=1`, "[Perf] cores" also counts the shape threads' cores, and the `[Perf]` line has `rig step cpu` and `creature shapes cpu` (CPU time: the wall time less waiting for a core) |
| `houselive=N` | how many of a MY HOUSE room's creatures are on live rigs at most (default 4); a crowd's others are pictures |
| `houseall=1` | (measuring) MY HOUSE treats the player as level 30 or more: every room the save has built opens, whatever the account's level |
| `tiles=0`, `baked=0` | a Crop picture as one quad / big pictures drawn every session (no device cache) |
| `batch=0` | every solid convex fill its own draw again (default: runs of them one draw) |
| `memoryless=0` | every `RenderBaked` scratch target in memory again (default: one-pass pictures' memoryless) |
| `opfold=0` | (2026-12-05) a shape at opacity < 1 with its fill and stroke one opaque colour drawn as a layer again (default: one Union fill, `SvgScene.Folded`) |
| `fps=N` | another frame-rate target (and the display left alone) |
| `stagedopen=0` | every screen built and drawn in the frame it opens (the way before 2026-11-30) |
| `slicework=N`, `housenice=N` | a frame's share of a big picture's drawing, in millions (3) / the house thread's nice (−4) |
| `houseroom=name`, `yardall=1` | the house opens in that room / every yard game open, to measure |
| `gcoff=N` | N s after the start the collector is off for 25 s: what its pauses cost |
| `gcdiv=N` | Boehm's free space divisor (`App/Boot` GcTune; Boehm's own default 3, the app's 6 since round 5): a collection starts after the app allocates ~1/N of its live heap; 1–2 collect less often on a bigger heap, 6 twice as often on a heap ~50–150 MB smaller |
| `scenepool=0`, `picpool=0` | (2026-12-04) every scene's objects made new each time, the creatures' too / a picture redrawn every frame makes a new scene each time (the ways before; see "Nothing a scene is made of is new each frame") |
| `clipbox=0`, `hiddenskip=0`, `runkeep=0`, `pickahead=0`, `tileasync=0`, `blankskip=0`, `gpuwarm=0`, `bootsettle=0` | (round 6) each of its changes off, the way before (section 6) |
| `prepspread=0`, `younglog=1`, `bigturn=1`, `halfshown=1` | (round 6) the yard games' preparation in one frame again / Slide & Splash's three causes of vanishing parts back, one by one |
| `gapsay=1` | (measuring) each part of Slide & Splash's world that went from the screen, by name ("[yardgone]"; `ride.sh` turns it on) |
| `stamps=0`, `stillrigs=0` | (sled round) Slide & Splash's small moving things drawn every frame again / a creature that didn't tick read, shaped and drawn every frame again |
| `slidebot=1`, `slidekmh=N` | (measuring) the sled steers itself, aiming for the boosts / its speed held at N km/h |
| `slidepace=NM` | Slide & Splash's pool: each friend drawn every N-th frame, the player every M-th (0: its own, 3 and 2) |
| `daily=0` | (measuring; `tour.sh` sets it) the Daily Spin and the streak don't open by themselves |
| `gctries=N` | the collector's short tries before the stop that isn't cut short (default 1; 4 was worse, section 7) |
| `packs=0` | (2026-12-21) the creatures' move tracks kept as arrays of keyframe arrays (the way before section 8; the boot's log line counts the tracks packed) |
| `ads=1` | the ads shown although `log=1` is on (by default a logged run holds them back) |
| `sleepopen=1` | (measuring) the bedroom's Shh! Sleepover plays as if a bed were bought (the save isn't changed) |
| `unlock=game`, `unlockat=N`, `unlockrepeat=1` | (2026-12-08, measuring) "NEW GAME UNLOCKED!" (`Screens/Unlock`) over MY HOUSE N s (default 2) after its room is in, as when the item that opens `game` is bought (`sleepover`: the bed; a yard game's key, `hoop`: its toy's games, three cards); nothing bought or saved; LATER pressed by itself 3 s after the buttons are up; `unlockrepeat=1`: again 1 s after each one is gone. With `houseroom=bedroom` / `backyard`, the cards fly into that room's games button |

## 3. When a number is off

| what you see | look at | it was, last time |
|---|---|---|
| frames stuck at 22.2 ms (45 fps) with time to spare | `adb shell dumpsys SurfaceFlinger \| grep activeMode` | the screen at 90 Hz: Display60 not applied |
| GPU at its top clock, the CPU idle, low fps | lab.sh with `msaa=`, `filters=0`, `masks=0`, `creatures=0`, `hide=` | 4x MSAA layers, a filter over a whole target, a picture redrawn every frame |
| a screen freezes for seconds as it opens | house.sh / `vlog=N`: the render timed in seconds | one render with thousands of shapes and hundreds of layers (patterns tiled out) |
| p95 33 ms, `main thread's work` over ~14 ms | the `[Perf]` parts | waiting for the creatures' shapes or the rig's step, garbage collections, a per-frame redraw |
| "main thread's work" high, no part explains it | `adb logcat -s Unity:*` | errors written every frame (engine stripping, an `OnGUI` throwing) |
| the app disappears | `adb logcat -d \| grep lowmemorykiller`, then `texdump=N` | MSAA targets kept, big pictures not freed, temporary textures of every size |
| SurfaceFlinger shows the app's layer as `CLIENT` with `ROT_90` | `dumpsys SurfaceFlinger` | pre-rotation off |

Fix the biggest measured cost first, then measure again: tonight's causes were found one at a time, each one hiding the
next.

## 4. Report

- Give the user the before / after numbers for the screens the feature touches (fps, p95, GPU work, memory), measured
  on the A15, not estimated. Never promise a frame rate without measuring it.
- Update this file's baseline if a screen's numbers moved,
  and add a rule to section 1 for any new cause found.
- Leave the phone as found: no `perflab.txt` (the scripts delete it), the screen's stay-awake setting back off.

## 5. Speed on the phone, round 5 (2026-12-18)

Branch `unity-a16-performance-round-5` off `develop` 43a98030 (not merged, not pushed). Measured on the team's second
Galaxy A16 (SM-A165F, **RF8Y80NPX2A**, 3.7 GB RAM, `SERIAL=RF8Y80NPX2A` for every script), release APKs, the phone on USB,
thermal status 0 throughout, battery 51–64 %. Round 4's table (UNITY_LEFT.md, deleted: `git show f8d8c472~1:UNITY_LEFT.md`)
was the other A16: APK 71, **46 frames missed across every step**. This phone, on `develop` d25bb594's release APK
(b5, `alltours.sh`): **251**. Same model, more missed: this one has less free memory under the games (below).

**Before / after** (b5 → the final build; `alltours.sh` once, Hoop / Slide / Pong on the final build twice: "a / b").
"Shown" columns: SurfaceFlinger's present times (what the screen really showed). fps min = Unity's while used; memory =
`TOTAL PSS / GL mtrack` at the tour's end. Rows left out: nothing missed, worst and opening ≤ 34 ms both times. The final
build for the yard games is r7 (= r6 without the freed cover, see "reverted"); every other screen is r6's run.
The park carousel changed since round 4: `g-doku` opens **Hug It Out**, `g-stack` **Who's Squished?**, `g-sort`
**Squishdoku** (a level), `g-hop` **Squish Sort** (the fridge).

| screen (tour: step) | fps min | p95 ms | worst ms | missed | opening ms | memory PSS / GL MB |
|---|---|---|---|---|---|---|
| screens: box | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | – → – | 1049 / 230 → 981 / 213 |
| screens: intro | 60 → 60 | 16.8 → 16.8 | 67 → 83 | 2 → 1 | 17 → 17 |  |
| screens: characters | 60 → 60 | 16.8 → 16.8 | 17 → 18 | 0 → 0 | 83 → 100 |  |
| screens: park | 60 → 60 | 16.8 → 16.8 | 50 → 17 | 1 → 0 | 17 → 17 |  |
| house: house | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 100 → 33 | 1486 / 387 → 1371 / 416 |
| house: map | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 50 → 50 |  |
| house: bedroom | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 167 → 17 |  |
| house: dance | 43 → 56 | 50.0 → 16.9 | 950 → 50 | 19 → 8 | 600 → 400 |  |
| house: bathroom | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 167 → 117 |  |
| house: beach | 60 → 60 | 16.8 → 16.8 | 17 → 50 | 0 → 1 | 33 → 17 |  |
| house: livingroom | - → 60 | 16.8 → 16.8 | 33 → 17 | 1 → 0 | 17 → 17 |  |
| house: catalog | 59 → 59 | 16.8 → 16.8 | 33 → 33 | 2 → 2 | 67 → 83 |  |
| house: renovate | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 50 → 50 |  |
| house: menu-back | - → 60 | - → 16.8 | – → 17 | 0 → 0 | 200 → 34 |  |
| h-kitchen: k-open | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 50 → 50 | 1146 / 280 → 1073 / 246 |
| h-movie: m-open | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 117 → 67 | 1197 / 319 → 1164 / 315 |
| h-beach: beach | 58 → 58 | 16.8 → 16.8 | 34 → 50 | 8 → 10 | 33 → 50 | 1464 / 400 → 1349 / 398 |
| h-feed: feed-open | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 150 → 233 | 1223 / 269 → 1168 / 268 |
| g-squishtime: squishtime | 53 → 54 | 16.8 → 16.8 | 133 → 133 | 4 → 4 | 100 → 100 | 1125 / 333 → 1098 / 338 |
| g-doku: doku-hub | - → 59 | 16.8 → 16.8 | 17 → 33 | 0 → 2 | 333 → 117 | 1331 / 292 → 1348 / 303 |
| g-doku: doku-road | - → - | 16.8 → 16.8 | 33 → 83 | 1 → 1 | 100 → 33 |  |
| g-doku: doku | 56 → 53 | 16.8 → 16.8 | 67 → 83 | 15 → 26 | 83 → 83 |  |
| g-sort: sort-hub | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 50 → 83 | 1124 / 310 → 1113 / 331 |
| g-sort: sort-road | - → - | 16.8 → 16.9 | 17 → 17 | 0 → 0 | 67 → 50 |  |
| g-sort: sort | 60 → 59 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 183 → 50 |  |
| g-stack: stack-hub | - → - | 16.9 → 16.8 | 17 → 17 | 0 → 0 | 300 → 67 | 1141 / 297 → 1081 / 302 |
| g-stack: stack-road | - → - | 16.8 → 16.9 | 17 → 33 | 0 → 1 | 17 → 17 |  |
| g-stack: stack | 59 → 60 | 16.8 → 16.8 | 34 → 17 | 1 → 0 | 17 → 17 |  |
| g-hop: hop-hub | - → - | 16.9 → 16.8 | 17 → 17 | 0 → 0 | 67 → 50 | 1255 / 395 → 1187 / 384 |
| g-hop: hop-road | - → - | 16.9 → 16.9 | 17 → 17 | 0 → 0 | 167 → 117 |  |
| g-hop: hop | 52 → 59 | 16.8 → 16.8 | 283 → 33 | 4 → 3 | 167 → 133 |  |
| y-page: ypage | 60 → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 67 → 67 | 1446 / 424 → 1346 / 421 |
| y-page: ysheet | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 150 → 183 |  |
| y-page: ysheet-back | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 67 → 50 |  |
| y-hoop: yard-hoop | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 167 → 200 / 150 | 1715 / 701 → 1528 / 542 · 1383 / 481 |
| y-hoop: hoop | 42 → 49 / 59 | 33.3 → 16.8 / 16.8 | 133 → 117 / 50 | 71 → 26 / 5 | 100 → 167 / 100 |  |
| y-slide: yard-slide | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 83 → 83 / 83 | 1674 / 666 → 1587 / 712 · 1640 / 722 |
| y-slide: slide | 44 → 32 / 39 | 16.8 → 16.8 / 16.8 | 117 → 533 / 350 | 36 → 18 / 23 | 117 → 83 / 117 |  |
| y-pong: yard-pong | 59 → - / - | 16.8 → 16.9 / 16.8 | 33 → 183 / 34 | 3 → 5 / 3 | 150 → 217 / 150 | 1715 / 588 → 1683 / 612 · 1655 / 633 |
| y-pong: pong | 42 → 43 / 35 | 33.3 → 33.2 / 16.8 | 183 → 217 / 350 | 78 → 48 / 30 | 50 → 50 / 100 |  |
| y-soccer: yard-soccer | - → 60 | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 17 → 17 | 1450 / 456 → 1304 / 450 |
| y-soccer: soccer | 59 → 60 | 16.8 → 16.8 | 33 → 17 | 1 → 0 | 100 → 83 |  |
| y-hopscotch: yard-hopscotch | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 100 → 67 | 1427 / 460 → 1348 / 445 |
| y-tramp: yard-tramp | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 67 → 100 | 1432 / 492 → 1371 / 464 |
| y-tramp: tramp | 60 → 59 | 16.8 → 16.8 | 17 → 33 | 0 → 1 | 17 → 17 |  |
| y-corn: yard-corn | - → - | 16.8 → 16.8 | 17 → 17 | 0 → 0 | 133 → 117 | 1360 / 416 → 1292 / 418 |
| y-corn: corn | 59 → 59 | 16.8 → 16.8 | 33 → 34 | 4 → 6 | 17 → 50 |  |
| **every step** | | | | **251 → 163 / 127** | | |

**What changed** (commits on the branch, each measured on the phone before / after):
- **Park game hubs open staged** (`ParkGameScreen` is an `IStagedScreen` with a `PieceStage`): Hug It Out's hub 333 → 67–117
  ms, Who's Squished? 300 → 67.
- **Squishdoku's level opens with its creatures mounted later** (`CardPieces.MakeLiveLater`, `ResultRig.ForLater`): the
  level's first frame made every board creature (220–227 ms, "Squishdoku: live creature made"); 183 → 33–83 ms.
- **The yard result card is three pictures** (`YardGameArt.Result`): the ×2 offer's end narrowed it in 14 steps, each a
  whole-card redraw of 15–43 ms; now 1–2 ms. Slide 36 → 18–23 missed.
- **Boehm's free space divisor 6** (`Boot`, was Boehm's 3): collections twice as often on a heap ~50–150 MB smaller (PSS
  Hug It Out 1437 → 1358, Slide 1726 → 1587, Sort 1355 → 1208 in one A/B). The cost: Hug It Out's game misses ~5 frames
  more (A/B on the final APK: `gcdiv=3` 18 / 24, 6 26 / 28; b5 15). Kept for the memory: this phone's missed frames in
  Hoop / Pong / Slide come with kswapd0 busy and ~1.5–1.8 GB PSS.
- **Reverted:** the yard's loading cover freed when done (9.6 MB): every PLAY then made it again (Hoop's opening
  100 → 150–283 ms). Rule in section 1.
- **Tools:** `heapcensus=S` (the managed heap by root), `allocparts=1` (a part's garbage), texdump's honest samples
  (memoryless), `rig-test globalsize`, tour.sh's CRLF fix.

**Found, not fixed (round 6):**
- **Ping-Pong's garbage, 1.1–1.7 MB a frame** (two collections every 2 s; the rig's step stops 100–180 ms when one runs on
  its thread). Not the characters (`creatures=0`: 1.5 MB still, though missed frames 89 → 21: the characters cost frame
  time, not garbage). `allocparts=1`: the game's stage reads ~220 KB, the yard layers ~110–130, the UI state ~70,
  "creature GPU draw" ~150–220 (with the rig's thread meanwhile); about half is off the main thread. The PC's realm (game +
  one rig, `yard-test alloc pong`) makes 204 KB a step, mostly strings, JsArrays and V[].
- **The yard result card's first draw: 250–500 ms of GPU** (Slide 533 / 350, Pong 350, `gpu 247–497` on Unity's timing,
  "picture redraw (yard res)" beside it). Next: `vlog=N` at the result, then stage it or draw it before it's shown.
- **The managed heap's ~66 MB of animation tables** (`RiveRig.STATES`: ~750,000 keyframes from boot, 473k JsArrays on the
  census): every collection marks them. Shrinking them is a rig data format change.
- **Hoop's result frame once 267 ms in "yard: ui state"** (one run of ten): `ResultCoins` (the coins paid, `AdHook.Ready`
  starting the ad's load). Time it before changing anything.
- **The Dance Room's 400–600 ms opening**: its disco floor drawn on the first visit after an install or update (`BakedCache`
  by build; 64-layer moments, 64–336 ms of GPU each); `BakePlan` tiles can't split it finer than 448 px.
- **Openings still over 100 ms:** the feeding game (150 / 233, noisy), the yard sheet (150 / 183), Hop's road (167 / 117),
  the bathroom (167 / 117), Characters (83 / 100).

## 6. Speed on the phone, round 6 (2026-12-19)

Galaxy A16 (RF8Y80NPX2A), release APKs only, branch `unity-a16-performance-round-6` (off develop f60dfbdb). After: the yard
games on the final build (f8379840: r6v · r6v2), everything else on the one before it (95b8b740: r6p · r6p2), whose only
differences are in the yard games' view (and the switches). Cornhole's second value is the earlier build's too (its runs
were stopped at the user's word). Same columns as round 5: "shown" values (SurfaceFlinger's present times), fps min =
Unity's while used, memory = PSS / GL mtrack at the tour's end. Rows left out: nothing missed, worst and
opening ≤ 34 ms in every run.

**Where the before numbers come from**, as two of round 6's own "before" runs had measured the wrong screens:
- the yard games: r6a2 / r6a3 (develop + round 5, on tours fixed for the 9-card yard page, c4864722). Round 5's yard rows
  (and its 163 / 127 total) don't compare: its `y-pong` was Hopscotch, its `y-slide` Hoop Climb.
- the kitchen, movie, beach and feeding tours: f6 (round 5's own last run). r6a's had measured the Daily Spin, which lay
  over the menu that morning; the regressions an earlier version of this section listed there never were.
- everything else: r6a. `y-soccer` = Penalty Kick, `y-tramp` = Bounce Up.

Ads are held back in the after runs (`log=1`, rule in section 1): a result card's banner isn't in those numbers.

| screen (tour: step) | fps min | p95 ms | worst ms | missed | opening ms | memory PSS / GL MB |
|---|---|---|---|---|---|---|
| screens: box | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | – → – / – | 938 / 198 → 930 / 194 · 988 / 224 |
| screens: intro | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 67 → 67 / 100 | 1 → 1 / 1 | 17 → 33 / 17 |  |
| screens: characters | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 100 → 100 / 67 |  |
| screens: park | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 34 / 33 | 0 → 2 / 2 | 17 → 17 / 17 |  |
| house: house | 59 → 60 / 60 | 16.8 → 16.8 / 16.8 | 33 → 33 / 33 | 1 → 1 / 1 | 133 → 67 / 50 | 1377 / 369 → 1297 / 372 · 1153 / 247 |
| house: map | - → - / - | 16.8 → 16.8 / 16.9 | 17 → 17 / 17 | 0 → 0 / 0 | 33 → 50 / 50 |  |
| house: bedroom | 60 → 59 / 60 | 16.8 → 16.8 / 16.8 | 17 → 33 / 17 | 0 → 1 / 0 | 67 → 17 / 50 |  |
| house: dance | 60 → 60 / 60 | 16.9 → 16.8 / 16.8 | 67 → 17 / 17 | 6 → 0 / 0 | 267 → 17 / 17 |  |
| house: bathroom | - → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 117 → 200 / 17 |  |
| house: beach | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 17 → 50 / 33 |  |
| house: livingroom | 60 → 60 / 59 | 16.8 → 16.8 / 16.8 | 33 → 17 / 17 | 1 → 0 / 0 | 17 → 33 / 17 |  |
| house: backyard | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 350 → 300 / 33 |  |
| house: catalog | 58 → 59 / 59 | 16.8 → 16.8 / 16.8 | 84 → 33 / 33 | 1 → 2 / 1 | 50 → 117 / 67 |  |
| house: menu-back | 60 → 60 / 60 | 16.9 → 16.8 / 16.8 | 33 → 17 / 17 | 1 → 0 / 0 | 17 → 33 / 33 |  |
| h-kitchen: k-open | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 50 → 33 / 50 | 1074 / 247 → 1043 / 229 · 1034 / 229 |
| h-movie: m-open | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 33 / 17 | 0 → 1 / 0 | 67 → 83 / 33 | 1164 / 316 → 1155 / 325 · 1054 / 264 |
| h-beach: beach | 58 → 59 / 58 | 16.8 → 16.8 / 16.8 | 50 → 33 / 67 | 10 → 8 / 9 | 50 → 33 / 33 | 1349 / 398 → 1317 / 347 · 1332 / 405 |
| h-feed: feed-open | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 233 → 117 / 133 | 1169 / 268 → 1121 / 255 · 1157 / 253 |
| g-squishtime: squishtime | 52 → 54 / 55 | 16.8 → 16.8 / 16.8 | 150 → 150 / 150 | 6 → 5 / 7 | 100 → 100 / 100 | 1078 / 328 → 1067 / 335 · 1078 / 335 |
| g-doku: doku-hub | - → - / - | 16.8 → 16.8 / 16.8 | 50 → 33 / 33 | 2 → 1 / 2 | 117 → 100 / 133 | 1365 / 319 → 1366 / 303 · 1448 / 319 |
| g-doku: doku-road | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 33 / 83 | 0 → 1 / 3 | 67 → 33 / 50 |  |
| g-doku: doku | 55 → 56 / 55 | 16.9 → 16.8 / 16.8 | 100 → 100 / 84 | 42 → 17 / 22 | 83 → 33 / 33 |  |
| g-sort: sort-hub | 60 → - / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 100 → 67 / 83 | 1116 / 358 → 1079 / 347 · 1075 / 319 |
| g-sort: sort-road | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 67 → 50 / 67 |  |
| g-sort: sort | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 67 → 50 / 100 |  |
| g-stack: stack-hub | - → - / 60 | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 83 → 200 / 100 | 1039 / 292 → 1033 / 292 · 1069 / 298 |
| g-stack: stack-road | - → - / - | 16.8 → 16.9 / 16.9 | 17 → 17 / 17 | 0 → 0 / 0 | 17 → 17 / 67 |  |
| g-stack: stack | 59 → 60 / 60 | 16.8 → 16.8 / 16.8 | 33 → 33 / 17 | 1 → 1 / 0 | 17 → 17 / 17 |  |
| g-hop: hop-hub | - → - / - | 16.8 → 16.8 / 16.9 | 17 → 17 / 17 | 0 → 0 / 0 | 50 → 67 / 50 | 1254 / 419 → 1220 / 410 · 1166 / 372 |
| g-hop: hop-road | 60 → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 150 → 67 / 67 |  |
| g-hop: hop | 58 → 57 / 58 | 16.8 → 16.8 / 16.8 | 67 → 67 / 50 | 6 → 7 / 6 | 150 → 133 / 167 |  |
| y-page: ypage | 60 → 60 / 60 | 16.8 → 16.8 / 16.8 | 17 → 33 / 17 | 0 → 1 / 0 | 67 → 67 / 83 | 1289 / 414 → 1311 / 411 · 1341 / 391 |
| y-page: ysheet | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 150 → 100 / 117 |  |
| y-page: ysheet-back | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 83 → 83 / 83 |  |
| y-hoop: yard-hoop | - → - / 60 | 16.9 → 16.7 / 16.7 | 17 → 17 / 17 | 0 → 0 / 0 | 167 → 100 / 100 | 1757 / 848 → 1470 / 545 · 1427 / 510 |
| y-hoop: hoop | 23 → 58 / 49 | 17.2 → 16.8 / 16.8 | 517 → 50 / 333 | 50 → 9 / 14 | 133 → 150 / 166 |  |
| y-soccer: yard-soccer | - → - / - | 16.8 → 16.8 / 16.7 | 17 → 267 / 17 | 0 → 1 / 0 | 100 → 100 / 100 | 1553 / 539 → 1496 / 522 · 1477 / 464 |
| y-soccer: soccer | 44 → 54 / 54 | 16.9 → 16.8 / 16.8 | 167 → 83 / 83 | 43 → 19 / 20 | 150 → 117 / 133 |  |
| y-hopscotch: yard-hopscotch | - → 60 / - | 16.8 → 16.8 / 16.8 | 200 → 17 / 67 | 5 → 0 / 2 | 150 → 200 / 283 | 1676 / 560 → 1557 / 561 · 1583 / 596 |
| y-hopscotch: hopscotch | 44 → 54 / 50 | 33.3 → 16.8 / 33.2 | 233 → 67 / 183 | 68 → 34 / 51 | 83 → 83 / 117 |  |
| y-tramp: yard-tramp | - → - / - | 16.8 → 16.7 / 16.7 | 17 → 17 / 17 | 0 → 0 / 0 | 50 → 83 / 83 | 1530 / 566 → 1459 / 580 · 1600 / 631 |
| y-tramp: tramp | 45 → 52 / 53 | 16.8 → 16.8 / 16.8 | 317 → 117 / 100 | 28 → 22 / 13 | 100 → 100 / 117 |  |
| y-slide: yard-slide | - → - / - | 16.8 → 16.7 / 16.8 | 17 → 17 / 33 | 0 → 0 / 1 | 100 → 133 / 100 | 1649 / 716 → 1664 / 721 · 1639 / 685 |
| y-slide: slide-sheet | - → - / - | 16.8 → 16.8 / 16.9 | 17 → 17 / 17 | 0 → 0 / 0 | 167 → 67 / 67 |  |
| y-slide: slide | 36 → 43 / 49 | 50.0 → 33.3 / 33.3 | 167 → 67 / 67 | 192 → 82 / 65 | 83 → 167 / 83 |  |
| y-corn: yard-corn | - → - / - | 16.8 → 16.8 / 16.8 | 17 → 17 / 17 | 0 → 0 / 0 | 67 → 83 / 117 | 1314 / 415 → 1366 / 428 · 1366 / 444 |
| y-corn: corn | 60 → 60 / 59 | 16.8 → 16.8 / 16.8 | 17 → 17 / 33 | 0 → 0 / 2 | 67 → 83 / 100 |  |
| y-pong: yard-pong | - → 60 / - | 16.8 → 16.8 / 16.7 | 17 → 167 / 17 | 0 → 2 / 0 | 167 → 200 / 83 | 1368 / 447 → 1454 / 435 · 1391 / 417 |
| y-pong: pong | 58 → 59 / 59 | 16.8 → 16.8 / 16.8 | 34 → 50 / 33 | 10 → 8 / 12 | 83 → 33 / 50 |  |
| **every step** | | | | **474 → 226 / 234** | | |

**What changed** (each measured on the phone with its switch off / on):
- **Launch**: the vector shaders' first use is drawn under the launch screen (`GpuWarm`), and what the rig's scripts leave
  for a moment after the boot is done in its first step (`RigHost.SettleMs`): worst frame shown 1017 / 1217 → 200 / 167 ms.
  The yard's slow bake tiles (100–140 ms of `vector: execute`) were the same first use: 8 → 0 in a y-hoop run.
- **What's under a clip is drawn no further than the clip** (c04fdb7a): the Dance Room's first visit 550 / 383 → 67 / 67 ms,
  2 / 1 → 0 / 0 missed. Its floor's tiles now load off the main thread (95b8b740).
- **Slide & Splash** (400fbb5b, 891f1b4b, 200be292, 9c448ab2): its hidden world isn't drawn, a run of elements that
  changed keeps its picture, no regex per frame. 192 → 61–87 missed in the A/B runs, its main thread 20 → 7–10 ms.
- **CHOOSE & GO drawn behind the how-to sheet** (95b8b740): 150–167 → 83 ms.
- **No regex in per-frame code** (891f1b4b), shared vector shapes (2f1f84f2), saved pictures read without a copy (b3255d72).
- **Yard garbage** (a2aa17a3): dom-shim / yard-host caches, reused lists. Hopscotch 1990 → 1604 KB a frame, Hoop
  624 → 558. The rewarded ad's SDK starts as the game opens, under its cover.
- **Hopscotch's crowd steps every other frame** (680d58ff): 3.1 → 1.6 MB of garbage a frame on the PC; rig step
  13–15 → 9–10 ms.
- **Hug It Out: the collector's divisor 3 while it plays** (a94584e8, `GcTune.Roomy`; 6 elsewhere): no PSS cost there.
- **The yard result card** (182d7d35): its blurred shadow is a quarter-size picture of its own, its box keeps only the
  hard edges (122 ms of GPU a draw, 14 times in the ×2's steps), the first draws are spread over three frames.
- **Squish Sort's road walker mounted on the rig's thread** while the road is staged (0905ec10): 150 → 67 ms.
- **Slide & Splash's walls and trees no longer vanish** (f8379840; seen by the user, older than this round): the three
  causes are in section 1's rule on moving pictures. A filmed ride: holes 35 times (157 frames) → 2 (one is the loading
  cover, one a 4-frame strip at the bottom edge). Final build, three tours each way: 0–1 elements vanished per window
  against 23–184. No speed gain: 64 / 81 / 66 missed with it, 64 / 76 / 82 without.
- **The yard games' preparation behind the how-to sheet spread over its frames** (f8379840): Bounce Up's opening
  100 / 117 / 100 ms, 183 / 117 / 117 in one frame.
- **House pieces with nothing in them aren't drawn** (95b8b740): a 14 MB empty picture fewer in the Dance Room.
- **Tools:** `layerscan` and `layers` (what a picture's tiles draw), `bake step` and `creature draw` lines, `LogLong`, the ad
  guard (4f6d8838), tours for the 9-card yard page, `dance-first`.

**Reverted:** BakePlan quartering its tiles to 112 px (ebd0ac1c: four times as many steps of the same length; Dance Room
6 → 42 missed); Slide's sled shadow moved instead of redrawn (f232c0b0: 61–87 missed with it, 46–103 without: no gain).

**Worse, or no better than before:**
- Openings: Bounce Up's card 50 → 83 / 83 ms, Cornhole's 67 → 83 / 117, Hopscotch's 150 → 200 / 283 (the 283: a collector
  pause), MY HOUSE's map 33 → 50 / 50, the catalog's 50 → 117 / 67. The bathroom (200) and the backyard (300) are first
  visits after an install; 17 and 33 on the next.
- Squish Stack's hub 83 → 200 / 100 ms: noise as far as can be told (with `clipbox` 100 / 67 / 50, without 150 / 50 / 50).
- No gain: Ping-Pong in play (10 → 8 / 12 / 14 missed, GL the same), Squish Hop's play, the beach, the feeding game's play
  (nothing was missed there), Squish Time's opening (one 150 ms frame). The menu's park 0 → 2 / 2 missed.
- Bounce Up's third run 11 missed, Penalty Kick's 14 (r6v3): the spread of one build is that wide; 82 and 65 on Slide are
  the same result.

**Found, not fixed (round 7):**
- **The collector's pauses are what's left in play**: 100–350 ms at a managed heap of ~480 MB, on whichever thread runs it
  ("1 GC" beside the big frames of Penalty Kick, Hoop, Hopscotch; also brief item 4, Hoop's 267 ms in
  "yard: ui state": a pause that landed there, 333 ms in r6v2, not that code). Fewer come from less garbage; shorter ones only from a
  smaller heap: the ~66 MB of `RiveRig.STATES` keyframes (750,000 of them, brief item 7), not started: ask first.
- **The rig step's garbage**: ~85 % of Ping-Pong's ~1.9 MB a frame (`allocparts=1`, overlap off), spread thin: arrays the
  biggest part, strings written to attributes 12–13 %.
- **Slide & Splash** is the weakest game still: 64–82 missed a tour, p95 33 ms. Its GL memory was 846 / 768 / 706 MB with the
  vanishing fix and 738 / 718 / 715 without: watch it.
- **A yard poster's markup**, ~60 ms under the loading cover, and the menu's first frames under the launch screen (~100).
- **A real banner's cost on a result card** isn't measured any more: `ads=1`, and look, don't tap.

## 7. Slide & Splash, the sled round (2026-12-20)

Galaxy A16 (RF8Y80NPX2A), release APKs, branch `unity-a16-sled-60fps` off develop c9392f2a. The user's report: stutters,
and big drops when hitting targets and gaining speed. Before = develop (one run). After = the final build, sled9
(7b9b0a93), two runs ("a / b"). "Ride" is GO to the lip of the hill; "landing" is the fall, the pool and the result card.

| run: step | fps min | p95 ms | worst ms | missed of shown | opening ms | PSS MB |
|---|---|---|---|---|---|---|
| 110 km/h: ride | 36 → 57 / 58 | 33.4 → 16.8 / 16.8 | 583 → 50 / 67 | 269 of 2,021 → 17 of 1,992 / 19 of 1,980 | 117 → 100 / 167 | 1968 → 1693 / 1755 |
| 110 km/h: landing | 13 → 55 / 56 | 83.4 → 16.8 / 16.8 | 250 → 167 / 67 | 160 of 491 → 14 of 1,211 / 21 of 1,230 | – | |
| steers itself into the boosts: ride | no before run → 58 / 59 | 16.8 / 16.8 | 83 / 50 | 5 of 2,891 / 12 of 2,893 | 133 / 133 | 1762 / 1786 |
| steers itself into the boosts: landing | no before run → 55 / 51 | 16.8 / 16.8 | 117 / 300 | 31 of 2,248 / 23 of 2,208 | – | |

The before landing showed fewer frames (491) because it ran so slowly, so compare shares there: 33 % → 1–2 %.

**The other yard games** (frames missed in play, round 6's three runs → sled9's two): Hoop Shot 9, 14 → 7, 6; Penalty Kick
19, 20, 14 → 6, 7; Hopscotch 34, 51 → 19, 15; Bounce Up 22, 13, 11 → 12, 17; Ping-Pong 8, 12, 14 → 11, 7. MY HOUSE, one run:
4 missed over the whole tour (catalog 3, living room 1). Cornhole wasn't run (the user's word).

**What changed:**
- **No camera zoom on a boost** (c35110c3, the user's wish): one scale, 0.86, all ride. The slow pull-back with speed went too.
- **Stamps** for spray, stars, trees, clouds and the splash (c35110c3), their shader made ready under the cover (aa3d8f03).
- **The pool's friends** made before the ride, held till seen, drawn in turns (c35110c3, aa3d8f03); a creature that didn't tick
  keeps its picture (2fa94bb1, 5f8620d0: the landing missed 35 and 37, 198 with `stillrigs=0`).
- **The yard page's hidden hub no longer leaves a creature ticking** per game opened (68602413).
- **The near lawn fades thing by thing**; the result card's parts and saves (6da45cd3); the flash waits for pictures (1394919e).
- **The scenery's screen scale was applied twice** (5f8620d0): once now.

**Tried and taken out:**
- The collector's whole sweep run under the loading cover: 167 and 250 ms freezes with it, one 50 ms frame without.
- Four short collector tries in place of one: 23 and 10 frames missed in the boost rides, 5 and 7 with one (same build).

**Not met, or left:**
- **0 missed frames isn't reached.** What's left in play is nearly all collector pauses ("1 GC" beside the frame): 50–67 ms in
  the ride, now and then 150–300 ms in the pool or on the card. A smaller heap is the lever: the ~66 MB of `RiveRig.STATES`
  keyframes, which needs the user's OK.
- **The ride's opening** (100–167 ms) is no better than before (117). It's under the loading cover, with the game's clock held.
- **The landing's worst single frame** was 167 / 67 and 117 / 300 ms, against 250 before: far fewer bad frames, but one can be as long.
- **Big creatures have jagged edges** when shown large: not looked into.

**The four-arrow turbo (2026-12-28), not measured on the phone** (no phone or Unity in that session; `yard-test turbo`, `stills`):
the gold plate is four arrows (`GOLDAT`), 3 s of rushing (up to 62 km/h over the speed shown, 197 at most, full for 0.5 s and then fading) in which
nothing slows you. Built to the stamps' rules: the four arrows are one look, each its own element, only faded (in steps of 0.05);
nothing is drawn round you; the streaks (9 white, 7 gold in the turbo) are moved; what you run into stays as it is. No zoom. **What to watch on the phone:** the world goes by faster than before (136 at most till now), so its chunks and
tiles are made up to 1.45x as often; ride `ride.sh` with the bot and look at the turbo's 3 s. Too dear: cap the rush's 62 in `update` (`Math.min(62, 172 - st.v)`).

## 8. The creatures' moves packed (2026-12-21)

Branch: develop. **Not measured on the phone yet** (no phone or Unity in that session): the numbers below are the PC's
(`tools/unity/rig-test`, dotnet), the realm after Unity's settled boot (`SETTLE=64`). Run the yard-game tours with `packs=0`
and without, alternating (section 2), and put the phone's numbers here.

Round 7 left the collector's pauses (50–300 ms, "1 GC" beside the frame) as what's left in play, and a smaller heap as the
lever. The biggest part of the heap the collector marks was the creatures' moves: every move of every creature (3,567
moves before the settle, 114 creatures, the held-food moves pet-holds.js adds after it), each channel a list of keyframe
arrays.

| the realm after the boot (`rig-test globalsize`) | before (`PACK=0`) | after |
|---|---|---|
| objects reachable | 1,703,481 | 404,182 |
| their size (estimated) | 220 MB | 75 MB, of which 33 MB plain numbers (`double[]`, not scanned) |
| JsArray objects' size | 168.6 MB | 19.9 MB |
| move tracks packed / keyframes | — | 107,106 / 1,299,614 |

Checked:
- `run.mjs`, every roster creature (118) x 19 scenarios, one creature a process: 114 all equal as markup; bunbun (3
  snapshots), jinni (2) and seaturtle (1) differ by at most 0.014 % of pixels, the same snapshots with `PACK=0`: older
  than this. Tracks unpacked while they played: 0, but 3 each for pixie and sugarplum (their frames equal all the same).
- `rig-test packcheck`: STATES as JSON (22.3 MB), the same SHA-256 packed and not: all 107,106 tracks unpack to the same
  values.
- (`run.mjs --all` in one process runs out of memory on this PC, with `PACK=0` too: hoot's `feed` and others past ~150
  runs. Run the roster a creature a process.)

**What to expect on the phone** (not measured): shorter collector pauses (fewer objects to mark), not fewer of them: the
garbage a frame is the same. Moves added after the boot (a game's own) stay as they were. Not done: making a creature's
moves only when it first appears (the other half of the idea: most of the 114 creatures' moves are never used in a session).

## 9. The Deals cards, the gem jar's pop-up and the chests' cards (2026-12-26)

**Not measured on the phone yet** (no phone or Unity in that session): before calling it done, run the Shop's and the chest's
tours on a release APK of the commit before and of this one (section 2), Deals scrolled end to end, a gem video, the jar
smashed, a Common and an epic chest opened. The numbers below are the PC's: `shop-test dealscost` (garbage, pieces, markup a
frame) and `shop-test jarframes`.

What's new: each Deals card is a scene made ahead (`tools/shop-cards/bake.cjs` → `Resources/Shop/deals`, `Screens/Shop/
ShopScenes.cs`) with only its words, prices and counts drawn over it; the pop-up when a video's gems come (`ShopJar.cs`); the
+N gems card (`Resources/Chests/gemcard`, `ChestSmashView.GemCard`); the characters' card flying out of the chest, flipping
(`CardFlight`, `RevealCard`); the jar's room, the crystal cave.

| a frame, on the PC (832 x 384 dp) | before | after |
|---|---|---|
| Deals at rest: garbage / pieces drawn again / their markup | 815 KB / 4 / 18.0 KB | 17.5 KB / 0 / 0 |
| Deals at the jar: the same | 822 KB / 4 / 17.3 KB | 24 KB / 0.02 / 0.1 KB |
| a video's gems coming, start to end | 826 KB / 4.2 / 17.7 KB, 55 pieces at most | 30 KB / 0.07 / 0.4 KB, 153 pieces at most |
| the +1,500 card flying | 634 KB / 0.2 / 0.1 KB, 93 pieces | 650 KB / 0.2 / 0.1 KB, 94 pieces |
| the +1,500 card landed | 624 KB / 0.7 / 4.2 KB, 66 pieces | 648 KB / 0.8 / 4.7 KB, 112 pieces |

- **To watch on the phone:** the pop-up's 153 pieces (100 gems falling, 44 in the air at once, their trails; each a small
  picture drawn once and moved): if its draw calls or GPU are off, fewer in the air first. The reveal's ~630 KB of garbage a
  frame is older than this and still there.
- **Pictures:** the Deals scenes are 12.8 Mpx (12.8 MB as ASTC 4x4) with the shut chests, the jar's gems a picture at a time
  (0.13 MB each), the pop-up's 1.7 MB (loaded as the video starts), the gem card's 1.7 MB (loaded as the jar's room opens). All
  let go as the Shop or the chest closes (`ShopScreen.Gone`, `ChestSmashView.ForgetCards`). ~21 MB more in the APK.

### The Gems tab's packs (2026-12-26)

The same pattern (`Screens/Shop/ShopPacks.cs`, `Resources/Shop/deals/pack-*`): a scene a pack, with its name, amount, price, tag
and 2X over it. **Not measured on the phone either**: add the Gems tab to the tour above. On the PC (`shop-test packsflow`), a
frame at rest: 756 KB of garbage and 2 cards drawn again (46 KB of markup, their turning rays) before, 16 KB and none after, in
42 pieces (17 before). Its pictures: 1.6 Mpx (1.6 MB as ASTC 4x4), loaded and let go with the Deals scenes; 2.2 MB more in the APK.

### The gem packs smashed in the crystal cave (2026-12-26)

A pack bought opens in the crystal cave: the pack itself is smashed (`chest-gems.js` → `models.json`, six groups `gemhandful` …
`gemmountain`; `ChestSmashView.StartPack`), the gem jar's engine, room and card, no new pictures but the card with a blank ribbon
(`gemcard/front-pack.png`, let go with the others). A gem or two fall with each part broken off (`Drops`), the Vault's wheel
turns (`spin`: its piece's turn, nothing drawn again), the Mountain erupts for 1.3 s before it bursts (`Erupts`, 44 gems, each a
picture moved). **Not measured on the phone**: open each in the Shop's lab (`gempack=1` … `6`), the Mountain and the Vault first
(the most gems; the largest pieces). On the PC (`shop-test packframes -`), first tap to the reveal:

| drawn again a frame (at most) | pieces | markup | screens |
|---|---|---|---|
| the gem jar | 2.0 (33) | 55.9 KB (554) | 0.40 (2.23) |
| Handful | 2.0 (93) | 23.0 KB (548) | 0.33 (3.08) |
| Pouch | 2.0 (88) | 10.1 KB (234) | 0.21 (2.12) |
| Bag | 2.0 (92) | 19.6 KB (542) | 0.24 (2.39) |
| Treasure | 2.0 (92) | 22.2 KB (588) | 0.36 (3.02) |
| Vault | 2.0 (91) | 33.8 KB (608) | 0.51 (5.28) |
| Mountain | 2.0 (75) | 32.1 KB (557) | 0.50 (3.88) |

- **To watch:** the Vault's worst frame redraws 5.3 screens (the burst: its shards are the largest). If that frame is long on
  the phone, fewer shards (`pieN`) before a smaller vault.

### The Coins tab's packs and the treasury (2026-12-27)

The gem → coin swaps as the gem packs above: a scene a card (`Screens/Shop/ShopCoins.cs`, `Resources/Shop/deals/coin-*`), then the
thing itself smashed (`chest-coins.js`, groups `coinpot`, `coinbarrel`, `coinvault`; `ChestSmashView._coins`) in a gold vault of its
own (`Chests/vault/coins.jpg`, `tools/chest/vault-room.mjs coins`), its card `gemcard/front-coin`, `back-coin`, `coins`. The same
engine and pieces, coins for the gems. **Not measured on the phone, nor run in Unity**: the Coins tab in the Shop's tour, then
`coinpack=1` … `3`, the Vault first. On the PC, the Coins tab at rest draws nothing again (`shop-test coinsflow`); first tap to the
reveal (`shop-test packframes -`):

| drawn again a frame (at most) | pieces | markup | screens |
|---|---|---|---|
| Pot of Gold | 2.0 (93) | 22.2 KB (520) | 0.31 (2.79) |
| Pirate Barrel | 2.0 (90) | 27.9 KB (596) | 0.35 (2.30) |
| Gold Vault | 0.0 (7) | 6.4 KB (37) | 0.15 (1.52) |

- **Pictures:** the three scenes 1.2 Mpx (1.2 MB as ASTC 4x4), loaded and let go with the Deals scenes; the room is one more of the
  vault rooms' size, only one of them loaded at a time; the card's let go with the gems' (`ForgetCards`), and
  the Gold Vault's heap with it (`gemcard/vault-spill`, 0.2 Mpx).
- **The Gold Vault is the one in the room's wall, and its door opens** (`ChestDoor.cs`; its room `Chests/vault/coins-vault.jpg`, one
  room picture held at a time as ever): its layer is drawn once, not at every hit, and there are no shards, shadow or rays, so its
  worst frame draws 38 KB where a burst draws ~600. The door is its pieces narrowed about the hinge; the gold is the Shop's coin
  pictures moved; a punch shakes the room by moving its picture (8 dp larger than the screen all round), not drawing it.
  509 coins come out in ~6 s (the user: "much more coins"), but what lands goes into five heaps (one picture, `gemcard/vault-spill`,
  grown), and a coin's piece is used again for the next: 220 pieces on the screen at most, the HUD's and the room's among them.
  The gold that stays in the vault is painted in the room's picture, the rest slides over it: nothing more to draw.
  **To watch on the phone:** the frames while it pours. If they're long, shorter lives (`Pour`) or a slower slide before fewer rows
  (`ROWS_UP`): those two are what's up at once, the rows only how long it lasts.

## 9. The yard games' HUD and the markup writer (2026-12-27)

Branch: develop. **Not measured on the phone** (no phone or Unity in that session): the numbers are the PC's (dotnet). Run the
yard tours before and after, and put the phone's numbers here.

| HUD, a frame in play (`yard-test hudcheck`, the phone's ~7x slower) | garbage KB, before -> after | ms, before -> after |
|---|---|---|
| Hoop Shot | 5.8 -> 3.0 | 0.086 -> 0.011 |
| Bounce Dunk | 5.0 -> 3.1 | 0.043 -> 0.016 |
| Hoop Climb | 2.5 -> 1.1 | 0.026 -> 0.011 |
| Penalty Kick | 5.0 -> 1.9 | 0.125 -> 0.009 |
| Hopscotch | 11.4 -> 6.8 | 0.048 -> 0.024 |
| Bounce Up | 10.7 -> 7.2 | 0.143 -> 0.041 |
| Slide & Splash | 14.7 -> 12.2 | 0.094 -> 0.033 |
| Cornhole | 8.2 -> 2.0 | 0.117 -> 0.006 |
| Ping-Pong | 6.9 -> 2.2 | 0.062 -> 0.011 |

(One run each, four at a time: the garbage is exact, the ms vary by run.) It's a small part of these games' garbage: the rig's
step still makes 67-305 KB a frame on the PC.

**What changed:**
- `YardGameModel`: a piece's markup is found by its key and size with no text made; the keys, words' widths, hint's lines and
  pills' styles are worked out again only when they change.
- A pill's key has its marks' colours: two pills of the same text in other colours were one picture.
- `Dom.Serialize` / `StartTag`: kept builders, a style's names read from its shape, an unchanged start tag given back as it was.
  Writing every element of Ping-Pong 1,375 -> 581 KB, Slide & Splash 1,635 -> 1,052, the time the same. In Slide's real walk
  (`sprites 85 900`) that's 4-7 KB a frame.

**Checked:** `hudcheck` (nine games, and 12,000 made-up states), `domcheck` (nine games, 119 creatures of which only 19 are drawn
without webgame's build) and `sprites` with `YARD_FINGER`: the same files before and after, but for the pill's key.

**Looked at, not worth it:** the menu screens (`screens-test bench`: under 0.1 ms and 18 KB a frame at rest; the tutorial's
~140 KB is the preview's own wallet, not the game); keeping the rig's path texts for reuse (they almost never repeat).
`readalloc` counts the HUD's first drawing in its average (23-48 KB): use `hudcheck` for the HUD.

## 10. Settings' Delete account (2026-12-27)

A fifth PROFILE row opens `Screens/Settings/LeaveView` full screen (it was a box over Settings for a day): the player's squad
crying in the rain outside the house, and a card beside it (why, what goes and the word DELETE, the goodbye); staying, the sun
comes out. How it's kept cheap:

- the house, the hill the squad stands on and their shadows are one picture; the evening is one `Solid` over it, faded out
  for staying (never a second picture);
- the clouds (3), the rain (16 pieces of three streaks) and the hearts (9) are drawn once and only moved;
- every piece is kept, its markup made again only when what it shows changes (`Stale` / `Draw` / `Show`): `Pieces()` makes no
  garbage at all;
- the squad: at most three live rigs, `Later` (MY HOUSE runs four), their sad cut-outs till they're up;
- `DrawBudgetMs` 8: the opening's 39 pictures come over a few frames, the house first.

**Not measured on the phone, nor run in Unity**: made without either. On the PC (`screens-test bench`; its rigs aren't in it):

| a frame | `Pieces()` | garbage | pieces | drawn again |
|---|---|---|---|---|
| Settings before | 0.009 ms | 4.6 KB | 22 | 0 |
| Settings after (a row more) | 0.010 ms | 4.8 KB | 23 | 0 |
| why, raining (`scr-leave`, 1-3 s) | 0.005 ms | 0 | 39 | 0 |
| what goes (`scr-leave-sure`, 1-3 s) | 0.005 ms | 0 | 37 | 0 |
| staying (`scr-leave-stay`, 0.2-2 s) | 0.003 ms | 0 | 35 | 1 at most (each heart once) |
| the opening frame | 1.8 ms | 1.6 MB, once | 39 | 39 |

- **To watch on the phone:** the opening and the step to "Say goodbye?" (their pictures, and three rigs mounting), the rain with
  three `resSob` rigs going (tears are drawn by the rig), and the caret's blink with the keyboard up.

## 11. The Level Pass's crests, the Characters stand, a chest's first frames (2026-12-28)

- **The Level Pass** shows each level's own crest (`Menu/LevelLooks`, greyed until reached) where it had one yellow disc
  picture. Each is drawn once and kept by its key (`PageDraw.Keyed + "lv|…"`), then only moved and scaled (the bob, the picked
  one's growth). They come over the opening's first frames: `PageDraw.Later` compiles one on a worker and draws at most one a
  frame, and at most two crests' markup is made a frame (`LevelPassModel.CrestsAFrame`). `SvgCap` 48 keeps the row's crests
  while it's scrolled back and forth. Only the crests in view are in the page.
- **Characters**: the stand (GET / CHOOSE) is drawn once a creature looked at; the chest on it is the Shop's own texture.
- **A chest's or pack's opening**: the smash is drawn only once the vault over it is whole; `ChestOpening.Covers` says no until
  then, so the Shop is drawn under the vault's 0.15 s fade in (it was hidden from the first frame).

**Not measured on the phone, nor run in Unity**: made without either. **To watch on the phone:** opening the Level Pass and
flicking its row fast (a crest a frame, ~275 x 250 px each, up to ~40 kept: ~11 MB), and the first frames of a chest's opening
(the Shop and the vault both drawn for ~0.15 s).

## 12. Stress Squish's way out, the Sleepover's hands, pillows and night alone, the hockey rival's arm (2026-12-28)

- **Stress Squish: leaving** shows the park's own two cards (`SquishLeave`: `GameCards.LeaveCard`, then the results card alone,
  `YardGameModel.ResultAlone`), not new ones. Each piece is drawn once, then only moved and faded: nothing is drawn again at
  rest. No card up: nothing of it is made or shown.
- **Shh! Sleepover: hands on the blanket.** Each squishy's pair is one small picture, drawn once in its body's own colour
  (`SleepRigs`), then only moved. Its own arms are hidden on the rig while it's in bed and shown again as it gets up. In bed there's
  a pillow for each player, a small picture each, drawn once (it was one wide picture of five or six).
- **Shh! Sleepover: a night on its own** (`SleepAlone`). It dances the rig's own dance (`Play("dance")`), then
  throws its pillow from paw to paw, lets it drop on the bed and jumps on it. One pillow: a picture drawn once and moved while
  it's loose or in the air, the rig's own prop part while it's held. The arms are never stretched. Move tables from 0 to 1 are read with `SleepSquad.K`.
- **A level up while playing: a banner, never a stop** (`Games/Shared/LevelBanner`, 2026-12-28: the park games, Shh!
  Sleepover's Blitz between its nights). In the park games it was a card, its GOT IT! and a
  whole-screen dim, the run waiting under them. Now one picture, a third of the card's size: its words measured and its markup
  made once a level up, then only moved and faded (gone from the list when it's out). It's made while the game runs, so its first
  frame is one to watch on the phone. No dim, no button. Touches go through it.
- **Shh! Sleepover's Blitz goes on from night to night** (2026-12-28). It stopped under a veil with three big pictures at each
  night, three more decoded while it stood. Nothing big is loaded in a run now; the pictures are HOW TO PLAY's, one set
  ahead, the set two back let go.
- **The ad permission popup and Settings' PRIVACY rows** (2026-12-28; `App/Ads.cs`, `AdConsent.java`, `SettingsView`). Google is
  asked once a launch, the first time the menu stands alone or a screen wants an ad; the popup (Europe, the UK...) opens on
  the menu only. A frame's check on the menu allocates nothing; the profile's age is read again only when the profile is
  another object. Its web view exists only while the popup is up. `ads: permission asked` in the [Perf] log is the call.
  **Not measured on the phone, nor run in Unity**; Developer mode > Ads as in Europe shows the popup from anywhere.
- **Penalty Kick: the keeper's footwork** (`webgame/app/yg-soccer.js`, `gk`, 2026-12-28). Side-steps, a hop as the ball's struck,
  up off his side and back to the middle: the same one rig drawn as often as before, only other numbers in its pose. `stL` / `stR`
  (`patches.mjs`) are a foot's own way out to the side in any creature's pose; not given, a foot is where it was. He lies on the grass on his own
  side: its width is measured once, 120 ms after he's made, under the loading cover (`sides`). Not measured on
  the phone yet: `tours/y-soccer.txt`.
- **Shh! Sleepover: the squad's fight** (`SleepSquad`). Every pillow is held by its end in one paw, out to the side, never
  hugged on the belly. `K` divided a table's gap by 1 at least (right for the prototype's milliseconds): over a 0-1 table a move
  crept, then jumped to each key. It divides by the gap itself now. A move cut short (hit in the middle of its own) goes on from
  where the body is (`Cr.RunX/Y/R`, three numbers eased away), not from its place. Nothing more is drawn or made than before.
- **Air Hockey: the rival's paw.** The arm's extension is on for the match only (`RiveRig.setArmExt`, let go as the screen
  closes). The body is put right in the call after the rig's step (`HockeyPlay.AfterStep`, `ScreenHost.MoveRig`), so the paw is
  on the knob in the very frame shown: 0.0 px off in every rally of `club-hockey-test reach`. No rig step more than before.
  The mallet shown is eased, never further than half a mallet from the real one; the physics are untouched (`check`: bit for bit).

PC (`club-hockey-test alloc`): a match's frame 0.01-0.03 ms, 35-331 bytes (goals' scoreboards in it).
PC (`bedroom-test pillow`, all 121 squishies, the finger down and up at random, parents at the door): exactly one pillow in every
frame, no jump, a frame about 140-220 bytes.
PC (`bedroom-test squad`, two to six of them, 25 s each at 60 a second, two seeds): the biggest step a body takes in a frame
17 px (it was 92), the biggest turn 11 degrees (it was 32), 160-240 bytes a frame (it was 190-240).

**Not measured on the phone, nor run in Unity**: made without either. **To watch on the phone:** the hardest rivals (Tutti,
Ribbit, Peachy), whose bodies follow a mallet that changes its mind quickly; the first frames of Stress Squish's coins card;
and lights out with six squishies (six pairs of hands drawn).

## 13. Forgot password, the Yard's sounds, the old browser games' sound, the chests' back corners (2026-12-28)

- **Forgot password** (`AuthArt.ForgotPanel`): two more panels of the log in card, drawn as its others, once a change. The card's
  height goes from one to the other in the same step as log in / sign up. Nothing runs at rest.
- **The Yard's games** play recordings (`Audio/yard/`, 26 files) through `Snd.Open` / `Snd.Shut`: in memory only while a yard game is.
- **Every sound and song is 22,050 Hz mono** (`tools/sound-gen/old-web.mjs`, the user: Club Penguin's sound). 528 files,
  88.2 MB -> 47.2 MB in the project; an effect kept as PCM takes half the memory or less. Lengths, loops and import settings as before.
- **The chests' back corners**: 16 chests got the three corners at the back their front ones have (`chest-*.js`, parts `k0` ... `k2`):
  up to three more parts a chest, drawn with the chest's other parts. Their Shop pictures, treasure rooms and LEVEL UP cards
  (`tools/unity/card-chests.py`) are pictures of the same size as before.

PC (`shop-test chestsmash`): all 55 chests smashed through to COLLECT. **Not measured on the phone, nor run in Unity**: made
without either. **To watch on the phone:** the first import of the sounds, and a Legendary chest's smash.

## 14. HOUSE DESIGN: the house, the Game Park and the island map in a group's look (2026-12-29)

The user: a group's rainbow character (all its characters, where it has none: Pet Shop) gives the player that group's design
(Snack Shack, Fruit Patch, Pet Shop).
Rules and saves: `Screens/Common/IslandLook`. Drawings: `tools/unity/looks/` (`export.mjs` writes them).

- **3.2 MB for all three**, against ~50 MB for the classic house's JPEGs: gzip SVGs (~10 KB each), drawn on the device. A look
  is always at its best and only its locked rooms change, so there are 7 drawings a weather (the levels a room opens at:
  `Unlocks.Rooms`, read by `looks/look.mjs`; run `export.mjs` again after changing them), not 30.
- **The house** (`MenuView.Looks.cs`) is made as the park's backdrop is, by the same `ParkJob`: read, parsed and planned on a
  worker, drawn a few tiles a frame, kept on the device (`BakedCache`), read back a strip a frame after that. Never in one
  frame: it's made behind the start-up screen, a new level's menu waits for it (`RebuildSoon`), and a design just chosen is made
  while the old house stands (`StepLook`), then changed in place. A menu made again for something else keeps the picture. Made
  at once only when the screen's size or the weather changes with the menu up.
- **The park and the map** go the way the classic ones did; only their markup is another.
- **HOUSE DESIGN** (`LookPickerView`) and the unlock (`UnlockView`): each piece drawn once, two brought in a frame, then only
  moved and faded. The four pictures are decoded off the main thread and let go as the screen closes.
- At rest the menu only compares two strings a frame; one more button is drawn once.
- The intro's night is the classic house's pictures (their lights can't be drawn here); the house wakes up in its design at dawn.

PC (`unlock-test designs`): 0 bytes a frame once up; every weather and level has its drawing. PC (`vector-test`): a look is
1,300-2,500 meshes, compiled in ~14 ms. **Not measured on the phone, nor run in Unity**: made without either. **To watch on the
phone:** the first start with a new design (drawn, not read back), USE, and the first time LEVEL UP opens a room with one on.

## 15. What's locked by level (2027-01-01)

Branch: claude/cool-meitner-uin3pc. **Not measured on the phone yet, and not built in Unity yet** (neither is available in
that session): no before/after numbers here. Checked on the PC only (the type check and the test programs below).

What opens at which level is one table, `Screens/Common/Unlocks.cs`. A new feature with a level gets its row there, its
card in `Resources/LevelPass/levelpass.json`, and a run of `levelup-test check`.

How a locked card is drawn, and why it should cost nothing while it's up:
- **The boards, the dark and the sign are drawn once each** (`Menu/ParkLock.cs`) and then only move with their card. The
  Game Park's boards are one picture shared by every locked card; a sign is one picture a level (`lock:` keys, freed with the
  carousel).
- **A locked card's clip isn't played**, so the row plays fewer videos than before, never more.
- The dark is opaque (`#0c0812`), no `opacity` group: no layer.
- `MenuScreen.PlayerLevel()` is worked out at most once a frame, and `Unlocks.Open` allocates nothing.

**To measure:** `tour.sh tours/locks.txt <name> lv=3` against the same tour without `lv`, then `maps`, `games`, `screens`
(the park's order changed: their taps were moved). `lv=N` plays as at level N whatever the profile says.

Checked on the PC: `levelup-test check` (the table, the level road and the park's order agree), `house-test levels`,
`squishdoku-test shots` (`hub-blitz-locked`), `club-page-test` (`2b-level-locked`), `shop-test render` with `LV=N`.

The launch's 30 creatures (the same day; `functions/squad.js` LATER): fewer cards on the Characters page and fewer
pictures loaded by the games, nothing new per frame. Squish Sort tops its deal up from the other theme when a level holds
more squishies than its own has out (`SortLevel.PoolFor`, once a round; `sort-test launch`). Not measured on the phone.

The Characters page's buttons (the same day; `Menu/CharactersFilter.cs`, `CharactersButtons.cs`): one line over the cards
instead of the chips at the left and the row's labels. Each is one small picture drawn once, lit and not (up to 9 drawn on
opening, 1-2 on a tap); a frame places them, and the lit one's shine is one more small piece for 0.6 s of every 3.4 s.
Not measured on the phone: `perf/tours/` has the page's taps.

## 16. The start without registering, a friend's cards, the birthday's half price (2027-01-01)

Branch: claude/cool-meitner-uin3pc. **Not measured on the phone yet, and not built in Unity yet** (neither is available in
that session): no before/after numbers here. Checked on the PC only (the type check and the test programs below).

What went: the log in, register and "check your email" screens, with their code. The launch does less than before for somebody
new, and the same for a player who's back.

- **The start** (`Screens/Start/StartView.cs`) and **a friend's cards** (`FriendCardView.cs`) are `SlotView`s
  (`Screens/Common/SlotView.cs`, the base Settings' "Delete my game data" was made on): every piece is drawn once, kept by its
  name, and then only moves and fades. `Stale` / `Draw` / `Show`: copy it for a small full-screen page.
- **The friends' row**: nine stills (`Characters/still/`, the Characters page's own) that only move. **One live rig**, the one
  in the middle, asked for once the row has come to stand (`RigSlot.Later`), its still shown till it's up; never two at once.
- The confetti is plain colours (`ScreenPiece.Solid`), 44 and 40 small pieces, no picture. It is the busiest moment here.
- **Google Play Games starts only when it's asked for**: a launch with a player already on the phone never touches it. Somebody
  new waits for it behind the loading screen, 6 s at most. A guest is asked quietly once a launch, on the menu.
- The menu looks for a card to show twice a minute, when it stands alone (`MenuScreen.OfferFriendCard`).
- **"Ask a grown-up!" and the parent's form** (`Screens/Shop/GrownUpView.cs`, before a real-money purchase under 16) are two more
  `SlotView`s, opaque, over the Shop (`WithChests.Over`): the Shop isn't drawn meanwhile. 0 bytes a frame at rest.
- On squarer tablets these pages are drawn a little smaller, so they fit (`SlotView` `minW`).
- The Shop's half prices: the buttons are drawn again once as the sale starts and once as it ends, by their key.

**To measure:** a new player's start (a fresh install: loading screen to the intro's box), the swipe of the friends' row, the
party's confetti; then `perf/tours/` `screens` and `menu` against the last round (nothing should have changed there).
`adb logcat` with `[PlayGames]` says whether Google answered.

Checked on the PC: `screens-test start` (every step tapped through, which screen shows when, the cards, the birthday's rules),
`screens-test render scr-start... / scr-card-...`, `screens-test alloc`, `auth-test emu` and `screens-test emu` (a guest made and
started on the local server, each of the nine friends, what the player can't change, half price), `shop-test render` with `SALE=1`,
`functions/start.test.js`.

## 17. The Chests tab's scene cards and "Who's inside?" (2027-01-02)

Branch: claude/cool-meitner-uin3pc. **Not measured on the phone, and not built in Unity** (neither is available in that session).

Snack Shack, Fruit Patch and Pet Shop: a scene a chest in the gem packs' frame (`Screens/Shop/ShopChestCards.cs`,
`Resources/Shop/deals/card-*`, `tools/shop-cards/bake.cjs`), the same pattern as the Gems tab's packs. The other groups keep
`ShopView.ChestCard`. The icon at a card's top right (and the card's picture) opens the window of who's in that chest.

| at rest, on the PC (`shop-test chestsflow`) | pieces | drawn again | garbage a frame |
|---|---|---|---|
| the page before | 29 | 0 | 27.2 KB |
| the page now | 33 | 0 | 13.5 KB |
| the window up, 3 inside | 42 | 0 | 15.0 KB |
| the window up, 21 inside | 73 | 0 | 21.0 KB |

- **The window** opens by moving and fading its parts, each drawn once (the older chest sheet is composed again every frame as it
  opens). Its cards out of view aren't in the list, and what scrolls is cut by `ScreenPiece.Clip`, nothing drawn again.
- **The characters are their stills** (`Characters/still/`), decoded off the main thread as the window opens (`ScreenHost.DecodeAhead`),
  kept till the Shop closes (`ShopScreen.Gone`): about 0.5 MB each, 30 of them at most today if every chest is looked into.
- **Pictures:** twelve cards of 0.35 Mpx and the icon: 4.2 MB as ASTC 4x4, loaded and let go with the Deals scenes; 4.3 MB more in
  the APK.

**To measure:** the Chests tab in the Shop's tour: the swipe from group to group (eight pictures up at once), the window opened and
closed on each rarity; and the Shop's opening, which now loads thirteen pictures more behind its loading screen.

## 18. The short tutorial, the little guides, Squish Time's ad buttons (2027-01-02)

Branch: claude/cool-meitner-uin3pc. **Not measured on the phone, and not built in Unity** (neither is available in that session).

The first-run tutorial is its start only (hi, Squish Time, the Shop's chest, Characters by a picture); then tasks ("Reach level 2")
and a little guide for each thing as it opens (`Screens/Tutorial/Guides.cs`, `App/TutorialGuides.cs`).

- **While nothing is due** the host looks every 20 frames, its camera off and no pieces; in a game other than Squish Time it
  returns before the profile is read.
- **The task's bar** is three pieces, and up all through level 1 in Squish Time: its count is written again only when it changes,
  and its makers and clip are kept. `screens-test alloc scr-tut-own:squish`: 752 bytes a frame, the preview's own list and
  background included (the pieces' objects, as every screen here).
- **The pictures** (`Resources/Tutorial/characters`, `house-arrow`, `house-tools`, 1160 x 560): one up at a time, the house's two
  decoded ahead, all let go as the tutorial's host stops. Two older ones are gone (the games' collage, the Gems page).
- **Squish Time's buttons** (the TV and x2 / x3 / x4 at the right, the timer under the squishy) are drawn once and moved, as the
  ones they replace. **Cribfluf's locked button** is one piece, made with the menu at level 1 only.
- **Ads** aren't shown before level 2 (`AdHook.Hidden`).

**To measure:** PerfLab `tut=0..9` (0 to 2 the start, 3 squad, 4 house, 5 kitchen, 6 bathroom, 7 bedroom, 8 daily, 9 the new games);
Squish Time at level 1 with the bar up; the house as its guide's pictures come in.
