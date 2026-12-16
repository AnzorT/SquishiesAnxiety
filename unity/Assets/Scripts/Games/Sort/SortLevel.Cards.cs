// Squish Sort's levels: what came in on 2026-12-12 (the user), a partial of SortLevel:
//   a twist      the first level the player meets a twist on (the food moving, impostors, a sneaky swap, mixed up; and
//                the player hasn't met it: an older save past its first level has, Levels.TwistMet), its card comes up
//                before LEVEL n (Ui/Cards/TwistShotCard: a screenshot of it, SortRules.TWISTS' words), the fridge waiting under
//                it; GOT IT saves it (sort.twists.<twist>), so it shows once, and the twist joins HOW TO PLAY. Two new
//                at once: one card after the other
//   Blitz        opening BLITZ MODE: its rules card (SortRules.Blitz) before the countdown; START begins it (PLAY AGAIN
//                goes straight to the countdown)
//   the gate     NEXT on a kitchen's last level waits for the stars the next kitchen asks for (Games/Shared/StarGate,
//                as the map: SortKitchens.Held): the gate card instead (MAP / REPLAY); a held level opened from elsewhere
//                (the menu's last level) opens the one before it
//   the rescue   (GAMES.md, "the user chose: same as Blitz's save") out of hearts or out of time, 800 ms later (the
//                clock: 900) Blitz's save card (SdBlitzCards.Save with a level's words; SortBlitz's SaveByAd /
//                SaveByGems: its pricing and server path, squad.blitzSave) before the fail card: SAVE IT once a level
//                with an ad (free with Remove Ads), SAVE FOR gems as often as wanted (each save twice the last; back to
//                the first price on a new deal); saved: one heart back, or 30 more seconds on the clock; NO THANKS (or
//                back): everyone shows where they belonged, droops, and the fail card as before
// No UnityEngine here.
using System;
using System.Collections.Generic;
using SquishSquad.Audio;
using SquishSquad.Games.Squishdoku;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Sort
{
    public sealed partial class SortLevel
    {
        /// <summary>Tests: no twist cards (the app's deals start at once).</summary>
        public bool ShowTwists = true;
        /// <summary>Tests: no Blitz rules card (the countdown starts at once).</summary>
        public bool ShowBlitzRules = true;

        readonly List<string> _twistsDue = new List<string>();
        Card _twistCard, _gateCard, _blitzRulesCard;
        bool _blitzRulesShown;
        const int TWIST_RANK = 1, GATE_RANK = 1;

        /// <summary>A twist's card is up (tests).</summary>
        public bool TwistUp => _twistCard != null;

        // the next twist's card; GOT IT: it's met (saved), then the next card or the hello
        void NextTwist()
        {
            if (_twistsDue.Count == 0) { Hello(); return; }
            var t = _twistsDue[0];
            _twistsDue.RemoveAt(0);
            int deal = _deal;
            Snd.Play("sd_mode");
            // (2026-12-16, the user: a screenshot of the twist in the game, in place of the drawing of it)
            var (name, _, text) = SortRules.TWISTS[t];
            _twistCard = Open(TwistShotCard.Build(_sw, _sh, TwistShotCard.NewAt(Spec.Lv), name, "Sort/twists/" + t, text, () =>
            {
                if (deal != _deal || _twistCard == null) return;
                Close(ref _twistCard);
                var met = new Dictionary<string, object> { { Levels.TwistField(t), true } };
                Apply(met);
                SortSave.Record(met);
                if (_twistsDue.Count > 0) Later(260, () => { if (deal == _deal) NextTwist(); });
                else Hello();
            }), TWIST_RANK);
        }

        // ---- Blitz's rules, as Blitz opens --------------------------------------------------------------------------------
        void BlitzRules()
        {
            _blitzRulesShown = true;
            int deal = _deal;
            Snd.Play("sd_mode");
            _blitzRulesCard = Open(SortRules.Blitz(_sw, _sh, () =>
            {
                if (deal != _deal || _blitzRulesCard == null) return;
                Close(ref _blitzRulesCard);
                Hello();
            }), TWIST_RANK);
        }

        // ---- the rescue ---------------------------------------------------------------------------------------------------
        /// <summary>A lost level offers the save card first (tests: off, straight to the fail card as the app did).</summary>
        public bool Rescue = true;
        const int RESCUE_SECONDS = 30;

        void RescueStop(string reason)
        {
            _clk.Pause();
            StopInterval();
            Phase = "held";
            SetSelected(null);
            _hoverO.SetValue(0);
            _failReason = reason;
            _saveErr = null;
            Snd.Play(reason == "time" ? "sd_timeUp" : "sd_blitzFail");
            Snd.Wrong();
            int deal = _deal;
            Later(reason == "time" ? 900 : 800, () =>
            {
                if (deal != _deal || Phase != "held") return;
                _blitzCard = "save";
                var st = SaveState();
                _saveKey = Key(st);
                _saveCard = SdBlitzCards.Save(_sw, _sh, st, SaveByAd, SaveByGems, SaveEnd);
                OpenB(_saveCard);
            });
        }

        // saved (GoOn): one heart back, or 30 more seconds (the bar showing them out of the level's whole time)
        void Rescued()
        {
            if (_failReason == "time")
            {
                _left = RESCUE_SECONDS;
                _clk.Start(Spec.LimitMs, Math.Max(0, Spec.LimitMs - RESCUE_SECONDS * 1000.0));
            }
            else
            {
                _mistakes = Math.Max(0, Math.Min(_mistakes, Levels.HEARTS) - 1);
                _clk.Resume();
            }
        }

        // NO THANKS: the save card goes, the level is lost as before
        void NoThanks()
        {
            if (_saving) return;
            _blitzCard = null;
            CloseB(ref _saveCard);
            LoseNow(_failReason, true);
        }

        // a new deal: one more ad to save it with, and the gems back to the first price
        void ResetRescue()
        {
            _adUsed = false; _gemSaves = 0; _saving = false; _saveErr = null;
            if (_blitzCard == "save") { _blitzCard = null; CloseB(ref _saveCard); }
        }

        // ---- the gate on NEXT ---------------------------------------------------------------------------------------------
        void Next()
        {
            int to = Math.Min(Levels.LEVELS, _lv + 1);
            var held = SortKitchens.Held(Profile, to);
            if (held != null)
            {
                Snd.Play("sd_locked");
                Close(ref _gateCard);
                _gateCard = Open(SortRules.Gate(_sw, _sh, SortKitchens.NameOf(to), held, Leave, () => { Close(ref _gateCard); Replay(); }), GATE_RANK);
                return;
            }
            _lv = to;
            Replay();
        }

        // a level held at its kitchen's gate opened from elsewhere (the menu's last level, a link): the one before it,
        // where the stars are won
        static int Unheld(IDictionary<string, object> profile, int lv) => profile != null && lv > 1 && SortKitchens.Held(profile, lv) != null ? lv - 1 : lv;
    }
}
