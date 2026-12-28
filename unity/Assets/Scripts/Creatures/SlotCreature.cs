// A creature a screen drives itself (2026-12-01, ScreenPiece.Rig: Shh! Sleepover's squad and Mama Paws): its native rig
// mounted once, drawn by a CreatureView (as the chest unlock's hero, HeroCreature), placed every frame by the piece's
// transform (its rig's 0-100 box to the screen), and told a new move, new ext channels or something to hug only when
// the screen's numbers for them change (OPTIMIZATION.md: few trips to the rig's realm). Its standing fidgets are off:
// the screen decides.
using SquishSquad.Ui;
using SquishSquad.Ui.Screens;
using SquishSquad.Vector;
using UnityEngine;

namespace SquishSquad.Creatures
{
    public sealed class SlotCreature
    {
        readonly Transform _parent;
        readonly string _key;
        readonly int _size;
        NativeRig _rig;
        GameObject _holder;
        CreatureView _view;
        int _move = -1, _ext = -1, _hug = 0;
        float _tint = -1, _cold;
        bool _coming, _gone;

        /// <summary>`wDp`: the creature's box on screen at its biggest (its texture's size). `later`: mounted on the rig's
        /// thread while the frames go on (NativeRig.CreateLater: a squad of them doesn't freeze the frame they're first
        /// shown in), not drawn till it's there.</summary>
        public SlotCreature(Transform parent, string key, float wDp, bool later = false)
        {
            _parent = parent; _key = key;
            _size = Mathf.Clamp(Mathf.RoundToInt(wDp * UiPiece.PxPerDp), 32, 1024);
            if (!later) { _rig = NativeRig.Create(key); return; }
            _coming = true;
            NativeRig.CreateLater(key, r =>
            {
                if (_gone) { r?.Dispose(); return; }
                _coming = false; _rig = r;
            });
        }

        public string Key => _key;
        public bool Failed => _rig == null && !_coming;

        public void Sync(RigSlot s, Affine m, float opacity, int order, bool hold)
        {
            if (_rig == null) { s.Mounted = -1; return; }
            s.Mounted = _rig.Id;
            if (_view == null)
            {
                _holder = new GameObject("creature " + _key);
                _holder.transform.SetParent(_parent, false);
                _rig.Fidgets(false);
                _view = CreatureView.Create(_holder.transform, _rig, new Rect(0, 0, _size, _size), order);
            }
            if (_move != s.MoveSeq) { _move = s.MoveSeq; _rig.PlayMove(s.Move); }
            if (_ext != s.ExtSeq) { _ext = s.ExtSeq; _rig.Ext(s.Ext); }
            if (_hug != s.HugSeq) { _hug = s.HugSeq; _rig.Hug(s.Hug); }
            if (_tint != s.Tint || _cold != s.Cold) { _tint = s.Tint; _cold = s.Cold; _view.SetTint(new Color(s.Tint * (1 - 0.28f * s.Cold), s.Tint * (1 + 0.02f * s.Cold), s.Tint * (1 + 0.3f * s.Cold), 1), 1 - 0.68f * s.Cold); }   // (cold: its own colour nearly gone, then an icy blue)
            if (_view.Order != order) _view.Order = order;
            _view.SetOpacity(opacity);
            CardCreatureView.Place(_holder.transform, m, _size);
            bool show = !hold && opacity > 0.001f;
            if (_holder.activeSelf != show) _holder.SetActive(show);
        }

        public void Move(Affine m) { if (_holder != null) CardCreatureView.Place(_holder.transform, m, _size); }

        public void Hide() { if (_holder != null && _holder.activeSelf) _holder.SetActive(false); }

        public void Destroy()
        {
            _gone = true;
            _rig?.Dispose(); _rig = null;
            if (_holder != null) { if (Application.isPlaying) Object.Destroy(_holder); else Object.DestroyImmediate(_holder); }
        }
    }
}
