// dotnet run ... -- turbo: Slide & Splash's four arrows (2026-12-28, the user: "invincible for 3 seconds ... no other collision can
// affect us from losing speed, gaining speed is ok"): each thing on the slide is put in the rider's way during the turbo and after
// it. During: no speed lost, no stun, no mud, no bonk counted; the splash and the arrows still add speed. After: it slows you again.
// The turbo's own length, from the arrows to its end, and how much further you get in it, are measured too.
using System;
using System.Globalization;
using SquishSquad.Creatures.Js;
using SquishSquad.Games.Yard;

static partial class Program
{
    static int Turbo()
    {
        if (!YardJs.Open("slide", "mittens")) return 1;
        void Step() => RigHost.Frame(1000.0 / 60);
        for (int i = 0; i < 60; i++) Step();
        YardJs.Click("play");
        V Inst() => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
        double St(string k) => Rt.ToNum(Rt.Get(Rt.Invoke(Inst(), "_state"), k));
        double Tb(int i) => Rt.ToNum(Rt.Get(Rt.Invoke(Inst(), "_turbo"), i.ToString(CultureInfo.InvariantCulture)));
        for (int i = 0; i < 1200 && St("s") < 1500; i++) Step();
        int bad = 0; void Ok(bool ok, string what) { Console.WriteLine((ok ? "  ok   " : "  BAD  ") + what); if (!ok) bad++; }

        // the thing 160 ahead; what the next 0.4 s do to the speed
        (double dv, double stun, double mud, double bonks) Hit(string t, double inv, double v = 80)
        {
            Rt.Invoke(Inst(), "_setV", v); Rt.Invoke(Inst(), "_put", t, 160.0, inv);
            double b0 = St("bonks"), stun = 0, mud = 0;
            for (int i = 0; i < 24; i++) { Step(); stun = Math.Max(stun, Tb(2)); mud = Math.Max(mud, Tb(3)); }
            return (St("v") - v, stun, mud, St("bonks") - b0);
        }
        foreach (var t in new[] { "rock", "gnome", "hay", "log", "bucket", "sand", "leaves", "mud" })
        {
            var a = Hit(t, 2.0); Ok(a.dv >= -0.01 && a.stun == 0 && a.mud == 0 && a.bonks == 0, $"{t,-7} during the turbo: speed {a.dv:+0.0;-0.0;0}, bonks {a.bonks}");
            var c = Hit(t, 0.0); Ok(c.dv < -0.5 && c.bonks == 1, $"{t,-7} without it:       speed {c.dv:+0.0;-0.0;0}, bonks {c.bonks}");
        }
        foreach (var t in new[] { "slick", "gold" }) foreach (var v in new[] { 45.0, 80.0, 115.0 }) { double full = t == "gold" ? 12 : 6; var a = Hit(t, 2.0, v); Ok(Math.Abs(a.dv - full) < 0.11, $"{t,-7} at {v} km/h: speed {a.dv:+0.0;-0.0;0} (all of it, however fast)"); }

        // its length and how far it takes you, against the same 3 s at the same speed
        Rt.Invoke(Inst(), "_put", "slick", 90000.0, 0.0); for (int i = 0; i < 90; i++) Step();
        double Far(double secs) { double s0 = St("s"); for (int i = 0; i < secs * 60; i++) Step(); return St("s") - s0; }
        Rt.Invoke(Inst(), "_setV", 70.0); double plain = Far(3);
        Rt.Invoke(Inst(), "_setV", 70.0); Rt.Invoke(Inst(), "_put", "gold", 60.0, 0.0);
        int n = 0; while (Tb(0) <= 0 && n++ < 60) Step();
        double s1 = St("s"); int len = 0; while (Tb(0) > 0 && len < 600) { Step(); len++; }
        double far = St("s") - s1;
        Ok(Math.Abs(len / 60.0 - 3) < 0.05, $"the turbo lasts {len / 60.0:0.00} s");
        Ok(far > plain * 1.4, $"it takes you {far:0} down the slide, {plain:0} without it ({far / plain:0.0}x)");
        Console.WriteLine(bad == 0 ? "turbo: all ok" : $"turbo: {bad} BAD"); return bad == 0 ? 0 : 1;
    }

    // turborides [n] [skill]: n whole rides of the game's own bot (skill 0.4: an ordinary player, 0.8: a good one), their speed off the lip
    static int TurboRides(int rides, double only)
    {
        foreach (var skill in new[] { 0.4, 0.8 })
        {
            if (only > 0 && skill != only) continue;
            var lips = new System.Collections.Generic.List<double>();
            for (int r = 0; r < rides; r++)
            {
                if (!YardJs.Open("slide", "mittens")) return 1;
                for (int i = 0; i < 30 + r * 7; i++) RigHost.Frame(1000.0 / 60);
                YardJs.Click("play");
                V Inst() => Rt.Get(Rt.Get(Rt.G("YardGames"), "_cur"), "inst");
                Rt.Invoke(Inst(), "_bot", skill);
                for (int i = 0; i < 120 && Rt.ToStr(Rt.Get(Rt.Invoke(Inst(), "_state"), "phase")) != "ride"; i++) RigHost.Frame(1000.0 / 60);
                for (int i = 0; i < 5400; i++) { RigHost.Frame(1000.0 / 60); if (Rt.ToNum(Rt.Get(Rt.Invoke(Inst(), "_state"), "lip")) > 0) break; }
                lips.Add(Rt.ToNum(Rt.Get(Rt.Invoke(Inst(), "_state"), "lip")));
            }
            double sum = 0; foreach (var x in lips) sum += x;
            Console.WriteLine($"skill {skill.ToString(CultureInfo.InvariantCulture)}: off the lip at {string.Join(", ", lips)} km/h, mean {sum / lips.Count:0}");
        }
        return 0;
    }
}
