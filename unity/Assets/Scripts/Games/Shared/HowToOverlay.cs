// HOW TO PLAY as pages of pictures (Ui/Cards/HowToCard: three pictures a page, a short line each, the arrows or a swipe,
// GOT IT!) over a screen that draws itself as ScreenPieces (IScreenView: Bubble Scrub, Feed Squad, Dance Machine; Squish
// Time's own pieces), the user, 2026-12-16: "for the games that need it, make pictures, less text". The screen keeps one,
// opens it from its "?" orb (HelpOrb) and on the first visit (FirstTime: once per device), gives it the touches first
// (it takes them all while it's up) and adds its pieces last, on top.
// Drawing (OPTIMIZATION.md): the card's layers as they are, one piece each, drawn again only when a layer's markup changes
// (a page turned: its pictures one a frame); the card's opening and closing only move and fade them. Pure C#, no
// UnityEngine; the clock is Ticker.Default (ScreenViewHost's).
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Games.Shared
{
    public sealed class HowToOverlay
    {
        /// <summary>Whether HOW TO PLAY `key` was shown on this device, and that it was (Unity: PlayerPrefs, set by the
        /// hosts; null: never shown by itself).</summary>
        public static Func<string, bool> WasSeen;
        public static Action<string> MarkSeen;

        /// <summary>The "?" orb (62 x 66 dp, the Sleepover's and Bubble Scrub's BACK orb's look).</summary>
        public const string HelpOrb = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"62\" height=\"66\" viewBox=\"0 0 62 66\"><circle cx=\"31\" cy=\"35\" r=\"31\" fill=\"#4a2a18\"/><circle cx=\"31\" cy=\"31\" r=\"31\" fill=\"#6e3c1b\"/><circle cx=\"31\" cy=\"31\" r=\"27.5\" fill=\"#fff\"/><circle cx=\"31\" cy=\"31\" r=\"24.5\" fill=\"#f98a37\"/><path d=\"M23.5 24.5a7.5 7.5 0 1 1 11 6.6c-2.4 1.3-3.5 2.6-3.5 5.4\" stroke=\"#fff\" stroke-width=\"5\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><circle cx=\"31\" cy=\"44.5\" r=\"3.3\" fill=\"#fff\"/></svg>";

        readonly string _key;
        readonly float _w, _h;
        readonly Func<HowToStep[][]> _pages;
        Card _card;
        readonly Dictionary<CardLayer, string> _ids = new Dictionary<CardLayer, string>();
        int _n;

        /// <summary>GOT IT! (or back) closed it.</summary>
        public Action OnClose;

        /// <summary>`key`: the game's ("bath", "feed", "machine", "squish"), for FirstTime and the pieces' ids; the
        /// screen `w` x `h` dp; `pages`: the game's *HowTo.Pages.</summary>
        public HowToOverlay(string key, float w, float h, Func<HowToStep[][]> pages) { _key = key; _w = w; _h = h; _pages = pages; }

        /// <summary>Up (or closing): it takes the touches while Open.</summary>
        public bool Open => _card != null && _card.Visible;
        public bool Shown => _card != null && _card.Shown;
        public Card Card => _card;

        public void Show()
        {
            if (_card == null) { _card = HowToCard.Build(_w, _h, _pages(), Close); _ids.Clear(); }
            _card.Show();
            MarkSeen?.Invoke(_key);
        }

        /// <summary>Opens it if this device hasn't shown it yet; whether it did.</summary>
        public bool FirstTime()
        {
            if (WasSeen == null || WasSeen(_key)) return false;
            Show();
            return true;
        }

        public void Close()
        {
            if (!Open) return;
            _card.Hide();
            OnClose?.Invoke();
        }

        /// <summary>Its pieces, on top of `list` (call last, every frame).</summary>
        public void AddPieces(List<ScreenPiece> list)
        {
            if (_card == null) return;
            // (closed and gone: let the card and its pictures go; built again if opened again)
            if (!_card.Shown) { _card = null; _ids.Clear(); HowToArt.ForgetPoses(); return; }
            _card.Update();
            foreach (var l in _card.Layers())
            {
                if (!l.Visible || l.Opacity <= 0 || l.Markup == null) continue;
                if (!_ids.TryGetValue(l, out var id)) _ids[l] = id = "howto " + _key + " " + _n++;
                // (the dim: one colour stretched, not a whole-screen SVG: OPTIMIZATION.md)
                list.Add(new ScreenPiece { Id = id, Svg = l.Solid == null ? l.Markup : null, Solid = l.Solid, W = l.W, H = l.H, Margin = l.Margin, Transform = l.Transform, Opacity = l.Opacity });
            }
        }

        // the touches: all of them while it's up
        public bool Down(float x, float y) { if (!Open) return false; _card.Down(x, y); return true; }
        public bool Move(float x, float y) => Open;
        public bool Up(float x, float y) { if (!Open) return false; _card.Up(x, y); return true; }
    }
}
