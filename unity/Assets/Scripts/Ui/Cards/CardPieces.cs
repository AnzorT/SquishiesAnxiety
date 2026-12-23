// Shows cards in Unity: each CardLayer of each card on screen as a UiPiece (its texture drawn again only when its
// markup changes), placed and faded every frame, stacked in the cards' paint order from `order` up. A layer that stands
// for a live character (the result card's three, TrioItem: CardLayer.Creature) is a CreatureView instead, playing what
// the card asks (Creatures/ResultRig.cs CardCreatureView, through `MakeLive` / `CanLive`, so the cards don't need the
// creature code). `LiveCharacters` is the switch: off, the result cards show their stars.
using System.Collections.Generic;
using UnityEngine;

namespace SquishSquad.Ui.Cards
{
    public sealed class CardPieces
    {
        readonly Transform _parent;
        readonly int _order;
        readonly Dictionary<CardLayer, (UiPiece piece, int version)> _pieces = new Dictionary<CardLayer, (UiPiece, int)>();
        readonly HashSet<CardLayer> _seen = new HashSet<CardLayer>();
        readonly List<CardLayer> _gone = new List<CardLayer>();

        /// <summary>The result cards' live characters on (when every one of a card's three can be drawn: ResultRig.Can).</summary>
        public static bool LiveCharacters = true;

        /// <summary>A live character on screen (Creatures/ResultRig.cs): made for a layer, then synced every frame.</summary>
        public interface ILive { void Sync(SquishSquad.Vector.Affine transform, float opacity, int order); void Destroy(); }
        /// <summary>Set by the creature code: makes a layer's live character under `parent`; whether a creature can be
        /// drawn live.</summary>
        public static System.Func<Transform, CardCreature, ILive> MakeLive;
        public static System.Func<string, bool> CanLive;
        /// <summary>As MakeLive, its rig mounted on the rig's thread over the next frames (a screen opening under its stand-in:
        /// Squishdoku's); ILiveLater.Pending until it's there.</summary>
        public static System.Func<Transform, CardCreature, ILive> MakeLiveLater;
        public interface ILiveLater { bool Pending { get; } }
        readonly Dictionary<CardLayer, ILive> _live = new Dictionary<CardLayer, ILive>();

        public CardPieces(Transform parent, int order)
        {
            _parent = parent;
            _order = order;
            Init();
            Card.LoadXml ??= name => Resources.Load<TextAsset>("Cards/" + name)?.text
                ?? throw new System.InvalidOperationException("Resources/Cards/" + name + ".xml is missing: run node tools/unity/export-cards.mjs");
        }

        /// <summary>Places every layer of `cards` (bottom first); pieces of layers no longer shown go.</summary>
        public void Sync(IEnumerable<Card> cards) => SyncLayers(LayersOf(cards));

        /// <summary>The same for any cards (a Blitz run's broad cards among the others, bottom first).</summary>
        public void Sync(IEnumerable<SquishSquad.Ui.Blitz.ICardView> cards) => SyncLayers(LayersOf(cards));

        static IEnumerable<IEnumerable<CardLayer>> LayersOf(IEnumerable<Card> cards) { foreach (var c in cards) { c.Update(); yield return c.Layers(); } }
        static IEnumerable<IEnumerable<CardLayer>> LayersOf(IEnumerable<SquishSquad.Ui.Blitz.ICardView> cards) { foreach (var c in cards) { c.Update(); yield return c.Layers(); } }

        void SyncLayers(IEnumerable<IEnumerable<CardLayer>> cards)
        {
            _seen.Clear();
            int i = 0;
            foreach (var layers in cards)
            {
                foreach (var l in layers)
                {
                    _seen.Add(l);
                    if (l.Creature != null)
                    {
                        if (!_live.TryGetValue(l, out var live)) _live[l] = live = MakeLive?.Invoke(_parent, l.Creature);
                        if (live == null) l.Creature.Failed = true; else live.Sync(l.Transform, l.Visible ? l.Opacity : 0, _order + i);
                        i++;
                        continue;
                    }
                    // nothing to draw yet (TrioItem's "trio edge" gets its shine once the colour rises): no piece until then
                    if (l.Markup == null) { if (_pieces.TryGetValue(l, out var none)) none.piece.Visible = false; continue; }
                    if (!_pieces.TryGetValue(l, out var e)) e = (UiPiece.Create(_parent, "card " + l.Name, 0), -1);
                    if (e.version != l.Version)
                    {
                        // (a one-colour layer, a card's dim: a solid piece, 2026-11-29; it was an SVG the screen's size)
                        if (l.Solid != null) e.piece.SetColor(l.Solid, l.W, l.H);
                        else e.piece.SetSvg(l.Markup, l.W, l.H, l.Margin);
                        e.version = l.Version;
                    }
                    _pieces[l] = e;
                    e.piece.Transform = l.Transform;
                    e.piece.Opacity = l.Opacity; e.piece.Sweep = l.Sweep;
                    e.piece.Visible = l.Visible;
                    e.piece.Order = _order + i++;
                    e.piece.Apply();
                }
            }
            _gone.Clear();
            foreach (var l in _pieces.Keys) if (!_seen.Contains(l)) _gone.Add(l);
            foreach (var l in _gone)
            {
                Kill(_pieces[l].piece.gameObject);
                _pieces.Remove(l);
            }
            _gone.Clear();
            foreach (var l in _live.Keys) if (!_seen.Contains(l)) _gone.Add(l);
            foreach (var l in _gone)
            {
                _live[l]?.Destroy();
                _live.Remove(l);
            }
        }

        /// <summary>What the cards' characters need (every host calls it: CardPieces itself, Squishdoku's screen): whether
        /// they can be live, the cut-outs' height / width, a cut-out's creature and body box (the fail card's).</summary>
        public static void Init()
        {
            // (a new difficulty's screenshot, shown once ever: its texture let go as its card closes)
            TwistShotCard.Forget ??= UiPiece.ForgetPicture;
            TrioItem.LiveFor ??= keys => LiveCharacters && MakeLive != null && CanLive != null && System.Array.TrueForAll(keys, k => CanLive(k));
            if (!_arsLoaded) LoadArs();
            if (SadBodyItem.OfPicture == null) LoadCast();
        }

        [System.Serializable] sealed class CastList { public CastEntry[] cast; }
        [System.Serializable] sealed class CastEntry { public string key, file; public float ar; public float[] box; }
        // Resources/Hop/hop.json's cast (the app's castOf): each cut-out's creature, its height / width and body box
        static void LoadCast()
        {
            var d = new Dictionary<string, (string, float, float[])>();
            var text = Resources.Load<TextAsset>("Hop/hop")?.text;
            if (text != null)
                foreach (var c in JsonUtility.FromJson<CastList>(text).cast)
                    if (!string.IsNullOrEmpty(c.file)) d["Stack/art/" + c.file] = (c.key, c.ar, c.box);
            SadBodyItem.OfPicture = pic => d.TryGetValue(pic, out var v) ? v : ((string, float, float[])?)null;
        }

        static bool _arsLoaded;
        [System.Serializable] sealed class ArtList { public Art[] artList; }
        [System.Serializable] sealed class Art { public string key; public float ar; }
        // the cut-outs' height / width (Resources/Stack/stack.json, stack/art.js): the result's grey shapes
        static void LoadArs()
        {
            _arsLoaded = true;
            var text = Resources.Load<TextAsset>("Stack/stack")?.text;
            if (text == null) return;
            var d = new Dictionary<string, float>();
            foreach (var a in JsonUtility.FromJson<ArtList>(text).artList) d[a.key] = a.ar;
            TrioItem.ArOf = k => d.TryGetValue(k, out var v) ? v : 1;
        }

        public void Clear() => Sync(new Card[0]);

        static void Kill(Object o) { if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }
    }
}
