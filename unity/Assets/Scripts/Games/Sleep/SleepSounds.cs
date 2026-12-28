// Shh! Sleepover's sounds, made as the prototype makes them (view.js snd: Web Audio tones and filtered noise, nothing
// loaded) on WebSynth: the footsteps that get louder as she comes (you play by ear), the cat's paws and meow, the handle's
// creak, the door, the hall clock's chime, the alarm clock, the pillows' thumps, and the little tunes for a perfect, a
// close one and a catch. Each returns the sound's samples (mono, ChestSounds.Rate Hz); Snd.Synth plays them (the
// effects switch included). The prototype's stereo pan is left out (mono). Pure C#.
using System;
using SquishSquad.Audio;

namespace SquishSquad.Games.Sleep
{
    public static class SleepSounds
    {
        static readonly Random R = new Random();
        static WebSynth New() { int seed; lock (R) seed = R.Next(); return new WebSynth(ChestSounds.Rate, new Random(seed)) { Compressor = false, OutGain = 1 }; }
        static double Rand() { lock (R) return R.NextDouble(); }
        // view.js tone(f, t, d, v, type, f2): up to v in 6 ms, down by d; puff(t, d, v, freq, type, qv): noise through a filter
        static void Tone(WebSynth s, double f, double t, double d, double v, string type = "sine", double f2 = 0) => s.Tone(f, t, d + 0.006, type, to: f2, slide: d, vol: v, a: 0.006);
        static void Puff(WebSynth s, double t, double d, double v, double freq, string type = "lowpass", double q = 0.7) => s.Noise(t, d + 0.004, type, freq, 0, q, v, 0.004);

        public static float[] Thump(double v) { var s = New(); Puff(s, 0, 0.13, 0.34 * v, 620); Tone(s, 150, 0, 0.1, 0.16 * v, "sine", 70); return s.Render(); }
        public static float[] Whoosh() { var s = New(); s.Noise(0, 0.17, "bandpass", 500, 1700, 1.2, 0.09, 0.05); return s.Render(); }
        public static float[] Heart() { var s = New(); Tone(s, 62, 0, 0.12, 0.3, "sine", 44); Tone(s, 58, 0.15, 0.12, 0.22, "sine", 40); return s.Render(); }
        public static float[] Rustle() { var s = New(); for (int i = 0; i < 3; i++) Puff(s, i * 0.06, 0.07, 0.07, 2600, "bandpass", 0.8); return s.Render(); }
        public static float[] Giggle() { var s = New(); double b = 620 + Rand() * 500; for (int i = 0; i < 3; i++) Tone(s, b * (1 + i * 0.09), i * 0.07, 0.06, 0.05, "triangle", b * 1.3); return s.Render(); }
        /// <summary>A footstep: louder the nearer (0..1); slippers nearly silent; now and then a floorboard's creak.</summary>
        public static float[] Step(double near, bool soft)
        {
            var s = New(); double v = soft ? 0.02 : 0.12 + 0.3 * near;
            Tone(s, 84, 0, 0.16, v * 1.3, "sine", 48); Puff(s, 0, 0.1, v, 260);
            if (!soft && Rand() < 0.35) { double f = 420 + Rand() * 200; Tone(s, f, 0.05, 0.18, 0.025, "sawtooth", f * 0.8); }
            return s.Render();
        }
        public static float[] Paw() { var s = New(); Puff(s, 0, 0.035, 0.09, 1500, "bandpass", 1.5); return s.Render(); }
        public static float[] Meow()
        {
            var s = New();
            s.Tone(520, 0, 0.14, "sawtooth", to: 760, slide: 0.12, vol: 0.07, a: 0.03, lp: 1500);
            s.Tone(760, 0.12, 0.32, "sawtooth", to: 430, slide: 0.3, vol: 0.06, a: 0.01, lp: 1400);
            return s.Render();
        }
        /// <summary>The handle turning: two clicks and a creak.</summary>
        public static float[] Handle()
        {
            var s = New();
            for (int i = 0; i < 2; i++) Puff(s, i * 0.09, 0.04, 0.3, 2400, "bandpass", 3);
            s.Tone(190, 0, 0.36, "sawtooth", to: 330, slide: 0.34, vol: 0.05, a: 0.02, lp: 900);
            return s.Render();
        }
        public static float[] Open() { var s = New(); Puff(s, 0, 0.22, 0.2, 700); Tone(s, 240, 0, 0.3, 0.06, "sawtooth", 340); return s.Render(); }
        public static float[] Shut() { var s = New(); Puff(s, 0, 0.12, 0.35, 420); Tone(s, 110, 0, 0.16, 0.2, "sine", 60); return s.Render(); }
        public static float[] Chime() { var s = New(); for (int i = 0; i < 3; i++) { Tone(s, 330, i * 0.62, 1.1, 0.13); Tone(s, 826, i * 0.62, 0.7, 0.04); } return s.Render(); }
        /// <summary>One burst of the alarm clock's ring (played every 260 ms while it rings).</summary>
        public static float[] Ring() { var s = New(); for (int i = 0; i < 4; i++) Tone(s, i % 2 == 1 ? 1860 : 1580, i * 0.055, 0.05, 0.07, "square"); return s.Render(); }
        public static float[] Click() { var s = New(); Puff(s, 0, 0.03, 0.3, 3200, "bandpass", 2); return s.Render(); }
        public static float[] Tick(int n) { var s = New(); Tone(s, 520 * Math.Pow(2, n / 6.0), 0, 0.1, 0.07, "triangle"); return s.Render(); }
        public static float[] Good(int n)
        {
            var s = New(); int[] st = { 0, 4, 7, 12 };
            for (int i = 0; i < Math.Min(n, 4); i++) Tone(s, 660 * Math.Pow(2, st[i] / 12.0), i * 0.07, 0.22, 0.12, "triangle");
            return s.Render();
        }
        public static float[] Safe() { var s = New(); Tone(s, 520, 0, 0.16, 0.07, "triangle", 480); return s.Render(); }
        public static float[] Bad() { var s = New(); int[] st = { 0, -3, -8 }; for (int i = 0; i < 3; i++) Tone(s, 392 * Math.Pow(2, st[i] / 12.0), i * 0.16, 0.3, 0.16, "sawtooth"); return s.Render(); }
        public static float[] Lights(bool up) { var s = New(); Puff(s, 0, 0.025, 0.22, up ? 2800 : 1800, "bandpass", 2); return s.Render(); }
        public static float[] Tap() { var s = New(); Tone(s, 720, 0, 0.06, 0.1, "triangle", 980); return s.Render(); }
        public static float[] Star(int i) { var s = New(); Tone(s, 784 * Math.Pow(2, i * 4 / 12.0), 0, 0.35, 0.14, "triangle"); return s.Render(); }
        // the party of one: a pillow-guitar's strum, a dance's little tune, a slow waltz, a clap
        static readonly int[] Chord = { 0, 0, 5, 5, 7, 0 }, Hop = { 0, 4, 7, 12, 9, 7 }, Slow = { 0, 7, 7, 5, 9, 9, 7, 11, 12 };
        public static float[] Strum(int n)
        {
            var s = New(); double b = 196 * Math.Pow(2, Chord[n % Chord.Length] / 12.0); int[] st = { 0, 7, 12, 16 };
            for (int i = 0; i < 4; i++) s.Tone(b * Math.Pow(2, st[i] / 12.0), i * 0.014, 0.26, "sawtooth", to: 0, slide: 0, vol: 0.035, a: 0.004, lp: 1500);
            return s.Render();
        }
        public static float[] Tune(int n) { var s = New(); double f = 523 * Math.Pow(2, Hop[n % Hop.Length] / 12.0); Tone(s, f, 0, 0.16, 0.08, "triangle"); Tone(s, f / 2, 0, 0.1, 0.05); Puff(s, 0.2, 0.04, 0.05, 3000, "bandpass", 1); return s.Render(); }
        public static float[] Waltz(int n) { var s = New(); Tone(s, 392 * Math.Pow(2, Slow[n % Slow.Length] / 12.0), 0, 0.36, n % 3 == 0 ? 0.09 : 0.055, "sine"); return s.Render(); }
        public static float[] Clap() { var s = New(); Puff(s, 0, 0.05, 0.2, 1500, "bandpass", 1.2); return s.Render(); }
        public static float[] Coins() { var s = New(); for (int i = 0; i < 5; i++) Tone(s, 1320 + i * 110, i * 0.06, 0.12, 0.06, "triangle", 1760 + i * 110); return s.Render(); }
    }
}
