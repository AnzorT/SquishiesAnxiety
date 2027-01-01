// Invite friends in Unity (InviteView on screen): the menu's gift orb opens it. It asks the `invite` Cloud Function what
// there is (InviteWrites), SHARE opens the phone's share sheet (App/NativeShare), the code's field goes through
// App/TextEntry (Android's own keyboard), and a chest won opens over it as the Shop's do (ChestOpening); coins and gems
// come in with the profile, a toast says how many.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.App;
using SquishSquad.Backend;
using SquishSquad.Menu;
using UnityEngine;

namespace SquishSquad.Screens
{
    public sealed class InviteScreen : ScreenViewHost
    {
        IDictionary<string, object> _profile;
        FirebaseClient _fb;
        readonly TextEntry _entry = new TextEntry();
        InviteView _v;
        WithChests _stack;

        public static InviteScreen Create(Transform parent, IDictionary<string, object> profile, FirebaseClient fb, float screenW = 0, float screenH = 0)
        {
            var s = Make<InviteScreen>(parent, "Invite friends", screenW, screenH);
            s._profile = profile; s._fb = fb;
            s.Follow(fb?.Data.Feed);
            return s;
        }

        protected override IScreenView Build(float w, float h)
        {
            var hot = ShopData.Lineup(Prof.DayKey(DateTime.Now));
            _v = new InviteView(w, h, Clock, hot.Count > 0 ? hot[0] : "pet", MenuState.Season)
            {
                Me = ShopScreen.BuddyKey(_profile) ?? "mittens",
                OnBack = Exit,
                OnShare = m => NativeShare.Text(m, "Invite friends"),
                OnCopy = NativeShare.Copy,
                OnRetry = () => Ask(null),
                OnUse = code => Ask(f => InviteWrites.Use(f, code, DateTime.Now)),
                OnClaim = n => Ask(f => InviteWrites.Claim(f, n, DateTime.Now)),
            };
            _stack = new WithChests(_v);
            Ask(null);
            return _stack;
        }

        protected override SquishSquad.Ui.Screens.ILoadingCover MakeCover(float w, float h) => new InviteCover(_v);

        // one call at a time (null: what there is); the answer shown, its prize opened
        async void Ask(Func<FirebaseFunctions, Task<IDictionary<string, object>>> move)
        {
            if (_v.Busy) return;
            if (_fb == null) { _v.Failed(); return; }
            _v.Busy = true;
            IDictionary<string, object> r = null;
            try { r = await (move != null ? move(_fb.Functions) : InviteWrites.Status(_fb.Functions, DateTime.Now)); }
            catch (Exception e) { Debug.LogWarning("[Invite] " + e.Message); }
            if (this == null) return;   // (left meanwhile: what was won is in the profile)
            _v.Busy = false;
            if (r == null) { _v.Failed(); if (move != null) _v.Say(InviteView.Words(null)); return; }
            _v.SetStatus(Prof.Map(Prof.Get(r, "status")));
            var error = Prof.Str(Prof.Get(r, "error"));
            if (error != null) { _v.Say(InviteView.Words(error)); return; }
            if (move != null) Won(Prof.Map(Prof.Get(r, "prize")));
        }

        void Won(IDictionary<string, object> prize)
        {
            var chest = Prof.Map(Prof.Get(prize, "chest"));
            if (chest != null)
            {
                _stack.Opening = new ChestOpening(new ChestRequest
                {
                    Group = Prof.Str(Prof.Get(chest, "group")), Size = Prof.Str(Prof.Get(chest, "size")),
                    Rolled = new List<IDictionary<string, object>> { chest },
                }, Wdp, Hdp, Clock, ShopScreen.BuddyKey(_profile));
                return;
            }
            double n = Prof.Num(Prof.Get(prize, "n"));
            if (n <= 0) { _v.Say("Welcome! Your friend will be happy"); return; }   // (a code used with no gift set)
            SquishSquad.Audio.Snd.Play("coinShower");
            _v.Say("+" + n.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture) + " " + Prof.Str(Prof.Get(prize, "kind")) + "!");
        }

        protected override void Frame()
        {
            if (_v.Focused != null)
            {
                if (_entry.Field != _v.Focused) _entry.Focus(_v.Focused, _v.Typed, TextEntry.Kind.Text, 8, "Friend's code");
                var was = _v.Typed;
                var t = _entry.Poll(was);
                if (t != was) _v.SetText(t);
                if (_entry.Field == null) _v.Blur();
                _v.CaretOn = _entry.CaretOn;
            }
            else if (_entry.Field != null) _entry.Blur();
        }

        // (the lawn freed with it, OPTIMIZATION.md)
        void OnDisable() => ScreenHost.ForgetPictures(InviteView.LawnDir);

        protected override bool Covered => _entry.Covered;

        protected override void Back() { if (_stack?.Opening == null && !_v.CloseSheet()) Exit(); }

        protected override void ProfileChanged(IDictionary<string, object> profile) { _profile = profile; _v.Me = ShopScreen.BuddyKey(profile) ?? "mittens"; }
    }
}
