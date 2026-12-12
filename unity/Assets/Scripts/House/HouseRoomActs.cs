// The rooms' own moves between walks (2026-12-12, the user: "in the kitchen, bathroom, and bedroom rooms, make it so the
// players don't just move around, they also sometimes display the animations of eating, showering and sleeping and
// other stuff (we have a section of animations to each room I believe so add it)"). A creature standing free in the
// kitchen, the bathroom or the bedroom now and then (RoomChance of the times it would walk on) plays one of its room's
// moves where it stands, from the rig's own sections (the Characters page's MOVES lists them: native-host.js moves):
//   - the kitchen: Eating (eat_<food>, the food drawn in its paws), one of the foods it likes most (the feeding game's
//     lists: never its own kind, which is always a 1)
//   - the bathroom: House · Bathroom's shower (the rig draws the spray itself; then it steps out) and teeth brushing,
//     and Bathing's moves ("no tub drawn": shampoo, the face, the ears, the belly, the back, bubbles, the duck, a mask,
//     shaking dry)
//   - the bedroom: a yawn, dozing off on its feet (Feelings' sleep), or a nap lying on the floor (House · Bedtime's
//     lie: lie down, sleep a while, wake up, get up)
// Checked on the compiled rig (each plays standing on the floor and, but for the shower, the brushing and the nap, goes
// back to idle by itself). Only the moves: no need rises from them (the user, the same day: only their games raise
// food, sleep and clean). Played once on its rig; the walk on waits until the rig is back to idle (OnRig), at most
// RoomCapMs; a walk, an action or a room change stops it. Plain C# (tools/unity/house-test `needs` checks it).
using System;
using System.Collections.Generic;

namespace SquishSquad.House
{
    public sealed partial class HouseCreature
    {
        // a room's move under way (HouseCreatures.RoomShow): the move, the one it goes on to at RoomNext (null: back to
        // idle then; RoomNext 0: the rig ends it by itself), since when, the latest it's waited for, whether the rig went into it
        public string RoomMove, RoomThen; public double RoomAt, RoomNext, RoomEnd; public bool RoomSeen;
    }

    public sealed partial class HouseCreatures
    {
        /// <summary>The rooms' moves between walks (off: the page's house exactly).</summary>
        public bool RoomMoves = true;
        /// <summary>Whether the creature's rig has a move (the view: the rig's own list, NativeRig.MoveList; false without a
        /// live rig, so nothing is played).</summary>
        public Func<HouseCreature, string, bool> HasMove = (c, m) => false;
        /// <summary>How much a creature likes a food, 1..5 (the view: the feeding game's lists, Games/Feed/FoodLists.Level).</summary>
        public Func<string, string, int> FoodLevel = (key, food) => 3;
        /// <summary>How often a creature about to walk on plays one of its room's moves instead.</summary>
        public const double RoomChance = 0.4;
        /// <summary>The longest a move is waited for once the rig should be back to idle (the rig's are 3-9 s).</summary>
        public const double RoomCapMs = 14000;

        // the rig's 20 foods (mittens-moves.js FOODS; Games/Feed/FoodLists.Foods) and the Bathing moves that read standing
        // on a floor (its splash, soak and sauna want the water or the steam room round them)
        static readonly string[] RoomFoods = { "apple", "banana", "carrot", "cookie", "donut", "pizza", "icecream", "burger", "sushi", "watermelon",
            "strawberry", "cupcake", "noodles", "corn", "lollipop", "fish", "pepper", "lemon", "juice", "popsicle" };
        static readonly string[] RoomEats = Array.ConvertAll(RoomFoods, f => "eat_" + f);
        static readonly string[] RoomBaths = { "bath_shampoo", "bath_face", "bath_ears", "bath_belly", "bath_back", "bath_bubbles", "bath_duck", "bath_mask", "bath_shake" };
        readonly List<string> _roomPick = new List<string>();

        /// <summary>Instead of walking on: one of the room's moves, now and then. False when it walks on.</summary>
        bool RoomShow(HouseCreature c, double now)
        {
            if (!RoomMoves || Edit || c.RoomMove != null || c.NeedMove != null || c.Keep != null || c.Arrive != null || now < c.StandUntil) return false;
            var room = S.Cur; _roomPick.Clear();
            if (room == "kitchen")
            {
                // the foods it likes most (5, 4), else those it finds fine (3)
                for (int min = 4; min >= 3 && _roomPick.Count == 0; min--)
                    for (int i = 0; i < RoomFoods.Length; i++) if (FoodLevel(c.Key, RoomFoods[i]) >= min && HasMove(c, RoomEats[i])) _roomPick.Add(RoomEats[i]);
            }
            else if (room == "bathroom")
            {
                if (HasMove(c, "shower") && HasMove(c, "showerout")) { _roomPick.Add("shower"); _roomPick.Add("shower"); _roomPick.Add("shower"); }
                if (HasMove(c, "brush")) { _roomPick.Add("brush"); _roomPick.Add("brush"); }
                foreach (var b in RoomBaths) if (HasMove(c, b)) _roomPick.Add(b);
            }
            else if (room == "bedroom")
            {
                if (HasMove(c, "idle_yawn")) _roomPick.Add("idle_yawn");
                if (HasMove(c, "sleep")) { _roomPick.Add("sleep"); _roomPick.Add("sleep"); }
                if (HasMove(c, "liein") && HasMove(c, "liewake")) { _roomPick.Add("liein"); _roomPick.Add("liein"); }
            }
            if (_roomPick.Count == 0 || Rand() >= RoomChance) return false;
            var m = _roomPick[Math.Min(_roomPick.Count - 1, (int)(Rand() * _roomPick.Count))];
            c.RoomMove = m; c.RoomAt = now; c.RoomSeen = false; c.RoomThen = null; c.RoomNext = 0;
            // the ones that hold until told: the shower then its step out (~3 s), the brushing (a 15 s round) then idle,
            // the nap (lying down: ~7 s) then waking and getting up (~6.5 s)
            if (m == "shower") { c.RoomThen = "showerout"; c.RoomNext = now + 7000 + Rand() * 4000; }
            else if (m == "brush") c.RoomNext = now + 8000 + Rand() * 3000;
            else if (m == "liein") { c.RoomThen = "liewake"; c.RoomNext = now + 7200 + 6000 + Rand() * 8000; }
            c.RoomEnd = (c.RoomNext > 0 ? c.RoomNext : now) + RoomCapMs;
            c.WanderAt = Math.Max(c.WanderAt, c.RoomEnd + 800);
            c.Tx = c.X; c.Ty = c.Y;
            Play(c, m);
            return true;
        }

        /// <summary>Each frame while a room's move plays (no rig call but at its turns): on to its next move when that's
        /// due, over when its time is up; an action that took over plays its own move.</summary>
        void RoomTick(HouseCreature c, double now)
        {
            if (c.Mode != "free") { c.RoomMove = null; return; }
            if (c.Moving) { StopRoom(c, now); return; }
            if (c.RoomNext > 0 && now >= c.RoomNext)
            {
                c.RoomNext = 0;
                if (c.RoomThen == null) { StopRoom(c, now); return; }
                c.RoomMove = c.RoomThen; c.RoomThen = null; c.RoomAt = now; c.RoomSeen = false; c.RoomEnd = now + RoomCapMs;
                c.WanderAt = Math.Max(c.WanderAt, c.RoomEnd + 800);
                Play(c, c.RoomMove);
                return;
            }
            if (now >= c.RoomEnd) StopRoom(c, now);
        }

        /// <summary>A room's move stopped before its end (a walk, its time up): the rig back to idle, the walk on soon.</summary>
        void StopRoom(HouseCreature c, double now)
        {
            c.RoomMove = null; c.RoomThen = null; c.RoomNext = 0;
            c.WanderAt = now + 1200 + Rand() * 2500;
            PlayIdle?.Invoke(c);
        }

        /// <summary>The rig went into state n while a room's move plays (OnRig): back to idle after it ends the move (an
        /// idle from before it was asked for doesn't count). True when it was the move's end.</summary>
        bool RoomRig(HouseCreature c, string n, double now)
        {
            if (n != "idle") { c.RoomSeen = true; return false; }
            if (!c.RoomSeen || c.RoomNext > 0 || now - c.RoomAt < 300) return false;
            c.RoomMove = null; c.RoomThen = null;
            c.WanderAt = now + 1200 + Rand() * 2500;
            return true;
        }
    }
}
