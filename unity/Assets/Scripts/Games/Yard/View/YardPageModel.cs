// The Yard Games page (develop: the menu's games page in yard mode, main-menu.js openGames('yard') as webgame/patches.mjs
// patches it, with webgame/app/games.js yardCard / yardPage; 2026-11-18, the user: "in the menu of the yard games I want
// it to be in horizontal and put the images of the games on them (on all of them) and make the list of the games
// scrollable, I want the game to be unlocked only when the game got purchased"): the menu's wood page over the house,
// the back orb and "Yard Games" lettering, "n of 9 ready · your creature plays every game", and the nine games as
// cards in a row dragged sideways (a drag glides on and never counts as a tap). 2026-12-11 (the user: "instead of
// having widgets of text and play i want a simple image that has the name with the same text format as the ones in the
// game park and the image of the game"): each card is the game's poster as the Game Park shows its games (one picture:
// the park's frame, the game's intro poster from yg-intros.js with Mittens in it, its name in the park's lettering;
// Resources/Yard/page/posters, tools/unity/game-posters; Games/Shared/PosterCard's size, 487 x 286), the whole card the
// button, shrunk to .92 while held; while none of its toys is bought in the Backyard's catalog, its greyed poster
// (saturate .3, brightness .78) and a padlock, and a tap says what to buy (the menu's toast); no coins pill. The
// page's background, header and padlock: tools/unity/house/export-yardpage.mjs (its card and poster cuts are no longer
// used); its geometry, draws and texts are the menu pages' (Menu/CharactersPageKit.cs). Plain C# (tools/unity/pages-test
// `yd` runs it outside Unity).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using SquishSquad.Games.Shared;
using SquishSquad.Menu;
using SquishSquad.Ui;
using SquishSquad.Vector;

namespace SquishSquad.Games.Yard.View
{
    [Serializable]
    public class YardPageLayout
    {
        public const string Root = "Yard/page/";
        public PageRef reference;
        public PagePic bg, head, padlock;
        public float[] orb, padlockAt;
        public Sub sub;
        public ListBox list;
        public Chip chip;
        public Game[] games;
        public float scrollMax;

        [Serializable] public class Sub { public float[] box; public string font, color, text; }
        [Serializable] public class ListBox { public float top, padL, padR, padT, gap; }
        [Serializable] public class Chip { public string bg, ring, font, color, ls; public float padX, padY, h; }
        [Serializable] public class Cards { public PagePic open, @lock; }
        [Serializable] public class Overs { public PagePic[] open, @lock; }
        [Serializable] public class Slot { public float w, yaw; public string who; public float[] m; public string[] poseK; public float[] poseV; }
        [Serializable] public class Game { public string id; public int segs; public float[] box, win, chip, chipLock, play; public Cards card; public Overs over; public Slot[] slots; }
    }

    public sealed class YardPageModel
    {
        public readonly YardPageLayout L;
        public readonly PageGeom G;
        /// <summary>The row's scroll (pu, scrollLeft).</summary>
        public double Scroll;
        public double ScrollMax => Math.Max(0, ContentW - G.PgW);
        double ContentW => L.list.padL + L.games.Length * (double)PosterCard.W + (L.games.Length - 1) * L.list.gap + L.list.padR;
        /// <summary>The i-th card's box in the row, unscrolled (pu): the posters side by side, the list's padding and gap.</summary>
        double CardX(int i) => L.list.padL + i * (PosterCard.W + (double)L.list.gap);
        double CardY => L.list.top + L.list.padT;

        /// <summary>Is the game open (a toy of it bought: HouseYard.Locked), its best (0: none).</summary>
        public Func<string, bool> Open = _ => true;
        public Func<string, int> Best = _ => 0;
        /// <summary>(2026-12-24) The creature is too worn out to play: "hungry", "smelly"... (null: it can), and what a tap on
        /// a game says. The bought games' PLAY is grey ("TOO HUNGRY") under a padlock, the subtitle says it too.</summary>
        public string LowWord, LowText;
        /// <summary>(2026-12-25, the user) The pill top right: the player's name and picture (null: no pill, as the app's page)
        /// and CHANGE; it opens the Characters page over this one (YardScreen).</summary>
        public string PlayerName; public PagePic PlayerStill;
        /// <summary>The player's picture's name starts with this (YardScreen's ResolveRes: Characters/).</summary>
        public const string StillRes = "@";
        double[] PlayerBox => new[] { G.PgW - 172, 6, 156, 40.0 };

        /// <summary>The menu's toast (a locked card's tap).</summary>
        public string ToastText; public double ToastAt = -1e9;
        /// <summary>What's held down: the back orb, or a card (`HeldGame`); it shrinks to 0.92 about its centre while the
        /// finger stays on it, as the menu's Level crest does (YardScreen.PageInput sets it).</summary>
        public Hit Held; public string HeldGame;

        public YardPageModel(YardPageLayout l, double screenW, double screenH)
        {
            L = l; G = new PageGeom(l.reference, screenW, screenH);
        }

        /// <summary>The page without the games `hidden` says (config/hiddenGames, House/HouseGames): the cards left take
        /// the first places in the row, in their order (each card's place is its index's), so the row ends after the last
        /// one. The layout itself is left as it is; nothing hidden: the same one.</summary>
        public static YardPageLayout Without(YardPageLayout l, Func<string, bool> hidden)
        {
            if (hidden == null || l?.games == null || !Array.Exists(l.games, g => hidden(g.id))) return l;
            var kept = Array.FindAll(l.games, g => !hidden(g.id));
            if (kept.Length == 0) return l;   // (never opened so: the house has no YARD GAMES button then)
            return new YardPageLayout { reference = l.reference, bg = l.bg, head = l.head, padlock = l.padlock, orb = l.orb, padlockAt = l.padlockAt, sub = l.sub, list = l.list, chip = l.chip, games = kept, scrollMax = l.scrollMax };
        }

        // ---- the posters (Resources/Yard/page/posters/<id>(-lock).png.bytes: the picture 1508 x 946 px cut at the
        // reference's px a unit, its top-left PosterCard.PicX, PicY px from the card's box) ----
        sealed class Card { public PagePic Open, Locked; public string KeyOpen, KeyLocked, KeyLock, KeyCover; }
        static readonly Dictionary<string, Card> Cards = new Dictionary<string, Card>();
        /// <summary>A game's poster pictures and its draws' keys, made once (a frame builds no strings).</summary>
        static Card CardOf(string game)
        {
            if (Cards.TryGetValue(game, out var c)) return c;
            return Cards[game] = new Card { Open = Poster(game, false), Locked = Poster(game, true), KeyOpen = "card:" + game + ":o", KeyLocked = "card:" + game + ":l", KeyLock = "lock:" + game, KeyCover = "cover:" + game };
        }
        /// <summary>A game's poster picture (its locked one with `locked`), as the page's pictures are named.</summary>
        public static PagePic Poster(string game, bool locked) => new PagePic
        {
            res = "posters/" + game + (locked ? "-lock" : ""), at = new[] { PosterCard.PicX, PosterCard.PicY },
            size = new[] { (int)PosterCard.PicW, (int)PosterCard.PicH }, box = new float[] { 0, 0, PosterCard.W, PosterCard.H },
        };

        // ---- what's shown ----
        /// <summary>`all`: every card, in view or not (what's to be made ahead).</summary>
        public PageDraw Draw(double now, bool all = false)
        {
            Tick(now);
            var d = new List<PageDraw>();
            d.Add(G.Screen("bg", L.bg));
            G.Header(d, G.At("head", L.head), L.head, L.orb, Held == Hit.Back);
            // the subtitle: "<open> of <n> ready · your creature plays every game" (main-menu.js openGames; the yard page
            // keeps the design's note)
            int nOpen = 0; foreach (var g in L.games) if (Open(g.id)) nOpen++;
            string sub = nOpen + " of " + L.games.Length + " ready · " + (PlayerName ?? "your creature") + " " + (LowWord != null ? "is too " + LowWord + " to play" : "plays every game");
            var st = new TextStyle { Font = "Nunito_700Bold", Size = 11.5f, Color = Css(L.sub.color) };
            var sb = L.sub.box;
            d.Add(G.Svg("sub:" + sub, sb[0], sb[1], PageText.Width(sub, st) + 2, sb[3], (s, x, y) => s.Text(sub, x, y + (sb[3] - (float)PageText.Line(st)) / 2, st)));
            DrawPlayer(d);
            // the cards: each its poster (greyed, and its padlock, while it's locked)
            double sc = Scroll, cy = CardY;
            for (int i = 0; i < L.games.Length; i++)
            {
                var g = L.games[i];
                double cx = CardX(i) - sc;
                if (!all && (cx > G.PgW + 40 || cx + PosterCard.W < -40)) continue;
                bool op = Open(g.id);
                var c = CardOf(g.id);
                int c0 = d.Count;
                d.Add(G.Pic(op ? c.KeyOpen : c.KeyLocked, op ? c.Open : c.Locked, cx, cy));
                int lv = Screens.Unlocks.YardLevel(g.id);
                if (!op && !Screens.Unlocks.Open(lv))
                {
                    // its level isn't reached: dark and boarded up, no best score
                    d.Add(Cover(c, lv, cx, cy));
                    if (Held == Hit.Card && HeldGame == g.id) G.Shrink(d, c0, cx + PosterCard.W / 2, cy + PosterCard.H / 2);
                    continue;
                }
                if (!op || LowWord != null) d.Add(G.Pic(c.KeyLock, L.padlock, cx + PosterCard.W - 66, cy + 22));
                if (op && LowWord != null) d.Add(LowPill(g.id, cx, cy));
                if (HasSign(g.id)) d.Add(Sign(g.id, cx, cy, Best(g.id)));
                // held: the whole card (its poster and padlock) shrinks about its middle
                if (Held == Hit.Card && HeldGame == g.id) G.Shrink(d, c0, cx + PosterCard.W / 2, cy + PosterCard.H / 2);
            }
            if (now - ToastAt < 2400 && ToastText != null) d.Add(Toast(now));
            return PageMotion.Layer(G, d, now);
        }

        PageDraw Cover(Card c, int level, double cx, double cy) => new PageDraw
        {
            Key = c.KeyCover, Svg = PosterCard.Cover(level), SvgScale = G.Pu, M = Affine.Translate((cx + PosterCard.CoverX) * G.Pu, (cy + PosterCard.CoverY) * G.Pu),
            W = (int)Math.Ceiling(PosterCard.CoverW * G.Pu), H = (int)Math.Ceiling(PosterCard.CoverH * G.Pu), U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = 1,
        };

        // ---- the best-score sign on top of a card (the user, 2026-12-21: as the Game Park's cards, Menu/ParkPlaque; not
        // on Slide & Splash's): drawn once per text (its markup doesn't change as the row moves: only its place does) ----
        static readonly string[] NoSign = { "slide" };
        public static bool HasSign(string id) => Array.IndexOf(NoSign, id) < 0;
        static readonly Dictionary<string, string> SignSvg = new Dictionary<string, string>();
        const double SignMargin = 4;
        PageDraw Sign(string id, double cx, double cy, int best)
        {
            string text = ParkPlaque.Text(best) ?? "";
            // (85 % of the park's: the page's header sits close above the row)
            double k = 0.85 / PosterCard.PxPerUnit, w = ParkPlaque.W * k, h = ParkPlaque.H * k;
            if (!SignSvg.TryGetValue(text, out var svg))
            {
                var s = new UiSvg((float)(w + 2 * SignMargin), (float)(h + 2 * SignMargin));
                s.Open($"transform=\"translate({UiSvg.F(SignMargin)} {UiSvg.F(SignMargin)}) scale({UiSvg.F(k)})\"");
                ParkPlaque.Paint(s, text);
                s.Close();
                SignSvg[text] = svg = s.Markup;
            }
            // centred on the card, its foot ParkPlaque.Into px into the frame's top edge (the card's picture px)
            double x = cx + PosterCard.W / 2 - w / 2 - SignMargin, y = cy + (ParkPlaque.Into - ParkPlaque.H) * k - SignMargin;
            int pw = (int)Math.Ceiling((w + 2 * SignMargin) * G.Pu), ph = (int)Math.Ceiling((h + 2 * SignMargin) * G.Pu);
            return new PageDraw { Key = "sign:" + id, Svg = svg, SvgScale = G.Pu, M = Affine.Translate(x * G.Pu, y * G.Pu), W = pw, H = ph, U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = 1 };
        }

        void DrawPlayer(List<PageDraw> d)
        {
            if (PlayerName == null) return;
            var b = PlayerBox; int c0 = d.Count;
            d.Add(G.Svg("who:" + PlayerName, b[0], b[1], b[2], b[3], (s, x, y) =>
            {
                float w = (float)b[2], h = (float)b[3];
                s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fff3b8", "#ffd45a", "#f0a828" }, Radius = 999, BorderWidth = 2.5f, BorderColor = PageText.Ink, Shadows = new[] { new Shadow(PageText.Ink, 0, 3, 0) } });
                Fit(s, PlayerName, x + 42, y + 5, w - 56, PageText.OnGold(13));
                Fit(s, "CHANGE", x + 42, y + 21, w - 56, new TextStyle { Font = "Nunito_800ExtraBold", Size = 9, Color = "#8a5a12", LetterSpacing = 0.8f });
            }, 6));
            var p = PlayerStill;
            if (p?.size != null && p.size.Length == 2 && p.size[0] > 0 && p.size[1] > 0)
            {
                // (unstretched, its feet on the pill's floor)
                double k = Math.Min(32.0 / p.size[0], 30.0 / p.size[1]);
                d.Add(new PageDraw { Key = "who still", Res = StillRes + p.res, W = p.size[0], H = p.size[1], U0 = 0, V0 = 0, U1 = 1, V1 = 1, Opacity = 1, M = Affine.Translate((b[0] + 23 - p.size[0] * k / 2) * G.Pu, (b[1] + 35 - p.size[1] * k) * G.Pu) * Affine.ScaleBy(k * G.Pu, k * G.Pu) });
            }
            if (Held == Hit.Player) G.Shrink(d, c0, b[0] + b[2] / 2, b[1] + b[3] / 2);
        }
        static void Fit(UiSvg s, string text, float x, float y, float w, TextStyle st)
        {
            float line = UiSvg.LineBox(st), tw = UiSvg.BoxWidth(text, st); if (tw > w) st.Size *= w / tw;
            s.Text(text, x, y + (line - UiSvg.LineBox(st)) / 2, st, w, 0.5f);
        }

        // at a card's foot while the creature is too worn out: a grey pill saying why
        PageDraw LowPill(string id, double cx, double cy)
        {
            string text = "TOO " + LowWord.ToUpperInvariant();
            var ts = PageText.White(15);
            const float w = 132, h = 32;
            return G.Svg("low:" + id + text, cx + (PosterCard.W - w) / 2, cy + PosterCard.H - h - 14, w, h, (s, x, y) =>
            {
                s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#d8d2d6", "#a79ea5" }, Radius = 999, BorderWidth = 2.5f, BorderColor = PageText.Ink });
                s.Text(text, x, y + (h - (float)PageText.Line(ts)) / 2, ts, w, 0.5f);
            });
        }

        // the menu's toast (main-menu.js toast(): .mm-toast mm-p tip v-gold, top 60, centred, max 70 % wide, Fredoka 700
        // 13px, padding 5px 18px; mmToast 2.4 s: in from 8 px up over 10 %, out over the last 15 %), its gold plaque
        // drawn here
        PageDraw Toast(double now)
        {
            double t = (now - ToastAt) / 2400, op = t < 0.1 ? t / 0.1 : t > 0.85 ? (1 - t) / 0.15 : 1, dy = t < 0.1 ? -8 * (1 - t / 0.1) : 0;
            var ts = PageText.OnGold(13);
            float w = (float)Math.Min(G.PgW * 0.7, PageText.Width(ToastText, ts) + 36), h = (float)PageText.Line(ts) + 10;
            return G.Svg("toast:" + ToastText, G.PgW / 2 - w / 2, 60 + dy, w, h, (s, x, y) =>
            {
                s.Box(x, y, w, h, new BoxStyle { Gradient = new[] { "#fff3b8", "#ffd45a", "#f0a828" }, Radius = 999, BorderWidth = 2, BorderColor = PageText.Ink, Shadows = new[] { new Shadow(PageText.Ink, 0, 3, 0) } });
                s.Text(ToastText, x, y + 5, ts, w, 0.5f);
            }, 6, Math.Max(0, Math.Min(1, op)));
        }

        // ---- taps and the drag (games.js yardPage: it follows the finger once more than 8 px from where it went down,
        // then glides: the last move's speed x 16 a frame, x 0.93 each frame, until under 0.4 px; a drag isn't a tap) ----
        public enum Hit { None, Back, Card, Player }
        public Hit HitTest(double px, double py, out string game)
        {
            game = null; double x = px / G.Pu, y = py / G.Pu;
            if (PageGeom.In(Array.ConvertAll(L.orb, v => (double)v), x, y)) return Hit.Back;
            if (PlayerName != null && PageGeom.In(PlayerBox, x, y)) return Hit.Player;
            double cy = CardY;
            for (int i = 0; i < L.games.Length; i++)
            {
                double cx = CardX(i) - Scroll;
                if (y >= L.list.top && x >= cx && x < cx + PosterCard.W && y >= cy && y < cy + PosterCard.H) { game = L.games[i].id; return Hit.Card; }
            }
            return Hit.None;
        }

        bool _down, _dragged; double _x0, _s0, _lx, _lt, _vel, _glide, _glideT = -1;
        public bool Dragged => _dragged;
        public bool Gliding => _glideT >= 0;
        public void Down(double px, double now) { _glideT = -1; _down = true; _dragged = false; _x0 = _lx = px; _s0 = Scroll; _lt = now; _vel = 0; }
        public void Move(double px, double now)
        {
            if (!_down) return;
            double dx = px - _x0;
            if (!_dragged && Math.Abs(dx) > 8) _dragged = true;
            if (!_dragged) return;
            Scroll = Clamp(_s0 - dx / G.Pu);
            _vel = (px - _lx) / Math.Max(1, now - _lt) / G.Pu; _lx = px; _lt = now;
        }
        /// <summary>The finger lifted: true if it was a drag (not a tap).</summary>
        public bool Up(double now)
        {
            if (!_down) return false;
            _down = false;
            if (!_dragged) return false;
            _glide = -_vel * 16; _glideT = now;
            return true;
        }
        public void Wheel(double d) { _glideT = -1; Scroll = Clamp(Scroll + d); }
        void Tick(double now)
        {
            while (_glideT >= 0 && _glideT + 16.667 <= now)
            {
                if (Math.Abs(_glide) < 0.4) { _glideT = -1; break; }
                Scroll = Clamp(Scroll + _glide); _glide *= 0.93; _glideT += 16.667;
            }
        }
        double Clamp(double v) => Math.Max(0, Math.Min(ScrollMax, v));

        public void Toast(string text, double now) { ToastText = text; ToastAt = now; }

        // ---- helpers ----
        static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);
        static string Css(string c)
        {
            var m = Regex.Match(c ?? "", @"rgba?\(\s*(\d+)[ ,]+(\d+)[ ,]+(\d+)");
            return m.Success ? "#" + int.Parse(m.Groups[1].Value).ToString("x2") + int.Parse(m.Groups[2].Value).ToString("x2") + int.Parse(m.Groups[3].Value).ToString("x2") : c;
        }

        /// <summary>The locked poster's filter (games.js .sq-ygc.lock .win > svg: saturate(.3) brightness(.78)) applied
        /// to every colour of a drawing (the creature in it), as Chrome applies it in sRGB.</summary>
        public static string Greyed(string svg)
        {
            return Regex.Replace(svg, @"(?<!url\()#([0-9a-fA-F]{6}|[0-9a-fA-F]{3})\b(?![\w-])|rgba?\(\s*(\d+)[ ,]+(\d+)[ ,]+(\d+)", m =>
            {
                double r, g, b;
                if (m.Groups[1].Success)
                {
                    var h = m.Groups[1].Value; if (h.Length == 3) h = "" + h[0] + h[0] + h[1] + h[1] + h[2] + h[2];
                    r = Convert.ToInt32(h.Substring(0, 2), 16); g = Convert.ToInt32(h.Substring(2, 2), 16); b = Convert.ToInt32(h.Substring(4, 2), 16);
                }
                else { r = double.Parse(m.Groups[2].Value); g = double.Parse(m.Groups[3].Value); b = double.Parse(m.Groups[4].Value); }
                const double s = 0.3, br = 0.78;
                double R = ((0.213 + 0.787 * s) * r + (0.715 - 0.715 * s) * g + (0.072 - 0.072 * s) * b) * br;
                double G2 = ((0.213 - 0.213 * s) * r + (0.715 + 0.285 * s) * g + (0.072 - 0.072 * s) * b) * br;
                double B = ((0.213 - 0.213 * s) * r + (0.715 - 0.715 * s) * g + (0.072 + 0.928 * s) * b) * br;
                int C(double v) => Math.Max(0, Math.Min(255, (int)Math.Round(v)));
                if (m.Groups[1].Success) return "#" + C(R).ToString("x2") + C(G2).ToString("x2") + C(B).ToString("x2");
                return m.Value.StartsWith("rgba") ? "rgba(" + C(R) + "," + C(G2) + "," + C(B) : "rgb(" + C(R) + "," + C(G2) + "," + C(B);
            });
        }
    }
}
