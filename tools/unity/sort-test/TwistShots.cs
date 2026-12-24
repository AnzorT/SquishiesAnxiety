// dotnet run -c Release --project tools/unity/sort-test -- twistshots [dir] [--full]
// The pictures on Squish Sort's NEW AT LEVEL n cards (Ui/Cards/TwistShotCard): each twist's first level (Levels.FirstWith)
// played to the moment it shows, a SHOT_AR crop around it written at 832 x 520 to Resources/Sort/twists/<twist>.png.
//   food      the fridge after the tumble (Phase "place", +3.2 s: PUT THEM BACK! gone), arrows from where each food was
//             in the peek to where it is now (Board.FoodBefore / FoodAfter)
//   mixed     the same moment: the mixed-up ones wearing their ?
//   decoys    then an impostor dragged from the tray into an empty spot: IMPOSTOR!
//   swaps     the peek, just before the first SwapNow, arrows between the pair (Board.Swaps[0])
// --full writes the whole 832 x 384 frame instead (to choose the crops).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SquishSquad.Anim;
using SquishSquad.Games.Sort;
using SquishSquad.Ui.Cards;

static class TwistShots
{
    // the crop of each, in the 832 x 384 frame: x, y and width (the height is width * SHOT_AR)
    static readonly Dictionary<string, (float x, float y, float w)> CROPS = new Dictionary<string, (float, float, float)>
    {
        ["food"] = (236, 10, 592),     // the fridge and the tray (not the level's name or HINT)
        ["decoys"] = (236, 10, 592),
        ["mixed"] = (236, 10, 592),
        ["swaps"] = (236, 10, 592),
    };

    const string SWAP = "#7b3fc4", FOOD = "#1f7a5a";   // SortRules.TWISTS' colours

    public static int Run(string dir, bool full)
    {
        dir ??= Program.Res("Sort/twists");
        Directory.CreateDirectory(dir);
        string bg = File.ReadAllText(Program.Res("Sort/bg.xml"));
        SortLevel.IdIsOut = InGame.Id;   // (only the groups in the game)
        foreach (var twist in new[] { "food", "decoys", "swaps", "mixed" })
        {
            int lv = Levels.FirstWith(twist);
            string overlay = null;
            var (level, tk, at) = Play(lv, twist);
            if (twist == "swaps")
            {
                // the pair at rest a moment before they trade, with the arrows between them
                Go(level, tk, at - 40);
                var g = level.Geo;
                var pair = level.Board.Swaps[0];
                var (p, q) = (C(g, pair[0] ?? 0), C(g, pair[1] ?? 0));
                overlay = Arrow(p, q, -1, SWAP) + Arrow(q, p, -1, SWAP);   // (each bowed to its own left: one over, one under)
            }
            else if (twist == "decoys")
            {
                // an impostor dropped into an empty spot: found out (IMPOSTOR!, its guilty jump)
                Go(level, tk, at);
                var g = level.Geo; var play = level.Play; var board = level.Board;
                int imp = Enumerable.Range(0, board.Pieces.Count).First(i => board.Pieces[i].Home == null && play.At[i].IsTray);
                int spot = Enumerable.Range(0, g.Shelf).First(i => !play.At.Values.Any(p => p.IsSlot && p.I == i) && !board.FoodAfter.ContainsKey(i));
                var tc = SortGeometry.TrayCenter(level.TrayGeo, play.At[imp].I);
                var sc = SortGeometry.SlotCenter(g, spot);
                float ax = SortLevel.AreaX;
                level.Down(ax + tc.x, tc.y); level.Update();
                for (int i = 1; i <= 12; i++) { level.Move(ax + tc.x + (sc.x - tc.x) * i / 12f, tc.y + (sc.y + g.S * 0.42f - tc.y) * i / 12f); Go(level, tk, tk.Now + 16); }
                level.Up(ax + sc.x, sc.y + g.S * 0.42f); level.Update();
                Go(level, tk, tk.Now + 300);
            }
            else if (twist == "food")
            {
                // where each food was in the peek to where the shake left it (Board.FoodBefore / FoodAfter, by kind)
                Go(level, tk, at);
                var g = level.Geo; var board = level.Board;
                var after = board.FoodAfter.ToList();
                var sb = new System.Text.StringBuilder();
                foreach (var b in board.FoodBefore)
                {
                    int j = after.FindIndex(f => f.Value == b.Value);
                    if (j < 0) continue;
                    int to = after[j].Key; after.RemoveAt(j);
                    if (to != b.Key) sb.Append(Arrow(C(g, b.Key), C(g, to), 1, FOOD));
                }
                overlay = sb.ToString();
            }
            else Go(level, tk, at);
            Console.WriteLine($"{twist}: level {lv}, phase {level.Phase} at {tk.Now} ms");
            string png = Path.Combine(dir, twist + ".png");
            if (full) { Png.Write(png, 1664, 768, Render.Draw(bg, level.Layers, new SquishSquad.Ui.Blitz.ICardView[0], 1664, 768, overlay: overlay)); continue; }
            var (cx, cy, cw) = CROPS[twist];
            const int OW = 832, OH = 520;
            float k = OW / cw;
            int fw = (int)Math.Round(832 * k), fh = (int)Math.Round(384 * k);
            byte[] all = Render.Draw(bg, level.Layers, new SquishSquad.Ui.Blitz.ICardView[0], fw, fh, overlay: overlay);
            var o = new byte[OW * OH * 4];
            int ox = (int)Math.Round(cx * k), oy = (int)Math.Round(cy * k);
            for (int y = 0; y < OH; y++)
                Buffer.BlockCopy(all, ((oy + y) * fw + ox) * 4, o, y * OW * 4, OW * 4);
            Png.Write(png, OW, OH, o);
        }
        return 0;
    }

    /// <summary>Level `lv` from the start, seeded (the same board each time), up to its twist's moment: the time of the first
    /// swap for "swaps", else 3.2 s into Phase "place" (PUT THEM BACK!'s banner gone).</summary>
    static (SortLevel, Ticker, double) Play(int lv, string twist)
    {
        var profile = new Dictionary<string, object>
        {
            ["coins"] = 100.0, ["gems"] = 600.0,
            ["sort"] = new Dictionary<string, object> { ["seen"] = true, ["fridge"] = new Dictionary<string, object> { ["lv"] = (double)lv } },
        };
        var tk = new Ticker(0);
        Ticker.Default = tk;
        var level = new SortLevel("fridge", lv, 832, 384, Program.Data(), profile);
        level.ShowTwists = false; level.ShowBlitzRules = false; level.Rescue = false;
        level.Random = new Random(lv * 7919).NextDouble;
        level.Start();
        level.Update();
        while (tk.Now < 90000)
        {
            tk.Tick(tk.Now + 16); level.Update();
            if (twist == "swaps" && level.Phase == "peek")
                return (level, tk, tk.Now + level.Spec.PeekMs - 450 - level.Board.Swaps.Count * 820);
            if (twist != "swaps" && level.Phase == "place") return (level, tk, tk.Now + 3200);
        }
        throw new Exception(twist + ": never got there");
    }

    static void Go(SortLevel level, Ticker tk, double to)
    {
        while (tk.Now + 16 <= to) { tk.Tick(tk.Now + 16); level.Update(); }
    }

    static (float x, float y) C(ContainerGeo g, int slot) { var c = SortGeometry.SlotCenter(g, slot); return (SortLevel.AreaX + c.x, c.y); }

    /// <summary>A curved arrow from one spot to another in `color`, white-edged, bowed out to `side` of the line between
    /// them and starting and ending just off the two (so it doesn't cover what's there).</summary>
    static string Arrow((float x, float y) from, (float x, float y) to, float side, string color)
    {
        float dx = to.x - from.x, dy = to.y - from.y, len = (float)Math.Sqrt(dx * dx + dy * dy);
        float nx = -dy / len, ny = dx / len;
        const float R = 24;
        float bend = Math.Min(30, len * 0.3f);
        float ax = from.x + nx * R * side, ay = from.y + ny * R * side;
        float bx = to.x + nx * R * side, by = to.y + ny * R * side;
        float mx = (ax + bx) / 2 + nx * bend * side, my = (ay + by) / 2 + ny * bend * side;
        float tx = bx - mx, ty = by - my, tl = (float)Math.Sqrt(tx * tx + ty * ty); tx /= tl; ty /= tl;
        const float h = 13, w = 10;
        string head = $"M{F(bx + tx * 4)} {F(by + ty * 4)} L{F(bx - tx * h - ty * w)} {F(by - ty * h + tx * w)} L{F(bx - tx * h + ty * w)} {F(by - ty * h - tx * w)} Z";
        string path = $"M{F(ax)} {F(ay)} Q{F(mx)} {F(my)} {F(bx - tx * 8)} {F(by - ty * 8)}";
        return $"<path d=\"{path}\" fill=\"none\" stroke=\"#fff\" stroke-width=\"10\" stroke-linecap=\"round\"/>"
             + $"<path d=\"{head}\" fill=\"#fff\" stroke=\"#fff\" stroke-width=\"5\" stroke-linejoin=\"round\"/>"
             + $"<path d=\"{path}\" fill=\"none\" stroke=\"{color}\" stroke-width=\"5\" stroke-linecap=\"round\"/>"
             + $"<path d=\"{head}\" fill=\"{color}\"/>";
    }

    static string F(float v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
}
