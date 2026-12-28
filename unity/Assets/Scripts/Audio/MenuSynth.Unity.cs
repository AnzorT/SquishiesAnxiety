// MenuSynth's playback in Unity (the renderer is MenuSynth.cs, plain C#).
using System.Collections.Generic;
using UnityEngine;

namespace SquishSquad.Audio
{
    public static partial class MenuSynth
    {
        // ---- playing them -------------------------------------------------------------------------------------------------
        /// <summary>The yard games' mute (the menu never shows it, so it's off).</summary>
        public static bool Muted
        {
            get => PlayerPrefs.GetInt("yardgames.v1.mute", 0) == 1;
            set => PlayerPrefs.SetInt("yardgames.v1.mute", value ? 1 : 0);
        }

        /// <summary>false: as the app (the menu's sounds play with Settings' "Sound effects" off). true: they follow it.</summary>
        public static bool FollowEffectsSwitch = false;

        static readonly Dictionary<string, AudioClip[]> Clips = new Dictionary<string, AudioClip[]>();
        static readonly Dictionary<string, int> Turn = new Dictionary<string, int>();
        static readonly List<AudioSource> Sources = new List<AudioSource>();

        /// <summary>intro.js tone(): a made-up tone (Tone), played now.</summary>
        public static void PlayTone(double f, double dur, string type, double vol) => Play(Tone(f, dur, type, vol));

        // the intro's sounds, rendered on a worker as the app starts (MenuSynth.cs Prebuild): its first squish of Mittens
        // used to wait 0.4 s for its triangle wave. (Its made-up tones, the peeks' and the logo's, go when it starts.)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void PrebuildIntro() { if (!MadeFiles.All.ContainsKey("intro/land")) Prebuild(Named("intro-")); }

        // ---- the intro's files (2026-12-28: Resources/Audio/intro/*): the tones above are what plays without them
        static readonly Dictionary<string, AudioClip> Files = new Dictionary<string, AudioClip>();
        static (string file, float pitch) FileOf(string name)
        {
            switch (name)
            {
                case "intro-land": return ("land", 1); case "intro-open": return ("open", 1); case "intro-press": return ("press", 1); case "intro-dawn": return ("dawn", 1);
                case "intro-squish0": return ("squish", 1); case "intro-squish1": return ("squish", 1.12f); case "intro-squish2": return ("squish", 1.24f);
                case "intro-chime0": case "intro-rest0": return ("chime1", 1); case "intro-chime1": case "intro-rest1": return ("chime2", 1);
                case "intro-chime2": case "intro-rest2": case "intro-start": return ("chime3", 1);
                default: return (null, 1);
            }
        }
        static AudioClip File(string f)
        {
            if (!Files.TryGetValue(f, out var c)) Files[f] = c = Resources.Load<AudioClip>("Audio/intro/" + f);
            if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            return c;
        }
        /// <summary>The intro starts: its files read ahead, in the background.</summary>
        public static void LoadIntro() { foreach (var n in MadeFiles.In("intro/")) File(n.Substring(6)); }

        /// <summary>menu.js sfx(n): plays YardGames.SFX[n] (unknown names: nothing, as the page's try / if).</summary>
        public static void Play(string name)
        {
            if (Muted || !Known(name)) return;
            if (FollowEffectsSwitch && !Sfx.EffectsOn) return;
            var host = UnityAudio.Instance;
            if (host == null) return;
            var (made, pitch) = FileOf(name);
            var clip = made != null ? File(made) : null;
            if (clip == null) pitch = 1;
            AudioClip[] clips = null;
            if (clip == null && !Clips.TryGetValue(name, out clips))
            {
                // built ahead if it was asked for (Prebuild), else rendered now
                var all = TakeBuilt(name) ?? RenderAll(name);
                clips = new AudioClip[all.Length];
                for (int v = 0; v < all.Length; v++)
                {
                    var s = all[v];
                    var c = AudioClip.Create("menu-" + name + "-" + v, s.Length, 1, Rate, false);
                    c.SetData(s, 0);
                    clips[v] = c;
                }
                Clips[name] = clips;
            }
            int turn = Turn.TryGetValue(name, out var t) ? t : 0;
            Turn[name] = turn + 1;
            // each play is its own source, as each Web Audio node graph is: overlapping plays sum
            AudioSource src = null;
            foreach (var a in Sources) if (a != null && !a.isPlaying) { src = a; break; }
            if (src == null)
            {
                src = host.gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0;
                Sources.Add(src);
            }
            src.clip = clip != null ? clip : clips[turn % clips.Length];
            src.volume = 1;
            src.pitch = pitch;
            src.Play();
        }
    }
}
