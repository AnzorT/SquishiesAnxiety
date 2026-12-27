// Settings' Delete account in Unity (LeaveView on screen; 2026-12-27): why, what goes and the word DELETE, goodbye.
//   - the squad: the player's creature in use and up to two more of theirs (those with a teary cut-out: Squishdoku/bodies).
//   - DELETE: UserData.DeleteAccount (functions/deleteAccount.js). The moment it's done this device's saves and sign-in are
//     wiped (closed during the goodbye, the app opens at log in), and as the goodbye ends DevReset.AccountDeleted signs
//     out and starts the app again.
//   - its back, and staying: OnExit (Settings comes back, as from Stats); OnLogout, OnFeedback: Settings does them.
// Typing goes through App/TextEntry (the phone's keyboard).
using System;
using System.Collections.Generic;
using SquishSquad.App;
using SquishSquad.Backend;
using SquishSquad.Games.Park;
using SquishSquad.Menu;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class LeaveScreen : ScreenViewHost
    {
        public Action OnLogout, OnFeedback;
        IDictionary<string, object> _profile;
        FirebaseClient _fb;
        readonly TextEntry _entry = new TextEntry();

        public static LeaveScreen Create(Transform parent, IDictionary<string, object> profile, FirebaseClient fb, float screenW = 0, float screenH = 0)
        {
            var s = Make<LeaveScreen>(parent, "Leaving", screenW, screenH);
            s._profile = profile; s._fb = fb;
            return s;
        }

        LeaveView V => (LeaveView)View;

        protected override IScreenView Build(float w, float h)
        {
            var (squad, count) = SquadOf(_profile);
            var has = new LeaveView.Has { Squishies = count, Level = Progression.Level(_profile), Coins = Prof.Num(Prof.Get(_profile, "coins")), Gems = Prof.Num(Prof.Get(_profile, "gems"), 30) };
            return new LeaveView(Prof.Str(Prof.Get(_profile, "nickname")) ?? "Squisher", has, squad, w, h, Clock)
            {
                OnBack = Exit,
                OnLogout = () => OnLogout?.Invoke(),
                OnFeedback = () => OnFeedback?.Invoke(),
                OnDelete = Delete,
                OnGone = () => DevReset.AccountDeleted(_fb),
            };
        }

        /// <summary>The creature in use first, then two more of the player's (Mittens for one without any that can cry), and
        /// how many are theirs.</summary>
        static (List<string> keys, int count) SquadOf(IDictionary<string, object> profile)
        {
            var keys = new List<string>();
            int count = 0;
            void Add(Creature c) { if (c != null && keys.Count < 3 && ParkRigBoxes.Box.ContainsKey(c.Key) && !keys.Contains(c.Key)) keys.Add(c.Key); }
            Add(Roster.ById(CharactersPageLink.SelectedId(profile)));
            foreach (var c in Roster.All)
            {
                if (!CharactersPageLink.Owns(profile, c.Id) || !RosterConfig.IdOut(c.Id)) continue;
                count++;
                Add(c);
            }
            if (keys.Count == 0) keys.Add("mittens");
            return (keys, Math.Max(1, count));
        }

        async System.Threading.Tasks.Task Delete(string reason)
        {
            await _fb.Data.DeleteAccount(reason);
            Debug.Log("[Leave] the account is deleted");
            DevReset.ForgetPlayer();
        }

        protected override void Frame()
        {
            var v = V;
            if (v.Focused != null)
            {
                if (_entry.Field != v.Focused) _entry.Focus(v.Focused, v.TextOf(v.Focused), TextEntry.Kind.Text, 10, "Type DELETE");
                var was = v.TextOf(v.Focused);
                var t = _entry.Poll(was);
                if (t != was) v.SetText(v.Focused, t);
                if (_entry.Field == null) v.Blur();
                v.CaretOn = _entry.CaretOn;
            }
            else if (_entry.Field != null) _entry.Blur();
        }

        protected override bool Covered => _entry.Covered;

        protected override void Back() => V.Back();

        /// <summary>Its pictures drawn a few a frame, the house first (new ones hidden till drawn): the opening and a step's card
        /// never one long frame.</summary>
        protected override double DrawBudgetMs => 8;
    }
}
