// Bubble Scrub's sounds, made as the sketch makes them (prototypes/bubble-scrub/src/game.js snd: Web Audio tones and
// filtered noise, nothing loaded) on WebSynth, each kept as the stand-in for its file (SoundAsk, 2026-12-28: bath/*): the sponge's squeak and scrub, the shampoo's squirt, the suds' fizz, a
// spot coming clean, a grump at the wrong tool, a ticklish giggle, the splash and plop into the water, the shower's
// rinse, a jump's boing, the tap, the hot water, a shiver, the result's stars. Each returns its samples (mono,
// ChestSounds.Rate Hz); Snd.Synth plays them (on a worker, the effects switch included). Pure C#.
using System;
using SquishSquad.Audio;

namespace SquishSquad.Games.Bath
{
    public static class BathSounds
    {
        static readonly Random R = new Random();
        static WebSynth New() { int seed; lock (R) seed = R.Next(); return new WebSynth(ChestSounds.Rate, new Random(seed)) { Compressor = false, OutGain = 0.9 }; }
        static double Rand() { lock (R) return R.NextDouble(); }
        // game.js tone(f, t, d, v, type, f2): up to v in 6 ms, down by d; puff(t, d, v, freq, type, q, f2): noise through a
        // filter (its frequency ramped to f2)
        static void Tone(WebSynth s, double f, double t, double d, double v, string type = "sine", double f2 = 0) => s.Tone(f, t, d + 0.006, type, to: f2, slide: d, vol: v, a: 0.006);
        static void Puff(WebSynth s, double t, double d, double v, double freq, string type = "lowpass", double q = 0.7, double f2 = 0) => s.Noise(t, d + 0.004, type, freq, f2, q, v, 0.004);

        public static float[] Squeak() { if (SoundAsk.File("bath/squeak")) return null; var s = New(); double f = 1100 + Rand() * 500; Tone(s, f, 0, 0.07, 0.05, "sine", f * 1.35); return s.Render(); }
        public static float[] Scrub() { if (SoundAsk.File("bath/scrub")) return null; var s = New(); Puff(s, 0, 0.09, 0.08, 2400 + Rand() * 1200, "bandpass", 1.4); return s.Render(); }
        public static float[] Squirt() { if (SoundAsk.File("bath/squirt")) return null; var s = New(); Puff(s, 0, 0.13, 0.12, 1100, "lowpass", 2.5, 320); Tone(s, 560, 0, 0.09, 0.04, "sine", 240); return s.Render(); }
        public static float[] Fizz() { if (SoundAsk.File("bath/fizz")) return null; var s = New(); for (int i = 0; i < 4; i++) Tone(s, 1800 + Rand() * 1600, i * 0.03, 0.03, 0.02); return s.Render(); }
        public static float[] Clean() { if (SoundAsk.File("bath/clean")) return null; var s = New(); int[] st = { 0, 4, 7, 12 }; for (int i = 0; i < 4; i++) Tone(s, 880 * Math.Pow(2, st[i] / 12.0), i * 0.06, 0.2, 0.09, "triangle"); return s.Render(); }
        public static float[] Grump() { if (SoundAsk.File("bath/grump")) return null; var s = New(); Tone(s, 180, 0, 0.22, 0.12, "sawtooth", 120); Tone(s, 150, 0.1, 0.2, 0.08, "sawtooth", 110); return s.Render(); }
        public static float[] Giggle() { if (SoundAsk.File("bath/giggle")) return null; var s = New(); double b = 700 + Rand() * 300; for (int i = 0; i < 4; i++) Tone(s, b * (1 + i * 0.08), i * 0.07, 0.06, 0.05, "triangle", b * 1.3); return s.Render(); }
        public static float[] Splash() { if (SoundAsk.File("bath/splash")) return null; var s = New(); Puff(s, 0, 0.45, 0.32, 900, "lowpass", 0.7, 300); Puff(s, 0.05, 0.25, 0.12, 3000, "bandpass", 1); return s.Render(); }
        public static float[] Rinse() { if (SoundAsk.File("bath/rinse")) return null; var s = New(); Puff(s, 0, 0.16, 0.05, 5000, "highpass", 0.6); return s.Render(); }
        public static float[] Boing() { if (SoundAsk.File("bath/boing")) return null; var s = New(); Tone(s, 240, 0, 0.16, 0.07, "sine", 520); return s.Render(); }
        public static float[] Plop() { if (SoundAsk.File("bath/plop")) return null; var s = New(); Tone(s, 420, 0, 0.12, 0.12, "sine", 160); Puff(s, 0, 0.2, 0.15, 700, "lowpass", 0.7, 250); return s.Render(); }
        public static float[] Tap() { if (SoundAsk.File("tap")) return null; var s = New(); Tone(s, 720, 0, 0.06, 0.1, "triangle", 980); return s.Render(); }
        public static float[] Warm() { if (SoundAsk.File("bath/warm")) return null; var s = New(); Puff(s, 0, 0.8, 0.12, 600, "lowpass", 0.6, 1200); return s.Render(); }
        public static float[] Shiver() { if (SoundAsk.File("bath/shiver")) return null; var s = New(); for (int i = 0; i < 5; i++) Tone(s, 260 + (i % 2) * 40, i * 0.05, 0.04, 0.04, "square"); return s.Render(); }
        public static float[] Star(int i) { if (SoundAsk.File(i == 0 ? "sd_star1" : i == 1 ? "sd_star2" : "sd_star3", 0.6)) return null; var s = New(); Tone(s, 784 * Math.Pow(2, i * 4 / 12.0), 0, 0.35, 0.14, "triangle"); return s.Render(); }

        // (2026-12-24, the washing: one picked, the sponge on its way, the boop on its nose, a happy hum under the shampoo)
        public static float[] Pick() { if (SoundAsk.File("bath/pick")) return null; var s = New(); Tone(s, 660, 0, 0.1, 0.1, "triangle"); Tone(s, 988, 0.08, 0.2, 0.11, "triangle"); return s.Render(); }
        public static float[] Whoosh() { if (SoundAsk.File("bath/whoosh")) return null; var s = New(); Puff(s, 0, 0.3, 0.12, 700, "bandpass", 0.9, 2200); return s.Render(); }
        public static float[] Boop() { if (SoundAsk.File("bath/boop")) return null; var s = New(); Tone(s, 520, 0, 0.09, 0.14, "sine", 900); Tone(s, 1180, 0.07, 0.14, 0.07, "triangle", 1500); return s.Render(); }
        public static float[] Hum() { if (SoundAsk.File("bath/hum")) return null; var s = New(); int[] st = { 0, 4, 2, 5, 4 }; for (int i = 0; i < 5; i++) Tone(s, 392 * Math.Pow(2, st[i] / 12.0), i * 0.19, 0.2, 0.05, "sine"); return s.Render(); }

        // (the ones played often, as cached delegates: no closure made each time)
        public static readonly Func<float[]> SqueakF = Squeak, ScrubF = Scrub, SquirtF = Squirt, FizzF = Fizz, CleanF = Clean, GrumpF = Grump, GiggleF = Giggle,
            SplashF = Splash, RinseF = Rinse, BoingF = Boing, PlopF = Plop, TapF = Tap, WarmF = Warm, ShiverF = Shiver,
            PickF = Pick, WhooshF = Whoosh, BoopF = Boop, HumF = Hum;
        public static readonly Func<float[]>[] StarF = { () => Star(0), () => Star(1), () => Star(2) };
    }
}
