// Drop the Beat's little sounds, made as the sketch's music.js makes them (Web Audio tones and noise into its sfx bus:
// gain 0.9, the master 0.85) on WebSynth, each kept as the stand-in for its file (SoundAsk, 2026-12-28: club/beat/*): a tap, a song dropped in a slot, a pair joined (two bells), a clash (a low
// buzz), the crowd's cheer (filtered noise and whistles; the sketch's 7 Hz wobble on the noise's filter left out), a
// result's star, the coins. The music itself is rendered ahead (tools/unity/club-beat-test/render-audio.mjs: the clips,
// the boom, the rough transition, the end) and played on the audio clock (BeatScreen.Music). Each returns its samples
// (mono, ChestSounds.Rate Hz); Snd.Synth plays them (the effects switch included). Pure C#.
using System;
using SquishSquad.Audio;

namespace SquishSquad.Games.Club.Beat
{
    public static class BeatSounds
    {
        static readonly Random R = new Random();
        static WebSynth New() { int seed; lock (R) seed = R.Next(); return new WebSynth(ChestSounds.Rate, new Random(seed)) { Compressor = false, OutGain = 0.9 * 0.85 }; }
        static double Rand() { lock (R) return R.NextDouble(); }
        // music.js env(g, t, a, v, d): up to v by a, down to 0.0001 by a + d; osc(type, f) with an exponential slide
        static void Tone(WebSynth s, double f, double t, double a, double v, double d, string type, double to = 0, double slide = 0, double lp = 0) =>
            s.Tone(f, t, a + d, type, to: to, slide: slide, vol: v, a: a, lp: lp);

        public static float[] Tap() { if (SoundAsk.File("tap")) return null; var s = New(); Tone(s, 720, 0, 0.003, 0.09, 0.06, "triangle", 980, 0.06); return s.Render(); }
        public static float[] Place() { if (SoundAsk.File("club/beat/place")) return null; var s = New(); Tone(s, 440, 0, 0.002, 0.12, 0.09, "square", 660, 0.05, 2400); return s.Render(); }
        public static float[] Link() { if (SoundAsk.File("club/beat/link")) return null; var s = New(); Tone(s, 880, 0, 0.003, 0.1, 0.2, "triangle"); Tone(s, 1175, 0.07, 0.003, 0.1, 0.2, "triangle"); return s.Render(); }
        public static float[] Clash() { if (SoundAsk.File("club/beat/clash")) return null; var s = New(); Tone(s, 190, 0, 0.003, 0.08, 0.14, "square", 95, 0.14, 700); return s.Render(); }
        public static float[] Cheer(double k)
        { if (SoundAsk.File("club/beat/cheer", Math.Min(1, k / 1.6))) return null;
            var s = New();
            s.Noise(0, 1.4 * k, "bandpass", 1300, 0, 0.9, 0.12 * k, 0.15);
            for (int i = 0; i < Math.Round(2 * k); i++)
            {
                double t1 = 0.1 + Rand() * 0.5, f = 1900 + Rand() * 500;
                s.Tone(f, t1, 0.38, "sine", to: 2700 + Rand() * 300, slide: 0.25, vol: 0.035, a: 0.03);
            }
            return s.Render();
        }
        public static float[] Star(int i) { if (SoundAsk.File(i == 0 ? "sd_star1" : i == 1 ? "sd_star2" : "sd_star3", 0.6)) return null; var s = New(); Tone(s, 784 * Math.Pow(2, i * 4 / 12.0), 0, 0.005, 0.14, 0.35, "triangle"); return s.Render(); }
        public static float[] Coins() { if (SoundAsk.File("coinShower")) return null; var s = New(); for (int i = 0; i < 5; i++) Tone(s, 1320 + i * 110, i * 0.06, 0.003, 0.06, 0.12, "triangle", 1760 + i * 110, 0.12); return s.Render(); }

        // (the ones played often, as cached delegates: no closure made each time)
        public static readonly Func<float[]> TapF = Tap, PlaceF = Place, LinkF = Link, ClashF = Clash, CoinsF = Coins;
        public static readonly Func<float[]> Cheer12F = () => Cheer(1.2), Cheer16F = () => Cheer(1.6);
        public static readonly Func<float[]>[] StarF = { () => Star(0), () => Star(1), () => Star(2) };
    }
}
