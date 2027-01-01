// The game code's door to the sound and haptics, with no UnityEngine in it, so the test harnesses (tools/unity/*-test)
// compile the game files as they are (there the calls do nothing). In the app, Sfx wires it at start-up
// (Sfx.Wire, before the first scene loads): Snd.Play is Sfx.Play, Snd.Tap() etc. are squishdoku/game.js makeHaptics.
using System;
using System.Collections.Generic;

namespace SquishSquad.Audio
{
    public interface ISndLoop
    {
        void SetRate(double r);
        void SetVolume(double v);
        void Stop();
    }

    public static class Snd
    {
        public static Action<string, double, double?, double> PlayFn;
        public static Action<string> OpenFn, ShutFn;
        public static Func<string, double, double, ISndLoop> LoopFn;
        public static Action<IEnumerable<string>> PreloadFn;
        /// <summary>Plays a made-up sound: `render` (run off the main thread) makes its samples (mono,
        /// ChestSounds.Rate Hz; null: nothing); the handle stops it.</summary>
        public static Func<Func<float[]>, ISndLoop> SynthFn;
        public static Action<int> BudgetFn;
        /// <summary>"tap", "place", "wrong", "win", "tick", "light", "medium", "heavy", "success", "warning", "error", "selection".</summary>
        public static Action<string> HapticFn;

        /// <summary>The game's haptics switch (the profile's; Squish Time's own Vibration switch sets it too).</summary>
        public static bool HapticsOn = true;

        public static void Play(string name, double delay = 0, double? rate = null, double vol = 1) => PlayFn?.Invoke(name, delay, rate, vol);
        /// <summary>A part of the game opens / closes: its own sounds ("bath/": MadeFiles) loaded ahead / let go.</summary>
        public static void Open(string folder) => OpenFn?.Invoke(folder);
        public static void Shut(string folder) => ShutFn?.Invoke(folder);
        public static ISndLoop Loop(string name, double volume = 1, double rate = 1) => LoopFn?.Invoke(name, volume, rate);
        public static void Preload(IEnumerable<string> names) => PreloadFn?.Invoke(names);
        /// <summary>A made-up sound (Audio/ChestSounds.cs): its files when it names any (SoundAsk), else synthesized; with Settings' "Sound effects" switch; null where none
        /// plays (the tests, the switch off).</summary>
        public static ISndLoop Synth(Func<float[]> render) => SynthFn?.Invoke(render);
        /// <summary>A screen's sound budget on open; 0 on its close (the app's setBudget(null)).</summary>
        public static void Budget(int n) => BudgetFn?.Invoke(n);

        public static void Haptic(string kind)
        {
            if (HapticsOn) HapticFn?.Invoke(kind);
        }

        public static void Tap() => Haptic("tap");
        public static void Place() => Haptic("place");
        public static void Wrong() => Haptic("wrong");
        public static void Win() => Haptic("win");
        public static void Tick() => Haptic("tick");
    }
}
