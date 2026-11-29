# Unity port: work that costs speed and does nothing (audit, 2026-11-29)

Found by reading the code only (`unity/Assets/Scripts`, generated `Gen/` skipped). Nothing here was measured on the
A15: costs are estimates. **✔** = re-checked line by line; the rest were traced by a reviewer through the code path.
Paths are relative to `unity/Assets/Scripts/`. Per `OPTIMIZATION.md`, each fix needs a before / after on the A15.

## Cross-cutting (hit many screens at once)

| # | What | Where | Why it's wasted | Rough cost |
|---|---|---|---|---|
| 1 ✔ | Creatures at opacity 0 keep animating, computing shapes and drawing | `Creatures/CreatureView.cs:176` (`SetOpacity` only sets `forceRenderingOff`; the rig is held only in `OnDisable`); callers: `Games/Shared/GameScreenHost.cs:221` (hidden for up to 300 frames), `StageView.cs:102`, `Ui/Cards/CardPieces.cs:60`, `Menu/CharactersPage.cs:120` | Nobody sees them | ~1–1.5 ms rig step + shape threads + one GPU draw, **per hidden creature, per frame** |
| 2 ✔ | Every `UiPiece` re-uploads its mesh and material block every frame, hidden or not, often twice | `Ui/UiPiece.cs:234` `LateUpdate → Apply`; `ApplyCache` off (`App/PerfLog.cs:244`); `Visible=false` only disables the renderer (`:136`); extra explicit `Apply()` in `ScreenHost.cs:49`, `CardPieces.cs:76`, `Hop/HopGame.cs:208,214`, Squishdoku, `Squish/SquishTime.cs:353` (`GetComponentsInChildren` every frame) | Same values as last frame | ~10–20 µs × pieces × 2 → 1–3 ms main thread on busy screens. **Note:** the cache was turned off because "a piece applied once was never drawn on the A15" — fix that bug (e.g. a once-per-frame guard + skip when `!_mr.enabled`) rather than just turning it on |
| 3 | Full-screen solid colours drawn as SVG (4x MSAA render + ~10 MB texture each) | Card scrims `Ui/Cards/Card.cs:163`, `BroadCard.cs:154`; `Hop/HopLevel.cs:1142,1158`; `DailySheetView.cs:199`; `SpinView.cs:468`; house night overlay `House/RoomModel.cs:208` | `OPTIMIZATION.md` says use `UiPiece.SetColor` | ~10 MB each + ~70 ms GPU when (re)drawn |
| 4 | Each `UiPiece` keeps its own `VectorRenderer` forever (~380 KB of lists, 13 materials, meshes) | `Vector/Gpu/VectorRenderer.cs:18,262` | Most pieces draw once | Memory × hundreds of pieces; `Menu/MenuView.Home.cs:159` makes and disposes one **every frame** while the door animates |
| 5 ✔ | `Debug.Log` in release for every live creature view (with `Shader.Find` and a tree count) | `Creatures/CreatureView.cs:315-321` | Diagnostic only; Android writes a stack trace | A few ms each time a card/stage creature mounts |
| 6 | Release builds still time things | `Creatures/NativeRig.cs:330,354,370` (`Stopwatch.StartNew` per creature per frame), always-on `ShapeHooks`, `UiPiece.cs:190,199` (`name` read for `PerfLog`) | Only `PerfLog` reads it, which isn't on in release | Small, every frame |
| 7 | Caches never freed | `UiPiece.Pictures` static (`:272`), `GameScreenHost.cs:151` static textures (~60–80 MB of forest/world JPGs, readable copies), `Hop/HopGame.cs:239` (24 room PNGs), house `_flats` / `_flatTiles` | Kept after leaving the screen | Tens of MB for the session |

## Screens and menu

| # | What | Where | Cost |
|---|---|---|---|
| 8 ✔ | **Streak: 7 prize tiles fully redrawn every frame** — `Kit.Embed` prefixes ids with a static counter that never resets, so the markup is new each frame | `Screens/Common/Kit.cs:45,64`; `StreakView.cs:331, 440-449` | 7 × (parse + 4x render, one with a blur) per frame: several ms CPU + GPU |
| 9 ✔ | The Shop / Road / Spin keep being built and drawn under the opaque chest opening | `Screens/Chests/ChestOpening.cs:102` | ~25 pieces rebuilt + blended per frame for the whole opening |
| 10 | Vault: the whole map (1575×720, blur layer) redrawn every frame to move a 30 dp coin; `Resources.Load` + `Json.Parse` per frame with no buddy picture | `VaultView.cs:134-154, 202` | One big render a frame |
| 11 | Stats, Shop, Achievements, Level Road, Daily Spin rebuild all their markup every frame (and use the uncached `Staged`) | `StatsView.cs:80-88`, `ShopView.cs:321-344` (+ a Yoga layout per Deals card), `AchievementsView.cs:196-243`, `RoadView.cs:175-250`, `SpinView.cs:430-464` | Same pattern as the old Settings (~15 MB/s of garbage, GCs) |
| 12 ✔ | Park: 9 HUD pictures at alpha 0 still drawn (~22 % of the screen) | `Menu/MenuView.cs:538-543` (`SetAlpha` lacks `forceRenderingOff`, unlike the intro's) | Full-screen-ish blends every park frame |
| 13 | Rebuilding Streak / Achievements on a profile change leaves the old view's loops running and replays the open sound | `StreakScreen.cs:53`, `AchievementsScreen.cs:27-33` | Grows per rebuild |
| 14 | Sign-in / verify screens rebuild every piece every frame (the glint's time is in the change key) | `AuthView.cs:139`, `VerifyView.cs:69` | Whole screen per frame |
| 15 | `OnGUI` always on in release (`new GUIStyle` per call while a toast shows) | `Menu/MenuScreen.cs:719-761`, `App/AppFlow.cs:178` | IMGUI passes every frame |

## MY HOUSE (open issue: 51–57 fps, CPU-bound)

| # | What | Where | Cost |
|---|---|---|---|
| 16 ✔ | **Holding a piece still in Renovate redraws the whole room every frame** — `DragMove` calls `Bump()` even when nothing moved | `House/HouseEdit.cs:166`; `House/View/HouseScreen.cs:332` | Full `Draw`: rebuild, re-split layers, reload pictures, recreate every quad's mesh + material. Tens of ms a frame |
| 17 ✔ | Room camera re-applied every frame though it moves only for 450 ms after a room change | `HouseScreen.cs:337` → `HouseRoomView.cs:372-412` (`View` re-computes `Region()` on every access) | 30–60 mesh uploads a frame |
| 18 | 3 blocking trips to the rig's thread per creature per frame (`Ext`, `Events`, `Fidgets`) + `GetComponent` ×2 | `House/View/HouseSquadView.cs:160, 179-182` | 15 hand-offs a frame with 5 creatures |
| 19 | Squad view rebuilds floor ring, bubbles, particle markup every frame, then `SetSvg` finds it unchanged | `HouseSquadView.cs:152, 195, 204, 251, 261, 277` | 5–15 KB garbage a frame |
| 20 | Movie Room / Dance Club code runs every frame in every room | `HouseMovieView.cs:68-95, 319`, `HouseMovie.cs:63-88`, `HouseClubView.cs:82, 181` | Allocations + item scans per frame |
| 21 ✔ | Full house JSON serialised (stringify → parse → stringify) every 5 s, and needs decay so the "unchanged" check never matches → uploaded to Firebase every 5 s | `HouseScreen.cs:346, 620`; `House/HouseSave.cs:429-436`; `Menu/MenuScreen.cs:304` | Periodic hitch + network |
| 22 | Catalog / map / Renovate rebuild models, sort and lay out text every frame while open | `HouseShop.cs:76`, `HouseMap.cs:70-79`, `HouseMapView.cs:122, 172-232`, `HouseEditView.cs:176, 212, 370` | Per frame while open |
| 23 | Beach moving layer: whole view into a new 4x MSAA + depth target 12×/s, not memoryless | `HouseBeachView.cs:82-114` | Beach only |
| 24 | Movie / club views don't destroy their textures and meshes | `HouseMovieView.cs:667-677`, `HouseClubView.cs:201` | Leak per visit |

## Puzzle games (Squish Hop is an open issue: 43–48 fps)

| # | What | Where | Cost |
|---|---|---|---|
| 25 ✔ | Full-screen backgrounds drawn under opaque full-screen backgrounds — the host's `page` is never hidden; Sort's `bg` sits under its opaque room; Stack draws the same `bg.xml` twice; Squishdoku's wood is added in play | `Games/Shared/GameScreenHost.cs:76-78`, `Sort/SortGame.cs:93-95`, `Stack/StackGame.cs:97-100`, `Squishdoku/SdScreen.cs:363` | ~0.5–1 ms GPU per hidden layer per frame + 10 MB each |
| 26 ✔ | Stack's effects pool assigns slots by running index: when one burst ends, every later particle moves slot and is re-rendered | `Stack/StackGame.cs:1114-1133` | 30–100 small renders in a frame at a win: 20–50 ms hitches |
| 27 | Hidden forest walker keeps ticking (via #1) and is destroyed/remounted when scrolled back | `GameScreenHost.cs:218-223`, `LevelMap.cs:453` | ~1.5 ms + a hitch |
| 28 | Timer bars rebuilt every frame and redrawn for quarter-pixel moves | `Squishdoku/SdLevel.cs:772`, `SdBlitz.cs:606-609`, `SortLevel.cs:1196` | 10–30 renders a second |
| 29 | Level map builds dot markup and measures banners per frame (then ignores them) | `Shared/LevelMap.cs:306, 318, 356` | 0.2–0.4 ms |
| 30 | Hop recomputes cushion tiles (six arrays each, ~70 layers) after they've settled | `Hop/HopLevel.cs:1306-1315, 1357` | ~20 KB garbage a frame |

## Yard games and Squish Time

| # | What | Where | Cost |
|---|---|---|---|
| 31 | During a yard game's intro (opaque overlay until PLAY), the game's layers and live creatures still run and draw; the poster is re-serialised and compared every frame | `Games/Yard/View/YardScreen.cs:187-258` | 1–2 live creatures + full-stage work |
| 32 | Every SVG layer is serialised and string-compared every frame, ~3–4 copies (defs twice) | `YardScreen.cs:194-207, 308`; `YardSprites.cs:102, 121-131, 243` | Slide: ~0.5–1 MB garbage + a few ms a frame |
| 33 | Yard hub page: concatenates every poster creature's SVG (tens of KB each) and re-executes the page into a screen-size texture every frame | `YardPageModel.cs:84, 122, 156, 215`; `CharactersPageView.cs:55, 111-132, 202` | Hundreds of KB a frame on a still page |
| 34 | Layer runs are named by position, so a run starting / stopping redraws every later (unchanged) run | `YardScreen.cs:333`; `YardSprites.cs:102` | Hitch per throw (Hoop, Cornhole, Pong) |
| 35 | Pieces from a finished game stay (hidden, with frame-sized textures, still applied every frame) | `YardScreen.cs:105-166` | ~30–60 MB |
| 36 ✔ | Squish Time with settings open: `Resources.Load<TextAsset>().text` ×7 every frame (no cache) | `Games/Squish/SquishTime.cs:106, 237, 452-462` | ~82 KB garbage a frame |
| 37 | Squish Time's stage target keeps a 24-bit depth buffer it never reads | `Games/Squish/SquishStage.cs:134` | ~18 MB RAM, written back every frame |
| 38 | Results card redrawn ~21 times as the stars pop (phase in its key) | `Yard/View/YardGameArt.cs:492-495` | 21 full card renders in 0.9 s |

## Suggested order

1. **#1 (hidden creatures)** and **#2 (Apply every frame)**: small changes, every screen benefits; #1 directly targets
   the Hop and house CPU issues.
2. **#16, #8, #26**: clear bugs (a redraw / re-render loop with no visible change), one-line-ish fixes.
3. **#25, #3, #12, #9**: stop drawing what's covered or invisible (GPU + memory).
4. **#17–#19, #21** for MY HOUSE; **#31–#34** for the yard games.
5. The per-frame rebuild screens (#11, #14) with `Kit.Staged(list, k, cache)` and kept markup, as `SettingsView` does.
