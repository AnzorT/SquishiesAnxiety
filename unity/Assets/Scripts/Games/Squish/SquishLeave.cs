// Stress Squish's way out (2026-12-28, the user: "the popup needs to be the same as in the other minigames, don't create a new
// one"): the park's quick games' own two cards, not cards of its own:
//   LEAVE THE GAME?  GameCards.LeaveCard (KEEP PLAYING / LEAVE), in the park's CardOverlay
//   Your coins       the park and yard games' results card (YardGameModel.ResultAlone): the coins, its x2 for a video (a
//                    countdown round it), Park games / Play again, the banner's room kept under it
// Its pieces as ScreenPieces (SquishTime shows them), each drawn once, then only moved and faded. No UnityEngine
// (tools/unity/squish-test: leave).
using System;
using System.Collections.Generic;
using SquishSquad.Audio;
using SquishSquad.Games.Shared;
using SquishSquad.Games.Yard;
using SquishSquad.Games.Yard.View;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Games.Squish
{
    public sealed class SquishLeave
    {
        readonly YardGameModel _gm;
        readonly CardOverlay _ask;
        readonly YardUi _ui = new YardUi { Phase = "play" };
        readonly Dictionary<string, ScreenPiece> _mine = new Dictionary<string, ScreenPiece>();
        string _press; bool _onAsk, _doubled, _noAd; int _coins;

        /// <summary>The coins won since the game (or Play again) began; out to the park; on with the squishing.</summary>
        public Func<int> Won; public Action Out, Again;
        /// <summary>The x2: the coins to pay once more.</summary>
        public Action<int> Doubled;
        /// <summary>Whether the player has no ads (Remove Ads).</summary>
        public Func<bool> AdsFree = () => true;

        public SquishLeave(float w, float h)
        {
            _gm = new YardGameModel(w, h);
            _ask = new CardOverlay("leave", () => GameCards.LeaveCard(w, h, () => { Snd.Play("tap"); _ask.Close(); }, () => { Snd.Play("tap"); _ask.Close(); Coins(); }));
        }

        public bool Asking => _ask.Open;
        public bool Result => _ui.Phase == "result";
        /// <summary>A card is up: it takes every touch, the game waits.</summary>
        public bool Up => Asking || Result;

        /// <summary>The back button: asks; on the ask, stays; on the coins' card, out.</summary>
        public void Back()
        {
            Snd.Play("tap");
            if (Result) Out?.Invoke(); else if (Asking) _ask.Close(); else _ask.Show();
        }

        void Coins()
        {
            _coins = Math.Max(0, Won?.Invoke() ?? 0); _doubled = false; _press = null; _noAd = AdHook.Hidden();
            _ui.Phase = "result";
            _ui.Res = new YardUi.Result { Title = "Your coins" };
            _ui.Res.Buttons.Add("Park games"); _ui.Res.Buttons.Add("Play again");
            if (!_noAd) AdHook.Ready();   // (its ad starts loading now)
            Snd.Play(_coins > 0 ? "sd_confetti" : "sd_timeUp");
        }

        /// <summary>The cards' pieces, on top of `list` (every frame, last).</summary>
        public void AddPieces(List<ScreenPiece> list, double now)
        {
            if (Result)
            {
                bool free = AdsFree();
                _ui.Res.Paid(_coins, _doubled, free || AdHook.Ready());
                if (_noAd) _ui.Res.Ad = 0;   // (level 1: no ×2 yet, AdHook.Hidden)
                foreach (var d in _gm.ResultAlone(_ui, now))
                {
                    if (d.Opacity <= 0.003) continue;
                    int k = d.Key.IndexOf('|'); string id = k > 0 ? d.Key.Substring(0, k) : d.Key;
                    if (!_mine.TryGetValue(id, out var p)) _mine[id] = p = new ScreenPiece { Id = "y:" + id };
                    double K = _gm.G.K;
                    p.Svg = d.Svg; p.W = (float)(d.W * K); p.H = (float)(d.H * K); p.Margin = (float)(d.Margin * K);
                    p.Transform = d.M; p.Opacity = (float)d.Opacity; p.Sweep = d.Sweep;
                    list.Add(p);
                }
            }
            _ask.AddPieces(list);
        }

        public void Down(float x, float y)
        {
            _onAsk = _ask.Down(x, y);
            if (!_onAsk && Result) _gm.Held = _press = _gm.Hit(x, y);
        }
        public void Move(float x, float y) { if (_press != null) _gm.Held = _gm.Hit(x, y) == _press ? _press : null; }
        public void Lift(float x, float y)
        {
            if (_onAsk) { _onAsk = false; _ask.Up(x, y); return; }
            var pr = _press; _press = null; _gm.Held = null;
            if (pr == null || !Result || _gm.Hit(x, y) != pr) return;
            if (pr == "res:0") { Snd.Play("tap"); Out?.Invoke(); }
            else if (pr == "res:1") { Snd.Play("tap"); _ui.Phase = "play"; _gm.ResultAlone(_ui, 0); Again?.Invoke(); }
            else if (pr == "res:ad") WatchAd();
        }

        void WatchAd()
        {
            if (_coins <= 0 || _doubled || _noAd) return;
            if (AdsFree()) Twice(); else if (AdHook.Ready()) { Snd.Play("tap"); AdHook.Show(Twice); }
        }
        void Twice()
        {
            if (_doubled || !Result) return;
            _doubled = true;
            Doubled?.Invoke(_coins);
            Snd.Play("sd_confetti");
        }
        /// <summary>(tests) the middle of a control on the coins' card (dp): "res:0", "res:1", "res:ad"; null: not there.</summary>
        public (float x, float y)? TestHit(string id)
        {
            foreach (var h in _gm.Hits) if (h.id == id) return ((float)((h.x + h.w / 2) * _gm.G.K), (float)((h.y + h.h / 2) * _gm.G.K));
            return null;
        }
    }
}
