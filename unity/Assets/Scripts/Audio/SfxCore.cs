// src/audio/sfx.js, line by line: the app's ~95 effects and its one music track.
//
//   Play("tap")                      one-shot effect (delay ms, rate = speed and pitch together)
//   var h = Loop("reelLoop")         looping effect -> h.SetRate(r), h.SetVolume(v), h.Stop()
//   Music("theme")                   fades the track in (null = silence); Music(name, ms, power): a longer, eased fade
//
// Effects are kept loaded and restarted on each play, at most `budget` of them (8, or what the screen open asks for:
// SetBudget), the least recently played released first; "tap" and "whoosh" are loaded at the start and never released.
// "boxBell" has two players, round robin, so a fast repeat doesn't cut the last one short; every other effect has one,
// so a replay restarts it. A player keeps the rate it was last given: a Play without a rate plays at the rate of the
// previous one (expo-av's replayAsync only changes what it's given; the app relies on this nowhere, but it's what
// the app does). A second "tap" within 100 ms is dropped. Preload makes players one every 40 ms.
// Music: 0.3 x the track's gain (Velvet Map Study: 0.5) = 0.15; fades in over 1200 ms and out over 900 ms in 50 ms
// steps; the same track asked again keeps playing. Both switches (Settings) are kept in soundSettings.json on the
// device, `{"effects":true,"music":true}`, and nothing plays while the app is in the background.
// (2026-12-19, the user) "theme" is the menu's playlist: its songs one after the other (1, 2 ... 5, then 1 again), and
// MusicAway pauses it, faded out, where the menu's music isn't wanted, and plays it on from the same spot, faded in.
// Plain C#: the host (UnityAudio) gives it a player and the clock.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SquishSquad.Audio
{
    public sealed class SfxCore
    {
        // ---- the app's numbers (sfx.js) ----------------------------------------------------------------------------
        public const double TapGapMs = 100;
        public const double MusicVolume = 0.3;
        public static readonly IReadOnlyDictionary<string, double> TrackGain = new Dictionary<string, double> { { "theme", 0.5 } };
        public const double FadeInMs = 1200, FadeOutMs = 900, FadeStepMs = 50;
        public static readonly string[] Warm = { "tap", "whoosh" };
        public const int MaxLoaded = 8;
        public static readonly IReadOnlyDictionary<string, int> Voices = new Dictionary<string, int> { { "boxBell", 2 } };
        public const double PreloadGap = 40;
        public const string SettingsFileName = "soundSettings.json";

        public static double VolumeOf(string name) => MusicVolume * (TrackGain.TryGetValue(name, out var g) ? g : 1);

        /// <summary>A track that is a list of songs played in turn, round and round (the user, 2026-12-19: the menu's
        /// songs 1..5, "once we get to the last song, loop it all back"). Song 1 is the old theme, Velvet Map Study; the
        /// five are within 1 dB of each other (EBU R128: -12.4 .. -13.2 LUFS), so they share its gain.</summary>
        public static readonly IReadOnlyDictionary<string, string[]> Playlists = new Dictionary<string, string[]>
        {
            { "theme", new[] { "music/velvet_map_study.mp3", "music/main_menu_2.mp3", "music/main_menu_3.mp3", "music/main_menu_4.mp3", "music/main_menu_5.mp3" } },
        };
        /// <summary>The fades as the menu's music goes away and comes back (MusicAway): slower than a track's change.</summary>
        public const double AwayFadeOutMs = 1500, BackFadeInMs = 1500;
        /// <summary>How often a playlist's song is checked for its end.</summary>
        public const double SongCheckMs = 250;

        // ---- state ---------------------------------------------------------------------------------------------------
        readonly ISoundBackend _p;
        readonly JsTimers _t;
        readonly ISettingsFile _file;
        readonly IReadOnlyDictionary<string, string> _effects, _music;
        readonly Random _rnd = new Random();

        /// <summary>The made sounds (MadeFiles, 2026-12-28) kept loaded at once, apart from the app's effects' budget: a
        /// game's whole set (Open) and the shared ones. The least recently played go first.</summary>
        public const int MaxMade = 44;

        sealed class Entry
        {
            public string Name;
            public int[] Voices;   // 0: that player failed to load
            public int Next;
            public double Used;
            public MadeFile? Made;   // one of MadeFiles (its takes: Voices[i] plays take i % N)
            public double Vol;       // its players' volume as last set (made at 1)
        }

        sealed class Track
        {
            public string Name;
            public int Sound;
            public bool Stopped;
            public string[] Songs;   // a playlist's songs (null: one looping file)
        }

        public bool EffectsOn { get; private set; } = true;
        public bool MusicOn { get; private set; } = true;
        public bool Active { get; private set; } = true;
        public int Budget => _budget;

        readonly List<Entry> _players = new List<Entry>();   // in the order they were made (a JS Map's order)
        readonly List<LoopHandle> _loops = new List<LoopHandle>();
        Track _track;
        string _want;
        bool _away;                                          // the menu's music paused (MusicAway)
        readonly Dictionary<string, int> _song = new Dictionary<string, int>();   // a playlist's song now
        readonly Dictionary<int, double> _vol = new Dictionary<int, double>();    // each sound's volume as last set
        int _songTimer;
        readonly Dictionary<int, int> _fading = new Dictionary<int, int>();   // sound -> interval
        readonly List<Action<bool, bool>> _listeners = new List<Action<bool, bool>>();
        int _budget = MaxLoaded;
        double _lastTap;
        bool _modeSet;
        readonly List<string> _preloadQueue = new List<string>();
        int _preloading;   // the pump's timer, 0 = idle
        bool _pumping;

        public SfxCore(ISoundBackend player, JsTimers timers, ISettingsFile file, IReadOnlyDictionary<string, string> effects = null,
            IReadOnlyDictionary<string, string> music = null, bool active = true)
        {
            _p = player;
            _t = timers;
            _file = file;
            _effects = effects ?? SoundFiles.Effects;
            _music = music ?? SoundFiles.Music;
            Active = active;
        }

        /// <summary>The names Play knows (the app's EFFECTS).</summary>
        public bool Knows(string name) => name != null && (_effects.ContainsKey(name) || MadeFiles.All.ContainsKey(name));

        /// <summary>Effects loaded now (in the order they were made), for tests and the dev panel.</summary>
        public IEnumerable<string> Loaded => _players.Select(e => e.Name);

        /// <summary>The track playing (or fading in), null for none.</summary>
        public string Playing => _track?.Name;

        void SetMode()
        {
            if (_modeSet) return;
            _modeSet = true;
            _p.SetMode();
        }

        Entry Find(string name)
        {
            foreach (var e in _players) if (e.Name == name) return e;
            return null;
        }

        Entry GetEntry(string name)
        {
            if (!Knows(name)) return null;
            var e = Find(name);
            if (e == null)
            {
                SetMode();
                if (_effects.TryGetValue(name, out var file))
                {
                    int n = Voices.TryGetValue(name, out var v) ? v : 1;
                    var voices = new int[n];
                    for (int i = 0; i < n; i++) voices[i] = _p.Create(file, SoundInit.Effect());
                    e = new Entry { Name = name, Voices = voices, Next = 0, Used = 0, Vol = 1 };
                }
                else
                {
                    var m = MadeFiles.All[name];
                    var voices = new int[Math.Max(m.N, m.Voices)];
                    for (int i = 0; i < voices.Length; i++) voices[i] = _p.Create(m.File(name, i % m.N), SoundInit.Effect());
                    e = new Entry { Name = name, Voices = voices, Next = _rnd.Next(voices.Length), Used = 0, Made = m, Vol = 1 };
                }
                _players.Add(e);
                Evict(name);
            }
            e.Used = _t.Now;
            return e;
        }

        // Release the least recently played effects beyond the budget.
        void Evict(string keep)
        {
            int made = 0;
            foreach (var p in _players) if (p.Made != null) made++;
            EvictOf(false, _players.Count - made - _budget, keep);
            EvictOf(true, made - MaxMade, keep);
        }

        void EvictOf(bool made, int extra, string keep)
        {
            if (extra <= 0) return;
            var loaded = _players.Where(p => (p.Made != null) == made && p.Name != keep && Array.IndexOf(Warm, p.Name) < 0).ToList();
            foreach (var e in loaded.OrderBy(p => p.Used).Take(extra).ToList())
            {
                _players.Remove(e);
                foreach (var v in e.Voices) if (v != 0) _p.Unload(v);
            }
        }

        // ---- effects ---------------------------------------------------------------------------------------------------

        /// <summary>How many effects may stay loaded (0 or less = back to 8).</summary>
        public void SetBudget(int n)
        {
            _budget = n > 0 ? n : MaxLoaded;
            Evict(null);
        }

        void PumpPreload()
        {
            if (_preloadQueue.Count == 0)
            {
                _preloading = 0;
                _pumping = false;
                return;
            }
            var name = _preloadQueue[0];
            _preloadQueue.RemoveAt(0);
            if (EffectsOn && Find(name) == null) GetEntry(name);
            _pumping = true;
            _preloading = _t.SetTimeout(PumpPreload, PreloadGap);
        }

        /// <summary>Loads a screen's effects ahead of time, one every 40 ms.</summary>
        public void Preload(IEnumerable<string> names)
        {
            if (!EffectsOn) return;
            foreach (var n in names)
                if (Find(n) == null && !_preloadQueue.Contains(n)) _preloadQueue.Add(n);
            if (!_pumping) PumpPreload();
        }

        /// <summary>A part of the game opens: its own made sounds (every name that starts with `folder`, "bath/") loaded
        /// ahead, one every 40 ms.</summary>
        public void Open(string folder) => Preload(MadeFiles.In(folder));

        /// <summary>It closes: they're let go (the ones still sounding a moment too: its last tap is the shared "tap").</summary>
        public void Shut(string folder)
        {
            _preloadQueue.RemoveAll(n => n.StartsWith(folder, StringComparison.Ordinal));
            for (int i = _players.Count - 1; i >= 0; i--)
            {
                var e = _players[i];
                if (e.Made == null || !e.Name.StartsWith(folder, StringComparison.Ordinal)) continue;
                _players.RemoveAt(i);
                foreach (var v in e.Voices) if (v != 0) _p.Unload(v);
            }
        }

        /// <summary>Stops a play that Play returned (nothing when it has ended or its sound was let go).</summary>
        public void Stop(int voice) { if (voice != 0) _p.Pause(voice); }

        /// <summary>sfx.play(name, { delay, rate }): rate 0 / null = the player's rate as it is (a made one's: 1). vol: 0..1.
        /// Returns the player it plays on (0: none, or later).</summary>
        public int Play(string name, double delay = 0, double? rate = null, double vol = 1)
        {
            if (!EffectsOn || !Active) return 0;
            if (name == "tap" && delay == 0)
            {
                var now = _t.Now;
                if (now - _lastTap < TapGapMs) return 0;
                _lastTap = now;
            }
            if (delay != 0 && !double.IsNaN(delay)) { Later(name, delay, rate, vol); return 0; }
            return PlayNow(name, rate, vol);
        }

        // (apart, so that a play now makes no closure)
        void Later(string name, double delay, double? rate, double vol) => _t.SetTimeout(() => PlayNow(name, rate, vol), delay);

        int PlayNow(string name, double? rate, double vol)
        {
            var e = GetEntry(name);
            if (e == null) return 0;
            var voice = e.Voices[e.Next];
            // (several takes: the next is any but this one)
            e.Next = (e.Next + (e.Made is MadeFile m && m.N > 1 ? 1 + _rnd.Next(e.Voices.Length - 1) : 1)) % e.Voices.Length;
            if (voice == 0) return 0;
            if (vol != e.Vol) { e.Vol = vol; foreach (var v in e.Voices) if (v != 0) _p.SetVolume(v, vol); }
            _p.Replay(voice, rate.HasValue && rate.Value != 0 && !double.IsNaN(rate.Value) ? rate : e.Made != null ? 1 : (double?)null);
            return voice;
        }

        /// <summary>A looping effect, its own player (the reel's ticking, the unlock hold's hum, the wheel's whirl).</summary>
        public sealed class LoopHandle
        {
            readonly SfxCore _s;
            internal int Sound;
            internal bool Stopped;
            public double Volume { get; private set; }
            public double Rate { get; private set; }

            internal LoopHandle(SfxCore s, double volume, double rate)
            {
                _s = s;
                Volume = volume;
                Rate = rate;
            }

            public void SetRate(double r)
            {
                if (_s == null) return;
                Rate = r;
                if (Sound != 0) _s._p.SetRate(Sound, r);
            }

            public void SetVolume(double v)
            {
                if (_s == null) return;
                Volume = v;
                if (Sound != 0) _s._p.SetVolume(Sound, v);
            }

            public void Stop()
            {
                if (_s == null) return;
                Stopped = true;
                _s._loops.Remove(this);
                if (Sound != 0) _s._p.Unload(Sound);
            }
        }

        static readonly LoopHandle Silent = new LoopHandle(null, 0, 1);

        public LoopHandle Loop(string name, double volume = 1, double rate = 1)
        {
            if (!EffectsOn || !Knows(name)) return Silent;
            var h = new LoopHandle(this, volume, rate);
            SetMode();
            var s = _p.Create(_effects.TryGetValue(name, out var f) ? f : MadeFiles.All[name].File(name, 0), new SoundInit { ShouldPlay = Active, Looping = true, Volume = volume, Rate = rate });
            if (s != 0)
            {
                h.Sound = s;
                _loops.Add(h);
            }
            return h;
        }

        // ---- music -------------------------------------------------------------------------------------------------------

        // power 1: sfx.js's straight line; 2 and up: the volume follows progress^power (stays soft longer, then swells)
        void Fade(int sound, double from, double to, double ms, Action done, double power = 1)
        {
            if (_fading.TryGetValue(sound, out var prev)) _t.Clear(prev);
            int steps = Math.Max(1, (int)Math.Floor(ms / FadeStepMs + 0.5));
            int i = 0;
            _p.SetVolume(sound, from); _vol[sound] = from;
            int timer = 0;
            timer = _t.SetInterval(() =>
            {
                i++;
                double v = power == 1 ? from + ((to - from) * i) / steps : from + (to - from) * Math.Pow((double)i / steps, power);
                _p.SetVolume(sound, v); _vol[sound] = v;
                if (i >= steps)
                {
                    _t.Clear(timer);
                    _fading.Remove(sound);
                    done?.Invoke();
                }
            }, FadeStepMs);
            _fading[sound] = timer;
        }

        void StopTrack()
        {
            var tr = _track;
            _track = null;
            if (tr == null) return;
            tr.Stopped = true;
            if (tr.Sound == 0) return;
            int s = tr.Sound;
            // (from where it is: a track paused away is silent already)
            if (_away) { _p.Unload(s); _vol.Remove(s); return; }
            Fade(s, _vol.TryGetValue(s, out var v) ? v : VolumeOf(tr.Name), 0, FadeOutMs, () => { _p.Unload(s); _vol.Remove(s); });
        }

        void StartTrack(string name, double fadeInMs, double fadePower)
        {
            SetMode();
            var tr = new Track { Name = name, Songs = Playlists.TryGetValue(name, out var l) && l.Length > 0 ? l : null };
            _track = tr;
            int at = tr.Songs != null && _song.TryGetValue(name, out var n) ? n % tr.Songs.Length : 0;
            _song[name] = at;
            var file = tr.Songs != null ? tr.Songs[at] : _music[name];
            // (away: made paused and silent, it plays from its start when the menu's music comes back)
            var s = _p.Create(file, new SoundInit { ShouldPlay = Active && !_away, Looping = tr.Songs == null, Volume = 0, Rate = 1 });
            if (s == 0) return;
            if (tr.Stopped) { _p.Unload(s); return; }
            tr.Sound = s;
            _vol[s] = 0;
            if (_away) _p.Pause(s);
            else Fade(s, 0, VolumeOf(name), fadeInMs, null, fadePower);
            if (tr.Songs != null && _songTimer == 0 && _p is ISoundEnds) _songTimer = _t.SetInterval(NextSong, SongCheckMs);
        }

        // a playlist's song played to its end: the next one, from its start, at the track's volume (each song's own
        // start and end are the fade)
        void NextSong()
        {
            var tr = _track;
            if (tr == null || tr.Songs == null) { _t.Clear(_songTimer); _songTimer = 0; return; }
            if (tr.Sound == 0 || _away || !Active || !(_p is ISoundEnds e) || !e.Ended(tr.Sound)) return;
            _p.Unload(tr.Sound); _vol.Remove(tr.Sound);
            int at = (_song.TryGetValue(tr.Name, out var n) ? n + 1 : 1) % tr.Songs.Length;
            _song[tr.Name] = at;
            var s = _p.Create(tr.Songs[at], new SoundInit { ShouldPlay = true, Looping = false, Volume = VolumeOf(tr.Name), Rate = 1 });
            tr.Sound = s;
            if (s != 0) _vol[s] = VolumeOf(tr.Name);
        }

        /// <summary>The menu's music away (true: faded out over AwayFadeOutMs, then paused where it is) or back (false:
        /// played on from that spot, faded in over BackFadeInMs). The user, 2026-12-19: "when i go to a different screen
        /// that is not the main menu or the game park and the gamepark's minigames menus, i want the music to slowly fade
        /// away and once we go back to these menus we will play back the audio from the same spot that it finished with
        /// fading back in".</summary>
        public void MusicAway(bool away)
        {
            if (away == _away) return;
            _away = away;
            var tr = _track;
            if (tr == null || tr.Sound == 0) return;
            int s = tr.Sound;
            double now = _vol.TryGetValue(s, out var v) ? v : VolumeOf(tr.Name);
            if (away) Fade(s, now, 0, AwayFadeOutMs, () => { if (_away && _track == tr && tr.Sound == s) _p.Pause(s); });
            else
            {
                if (Active) _p.Play(s);
                Fade(s, now, VolumeOf(tr.Name), BackFadeInMs, null);
            }
        }

        /// <summary>Whether the menu's music is away now (MusicAway).</summary>
        public bool Away => _away;

        /// <summary>sfx.music(name): the track to play (null = none); the one playing keeps playing. A track that starts
        /// fades in over `fadeInMs` (sfx.js: 1200), its volume following progress^`fadePower` (sfx.js: 1, a straight line).</summary>
        public void Music(string name, double fadeInMs = FadeInMs, double fadePower = 1)
        {
            _want = name != null && _music.ContainsKey(name) ? name : null;
            if (_track != null && _track.Name == _want && MusicOn) return;
            StopTrack();
            if (_want != null && MusicOn) StartTrack(_want, fadeInMs, fadePower);
        }

        // ---- switches ----------------------------------------------------------------------------------------------------

        static string B(bool v) => v ? "true" : "false";

        /// <summary>The settings file's text, as JSON.stringify writes it.</summary>
        public static string SettingsJson(bool effects, bool music) => "{\"effects\":" + B(effects) + ",\"music\":" + B(music) + "}";

        void SaveSettings() => _file?.Write(SettingsJson(EffectsOn, MusicOn));

        void Notify()
        {
            foreach (var fn in _listeners.ToArray()) fn(EffectsOn, MusicOn);
        }

        public void SetEffectsOn(bool on)
        {
            EffectsOn = on;
            if (!on) foreach (var h in _loops.ToArray()) if (h.Sound != 0) _p.Pause(h.Sound);
            SaveSettings();
            Notify();
        }

        public void SetMusicOn(bool on)
        {
            MusicOn = on;
            if (!on) StopTrack();
            else if (_want != null) Music(_want);
            SaveSettings();
            Notify();
        }

        /// <summary>Settings' switches: fn(effects, music) now and on every change; returns the unsubscribe.</summary>
        public Action Subscribe(Action<bool, bool> fn)
        {
            _listeners.Add(fn);
            fn(EffectsOn, MusicOn);
            return () => _listeners.Remove(fn);
        }

        // JSON.parse(text) then `saved.effects !== false`: only a literal false turns a switch off; text that isn't a JSON
        // object (or null) keeps the defaults.
        static readonly Regex ObjectRx = new Regex(@"^\s*\{[\s\S]*\}\s*$");
        static bool? SavedFalse(string text, string key)
        {
            var m = Regex.Match(text, "\"" + key + "\"\\s*:\\s*(true|false|null|-?[0-9.eE+-]+|\"(?:[^\"\\\\]|\\\\.)*\"|\\{|\\[)");
            return m.Success && m.Groups[1].Value == "false";
        }

        /// <summary>The remembered switches, then "tap" and "whoosh" loaded.</summary>
        public void Init()
        {
            try
            {
                var text = _file?.Read();
                if (text != null && ObjectRx.IsMatch(text))
                {
                    EffectsOn = SavedFalse(text, "effects") != true;
                    MusicOn = SavedFalse(text, "music") != true;
                    Notify();
                    if (!MusicOn) StopTrack();
                }
            }
            catch (Exception)
            {
                // defaults
            }
            foreach (var n in Warm) GetEntry(n);
        }

        /// <summary>AppState: nothing plays while the app is in the background (music and loops pause, and resume).</summary>
        public void SetActive(bool active)
        {
            if (active == Active) return;
            Active = active;
            var sounds = new List<int>();
            if (_track != null && _track.Sound != 0 && !(_away && active && !_fading.ContainsKey(_track.Sound))) sounds.Add(_track.Sound);
            if (EffectsOn) foreach (var h in _loops) if (h.Sound != 0) sounds.Add(h.Sound);
            foreach (var s in sounds)
                if (active) _p.Play(s);
                else _p.Pause(s);
        }
    }
}
