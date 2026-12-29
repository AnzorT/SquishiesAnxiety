// The Game Park's backdrop made ahead (2026-11-30): the first walk there drew it (or read its 12 MB back) in the frame
// after the tap, ~0.37 s of the A15. A little after the menu is up, its markup is unzipped, hashed, and its kept pixels
// read (or the drawing parsed, compiled and planned) on a worker (SceneWorkers); the pixels go up a strip a frame, or the
// drawing is drawn a few tiles a frame (BakeJob). A PLAY tapped before it's done starts the walk when it is.
using System.IO;
using System.IO.Compression;
using SquishSquad.App;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Menu
{
    public sealed partial class MenuView
    {
        sealed class ParkJob
        {
            public byte[] Zip; public int W, H, PadX, PadY; public float SW, SH;
            public string Key; public BakedCache.Loading Kept; public SvgScene Scene; public BakePlan Plan; public BakeJob Bake;
            public RenderTexture Into;
            public volatile int State;   // 0 on the worker, 1 ready to step, 2 failed
            VectorRenderer _vr;

            /// <summary>A step of its making (a frame's worth, on the main thread); true: it's over, `rt` the picture (null:
            /// it failed).</summary>
            public bool Step(string name, out RenderTexture rt)
            {
                rt = null;
                if (State == 0) return false;
                if (State == 2) return true;
                if (Kept != null)
                {
                    if (!Kept.Step(name, 1)) return false;
                    rt = Kept.Rt; Kept = null;
                    return true;
                }
                if (Into == null)
                {
                    Into = VectorRenderer.Plain(W, H, name);
                    _vr = new VectorRenderer();
                    if (Plan.Tiles != null) Bake = new BakeJob(Scene, Plan, Into);
                    return false;
                }
                if (Bake != null) { if (!Bake.Step(_vr, PerfLab.SliceWork)) return false; }
                else _vr.RenderBaked(Scene, Into, 4);
                BakedCache.Save(Key, Into);
                rt = Into; Into = null;
                _vr.Dispose(); _vr = null;
                return true;
            }

            /// <summary>Not wanted any more.</summary>
            public void Drop()
            {
                lock (this) { _gone = true; if (State == 0) return; }
                _vr?.Dispose(); _vr = null;
                Kept?.Drop(); Kept = null;
                if (Into != null) { Into.Release(); Kill(Into); Into = null; }
            }

            public void Run()
            {
                try
                {
                    string svg;
                    using (var gz = new GZipStream(new MemoryStream(Zip), CompressionMode.Decompress))
                    using (var r = new StreamReader(gz)) svg = r.ReadToEnd();
                    Zip = null;
                    svg = WithoutSeam(svg);
                    Key = ParkKey(svg, W, H, SW, SH, PadX, PadY);
                    if (PerfLab.Baked) { Kept = BakedCache.Begin(Key, W, H); if (Kept.Read) { Over(1); return; } Kept = null; }
                    Scene = SvgScene.Compile(SvgMarkup.Parse(svg), SW, SH, Affine.Translate(PadX, PadY));
                    Plan = BakePlan.Of(Scene, W, H);
                    Over(1);
                }
                catch (System.Exception) { Over(2); }
            }
            // (dropped while the worker still had it: what it read is let go here)
            bool _gone;
            void Over(int state) { lock (this) { if (_gone) { Kept?.Drop(); Kept = null; } State = state; } }
        }

        static string ParkKey(string svg, int tw, int th, float w, float h, int padX, int padY) => BakedCache.Key(svg, tw, th, "park|" + w + "|" + h + "|" + padX + "|" + padY);

        // The seam's tree and four bushes left out: the last group of every park drawing (export-menu.mjs, all 90), at
        // x 938..1066, past the park's right edge (1000), i.e. over the house's left edge, so a tree popped up on the
        // house the moment PLAY showed the park (the user, 2026-12-12: "when you press play and the button disappears,
        // an additional tree suddenly appears, please make sure that tree doesn't appear at all"). The rest of the
        // drawing stops at x 1000; the two pictures still meet without a gap. (The markup changes, so the picture kept on
        // the device, BakedCache, is drawn again once.)
        const string ParkSeam = "<g transform=\"translate(1002 396) scale(1.6)\">";
        static string WithoutSeam(string svg)
        {
            int seam = svg.LastIndexOf(ParkSeam, System.StringComparison.Ordinal);
            return seam > 0 ? svg.Substring(0, seam) + "</svg>" : svg;
        }

        // the drawing reaches past its viewBox (-60..1060, -20..480): room around the screen-sized box for that
        void ParkSize(out int padX, out int padY, out int tw, out int th)
        {
            padX = Mathf.CeilToInt(Mathf.Max(0, -(_ox - 60 * _k))); padY = Mathf.CeilToInt(20 * _k);
            tw = Mathf.CeilToInt(_w) + 2 * padX; th = Mathf.CeilToInt(_h) + 2 * padY;
        }

        ParkJob _park;
        float _parkFrom = -1;   // (ms at home without the intro)
        bool _parkHold;         // PLAY tapped before its picture was made
        const float ParkSoon = 900;

        /// <summary>A step of the backdrop's making, at home (all = now); true: nothing is left to make.</summary>
        bool StepPark(float ms, bool now)
        {
            if (_parkTex != null || !PerfLab.StagedOpen) return true;
            if (_park == null)
            {
                if (IntroOn) { _parkFrom = -1; if (!now) return false; }
                if (_parkFrom < 0) _parkFrom = ms;
                if (!now && ms - _parkFrom < ParkSoon) return false;
                var res = ParkRes;
                var asset = res == null ? null : Resources.Load<TextAsset>(res);
                if (asset == null) return true;
                var j = new ParkJob { Zip = asset.bytes, SW = _w, SH = _h };
                Resources.UnloadAsset(asset);
                ParkSize(out j.PadX, out j.PadY, out j.W, out j.H);
                BakedCache.Init();
                _park = j;
                SceneWorkers.Run(j.Run);
                return false;
            }
            if (!_park.Step("park", out var rt)) return false;
            if (rt != null) ParkPut(rt);   // (failed: EnsurePark makes it the old way)
            return true;
        }

        void ParkPut(RenderTexture rt)
        {
            _parkTex = rt;
            _park = null;
            ParkSize(out int padX, out int padY, out int tw, out int th);
            MakePark(padX, padY, tw, th);
            _parkGo.SetActive(false);
        }

        void DropPark() { _park?.Drop(); _park = null; }
    }
}
