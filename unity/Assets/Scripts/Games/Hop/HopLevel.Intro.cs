// Squish Hop's regular levels: what came in on 2026-12-12 (the user), a partial of HopLevel:
//   the rescue   stuck, 1400 ms after the sad sway: Blitz's save card (HopBlitz's OfferSave, SaveByAd, SaveByGems, GoOn:
//                its pricing and server path, squad.blitzSave) before STUCK!: SAVE IT once a level with an ad (free with
//                Remove Ads), SAVE FOR gems as often as wanted (each save twice the last; back to 10 on a new level);
//                saved, the hops since the last spot a full clear was possible from are taken back (at least one) and
//                it counts as a RETRY does for the stars; NO THANKS (or back): STUCK! and its RETRY
//   the gate     NEXT on a room's last level waits for the stars the next room asks for (Games/Shared/StarGate, as the
//                map: HopLevel.RoomGates): the gate card over the result (LEVELS: back to the map; OK)
//   a twist      the first time a level brings a twist in (and the player hasn't met it: an older save past its first
//                level has), its intro card 900 ms after LEVEL n, the board waiting under it; saved (hop.intro.<twist>)
//                so it shows once, and the twist joins HOW TO PLAY (HopHowTo)
// No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Audio;
using SquishSquad.Games.Shared;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Hop
{
    public sealed partial class HopLevel
    {
        /// <summary>The stars a room's first level asks for (StarGate: 2 for each level before it), else 0: the map's
        /// (HopDef) and NEXT's.</summary>
        public static readonly Func<int, int> RoomGates = StarGate.ByRooms(i => Levels.LEVEL_LIST[i].Room, Levels.LEVELS);

        Card _introCard, _gateCard, _blitzIntroCard;
        bool _intro;   // a twist's intro card is due (the board waits for it) or up
        const int GATE = 4, INTRO = 5;

        /// <summary>A twist's intro card is due or up (tests).</summary>
        public bool IntroUp => _intro;
        /// <summary>The gate card is up (tests).</summary>
        public bool GateUp => _gateCard != null;

        // ---- the rescue --------------------------------------------------------------------------------------------------
        // NO THANKS: the rescue card goes, STUCK! comes up
        void NoThanks()
        {
            if (_saving) return;
            _blitzCard = null;
            CloseB(ref _saveCard);
            SetStuck(true);
        }

        // a new level: one more ad to save it with, and the gems back to the first price
        void ResetRescue()
        {
            _adUsed = false; _gemSaves = 0; _saving = false; _saveErr = null;
            if (_blitzCard == "save") { _blitzCard = null; CloseB(ref _saveCard); }
        }

        // ---- the gate on NEXT ----------------------------------------------------------------------------------------------
        void Next()
        {
            var rec = Levels.Record(Profile);
            int to = _lv + 1, have = (int)Levels.StarsOf(rec);
            if (StarGate.Holds(to, rec.Lv, have, RoomGates))
            {
                Snd.Play("sd_locked");
                Close(ref _gateCard);
                _gateCard = Open(HopCards.GateCard(W, H, RoomGates(to), have, Leave, () => Close(ref _gateCard)), GATE);
                return;
            }
            GoTo(to);
        }

        // ---- a twist's intro -----------------------------------------------------------------------------------------------
        bool IntroDue() => _spec.News != null && Levels.TWISTS.ContainsKey(_spec.News) && !HopHowTo.Met(Profile, _spec.News);

        void ShowIntro()
        {
            if (!_intro || _spec.News == null || !Levels.TWISTS.TryGetValue(_spec.News, out var tw)) { _intro = false; return; }
            // (seen: saved as the record is, so it shows once)
            var seen = new Dictionary<string, object> { { HopHowTo.IntroKey(tw.Key), true } };
            Apply(seen);
            HopSave.Record(seen);
            Snd.Play("st_news");
            var friends = new List<string>();
            if (_friends != null) foreach (var f in _friends) if (f != null) friends.Add(HopArt.StillOr(f.Key, f.Picture));
            Close(ref _introCard);
            _introCard = Open(HopHowTo.Twist(W, H, tw, _room.Name, HopArt.StillOr(_hopper?.Key, _hopper?.Picture), friends.ToArray(), CloseIntro), INTRO);
        }

        void CloseIntro()
        {
            _intro = false;
            Close(ref _introCard);
        }

        // ---- Blitz's instructions (the user, 2026-12-12: "each time Blitz starts"), before its countdown -------------------
        bool _blitzIntroSeen;

        void ShowBlitzIntro()
        {
            _blitzCard = "intro";
            int best = (int)Js.ToNumber(Levels.Record(Profile).BlitzTop);
            Close(ref _blitzIntroCard);
            _blitzIntroCard = Open(HopHowTo.Blitz(W, H, best, StartBlitz, Leave), INTRO);
        }

        // START: the card goes, the countdown begins
        void StartBlitz()
        {
            if (_blitzCard != "intro") return;
            _blitzCard = null;
            _blitzIntroSeen = true;
            Close(ref _blitzIntroCard);
            Snd.Play("sd_select");
            Countdown();
        }
    }
}
