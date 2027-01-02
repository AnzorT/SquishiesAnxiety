// The HUD's numbers, drawn live (Menu/HudArt.cs) over the exported pieces: the coin and gem pills with the player's
// coins and gems (the row reflows from the right edge as a number grows, and the coin / gem pictures move with their
// pills), and the crest's level number and XP ring (the ring sweeps in the first time, as the app's SMIL does). They
// follow the HUD's fade, and the crest's number follows its press and its flourish (sqFloat) as the crest's own
// <svg> does in the app. Values: SetHud (MenuScreen gives the signed-in player's; until then the exported ones).
// (2026-12-08) The crest itself is drawn here too, under its number: the player's level's own look (Menu/LevelLooks.cs:
// one for each of the 50 levels), drawn again only when the level changes, floating with the number.
// The gear and the daily challenges' orbs are drawn here too (HudArt.Orb; the user, 2026-12-12): see HudPieces.
using System.Collections.Generic;
using SquishSquad.Ui;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Menu
{
    public sealed partial class MenuView
    {
        HudValues _hud = HudValues.Baked;
        UiPiece _coinsPill, _gemsPill, _crestText, _crestArt;
        PieceView _coinsIcon, _gemsIcon, _crest;
        float _hudAlpha = 1;
        string _coinsShown, _gemsShown, _crestShown;
        int _crestLevel, _crestLook; bool _crestHasXp; double _crestRing;
        Vector2 _coinsAt, _gemsAt;   // the pills' boxes, dp (they shrink with their pictures' press)
        float _ringFrom = -1;   // ms the ring's sweep started (-1: none)
        static bool _ringShown; // M.crest's ringShown: the sweep plays once per run

        public HudValues Hud => _hud;
        /// <summary>The coin and gem pills' top-left, dp (the first-run tutorial's gift counts up over them).</summary>
        public (Vector2 coins, Vector2 gems)? PillsDp => _coinsPill == null ? ((Vector2, Vector2)?)null : (_coinsAt, _gemsAt);

        /// <summary>The crest is drawn live (its look, its number): an export with the crest's box (hudText.crest).</summary>
        internal bool CrestDrawn => _layout.hudText?.crest?.svg != null && _layout.hudText.crest.svg.Length == 4 && _layout.hudText.pills != null;

        // the drawn orbs (HudArt.Orb), each in its piece's press pivot: drawn once, faded with the HUD
        UiPiece _gearOrb, _dailyOrb, _inviteOrb, _designOrb;

        /// <summary>The HUD's pieces as the menu shows them: as exported, but with the daily challenges' orb (tap
        /// "daily") where the trophy was and the trophy one orb further left (the user, 2026-12-12: "just like the
        /// achievements, add an icon for daily challenges (it will be between the settings icon and the achievements)"),
        /// and the gear without its exported picture (drawn: HudArt.OrbIcons.Gear; the user, 2026-12-12, "alter the
        /// appearance of the settings icon ... the circle inside the widget wheel isn't exactly in the middle"). Copies:
        /// the layout itself is left as loaded.</summary>
        /// (2026-12-19, the user) The top row re-spaced (HudArt.RowEdge, RowGap): the tabs from RowEdge on the left, one
        /// after the other RowGap apart; the gear RowEdge from the right, the daily challenges' orb and the trophy RowGap
        /// apart to its left (the pills follow them: HudArt.PillRow).
        IEnumerable<MenuLayout.Piece> HudPieces()
        {
            var ht = _layout.hudText;
            float u = (ht != null && ht.k > 0 ? ht.k : HudArt.K) * _layout.reference.dpr;   // reference px a HUD px
            float hudW = ht != null && ht.hudWidth > 0 ? ht.hudWidth : _layout.reference.px[0] / u;
            float pitch = HudArt.OrbPitch * u;
            // the orbs: where each one goes (reference px), from the gear's
            float gearX = (hudW - HudArt.RowEdge - HudArt.OrbD) * u, dailyX = gearX - pitch, trophyX = dailyX - pitch;
            // the tabs, left to right
            var tabs = new List<MenuLayout.Piece>();
            // (2027-01-01, the user: the daily challenges are hidden till they open; 2027-01-02: CRIBFLUF is there from the
            // start, locked: BuildLockedHome; the menu is built again at a new level, MenuScreen.SetPlayer)
            bool house = Screens.Unlocks.Open(Screens.Unlocks.House), daily = Screens.Unlocks.Open(Screens.Unlocks.Daily);
            if (!daily) trophyX = dailyX;
            foreach (var p in _layout.hud) if (!p.world && p.id != null && p.id.StartsWith("tab-")) tabs.Add(p);
            tabs.Sort((a, b) => a.hit[0].CompareTo(b.hit[0]));
            var tabDx = new Dictionary<string, float>();
            float x = HudArt.RowEdge * u;
            foreach (var t in tabs) { tabDx[t.id] = x - t.hit[0]; x += t.hit[2] + HudArt.RowGap * u; }
            foreach (var p in _layout.hud)
            {
                if (p.world) continue;
                if (p.id == "orb-trophy")
                {
                    yield return Moved(p, trophyX - p.hit[0], p.id, p.res, p.tap);
                    if (daily) yield return Moved(p, dailyX - p.hit[0], "orb-daily", null, "daily");
                }
                else if (p.id == "orb-settings")
                {
                    yield return Moved(p, gearX - p.hit[0], p.id, null, p.tap);
                    // (2026-12-31) Invite friends, under the gear: the top row has no room left for a fourth orb once the
                    // coins are in the hundred thousands
                    yield return Moved(p, gearX - p.hit[0], "orb-invite", null, "invite", pitch);
                    // (2026-12-29) HOUSE DESIGN beside it: a roller painting a house (Screens/Looks)
                    yield return Moved(p, dailyX - p.hit[0], "orb-design", null, "design", pitch);
                }
                else if (p.id != null && tabDx.TryGetValue(p.id, out var dx)) yield return Moved(p, dx, p.id, house || p.tap != "home" ? p.res : null, p.tap);
                else yield return p;
            }
        }

        static MenuLayout.Piece Moved(MenuLayout.Piece p, float dx, string id, string res, string tap, float dy = 0)
        {
            int ix = Mathf.RoundToInt(dx), iy = Mathf.RoundToInt(dy);
            var q = new MenuLayout.Piece
            {
                id = id, res = res, tap = tap, world = p.world, press = p.press,
                rect = new[] { p.rect[0] + ix, p.rect[1] + iy, p.rect[2], p.rect[3] },
                hit = new[] { p.hit[0] + dx, p.hit[1] + dy, p.hit[2], p.hit[3] },
                hasFlourish = res != null && p.hasFlourish,
            };
            if (q.hasFlourish && p.flourish != null)
            {
                var f = p.flourish;
                q.flourish = new MenuLayout.Flourish { ms = f.ms, every = f.every, delay = f.delay, frames = f.frames,
                    rect = f.rect != null && f.rect.Length == 4 ? new[] { f.rect[0] + ix, f.rect[1] + iy, f.rect[2], f.rect[3] } : f.rect };
            }
            return q;
        }

        // the gear's, the daily challenges', Invite friends' and HOUSE DESIGN's orbs: drawn once (their markup never changes), in their pieces' press
        // pivots so they shrink with a press as the pictures do
        void BuildOrbs()
        {
            var ht = _layout.hudText;
            float K = ht != null && ht.k > 0 ? ht.k : HudArt.K, dpr = _layout.reference.dpr, ppd = UiPiece.PxPerDp;
            float scale = K * dpr * _f / ppd;   // dp per HUD px on this screen
            foreach (var (id, which) in new[] { ("orb-settings", 0), ("orb-daily", 1), ("orb-invite", 2), ("orb-design", 3) })
            {
                var piece = _pieces.Find(p => p.Data.id == id);
                if (piece == null) continue;
                var orb = UiPiece.Create(piece.Pivot, id + " drawn", piece.Order);
                var svg = HudArt.Orb(which == 0 ? HudArt.OrbIcons.Gear("og") : which == 1 ? HudArt.OrbIcons.Daily("od") : which == 2 ? HudArt.OrbIcons.Gift("oi") : HudArt.OrbIcons.Design("oh"), scale);
                orb.SetSvg(svg.Markup, svg.W, svg.H, HudArt.OrbPad * scale);
                // the orb's 40 x 40 box is the piece's tap box (as the exported orbs': .mm-orb's own box)
                var at = Map(piece.Data, new Vector2(piece.Data.hit[0], piece.Data.hit[1])) / ppd;
                var pivot = piece.PivotPx / ppd;
                orb.Transform = Affine.Translate(at.x - pivot.x, at.y - pivot.y);
                orb.Opacity = _hudAlpha;
                orb.Apply();
                if (which == 0) _gearOrb = orb; else if (which == 1) _dailyOrb = orb; else if (which == 2) _inviteOrb = orb; else _designOrb = orb;
            }
        }

        // CRIBFLUF before its level: the tab drawn locked (HudArt.LockedTab) where its picture would be, once; a tap on it says
        // when it opens (MenuScreen.OnTap)
        UiPiece _lockedHome;
        void BuildLockedHome()
        {
            if (Screens.Unlocks.Open(Screens.Unlocks.House)) return;
            var piece = _pieces.Find(p => p.Data.tap == "home" && p.Data.id != null && p.Data.id.StartsWith("tab-"));
            if (piece == null) return;
            var ht = _layout.hudText;
            float K = ht != null && ht.k > 0 ? ht.k : HudArt.K, dpr = _layout.reference.dpr, ppd = UiPiece.PxPerDp, scale = K * dpr * _f / ppd;
            _lockedHome = UiPiece.Create(piece.Pivot, "cribfluf locked", piece.Order);
            var svg = HudArt.LockedTab("CRIBFLUF", Screens.Unlocks.House, piece.Data.hit[2] / (K * dpr), piece.Data.hit[3] / (K * dpr), scale);
            _lockedHome.SetSvg(svg.Markup, svg.W, svg.H, HudArt.OrbPad * scale);
            var at = Map(piece.Data, new Vector2(piece.Data.hit[0], piece.Data.hit[1])) / ppd;
            var pivot = piece.PivotPx / ppd;
            _lockedHome.Transform = Affine.Translate(at.x - pivot.x, at.y - pivot.y);
            _lockedHome.Opacity = _hudAlpha;
            _lockedHome.Apply();
        }

        void BuildHud()
        {
            UiPiece.PxPerDp = _h / _layout.reference.dp[1];
            BuildOrbs();
            BuildLockedHome();
            var ht = _layout.hudText;
            if (ht == null || ht.pills == null) return;   // an export from before the drawn HUD: the pictures as they are
            _coinsIcon = _pieces.Find(p => p.Data.id == "pill-coins");
            _gemsIcon = _pieces.Find(p => p.Data.id == "pill-gems");
            _crest = _pieces.Find(p => p.Data.id == "crest");
            int below = HudOrder - 1;   // the pills under their coin / gem pictures, over the weather
            _coinsPill = UiPiece.Create(_root, "coins pill", below);
            _gemsPill = UiPiece.Create(_root, "gems pill", below);
            if (_crest != null && CrestDrawn)
            {
                _crestArt = UiPiece.Create(_crest.Pivot, "crest art", _crest.Order);
                _crestText = UiPiece.Create(_crest.Pivot, "crest number", _crest.Order + 1);
                _crestLook = 0;
            }
            ApplyHud(0);
        }

        /// <summary>Shows these numbers (from now, `nowMs` on the view's clock: the ring's first sweep starts there).</summary>
        public void SetHud(HudValues v, float nowMs)
        {
            if (v == null || v.SameAs(_hud)) return;
            bool firstXp = v.HasXp && !_ringShown;
            _hud = v;
            if (firstXp) { _ringShown = true; _ringFrom = nowMs; }
            ApplyHud(nowMs);
        }

        // reference px of a HUD piece -> this screen's px (the piece's screen edge, as MenuView.Map)
        Vector2 HudMap(string id, Vector2 refPx)
        {
            var p = System.Array.Find(_layout.hud, x => x.id == id);
            return p != null ? Map(p, refPx) : refPx * _f;
        }

        void ApplyHud(float nowMs)
        {
            var ht = _layout.hudText;
            if (_coinsPill == null || ht == null) return;
            float K = ht.k > 0 ? ht.k : HudArt.K, dpr = _layout.reference.dpr, ppd = UiPiece.PxPerDp;
            string coins = HudValues.Fmt(_hud.Coins), gems = HudValues.Fmt(_hud.Gems);
            var (cx, cw, gx, gw, y) = HudArt.PillRow(ht.hudWidth, coins, gems);
            foreach (var (piece, icon, id, text, x, w) in new[] { (_coinsPill, _coinsIcon, "pill-coins", coins, cx, cw), (_gemsPill, _gemsIcon, "pill-gems", gems, gx, gw) })
            {
                // the pill on the reference screen (its own HUD px x K = dp, x dpr = reference px), then on this one
                var refPos = new Vector2(x * K * dpr, y * K * dpr);
                var at = HudMap(id, refPos);
                if (id == "pill-coins" ? _coinsShown != text : _gemsShown != text)
                {
                    var svg = HudArt.Pill(text, K * _hs);   // (shrunk with the HUD on a narrow screen: MenuView.HudFit)
                    piece.SetSvg(svg.Markup, svg.W, svg.H, 20);   // (its soft shadow reaches 18 px below)
                    if (id == "pill-coins") _coinsShown = text; else _gemsShown = text;
                }
                if (id == "pill-coins") _coinsAt = at / ppd; else _gemsAt = at / ppd;
                var refPill = System.Array.Find(ht.pills, p => p.id == id);
                if (icon != null && refPill != null)
                {
                    // the picture keeps its place from the pill's left edge; the tap box is the pill
                    var was = HudMap(id, new Vector2(refPill.pill[0], refPill.pill[1]));
                    icon.Offset(new Vector2(at.x - was.x, 0));
                    icon.Hit = new Rect(at.x, at.y, w * K * dpr * _f, HudArt.PillH * K * dpr * _f);
                }
            }
            TickHud(nowMs);
        }

        // the crest's number and ring: the ring's sweep, the crest's flourish (its float) and press, the HUD's fade
        void TickHud(float ms)
        {
            if (_gearOrb != null) { _gearOrb.Opacity = _hudAlpha; _gearOrb.Apply(); }
            if (_dailyOrb != null) { _dailyOrb.Opacity = _hudAlpha; _dailyOrb.Apply(); }
            if (_inviteOrb != null) { _inviteOrb.Opacity = _hudAlpha; _inviteOrb.Apply(); }
            if (_designOrb != null) { _designOrb.Opacity = _hudAlpha; _designOrb.Apply(); }
            if (_lockedHome != null) { _lockedHome.Opacity = _hudAlpha; _lockedHome.Apply(); }
            if (_coinsPill == null) return;
            _coinsPill.Transform = Held(_coinsIcon) * Affine.Translate(_coinsAt.x, _coinsAt.y);
            _gemsPill.Transform = Held(_gemsIcon) * Affine.Translate(_gemsAt.x, _gemsAt.y);
            _coinsPill.Opacity = _gemsPill.Opacity = _hudAlpha;
            _coinsPill.Apply(); _gemsPill.Apply();
            if (_crestText == null) return;
            var c = _layout.hudText.crest;
            float ppd = UiPiece.PxPerDp, dpr = _layout.reference.dpr;
            float s = Mathf.Min(c.svg[2] / 120f, c.svg[3] / 104f);   // reference px per viewBox unit (meet)
            var origin = HudMap("crest", new Vector2(c.svg[0] + (c.svg[2] - 120 * s) / 2, c.svg[1] + (c.svg[3] - 104 * s) / 2));
            double f = _hud.Need > 0 ? System.Math.Min(1, _hud.Into / _hud.Need) : 0;
            double shown = HudArt.RingAt(f, _ringFrom < 0 ? 0 : ms - _ringFrom, _ringFrom >= 0);
            if (_ringFrom >= 0 && ms - _ringFrom > 1700) _ringFrom = -1;
            // (the key's string made only when something in it may have changed: not every frame; 2026-11-29)
            bool same = _crestShown != null && _hud.Level == _crestLevel && _hud.HasXp == _crestHasXp && shown == _crestRing;
            string key = same ? _crestShown : _hud.Level + "|" + _hud.HasXp + "|" + shown.ToString("0.000");
            _crestLevel = _hud.Level; _crestHasXp = _hud.HasXp; _crestRing = shown;
            if (key != _crestShown)
            {
                var svg = HudArt.CrestText(_hud.Level, _hud.HasXp, shown, s * _f / ppd);
                _crestText.SetSvg(svg.Markup, svg.W, svg.H, 4);
                _crestShown = key;
            }
            // its look: the level's (drawn again only when the level changes; its wings and rays reach past the box)
            int look = System.Math.Max(1, System.Math.Min(LevelLooks.Count, _hud.Level));
            if (look != _crestLook)
            {
                float k = s * _f / ppd;
                var art = LevelLooks.Crest(look, k);
                _crestArt.SetSvg(art.Markup, art.W, art.H, 30 * k);
                _crestLook = look;
            }
            // sqFloat while the crest flourishes (not while it's held), about 50 % 62 % of .sq-cin
            var fl = _crest.Data.flourish;
            float dy = 0, sc = 1;
            if (fl != null && _crest.Data.hasFlourish && !_crest.Pressed)
            {
                float phase = ms - fl.every - fl.delay;
                if (phase >= 0) { var (d, k) = HudArt.Float(Mathf.Repeat(phase, fl.every)); dy = d * HudArt.K * dpr * _f / ppd; sc = k; }
            }
            var o = HudMap("crest", new Vector2(c.cin[0] + c.cin[2] * 0.5f, c.cin[1] + c.cin[3] * 0.62f)) / ppd;
            var pivot = _crest.PivotPx / ppd;   // the piece sits in the crest's press pivot (it scales with the press)
            var m = Affine.Translate(-pivot.x, -pivot.y) * Affine.Translate(o.x, o.y + dy) * Affine.ScaleBy(sc, sc) * Affine.Translate(-o.x, -o.y)
                    * Affine.Translate(origin.x / ppd, origin.y / ppd);
            _crestText.Transform = m;
            _crestText.Opacity = _hudAlpha;
            _crestText.Apply();
            _crestArt.Transform = m;
            _crestArt.Opacity = _hudAlpha;
            _crestArt.Apply();
        }

        // a pill's number box shrinks with its coin / gem picture's press, about the same point (dp)
        static Affine Held(PieceView icon)
        {
            if (icon == null || icon.PressS == 1) return Affine.Identity;
            var c = icon.PivotNowPx / UiPiece.PxPerDp; double s = icon.PressS;
            return Affine.Translate(c.x, c.y) * Affine.ScaleBy(s, s) * Affine.Translate(-c.x, -c.y);
        }

        void DisposeHud()
        {
            foreach (var p in new[] { _coinsPill, _gemsPill, _crestText, _crestArt, _gearOrb, _dailyOrb, _inviteOrb, _designOrb, _lockedHome }) if (p != null) Kill(p.gameObject);
            _coinsPill = _gemsPill = _crestText = _crestArt = _gearOrb = _dailyOrb = _inviteOrb = _designOrb = _lockedHome = null;
        }
    }
}
