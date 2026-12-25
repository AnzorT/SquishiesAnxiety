// Gathering the squad (2026-12-22, the user: choose who lives in the house, up to 30, and "teleport the characters to
// some area on the map", most of them or all of them in one room). The house's squad was the player's first 4 creatures,
// each in the room it was last in. From the first gathering on it's the player's own list, the save's `crew` (creature
// keys, in the order they moved in): Gather moves creatures to a room, those not living here yet moving in, and MoveOut
// takes them out (still owned, their needs kept in the save). A save without `crew` loads as before.
// Who's drawn on a live rig in a full room is the view's business (View/HouseSquadView: Crowd below picks them).
// Plain C# (tools/unity/house-test `gather` checks it).
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public sealed partial class HouseSave
    {
        /// <summary>How many creatures can live in the house.</summary>
        public const int MaxSquad = 30;
        /// <summary>The save's key for who lives here.</summary>
        public const string CrewKey = "crew";

        /// <summary>The player's own list of who lives here, from the loaded save (null: none chosen yet); only the ones
        /// that are out and, the player's own only (OwnedOnly), owned.</summary>
        List<int> CrewIds(IList<int> owned)
        {
            if (!(Loaded?[CrewKey] is List<object> l)) return null;
            var ids = new List<int>(); var seen = new HashSet<string>();
            foreach (var o in l)
            {
                if (!(o is string k) || !seen.Add(k) || ids.Count >= MaxSquad) continue;
                int i = D.Roster.FindIndex(c => c.Str("key") == k && c.Truthy("art"));
                if (i >= 0 && (KeyIsOut == null || KeyIsOut(k)) && (!OwnedOnly || owned == null || owned.Contains(i))) ids.Add(i);
            }
            return ids.Count > 0 ? ids : null;
        }

        /// <summary>A creature's needs as the save has them, else the ones slot `i` starts with (h, c, e).</summary>
        double[] NeedsFor(string key, int i)
        {
            var n = (double[])SEEDN[i % SEEDN.Length].Clone();
            if (H.Obj("needs")?[key] is JObj nv) for (int k = 0; k < NK.Length; k++) if (nv[NK[k]] is double dv && !double.IsNaN(dv)) n[k] = dv;
            return n;
        }

        /// <summary>A roster creature moves in (null: not in the roster, or the house is full).</summary>
        internal Creature MoveIn(string key)
        {
            if (Cs.Count >= MaxSquad) return null;
            int id = D.Roster.FindIndex(c => c.Str("key") == key && c.Truthy("art"));
            if (id < 0 || KeyIsOut != null && !KeyIsOut(key)) return null;
            int i = Cs.Count;
            var e = new Creature { Key = key, Name = D.Roster[id].Str("name"), Id = id, I = i, Home = HomeFor(i), Room = HomeFor(i), N = NeedsFor(key, i) };
            Cs.Add(e);
            return e;
        }

        /// <summary>Who lives here now, into the save.</summary>
        internal void KeepCrew()
        {
            var l = new List<object>();
            for (int i = 0; i < Cs.Count; i++) { Cs[i].I = i; l.Add(Cs[i].Key); }
            H[CrewKey] = l;
        }
    }

    public sealed partial class HouseCreatures
    {
        public enum GatherResult { Ok, Nobody, Locked, Full }

        /// <summary>How many of these don't live in the house yet.</summary>
        public int NewOf(IList<string> keys)
        {
            int n = 0; var seen = new HashSet<string>();
            foreach (var k in keys) if (seen.Add(k) && !Cs.Exists(c => c.Key == k)) n++;
            return n;
        }

        /// <summary>
        /// Sends creatures to a room, those not living here yet moving in. All or nothing: Full when they wouldn't all fit
        /// (HouseSave.MaxSquad). Nobody's placed yet: the screen enters the room next (Enter finds each a free spot).
        /// </summary>
        public GatherResult Gather(IList<string> keys, string room)
        {
            if (keys == null || keys.Count == 0) return GatherResult.Nobody;
            if (!S.IsOpen(room)) return GatherResult.Locked;
            if (Cs.Count + NewOf(keys) > HouseSave.MaxSquad) return GatherResult.Full;
            int moved = 0;
            foreach (var k in keys)
            {
                var c = Cs.Find(x => x.Key == k);
                if (c == null)
                {
                    var e = S.MoveIn(k); if (e == null) continue;
                    c = new HouseCreature { Key = e.Key, Name = e.Name, Id = e.Id, I = e.I, Ph = Rand() * 6, Room = e.Room, Home = e.Home, NeedAt = Last + 6000 + (e.I % 6) * 4000 };
                    c.N = new Dictionary<string, double> { { "h", e.N[0] }, { "c", e.N[1] }, { "e", e.N[2] } };
                    Cs.Add(c);
                }
                // (the beach is a visit: Enter sends everyone there back to their Home, the room they came from)
                if (room == "beach") { if (c.Room != "beach") c.Home = c.Room; }
                else c.Home = room;
                if (c.Room != room) { c.Room = room; c.PosRoom = null; }
                moved++;
            }
            if (moved == 0) return GatherResult.Nobody;
            S.KeepCrew();
            return GatherResult.Ok;
        }

        /// <summary>Creatures move out of the house (they stay the player's; their needs stay in the save). At least one
        /// stays. Returns how many left; the screen enters the room again after it.</summary>
        public int MoveOut(IList<string> keys)
        {
            int left = 0;
            foreach (var k in keys)
            {
                var c = Cs.Find(x => x.Key == k); if (c == null) continue;
                if (Cs.Count <= 1) break;
                var n = new JObj(); foreach (var q in NeedKeys) n[q] = c.N.TryGetValue(q, out var v) ? v : HouseNeeds.Start;
                S.H.Ensure("needs")[k] = n;
                Cs.Remove(c); S.Cs.RemoveAll(e => e.Key == k);
                left++;
            }
            if (left > 0) { for (int i = 0; i < Cs.Count; i++) Cs[i].I = i; S.KeepCrew(); }
            return left;
        }

        // ---- a crowd ----
        /// <summary>More than this many in the room is a crowd: they're spread over the floor, take turns saying what they
        /// need, and only some are drawn on live rigs.</summary>
        public const int CrowdOver = 4;
        public bool Crowded => Vis.Count > CrowdOver;

        /// <summary>A free spot away from the ones already placed (the first `placed` of Vis).</summary>
        (double x, double y) SpreadSpot(string room, int placed)
        {
            (double x, double y) best = (426, 300); double bestD = -1;
            for (int t = 0; t < 8; t++)
            {
                var p = FreeSpot(room); double d = double.MaxValue;
                for (int i = 0; i < placed; i++) { double dx = Vis[i].X - p.x, dy = (Vis[i].Y - p.y) * 1.6; d = Math.Min(d, dx * dx + dy * dy); }
                if (d > bestD) { bestD = d; best = p; }
            }
            return best;
        }

        /// <summary>Which of the room's creatures are drawn on live rigs, at most `max`: everyone when they fit, else the
        /// selected one, then those busy with something, then those already live, then the nearest to the front. The rest
        /// are pictures.</summary>
        public void LiveOnes(int max, ICollection<HouseCreature> wasLive, List<HouseCreature> into)
        {
            into.Clear();
            if (Vis.Count <= max) { into.AddRange(Vis); return; }
            var sel = SelC;
            if (sel != null && max > 0) into.Add(sel);
            for (int pass = 0; pass < 3 && into.Count < max; pass++)
                while (into.Count < max)
                {
                    HouseCreature best = null; bool bestWas = false;
                    foreach (var c in Vis)
                    {
                        if (into.Contains(c)) continue;
                        bool was = wasLive.Contains(c);
                        if (pass == 0 && !Busy(c)) continue;
                        if (pass == 1 && !was) continue;
                        if (best == null || (was && !bestWas) || (was == bestWas && c.Y > best.Y)) { best = c; bestWas = was; }
                    }
                    if (best == null) break;
                    into.Add(best);
                }
        }
        // (a party, or music everyone dances to, is no reason to be live: they all dance)
        bool Busy(HouseCreature c) => c.Mode != "free" && !(c.Mode == "dance" && (Party || Jams.Count > 0)) && !(c.Mode == "busy" && c.UseItem == null && c.SeatRes == null && c.UseRes == null);

        /// <summary>A creature drawn as a picture has no rig to say its move ended (OnRig "idle"): the view says it for it
        /// every so often, so a meal or a dance ends all the same.</summary>
        public const double StillMoveMs = 3000;
    }
}
