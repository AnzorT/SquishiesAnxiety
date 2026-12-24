// What the videos of Squishdoku and Squish Stack share (Video.cs in squishdoku-test and stack-test): the cards', the
// buddy's and the map walker's live rigs off Unity, as Creatures/ResultRig.cs CardCreatureView gives them in the app; the
// pictures by file; the finger drawn where it touches.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Shared;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class VideoKit
{
    public static Func<string, string> Res;
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string F6(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
    public static string M(Affine m) => $"matrix({F6(m.A)} {F6(m.B)} {F6(m.C)} {F6(m.D)} {F(m.E)} {F(m.F)})";

    // ---- the live rigs
    sealed class Live { public int Id; public string State; public bool Yawed, Ext; public double Yaw, Gait; public double Seen; }
    static readonly Dictionary<CardCreature, Live> _live = new Dictionary<CardCreature, Live>();
    static readonly Regex Shadow = new Regex("<ellipse[^>]*fill=\"#6a1b9a\"[^>]*?(/>|></ellipse>)", RegexOptions.Compiled);
    static bool _booted;

    public static void Boot(Func<string, string> res)
    {
        Res = res;
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(res("Rig/files.bytes")), System.IO.Compression.CompressionMode.Decompress))
        {
            var bundle = System.Text.Json.Nodes.JsonNode.Parse(gz).AsObject();
            if (!RigHost.Boot(p => bundle.TryGetPropertyValue(p, out var v) && v != null ? v.GetValue<string>() : null)) throw new Exception(string.Join("\n", RigHost.BootErrors));
        }
        RigHost.Unguard();
        TrioItem.LiveFor = keys => true;
        _booted = true;
    }

    /// <summary>The creatures on screen this frame: mounted, their body measured, their state, turn, gait and channels handed
    /// over (CardCreatureView.Sync), then the rigs a frame on.</summary>
    public static void Sync(IEnumerable<CardCreature> on, double now, double dt)
    {
        if (!_booted) return;
        foreach (var c in on)
        {
            bool walk = c.Kind == "walk";
            if (!_live.TryGetValue(c, out var l))
            {
                _live[c] = l = new Live { Id = RigHost.Mount(c.Key) };
                RigHost.Fidgets(l.Id, false);
                if (!walk) RigHost.Play(l.Id, "resWait");
                for (int i = 0; i < 6; i++) RigHost.Frame(16);
            }
            l.Seen = now;
            if (c.Body == null) { c.Body = BodyOf(Shadow.Replace(RigHost.Svg(l.Id), "")); continue; }
            if (c.State != l.State) { l.State = c.State; RigHost.Play(l.Id, c.State); }
            if (c.Again != null && l.State == c.Again && Array.IndexOf(RigHost.Events(l.Id), "idle") >= 0) RigHost.Play(l.Id, c.Again);
            if (walk)
            {
                if (!l.Yawed || c.Yaw != l.Yaw) { l.Yawed = true; l.Yaw = c.Yaw; RigHost.Yaw(l.Id, c.Yaw); }
                if (c.Walk > 0 || l.Gait > 0) { l.Gait = c.Walk; RigHost.Native("walkStep", l.Id, c.Key, c.Walk, dt / 1000, c.WalkSpin); }
            }
            else if (c.Ext.Count > 0 || l.Ext) { l.Ext = c.Ext.Count > 0; RigHost.Ext(l.Id, c.Ext); }
            foreach (var b in c.Bursts) RigHost.Native("emit", l.Id, b.kind, b.at != null ? (V)b.at : V.Null, b.x, b.y, b.n);
            c.Bursts.Clear();
        }
        foreach (var k in _live.Where(k => k.Value.Seen < now - 3000).Select(k => k.Key).ToList()) { RigHost.Unmount(_live[k].Id); _live.Remove(k); }
        if (_live.Count > 0) RigHost.Frame(dt);
    }

    static RigBody BodyOf(string markup)
    {
        int g = markup.LastIndexOf("<g>", StringComparison.Ordinal);
        if (g >= 0 && markup.IndexOf("<g", g + 3, StringComparison.Ordinal) < 0) markup = markup.Substring(0, g) + "</svg>";
        var scene = SvgScene.Compile(SvgMarkup.Parse(markup), 100, 100);
        var b = SquishSquad.Vector.Box.Empty;
        void Walk(LayerNode l) { foreach (var n in l.Children) { if (n is LayerNode k) Walk(k); else if (n is FillNode f && f.Opacity > 0) b.Add(f.Shape.Bounds); } }
        Walk(scene.Root);
        if (b.IsEmpty || b.X1 - b.X0 < 1) return null;
        return new RigBody { Cx = (b.X0 + b.X1) / 2, Gy = b.Y1, Bw = b.X1 - b.X0, Bh = b.Y1 - b.Y0, Top = b.Y0, Left = b.X0 };
    }

    static int _n;
    static string Own(string body) { var p = "v" + (_n++) + "-"; return body.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p); }

    /// <summary>A creature's frame in its 0-100 box, under `m`.</summary>
    public static void Creature(StringBuilder sb, CardCreature c, Affine m, double opacity)
    {
        if (opacity <= 0 || c.Body == null || c.Unit <= 0 || !_live.TryGetValue(c, out var l)) return;
        var svg = Shadow.Replace(RigHost.Svg(l.Id), "");
        int a0 = svg.IndexOf('>') + 1, b0 = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
        var vbm = Regex.Match(svg.Substring(0, a0), "viewBox=\"([^\"]+)\"");
        var inner = Own(svg.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"file://" + Res("Creatures/grain-tile.png") + "\"");
        string id = "vc" + (_n++);
        string body = $"<svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{(vbm.Success ? vbm.Groups[1].Value : "0 0 100 100")}\" overflow=\"visible\">{inner}</svg>";
        sb.Append($"<g transform=\"{M(m)}\"{(opacity < 1 ? $" opacity=\"{F(opacity)}\"" : "")}>");
        double grey = c.Kind == "walk" ? -1 : c.GreyAbove;   // (above this line, a fraction of the box from its top, its colours grey: VectorShow's _GreyV)
        if (grey > -1)
        {
            double y = Math.Min(150, grey * 100);
            sb.Append($"<filter id=\"{id}f\" x=\"-1\" y=\"-1\" width=\"3\" height=\"3\" color-interpolation-filters=\"sRGB\"><feColorMatrix type=\"matrix\" values=\".335 .657 .128 0 0 .335 .657 .128 0 0 .335 .657 .128 0 0 0 0 0 1 0\"/></filter>");
            sb.Append($"<clipPath id=\"{id}a\"><rect x=\"-100\" y=\"-100\" width=\"300\" height=\"{F(y + 100)}\"/></clipPath><g clip-path=\"url(#{id}a)\"><g filter=\"url(#{id}f)\">{body}</g></g>");
            if (grey < 1.4) sb.Append($"<clipPath id=\"{id}b\"><rect x=\"-100\" y=\"{F(y)}\" width=\"300\" height=\"{F(250 - y)}\"/></clipPath><g clip-path=\"url(#{id}b)\">{body}</g>");
        }
        else sb.Append(body);
        sb.Append("</g>");
    }

    // ---- pictures by file (a .bytes one copied under its own extension)
    static readonly Dictionary<string, string> _pics = new Dictionary<string, string>();
    public static readonly HashSet<string> Missing = new HashSet<string>();
    public static string Pic(string href)
    {
        if (_pics.TryGetValue(href, out var u)) return u;
        string at = href.StartsWith("still:") ? "Characters/still/" + href.Substring(6) : href;
        foreach (var ext in new[] { "", ".png", ".jpg", ".png.bytes", ".jpg.bytes", ".bytes" })
        {
            var f = Res(at + ext);
            if (!File.Exists(f)) continue;
            if (f.EndsWith(".bytes"))
            {
                var h = new byte[2]; using (var s = File.OpenRead(f)) s.Read(h, 0, 2);
                var to = Path.Combine(Path.GetTempPath(), "sqvideo-" + at.Replace('/', '_') + (h[0] == 0xff ? ".jpg" : ".png"));
                if (!File.Exists(to)) File.Copy(f, to);
                f = to;
            }
            else if (ext == "" && !Regex.IsMatch(f, "\\.(png|jpg)$")) continue;
            return _pics[href] = "file://" + f;
        }
        Missing.Add(href);
        return _pics[href] = null;
    }

    /// <summary>A piece: its markup (its box and margin the clip) or its picture, under `m`.</summary>
    public static void Piece(StringBuilder sb, string markup, string picture, string solid, float w, float h, float margin, Affine m, double opacity, float[] clip, bool contain = false)
    {
        if (opacity <= 0) return;
        string end = "</g>";
        if (clip != null) { string cid = "vk" + (_n++); sb.Append($"<clipPath id=\"{cid}\"><rect x=\"{F(clip[0])}\" y=\"{F(clip[1])}\" width=\"{F(clip[2])}\" height=\"{F(clip[3])}\" rx=\"{F(clip.Length > 4 ? clip[4] : 0)}\"/></clipPath><g clip-path=\"url(#{cid})\">"); end += "</g>"; }
        sb.Append($"<g transform=\"{M(m)}\"{(opacity < 1 ? $" opacity=\"{F(opacity)}\"" : "")}>");
        if (picture != null) { if (Pic(picture) is string f) sb.Append($"<image href=\"{f}\" width=\"{F(w)}\" height=\"{F(h)}\" preserveAspectRatio=\"{(contain ? "xMidYMid meet" : "none")}\"/>"); }
        else if (solid != null && markup == null) sb.Append($"<rect width=\"{F(w)}\" height=\"{F(h)}\" fill=\"{solid}\"/>");
        else if (markup != null)
        {
            int a = markup.IndexOf('>') + 1, b = markup.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (b > a)
            {
                var body = Regex.Replace(Own(markup.Substring(a, b - a)), "href=\"(?!#|file:|data:|http)([^\"]+)\"", x => Pic(x.Groups[1].Value) is string f ? $"href=\"{f}\"" : x.Value);
                string cid = "vr" + (_n++);
                sb.Append($"<clipPath id=\"{cid}\"><rect x=\"{F(-margin)}\" y=\"{F(-margin)}\" width=\"{F(w + 2 * margin)}\" height=\"{F(h + 2 * margin)}\"/></clipPath><g clip-path=\"url(#{cid})\">{body}</g>");
            }
        }
        sb.Append(end);
    }
    public static StringBuilder Begin(float w = 832, float h = 384) { _n = 0; return new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\">"); }

    // ---- the finger (not the app's): a circle where it is, growing out as it lifts
    static double _fx, _fy, _up = double.NegativeInfinity, _down = double.NegativeInfinity; static bool _on;
    public static void FingerDown(double x, double y, double now) { _fx = x; _fy = y; _on = true; _down = now; }
    public static void FingerMove(double x, double y) { _fx = x; _fy = y; }
    public static void FingerUp(double now) { _on = false; _up = now; }
    public static string Finger(double now)
    {
        // (a tap is over within a frame of the video: shown at least 90 ms)
        double t = Math.Max(0, now - Math.Max(_up, _down + 90));
        if (!_on && t > 200) return "";
        double o = _on ? 1 : 1 - t / 200, r = _on ? 16 : 16 + 10 * (1 - o);
        return $"<circle cx=\"{F(_fx)}\" cy=\"{F(_fy)}\" r=\"{F(r)}\" fill=\"#fff\" fill-opacity=\"{F(0.55 * o)}\" stroke=\"#3a2a4a\" stroke-opacity=\"{F(0.55 * o)}\" stroke-width=\"2\"/>";
    }
}
