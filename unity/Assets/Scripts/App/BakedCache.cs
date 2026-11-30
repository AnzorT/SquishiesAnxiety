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
            return (Application.buildGUID ?? "") + "-" + x.ToString("x16") + "-" + w + "x" + h;
        }

        static string FileOf(string key) => Path.Combine(Dir(), key + ".raw");

        /// <summary>The kept picture as a new render texture of its size (ARGB32, no MSAA), or null when there's none.</summary>
        public static RenderTexture Load(string key, int w, int h, string name)
        {
            if (!PerfLab.Baked) return null;
            var f = FileOf(key);
            byte[] px;
            try { if (!File.Exists(f)) return null; px = File.ReadAllBytes(f); }
            catch (Exception) { return null; }
            if (px.Length != w * h * 4) return null;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
            tex.LoadRawTextureData(px);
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
                var px = r.GetData<byte>().ToArray();
                if (px.Length != w * h * 4) return;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    try
                    {
                        var tmp = f + ".tmp";
                        File.WriteAllBytes(tmp, px);
                        if (File.Exists(f)) File.Delete(f);
                        File.Move(tmp, f);
                        Trim();
                    }
                    catch (Exception) { /* drawn again next time */ }
                });
            });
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
