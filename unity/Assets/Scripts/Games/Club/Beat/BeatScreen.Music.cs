// Drop the Beat's music on Unity's audio clock (the sketch's music.js, its sounds rendered offline by its own synth:
// tools/unity/club-beat-test/render-audio.mjs -> Resources/Audio/club/beat/*.wav): a song is its cues (BeatRules.Cues)
// each scheduled on its own AudioSource (PlayScheduled, from 0.35 s after PLAY: the clips, each ringing on under the next
// as the sketch's; the boom on a joined drop; the record stopping before a clash, its low-pass closing over the clip
// before, as music.js rough; the crash at the end). The song's time is the audio clock's (smoothed between its steps,
// never backwards), so the lights and the dances go by what's heard. A tapped card's preview: its two best bars, twice.
// The sound orb mutes it (the clock runs on); the app's music switch off: silent too.
using System;
using System.Collections.Generic;
using SquishSquad.Audio;
using UnityEngine;

namespace SquishSquad.Games.Club.Beat
{
    public sealed partial class BeatScreen
    {
        BeatMusic _music;

        sealed class BeatMusic : IBeatMusic
        {
            // (the clips on a child of their own, the song's bus: its low-pass filters them all, not the effects)
            const int Voices = 20, ClipVoices = 12;
            const float PreviewVol = 0.89f;
            readonly AudioSource[] _src = new AudioSource[Voices];
            readonly AudioLowPassFilter _lp;
            readonly AudioSource _pv1, _pv2;
            readonly AudioClip[] _clips;
            readonly AudioClip _boom, _rough, _end;
            readonly List<AudioClip> _all = new List<AudioClip>();
            double _start = double.NaN;
            bool _muted, _wasSilent;
            // the rough transitions' windows (song time: the low-pass closing over the clips up to the clash)
            readonly List<double> _roughAt = new List<double>();
            double _fadeAt = -1, _fadeLen;

            public BeatMusic(BeatScreen s)
            {
                var go = s.gameObject;
                var bus = new GameObject("drop the beat song");
                bus.transform.SetParent(s.transform, false);
                for (int i = 0; i < Voices; i++)
                {
                    var a = (i < ClipVoices ? bus : go).AddComponent<AudioSource>(); a.playOnAwake = false; a.loop = false; a.volume = 1;
                    _src[i] = a;
                }
                _lp = bus.AddComponent<AudioLowPassFilter>(); _lp.cutoffFrequency = 20000; _lp.enabled = false;
                _pv1 = go.AddComponent<AudioSource>(); _pv1.playOnAwake = false;
                _pv2 = go.AddComponent<AudioSource>(); _pv2.playOnAwake = false;
                _clips = new AudioClip[BeatRules.Tracks.Length];
                for (int t = 0; t < _clips.Length; t++) _clips[t] = Load(BeatRules.Tracks[t].Id);
                _boom = Load("boom"); _rough = Load("rough"); _end = Load("end");
            }
            AudioClip Load(string name)
            {
                var c = Resources.Load<AudioClip>("Audio/club/beat/" + name);
                if (c == null) return null;
                if (c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
                _all.Add(c);
                return c;
            }
            static bool Ok(AudioClip c) => c != null && c.loadState == AudioDataLoadState.Loaded;

            // AudioSettings.dspTime moves a buffer at a time: smoothed with the real clock between its steps, never backwards
            double _last = double.NegativeInfinity, _lastDsp = -1, _rtAtDsp;
            double Dsp()
            {
                double dsp = AudioSettings.dspTime, rt = Time.realtimeSinceStartupAsDouble;
                if (dsp != _lastDsp) { _lastDsp = dsp; _rtAtDsp = rt; }
                double est = dsp + Math.Min(0.1, rt - _rtAtDsp);
                if (est < _last) est = _last;
                _last = est;
                return est;
            }

            bool Silent => _muted || !Sfx.MusicOn;
            public bool Muted { get => Silent; set { _muted = value; Volumes(); if (Silent) StopPreview(); } }

            public void Start(BeatPlan plan)
            {
                Stop();
                _start = Dsp() + 0.35;
                _roughAt.Clear();
                int vc = 0, vf = ClipVoices;
                foreach (var c in BeatRules.Cues(plan))
                {
                    bool isClip = c.Kind == BeatRules.CueKind.Clip;
                    AudioClip clip = isClip ? _clips[c.Track] : c.Kind == BeatRules.CueKind.Boom ? _boom : c.Kind == BeatRules.CueKind.Rough ? _rough : _end;
                    if (c.Kind == BeatRules.CueKind.Rough) _roughAt.Add(c.T + 0.33);
                    if (!Ok(clip) || (isClip ? vc >= ClipVoices : vf >= Voices)) continue;
                    var a = _src[isClip ? vc++ : vf++];
                    a.clip = clip; a.time = 0; a.volume = Silent ? 0 : 1;
                    a.PlayScheduled(_start + Math.Max(0, c.T));
                }
                _wasSilent = Silent;
            }
            public double SongTime => double.IsNaN(_start) ? double.NaN : Dsp() - _start;

            public void FadeOut(double s)
            {
                StopPreview();
                if (double.IsNaN(_start)) return;
                _fadeAt = Dsp(); _fadeLen = Math.Max(0.05, s);
            }
            void Stop()
            {
                for (int i = 0; i < Voices; i++) { _src[i].Stop(); _src[i].clip = null; }
                _lp.enabled = false;
                _start = double.NaN; _fadeAt = -1;
            }

            double _pvEnd = -1;
            public void Preview(int track)
            {
                StopPreview();
                if (Silent || track < 0 || track >= _clips.Length || !Ok(_clips[track])) return;
                var (from, len) = BeatRules.Preview(track);
                double at = Dsp() + 0.03;
                foreach (var (a, t0) in new[] { (_pv1, at), (_pv2, at + len) })
                {
                    a.clip = _clips[track]; a.volume = PreviewVol; a.time = (float)from;
                    a.PlayScheduled(t0); a.SetScheduledEndTime(t0 + len);
                }
                _pvEnd = at + 2 * len;
            }
            double _pvFadeAt = -1;
            public void StopPreview()
            {
                if (_pv1.isPlaying || _pv2.isPlaying) _pvFadeAt = Dsp();   // (a 0.06 s fade, as the sketch's)
                else { _pv1.Stop(); _pv2.Stop(); }
            }

            /// <summary>Each frame: the fades, the low-pass of a rough transition, the switch.</summary>
            public void Step()
            {
                double now = Dsp();
                if (_pvFadeAt >= 0)
                {
                    double f = 1 - (now - _pvFadeAt) / 0.06;
                    if (f <= 0) { _pv1.Stop(); _pv2.Stop(); _pvFadeAt = -1; _pv1.volume = _pv2.volume = PreviewVol; }
                    else _pv1.volume = _pv2.volume = (float)(PreviewVol * f);
                }
                if (double.IsNaN(_start)) return;
                if (Silent != _wasSilent) { _wasSilent = Silent; Volumes(); }
                if (_fadeAt >= 0)
                {
                    double f = 1 - (now - _fadeAt) / _fadeLen;
                    if (f <= 0) { Stop(); return; }
                    float vol = Silent ? 0 : (float)f;
                    for (int i = 0; i < Voices; i++) _src[i].volume = vol;
                }
                // music.js rough: the filter from 20 kHz down to 300 Hz over the 0.3 s before the clash (exponential), open again on it
                double t = now - _start, cut = -1;
                foreach (var tb in _roughAt) if (t >= tb - 0.33 && t < tb) { double u = Math.Min(1, (t - (tb - 0.33)) / 0.30); cut = 20000 * Math.Pow(300.0 / 20000, u); }
                if (cut > 0) { _lp.enabled = true; _lp.cutoffFrequency = (float)cut; }
                else if (_lp.enabled) _lp.enabled = false;
            }
            void Volumes()
            {
                float v = Silent ? 0 : 1;
                for (int i = 0; i < Voices; i++) _src[i].volume = v;
            }

            public void Dispose()
            {
                Stop(); _pv1.Stop(); _pv2.Stop(); _pv1.clip = _pv2.clip = null;
                foreach (var c in _all) if (c != null) Resources.UnloadAsset(c);
                _all.Clear();
            }
        }
    }
}
