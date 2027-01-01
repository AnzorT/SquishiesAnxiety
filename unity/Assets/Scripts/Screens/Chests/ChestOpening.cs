// A chest being opened over a screen (ShopScreen.js / LevelRoadScreen.js `smash` + VaultLoader): the smash comes up at
// once on the chest that was tapped (its server answer on its way), "To the treasure vault" over it until the smash is
// ready: drawn once under it and the server's answer in (2026-12-05: the vault's coin walks with that loading; an
// answer later than ANSWER_MAX isn't waited for: the smash holds a tap until it lands, as before). The answer fills
// the smash in when it lands (no answer: an error, the opening ends); COLLECT opens the next chest of a bundle or a
// claim (Rolled) on the same page, or ends it (OnDone, with each result collected: the host's toast).
// The gem jar (req.IsJar, 2026-12-08): "To the crystal cave" (VaultView's gem look), then the jar smashed in the crystal cave
// (ChestSmashView.StartJar); nothing to wait for (its gems were granted with the purchase); COLLECT hands the purchase's
// answer (req.Grant) to OnCollected and ends it. A gem pack bought (req.IsPack, 2026-12-26): the same, the pack itself smashed
// (ChestSmashView.StartPack). A coin pack (2026-12-27): "To the treasure vault" as for a chest, then as a gem pack, in the treasury.
using System;
using System.Collections.Generic;
using SquishSquad.Anim;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Screens
{
    public sealed class ChestOpening : IScreenView
    {
        readonly Ticker _t;
        public readonly ChestSmashView Smash;
        VaultView _vault;
        readonly Queue<IDictionary<string, object>> _queue = new Queue<IDictionary<string, object>>();
        IDictionary<string, object> _current;
        bool _shown, _painted, _answered;
        const double ANSWER_MAX = 10000;
        public Action<IDictionary<string, object>> OnCollected;
        public Action OnDone;
        public bool Finished { get; private set; }
        /// <summary>The vault's loading screen is still up (taps don't reach the smash).</summary>
        public bool VaultUp => _vault != null;

        /// <summary>`buddyKey`: the player's squishy's picture in the vault's coin (null: a paw). `random`: the engine's
        /// generator (default: seeded from the clock).</summary>
        public ChestOpening(ChestRequest req, float w, float h, Ticker ticker, string buddyKey, Func<double> random = null)
        {
            _t = ticker;
            Smash = new ChestSmashView(w, h, ticker, random ?? new XorShift((uint)(Environment.TickCount | 1)).Next);
            _vault = new VaultView(w, h, ticker, buddyKey, (int)(DateTime.Now.Ticks % VaultView.TIPS.Length), (req.IsJar || req.IsPack) && !ChestSmashView.IsCoins(req.Group));
            _vault.OnDone = () => _vault = null;
            Smash.OnShown = () => _shown = true;   // (painted: once its pieces have gone to the screen, Pieces)
            Smash.OnCollect = Collect;
            if (req.IsPack)
            {
                _answered = true;
                _current = req.Grant ?? new Dictionary<string, object> { ["granted"] = ChestSmashView.IsCoins(req.Group) ? "coins" : "gems", [ChestSmashView.IsCoins(req.Group) ? "coins" : "gems"] = req.JarGems };
                Smash.StartPack(req.Group, req.PackName, req.JarGems, Prof.Truthy(Prof.Get(_current, "doubled")));
            }
            else if (req.IsJar)
            {
                _answered = true;
                _current = req.Grant ?? new Dictionary<string, object> { ["granted"] = "gems", ["gems"] = req.JarGems, ["offer"] = "jar" };
                Smash.StartJar(req.JarGems);
            }
            else if (req.Rolled != null && req.Rolled.Count > 0)
            {
                _answered = true;
                foreach (var r in req.Rolled) _queue.Enqueue(r);
                Next();
            }
            else
            {
                Smash.Start(req.Group, req.Size, null);
                // (past ANSWER_MAX the vault stops waiting for it: counted as in, for the vault only)
                _t.SetTimeout(() => { _answered = true; Loaded(); }, ANSWER_MAX);
                Await(req);
            }
            Loaded();
        }

        // the vault's coin: half the loading for the smash drawn, half for the answer; both in: ready
        void Loaded()
        {
            if (_vault == null) return;
            _vault.Loading((_painted ? 0.5 : 0) + (_answered ? 0.5 : 0));
            if (_painted && _answered) _vault.Ready();
        }

        async void Await(ChestRequest req)
        {
            IDictionary<string, object> r = null;
            try { r = req.Result != null ? await req.Result : null; } catch (Exception) { }
            if (r == null) { Finish(); return; }
            _answered = true;
            Loaded();
            _current = r;
            // the answer for the chest up, or a chest of its own (another group or size)
            if (Prof.Str(Prof.Get(r, "group")) == req.Group && Prof.Str(Prof.Get(r, "size")) == req.Size) Smash.Fill(r);
            else Smash.Start(Prof.Str(r["group"]), Prof.Str(r["size"]), r);
        }

        void Next()
        {
            _current = _queue.Dequeue();
            Smash.Start(Prof.Str(_current["group"]), Prof.Str(_current["size"]), _current);
        }

        void Collect()
        {
            Audio.Snd.Play("coinShower");
            if (_current != null) OnCollected?.Invoke(_current);
            if (_queue.Count > 0) { Next(); return; }
            Finish();
        }

        void Finish()
        {
            if (Finished) return;
            Finished = true;
            // stop everything the smash and the vault keep re-registering on the host screen's ticker: the opening
            // is dropped after this, but the ticker lives on (the whole screen), so loops left running pile up
            // with every chest opened until the frame rate and the memory give out (OPTIMIZATION.md)
            Smash.Closed = true;
            _vault?.Close();
            OnDone?.Invoke();
        }

        // The smash is on screen: from the vault's first whole frame on (2026-12-28: it was drawn as soon as it was made,
        // under a vault still fading in, so its room flashed through the first ~0.1 s of every chest and pack opened)
        bool SmashUp => _shown && (_painted || _vault == null || _vault.Opaque);

        /// <summary>This frame's pieces cover the whole screen, opaque: the smash is up (its room, the whole screen at
        /// opacity 1, comes first in its pieces) or the vault is, whole (not fading in or out).</summary>
        public bool Covers => !Finished && (SmashUp || (_vault != null && _vault.Opaque));

        public List<ScreenPiece> Pieces()
        {
            var list = new List<ScreenPiece>();
            // (unseen until it has painted: the vault covers it)
            if (SmashUp)
            {
                list.AddRange(Smash.Pieces());
                // (drawn under the vault as these go to the screen, this frame)
                if (!_painted) { _painted = true; Loaded(); }
            }
            if (_vault != null) list.AddRange(_vault.Pieces());
            return list;
        }

        public void Down(float x, float y) { if (_vault == null) Smash.Down(x, y); }
        public void Move(float x, float y) { if (_vault == null) Smash.Move(x, y); }
        public void Up(float x, float y) { if (_vault == null) Smash.Up(x, y); }
    }

    /// <summary>A screen with a chest opening over it (the Shop, the Level Road): taps go to the opening while it's up.</summary>
    public sealed class WithChests : IScreenView, IWheel
    {
        public readonly IScreenView Under;
        public ChestOpening Opening;
        /// <summary>A page over all of it, opaque (GrownUpFlow; null: none): only it is drawn and touched while it's up.</summary>
        public IScreenView Over;
        public WithChests(IScreenView under) { Under = under; }
        public List<ScreenPiece> Pieces()
        {
            if (Over != null) return Over.Pieces();
            // (a finished opening's pieces leave this frame's list, so its cards' pictures can go now; one opened as a
            // screen of its own keeps its last card till the next chest starts: ChestSmashView.Start)
            if (Opening != null && Opening.Finished) { Opening = null; ChestSmashView.ForgetCards(); }
            // (under an opening that covers the screen, the screen under it isn't built or drawn: 2026-11-29; its pieces
            // are hidden meanwhile and come back as they were)
            if (Opening != null && Opening.Covers) return Opening.Pieces();
            var l = Under.Pieces();
            if (Opening != null) l.AddRange(Opening.Pieces());
            return l;
        }
        public void Down(float x, float y) { if (Over != null) Over.Down(x, y); else if (Opening != null) Opening.Down(x, y); else Under.Down(x, y); }
        public void Move(float x, float y) { if (Over != null) Over.Move(x, y); else if (Opening != null) Opening.Move(x, y); else Under.Move(x, y); }
        public void Up(float x, float y) { if (Over != null) Over.Up(x, y); else if (Opening != null) Opening.Up(x, y); else Under.Up(x, y); }
        public void Wheel(float x, float y, float dy) { if (Over == null && Opening == null && Under is IWheel w) w.Wheel(x, y, dy); }
    }
}
