// The puzzle games' HINT (2026-12-15, the user, for Squish Sort, Squish Hop, Squishdoku and Squish Stack: "instead of making
// the taking hints remove 1 star, make it so they have only 1 hint in the game and they get it with watching an ad and
// then after that they need to pay with gems, remodel that button to have an ad icon that tilts like we have in the popup
// and once you need to pay gems for it then change the button and the icon to fit the gems texture and style and it will
// have the gems icon"):
//   HintOffer   a level's hints: the first for a rewarded ad (free with Remove Ads), each one after for Price gems (the
//               `squad` callable's hintGems move signed in: GameSaves.HintGems; offline off the in-memory profile). No star
//               is lost for a hint any more.
//   HintArt     the button: the cards' gold "coin" button (the ×2's, AdRowItem) with the TV rocking left of HINT; then the
//               cyan gems button (Blitz's SAVE FOR, ButtonRowItem) with HINT, the gem and the price. The TV is its own small layer (only
//               turned each frame: OPTIMIZATION.md), the faces drawn once a look.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SquishSquad.Ui;
using SquishSquad.Ui.Blitz;
using SquishSquad.Ui.Cards;

namespace SquishSquad.Games.Shared
{
    public sealed class HintOffer
    {
        /// <summary>A hint past a level's first, in gems (functions/squad.js HINT_GEMS).</summary>
        public const int Price = 5;
        /// <summary>Signed in: the server takes the gems (null: paid; else "not_enough_gems" or the failure). Set by
        /// AccountSaves; null offline.</summary>
        public static Func<Task<string>> ServerSpend;

        /// <summary>This level's ad hint is used: the next ones cost gems.</summary>
        public bool AdUsed { get; private set; }
        /// <summary>The gems are on their way to the server.</summary>
        public bool Paying { get; private set; }
        /// <summary>The button's look now: "ad" or "gems".</summary>
        public string Look => AdUsed ? "gems" : "ad";

        /// <summary>A new level (or the same one again): its ad hint back.</summary>
        public void NewLevel() { AdUsed = false; Paying = false; }

        /// <summary>HINT pressed. `give`: the game's hint (called on the game's thread); `say`: a short line when it can't
        /// ("Not enough gems", "The ad is loading…").</summary>
        public void Press(bool adsFree, Func<bool> adReady, Action<Action> showAd, IDictionary<string, object> profile, Action give, Action<string> say)
        {
            if (Paying) return;
            if (!AdUsed)
            {
                if (adsFree) { AdUsed = true; give(); return; }
                if (adReady != null && !adReady()) { say?.Invoke("The ad is loading…"); return; }
                showAd(() => { AdUsed = true; give(); });
                return;
            }
            if (ServerSpend != null) { PayOnServer(profile, give, say); return; }
            int have = Have(profile);
            if (have < Price) { say?.Invoke("Not enough gems"); return; }
            if (profile != null) profile["gems"] = (double)(have - Price);
            give();
        }

        async void PayOnServer(IDictionary<string, object> profile, Action give, Action<string> say)
        {
            if (Have(profile) < Price) { say?.Invoke("Not enough gems"); return; }
            Paying = true;
            string err;
            try { err = await ServerSpend(); }
            catch (Exception e) { err = e.Message ?? "error"; }
            Paying = false;
            if (err == null)
            {
                if (profile != null) profile["gems"] = (double)Math.Max(0, Have(profile) - Price);
                give();
            }
            else say?.Invoke(err == "not_enough_gems" ? "Not enough gems" : "Couldn't reach the server. Try again?");
        }

        static int Have(IDictionary<string, object> p) =>
            p != null && p.TryGetValue("gems", out var g) && g is double d && !double.IsNaN(d) ? (int)d : 0;
    }

    /// <summary>The HINT button's pictures: its lip and face (RingW x RingH, the lip ButtonLook.Lip under), and for the ad
    /// look the TV (TvSize square, at TvX, TvY in the face) to rock (Rock: ±9°, 2.6 s, as the ×2's).</summary>
    public sealed class HintArt
    {
        public const string GemPicture = "Squishdoku/gem";
        public string Lip, Face, Tv;
        public float W, H, RingH, TvX, TvY, TvSize;

        /// <summary>`look` "ad" or "gems", `w` its width (dp), `size` the label's, `off` dimmed (not now).</summary>
        public static HintArt Make(string look, float w, float size = 17, bool off = false)
        {
            var a = new HintArt();
            if (look == "gems")
            {
                float lb = UiSvg.LineBox(ButtonRowItem.LabelStyle("cyan", size));
                var l = new CardArt.ButtonLook("cyan", "HINT", size, 6, 9 + Math.Max(0, 22 - lb) / 2, w) { Disabled = off };
                a.Lip = l.LipMarkup();
                a.Face = ButtonRowItem.Face(l, "cyan", ("HINT", off ? "grey" : "cyan", null, size, 0), (null, null, GemPicture, 22, -3), (Price, off ? "grey" : "cyan", null, size, 0));
                a.W = l.RingW; a.RingH = l.RingH; a.H = l.H;
                return a;
            }
            var ad = new CardArt.ButtonLook("coin", "HINT", size, 4, 9, w) { Disabled = off };
            a.TvSize = (float)Math.Round(size * 1.55f);
            ad.IconW = a.TvSize;
            a.Lip = ad.LipMarkup(); a.Face = ad.FaceMarkup();
            (a.TvX, a.TvY) = ad.IconAt(a.TvSize);
            var s = new UiSvg(a.TvSize, a.TvSize);
            s.Raw(AdRowItem.Tv(a.TvSize));
            a.Tv = s.Markup;
            a.W = ad.RingW; a.RingH = ad.RingH; a.H = ad.H;
            return a;
        }
        static readonly string Price = HintOffer.Price.ToString(System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>The TV's turn now (degrees): ±9° over 2.6 s, as the ×2's (AdRowItem's Rock).</summary>
        public static double TvTurn(double nowMs) => 9 * Math.Sin(nowMs / 2600 * 2 * Math.PI);
    }
}
