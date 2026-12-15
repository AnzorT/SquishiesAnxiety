// Dance Machine's moments, each one SVG (<dir>/<name>.svg), as Unity draws them (832 x 384 dp: the A15), the dancers on
// the compiled rig: the first card; a solo song played by the sketch's bot (MachineGame.BotOn) at 6.3 s, the arrows coming
// up; a hit (just after a PERFECT); FEVER (0.4 s in); the result; a battle at 9.3 s (your turn); PAUSED; the MOVES demo at
// 1.2 s. The cards are tapped where they are (Down / Up), the clock is faked (60 frames a second).
//   dotnet run -c Release --project tools/unity/club-machine-test -- shots <dir>
//   node tools/unity/bath-test/shots.mjs <dir> 2 <playwright's node_modules>      draws them (PNG)
//   node tools/unity/club-machine-test/sketch-shots.mjs <dir>                     the sketch's own (sketch-*.png)
// Also `sounds <dir>`: the effects as WAV files to listen to.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SquishSquad.Audio;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Club.Machine;
using SquishSquad.Ui.Screens;

static partial class Program
{
    public const float W = 832, H = 384;
    static readonly string[] Squad = { "mittens", "bao", "pina", "nibbles", "kiwi" };

    // the rigs the pieces ask for (by the piece's id), as ScreenHost does in Unity
    sealed class Mounted { public int Id; public string Key; public int Move = -1, Ext = -1; }
    static readonly Dictionary<string, Mounted> Rigs = new Dictionary<string, Mounted>();
    static void SyncRigs(List<ScreenPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.Rig == null) continue;
            if (!Rigs.TryGetValue(p.Id, out var m) || m.Key != p.Rig.Key)
            {
                m = new Mounted { Id = RigHost.Mount(p.Rig.Key), Key = p.Rig.Key };
                Rigs[p.Id] = m;
                RigHost.Fidgets(m.Id, false);
                for (int i = 0; i < 10; i++) RigHost.Frame(16);
            }
            p.Rig.Mounted = m.Id;
            if (m.Move != p.Rig.MoveSeq) { m.Move = p.Rig.MoveSeq; RigHost.Native("playMove", m.Id, m.Key, p.Rig.Move); }
            if (m.Ext != p.Rig.ExtSeq) { m.Ext = p.Rig.ExtSeq; RigHost.Ext(m.Id, p.Rig.Ext); }
        }
    }

    // ---- one SVG a frame -----------------------------------------------------------------------------------------------
    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string PicFile(string res)
    {
        foreach (var ext in new[] { ".png", ".jpg", "" })
        {
            var f = Path.Combine(Res, res + ext);
            if (File.Exists(f)) return new Uri(f).AbsoluteUri;
        }
        // (a picture kept as bytes, the characters' stills: a copy as a .png for Chrome)
        var bf = Path.Combine(Res, res + ".bytes");
        if (File.Exists(bf))
        {
            var dir = Path.Combine(Path.GetTempPath(), "club-machine-pics"); Directory.CreateDirectory(dir);
            var to = Path.Combine(dir, res.Replace('/', '_'));
            if (!File.Exists(to)) File.Copy(bf, to);
            return new Uri(to).AbsoluteUri;
        }
        return null;
    }
    static (int, int) StillSizeOf(string key)
    {
        var f = Path.Combine(Res, "Characters/still/" + key + ".png.bytes");
        if (!File.Exists(f)) return (300, 330);
        var b = File.ReadAllBytes(f);
        return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
    }
    static int _n;
    static string Compose(List<ScreenPiece> pieces, float w, float h, string bg = "#140a2c")
    {
        var sb = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{F(w)}\" height=\"{F(h)}\" viewBox=\"0 0 {F(w)} {F(h)}\" style=\"background:{bg}\">");
        foreach (var p in pieces)
        {
            if (p.Opacity <= 0) continue;
            var m = p.Transform;
            string mat = $"matrix({F(m.A)} {F(m.B)} {F(m.C)} {F(m.D)} {F(m.E)} {F(m.F)})";
            string clip = "";
            if (p.Clip != null)
            {
                string id = "clip" + (_n++);
                sb.Append($"<clipPath id=\"{id}\"><rect x=\"{F(p.Clip[0])}\" y=\"{F(p.Clip[1])}\" width=\"{F(p.Clip[2])}\" height=\"{F(p.Clip[3])}\" rx=\"{F(p.Clip[4])}\"/></clipPath>");
                clip = $"<g clip-path=\"url(#{id})\">";
            }
            if (p.Rig != null)
            {
                if (!Rigs.TryGetValue(p.Id, out var r)) continue;
                var creature = RigHost.Svg(r.Id);
                int a0 = creature.IndexOf('>') + 1, b0 = creature.LastIndexOf("</svg>", StringComparison.Ordinal);
                var head = creature.Substring(0, a0);
                var vbm = Regex.Match(head, "viewBox=\"([^\"]+)\"");
                string vb = vbm.Success ? vbm.Groups[1].Value : "0 0 100 100";
                var inner = Uniq(creature.Substring(a0, b0 - a0)).Replace("href=\"grain\"", "href=\"grain1024.png\"");
                // (as CreatureView: its texture is the rig's 0-100 box and a quarter of it round it, CreatureView.Margin)
                string cid = "rclip" + (_n++);
                sb.Append(clip).Append($"<g transform=\"{mat}\"{(p.Opacity < 1 ? $" opacity=\"{F(p.Opacity)}\"" : "")}><clipPath id=\"{cid}\"><rect x=\"-25\" y=\"-25\" width=\"150\" height=\"150\"/></clipPath><g clip-path=\"url(#{cid})\"><svg x=\"0\" y=\"0\" width=\"100\" height=\"100\" viewBox=\"{vb}\" overflow=\"visible\">{inner}</svg></g></g>");
                if (clip.Length > 0) sb.Append("</g>");
                continue;
            }
            string svg = p.Picture != null
                ? $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(p.W)}\" height=\"{F(p.H)}\"><image href=\"{PicFile(p.Picture)}\" x=\"0\" y=\"0\" width=\"{F(p.W)}\" height=\"{F(p.H)}\" preserveAspectRatio=\"none\"/></svg>"
                : p.Svg;
            if (string.IsNullOrEmpty(svg)) continue;
            int a = svg.IndexOf('>') + 1, b = svg.LastIndexOf("</svg>", StringComparison.Ordinal);
            var body = Uniq(svg.Substring(a, b - a));
            sb.Append(clip).Append($"<g transform=\"{mat}\"");
            if (p.Opacity < 1) sb.Append($" opacity=\"{F(p.Opacity)}\"");
            sb.Append('>').Append(body).Append("</g>");
            if (clip.Length > 0) sb.Append("</g>");
        }
        sb.Append("</svg>");
        return sb.ToString();
    }
    static string Uniq(string body)
    {
        var pre = "q" + (_n++) + "-";
        return body.Replace("id=\"", "id=\"" + pre).Replace("href=\"#", "href=\"#" + pre).Replace("url(#", "url(#" + pre);
    }

    // ---- the shots -------------------------------------------------------------------------------------------------------
    static int Shots(string dir)
    {
        BootRig();
        Directory.CreateDirectory(dir);
        double now = 100000;
        var log = new List<string>();
        double Kh = Math.Min(W / 852.0, H / 393.0);
        float Cx(double x) => (float)(W / 2 + (x - 426) * Kh);
        float Cy(double y) => (float)(H / 2 + (y - 196.5) * Kh);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        MachineFlowView Make(bool bot)
        {
            Rigs.Clear();
            long m0 = sw.ElapsedTicks;
            var v = new MachineFlowView(W, H, Squad, () => now)
            {
                Played = keys => log.Add($"played {string.Join("+", keys)}"), Coins = c => log.Add($"coins +{c}"),
                Xp = x => log.Add($"xp +{x}"), StillSize = StillSizeOf,
                Sfx = (k, l) => { }, Synth = _ => { }, Bot = bot,
            };
            v.Song = new ClockSong(() => now);
            v.Open();
            Console.WriteLine($"  made the view (its drawings' markup) in {(sw.ElapsedTicks - m0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency:0.0} ms");
            return v;
        }
        double worstPieces = 0; var times = new List<double>(); var allocs = new List<long>(); var drawn = new Dictionary<string, double>();
        void Step(MachineFlowView v, double ms = 1000 / 60.0)
        {
            now += ms;
            long t0 = sw.ElapsedTicks, b0 = GC.GetAllocatedBytesForCurrentThread();
            var p = v.Pieces();
            allocs.Add(GC.GetAllocatedBytesForCurrentThread() - b0);
            foreach (var q in p) if (q.Svg != null && !q.Slot) drawn[q.Id] = (q.W + 2 * q.Margin) * (q.H + 2 * q.Margin);
            double ms1 = (sw.ElapsedTicks - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            worstPieces = Math.Max(worstPieces, ms1); times.Add(ms1);
            if (ms1 > 3) Console.WriteLine($"  slow Pieces(): {ms1:0.0} ms, page {v.Now}, T {(v.Game.Playing ? v.Song.Time : 0):0.00}, frame {times.Count}");
            SyncRigs(p); RigHost.Frame(ms);
            for (int i = 0; i < 2; i++) { var r = v.DancerRig(i); if (r != null && r.Mounted >= 0) RigHost.Gaze(r.Mounted, true, v.GazeX(i), v.GazeY(i)); }
        }
        void Run(MachineFlowView v, double ms) { for (double t = 0; t < ms; t += 1000 / 60.0) Step(v); }
        void Until(MachineFlowView v, Func<bool> done, int max = 4000) { for (int i = 0; i < max && !done(); i++) Step(v); }
        void Tap(MachineFlowView v, float x, float y) { v.Down(x, y); Step(v, 60); v.Up(x, y); Step(v); }
        int shots = 0;
        void Save(MachineFlowView v, string name)
        {
            var p = v.Pieces(); SyncRigs(p);
            File.WriteAllText(Path.Combine(dir, name + ".svg"), Compose(p, W, H));
            var g = v.Game;
            Console.WriteLine($"{name}: {p.Count} pieces, page {v.Now}, T {(g.Playing ? v.Song.Time : 0):0.00}, score {g.Score}, combo {g.Combo}, hype {g.Hype:0.0}, fever {g.Fever}, hits {string.Join("/", g.Hits)}");
            if (Environment.GetEnvironmentVariable("IDS") == "1") Console.WriteLine("  " + string.Join(" | ", p.ConvertAll(q => q.Id + (q.Opacity < 1 ? "@" + q.Opacity.ToString("0.00") : ""))));
            shots++;
        }

        float Lx(double x) => (float)(x * Kh);
        float Rx(double x) => (float)(W - (852 - x) * Kh);
        float Ty(double y) => (float)(y * Kh);
        void Drag(MachineFlowView v, float x, float y0, float y1, int steps = 8)
        {
            v.Down(x, y0); Step(v);
            for (int i = 1; i <= steps; i++) { v.Move(x, y0 + (y1 - y0) * i / steps); Step(v); }
            v.Up(x, y1); Step(v);
        }
        // 1. the first card: SOLO PLAY, 1 VS 1
        var a = Make(true);
        Run(a, 1500);
        Save(a, "1-first");
        // 2. SOLO: the squad's wheel, the difficulties; the wheel spun two rows on, HARD picked
        Tap(a, Cx(426), Cy(166 + 25));
        Run(a, 600);
        Save(a, "2-solo");
        Drag(a, Lx(142), Cy(230), Cy(230) - 2 * 68 * (float)Kh);
        Run(a, 900);
        Tap(a, Rx(710), Ty(48 + 2 * 68 + 27));
        Run(a, 300);
        Save(a, "3-solo-picked");
        Console.WriteLine($"  dancer now {a.Dancer}");
        // 4. PLAY (HARD): the bot plays; at 6.3 s the arrows come down the lanes and up the screen
        Tap(a, Rx(710), Ty(262 + 25));
        Until(a, () => a.Song.Time >= 6.3);
        Save(a, "4-play-hard");
        int p0 = a.Game.Hits[0];
        Until(a, () => a.Game.Hits[0] > p0 && a.Game.Combo % 10 != 0);
        Run(a, 60);
        Save(a, "5-hit");
        Until(a, () => a.Game.Fever || a.Now != MachineFlowView.Page.Play, 2400);
        Run(a, 400);
        Save(a, "6-fever");
        // 6b. 999,999 (the user, 2026-12-15): the score tops out, the screen cracks and glitches, no more arrows, the song on
        if (a.Now == MachineFlowView.Page.Play && a.Game.Playing)
        {
            a.Game.Score = MachineGame.MaxScore - 5;
            Until(a, () => a.Game.Maxed || a.Now != MachineFlowView.Page.Play, 3000);
            Run(a, 120);
            Save(a, "6b-maxed");
            Run(a, 1900);
            Save(a, "6c-maxed-calm");
        }
        Until(a, () => a.Now == MachineFlowView.Page.Result, 4000);
        Run(a, 1600);
        Save(a, "7-result-solo");
        Console.WriteLine("  rewards: " + string.Join(", ", log)); log.Clear();
        // 8. 1 VS 1: both wheels; the rival's spun to Peachy (two rows down the ladder)
        var bt = Make(true);
        Run(bt, 300);
        Tap(bt, Cx(426), Cy(232 + 25));
        Run(bt, 600);
        Save(bt, "8-versus");
        Drag(bt, Rx(710), Cy(230), Cy(230) - 2 * 68 * (float)Kh);
        Run(bt, 900);
        Save(bt, "9-versus-peachy");
        Console.WriteLine($"  rival now {bt.Rival}");
        // 10. DANCE!: the tug of war at 9.3 s, paused there, the result
        Tap(bt, Cx(426), Cy(124 + 25));
        Until(bt, () => bt.Song.Time >= 9.3);
        Save(bt, "10-versus-play");
        bt.Back(); Step(bt);
        Save(bt, "11-paused");
        Tap(bt, Cx(426), Cy(172 + 25));
        Until(bt, () => bt.Now == MachineFlowView.Page.Result, 4000);
        Run(bt, 1600);
        Save(bt, "12-result-versus");
        Console.WriteLine($"  versus: you {bt.Game.Score} rival {bt.Game.Rival} (rival hits {string.Join("/", bt.Game.RivalHits)}); rewards: " + string.Join(", ", log)); log.Clear();
        // the ladder: how each rung scores against the bot (and against no one pressing), MEDIUM's bot for scale
        foreach (var tier in new[] { 0, 1, 2, 3, 4 })
        {
            var st = new NullStage(); var g = new MachineGame(st) { BotOn = true }; g.Start(MachineRivals.Chart[tier], true, tier);
            for (double T = 0; !g.Finished; T += 1 / 60.0) { st.T = T; g.Frame(T, 1 / 60.0); }
            Console.WriteLine($"  rung {tier} {MachineRivals.Keys[tier]}: chart {MachineRivals.Chart[tier]}, {g.Notes.Count} notes, rival {g.Rival} (P/G/OK/MISS {string.Join("/", g.RivalHits)}), the bot {g.Score}");
        }
        foreach (var c in new[] { 0, 1, 2 }) { var g = new MachineGame(new NullStage()); g.Start(c); g.GenNotes(60); Console.WriteLine($"  chart {c}: {g.Notes.Count} notes, lead {MachineGame.Leads[c]} s"); }
        // 13. a player's fingers on the round buttons (two at once now and then: fingers 1 and 2), SOLO MEDIUM
        var h = Make(false);
        Run(h, 300);
        Tap(h, Cx(426), Cy(166 + 25)); Run(h, 300);
        Tap(h, Rx(710), Ty(262 + 25));
        float BX(int d) => (float)(d < 2 ? (new[] { 12, 90 }[d] + 35) * Kh + (d == 1 ? 3 : 0) : W - (852 - new[] { 692, 770 }[d - 2] - 35) * Kh - (d == 2 ? 3 : 0));
        float BY() => (float)(H - (393 - 313 - 35) * Kh);
        var pressed = new HashSet<MachineGame.Note>();
        for (int f = 0; f < 60 * 44 && h.Now == MachineFlowView.Page.Play; f++)
        {
            double T = h.Song.Time;
            var down = new List<int>();
            foreach (var n in h.Game.Notes) if (!pressed.Contains(n) && Math.Abs(n.T - T) < 0.01) { pressed.Add(n); down.Add(n.L); }
            for (int i = 0; i < down.Count; i++) h.Touch(1 + i, BX(down[i]), BY(), true);
            Step(h);
            for (int i = 0; i < down.Count; i++) h.Touch(1 + i, BX(down[i]), BY(), false);
        }
        Console.WriteLine($"fingers: hits {string.Join("/", h.Game.Hits)} (P/G/OK/MISS) of {pressed.Count} pressed, score {h.Game.Score}");
        double dp2 = 0; foreach (var x in drawn.Values) dp2 += x;
        var top = new List<KeyValuePair<string, double>>(drawn); top.Sort((x, y) => y.Value.CompareTo(x.Value));
        for (int i = 0; i < 14 && i < top.Count; i++) Console.WriteLine($"  {top[i].Key}: {top[i].Value * 2.8125 * 2.8125 * 4 / 1e6:0.00} MB");
        Console.WriteLine($"drawn pieces: {drawn.Count}, {dp2 * 2.8125 * 2.8125 * 4 / 1e6:0.0} MB as RGBA textures at the A15's 2.8125 px a dp (both games' views)");
        times.Sort(); allocs.Sort();
        Console.WriteLine($"the view's garbage a frame: median {allocs[allocs.Count / 2]} B, p90 {allocs[(int)(allocs.Count * 0.9)]} B, p99 {allocs[(int)(allocs.Count * 0.99)]} B");
        Console.WriteLine($"{shots} shots in {dir}; the view's Pieces() over {times.Count} frames: median {times[times.Count / 2]:0.000} ms, p99 {times[(int)(times.Count * 0.99)]:0.000}, worst {worstPieces:0.00} (this PC)");
        return 0;
    }

    sealed class NullStage : IMachineStage
    {
        public double T;
        public bool Busy(int who) => false; public void Play(int who, string move) { } public void Pulse(int who) { } public void Judge(int j, int lane) { }
        public void Banner(int kind) { } public void Light(int pad, int lane, double v) { } public void Burst(int kind, int lane) { } public void Sound(int kind, int lane) { }
        public void Cheer(double ms, bool atLeast) { } public void Aww(double ms) { } public void Fever(bool on) { }
    }

    // ---- the effects as WAV -------------------------------------------------------------------------------------------------
    static int SoundsOut(string dir)
    {
        Directory.CreateDirectory(dir);
        void Wav(string name, float[] s)
        {
            using var f = new BinaryWriter(File.Create(Path.Combine(dir, name + ".wav")));
            int rate = ChestSounds.Rate, n = s.Length;
            f.Write(Encoding.ASCII.GetBytes("RIFF")); f.Write(36 + n * 2); f.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); f.Write(16); f.Write((short)1); f.Write((short)1);
            f.Write(rate); f.Write(rate * 2); f.Write((short)2); f.Write((short)16); f.Write(Encoding.ASCII.GetBytes("data")); f.Write(n * 2);
            foreach (var x in s) f.Write((short)Math.Max(-32767, Math.Min(32767, Math.Round(x * 32767))));
        }
        for (int l = 0; l < 4; l++) Wav("hit-" + l, MachineSounds.Hit(l));
        Wav("miss", MachineSounds.Miss()); Wav("fever", MachineSounds.Fever());
        for (int i = 0; i < 3; i++) Wav("star-" + i, MachineSounds.Star(i));
        Console.WriteLine("wrote the effects to " + dir);
        return 0;
    }
}
