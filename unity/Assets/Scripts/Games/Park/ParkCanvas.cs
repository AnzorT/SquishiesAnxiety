// What a park game draws each frame, as screen pieces (Ui/Screens/Pieces): every squishy a picture shown as it is
// (Resources/Squishdoku/bodies: nothing drawn, only moved), every prop an SVG drawn once (its markup kept by a key that
// says all it shows) and then only moved, turned, scaled or faded (OPTIMIZATION.md: "something that only moves is drawn
// once"). A game places things in its own world units: the prototypes' 1280 x 720 stage (prototypes/park-ideas), with
// 140 more on each side, which is the yard games' frame (780 x 360 stage units) at half size. Plain C#.
using System;
using System.Collections.Generic;
using System.Globalization;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Park
{
    public sealed class ParkCanvas
    {
        /// <summary>The world's size: x -140 .. 1420, y 0 .. 720 are inside the frame.</summary>
        public const double W = 1280, H = 720, X0 = -140, X1 = 1420;

        List<ScreenPiece> _out;
        Affine _w2d;
        double _s;          // dp a world unit
        float[] _clip;
        readonly Dictionary<string, ScreenPiece> _pieces = new Dictionary<string, ScreenPiece>();
        readonly Dictionary<(string, double, double), string> _svgs = new Dictionary<(string, double, double), string>();
        static readonly Dictionary<(string, int), string> _ni = new Dictionary<(string, int), string>();
        static readonly Dictionary<(string, string), string> _ns = new Dictionary<(string, string), string>();

        /// <summary>Dp a world unit (to size pieces and their pixels).</summary>
        public double Scale => _s;

        public void Begin(List<ScreenPiece> output, Affine worldToDp, double dpPerUnit, float[] clip)
        {
            _out = output; _w2d = worldToDp; _s = dpPerUnit; _clip = clip;
        }

        ScreenPiece Piece(string id)
        {
            if (!_pieces.TryGetValue(id, out var p)) _pieces[id] = p = new ScreenPiece { Id = id };
            return p;
        }

        /// <summary>A picture (a Resources texture: "Squishdoku/bodies/mochi-idle") w x h units, placed by `m` (its box's units
        /// to the world).</summary>
        public void Img(string id, string href, double w, double h, Affine m, double opacity = 1)
        {
            if (opacity <= 0.003 || href == null) return;
            var p = Piece(id);
            p.Svg = null; p.Picture = href; p.Keep = false;
            p.W = (float)(w * _s); p.H = (float)(h * _s); p.Margin = 0;
            p.Transform = _w2d * m * Affine.ScaleBy(1 / _s, 1 / _s);
            p.Opacity = (float)Math.Min(1, opacity); p.Clip = _clip;
            _out.Add(p);
        }

        /// <summary>An SVG w x h units drawn from `inner` (markup in those units) the first time `key` is seen at that size,
        /// placed by `m`. `margin` units are drawn round the box (strokes, glows that reach out).</summary>
        public void Svg(string id, string key, double w, double h, Func<string> inner, Affine m, double opacity = 1, double margin = 8)
        {
            if (opacity <= 0.003) return;
            var ck = (key, w, h);
            Place(id, _svgs.TryGetValue(ck, out var svg) ? svg : Store(ck, inner()), w, h, m, opacity, margin);
        }
        /// <summary>The same with markup that never changes: no delegate at all.</summary>
        public void Svg(string id, string key, double w, double h, string inner, Affine m, double opacity = 1, double margin = 8)
        {
            if (opacity <= 0.003) return;
            var ck = (key, w, h);
            Place(id, _svgs.TryGetValue(ck, out var svg) ? svg : Store(ck, inner), w, h, m, opacity, margin);
        }
        /// <summary>The same with what it shows passed in `st`, so `inner` can be a static lambda that captures nothing
        /// (a lambda that captures a local makes an object every frame, even when it's not called: OPTIMIZATION.md).</summary>
        public void Svg<T>(string id, string key, double w, double h, T st, Func<T, string> inner, Affine m, double opacity = 1, double margin = 8)
        {
            if (opacity <= 0.003) return;
            var ck = (key, w, h);
            Place(id, _svgs.TryGetValue(ck, out var svg) ? svg : Store(ck, inner(st)), w, h, m, opacity, margin);
        }

        /// <summary>(tools/unity/park-games) told each new drawing's key, to find markup made too often.</summary>
        public static Action<string> DebugStore;
        /// <summary>(tools/unity/park-games poster: the Game Park card's picture, 2026-12-19, the user: "no HUDs") The
        /// game's world alone: its meters, plaques, number badges, bubbles and hints not drawn. Never set in the app.</summary>
        public static bool Poster;
        string Store((string, double, double) ck, string inner)
        {
            double w = ck.Item2, h = ck.Item3; DebugStore?.Invoke(ck.Item1);
            var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w * _s)}\" height=\"{F(h * _s)}\" viewBox=\"0 0 {F(w)} {F(h)}\" overflow=\"visible\">{inner}</svg>";
            if (_svgs.Count >= 1500) _svgs.Clear();   // (~3 MB of markup at most)
            _svgs[ck] = svg;
            return svg;
        }

        void Place(string id, string svg, double w, double h, Affine m, double opacity, double margin)
        {
            var p = Piece(id);
            p.Picture = null; p.Svg = svg; p.Keep = false;
            p.W = (float)(w * _s); p.H = (float)(h * _s); p.Margin = (float)(margin * _s);
            p.Transform = _w2d * m * Affine.ScaleBy(1 / _s, 1 / _s);
            p.Opacity = (float)Math.Min(1, opacity); p.Clip = _clip;
            _out.Add(p);
        }

        /// <summary>A live creature (the Crib's rig: RigSlot, mounted once by the host, its move and ext channels sent only
        /// when they change), its 0-100 box `box` units at its biggest (its texture's size), placed by `m` (the box's units
        /// to the world; its feet are at (50, 93)).</summary>
        public void Rig(string id, RigSlot rig, double box, Affine m, double opacity = 1)
        {
            if (rig == null) return;
            var p = Piece(id);
            p.Picture = null; p.Svg = null; p.Keep = false; p.Slot = true; p.Rig = rig;
            p.W = p.H = (float)(box * _s); p.Margin = 0;
            p.Transform = _w2d * m;
            p.Opacity = (float)Math.Min(1, Math.Max(0, opacity)); p.Clip = _clip;
            _out.Add(p);
        }
        /// <summary>A creature standing on (x, y), its box `box` units, squashed sx / sy, turned `rot` degrees about its feet,
        /// lifted by `lift`, slid `dx` (Feet for a rig's box).</summary>
        public static Affine RigFeet(double x, double y, double box, double sx = 1, double sy = 1, double rot = 0, double lift = 0, double dx = 0) =>
            Affine.Translate(x + dx, y - lift) * (rot != 0 ? Affine.Rotate(rot) : Affine.Identity) * Affine.ScaleBy(sx * box / 100, sy * box / 100) * Affine.Translate(-50, -93);

        /// <summary>A UiSvg drawing (text, boxes) w x h units, kept by `key`.</summary>
        public void Ui(string id, string key, double w, double h, Func<UiSvg, UiSvg> draw, Affine m, double opacity = 1, double margin = 8)
        {
            if (opacity <= 0.003) return;
            var ck = (key, w, h);
            Place(id, _svgs.TryGetValue(ck, out var svg) ? svg : Store(ck, Inner(draw(new UiSvg((float)w, (float)h)).Markup)), w, h, m, opacity, margin);
        }
        /// <summary>The same with what it shows in `st` (a static lambda: nothing made a frame).</summary>
        public void Ui<T>(string id, string key, double w, double h, T st, Func<UiSvg, T, UiSvg> draw, Affine m, double opacity = 1, double margin = 8)
        {
            if (opacity <= 0.003) return;
            var ck = (key, w, h);
            Place(id, _svgs.TryGetValue(ck, out var svg) ? svg : Store(ck, Inner(draw(new UiSvg((float)w, (float)h), st).Markup)), w, h, m, opacity, margin);
        }

        /// <summary>A piece id made once ("z" + 3): no string built a frame (OPTIMIZATION.md).</summary>
        public static string N(string a, int n) { if (!_ni.TryGetValue((a, n), out var s)) _ni[(a, n)] = s = a + n.ToString(CultureInfo.InvariantCulture); return s; }
        public static string N(string a, string b) { if (!_ns.TryGetValue((a, b), out var s)) _ns[(a, b)] = s = a + b; return s; }

        /// <summary>A drawing's key from its name and what it shows, made once per new value (no string built a frame).</summary>
        public static string K<A>(string n, A a) { var d = Keys<A, byte, byte, byte, byte>.Map; var k = (n, a, (byte)0, (byte)0, (byte)0, (byte)0); if (!d.TryGetValue(k, out var s)) d[k] = s = n + "|" + a; return s; }
        public static string K<A, B>(string n, A a, B b) { var d = Keys<A, B, byte, byte, byte>.Map; var k = (n, a, b, (byte)0, (byte)0, (byte)0); if (!d.TryGetValue(k, out var s)) d[k] = s = n + "|" + a + "|" + b; return s; }
        public static string K<A, B, C>(string n, A a, B b, C c) { var d = Keys<A, B, C, byte, byte>.Map; var k = (n, a, b, c, (byte)0, (byte)0); if (!d.TryGetValue(k, out var s)) d[k] = s = n + "|" + a + "|" + b + "|" + c; return s; }
        public static string K<A, B, C, D, E>(string n, A a, B b, C c, D e, E f) { var d = Keys<A, B, C, D, E>.Map; var k = (n, a, b, c, e, f); if (!d.TryGetValue(k, out var s)) d[k] = s = n + "|" + a + "|" + b + "|" + c + "|" + e + "|" + f; return s; }
        static class Keys<A, B, C, D, E> { public static readonly Dictionary<(string, A, B, C, D, E), string> Map = new Dictionary<(string, A, B, C, D, E), string>(); }

        public static string Inner(string svg) { int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal); return svg.Substring(a, b - a); }

        // ---- placing
        /// <summary>A box w x h standing on (x, y) (its bottom middle), squashed sx / sy, turned `rot` degrees about its
        /// feet, lifted by `lift`, slid `dx`.</summary>
        public static Affine Feet(double x, double y, double w, double h, double sx = 1, double sy = 1, double rot = 0, double lift = 0, double dx = 0) =>
            Affine.Translate(x + dx, y - lift) * (rot != 0 ? Affine.Rotate(rot) : Affine.Identity) * Affine.ScaleBy(sx, sy) * Affine.Translate(-w / 2, -h);
        /// <summary>A box w x h with its middle at (x, y), scaled k, turned `rot` degrees.</summary>
        public static Affine Mid(double x, double y, double w, double h, double k = 1, double rot = 0) =>
            Affine.Translate(x, y) * (rot != 0 ? Affine.Rotate(rot) : Affine.Identity) * Affine.ScaleBy(k, k) * Affine.Translate(-w / 2, -h / 2);
        public static Affine At(double x, double y) => Affine.Translate(x, y);

        public static string F(double v) => UiSvg.F(v);
        public static string I(int v) => v.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>The squishies the games use: the ones with a body in three moods (Resources/Squishdoku/bodies: idle,
    /// happy, sad, and a red cut-out) and a face (Squishdoku/heads).</summary>
    public static class ParkRoster
    {
        static readonly string[] All = ("acorn aurora avo bao batty berri biscuit boba boo breeze bubbly bunbun cakey chefbun chip choco countsquishula crois cuppy drako duchess dunkie dusty ember fawn finn floof frybo gourdy gumdrop hana hexie hocus hoot jelli jinni kernel kiko kiwi lemmy leo lumi maca mallow mamapaws marina melo mittens mochi moss mumbles nibbles nimbo octo panko peachy pearl pina pip pitaya pixie plip poppy prickle puddi puff quill scoop sealy shelly sprout sugarplum teddy tutti twinkle twisty unibun waffles zappi").Split(' ');

        /// <summary>Whether the games may show the creature with this key (config/roster: Screens/RosterConfig sets it in
        /// Unity; null, in tools/unity's tests: every one).</summary>
        public static Func<string, bool> InGames;
        /// <summary>The ones of `keys` that are out; too few for a game (2027-01-01: only 30 creatures are out): the others
        /// of `All` that are out too, and every one of `keys` only should even that leave too few.</summary>
        public static string[] Out(string[] keys)
        {
            if (InGames == null) return keys;
            var o = Array.FindAll(keys, k => InGames(k));
            if (o.Length >= 12) return o;
            var more = new List<string>(o);
            foreach (var k in All) if (InGames(k) && Array.IndexOf(o, k) < 0) more.Add(k);
            return more.Count >= 12 ? more.ToArray() : keys;
        }
        /// <summary>The squishies the games may use: only those that are out.</summary>
        public static string[] Keys => Out(All);
        static readonly Dictionary<string, string> Names = new Dictionary<string, string> { ["countsquishula"] = "Count Squishula", ["mamapaws"] = "Mama Paws", ["chefbun"] = "Chef Bun", ["sugarplum"] = "Sugar Plum" };
        public static string Name(string k)
        {
            if (!Names.TryGetValue(k, out var n)) Names[k] = n = char.ToUpperInvariant(k[0]) + k.Substring(1);   // made once
            return n;
        }

        /// <summary>Each body's height / width (Squishdoku/bodies.json, set by the host).</summary>
        public static IDictionary<string, float> Ar = new Dictionary<string, float>();
        public static double HW(string k) => Ar.TryGetValue(k, out var a) && a > 0 ? a : 1;

        /// <summary>A body picture: mood idle | happy | sad.</summary>
        public static string Body(string k, string mood = "idle") => ParkCanvas.N(ParkCanvas.N("Squishdoku/bodies/", k), ParkCanvas.N("-", mood));
        /// <summary>A face (one mood: the Squishdoku cell's).</summary>
        public static string Head(string k) => ParkCanvas.N("Squishdoku/heads/", k);
        /// <summary>The Crib's gaits (Resources/House/walk.json, set by the host; null: they glide without one).</summary>
        public static SquishSquad.House.HouseWalk Walk;
        /// <summary>A body's dark cut-out (Who's Squished?: only its shadow).</summary>
        public static string Shadow(string k) => ParkCanvas.N("Park/games/shadow/", k);
        /// <summary>Its body with the eyes closed, asleep (Seesaw Snooze; made by tools/unity/park-games/make-art.py).</summary>
        public static string Sleepy(string k) => ParkCanvas.N("Park/games/sleepy/", k);
        /// <summary>A room layer (Squishdoku/rooms: living, kitchen, bath, bed, dance; base, over-day, over-night...).</summary>
        public static string Room(string name) => ParkCanvas.N("Squishdoku/rooms/", name);
        /// <summary>The rooms' pictures' size (px): the world's height is theirs.</summary>
        public const double RoomW = 1704, RoomH = 786;

        /// <summary>Parses bodies.json's { "key": ar, ... }.</summary>
        public static Dictionary<string, float> ParseAr(string json)
        {
            var d = new Dictionary<string, float>();
            if (string.IsNullOrEmpty(json)) return d;
            foreach (var part in json.Split(','))
            {
                int q0 = part.IndexOf('"'), q1 = q0 >= 0 ? part.IndexOf('"', q0 + 1) : -1, c = part.IndexOf(':');
                if (q0 < 0 || q1 < 0 || c < 0) continue;
                var v = part.Substring(c + 1).Trim().TrimEnd('}').Trim();
                if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f)) d[part.Substring(q0 + 1, q1 - q0 - 1)] = f;
            }
            return d;
        }
    }

    /// <summary>Little drawings the games share (24 x 24 units each, the prototypes' kit icons).</summary>
    public static class ParkIcons
    {
        public const string Heart = "<path d=\"M12 21s-8.5-5.3-8.5-11.2A4.8 4.8 0 0 1 12 6.6a4.8 4.8 0 0 1 8.5 3.2C20.5 15.7 12 21 12 21z\" fill=\"#ff5c8a\" stroke=\"#fff\" stroke-width=\"2\"/><ellipse cx=\"8.2\" cy=\"9.6\" rx=\"1.8\" ry=\"1.2\" fill=\"#fff\" opacity=\".7\"/>";
        public const string HeartLost = "<path d=\"M12 21s-8.5-5.3-8.5-11.2A4.8 4.8 0 0 1 12 6.6a4.8 4.8 0 0 1 8.5 3.2C20.5 15.7 12 21 12 21z\" fill=\"#d9c7e8\" stroke=\"#fff\" stroke-width=\"2\"/>";
        public const string Star = "<path d=\"m12 2 3 6.3 6.9.9-5 4.8 1.2 6.9L12 17.6 5.9 20.9l1.2-6.9-5-4.8 6.9-.9z\" fill=\"#ffd23a\" stroke=\"#fff\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>";
        public const string Spark = "<path d=\"M12 1c1 7 4 10 11 11-7 1-10 4-11 11-1-7-4-10-11-11 7-1 10-4 11-11z\" fill=\"#fff6a8\"/>";
        public static string Dot(string color) => $"<circle cx=\"12\" cy=\"12\" r=\"11\" fill=\"{color}\"/>";
        public static string Of(string kind, string color) => kind == "heart" ? Heart : kind == "star" ? Star : kind == "spark" ? Spark : Dot(color ?? "#ff5cc6");
    }
}
