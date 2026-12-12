// Squish Hop's screen for GameScreen (src/screens/HopScreen.js on develop): the hub (src/hop/Hub.js: the games' GameHub,
// Games/Shared/ModeHub, with Squish Hop's pictures; HOW TO PLAY there), then the level map (a band per Crib room, the
// room's picture over its banner: "KITCHEN · ARROWS", the room's name and the twist it brings in) through the rooms its
// levels are played in (royal/WorldBg.js RoomBackdrop: LevelMap DrawRooms), the title on a plaque, the star pill. The
// record is the profile's `hop` (Levels.Record).
//   2026-12-12, the user: the rooms open with stars (Games/Shared/StarGate: HopLevel.RoomGates; the map's padlocks, a
// tap on a held level: the gate card, Gated), the star pill "have/need" while a gate is ahead, and HOW TO PLAY is
// Squish Hop's own (HopHowTo.Rules: the basics, the stars' rule under three creatures jumping for joy, the twists met).
using System;
using System.Collections.Generic;
using SquishSquad.Games.Shared;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Hop
{
    public sealed class HopDef : GameDef
    {
        readonly IDictionary<string, object> _profile;
        public HopDef(IDictionary<string, object> profile) { _profile = profile; }
        HopRecord Rec => Levels.Record(_profile);
        public override string Id => "hop";
        public override string Title => "SQUISH HOP";
        // (the title on a plaque over the room behind the map)
        public override bool Plaque => true;
        public override string Sub => $"{Levels.DoneOf(Rec)} / {Levels.LEVELS} levels";
        /// <summary>A tap on a level held at a gate (need, have): the host shows the gate card.</summary>
        public Action<int, int> Gated;

        // the stars, and the next gate's ask while one is ahead and not met yet ("12/24")
        public override string Stars
        {
            get
            {
                var rec = Rec;
                int have = (int)Levels.StarsOf(rec);
                for (int lv = Math.Max(1, rec.Lv); lv <= Levels.LEVELS; lv++)
                {
                    int need = HopLevel.RoomGates(lv);
                    if (need > have) return $"{have}/{need}";
                }
                return have.ToString();
            }
        }
        public override bool Seen => Rec.Seen;
        public override void MarkSeen()
        {
            if (!(_profile.TryGetValue("hop", out var v) && v is IDictionary<string, object> d)) _profile["hop"] = d = new Dictionary<string, object>();
            d["seen"] = true;
            HopSave.Record(new Dictionary<string, object> { { "hop.seen", true } });   // HopScreen.js
        }

        // a room's banner: its name and the twist it brings in
        static string BannerOf(int i)
        {
            var L = Levels.LEVEL_LIST[i];
            LevelListEntry twist = null;
            foreach (var x in Levels.LEVEL_LIST) if (x.Band == L.Band && !string.IsNullOrEmpty(x.News)) { twist = x; break; }
            return Levels.ROOMS[L.Room].Name.ToUpperInvariant() + (twist != null ? " · " + Levels.TWISTS[twist.News].Name : "");
        }

        static readonly Dictionary<string, MapIcon> Rooms = new Dictionary<string, MapIcon>();
        // hop/Room.js RoomCard (164 x 96 and its white border), exported: Resources/Maps/room-<room>
        static MapIcon RoomOf(int i)
        {
            string room = Levels.LEVEL_LIST[i].Room;
            if (!Rooms.TryGetValue(room, out var ic))
            {
                var (w, h) = HubsData.Current.Size("room-" + room);
                Rooms[room] = ic = new MapIcon(room, HubsData.LoadXml("Maps/room-" + room), w, h);
            }
            return ic;
        }

        public override LevelMap NewMap(float w, float top, float h)
        {
            var list = new List<MapLevel>();
            foreach (var l in Levels.LEVEL_LIST) list.Add(new MapLevel(l.Band, l.Tier));
            // the rooms behind the map (HopScreen.js roomOf), the row on their floor (ROW_ON_FLOOR)
            var map = new LevelMap(list, w, top, h, HubsData.Arts(HubsData.Current.hopCast), BannerOf, RoomOf, roomOf: i => Levels.LEVEL_LIST[i].Room, rowAt: 0.75f);
            map.OnGated = (lv, need, have) => Gated?.Invoke(need, have);
            Refresh(map);
            return map;
        }

        public override Hub NewHub(GameScreen screen)
        {
            var rec = Levels.Record(_profile);
            return new ModeHub("SQUISH HOP", "Hop", rec.Lv, Levels.DoneOf(rec), Levels.LEVELS, (int)Js.ToNumber(rec.BlitzTop),
                () => screen.Go("map"), () => screen.OnBlitz?.Invoke(null), () => screen.ShowRules(true));
        }

        public override void Refresh(LevelMap map)
        {
            var rec = Levels.Record(_profile);
            map.SetRecord(rec.Lv, lv => rec.Best.TryGetValue(Js.KeyOf(lv), out var v) && Js.Truthy(v) ? (int)Js.ToNumber(v) : 0);
            map.SetGates(HopLevel.RoomGates, (int)Levels.StarsOf(rec));
        }

        public override Card HowToPlay(float w, float h, Action onClose) => HopHowTo.Rules(w, h, _profile, Joy(), onClose);

        // three of the player's creatures for HOW TO PLAY's jumping trio: the Lobby's pick, then the others they own, then
        // anyone (the hub's cast: Squish Hop's, ids 0..110); each in its current art
        string[] Joy()
        {
            var cast = HubsData.Current?.hopCast;
            var pics = new List<string>();
            if (cast == null) return pics.ToArray();
            var ids = new List<string> { HopRoster.SelectedId(_profile) };
            ids.AddRange(HopRoster.OwnedIds(_profile));
            for (int i = 0; i < cast.Length; i++) ids.Add(i.ToString(System.Globalization.CultureInfo.InvariantCulture));
            var used = new HashSet<string>();
            foreach (var id in ids)
            {
                if (pics.Count == 3) break;
                if (!int.TryParse(id, out int k) || k < 0 || k >= cast.Length || string.IsNullOrEmpty(cast[k]) || !used.Add(cast[k])) continue;
                pics.Add(HopArt.StillOr(cast[k], HubsData.Art(cast[k])));
            }
            return pics.ToArray();
        }
    }
}
