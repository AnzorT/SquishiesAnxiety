// PLAY on Squish Time asks first (the user, 2026-12-15): "HOW DO YOU WANT TO SQUISH?", a 3D character (the squish
// card on the sky) or a 2D character (its own rig, with its pokes and its hold & squish, in the cozy playroom). A
// wooden card over the menu, the screen dimmed under it, popping in; a tap on a choice (it shrinks while held) opens
// Squish Time in that one (OnPick), the ✕, a tap off the card or Android's back closes it (OnCancel). Its pictures are
// drawn once (SquishPlayArt); only their transforms and opacities move.
//   var p = SquishPick.Create(parent, creatureKey); p.OnPick = twoD => ...; p.OnCancel = ...;
using System;
using System.Collections.Generic;
using SquishSquad.Screens;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Games.Squish
{
    public sealed class SquishPick : MonoBehaviour, SquishSquad.Audio.IMenuMusicPlace
    {
        /// <summary>The 2D / 3D choice is the game's menu, over the park: the menu's music plays on (MenuScreen.FollowMusic).</summary>
        public bool MenuMusic => true;
        public Action<bool> OnPick;
        public Action OnCancel;

        static SquishPick _up;
        /// <summary>The 2D choice's box (screen dp) while the card is up and has popped in; null otherwise (the first-run
        /// tutorial lights it: App/Tutorial.cs).</summary>
        public static SquishSquad.Screens.TutBox? TwoDBox
        {
            get
            {
                if (_up == null || _up._angry || _up._outAt >= 0 || _up._t0 < 0 || Time.unscaledTimeAsDouble * 1000 - _up._t0 < InMs) return null;
                var b = _up.TileBox(1);
                return new SquishSquad.Screens.TutBox(b.X, b.Y, b.W, b.H);
            }
        }
        void OnEnable() => _up = this;
        void OnDisable() { if (_up == this) _up = null; }

        const int Order = 15000;   // (over the menu's pieces and its pages; under the screen stand-in's 20000)
        const double InMs = 260, OutMs = 160;
        string _key;
        float _w, _h;
        UiPiece _dim, _panel, _close;
        readonly UiPiece[] _tiles = new UiPiece[2];
        double _t0 = -1, _outAt = -1;
        int _picked = -2;   // -2 none yet, -1 closed, 0 3D, 1 2D
        int _down = -9;     // what the finger went down on (-1 the ✕, 0 / 1 a tile, 9 off the card)
        Vector2 _now;
        // (2026-12-19) Stress Squish resting after he kicked the player out (SquishAnger): the card says why and how long
        bool _angry;
        UiPiece _clock;
        int _clockS = -2;
        float _clockW, _clockH;

        /// <summary>A creature's name (the roster's), else its key.</summary>
        public static string NameOf(string key)
        {
            try
            {
                Roster.ReadText ??= p => Resources.Load<TextAsset>(p)?.text;
                foreach (var c in Roster.All) if (c.Key == key) return c.Name;
            }
            catch (Exception) { }
            return string.IsNullOrEmpty(key) ? "Your squishy" : char.ToUpperInvariant(key[0]) + key.Substring(1);
        }

        public static SquishPick Create(Transform parent, string creatureKey)
        {
            var go = new GameObject("Squish pick");
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<SquishPick>();
            p._key = creatureKey;
            return p;
        }

        void Start()
        {
            _w = Screen.width / UiPiece.PxPerDp; _h = Screen.height / UiPiece.PxPerDp;
            SquishPlayArt.PlayroomSvg ??= (w, h) => SquishSquad.Games.Squishdoku.Rooms.Svg("living", "day", w, h, true);
            string pic = null; (float, float, float, float) frame = (0, 0, 1, 1);
            try { pic = Roster.Picture(new Creature { Key = _key }); frame = Roster.PictureFrame(_key); } catch (Exception) { pic = null; }
            _angry = SquishAnger.LeftMs > 0;
            _dim = Make("pick dim", Order, SquishHudArt.Dim(_w, _h, _angry ? "rgba(70,10,6,0.6)" : "rgba(40,20,6,0.55)"), _w, _h, 0);
            if (_angry)
            {
                string who = string.IsNullOrEmpty(SquishAnger.Who) ? _key : SquishAnger.Who;
                if (who != _key) try { pic = Roster.Picture(new Creature { Key = who }); frame = Roster.PictureFrame(who); } catch (Exception) { pic = null; }
                _panel = Make("pick angry", Order + 1, SquishPlayArt.AngryPanel(NameOf(who), pic, frame), SquishPlayArt.PickW, SquishPlayArt.PickH, 8);
                _clock = UiPiece.Create(transform, "pick clock", Order + 2);
                SquishSquad.Audio.Snd.Play("squish/angry");
            }
            else
            {
                _panel = Make("pick card", Order + 1, SquishPlayArt.PickPanel(), SquishPlayArt.PickW, SquishPlayArt.PickH, 8);
                for (int i = 0; i < 2; i++) _tiles[i] = Make("pick " + (i == 0 ? "3D" : "2D"), Order + 2, SquishPlayArt.Tile(i == 1, pic, frame), SquishPlayArt.TileW, SquishPlayArt.TileH + 5, 6);
            }
            _close = Make("pick close", Order + 3, SquishPlayArt.Close(), SquishPlayArt.CloseSize, SquishPlayArt.CloseSize + 3, 4);
            Place(0);
        }

        UiPiece Make(string name, int order, string svg, float w, float h, float margin)
        {
            var p = UiPiece.Create(transform, name, order);
            p.SetSvg(svg, w, h, margin);
            return p;
        }

        // the card's top-left on the screen
        float CardX => (float)Math.Round((_w - SquishPlayArt.PickW) / 2);
        float CardY => (float)Math.Round((_h - SquishPlayArt.PickH) / 2);
        HudBox TileBox(int i) { var (x, y) = SquishPlayArt.TileAt(i); return new HudBox(CardX + x, CardY + y, SquishPlayArt.TileW, SquishPlayArt.TileH); }
        HudBox CloseBox { get { var (x, y) = SquishPlayArt.CloseAt; return new HudBox(CardX + x, CardY + y, SquishPlayArt.CloseSize, SquishPlayArt.CloseSize); } }
        HudBox CardBox => new HudBox(CardX, CardY, SquishPlayArt.PickW, SquishPlayArt.PickH);

        int HitAt(Vector2 p)
        {
            if (CloseBox.Contains(p.x, p.y)) return -1;
            if (!_angry) for (int i = 0; i < 2; i++) if (TileBox(i).Contains(p.x, p.y)) return i;
            return CardBox.Contains(p.x, p.y) ? 8 : 9;
        }

        void Place(double ms)
        {
            // in: the dim fades up, the card springs from 0.8 with a little overshoot; out: both fade, the card shrinking
            double k, op;
            if (_outAt >= 0) { double u = Math.Min(1, (ms - _outAt) / OutMs); k = 1 - 0.1 * u; op = 1 - u; }
            else
            {
                double u = Math.Min(1, ms / InMs), c = 1.70158;
                k = 0.8 + 0.2 * (1 + (c + 1) * Math.Pow(u - 1, 3) + c * Math.Pow(u - 1, 2));
                op = Math.Min(1, ms / (InMs * 0.6));
            }
            _dim.Opacity = (float)op;
            var card = Affine.Translate(CardX + SquishPlayArt.PickW / 2, CardY + SquishPlayArt.PickH / 2) * Affine.ScaleBy(k, k) * Affine.Translate(-SquishPlayArt.PickW / 2, -SquishPlayArt.PickH / 2);
            _panel.Transform = card; _panel.Opacity = (float)op;
            int held = _down >= -1 && _down <= 1 && HitAt(_now) == _down ? _down : -9;
            for (int i = 0; i < 2; i++)
            {
                if (_tiles[i] == null) continue;
                var (x, y) = SquishPlayArt.TileAt(i);
                _tiles[i].Transform = card * Affine.Translate(x, y) * global::SquishSquad.Ui.Cards.Fx.Pressed(SquishPlayArt.TileW, SquishPlayArt.TileH, held == i ? 1 : 0);
                _tiles[i].Opacity = (float)op;
            }
            var (cx, cy) = SquishPlayArt.CloseAt;
            _close.Transform = card * Affine.Translate(cx, cy) * global::SquishSquad.Ui.Cards.Fx.Pressed(SquishPlayArt.CloseSize, SquishPlayArt.CloseSize, held == -1 ? 1 : 0);
            _close.Opacity = (float)op;
            if (_clock != null)
            {
                // the time left, drawn again once a second
                double left = SquishAnger.LeftMs;
                int secs = left > 0 ? (int)Math.Ceiling(left / 1000) : 0;
                if (secs != _clockS)
                {
                    _clockS = secs;
                    var svg = SquishPlayArt.AngryClock(secs > 0 ? "Squish again in " + SquishAnger.Clock(left) : "All calm again!", out _clockW, out _clockH);
                    _clock.SetSvg(svg, _clockW, _clockH, 4);
                }
                float tx = SquishPlayArt.AngryTextX - 4, tw = SquishPlayArt.PickW - tx - 16;
                _clock.Transform = card * Affine.Translate(tx + (tw - _clockW) / 2, SquishPlayArt.AngryClockY);
                _clock.Opacity = (float)op;
                _clock.Apply();
            }
            _dim.Apply(); _panel.Apply(); _close.Apply(); _tiles[0]?.Apply(); _tiles[1]?.Apply();
        }

        static Vector2 Dp(Vector2 px) => new Vector2(px.x / UiPiece.PxPerDp, (Screen.height - px.y) / UiPiece.PxPerDp);

        void Update()
        {
            double now = Time.unscaledTimeAsDouble * 1000;
            if (_t0 < 0) _t0 = now;
            double ms = now - _t0;
            if (_outAt >= 0)
            {
                Place(ms);
                if (ms - _outAt >= OutMs) Finish();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) { if (!SquishSquad.App.Tutorial.BlocksBack) Leave(-1, ms); return; }
            if (SquishSquad.App.Tutorial.Blocks) { _down = -9; Place(ms); return; }   // (the tutorial's press: only 2D is lit)
            bool down, held, up; Vector2 p;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                p = Dp(t.position);
                down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !down && !up;
            }
            else
            {
                p = Dp(Input.mousePosition);
                down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0) && !down;
            }
            if (ms >= InMs * 0.6)   // (a touch while it pops in doesn't count: the PLAY tap's own lift)
            {
                if (down) { _down = HitAt(p); if (_down >= -1 && _down <= 1) SquishSquad.Audio.Snd.Play("tap"); }
                if (down || held) _now = p;
                if (up && _down != -9)
                {
                    int was = _down, at = HitAt(p);
                    _down = -9;
                    if (was == at && was >= 0 && was <= 1) Leave(was, ms);
                    else if (was == at && (was == -1 || was == 9)) Leave(-1, ms);
                }
            }
            Place(ms);
        }

        void Leave(int pick, double ms)
        {
            _picked = pick;
            _outAt = ms;
        }

        void Finish()
        {
            int pick = _picked;
            if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
            if (pick >= 0) OnPick?.Invoke(pick == 1); else OnCancel?.Invoke();
        }
    }
}
