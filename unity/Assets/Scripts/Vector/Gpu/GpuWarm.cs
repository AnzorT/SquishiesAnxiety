// The vector shaders' first use, paid under the launch loading screen (round 6, 2026-12-19). The first picture that used a
// filter's pass kept the main thread in Graphics.ExecuteCommandBuffer for 115-180 ms on the A16 (one tile of a yard game's
// back layer or of the yard's poster, whichever came first; the same pictures' other tiles, and the same tile later: 3-6 ms).
// Here a 64 px picture using each of them is drawn through the real renderer (the same materials, mesh layout and targets),
// one a frame from the app's start. PerfLab gpuwarm=0: none of it, as before.
using System.Collections.Generic;
using SquishSquad.App;
using UnityEngine;

namespace SquishSquad.Vector.Gpu
{
    public sealed class GpuWarm : MonoBehaviour
    {
        const int Px = 64;
        const string Shape = "<circle cx='32' cy='32' r='20' fill='#c84'/>";
        static string Filtered(string prims) => $"<filter id='w' x='0' y='0' width='1' height='1'>{prims}</filter><g filter='url(#w)'>{Shape}</g>";

        static readonly (string Name, string Svg)[] Steps =
        {
            ("fills", "<linearGradient id='a'><stop offset='0' stop-color='#fff'/><stop offset='1' stop-color='#000'/></linearGradient><radialGradient id='b'><stop offset='0' stop-color='#fff'/><stop offset='1' stop-color='#000'/></radialGradient>"
                + "<rect x='4' y='4' width='20' height='20' fill='#c84'/><path d='M10 10L50 12L30 50L20 20L55 40Z' fill='url(#a)' fill-rule='evenodd'/><path d='M10 10L50 12L30 50L20 20L55 40Z' fill='url(#b)'/><path d='M8 30Q30 4 56 30' fill='none' stroke='#000' stroke-width='4'/>"),
            ("clip", "<clipPath id='c'><path d='M10 10L50 12L30 50L20 20Z'/></clipPath><clipPath id='d'><circle cx='32' cy='32' r='14'/></clipPath><g clip-path='url(#c)'><g clip-path='url(#d)'>" + Shape + "</g></g>"),
            ("layer", "<g opacity='.5'>" + Shape + "<rect x='20' y='20' width='30' height='30' fill='#08c'/></g>"),
            ("mask", "<mask id='m'><rect width='64' height='64' fill='#888'/></mask><g mask='url(#m)'>" + Shape + "</g>"),
            ("plus-lighter", "<g style='mix-blend-mode:plus-lighter'>" + Shape + "</g><g opacity='.5' style='mix-blend-mode:plus-lighter'>" + Shape + "<rect x='20' y='20' width='30' height='30' fill='#08c'/></g>"),
            ("to linear, offset, to srgb", Filtered("<feOffset dx='1' dy='1'/>")),
            ("blur", Filtered("<feGaussianBlur stdDeviation='1'/>")),
            ("half blur", Filtered("<feGaussianBlur stdDeviation='4'/>")),
            ("colour matrix", Filtered("<feColorMatrix type='saturate' values='.5'/>")),
            ("flood, composite", Filtered("<feFlood flood-color='#000' result='f'/><feComposite in='f' in2='SourceGraphic' operator='in'/>")),
            ("blend", Filtered("<feBlend in='SourceGraphic' in2='SourceGraphic' mode='multiply'/>")),
            ("merge", Filtered("<feMerge><feMergeNode in='SourceGraphic'/><feMergeNode in='SourceGraphic'/></feMerge>")),
            ("image", Filtered("<feImage href='warm' width='64' height='64'/>")),
            ("noise, region", Filtered("<feTurbulence type='fractalNoise' baseFrequency='.8' numOctaves='2'/>")),
            ("displacement", Filtered("<feDisplacementMap in='SourceGraphic' in2='SourceGraphic' scale='2' xChannelSelector='R' yChannelSelector='G'/>")),
        };

        /// <summary>From the app's start (Boot), once.</summary>
        public static void Begin()
        {
            if (!PerfLab.GpuWarm) return;
            var go = new GameObject("GpuWarm") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<GpuWarm>();
        }

        VectorRenderer _vr;
        RenderTexture _rt;
        int _at, _wait = 2;   // (the loading screen's own first frames first)
        double _sum;

        void Update()
        {
            if (_wait > 0) { _wait--; return; }
            try
            {
                if (_vr == null)
                {
                    _vr = new VectorRenderer();
                    _vr.Images["warm"] = (Texture2D.whiteTexture, Vector2.one);
                    _rt = VectorRenderer.Plain(Px, Px, "gpu warm-up");
                }
                var (name, svg) = Steps[_at];
                var scene = SvgScene.Compile(SvgMarkup.Parse("<svg>" + svg + "</svg>"), Px, Px, Affine.Identity, null);
                double first = Draw(scene);
                _sum += first;
                if (PerfLab.Log) Debug.Log($"[Perf] gpu warm-up {name}: {first:0.0} ms, again {Draw(scene):0.0} ms");
            }
            catch (System.Exception e) { Debug.LogException(e); _at = Steps.Length; }   // (only a warm-up: the app goes on without it)
            if (++_at < Steps.Length) return;
            if (PerfLab.Log) Debug.Log($"[Perf] gpu warm-up done: {_sum:0} ms over {Steps.Length} frames, {SystemInfo.graphicsDeviceType}");
            try { SquishSquad.Ui.UiPiece.WarmSweep(_rt); } catch (System.Exception e) { Debug.LogException(e); }   // (the ×2's countdown border)
            Destroy(gameObject);
        }

        // both sample counts pictures are drawn with: baked ones' 4, the live creatures' (PerfLab.Msaa)
        double Draw(SvgScene scene)
        {
            long t = System.Diagnostics.Stopwatch.GetTimestamp();
            _vr.RenderBaked(scene, _rt, 4);
            if (PerfLab.Msaa != 4) _vr.RenderBaked(scene, _rt, PerfLab.Msaa);
            return (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        }

        void OnDestroy()
        {
            _vr?.Dispose();
            if (_rt != null) { _rt.Release(); Destroy(_rt); }
        }
    }
}
