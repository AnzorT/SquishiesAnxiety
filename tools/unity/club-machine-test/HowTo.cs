// Dance Machine's HOW TO PLAY over the screen (MachineHowTo's pictures in Games/Shared/HowToOverlay), at the Galaxy A15's
// 796 x 367 dp, each moment one SVG (<dir>/howto-*.svg; PNGs too when PW names playwright's node_modules):
//   dotnet run -c Release --project tools/unity/club-machine-test -- howto <dir>
// Checks: it opens by itself on the first visit only (over the first card), each page fits (the card 10 dp from the top and
// the bottom at least) with its three pictures drawn, GOT IT! closes it and its pieces go; the "?" orb on SOLO's page opens
// it; on the song's page the "?" pauses the song (the clock stands still while it's up, no arrow judged), Android's back
// closes it there and the pause card is under it; it takes the touches while it's up (a round button does nothing).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SquishSquad.Anim;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Machine;
using SquishSquad.Games.Shared;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

static partial class Program
{
    static int HowTo(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        const float w = 796, h = 367;
        double Kh = Math.Min(w / 852.0, h / 393.0);
        float Cx(double x) => (float)(w / 2 + (x - 426) * Kh);
        float Cy(double y) => (float)(h / 2 + (y - 196.5) * Kh);
        float Rx(double x) => (float)(w - (852 - x) * Kh);
        float Ty(double y) => (float)(y * Kh);
        var tk = new Ticker(100000);
        Ticker.Default = tk;
        var seen = new HashSet<string>();
        HowToOverlay.WasSeen = k => seen.Contains(k);
        HowToOverlay.MarkSeen = k => seen.Add(k);
        int bad = 0, saved = 0;
        void Check(bool ok, string what) { Console.WriteLine($"  {(ok ? "ok  " : "FAIL")} {what}"); if (!ok) bad++; }

        MachineFlowView Make()
        {
            Rigs.Clear();
            var v = new MachineFlowView(w, h, Squad, () => tk.Now) { StillSize = StillSizeOf, Sfx = (k, l) => { }, Synth = _ => { } };
            v.Song = new ClockSong(() => tk.Now);
            v.Open();
            return v;
        }
        List<ScreenPiece> Step(MachineFlowView v, double ms = 1000 / 60.0)
        {
            tk.Tick(tk.Now + ms);
            var p = v.Pieces();
            SyncRigs(p); RigHost.Frame(ms);
            return p;
        }
        void Run(MachineFlowView v, double ms) { for (double t = 0; t < ms; t += 1000 / 60.0) Step(v); }
        void Tap(MachineFlowView v, float x, float y) { v.Down(x, y); Step(v, 60); v.Up(x, y); Step(v); }
        bool HowToShown(List<ScreenPiece> p) => p.Any(q => q.Id.StartsWith("howto machine"));
        bool HasPiece(List<ScreenPiece> p, string id) => p.Any(q => q.Id == id && q.Opacity > 0);
        // (the pictures' own hrefs are Resources paths: made files for Chrome)
        var href = new Regex("href=\"(?!#|data:|file:|https?:)([^\"]+)\"");
        void Save(MachineFlowView v, string name)
        {
            var p = Step(v);
            var svg = href.Replace(Compose(p, w, h), m => PicFile(m.Groups[1].Value) is string f ? $"href=\"{f}\"" : m.Value);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), svg);
            saved++;
        }
        // the card's state: fits, its page's pictures drawn
        void CardCheck(MachineFlowView v, string what)
        {
            var c = v.HowTo.Card;
            var steps = c.Items.OfType<HowToSteps>().First();
            int drawn = c.Layers().Count(l => l.Name.StartsWith("howto " + steps.Page + " ") && l.Markup != null && l.Visible && l.Opacity > 0.99f);
            int want = MachineHowTo.Pages()[steps.Page].Length;
            bool fits = c.CardY >= 10 - 0.01 && c.CardY + c.CardH <= h - 10 + 0.01;
            Check(fits && drawn == want, $"{what}: page {steps.Page + 1}/{steps.Pages}, card {c.CardW:0} x {c.CardH:0} at {c.CardY:0.#} (bottom {c.CardY + c.CardH:0.#} of {h}), pictures {steps.PictureW:0.#} x {steps.PictureH:0.#}, {drawn}/{want} drawn{(fits ? "" : " ** DOESN'T FIT **")}");
        }
        void GotIt(MachineFlowView v)
        {
            var b = v.HowTo.Card.Buttons.First(x => x.Look != null && x.Look.Label == "GOT IT!");
            var q = b.Face.Transform.Apply(new Vec2(b.W / 2, b.H / 2));
            Tap(v, (float)q.X, (float)q.Y);
            Run(v, 400);
        }
        float helpX = Rx(852 - 10 - 20), helpY = Ty(8 + 20);

        // 1. the first visit: it opens by itself over the first card; both pages; GOT IT!
        var a = Make();
        Check(a.HowTo.Open && seen.Contains("machine"), "the first visit opens it by itself (and marks it seen)");
        Run(a, 900);
        CardCheck(a, "first visit");
        Save(a, "howto-1");
        var st = a.HowTo.Card.Items.OfType<HowToSteps>().First();
        // (a swipe turns the page, as a finger would: through the view's own touches)
        a.Down(w / 2 + 60, h / 2); Step(a); a.Move(w / 2 - 60, h / 2); Step(a); a.Up(w / 2 - 60, h / 2); Run(a, 900);
        Check(st.Page == 1, "a swipe turns to page 2");
        CardCheck(a, "first visit");
        Save(a, "howto-2");
        Check(a.Now == MachineFlowView.Page.Title, "the first card still under it (the swipe went to HOW TO PLAY only)");
        GotIt(a);
        var pa = Step(a);
        Check(!a.HowTo.Open && !HowToShown(pa), "GOT IT! closes it and its pieces go");
        // 2. the next visit: not by itself
        var b2 = Make();
        Run(b2, 300);
        Check(!b2.HowTo.Open && !HowToShown(Step(b2)), "the next visit doesn't open it by itself");
        // 3. SOLO's page: the "?" orb top right; it opens HOW TO PLAY; back closes it
        Tap(a, Cx(426), Cy(166 + 25));
        Run(a, 600);
        Check(a.Now == MachineFlowView.Page.Solo && HasPiece(Step(a), "dm help"), "SOLO's page shows the \"?\" orb");
        Save(a, "howto-solo-orb");
        Tap(a, helpX, helpY);
        Run(a, 900);
        Check(a.HowTo.Open, "the \"?\" opens it on SOLO's page");
        CardCheck(a, "SOLO's \"?\"");
        Save(a, "howto-solo");
        a.Back(); Run(a, 400);
        Check(!a.HowTo.Open && a.Now == MachineFlowView.Page.Solo, "Android's back closes it (SOLO's page stays)");
        // 4. 1 VS 1's page: the orb there too
        var c = Make();
        Run(c, 300);
        Tap(c, Cx(426), Cy(232 + 25)); Run(c, 600);
        Check(c.Now == MachineFlowView.Page.Versus && HasPiece(Step(c), "dm help"), "1 VS 1's page shows the \"?\" orb");
        Save(c, "howto-versus-orb");
        // 5. the song: the "?" pauses it; the clock stands still while it's up, no note is missed or judged
        Tap(a, Rx(710), Ty(262 + 25));
        while (a.Song.Time < 4.2) Step(a);
        Check(a.Now == MachineFlowView.Page.Play && HasPiece(Step(a), "dm help"), "the song's page shows the \"?\" orb");
        Save(a, "howto-play-orb");
        Tap(a, helpX, helpY);
        double t0 = a.Song.Time; int judged = a.Game.Hits.Sum();
        Run(a, 900);
        Check(a.HowTo.Open && a.Now == MachineFlowView.Page.Paused, "the \"?\" on the song's page pauses it and opens HOW TO PLAY");
        CardCheck(a, "the song's \"?\"");
        Save(a, "howto-play");
        // (a round button, and a key, while it's up: nothing)
        float bx = (float)((12 + 35) * Kh), by = (float)(h - (393 - 313 - 35) * Kh);
        a.Touch(3, bx, by, true); Step(a); a.Touch(3, bx, by, false);
        a.Key(0, true); a.Key(0, false);
        Run(a, 2000);
        Check(Math.Abs(a.Song.Time - t0) < 1e-6 && a.Game.Hits.Sum() == judged && a.HowTo.Open, $"while it's up the song stands still (T {t0:0.000} -> {a.Song.Time:0.000}), no note judged ({judged} -> {a.Game.Hits.Sum()}), touches and keys go to it");
        a.Back(); Run(a, 400);
        Check(!a.HowTo.Open && a.Now == MachineFlowView.Page.Paused, "Android's back closes it; the pause card is under it");
        Save(a, "howto-play-closed");
        // RESUME: the song goes on from where it stood
        Tap(a, Cx(426), Cy(172 + 25)); Run(a, 500);
        Check(a.Now == MachineFlowView.Page.Play && a.Song.Time > t0 + 0.3 && a.Song.Time < t0 + 0.8, $"RESUME: the song goes on (T {a.Song.Time:0.00})");

        Console.WriteLine($"{saved} shots in {dir}");
        if (Pw != null)
        {
            var psi = new ProcessStartInfo("node", $"\"{Path.Combine(Repo, "tools/unity/bath-test/shots.mjs")}\" \"{dir}\" 2.94 \"{Pw}\"") { UseShellExecute = false };
            using (var p = Process.Start(psi)) p.WaitForExit();
        }
        else Console.WriteLine($"  PNGs: node tools/unity/bath-test/shots.mjs {dir} 2.94 <playwright's node_modules>");
        Console.WriteLine(bad == 0 ? "HOW TO PLAY: all checks pass" : $"HOW TO PLAY: {bad} checks failed");
        return bad == 0 ? 0 : 1;
    }
}
