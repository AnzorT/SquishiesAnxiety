// Air Hockey's sounds, made as the sketch makes them (index.html's Web Audio synth: tones and filtered noise, nothing
// loaded, its master gain .55) on WebSynth, each kept as the stand-in for its file (SoundAsk, 2026-12-28: club/hockey/*), as Bubble Scrub's: the puck's clack off a mallet and thud off a rail (louder
// the faster), the goal horn and the crowd's cheer, the countdown's beeps, the win / loss jingle, the fans' excited
// rise, their yay and their sad sigh. Each returns its samples (mono, ChestSounds.Rate Hz); Snd.Synth plays them.
// Pure C#.
using System;
using SquishSquad.Audio;

namespace SquishSquad.Games.Club.Hockey
{
    public static class HockeySounds
    {
        const double Master = .55;
        static readonly Random Rr = new Random();
        static WebSynth New() { int seed; lock (Rr) seed = Rr.Next(); return new WebSynth(ChestSounds.Rate, new Random(seed)) { Compressor = false, OutGain = Master }; }
        static double Rand() { lock (Rr) return Rr.NextDouble(); }
        // tone(f0, f1, dur, type, vol, t0, lp): up to vol in 8 ms, down by dur, the pitch ramped f0 -> f1
        static void Tone(WebSynth s, double f0, double f1, double dur, string type, double vol, double t0 = 0, double lp = 0) =>
            s.Tone(f0, t0, dur, type, to: f1, slide: dur, vol: vol, a: .008, lp: lp);
        // noise(dur, type, f, q, vol, t0, swell): white noise through the filter, up in 4 ms (a swell: dur x .4), down by dur
        static void Noise(WebSynth s, double dur, string ft, double f, double q, double vol, double t0 = 0, bool swell = false) =>
            s.Noise(t0, dur, ft, f, 0, q, vol, swell ? dur * .4 : .004);

        /// <summary>The puck off a mallet (v: the speed into it, px/s).</summary>
        public static float[] Clack(double v)
        { if (SoundAsk.File("club/hockey/clack", 0.2 + 0.8 * Math.Min(1, v / 1050))) return null;
            var s = New(); v = Math.Min(1, v / 900 + .15);
            Tone(s, 1500, 800, .07, "sine", .35 * v); Tone(s, 2400, 1800, .03, "square", .08 * v); Noise(s, .04, "highpass", 3500, 1, .25 * v);
            return s.Render();
        }
        /// <summary>The puck off a rail.</summary>
        public static float[] Thud(double v)
        { if (SoundAsk.File("club/hockey/thud", 0.2 + 0.8 * Math.Min(1, v / 850))) return null;
            var s = New(); v = Math.Min(1, v / 700 + .15);
            Tone(s, 180, 55, .14, "sine", .6 * v); Noise(s, .07, "lowpass", 500, 1, .35 * v);
            return s.Render();
        }
        public static float[] Horn()
        { if (SoundAsk.File("club/hockey/horn")) return null;
            var s = New();
            Tone(s, 220, 215, .55, "sawtooth", .28, 0, 1100); Tone(s, 277, 272, .55, "sawtooth", .22, 0, 1100);
            Tone(s, 220, 210, .6, "sawtooth", .28, .7, 1100); Tone(s, 277, 268, .6, "sawtooth", .22, .7, 1100);
            return s.Render();
        }
        public static float[] Cheer()
        { if (SoundAsk.File("club/hockey/cheer")) return null;
            var s = New();
            Noise(s, 1.5, "bandpass", 1400, .6, .5, .1, true); Noise(s, 1.5, "bandpass", 2600, 1.2, .25, .2, true);
            for (int i = 0; i < 6; i++) Tone(s, 700 + Rand() * 500, 900 + Rand() * 400, .18, "triangle", .06, .3 + i * .15);
            return s.Render();
        }
        public static float[] Beep(double f, double d) { if (SoundAsk.File(f < 800 ? "club/hockey/beepLow" : "club/hockey/beepHigh")) return null; var s = New(); Tone(s, f, f, d, "sine", .3); return s.Render(); }
        public static float[] Jingle(bool win)
        { if (SoundAsk.File(win ? "club/hockey/win" : "club/hockey/lose")) return null;
            var s = New(); double[] n = win ? new double[] { 523, 659, 784, 1047 } : new double[] { 392, 349, 311, 262 };
            for (int i = 0; i < 4; i++) Tone(s, n[i], n[i] * .99, .28, "triangle", .3, i * .17);
            return s.Render();
        }
        // the fans (crowdSnd)
        public static float[] Excited() { if (SoundAsk.File("club/hockey/excited")) return null; var s = New(); Tone(s, 300, 620, .55, "sine", .07); Tone(s, 450, 930, .55, "triangle", .035, .04); return s.Render(); }
        public static float[] Yay()
        { if (SoundAsk.File("club/hockey/yay")) return null;
            var s = New(); Noise(s, .9, "bandpass", 1900, .8, .13, 0, true);
            for (int i = 0; i < 4; i++) Tone(s, 800 + Rand() * 400, 1100 + Rand() * 400, .14, "triangle", .035, .1 + i * .12);
            return s.Render();
        }
        public static float[] Sad() { if (SoundAsk.File("club/hockey/sad")) return null; var s = New(); Tone(s, 520, 330, .7, "sine", .08); Tone(s, 400, 250, .8, "triangle", .05, .06); return s.Render(); }
        public static float[] Tap() { if (SoundAsk.File("tap")) return null; var s = New(); Tone(s, 720, 980, .06, "triangle", .1); return s.Render(); }

        // (the ones played without an argument, as cached delegates: no closure made each time)
        public static readonly Func<float[]> HornF = Horn, CheerF = Cheer, ExcitedF = Excited, YayF = Yay, SadF = Sad, TapF = Tap,
            Beep660 = () => Beep(660, .18), Beep990 = () => Beep(990, .35), WinF = () => Jingle(true), LoseF = () => Jingle(false);
    }
}
