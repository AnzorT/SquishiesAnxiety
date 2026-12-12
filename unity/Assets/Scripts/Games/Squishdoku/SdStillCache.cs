// The creatures' current stills ("still:<key>", Resources/Characters/still: the Characters screen's cut-outs, drawn from
// their rigs) as the Squishdoku hosts show them as pictures: the board's creatures and the buddy's still (2026-12-12, the
// user: the characters "are not with the updated visuals of the characters"). UiPiece.LoadPicture decoded a new texture
// on every call, without mipmaps, and nobody owned it; here each is decoded once, with its mipmaps (a ~400 px still is
// drawn 40-110 dp on the board: minified 2-4x, it shimmers without them), kept while Squishdoku is open and destroyed as
// it closes (OPTIMIZATION.md: big pictures freed after use). A board's stills are decoded one a frame while they're still
// hidden (the cushions' intro cascade), so a creature placed later shows at once; one asked for while it's showing is
// decoded then. Unity only.
using System;
using System.Collections.Generic;
using SquishSquad.Ui;
using UnityEngine;

namespace SquishSquad.Games.Squishdoku
{
    public sealed class SdStillCache
    {
        readonly Dictionary<string, Texture2D> _tex = new Dictionary<string, Texture2D>();
        readonly List<string> _todo = new List<string>();

        static bool IsStill(string href) => href != null && href.StartsWith("still:", StringComparison.Ordinal);

        /// <summary>Whether `href`'s picture is ready (any picture but a still always is).</summary>
        public bool Ready(string href) => !IsStill(href) || _tex.ContainsKey(href);

        /// <summary>The picture for `href`: a still from the cache (decoded now if it isn't yet), anything else as
        /// UiPiece.LoadPicture loads it (Resources' own, cached by Unity).</summary>
        public Texture Get(string href)
        {
            if (!IsStill(href)) return UiPiece.LoadPicture(href);
            if (_tex.TryGetValue(href, out var t)) return t;
            _todo.Remove(href);
            t = Decode(href.Substring(6));
            _tex[href] = t;
            return t;
        }

        /// <summary>Asks for a still to be decoded on a later frame (Step).</summary>
        public void Want(string href)
        {
            if (IsStill(href) && !_tex.ContainsKey(href) && !_todo.Contains(href)) _todo.Add(href);
        }

        /// <summary>Decodes one still asked for (call once a frame).</summary>
        public void Step()
        {
            if (_todo.Count == 0) return;
            var h = _todo[0];
            _todo.RemoveAt(0);
            Get(h);
        }

        static Texture2D Decode(string key)
        {
            var b = Resources.Load<TextAsset>("Characters/still/" + key + ".png");
            if (b == null) return null;
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, true) { name = "sd still " + key, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            bool ok = t.LoadImage(b.bytes, true);
            Resources.UnloadAsset(b);
            if (ok) return t;
            UnityEngine.Object.Destroy(t);
            return null;
        }

        /// <summary>Lets every still go (Squishdoku closing).</summary>
        public void Clear()
        {
            foreach (var t in _tex.Values) if (t != null) UnityEngine.Object.Destroy(t);
            _tex.Clear();
            _todo.Clear();
        }
    }
}
