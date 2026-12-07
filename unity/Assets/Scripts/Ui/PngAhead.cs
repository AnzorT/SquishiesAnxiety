// A PNG (or a JPEG: Ui/Jpeg) decoded off the main thread (2026-11-30): Texture2D.LoadImage decodes where it's called, 8-45 ms of the A15's main
// thread a picture (a card's 1024 px atlas, a page's lettering, a squishy's cut-out), and a screen that opens has a dozen.
// Here the bytes are decoded on a scene worker (Vector/SceneWorkers) and the main thread only makes the texture from the
// pixels (Make): the same pixels LoadImage gives (straight alpha, as the file has them). 8 bits a channel, not interlaced:
// what the exports are; anything else says so (Failed) and is LoadImage's, as before.
using System;
using System.IO;
using System.IO.Compression;
using SquishSquad.Vector;
using Unity.Collections;
using UnityEngine;

namespace SquishSquad.Ui
{
    public sealed class PngAhead : IPixelRows
    {
        byte[] _file;
        // (outside the garbage collector's heap: a page's pictures were ~100 MB of it, and the collections that made)
        NativeArray<byte> _px;
        int _w, _h;
        void IPixelRows.Size(int w, int h) { _w = w; _h = h; _px = new NativeArray<byte>(w * h * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory); }
        // (a texture's rows go from the bottom)
        void IPixelRows.Row(int y, byte[] rgba) => NativeArray<byte>.Copy(rgba, 0, _px, (_h - 1 - y) * _w * 4, _w * 4);
        void Free() { if (_px.IsCreated) _px.Dispose(); _px = default; }
        /// <summary>Not wanted any more.</summary>
        public void Drop() { if (_st != 0) Free(); else _dropped = true; _file = null; }
        volatile bool _dropped;
#if !UNITY_EDITOR
        ~PngAhead() { Free(); }
#endif
        volatile int _st;   // 0 decoding, 1 decoded, 2 not here (LoadImage)
        public bool Ready => _st != 0;
        public bool Failed => _st == 2;

        /// <summary>Starts decoding a PNG file's bytes.</summary>
        public static PngAhead Start(byte[] file)
        {
            var p = new PngAhead { _file = file };
            SceneWorkers.Run(() =>
            {
                try
                {
                    if (p._dropped) { p._st = 2; return; }
                    bool ok = file.Length > 2 && file[0] == 0xFF ? Jpeg.Decode(file, p) : Decode(file, p);
                    if (!ok || p._dropped) p.Free();
                    p._st = ok && !p._dropped ? 1 : 2;
                }
                catch (Exception) { p.Free(); p._st = 2; }
            });
            return p;
        }

        /// <summary>(The main thread, Ready) the texture; `mips`: with mipmaps, `linear`: not sRGB (as `new Texture2D`'s).</summary>
        public Texture2D Make(string name, bool mips = false, bool linear = false, bool readable = false)
        {
            if (_st == 1)
            {
                var t = new Texture2D(_w, _h, TextureFormat.RGBA32, mips, linear) { name = name };
                if (mips) { t.SetPixelData(_px, 0); t.Apply(true, !readable); }
                else { t.LoadRawTextureData(_px); t.Apply(false, !readable); }
                Free(); _file = null;
                return t;
            }
            var o = new Texture2D(2, 2, TextureFormat.RGBA32, mips, linear) { name = name };
            bool ok = o.LoadImage(_file, !readable);
            _file = null;
            if (ok) return o;
            UnityEngine.Object.Destroy(o);
            return null;
        }

        // false: a kind of PNG not done here
        public static bool Decode(byte[] f, IPixelRows to)
        {
            int w = 0, h = 0;
            if (f.Length < 33 || f[0] != 0x89 || f[1] != 'P' || f[2] != 'N' || f[3] != 'G') return false;
            int type = 0; byte[] pal = null, trns = null;
            var idat = new MemoryStream(f.Length);
            for (int at = 8; at + 12 <= f.Length;)
            {
                int len = Int(f, at), tag = Int(f, at + 4), d = at + 8;
                if (len < 0 || d + len + 4 > f.Length) return false;
                if (tag == 0x49484452)   // IHDR
                {
                    w = Int(f, d); h = Int(f, d + 4); type = f[d + 9];
                    if (f[d + 8] != 8 || f[d + 10] != 0 || f[d + 11] != 0 || f[d + 12] != 0 || w <= 0 || h <= 0) return false;
                }
                else if (tag == 0x504C5445) { pal = new byte[len]; Buffer.BlockCopy(f, d, pal, 0, len); }
                else if (tag == 0x74524E53) { trns = new byte[len]; Buffer.BlockCopy(f, d, trns, 0, len); }
                else if (tag == 0x49444154) idat.Write(f, d, len);
                else if (tag == 0x49454E44) break;
                at = d + len + 4;
            }
            int ch = type == 6 ? 4 : type == 2 ? 3 : type == 4 ? 2 : type == 0 || type == 3 ? 1 : 0;
            if (ch == 0 || idat.Length < 6 || (type == 3 && pal == null) || (trns != null && type != 3)) return false;
            int stride = w * ch;
            to.Size(w, h);
            var o = new byte[w * 4];
            var row = new byte[stride + 1]; var prev = new byte[stride + 1];
            idat.Position = 2;   // (zlib's two bytes: DeflateStream reads the raw stream)
            using (var z = new DeflateStream(idat, CompressionMode.Decompress))
            {
                for (int y = 0; y < h; y++)
                {
                    for (int got = 0; got < stride + 1;) { int n = z.Read(row, got, stride + 1 - got); if (n <= 0) return false; got += n; }
                    // the row's filter undone (row[1..], prev[1..])
                    switch (row[0])
                    {
                        case 0: break;
                        case 1: for (int i = 1 + ch; i <= stride; i++) row[i] = (byte)(row[i] + row[i - ch]); break;
                        case 2: for (int i = 1; i <= stride; i++) row[i] = (byte)(row[i] + prev[i]); break;
                        case 3:
                            for (int i = 1; i <= ch; i++) row[i] = (byte)(row[i] + (prev[i] >> 1));
                            for (int i = 1 + ch; i <= stride; i++) row[i] = (byte)(row[i] + ((row[i - ch] + prev[i]) >> 1));
                            break;
                        case 4:
                            for (int i = 1; i <= ch; i++) row[i] = (byte)(row[i] + prev[i]);
                            for (int i = 1 + ch; i <= stride; i++)
                            {
                                int a = row[i - ch], b = prev[i], c = prev[i - ch], p = a + b - c, pa = p > a ? p - a : a - p, pb = p > b ? p - b : b - p, pc = p > c ? p - c : c - p;
                                row[i] = (byte)(row[i] + (pa <= pb && pa <= pc ? a : pb <= pc ? b : c));
                            }
                            break;
                        default: return false;
                    }
                    int q = 0, s = 1;
                    switch (type)
                    {
                        case 6: Buffer.BlockCopy(row, 1, o, q, stride); break;
                        case 2: for (int x = 0; x < w; x++, q += 4, s += 3) { o[q] = row[s]; o[q + 1] = row[s + 1]; o[q + 2] = row[s + 2]; o[q + 3] = 255; } break;
                        case 4: for (int x = 0; x < w; x++, q += 4, s += 2) { o[q] = o[q + 1] = o[q + 2] = row[s]; o[q + 3] = row[s + 1]; } break;
                        case 0: for (int x = 0; x < w; x++, q += 4, s++) { o[q] = o[q + 1] = o[q + 2] = row[s]; o[q + 3] = 255; } break;
                        default:
                            for (int x = 0; x < w; x++, q += 4, s++)
                            {
                                int k = row[s], k3 = k * 3;
                                if (k3 + 2 >= pal.Length) return false;
                                o[q] = pal[k3]; o[q + 1] = pal[k3 + 1]; o[q + 2] = pal[k3 + 2]; o[q + 3] = trns != null && k < trns.Length ? trns[k] : (byte)255;
                            }
                            break;
                    }
                    to.Row(y, o);
                    var t = row; row = prev; prev = t;
                }
            }
            return true;
        }
        static int Int(byte[] f, int i) => (f[i] << 24) | (f[i + 1] << 16) | (f[i + 2] << 8) | f[i + 3];
    }
}
