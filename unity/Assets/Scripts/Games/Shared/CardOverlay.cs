// A card (Ui/Cards: GameCards' and the like) over a screen that draws itself as ScreenPieces (IScreenView): the
// Game Park quick games' LEAVE THE GAME? (2026-12-19, the user: "back button: are you sure? prompt"). As HowToOverlay:
// the screen keeps one, gives it the touches first while it's up (it takes them all) and adds its pieces last, on top;
// built when shown, let go once it has closed.
// Drawing (OPTIMIZATION.md): the card's layers as they are, one piece each, drawn again only when a layer's markup
// changes; its opening and closing only move and fade them. Pure C#, no UnityEngine.
using System;
using System.Collections.Generic;
using SquishSquad.Ui.Cards;
using SquishSquad.Ui.Screens;

namespace SquishSquad.Games.Shared
{
    public sealed class CardOverlay
    {
        readonly string _key;
        readonly Func<Card> _make;
        Card _card;
        readonly Dictionary<CardLayer, string> _ids = new Dictionary<CardLayer, string>();
        int _n;

        /// <summary>`key`: its pieces' ids; `make`: the card (built each time it's shown).</summary>
        public CardOverlay(string key, Func<Card> make) { _key = key; _make = make; }

        /// <summary>Up (or closing): it takes the touches while Open.</summary>
        public bool Open => _card != null && _card.Visible;

        public void Show()
        {
            if (Open) return;
            _card = _make(); _ids.Clear();
            _card.Show();
        }

        public void Close() { if (Open) _card.Hide(); }

        /// <summary>Its pieces, on top of `list` (call last, every frame).</summary>
        public void AddPieces(List<ScreenPiece> list)
        {
            if (_card == null) return;
            if (!_card.Shown) { _card = null; _ids.Clear(); return; }
            _card.Update();
            foreach (var l in _card.Layers())
            {
                if (!l.Visible || l.Opacity <= 0 || l.Markup == null) continue;
                if (!_ids.TryGetValue(l, out var id)) _ids[l] = id = "card " + _key + " " + _n++;
                list.Add(new ScreenPiece { Id = id, Svg = l.Solid == null ? l.Markup : null, Solid = l.Solid, W = l.W, H = l.H, Margin = l.Margin, Transform = l.Transform, Opacity = l.Opacity });
            }
        }

        public bool Down(float x, float y) { if (!Open) return false; _card.Down(x, y); return true; }
        public bool Move(float x, float y) => Open;
        public bool Up(float x, float y) { if (!Open) return false; _card.Up(x, y); return true; }
    }
}
