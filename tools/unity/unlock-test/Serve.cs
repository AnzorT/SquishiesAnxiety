// serve: "NEW GAME UNLOCKED!" live in Chrome, run by the Unity code itself (as tools/unity/levelup-test's: check it on
// the web, not in a Unity window). This process keeps one UnlockView on its own clock; the page (web.html, read at every
// load: edit it without a rebuild) asks for the frame at each moment and gets it as one SVG, which Chrome draws over the
// case's room picture, and sends its taps back. The pictures are served from unity/Assets/Resources.
//
//   dotnet run -c Release --project tools/unity/unlock-test -p:TargetFramework=net10.0 -- serve [port]   (8091)
//   then http://localhost:8091/  (?case=hoop to start there, &at=ms: that moment only, still, for a screenshot;
//   &later=ms / &play=ms: that button pressed at ms first)
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using SquishSquad.Anim;
using SquishSquad.Screens;

static partial class Program
{
    static Ticker _t;
    static UnlockView _v;
    static float _w = SW, _h = SH;
    static string _done = "", _case = "bed";

    static int Serve(int port)
    {
        Start("bed");
        var l = new HttpListener();
        l.Prefixes.Add($"http://localhost:{port}/");
        l.Start();
        Console.WriteLine($"NEW GAME UNLOCKED! on http://localhost:{port}/  (Ctrl+C to stop)");
        while (true)
        {
            var c = l.GetContext();
            try { Answer(c); }
            catch (Exception e) { Console.WriteLine(e); Send(c, 500, "text/plain", Encoding.UTF8.GetBytes(e.ToString())); }
        }
    }

    static void Start(string name)
    {
        _case = name ?? "bed";
        _t = new Ticker(0);
        Ticker.Default = _t;
        _v = new UnlockView(Case(_case, _w, _h), _w, _h, _t);
        _done = "";
        _v.OnDone = play => _done = play ? "play" : "later";
    }

    /// <summary>The clock forward to ms (16 ms frames, as on a phone), the view asked for its pieces each frame.</summary>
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
                Send(c, 200, "text/html; charset=utf-8", File.ReadAllBytes(Path.Combine(Root, "tools/unity/unlock-test/web.html")));
                return;
            case "/start":
                _w = (float)Num("w", SW); _h = (float)Num("h", SH);
                Start(q["case"]);
                var (px, py) = _v.ButtonMid("play"); var (lx, ly) = _v.ButtonMid("later");
                Send(c, 200, "application/json", Encoding.UTF8.GetBytes($"{{\"w\":{F(_w)},\"h\":{F(_h)},\"bg\":\"/res/{Backdrop(_case)}\",\"play\":[{F(px)},{F(py)}],\"later\":[{F(lx)},{F(ly)}]}}"));
                return;
            case "/frame":
                To(Num("t", _t.Now));
                c.Response.Headers["X-Done"] = _done;
                c.Response.Headers["X-Now"] = F(_t.Now);
                Send(c, 200, "image/svg+xml", Encoding.UTF8.GetBytes(Compose(_v.Pieces(), _w, _h, true)));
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
        }
        if (path.StartsWith("/res/"))
        {
            var rel = Uri.UnescapeDataString(path.Substring(5));
            if (rel.Contains("..")) { Send(c, 404, "text/plain", Array.Empty<byte>()); return; }
            // (only as Resources.Load finds it in Unity: a picture asset, or kept as .bytes; nothing else, so a wrong path
            //  shows here as it would on the phone: a missing picture)
            foreach (var f in new[] { Res(rel + ".png"), Res(rel + ".jpg"), Res(rel + ".bytes") })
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
}
