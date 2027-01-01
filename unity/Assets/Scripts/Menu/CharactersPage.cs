// The Characters page on screen (CHARACTERS on the menu, as webgame/app/menu.js M.characters): CharactersModel says
// what to draw, CharactersPageView draws it, this hands it the player and the touches and saves CHOOSE
// (CharactersPageLink). MenuScreen opens it and passes it the input while it's open.
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Menu
{
    public sealed class CharactersPage : IMenuPage
    {
        CharactersModel _m;
        readonly CharactersPageView _view;
        object _profileSeen;
        readonly float _openedReal;
        public bool Closed { get; private set; }
        /// <summary>The creature CHOOSE picked while the page was open (null: none), for a screen that opened it other than
        /// the menu (the Yard Games), and where the page's words go there (null: the menu's toast).</summary>
        public string Chosen { get; private set; }
        public Action<string> Say;
        /// <summary>On screen (its first pictures read: Opens); what was up stays till then.</summary>
        public bool Up => _up;
        void Tell(string text) { if (Say != null) Say(text); else MenuScreen.Instance?.ShowToast(text, 2f); }
        public bool Covers => true;   // (develop: whole from its first frame, the menu under it not drawn: PageMotion.Layer)

        /// <summary>Opens the page (null: not exported: tools/unity/export-pages.mjs).</summary>
        public static CharactersPage Open(Transform parent, float w, float h, float nowMs, int order)
        {
            UiFont.ReadJson ??= n => Resources.Load<TextAsset>("Fonts/" + n)?.text;
            UiFont.ParseJson ??= j => JsonUtility.FromJson<UiFontData>(j);
            // only the creatures that are out (config/roster, Screens/RosterConfig), as the app's page shows them (by the
            // app's id: the page's own differ from 15 on, which left Truffle out as the retired Prickle)
            CharactersLayout l;
            using (SquishSquad.App.PerfLog.Span("chars: roster"))
                l = LevelPassPage.Roster?.Only(c => SquishSquad.Screens.RosterConfig.IdOut(c.appId));
            // (no tip about Rainbow creatures while none can be had: Screens/Common/Unlocks)
            if (l?.gs?.tips != null && !SquishSquad.Screens.Unlocks.Rainbow) l.gs.tips = Array.FindAll(l.gs.tips, t => t.text == null || t.text.IndexOf("Rainbow", StringComparison.OrdinalIgnoreCase) < 0);
            using (SquishSquad.App.PerfLog.Span("chars: page made"))
                return l == null ? null : new CharactersPage(l, parent, w, h, nowMs, order);
        }

        CharactersPage(CharactersLayout l, Transform parent, float w, float h, float nowMs, int order)
        {
            _openedReal = Time.unscaledTime * 1000;
            var pl = CharactersPageLink.Get();
            _profileSeen = pl?.Profile;
            var (owned, inUse) = CharactersPageLink.Squad(l.roster, l.demo, pl);
            int tips = l.gs?.tips?.Length ?? 1, tip = UnityEngine.Random.Range(0, Math.Max(1, tips));
            _make = now => MakeModel(l, w, h, now, tip);
            MakeModel(l, w, h, nowMs, tip);
            _view = new CharactersPageView(CharactersLayout.Root, parent, order);
            _parent = parent;
            _order = order;
            // the row's first cards decoded while the loading screen plays (the app holds it until they've loaded)
            _warm = new Queue<string>();
            foreach (var c in _m.Filter.All) _warm.Enqueue(c.Who.key);
        }

        void MakeModel(CharactersLayout l, float w, float h, float nowMs, int tip)
        {
            var (owned, inUse) = CharactersPageLink.Squad(l.roster, l.demo, CharactersPageLink.Get());
            _m = new CharactersModel(l, w, h, owned, inUse, nowMs, tip);
            // CHOOSE: saved as before (the menu shows the new creature once the page closes: MenuScreen.SetPlayer waits),
            // and the page stays: IN USE moves to its card at once and the creature does one of its happy moves
            // (2026-12-12, the user: "instead a selected character does one of the animations from the happy group and it
            // doesn't kick us to the main screen"; the profile's change closed the page: MenuScreen.SetPlayer rebuilt the menu)
            _m.OnChoose = key =>
            {
                var c = Array.Find(l.roster, x => x.key == key);
                if (c != null) { Chosen = key; CharactersPageLink.Select(c); }
                _chosen = key;
                Cheer();
            };
            _m.FromPass = key => { SquishSquad.Screens.ShopData.Ensure(); return SquishSquad.Screens.ShopData.All.Exists(c => c.Key == key && c.Pass); };
            // GET <NAME>: the page closes and the Shop opens at the chests (the season pass: its Deals)
            _m.OnShop = () => { ShopTab = _m.FromPass(_m.Pick) ? "deals" : "chests"; Closed = true; };
        }
        /// <summary>Closed for the Shop: the tab MenuScreen opens it at.</summary>
        public string ShopTab { get; private set; }
        Action<float> _make;

        // (2026-11-30) the loading screen's own pictures are decoded off the main thread before the page comes up (its first
        // frame was ~235 ms of the A15's, the menu standing still): the menu stays meanwhile, then the page opens as it does
        bool _up;
        List<string> _first;
        bool Opens(float nowMs)
        {
            if (_up) return true;
            if (_first == null)
            {
                _first = new List<string>();
                var root = _m.Draw(nowMs);
                var need = new List<(string res, bool jpeg)>(); CharactersPageView.Pictures(root, true, need);
                var rest = new List<(string res, bool jpeg)>(); CharactersPageView.Pictures(root, false, rest);
                foreach (var r in need) { _first.Add(r.res); _view.Ahead(r.res, r.jpeg); }
                foreach (var r in rest) _view.Ahead(r.res, r.jpeg);   // (the page's, after)
            }
            if (!_view.TakeAhead(_first, 2)) return false;
            _view.WarmFrame();
            if (!_view.WarmOne(_m.Draw(nowMs), true)) return false;
            _up = true;
            _make(nowMs); _make = null;
            return true;
        }

        readonly Queue<string> _warm;
        int _frames;

        public void Tick(float nowMs)
        {
            if (Closed || !Opens(nowMs)) return;
            var pl = CharactersPageLink.Get();
            if (pl?.Profile != null && !ReferenceEquals(pl.Profile, _profileSeen))
            {
                _profileSeen = pl.Profile;
                var (owned, inUse) = CharactersPageLink.Squad(_m.L.roster, _m.L.demo, pl);
                // (until the profile says the one just chosen, it stays in use here: another change of the profile can
                // come back before the choice's own)
                if (_chosen != null) { if (inUse == _chosen) _chosen = null; else inUse = _chosen; }
                _m.SetOwned(owned, inUse);
            }
            // (while the loading screen covers the page: the live creature mounted from its second frame, and the page's
            // pictures decoded a few a frame, not all in its first, the row's cards warmed with what's left; the loading
            // screen's own at once. Its first frame was ~370 ms on the A15: 300 decoding pictures, 57 mounting the rig;
            // 2026-11-28)
            bool covered = _m.LoaderOpacity(nowMs) >= 1;
            using (SquishSquad.App.PerfLog.Span("chars: live"))
                if (_frames++ > 0 || !covered) TickLive(nowMs);
            _view.DecodeBudget = covered ? 4 : -1;
            using (SquishSquad.App.PerfLog.Span("chars: show"))
                _view.Show(_m.Draw(nowMs));
            // a few pictures a frame, before they're scrolled to
            using (SquishSquad.App.PerfLog.Span("chars: cards warmed"))
                for (int i = 0; i < 3 && _warm.Count > 0 && _view.DecodeBudget != 0; i++)
                {
                    var k = _warm.Dequeue();
                    var set = Array.Find(_m.L.cards, x => x.key == k);
                    if (set != null) { var res = _m.Owns(k) ? set.card.res : set.locked.res; if (_view.Ahead(res)) _warming.Add(res); }
                }
            if (_warming.Count > 0) { _view.TakeAhead(_warming, 2); _warming.RemoveAll(_view.Has); }
            _view.DecodeBudget = -1;
        }
        readonly List<string> _warming = new List<string>();

        // ---- the creature on the platform, live (menu.js showRig: the app mounts its rig there, a new one for each
        // creature picked, popping in; greyed when not owned) and reacting to touches (CreatureTouch) ----
        readonly Transform _parent;
        readonly int _order;
        CreatureView _live;
        NativeRig _liveRig;
        string _liveKey;
        bool _mounted, _greeted;
        double _liveAt;
        Vector3 _liveHome;
        readonly CreatureTouch _touch = new CreatureTouch();
        // (its happy moves: what menu.js showRig greets with for one that's owned; CHOOSE plays one too)
        static readonly string[] OwnHello = { "happy", "love", "cheer" }, LockedHello = { "look", "surprised" };
        string _chosen;   // (CHOOSE's creature, until the profile says it's in use)

        // CHOOSE: the win sound (menu.js choose) and the creature on the platform does one of its happy moves
        void Cheer()
        {
            SquishSquad.Audio.MenuSynth.Play("win");
            if (_live == null || _liveRig == null || _liveKey != _m.Pick || _m.LiveKey != _liveKey) return;
            _greeted = true;   // (no hello after it)
            _touch.Drop();
            _live.Play(OwnHello[UnityEngine.Random.Range(0, OwnHello.Length)]);
        }

        void TickLive(double now)
        {
            _nowMs = now;
            if (!_mounted || _m.Pick != _liveKey) Mount(_m.Pick, now);
            _m.CanMove = _live != null && _liveRig != null && _m.LiveKey == _liveKey && !_m.Loading(now);
            if (!_m.CanMove && _m.Moves != null) CloseMoves();
            // the move playing, for the lit chip: asked a few times a second, not every frame (a call into the rig's realm
            // waits for its step: OPTIMIZATION.md)
            if (_m.Moves != null && now - _nowAskedAt >= 200) { _nowAskedAt = now; _m.Moves.Now = _liveRig.MoveNow(); }
            if (_live == null) return;
            var (sc, ty, op) = _m.PopAt(now);
            // sqPop: scaled about the box's middle after a move ty pu down (world y up)
            double pu = _m.G.Pu; var b = _m.RigBox;
            var c = new Vector3((float)((b[0] + b[2] / 2) * pu), -(float)((b[1] + b[3] / 2) * pu), 0);
            float s = (float)sc;
            _live.transform.localPosition = c + s * (_liveHome - c + new Vector3(0, -(float)(ty * pu), 0));
            _live.transform.localScale = new Vector3(s, s, 1);
            _live.SetOpacity((float)(op * (1 - _m.LoaderOpacity(now))));
            // .sil: filter saturate(.3) brightness(.78) (its glow left out)
            bool own = _m.Owns(_liveKey);
            _live.SetTint(own ? Color.white : new Color(.78f, .78f, .78f, 1), own ? 1 : .3f);
            // 350 ms after it's mounted: happy / love / cheer, or for one not owned, look / surprised
            if (!_greeted && now - _liveAt >= 350)
            {
                _greeted = true;
                var l = own ? OwnHello : LockedHello;
                _live.Play(l[UnityEngine.Random.Range(0, l.Length)]);
            }
        }

        double _nowAskedAt = double.NegativeInfinity;

        // ---- MOVES ----
        void OpenMoves(double now)
        {
            var list = _liveRig?.MoveList();
            if (string.IsNullOrEmpty(list)) { Tell("No moves for this one yet"); return; }
            _m.OpenMoves(list, _liveRig.MoveNow(), now);
            _nowAskedAt = now;
        }

        void CloseMoves()
        {
            _m.CloseMoves();
            // (its chips' pictures freed: ~170 of them once scrolled through)
            _view.DropSvgs(CharactersPageView.SvgKeyed + "mv");
            _view.DropSvgs(CharactersPageView.SvgKeyed + "mg");
        }

        // (2026-11-30: the rig mounted while the frames go on, NativeRig.CreateLater: 40-60 ms of the A15)
        int _mounts;
        void Mount(string key, double now)
        {
            _mounted = true;
            int n = ++_mounts;
            if (_m.Moves != null) CloseMoves();
            _touch.Drop();
            if (_live != null) { Kill(_live.gameObject); _live = null; }   // (its rig leaves with it: CreatureView.OnDestroy)
            _liveRig = null;
            _liveKey = key;
            _m.LiveKey = null;
            if (key == null) return;
            NativeRig.CreateLater(key, rig => { if (n != _mounts || _gone) { rig?.Dispose(); return; } Mounted(key, rig); });
        }
        bool _gone;
        void Mounted(string key, NativeRig rig)
        {
            if (rig == null) return;   // (the rig can't run: the still, as before)
            double pu = _m.G.Pu; var b = _m.RigBox;
            _live = CreatureView.Create(_parent, rig, new Rect((float)(b[0] * pu), (float)(b[1] * pu), (float)(b[2] * pu), (float)(b[3] * pu)), _order + 1);
            _liveHome = _live.transform.localPosition;
            _live.Failed = _ => { _m.LiveKey = null; };   // (its still instead)
            _live.SetOpacity(0);   // (placed at the next Tick)
            _liveRig = rig;
            _m.LiveKey = key;
            _liveAt = _nowMs;
            _greeted = false;
        }
        double _nowMs;

        // a page px (y down) on the creature's 0-100 box
        Vector2 LiveBox(Vector2 px) => _live.BoxPoint(_parent.TransformPoint(new Vector3(px.x, -px.y, 0)));

        static void Kill(UnityEngine.Object o) { if (o == null) return; if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o); }

        bool _pressing, _dragY;
        DragScroll _drag;   // (what the finger drags: the card row sideways, or MOVES' list up and down)
        CharactersModel.HitKind _downHit;
        string _downKey;

        public void Input(bool down, bool held, bool up, Vector2 px, float nowMs, bool back, float wheel)
        {
            if (Closed) return;
            if (!_up) { if (back) Closed = true; return; }
            if (back) { if (_m.Moves != null) CloseMoves(); else Closed = true; return; }
            double pu = _m.G.Pu, ux = px.x / pu, uy = px.y / pu;
            bool inList = _m.Moves != null && _m.Moves.In(ux, uy), rowY = !inList && uy >= 284;
            if (wheel != 0) { if (inList) _m.Moves.Row.Wheel(-wheel * 100); else if (rowY) _m.Row.Wheel(-wheel * 100); }
            // a finger on the creature is its rig's until it lifts (a poke, a squeeze, a turn)
            if (_touch.Active)
            {
                if (_live == null) _touch.Drop();
                else if (up) _touch.Up();
                else if (held) _touch.Move(LiveBox(px));
                return;
            }
            if (down && _live != null && _m.LiveKey == _liveKey && !_m.Loading(nowMs) && _m.HitTest(px.x, px.y, out _) == CharactersModel.HitKind.None)
            {
                var b = LiveBox(px);
                if (CreatureTouch.InBox(b)) { _touch.Down(_liveRig, b); return; }
            }
            if (down)
            {
                _pressing = true;
                _downHit = _m.HitTest(px.x, px.y, out _downKey);
                _drag = _m.Loading(nowMs) ? null : inList ? _m.Moves.Row : _downHit == CharactersModel.HitKind.Filter ? (_m.Filter.Bar.Max > 0 ? _m.Filter.Bar : null) : rowY ? _m.Row : null;
                _dragY = inList;
                _drag?.Down(_dragY ? uy : ux, nowMs);
                if (_downHit == CharactersModel.HitKind.Card) _m.Press(_downKey, nowMs);
            }
            var row = _drag;
            if (held && _pressing && row == _m.Filter.Bar) row.Move(ux, nowMs);   // (the buttons: dragged when they don't all fit)
            bool dragged = row != null && row.Moved;
            bool inRowHit = _downHit == CharactersModel.HitKind.Card || _downHit == CharactersModel.HitKind.Move;
            // a button (not a card or a move: those are in the row / the list, dragged with it) shrinks while the finger
            // stays on it
            if (_pressing && (down || held) && !inRowHit && _downHit != CharactersModel.HitKind.None)
            {
                _m.Held = _m.HitTest(px.x, px.y, out string on) == _downHit && on == _downKey && !dragged ? _downHit : CharactersModel.HitKind.None;
                _m.HeldChip = _downHit == CharactersModel.HitKind.Filter ? _downKey : null;
            }
            else if (held && _pressing && row != null)
            {
                row.Move(_dragY ? uy : ux, nowMs);
                if (row.Moved) _m.Release(nowMs);
            }
            // a move's row shrinks while the finger stays on it, until the list is dragged
            if (_m.Moves != null)
                _m.Moves.Held = _pressing && (down || held) && _downHit == CharactersModel.HitKind.Move && !(row != null && row.Moved)
                    && _m.HitTest(px.x, px.y, out string hk) == CharactersModel.HitKind.Move && hk == _downKey ? _downKey : null;
            if (!up || !_pressing) return;
            _pressing = false;
            _drag = null;
            _m.Held = CharactersModel.HitKind.None;
            if (_m.Moves != null) _m.Moves.Held = null;
            _m.Release(nowMs);
            if (row != null && row.Up(nowMs)) return;   // (a drag isn't a tap)
            var hit = _m.HitTest(px.x, px.y, out string key);
            if (hit != _downHit || key != _downKey) return;
            switch (hit)
            {
                case CharactersModel.HitKind.Back: SquishSquad.Audio.Snd.Play("sfx/back"); Closed = true; break;
                case CharactersModel.HitKind.Prev: SquishSquad.Audio.Snd.Play("swoosh"); _m.Jump(-1, nowMs); break;
                case CharactersModel.HitKind.Next: SquishSquad.Audio.Snd.Play("swoosh"); _m.Jump(1, nowMs); break;
                case CharactersModel.HitKind.Act: { var was = _m.InUse; _m.Act(nowMs); SquishSquad.Audio.Snd.Play(_m.InUse != was ? "meta/charEquip" : "tap"); break; }
                case CharactersModel.HitKind.Card: SquishSquad.Audio.Snd.Play("meta/charSelect"); _m.Choose(key, nowMs); break;
                case CharactersModel.HitKind.Filter: SquishSquad.Audio.Snd.Play("tap"); _m.TapFilter(key, nowMs); break;
                case CharactersModel.HitKind.Moves: SquishSquad.Audio.Snd.Play("tap"); if (_m.Moves != null) CloseMoves(); else OpenMoves(nowMs); break;
                case CharactersModel.HitKind.Move:
                    if (_m.Moves == null || _liveRig == null) break;
                    _touch.Drop();
                    _liveRig.PlayMove(key); SquishSquad.Audio.Snd.Play("meta/charMove");
                    _m.Moves.Tapped = key; _m.Moves.Now = key; _nowAskedAt = nowMs;   // (lit at once; the rig is asked again in 200 ms)
                    break;
            }
        }

        public void Dispose()
        {
            _gone = true;
            _touch.Drop();
            if (_live != null) { Kill(_live.gameObject); _live = null; }
            _view.Dispose();
        }
    }
}
