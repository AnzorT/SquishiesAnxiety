// serve: the LEVEL UP screen live in Chrome, run by the Unity code itself (the user's ask, 2026-12-08: check it on the
// web, not in a Unity window). This process keeps one LevelUpFlow (the screen and what its COLLECT does: the coins and
// gems flying into their counters, the chests' vault and smash; the claim a test's, LevelUnlocks.TestClaim, paid
// nowhere: the wallet here is made up) on its own clock; the page (web.html, read at every
// load: edit it without a rebuild) asks for the frame at each moment and gets it as one SVG, which Chrome draws, and
// sends its taps and drags back. The pieces' clips are kept (Pieces.Compose leaves them out), the pictures are served
// from unity/Assets/Resources.
//
//   dotnet run -c Release --project tools/unity/levelup-test -p:TargetFramework=net10.0 -- serve [port]   (8090)
//   then http://localhost:8090/  (?from=3&to=12 to start there, &at=ms: that moment only, still, for a screenshot)
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Anim;
using SquishSquad.Menu;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;

static partial class Program
{
    static Ticker _t;
    static LevelUpFlow _v;
    static double _coins = 2450, _gems = 85;   // (the made-up wallet: what COLLECT pays is added)
    static float _w = SW, _h = SH;
    static string _done = "";
    static LevelPassLayout _layout;

    static int Serve(int port)
    {
        _layout = System.Text.Json.JsonSerializer.Deserialize<LevelPassLayout>(File.ReadAllText(Res("LevelPass/levelpass.json")), new System.Text.Json.JsonSerializerOptions { IncludeFields = true });
        Start(7, 8);
        var l = new HttpListener();
        l.Prefixes.Add($"http://localhost:{port}/");
        l.Start();
        Console.WriteLine($"LEVEL UP on http://localhost:{port}/  (Ctrl+C to stop)");
        while (true)
        {
            var c = l.GetContext();
            try { Answer(c); }
            catch (Exception e) { Console.WriteLine(e); Send(c, 500, "text/plain", Encoding.UTF8.GetBytes(e.ToString())); }
        }
    }

    static void Start(int from, int to)
    {
        from = Math.Clamp(from, 1, 49); to = Math.Clamp(to, from + 1, 50);
        _t = new Ticker(0);
        Ticker.Default = _t;
        string day = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var cards = LevelUnlocks.Cards(_layout, from, to, day, out bool prize);
        var (coins, gems, _) = LevelUnlocks.Prizes(_layout, from, to, day);
        var view = new LevelUpView(from, to, cards, prize, _w, _h, _t) { Coins = _coins, Gems = _gems, ExpectCoins = coins, ExpectGems = gems };
        var t = _t;
        _v = new LevelUpFlow(view, _w, _h, _t, null)
        {
            Wallet = () => (_coins, _gems),
            // (as the server's answer would: a moment later)
            Claim = () =>
            {
                var tcs = new System.Threading.Tasks.TaskCompletionSource<LevelUpClaim>();
                var c = LevelUnlocks.TestClaim(_layout, from, to, day);
                t.SetTimeout(() => { _coins += c.Coins; _gems += c.Gems; tcs.SetResult(c); }, 600);
                return tcs.Task;
            },
        };
        _done = "";
        _v.OnDone = collect => _done = collect ? "collect" : "close";
        Console.WriteLine($"{from} -> {to}: {cards.Count} cards{(prize ? ", a prize" : "")}");
    }

    /// <summary>The screen's clock forward to ms (16 ms frames, as on a phone), the screen asked for its pieces each frame.</summary>
    static void To(double ms)
    {
        ms = Math.Min(ms, _t.Now + 20000);
        while (_t.Now < ms) { _t.Tick(Math.Min(_t.Now + 16, ms)); _v.Pieces(); }
    }

    static void Answer(HttpListenerContext c)
    {
        var q = c.Request.QueryString;
        string path = c.Request.Url.AbsolutePath;
        double Num(string k, double d) => double.TryParse(q[k], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? x : d;
        switch (path)
        {
            case "/":
                Send(c, 200, "text/html; charset=utf-8", File.ReadAllBytes(Path.Combine(Root, "tools/unity/levelup-test/web.html")));
                return;
            case "/start":
                _w = (float)Num("w", SW); _h = (float)Num("h", SH);
                Start((int)Num("from", 7), (int)Num("to", 8));
                Send(c, 200, "application/json", Encoding.UTF8.GetBytes($"{{\"w\":{F(_w)},\"h\":{F(_h)},\"rowY\":{F(_v.View.RowY)},\"btnX\":{F(_v.View.ButtonMid.x)},\"btnY\":{F(_v.View.ButtonMid.y)}}}"));
                return;
            case "/frame":
                To(Num("t", _t.Now));
                c.Response.Headers["X-Done"] = _done;
                c.Response.Headers["X-Now"] = F(_t.Now);
                Send(c, 200, "image/svg+xml", Encoding.UTF8.GetBytes(Web(_v.Pieces(), _w, _h)));
                return;
            case "/input":
                To(Num("t", _t.Now));
                float x = (float)Num("x", 0), y = (float)Num("y", 0);
                switch (q["k"])
                {
                    case "down": _v.Down(x, y); break;
                    case "move": _v.Move(x, y); break;
                    case "up": _v.Up(x, y); break;
                    case "back": _v.Back(); break;
                }
                Send(c, 200, "text/plain", Encoding.UTF8.GetBytes(_done));
                return;
            case "/crests":
                Send(c, 200, "image/svg+xml", Encoding.UTF8.GetBytes(Hrefs(CrestSheet(q["muted"] == "1"))));
                return;
        }
        if (path.StartsWith("/res/"))
        {
            var rel = Uri.UnescapeDataString(path.Substring(5));
            if (rel.Contains("..")) { Send(c, 404, "text/plain", Array.Empty<byte>()); return; }
            // (as Resources.Load finds it: with no extension, or kept as bytes)
            foreach (var f in new[] { Res(rel), Res(rel + ".png"), Res(rel + ".bytes"), Res(rel + ".jpg"), Res(rel + ".jpg.bytes"), Res(rel + ".png.bytes") })
                if (File.Exists(f))
                {
                    var b = File.ReadAllBytes(f);
                    bool jpg = b.Length > 2 && b[0] == 0xFF && b[1] == 0xD8;
                    c.Response.Headers["Cache-Control"] = "max-age=3600";
                    Send(c, 200, jpg ? "image/jpeg" : "image/png", b);
                    return;
                }
        }
        Send(c, 404, "text/plain", Array.Empty<byte>());
    }

    static void Send(HttpListenerContext c, int code, string type, byte[] body)
    {
        c.Response.StatusCode = code;
        c.Response.ContentType = type;
        c.Response.Headers["Cache-Control"] ??= "no-store";
        c.Response.ContentLength64 = body.Length;
        c.Response.OutputStream.Write(body, 0, body.Length);
        c.Response.Close();
    }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    /// <summary>The pieces as one SVG, as Pieces.Compose, with their clips (a rounded box in screen dp).</summary>
    static string Web(System.Collections.Generic.IEnumerable<ScreenPiece> pieces, float w, float h)
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\">");
        int n = 0;
        foreach (var p in pieces)
        {
            if (p.Slot || (string.IsNullOrEmpty(p.Svg) && p.Picture == null) || p.Opacity <= 0) continue;
            var pre = "q" + (n++) + "-";
            var svg = p.Picture != null ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{p.Picture}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>" : p.Svg;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>");
            var inner = svg.Substring(a, b - a).Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
            var k = p.Clip;
            if (k != null)
                sb.Append($"<clipPath id=\"{pre}clip\"><rect x=\"{F(k[0])}\" y=\"{F(k[1])}\" width=\"{F(k[2])}\" height=\"{F(k[3])}\" rx=\"{F(k[4])}\"/></clipPath><g clip-path=\"url(#{pre}clip)\">");
            var m = p.Transform;
            sb.Append($"<g transform=\"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(inner).Append("</g>");
            if (k != null) sb.Append("</g>");
        }
        sb.Append("</svg>");
        return Hrefs(sb.ToString());
    }

    /// <summary>Pictures named by their Resources path, as Unity loads them, to this server's /res/.</summary>
    static string Hrefs(string svg) => Regex.Replace(svg, "(\\shref=\")(?!#|data:|http|/res/)", "$1/res/");
}
