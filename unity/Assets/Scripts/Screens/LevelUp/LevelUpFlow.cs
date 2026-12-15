// The LEVEL UP screen with what its COLLECT does (the user, 2026-12-08: "once we press collect if its coins or gems then
// of course we do like in the spin wheel room that they appear and get added and if its the chests then we do the
// loading animation to get to the chest room and then after its done when pressed back we go back to the last screen
// we were when we got the level up"), as pure C# (tools/unity/levelup-test runs it in Chrome):
//   COLLECT    the claim (Claim: the server's levelClaim / levelClaimAll, LevelUpScreen; a test's: LevelUnlocks.TestClaim),
//              the button pressed and pulsing till it answers; an error: a line over the button, COLLECT again
//   paid       the screen fades but its dim, the coins and the gems fly into their counters (PurseFly, as the Daily Spin's)
//   chests     then "To the treasure vault" and the smash (ChestOpening: each chest the claim rolled, one after another)
//   the end    the smash's last COLLECT, or no chest: the dim fades and the screen is gone (OnDone): the host shows the
//              screen that was up when the level came, as it was
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Anim;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Screens
{
    /// <summary>What COLLECT paid: coins, gems, the chests rolled (squad.js openGroup's results; the smash opens them),
    /// or an error (a code: claimed, need_level, ...; or a message).</summary>
    public sealed class LevelUpClaim
    {
        public double Coins, Gems;
        public List<IDictionary<string, object>> Chests = new List<IDictionary<string, object>>();
        public string Error;
    }

    public sealed class LevelUpFlow : IScreenView, IWheel
    {
        public readonly LevelUpView View;
        readonly WithChests _stack;
        readonly Ticker _t;
        readonly float _w, _h;
        readonly string _buddy;
        /// <summary>COLLECT's claim (null: nothing paid).</summary>
        public Func<Task<LevelUpClaim>> Claim;
        /// <summary>The wallet as COLLECT is pressed (the counters count up from it).</summary>
        public Func<(double coins, double gems)> Wallet;
        /// <summary>It's gone (true: COLLECT went through).</summary>
        public Action<bool> OnDone;
        List<IDictionary<string, object>> _chests;

        /// <summary>`buddyKey`: the player's squishy in the vault's coin (ShopScreen.BuddyKey; null: a paw).</summary>
        public LevelUpFlow(LevelUpView view, float w, float h, Ticker ticker, string buddyKey)
        {
            View = view; _w = w; _h = h; _t = ticker; _buddy = buddyKey;
            _stack = new WithChests(view);
            view.OnCollect = Collect;
            view.OnFlown = Flown;
            view.OnDone = c => OnDone?.Invoke(c);
        }

        static readonly Dictionary<string, string> ERRORS = new Dictionary<string, string>
        {
            ["need_level"] = "Reach that level first", ["unknown_reward"] = "That prize isn't there any more", ["offline"] = "You're offline. Try again!",
        };

        async void Collect()
        {
            if (Wallet != null) { var (c, g) = Wallet(); View.Coins = c; View.Gems = g; }
            LevelUpClaim got;
            try { got = Claim != null ? await Claim() : new LevelUpClaim(); }
            catch (Exception e) { got = new LevelUpClaim { Error = e.Message }; }
            if (got == null) got = new LevelUpClaim();
            // (already claimed, in the Level Road meanwhile: nothing more to pay)
            if (got.Error == "claimed" || got.Error == "nothing_to_claim") got = new LevelUpClaim();
            if (got.Error != null) { View.Failed(ERRORS.TryGetValue(got.Error, out var m) ? m : "Something went wrong. Try again!"); return; }
            _chests = got.Chests;
            View.Paid(got.Coins, got.Gems, _chests.Count > 0);
        }

        // the coins and gems are in: the chests, one after another, or the end
        void Flown()
        {
            if (_chests == null || _chests.Count == 0) { View.Close(); return; }
            var first = _chests[0];
            var o = new ChestOpening(new ChestRequest { Group = Prof.Str(Prof.Get(first, "group")), Size = Prof.Str(Prof.Get(first, "size")), Rolled = _chests }, _w, _h, _t, _buddy);
            o.OnDone = View.Close;
            _stack.Opening = o;
            _chests = null;
        }

        /// <summary>The chests' smash is up.</summary>
        public bool Opening => _stack.Opening != null;

        /// <summary>Android's back: the LEVEL UP screen closes (not while COLLECT is under way or a chest is up).</summary>
        public void Back() { if (_stack.Opening == null) View.Back(); }

        public List<ScreenPiece> Pieces() => _stack.Pieces();
        public void Down(float x, float y) => _stack.Down(x, y);
        public void Move(float x, float y) => _stack.Move(x, y);
        public void Up(float x, float y) => _stack.Up(x, y);
        public void Wheel(float x, float y, float dy) => _stack.Wheel(x, y, dy);
    }
}
