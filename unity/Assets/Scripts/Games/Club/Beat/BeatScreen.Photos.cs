// Drop the Beat's photo studio on the phone (BeatStudio: what a sheet's cells are): each squishy on the floor gets a sheet
// (a RenderTexture: a dancer's 101 cells of 150 px, 13 x 8 = 1950 x 1200, 9.4 MB; a crowd member's 13 of 128 px, 4 x 4 =
// 512 x 512, 1 MB), made while the screen runs and never on the frame's time:
//   the rig's thread  mounts the squishy and poses it (BeatStudio.Shoot: its markup), a few cells a long call
//                     (RigThread.PostLong: Unity's frames go on; the next is posted once it's done, RigThread.Busy);
//   the scene threads compile each cell's markup (SceneWorkers) and find the rest pose's feet (BeatStudio.Foot);
//   the main thread   draws a few compiled cells a frame (about 3 ms: VectorRenderer.RenderBaked into a cell-sized
//                     temporary, copied into the sheet).
// The rest poses come first (cell 0 of every sheet: everyone on the floor at once), then the dancers' dances, then the
// crowd's cheers. A squishy leaving the floor (WHO'S DANCING picked again) lets its sheet go (Keep).
using System;
using System.Collections.Generic;
using SquishSquad.Creatures;
using SquishSquad.Creatures.Js;
using SquishSquad.Vector;
using SquishSquad.Vector.Gpu;
using UnityEngine;

namespace SquishSquad.Games.Club.Beat
{
    public sealed partial class BeatScreen
    {
        BeatPhotos _photos;

        sealed class BeatPhotos : IBeatPhotos
        {
            readonly BeatScreen _s;
            public BeatPhotos(BeatScreen s) { _s = s; }

            sealed class Pics
            {
                public int Id, Gen; public string Key; public BeatKind Kind;
                public RenderTexture Rt; public Material Mat;
                public bool[] Has; public bool[] Asked;
                public double Foot = BeatStudio.FootDefault;
                public bool Kept = true;
                public int Next = 1;   // (the next cell after the rest pose to shoot)
            }
            readonly List<Pics> _sheets = new List<Pics>();
            readonly Dictionary<string, int> _ids = new Dictionary<string, int>();

            public int Sheet(string key, BeatKind kind)
            {
                string k = key + (kind == BeatKind.Dance ? "|d" : "|c");
                if (_ids.TryGetValue(k, out var id)) { _sheets[id].Kept = true; return id; }
                int n = BeatStudio.Cells(kind);
                var s = new Pics { Id = _sheets.Count, Key = key, Kind = kind, Has = new bool[n], Asked = new bool[n] };
                _sheets.Add(s); _ids[k] = s.Id;
                return s.Id;
            }
            public void Keep(HashSet<int> sheets)
            {
                foreach (var s in _sheets)
                {
                    bool keep = sheets.Contains(s.Id);
                    if (keep) { s.Kept = true; continue; }
                    if (!s.Kept && s.Rt == null) continue;
                    s.Kept = false; Free(s);
                }
            }
            void Free(Pics s)
            {
                s.Gen++;
                if (s.Mat != null) { UnityEngine.Object.Destroy(s.Mat); s.Mat = null; }
                if (s.Rt != null) { s.Rt.Release(); UnityEngine.Object.Destroy(s.Rt); s.Rt = null; }
                Array.Clear(s.Has, 0, s.Has.Length); Array.Clear(s.Asked, 0, s.Asked.Length); s.Next = 1; s.Foot = BeatStudio.FootDefault;
            }
            public bool Has(int sheet, int cell) => sheet >= 0 && sheet < _sheets.Count && cell >= 0 && cell < _sheets[sheet].Has.Length && _sheets[sheet].Has[cell];
            public double Foot(int sheet) => sheet >= 0 && sheet < _sheets.Count ? _sheets[sheet].Foot : BeatStudio.FootDefault;
            public Material MatOf(int sheet) => sheet >= 0 && sheet < _sheets.Count ? _sheets[sheet].Mat : null;
            public void CellUv(int sheet, int cell, out float u0, out float v0, out float u1, out float v1)
            {
                var s = _sheets[sheet];
                int px = BeatStudio.CellPx(s.Kind), cols = BeatStudio.Cols(s.Kind);
                float w = s.Rt != null ? s.Rt.width : 1, h = s.Rt != null ? s.Rt.height : 1;
                int x = (cell % cols) * px, y = (cell / cols) * px;
                u0 = (x + 0.5f) / w; u1 = (x + px - 0.5f) / w; v0 = 1 - (y + 0.5f) / h; v1 = 1 - (y + px - 0.5f) / h;
            }
            /// <summary>Every dancer on the floor has its rest photo.</summary>
            public bool DancersReady
            {
                get { foreach (var s in _sheets) if (s.Kept && s.Kind == BeatKind.Dance && !s.Has[0]) return false; return true; }
            }

            // ---- the work ----
            sealed class Shot { public Pics S; public int Gen, Cell; public string Svg; public SvgScene Scene; public double Foot = -1; }
            sealed class Job { public Pics S; public int Gen; public int[] Cells; public bool Unmount; public readonly List<Shot> Out = new List<Shot>(); public volatile bool Done; }
            Job _job;
            // (the rig's thread's own: which squishy is mounted for the studio)
            int _mountId = -1; string _mountKey;
            readonly Queue<Shot> _ready = new Queue<Shot>();
            int _compiling;
            bool _gone;
            readonly System.Diagnostics.Stopwatch _clock = new System.Diagnostics.Stopwatch();

            public void Step()
            {
                if (_gone) return;
                // a long call done: its cells to the scene threads
                if (_job != null && _job.Done)
                {
                    foreach (var shot in _job.Out) Compile(shot);
                    _job = null;
                }
                if (_job == null && _compiling < 4 && !RigThread.Busy && !NativeRig.Booting && NativeRig.Ready()) Post();
                Draw();
            }

            void Post()
            {
                // the rest poses first (dancers, then the crowd), then the dancers' dances, then the crowd's cheers
                Pics s = null; bool rest = false;
                for (int pass = 0; pass < 4 && s == null; pass++)
                    foreach (var q in _sheets)
                    {
                        if (!q.Kept || (pass % 2 == 0) != (q.Kind == BeatKind.Dance)) continue;
                        if (pass < 2) { if (!q.Asked[0]) { s = q; rest = true; break; } }
                        else if (q.Next < q.Has.Length) { s = q; break; }
                    }
                if (s == null) { if (_mountId >= 0) PostUnmount(); return; }
                var cells = new List<int>();
                if (rest) cells.Add(0);
                else { int per = s.Kind == BeatKind.Dance ? 5 : 4; while (cells.Count < per && s.Next < s.Has.Length) cells.Add(s.Next++); }
                foreach (var c in cells) s.Asked[c] = true;
                // (a rest pose alone: the squishy let go after it, the next rest pose is someone else's)
                var job = new Job { S = s, Gen = s.Gen, Cells = cells.ToArray(), Unmount = rest || s.Next >= s.Has.Length };
                _job = job;
                string key = s.Key; var kind = s.Kind;
                RigThread.PostLong(() =>
                {
                    try
                    {
                        if (_mountKey != key)
                        {
                            if (_mountId >= 0) BeatStudio.Unmount(_mountId);
                            _mountId = -1; _mountKey = null;
                            _mountId = BeatStudio.Mount(key); _mountKey = key;
                        }
                        foreach (var c in job.Cells)
                        {
                            string svg = null;
                            try { svg = BeatStudio.Shoot(_mountId, kind, c); } catch (Exception) { }
                            job.Out.Add(new Shot { S = job.S, Gen = job.Gen, Cell = c, Svg = svg });
                        }
                        if (job.Unmount) { BeatStudio.Unmount(_mountId); _mountId = -1; _mountKey = null; }
                    }
                    catch (Exception) { _mountId = -1; _mountKey = null; }
                    finally { job.Done = true; }
                });
            }
            void PostUnmount()
            {
                var job = new Job { Cells = Array.Empty<int>() };
                _job = job;
                RigThread.PostLong(() => { try { if (_mountId >= 0) BeatStudio.Unmount(_mountId); } catch (Exception) { } finally { _mountId = -1; _mountKey = null; job.Done = true; } });
            }

            void Compile(Shot shot)
            {
                if (shot.Svg == null || shot.Gen != shot.S.Gen) return;
                _compiling++;
                int px = BeatStudio.CellPx(shot.S.Kind);
                SceneWorkers.Run(() =>
                {
                    try
                    {
                        shot.Scene = SvgScene.Compile(SvgMarkup.Parse(shot.Svg), px, px);
                        if (shot.Cell == 0) shot.Foot = BeatStudio.Foot(shot.Scene, px);
                    }
                    catch (Exception) { shot.Scene = null; }
                    shot.Svg = null;
                    lock (_ready) _ready.Enqueue(shot);
                });
            }

            // a few compiled cells into their sheets, about 3 ms a frame
            void Draw()
            {
                _clock.Restart();
                while (true)
                {
                    Shot shot;
                    lock (_ready) { if (_ready.Count == 0) return; shot = _ready.Dequeue(); }
                    _compiling--;
                    var s = shot.S;
                    if (shot.Scene == null || shot.Gen != s.Gen || !s.Kept) continue;
                    int px = BeatStudio.CellPx(s.Kind), cols = BeatStudio.Cols(s.Kind);
                    if (s.Rt == null)
                    {
                        s.Rt = VectorRenderer.Plain(cols * px, BeatStudio.Rows(s.Kind) * px, "drop the beat photos " + s.Key);
                        var was = RenderTexture.active; RenderTexture.active = s.Rt; GL.Clear(false, true, Color.clear); RenderTexture.active = was;
                        if (_s._shader == null) _s._shader = Resources.Load<Shader>("Club/Beat/BeatSprite");
                        if (_s._shader != null) s.Mat = new Material(_s._shader) { mainTexture = s.Rt, name = "drop the beat photos " + s.Key };
                    }
                    var tmp = RenderTexture.GetTemporary(px, px, 0, RenderTextureFormat.ARGB32);
                    _s.Renderer().RenderBaked(shot.Scene, tmp);
                    int x = (shot.Cell % cols) * px, y = (shot.Cell / cols) * px;
                    Graphics.CopyTexture(tmp, 0, 0, 0, 0, px, px, s.Rt, 0, 0, x, s.Rt.height - y - px);
                    RenderTexture.ReleaseTemporary(tmp);
                    s.Has[shot.Cell] = true;
                    if (shot.Foot >= 0) s.Foot = shot.Foot;
                    if (_clock.Elapsed.TotalMilliseconds > 3) return;
                }
            }

            public void Dispose()
            {
                _gone = true;
                foreach (var s in _sheets) Free(s);
                _sheets.Clear(); _ids.Clear();
                lock (_ready) _ready.Clear();
                // (the studio's squishy let go on the rig's thread, after what's running there)
                if (_mountId >= 0 || _job != null) RigThread.PostLong(() => { try { if (_mountId >= 0) BeatStudio.Unmount(_mountId); } catch (Exception) { } _mountId = -1; _mountKey = null; });
            }
        }
    }
}
