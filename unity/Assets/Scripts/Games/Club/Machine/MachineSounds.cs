// Dance Machine's effects, made as the sketch makes them (prototypes/dance-machine/demo.html sfx and tone(): an
// oscillator through a lowpass, its gain up exponentially in 6 ms and down over its length, into the master gain of 0.6
// and Chrome's DynamicsCompressor) on WebSynth: a hit (a triangle at the lane's note: 880, 1175, 1319, 1568 Hz), a miss
// (a low sawtooth), FEVER (six rising triangles); and, not in the sketch, the result's stars (the other games'). The song
// itself is the sketch's synth rendered once (tools/unity/club-machine-test/song.mjs: Resources/Audio/club/machine/song.wav).
// Each returns its samples (mono, ChestSounds.Rate Hz). The hits are made once and kept (MachineScreen plays them the
// moment a button is pressed); pure C#.
using System;
using SquishSquad.Audio;

namespace SquishSquad.Games.Club.Machine
{
    public static class MachineSounds
    {
        static WebSynth New() => new WebSynth(ChestSounds.Rate, new Random(7)) { Compressor = true, OutGain = 1 };
        // tone(t, f, len, type, pk, lp): its gain .0001 -> pk by t + .006 -> .0001 by t + .006 + len, stopped at t + len + .05;
        // master .6
        static void Tone(WebSynth s, double t, double f, double len, string type, double pk, double lp) =>
            s.Tone(f, t, 0.006 + len, type, vol: pk * 0.6, a: 0.006, lp: lp, expAttack: true, decayEnd: 0.006 + len, stopPad: 0.05 - 0.006);   // (stopped at t + len + .05)

        static readonly double[] HitF = { 880, 1175, 1319, 1568 };
        public static float[] Hit(int lane) { var s = New(); Tone(s, 0, HitF[Math.Max(0, Math.Min(3, lane))], 0.09, "triangle", 0.1, 5000); return s.Render(); }
        public static float[] Miss() { var s = New(); Tone(s, 0, 150, 0.16, "sawtooth", 0.14, 500); return s.Render(); }
        public static float[] Fever() { var s = New(); for (int i = 0; i < 6; i++) Tone(s, i * 0.06, 600 + i * 180, 0.14, "triangle", 0.07, 6000); return s.Render(); }
        /// <summary>A result star (as Bubble Scrub's: a rising triangle).</summary>
        public static float[] Star(int i) { if (SoundAsk.File(i == 0 ? "sd_star1" : i == 1 ? "sd_star2" : "sd_star3", 0.6)) return null; var s = New(); Tone(s, 0, 784 * Math.Pow(2, i * 4 / 12.0), 0.35, "triangle", 0.2, 8000); return s.Render(); }

        public static readonly Func<float[]>[] HitF4 = { () => Hit(0), () => Hit(1), () => Hit(2), () => Hit(3) };
        public static readonly Func<float[]> MissF = Miss, FeverF = Fever;
        public static readonly Func<float[]>[] StarF = { () => Star(0), () => Star(1), () => Star(2) };
    }
}
