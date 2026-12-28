// The house's sounds (2026-12-28; the files: tools/sound-gen/game.mjs house/* and amb/*). The rules (HouseCreatures) don't
// know of them: this looks at the squad once a frame and starts and stops what's heard, a room's quiet ambience, the shower,
// the toothbrush, the snoring, the robot vacuum, a bite now and then, the picked friend's steps, a need falling low or
// filled. What's a tap's (a piece put down, painted, turned; a locked room) the rules say through HouseCreatures.Sound.
// Nothing is allocated a frame, and nothing plays while a game, the map's trip or the Catalog is over the house (Hush).
using System;
using System.Collections.Generic;
using SquishSquad.Audio;

namespace SquishSquad.House
{
    public sealed class HouseSfx
    {
        const double StepMs = 330, BiteMs = 950, NeedMs = 1000;
        readonly HouseCreatures _sim;
        // the loops: one player each, whoever and however many do it
        sealed class Held { public string Name; public double Vol; public ISndLoop On; }
        readonly Held _shower = new Held { Name = "house/shower", Vol = 0.8 }, _brush = new Held { Name = "house/brush", Vol = 0.8 },
            _snore = new Held { Name = "house/snore", Vol = 0.7 }, _vac = new Held { Name = "house/vacLoop", Vol = 0.8 };
        ISndLoop _amb; string _ambName;
        string _room; double _stepAt, _biteAt, _needAt = -1;
        readonly Dictionary<string, double[]> _needs = new Dictionary<string, double[]>();   // (a friend's h, c, e as last looked at)
        readonly HashSet<string> _yawned = new HashSet<string>();
        static readonly string[] Kinds = { "h", "c", "e" };

        public HouseSfx(HouseCreatures sim) { _sim = sim; sim.Sound = n => Snd.Play(n); }

        /// <summary>A room's ambience (null: none; the movie room has its show).</summary>
        static string AmbOf(string room)
        {
            switch (room)
            {
                case "kitchen": return "amb/kitchen";
                case "bathroom": return "amb/bathroom";
                case "bedroom": return "amb/bedroom";
                case "backyard": return "amb/yard";
                case "beach": return "amb/beach";
                case "dance": return "amb/club";
                case "movie": return null;
                default: return "amb/house";
            }
        }

        static void Keep(Held h, bool on)
        {
            if (on == (h.On != null)) return;
            if (on) h.On = Snd.Loop(h.Name, h.Vol); else { h.On.Stop(); h.On = null; }
        }

        /// <summary>Every loop stopped (something's over the house; it closed). They start again with the next Update.</summary>
        public void Hush()
        {
            Keep(_shower, false); Keep(_brush, false); Keep(_snore, false); Keep(_vac, false);
            _amb?.Stop(); _amb = null; _ambName = null;
        }

        /// <summary>Once a frame, the house in front. still: its creatures stand (the Catalog or the map covers the room).</summary>
        public void Update(double now, bool still)
        {
            string room = _sim.S.Cur;
            if (room != _room) { if (_room != null) Snd.Play("house/roomEnter"); _room = room; }
            string amb = AmbOf(room);
            if (amb != _ambName) { _amb?.Stop(); _ambName = amb; _amb = amb == null ? null : Snd.Loop(amb, 1); }

            bool shower = false, brush = false, snore = false, eat = false, step = false;
            if (!still && !_sim.Edit)
                for (int i = 0; i < _sim.Vis.Count; i++)
                {
                    var c = _sim.Vis[i];
                    if (c.Moving) { if (_sim.Sel == c.Id) step = true; continue; }
                    string m = c.Mode, rm = c.RoomMove;
                    if (m == "shower" || rm == "shower") shower = true;
                    else if (m == "brush" || rm == "brush") brush = true;
                    else if (m == "nap" || rm == "sleep" || rm == "liein") snore = true;
                    else if (m == "eat" || m == "dine") eat = true;
                    if (c.NeedMove == "idle_yawn" || rm == "idle_yawn") { if (_yawned.Add(c.Key)) Snd.Play("house/yawn"); }
                    else _yawned.Remove(c.Key);
                }
            Keep(_shower, shower); Keep(_brush, brush); Keep(_snore, snore);
            if (step && now >= _stepAt) { _stepAt = now + StepMs; Snd.Play("house/step"); }
            if (eat && now >= _biteAt) { _biteAt = now + BiteMs; Snd.Play("house/eat"); }

            bool vac = _sim.Vacs.Count > 0 && !still;
            if (vac != (_vac.On != null))
            {
                if (vac) Snd.Play("house/vacOut"); else if (!still) Snd.Play("house/vacDock");
                Keep(_vac, vac);
            }
            if (now >= _needAt) { bool first = _needAt < 0; _needAt = now + NeedMs; Needs(first); }
        }

        void Needs(bool first)
        {
            bool low = false, full = false;
            for (int i = 0; i < _sim.Cs.Count; i++)
            {
                var c = _sim.Cs[i];
                if (c.N == null) continue;
                if (!_needs.TryGetValue(c.Key, out var was)) { was = new double[Kinds.Length]; for (int k = 0; k < Kinds.Length; k++) was[k] = -1; _needs[c.Key] = was; }
                for (int k = 0; k < Kinds.Length; k++)
                {
                    if (!c.N.TryGetValue(Kinds[k], out var v)) { was[k] = -1; continue; }
                    if (was[k] >= HouseNeeds.Low && v < HouseNeeds.Low) low = true;
                    if (was[k] >= 0 && was[k] < 99 && v >= 99) full = true;
                    was[k] = v;
                }
            }
            if (first) return;
            if (full) Snd.Play("house/needFilled"); else if (low) Snd.Play("house/needAlert");
        }
    }
}
