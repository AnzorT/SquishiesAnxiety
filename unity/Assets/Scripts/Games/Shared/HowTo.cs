// HOW TO PLAY before a game starts, as the yard games show it (2026-12-19, the user: "all the mini games need to have a
// how to play like the yard mini games do"; "once user finishes with how to play we launch him in the game"): the
// app's cream card (HowToArt.Card: the gold title, the rules in orange discs, GOT IT!) popping in over a warm dim,
// GOT IT! closing it (a short fade) and starting the game (OnDone). Every touch goes to it while it's up.
// Used by the games that had none: Squish Time (Games/Squish/SquishTime.cs) and the kitchen feeding game
// (Games/Feed/FeedView.cs). Plain C#, sizes in dp (y down, the screen's top-left at 0, 0).
//   var h = new HowTo(rules, wDp, hDp, nowMs) { OnDone = Start };
//   each frame: list.AddRange(h.Pieces(nowMs)) while h.Open; touches: h.Down / h.Move / h.Up.
// OPTIMIZATION.md: the card is drawn once (twice with its pressed button), the dim is a solid colour (no SVG), the pop
// and the fade only move and fade them.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;

namespace SquishSquad.Games.Shared
{
    public sealed class HowTo
    {
        public const string Dim = "rgba(50,24,6,0.55)";
        const double PopMs = 350, DimMs = 200, CloseMs = 180;
        static readonly Func<double, double> Pop = SquishSquad.Anim.Easing.Bezier(0.2, 1.4, 0.4, 1);

        public readonly HowToArt.Card Card;
        /// <summary>GOT IT! pressed: the card has gone (after its fade). Called once.</summary>
        public Action OnDone;
        /// <summary>Up (until GOT IT!'s fade is over).</summary>
        public bool Open { get; private set; } = true;
        /// <summary>The card's place on the screen (dp).</summary>
        public readonly double X, Y;

        readonly float _w, _h;
        readonly double _t0;
        double _closeAt = -1;
        bool _down, _held;
        readonly ScreenPiece _dim, _card;
        readonly List<ScreenPiece> _list = new List<ScreenPiece>(2);

        /// <param name="rules">The rules, one a disc (a sentence or two each).</param>
        public HowTo(IList<string> rules, float wDp, float hDp, double nowMs, string id = "howto")
        {
            _w = wDp; _h = hDp; _t0 = nowMs;
            // the yard frame's unit on a phone (its 1cqh: 0.97 % of the screen's height), the card as wide as the yard's
            // sheet is on a phone held sideways, smaller if it wouldn't fit the screen
            double cq = hDp * 0.97 / 100, w = Math.Min(wDp * 0.62, 98 * cq);
            var c = new HowToArt.Card(rules, w, cq);
            double maxH = hDp * 0.9;
            if (c.H > maxH) { double k = maxH / c.H; c = new HowToArt.Card(rules, w * k, cq * k); }
            Card = c;
            X = Math.Round((wDp - c.W) / 2); Y = Math.Round((hDp - c.H) / 2);
            _dim = new ScreenPiece { Id = id + " dim", Color = Dim, W = wDp, H = hDp, Margin = 0 };
            _card = new ScreenPiece { Id = id + " card", W = (float)c.W, H = (float)c.H, Margin = (float)(14 * cq) };
        }

        /// <summary>The dim and the card this frame (empty once it's gone).</summary>
        public List<ScreenPiece> Pieces(double nowMs)
        {
            _list.Clear();
            if (!Open) return _list;
            double fade = 1;
            if (_closeAt >= 0)
            {
                fade = 1 - (nowMs - _closeAt) / CloseMs;
                if (fade <= 0) { Open = false; var done = OnDone; OnDone = null; done?.Invoke(); return _list; }
            }
            double t = nowMs - _t0;
            _dim.Opacity = (float)(Math.Min(1, Math.Max(0, t / DimMs)) * fade);
            _list.Add(_dim);
            // ygPop .35s cubic-bezier(.2,1.4,.4,1): scale 0.7 -> 1, opacity 0 -> 1
            double p = Math.Min(1, Math.Max(0, t / PopMs)), e = Pop(p), k = 0.7 + 0.3 * e;
            double cx = X + Card.W / 2, cy = Y + Card.H / 2;
            _card.Svg = Card.Svg(_held);
            _card.Transform = Affine.Translate(cx, cy) * Affine.ScaleBy(k, k) * Affine.Translate(-Card.W / 2, -Card.H / 2);
            _card.Opacity = (float)(Math.Min(1, Math.Max(0, e)) * fade);
            _list.Add(_card);
            return _list;
        }

        bool OnButton(double x, double y) => x >= X + Card.BtnX && x <= X + Card.BtnX + Card.BtnW && y >= Y + Card.BtnY && y <= Y + Card.BtnY + Card.BtnH;

        /// <summary>A finger down (dp). True: the how-to took it (always, while it's up).</summary>
        public bool Down(double x, double y)
        {
            if (!Open) return false;
            if (_closeAt < 0) { _down = true; _held = OnButton(x, y); }
            return true;
        }
        public bool Move(double x, double y)
        {
            if (!Open) return false;
            if (_down && _closeAt < 0) _held = OnButton(x, y);
            return true;
        }
        /// <summary>A finger up (dp): on GOT IT! the card fades and OnDone follows. `nowMs`: the clock.</summary>
        public bool Up(double x, double y, double nowMs)
        {
            if (!Open) return false;
            bool go = _down && _closeAt < 0 && OnButton(x, y);
            _down = false; _held = false;
            if (go) { _closeAt = nowMs; Pressed?.Invoke(); }
            return true;
        }
        /// <summary>GOT IT! tapped (a sound).</summary>
        public Action Pressed;

        /// <summary>The rules the games show.</summary>
        public static class Rules
        {
            public static readonly string[] SquishTime =
            {
                "Press and hold your squishy to squish it. Use two fingers to turn it around.",
                "Keep your finger moving while you squish to earn coins. They're yours when you let go.",
                "Be gentle! Too many quick jabs and your squishy gets upset. The gear sets how squishy it feels.",
            };
            public static readonly string[] Feed =
            {
                "Pick up a food from a plate and hold it near your squishy: it shows you how much it wants it.",
                "Let go over your squishy and it eats it. Its favourites fill its meter the most.",
                "Use the arrows at the top to feed someone else from your squad.",
            };
        }
    }
}
