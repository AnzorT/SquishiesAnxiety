// Big pictures drawn once from the same markup every time (the Game Park's backdrop, MY HOUSE's room layers), kept on the
// device between sessions as their pixels (2026-11-29). Drawing them is a single frame the vector renderer can't split:
// the park's 2630 x 1174 backdrop (1482 fills, 50 layers, 17 filters) was ~0.6 s of the A15's GPU on the first visit to
// the Game Park, the Dance Room's base layer ~1.1 s. Read back from a file they're ~12 MB from storage and an upload.
// A picture is kept by the app's build, its markup (a 64-bit hash) and its size, so another build or another markup
// draws it again; the first time after an install or an update still draws it. Written off the main thread (the
// pixels come back from the GPU later: AsyncGPUReadback), at most MaxBytes in all (the oldest go). PerfLab baked=0: off.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace SquishSquad.App
{
    public static class BakedCache
    {
        const long MaxBytes = 400L << 20;
        static string _dir;

        static string Dir()
        {
            if (_dir != null) return _dir;
            _dir = Path.Combine(Application.persistentDataPath, "baked");
            try
            {
                Directory.CreateDirectory(_dir);
                // (another build's pictures: gone)
                string mine = Application.buildGUID ?? "";
                foreach (var f in Directory.GetFiles(_dir)) if (!Path.GetFileName(f).StartsWith(mine, StringComparison.Ordinal)) File.Delete(f);
            }
            catch (Exception e) { Debug.LogWarning("[BakedCache] " + e.Message); }
            return _dir;
        }

        /// <summary>The key of a picture drawn from `markup` at w x h px (with `what` saying anything else it depends on).</summary>
        public static string Key(string markup, int w, int h, string what = "")
        {
            ulong x = 1469598103934665603UL;
            foreach (char c in markup) { x ^= c; x *= 1099511628211UL; }
            foreach (char c in what) { x ^= c; x *= 1099511628211UL; }
            return (_build ?? (_build = Application.buildGUID ?? "")) + "-" + x.ToString("x16") + "-" + w + "x" + h;
        }

        static string FileOf(string key) => Path.Combine(Dir(), key + ".raw");

        /// <summary>The kept picture as a new render texture of its size (ARGB32, no MSAA), or null when there's none.</summary>
        public static RenderTexture Load(string key, int w, int h, string name)
        {
            if (!PerfLab.Baked) return null;
            var f = FileOf(key);
            // (round 6, 2026-12-19: straight into the texture's own memory; it was a managed array of the whole picture, ~10 MB of
            //  garbage and a copy more at each game's loading screen)
            Texture2D tex = null;
            try
            {
                if (!File.Exists(f)) return null;
                using (var fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read, 1))
                {
                    int all = w * h * 4, at = 0;
                    if (fs.Length != all) return null;
                    tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
                    var px = tex.GetRawTextureData<byte>();
                    while (at < all) { int n = fs.Read(px.GetSubArray(at, Math.Min(1 << 20, all - at)).AsSpan()); if (n <= 0) break; at += n; }
                    if (at < all) { UnityEngine.Object.Destroy(tex); return null; }
                }
            }
            catch (Exception) { if (tex != null) UnityEngine.Object.Destroy(tex); return null; }
            tex.Apply(false, true);
            var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { name = name, hideFlags = HideFlags.HideAndDontSave };
            rt.Create();
            // (the texels as they are: the same size, point sampled; the project draws in gamma, no conversion either way)
            var was = RenderTexture.active;
            Graphics.Blit(tex, rt);
            RenderTexture.active = was;
            UnityEngine.Object.Destroy(tex);
            try { File.SetLastWriteTimeUtc(f, DateTime.UtcNow); } catch (Exception) { }
            return rt;
        }

        /// <summary>Keeps `rt`'s pixels as `key` (read back from the GPU when it's done, written off the main thread).</summary>
        public static void Save(string key, RenderTexture rt)
        {
            if (!PerfLab.Baked || rt == null || !SystemInfo.supportsAsyncGPUReadback) return;
            var f = FileOf(key);
            if (File.Exists(f)) return;
            int w = rt.width, h = rt.height;
            AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32, r =>
            {
                if (r.hasError) return;
                var got = r.GetData<byte>();
                if (got.Length != w * h * 4) return;
                // (2026-11-30: a copy outside the garbage collector's heap: a managed array of ~10 MB made a collection)
                var px = new NativeArray<byte>(got.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                px.CopyFrom(got);
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        var tmp = f + ".tmp";
                        using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 1))
                            for (int at = 0; at < px.Length;) { int n = Math.Min(1 << 18, px.Length - at); fs.Write(px.GetSubArray(at, n).AsReadOnlySpan()); at += n; }
                        if (File.Exists(f)) File.Delete(f);
                        File.Move(tmp, f);
                        Trim();
                    }
                    catch (Exception) { /* drawn again next time */ }
                    finally { px.Dispose(); }
                });
            });
        }

        /// <summary>(The main thread) before Begin is called on another.</summary>
        public static void Init() { Dir(); _build = Application.buildGUID ?? ""; }
        static string _build;

        /// <summary>A kept picture being read (2026-11-30): the file on the caller's thread (not Unity's), then its rows uploaded
        /// a strip at a time (Step), so ~10 MB from storage and to the GPU is no frame's work. Load is the same at once.</summary>
        public sealed class Loading
        {
            readonly string _f; readonly int _w, _h;
            NativeArray<byte> _px;
            volatile int _st;   // 0 reading, 1 read, 2 none
            int _row; Texture2D _strip;
            bool _dropped;
            public RenderTexture Rt { get; private set; }
            public bool Read => _st == 1;
            public bool None => _st == 2;
            const int Rows = 128;

            internal Loading(string f, int w, int h) { _f = f; _w = w; _h = h; }
            internal void Run()
            {
                var px = default(NativeArray<byte>);
                try
                {
                    int all = _w * _h * 4;
                    using (var fs = new FileStream(_f, FileMode.Open, FileAccess.Read, FileShare.Read, 1))
                    {
                        if (fs.Length != all) { _st = 2; return; }
                        px = new NativeArray<byte>(all, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                        for (int at = 0; at < all;) { int n = fs.Read(px.GetSubArray(at, Math.Min(1 << 18, all - at)).AsSpan()); if (n <= 0) break; at += n; if (at == all) { _px = px; px = default; } }
                    }
                    if (!_px.IsCreated) { _st = 2; return; }
                    try { File.SetLastWriteTimeUtc(_f, DateTime.UtcNow); } catch (Exception) { }
                    _st = 1;
                }
                catch (Exception) { _st = 2; }
                finally { if (px.IsCreated) px.Dispose(); }
            }

            /// <summary>(The main thread, Read) uploads the next `strips`; true: Rt is the picture.</summary>
            public bool Step(string name, int strips)
            {
                if (Rt == null)
                {
                    Rt = new RenderTexture(_w, _h, 0, RenderTextureFormat.ARGB32) { name = name, hideFlags = HideFlags.HideAndDontSave };
                    Rt.Create();
                }
                for (; strips > 0 && _row < _h; strips--)
                {
                    int rows = Math.Min(Rows, _h - _row);
                    if (_strip == null || _strip.height != rows) { if (_strip != null) UnityEngine.Object.Destroy(_strip); _strip = new Texture2D(_w, rows, TextureFormat.RGBA32, false, true) { name = "strip", hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point }; }
                    _strip.LoadRawTextureData(_px.GetSubArray(_row * _w * 4, rows * _w * 4));
                    _strip.Apply(false, false);
                    // (the texels as they are)
                    Graphics.CopyTexture(_strip, 0, 0, 0, 0, _w, rows, Rt, 0, 0, 0, _row);
                    _row += rows;
                }
                if (_row < _h) return false;
                End();
                return true;
            }
            void End() { if (_px.IsCreated) _px.Dispose(); if (_strip != null) UnityEngine.Object.Destroy(_strip); _strip = null; }
            /// <summary>Not wanted any more.</summary>
            public void Drop()
            {
                if (_dropped) return;
                _dropped = true;
                if (_st == 1) End();   // (still being read: its bytes go when they're read and nobody takes them, at the app's end)
                if (Rt != null && _row < _h) { Rt.Release(); UnityEngine.Object.Destroy(Rt); Rt = null; }
            }
        }

        /// <summary>Reads the kept picture `key` here (not Unity's thread; Init first): None when there's none.</summary>
        public static Loading Begin(string key, int w, int h)
        {
            var l = new Loading(FileOf(key), w, h);
            l.Run();
            return l;
        }

        static readonly object Gate = new object();
        static void Trim()
        {
            lock (Gate)
            {
                var files = new List<FileInfo>();
                long all = 0;
                foreach (var p in Directory.GetFiles(Dir(), "*.raw")) { var fi = new FileInfo(p); files.Add(fi); all += fi.Length; }
                if (all <= MaxBytes) return;
                files.Sort((a, b) => a.LastWriteTimeUtc.CompareTo(b.LastWriteTimeUtc));
                foreach (var fi in files) { if (all <= MaxBytes) break; try { all -= fi.Length; fi.Delete(); } catch (Exception) { } }
            }
        }
    }
}
