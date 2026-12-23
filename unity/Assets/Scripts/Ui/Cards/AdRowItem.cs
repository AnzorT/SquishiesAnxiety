// The ×2 on the four puzzle games' results (the user, 2026-12-14: as the park and backyard games' cards have it; Squishdoku,
// Squish Sort, Squish Stack and Squish Hop, their levels' result card (GameCards.ResultCard) and Blitz's GAME OVER
// (SdBlitzCards.Over)). A button in the coin's gold in the buttons' row, every button in the row one size (they stay that
// size when it goes): a TV rocking slowly (±9°, 2.6 s) left of "×2", its white border a countdown (AdMs, 6 s from when the
// row is in). Watching a rewarded ad (Ui/AdHook through AdOffer's hooks; free with Remove Ads, dimmed while one loads) pays the round's coins once
// more (AdOffer.Pay) and the coins line shows them doubled (IDoubles); then, or when the countdown runs out, it fades and
// shrinks away (0.5 s) and the others close up. Off Unity there are no ads: it's free.
// Speed (OPTIMIZATION.md): the face, the lip and the TV are drawn once; the TV and the button only move; the countdown is
// its own small layer, drawn again only when its step changes (90 steps, ~15 a second), its markup kept per step.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Audio;
using SquishSquad.Vector;

namespace SquishSquad.Ui.Cards
{
    /// <summary>An item that lets its card narrow (the ×2 gone): `Shrink` how far, 0..1 (in steps: the card is laid out
    /// again at each), `NarrowW` its width then.</summary>
    public interface IShrinks { double Shrink { get; } float NarrowW { get; } }

    /// <summary>A coins line that can show its coins doubled.</summary>
    public interface IDoubles { void Double(); }

    /// <summary>The ×2's offer: the coins it pays again, and how.</summary>
    public sealed class AdOffer
    {
        /// <summary>Pays `n` coins more (the player's wallet; set at start-up by Games/Shared/AccountSaves).</summary>
        public static Action<double> Pay = _ => { };
        /// <summary>The player has Remove Ads (or this build has no ads): the ×2 is free. (These three are Ui/AdHook's,
        /// set by the menu, MenuScreen.SeedGameProfiles; without it, as without ads: free.)</summary>
        public static Func<bool> AdsFree = () => true;
        /// <summary>A rewarded ad is loaded.</summary>
        public static Func<bool> Ready = () => false;
        /// <summary>Plays the ad; its callback once the reward is earned.</summary>
        public static Action<Action> Show = earned => earned();
        /// <summary>Tests: pressing it plays no ad and pays at once.</summary>
        public static bool NoAds;

        public double Coins;
        public bool Used;
        /// <summary>The card's coins line, shown doubled once it's paid.</summary>
        public IDoubles Line;

        public AdOffer(double coins) { Coins = coins; }

        /// <summary>One for `coins`, or null when there's nothing to double.</summary>
        public static AdOffer For(double coins) => coins > 0 ? new AdOffer(coins) : null;
    }

    /// <summary>A row of buttons with the ×2 at `adAt` among them (gap `gap`, each at most as wide as it's built and all
    /// one width; in a SlideIn or not).</summary>
    public sealed class AdRowItem : CardItem, IShrinks
    {
        public const double AdMs = 6000, GoneMs = 500, Wait = 400;
        const int Steps = 90;
        readonly List<CardButton> _row;
        readonly int _adAt;
        readonly float _gap;
        readonly AdOffer _offer;
        readonly CardButton _ad;
        readonly CardLayer _tv = new CardLayer("ad tv"), _ring = new CardLayer("ad ring");
        readonly Rock _rock = new Rock(9, 2600);
        readonly double _inAt;
        float _w, _want, _icon, _tvX, _tvY;
        double _t0 = double.NaN, _goneAt = double.NaN;
        int _step = -1;
        bool _free;
        readonly Dictionary<int, string> _ringSvg = new Dictionary<int, string>();

        /// <summary>`row`: the other buttons, the ×2 put in at `adAt`; `inAt`: when the row has come in (ms after the card
        /// opens: the countdown starts Wait after it).</summary>
        public AdRowItem(float gap, float marginTop, AdOffer offer, int adAt, double inAt, params CardButton[] row)
        {
            _gap = gap; MarginTop = marginTop; _offer = offer; _inAt = inAt;
            _row = new List<CardButton>(row);
            var first = row[0].Look;
            foreach (var b in row) _want = Math.Max(_want, b.Look.W);
            _ad = new CardButton(new CardArt.ButtonLook("coin", "×2", first.Size + 1, 4, first.PadV, first.Width) { FaceHeight = first.FaceHeight }, Press);
            _adAt = Math.Max(0, Math.Min(_row.Count, adAt));
            _row.Insert(_adAt, _ad);
            foreach (var b in _row) { Layers.Add(b.Lip); Layers.Add(b.Face); if (b == _ad) { Layers.Add(_ring); Layers.Add(_tv); } }
        }

        public override bool IsStatic => false;
        public override IEnumerable<CardButton> Buttons => _row;

        bool Live => double.IsNaN(_goneAt) && !_offer.Used;
        // (2026-12-23) it takes no tap till its row is in (inAt): the card finds a button by its place alone, so a tap still meant
        // for the game hit the ×2 before it could be seen, and with Remove Ads the coins were doubled at once (as YardGameArt.AdTapMs)
        bool In => !double.IsNaN(_t0) && Ticker.Default.Now >= _t0 - Wait;

        public override void Measure(float colW)
        {
            // (once: laid out again as the card narrows, the buttons keep their size; W stays the whole row's, centred)
            if (_w > 0) return;
            int n = _row.Count;
            // every one as wide as the others were built (the trio's 105, Blitz's 195), as long as the row fits
            float want = _want;
            _w = Math.Min(want, Card.Snap((colW - _gap * (n - 1)) / n));
            foreach (var b in _row)
            {
                b.Look.Width = _w;
                // (a label too long for the narrower face: smaller)
                while (b.Look.Size > 11 && UiSvg.BoxWidth(b.Look.Label, LabelOf(b.Look)) + 2 * b.Look.PadH + 12 > _w) b.Look.Size -= 0.5f;
            }
            _icon = (float)Math.Round(_ad.Look.Size * 1.55f);
            _ad.Look.IconW = _icon;
            foreach (var b in _row) b.Build();
            (_tvX, _tvY) = _ad.Look.IconAt(_icon);
            var s = new UiSvg(_icon, _icon);
            s.Raw(Tv(_icon));
            _tv.Set(s.Markup, _icon, _icon, 4);
            H = 0;
            foreach (var b in _row) H = Math.Max(H, b.H);
            W = n * _w + (n - 1) * _gap;
            _ringSvg.Clear(); _step = -1;
        }

        static TextStyle LabelOf(CardArt.ButtonLook l) => new TextStyle { Font = CardArt.Display, Size = l.Size };

        /// <summary>The TV with its play mark (the park games' card's), `icon` dp square.</summary>
        public static string Tv(double icon)
        {
            const string ring = "#8a4a00"; double k = icon / 64;
            return $"<g transform=\"translate(0 {UiSvg.F((float)(0.13 * icon))}) scale({UiSvg.F((float)k)})\"><path d=\"M22 6 L32 14 L42 4\" fill=\"none\" stroke=\"{ring}\" stroke-width=\"5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>" +
                $"<rect x=\"3\" y=\"13\" width=\"58\" height=\"38\" rx=\"9\" fill=\"#ffffff\" stroke=\"{ring}\" stroke-width=\"5\"/><path d=\"M26 22 L42 32 L26 42 Z\" fill=\"#d88b29\" stroke=\"#d88b29\" stroke-width=\"3\" stroke-linejoin=\"round\"/></g>";
        }

        // the countdown: the white band round the face, drained clockwise from the top's middle (track: the gold's dark)
        string Ring(int step)
        {
            if (_ringSvg.TryGetValue(step, out var m)) return m;
            var L = _ad.Look;
            float i = 4, w = L.RingW - 2 * i, h = L.RingH - 2 * i, r = h / 2, mx = L.RingW / 2;
            double per = 2 * (w - 2 * r) + Math.PI * 2 * r, left = 1 - step / (double)Steps;
            string F(double v) => UiSvg.F((float)v);
            string d = $"M{F(mx)} {F(i)} H{F(i + w - r)} A{F(r)} {F(r)} 0 0 1 {F(i + w - r)} {F(i + h)} H{F(i + r)} A{F(r)} {F(r)} 0 0 1 {F(i + r)} {F(i)} H{F(mx)}";
            m = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(L.RingW)}\" height=\"{F(L.RingH)}\" viewBox=\"0 0 {F(L.RingW)} {F(L.RingH)}\">" +
                $"<path d=\"{d}\" fill=\"none\" stroke=\"#c27a12\" stroke-width=\"3\"/>" +
                (left > 0 ? $"<path d=\"{d}\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-dasharray=\"{F(per * left)} {F(per + 2)}\"/>" : "") + "</svg>";
            _ringSvg[step] = m;
            return m;
        }

        /// <summary>How far it's gone (0..1, eased), at the clock's now.</summary>
        double Gone(double now)
        {
            double left = double.IsNaN(_t0) ? 1 : 1 - Math.Max(0, now - _t0) / AdMs;
            double end = !double.IsNaN(_goneAt) ? _goneAt : left <= 0 ? _t0 + AdMs : double.NaN;
            if (double.IsNaN(end)) return 0;
            double g = Math.Max(0, Math.Min(1, (now - end) / GoneMs));
            return g * g * (3 - 2 * g);
        }

        /// <summary>The card narrows with it (the user, 2026-12-14: "the game over popup doesn't change its width"), in 14
        /// steps over its 0.5 s, as the park games' card.</summary>
        public double Shrink => Math.Round(Gone(Ticker.Default.Now) * 14) / 14;
        public float NarrowW => (_row.Count - 1) * _w + (_row.Count - 2) * _gap;

        public override void Mount()
        {
            _rock.Mount();
            _t0 = Ticker.Default.Now + _inAt + Wait;
            _goneAt = _offer.Used ? Ticker.Default.Now - GoneMs : double.NaN;
            _free = AdOffer.AdsFree();
        }
        public override void Unmount() { base.Unmount(); _rock.Unmount(); }

        void Press()
        {
            if (!Live || !In) return;
            if (!_free && !AdOffer.NoAds && !AdOffer.Ready()) return;
            Action earned = () =>
            {
                if (_offer.Used) return;
                _offer.Used = true;
                AdOffer.Pay(_offer.Coins);
                _offer.Line?.Double();
                Snd.Play("sd_coinTick");
                Snd.Play("sd_perfect");
                if (double.IsNaN(_goneAt)) _goneAt = Ticker.Default.Now;
            };
            if (_free || AdOffer.NoAds) earned(); else AdOffer.Show(earned);
        }

        /// <summary>Tests: as if its ad was watched.</summary>
        public void TestDouble() { bool f = _free; _free = true; Press(); _free = f; }

        public override void Place(Affine card, float opacity)
        {
            double now = Ticker.Default.Now;
            double left = double.IsNaN(_t0) ? 1 : 1 - Math.Max(0, now - _t0) / AdMs;
            if (left <= 0 && double.IsNaN(_goneAt)) _goneAt = _t0 + AdMs;
            double g = double.IsNaN(_goneAt) ? 0 : Math.Max(0, Math.Min(1, (now - _goneAt) / GoneMs)), ge = g * g * (3 - 2 * g);
            bool ready = _free || AdOffer.NoAds || AdOffer.Ready();
            _ad.Off = !Live || !ready;
            var (m, o) = Box(card, opacity);
            // the row closes up round the ×2 as it goes: its slot and one gap shrink to nothing
            int n = _row.Count;
            float total = (n - 1) * (_w + _gap) + (float)((_w + _gap) * (1 - ge)) - _gap;
            float x = (W - total) / 2;
            foreach (var b in _row)
            {
                if (b != _ad) { b.Place(m * Affine.Translate(Card.Snap(x), 0), o); x += _w + _gap; continue; }
                float k = (float)(1 - 0.4 * ge), ao = (float)(o * (1 - ge) * (ready || !Live ? 1 : 0.55));
                var at = m * Affine.Translate(x - (float)(_w * ge / 2), 0) * Fx.About(_w, b.H, Affine.ScaleBy(k, k));
                b.Place(at, ao);
                int step = Live ? (int)Math.Round((1 - Math.Max(0, Math.Min(1, left))) * Steps) : Steps;
                if (step != _step) { _step = step; _ring.Set(Ring(step), b.Look.RingW, b.Look.RingH, 2); }
                var whole = at * b.Press.Local(b.W, b.H);
                _ring.Transform = whole; _ring.Opacity = ao;
                _tv.Transform = whole * Affine.Translate(_tvX, _tvY) * _rock.Local(_icon, _icon);
                _tv.Opacity = ao;
                x += (float)((_w + _gap) * (1 - ge));
            }
        }
    }
}
