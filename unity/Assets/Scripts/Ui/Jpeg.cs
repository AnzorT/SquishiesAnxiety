// A baseline JPEG decoded off the main thread (2026-11-30: Ui/PngAhead): Texture2D.LoadImage decodes where it's called,
// 60-110 ms of the A15's main thread for a screen's backdrop (the menu's house, the intro's nights, the Characters page).
// The arithmetic is the usual decoder's (libjpeg's slow integer IDCT, its triangle filter for halved chroma, its fixed-point
// YCC to RGB), so the pixels are the ones it gives; checked against it on every JPEG in the app's Resources.
// Baseline, 8 bits, 1 or 3 components, 4:4:4 or 4:2:0: what the exports are; anything else: null (LoadImage's, as before).
using System;

namespace SquishSquad.Ui
{
    /// <summary>Where a decoded picture's pixels go: RGBA, a row at a time, from the top (`rgba` is the decoder's own, used again).</summary>
    public interface IPixelRows { void Size(int w, int h); void Row(int y, byte[] rgba); }

    public static class Jpeg
    {
        sealed class Comp { public int Id, H, V, Tq, Td, Ta, Pred, Wb, Hb, Stride, W, Ht; public byte[] S; }
        sealed class Huff
        {
            public readonly short[] Fast = new short[512];   // (code length << 8 | symbol), 0: longer than 9 bits
            public readonly int[] MaxCode = new int[18], Delta = new int[17]; public byte[] Vals;
        }
        static readonly byte[] Zig = { 0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30, 37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63 };

        /// <summary>RGBA, a row at a time from the top (`to`); false: a kind of JPEG not done here.</summary>
        public static bool Decode(byte[] f, IPixelRows to)
        {
            int w = 0, h = 0;
            if (f.Length < 4 || f[0] != 0xFF || f[1] != 0xD8) return false;
            var qt = new int[4][]; var dc = new Huff[4]; var ac = new Huff[4];
            Comp[] cs = null; int restart = 0, p = 2;
            while (p + 4 <= f.Length)
            {
                if (f[p] != 0xFF) return false;
                int m = f[p + 1];
                if (m == 0xFF) { p++; continue; }
                if (m == 0xD8 || (m >= 0xD0 && m <= 0xD7)) { p += 2; continue; }
                int len = (f[p + 2] << 8) | f[p + 3], d = p + 4, end = p + 2 + len;
                if (end > f.Length) return false;
                switch (m)
                {
                    case 0xDB:
                        while (d < end)
                        {
                            int pq = f[d] >> 4, tq = f[d] & 15; d++;
                            if (pq != 0 || tq > 3) return false;
                            var q = qt[tq] = new int[64];
                            for (int i = 0; i < 64; i++) q[Zig[i]] = f[d++];
                        }
                        break;
                    case 0xC4:
                        while (d < end)
                        {
                            int tc = f[d] >> 4, th = f[d] & 15; d++;
                            if (tc > 1 || th > 3) return false;
                            var t = Table(f, ref d);
                            if (tc == 0) dc[th] = t; else ac[th] = t;
                        }
                        break;
                    case 0xC0:
                    {
                        if (f[d] != 8) return false;
                        h = (f[d + 1] << 8) | f[d + 2]; w = (f[d + 3] << 8) | f[d + 4];
                        int n = f[d + 5]; d += 6;
                        if ((n != 1 && n != 3) || w == 0 || h == 0) return false;
                        cs = new Comp[n];
                        for (int i = 0; i < n; i++, d += 3) cs[i] = new Comp { Id = f[d], H = f[d + 1] >> 4, V = f[d + 1] & 15, Tq = f[d + 2] };
                        break;
                    }
                    case 0xC1: case 0xC2: case 0xC3: case 0xC5: case 0xC6: case 0xC7: case 0xC9: case 0xCA: case 0xCB: case 0xCD: case 0xCE: case 0xCF: return false;
                    case 0xDD: restart = (f[d] << 8) | f[d + 1]; break;
                    case 0xDA:
                    {
                        if (cs == null || f[d] != cs.Length) return false;
                        d++;
                        for (int i = 0; i < cs.Length; i++, d += 2) foreach (var c in cs) if (c.Id == f[d]) { c.Td = f[d + 1] >> 4; c.Ta = f[d + 1] & 15; }
                        return Scan(f, end, cs, qt, dc, ac, restart, w, h, to);
                    }
                }
                p = end;
            }
            return false;
        }
        // (the planes kept by the thread that decodes: ~4.6 MB of a big one's, not garbage each time)
        [ThreadStatic] static byte[][] _planes;
        static byte[] Plane(int i, int n)
        {
            _planes ??= new byte[3][];
            if (_planes[i] == null || _planes[i].Length < n) _planes[i] = new byte[n];
            return _planes[i];
        }

        static Huff Table(byte[] f, ref int d)
        {
            var t = new Huff();
            int n = 0; for (int i = 0; i < 16; i++) n += f[d + i];
            t.Vals = new byte[n];
            Buffer.BlockCopy(f, d + 16, t.Vals, 0, n);
            int code = 0, k = 0;
            for (int l = 1; l <= 16; l++)
            {
                int c = f[d + l - 1];
                t.Delta[l] = k - code;
                for (int i = 0; i < c; i++, code++, k++)
                    if (l <= 9) { int b = code << (9 - l), e = b + (1 << (9 - l)); for (int x = b; x < e; x++) t.Fast[x] = (short)((l << 8) | t.Vals[k]); }
                t.MaxCode[l] = c > 0 ? code - 1 : -1;
                code <<= 1;
            }
            t.MaxCode[17] = int.MaxValue;
            d += 16 + n;
            return t;
        }

        // ---- the bits ----
        struct Bits
        {
            public byte[] F; public int P; uint _b; int _n; public bool End;
            public void Reset(int p) { P = p; _b = 0; _n = 0; }
            void Fill()
            {
                while (_n <= 24)
                {
                    int v = 0;
                    if (P < F.Length)
                    {
                        v = F[P];
                        if (v == 0xFF) { int x = P + 1 < F.Length ? F[P + 1] : 0xD9; if (x == 0) P += 2; else { v = 0; End = true; } }
                        else P++;
                    }
                    _b |= (uint)v << (24 - _n); _n += 8;
                }
            }
            public int Symbol(Huff h)
            {
                if (_n < 16) Fill();
                int e = h.Fast[_b >> 23];
                if (e != 0) { int l = e >> 8; _b <<= l; _n -= l; return e & 255; }
                for (int l = 10; l <= 16; l++)
                {
                    int code = (int)(_b >> (32 - l));
                    if (h.MaxCode[l] >= 0 && code <= h.MaxCode[l]) { _b <<= l; _n -= l; return h.Vals[code + h.Delta[l]]; }
                }
                _b <<= 16; _n -= 16;
                return 0;
            }
            public int Receive(int s)
            {
                if (s == 0) return 0;
                if (_n < s) Fill();
                int v = (int)(_b >> (32 - s)); _b <<= s; _n -= s;
                return v < (1 << (s - 1)) ? v - (1 << s) + 1 : v;
            }
        }

        static bool Scan(byte[] f, int at, Comp[] cs, int[][] qt, Huff[] dc, Huff[] ac, int restart, int w, int h, IPixelRows to)
        {
            int hm = 1, vm = 1;
            foreach (var c in cs) { hm = Math.Max(hm, c.H); vm = Math.Max(vm, c.V); }
            if (cs.Length == 1) { cs[0].H = cs[0].V = hm = vm = 1; }
            else
            {
                if (cs[0].H != hm || cs[0].V != vm || cs[1].H != 1 || cs[1].V != 1 || cs[2].H != 1 || cs[2].V != 1) return false;
                if (!((hm == 1 && vm == 1) || (hm == 2 && vm == 2))) return false;
            }
            int mx = (w + 8 * hm - 1) / (8 * hm), my = (h + 8 * vm - 1) / (8 * vm);
            foreach (var c in cs)
            {
                if (c.Tq > 3 || qt[c.Tq] == null || c.Td > 3 || c.Ta > 3 || dc[c.Td] == null || ac[c.Ta] == null) return false;
                c.Wb = mx * c.H; c.Hb = my * c.V; c.Stride = c.Wb * 8; c.S = Plane(Array.IndexOf(cs, c), c.Stride * c.Hb * 8);
                c.W = (w * c.H + hm - 1) / hm; c.Ht = (h * c.V + vm - 1) / vm;
            }
            var bits = new Bits { F = f }; bits.Reset(at);
            var blk = new int[64]; var ws = new int[64];
            int left = restart;
            for (int y = 0; y < my; y++)
                for (int x = 0; x < mx; x++)
                {
                    if (restart > 0 && left == 0)
                    {
                        // the restart marker: the next one in the file
                        int q = bits.P; while (q + 1 < f.Length && !(f[q] == 0xFF && f[q + 1] >= 0xD0 && f[q + 1] <= 0xD7)) q++;
                        bits.Reset(q + 2); bits.End = false;
                        foreach (var c in cs) c.Pred = 0;
                        left = restart;
                    }
                    for (int ci = 0; ci < cs.Length; ci++)
                    {
                        var c = cs[ci]; var D = dc[c.Td]; var A = ac[c.Ta]; var q = qt[c.Tq];
                        for (int v = 0; v < c.V; v++)
                            for (int u = 0; u < c.H; u++)
                            {
                                Array.Clear(blk, 0, 64);
                                c.Pred += bits.Receive(bits.Symbol(D));
                                blk[0] = c.Pred * q[0];
                                bool any = false;
                                for (int k = 1; k < 64;)
                                {
                                    int rs = bits.Symbol(A), r = rs >> 4, s = rs & 15;
                                    if (s == 0) { if (r != 15) break; k += 16; continue; }
                                    k += r;
                                    if (k > 63) break;
                                    int z = Zig[k++];
                                    blk[z] = bits.Receive(s) * q[z];
                                    any = true;
                                }
                                Idct(blk, ws, any, c.S, ((y * c.V + v) * 8) * c.Stride + (x * c.H + u) * 8, c.Stride);
                            }
                    }
                    left--;
                }
            Colour(cs, w, h, hm, vm, to);
            return true;
        }

        // libjpeg's jidctint: the accurate integer inverse DCT
        const int CB = 13, P1 = 2;
        const int F0298 = 2446, F0390 = 3196, F0541 = 4433, F0765 = 6270, F0899 = 7373, F1175 = 9633, F1501 = 12299, F1847 = 15137, F1961 = 16069, F2053 = 16819, F2562 = 20995, F3072 = 25172;
        static byte Clamp(int v) => (byte)(v < 0 ? 0 : v > 255 ? 255 : v);
        static void Idct(int[] b, int[] ws, bool any, byte[] o, int at, int stride)
        {
            if (!any)
            {
                byte v = Clamp(((((b[0] << P1) + (1 << (P1 + 2))) >> (P1 + 3)) + 128));
                for (int y = 0; y < 8; y++, at += stride) for (int x = 0; x < 8; x++) o[at + x] = v;
                return;
            }
            for (int i = 0; i < 8; i++)
            {
                if (b[i + 8] == 0 && b[i + 16] == 0 && b[i + 24] == 0 && b[i + 32] == 0 && b[i + 40] == 0 && b[i + 48] == 0 && b[i + 56] == 0)
                {
                    int dcv = b[i] << P1;
                    for (int k = 0; k < 64; k += 8) ws[i + k] = dcv;
                    continue;
                }
                int z2 = b[i + 16], z3 = b[i + 48];
                int z1 = (z2 + z3) * F0541, t2 = z1 - z3 * F1847, t3 = z1 + z2 * F0765;
                z2 = b[i]; z3 = b[i + 32];
                int t0 = (z2 + z3) << CB, t1 = (z2 - z3) << CB;
                int t10 = t0 + t3, t13 = t0 - t3, t11 = t1 + t2, t12 = t1 - t2;
                t0 = b[i + 56]; t1 = b[i + 40]; t2 = b[i + 24]; t3 = b[i + 8];
                z1 = t0 + t3; z2 = t1 + t2; z3 = t0 + t2; int z4 = t1 + t3, z5 = (z3 + z4) * F1175;
                t0 *= F0298; t1 *= F2053; t2 *= F3072; t3 *= F1501;
                z1 *= -F0899; z2 *= -F2562; z3 = z3 * -F1961 + z5; z4 = z4 * -F0390 + z5;
                t0 += z1 + z3; t1 += z2 + z4; t2 += z2 + z3; t3 += z1 + z4;
                const int sh = CB - P1, rd = 1 << (sh - 1);
                ws[i] = (t10 + t3 + rd) >> sh; ws[i + 56] = (t10 - t3 + rd) >> sh;
                ws[i + 8] = (t11 + t2 + rd) >> sh; ws[i + 48] = (t11 - t2 + rd) >> sh;
                ws[i + 16] = (t12 + t1 + rd) >> sh; ws[i + 40] = (t12 - t1 + rd) >> sh;
                ws[i + 24] = (t13 + t0 + rd) >> sh; ws[i + 32] = (t13 - t0 + rd) >> sh;
            }
            for (int r = 0; r < 64; r += 8, at += stride)
            {
                int z2 = ws[r + 2], z3 = ws[r + 6];
                int z1 = (z2 + z3) * F0541, t2 = z1 - z3 * F1847, t3 = z1 + z2 * F0765;
                int t0 = (ws[r] + ws[r + 4]) << CB, t1 = (ws[r] - ws[r + 4]) << CB;
                int t10 = t0 + t3, t13 = t0 - t3, t11 = t1 + t2, t12 = t1 - t2;
                t0 = ws[r + 7]; t1 = ws[r + 5]; t2 = ws[r + 3]; t3 = ws[r + 1];
                z1 = t0 + t3; z2 = t1 + t2; z3 = t0 + t2; int z4 = t1 + t3, z5 = (z3 + z4) * F1175;
                t0 *= F0298; t1 *= F2053; t2 *= F3072; t3 *= F1501;
                z1 *= -F0899; z2 *= -F2562; z3 = z3 * -F1961 + z5; z4 = z4 * -F0390 + z5;
                t0 += z1 + z3; t1 += z2 + z4; t2 += z2 + z3; t3 += z1 + z4;
                const int sh = CB + P1 + 3, rd = 1 << (sh - 1);
                o[at] = Clamp(((t10 + t3 + rd) >> sh) + 128); o[at + 7] = Clamp(((t10 - t3 + rd) >> sh) + 128);
                o[at + 1] = Clamp(((t11 + t2 + rd) >> sh) + 128); o[at + 6] = Clamp(((t11 - t2 + rd) >> sh) + 128);
                o[at + 2] = Clamp(((t12 + t1 + rd) >> sh) + 128); o[at + 5] = Clamp(((t12 - t1 + rd) >> sh) + 128);
                o[at + 3] = Clamp(((t13 + t0 + rd) >> sh) + 128); o[at + 4] = Clamp(((t13 - t0 + rd) >> sh) + 128);
            }
        }

        // the planes as RGBA, halved chroma by libjpeg's triangle filter (h2v2_fancy_upsample)
        static void Colour(Comp[] cs, int w, int h, int hm, int vm, IPixelRows to)
        {
            to.Size(w, h);
            var o = new byte[w * 4];
            var crR = new int[256]; var cbB = new int[256]; var crG = new int[256]; var cbG = new int[256];
            for (int i = 0; i < 256; i++)
            {
                int x = i - 128;
                crR[i] = (91881 * x + 32768) >> 16; cbB[i] = (116130 * x + 32768) >> 16;
                crG[i] = -46802 * x; cbG[i] = -22554 * x + 32768;
            }
            var Y = cs[0];
            byte[] ub = null, vb = null; int[] sum = null;
            if (cs.Length == 3 && hm == 2) { ub = new byte[cs[1].W * 2 + 2]; vb = new byte[cs[1].W * 2 + 2]; sum = new int[cs[1].W]; }
            for (int y = 0; y < h; y++)
            {
                int q = 0, yr = y * Y.Stride;
                if (cs.Length == 1) { for (int x = 0; x < w; x++, q += 4) { o[q] = o[q + 1] = o[q + 2] = Y.S[yr + x]; o[q + 3] = 255; } to.Row(y, o); continue; }
                byte[] U, V2; int ur, vr;
                if (hm == 1) { U = cs[1].S; V2 = cs[2].S; ur = y * cs[1].Stride; vr = y * cs[2].Stride; }
                else { Up(cs[1], y, ub, sum); Up(cs[2], y, vb, sum); U = ub; V2 = vb; ur = vr = 0; }
                for (int x = 0; x < w; x++, q += 4)
                {
                    int l = Y.S[yr + x], cb = U[ur + x], cr = V2[vr + x];
                    o[q] = Clamp(l + crR[cr]); o[q + 1] = Clamp(l + ((cbG[cb] + crG[cr]) >> 16)); o[q + 2] = Clamp(l + cbB[cb]); o[q + 3] = 255;
                }
                to.Row(y, o);
            }
        }
        static void Up(Comp c, int y, byte[] o, int[] s)
        {
            int near = y >> 1, far = (y & 1) == 0 ? near - 1 : near + 1, n = c.W;
            // (past the first and the last row of the plane as decoded: the row itself)
            far = Math.Max(0, Math.Min(c.Hb * 8 - 1, far)); if (far >= c.Ht) far = c.Ht - 1; if (near >= c.Ht) near = c.Ht - 1;
            int a = near * c.Stride, b = far * c.Stride;
            for (int i = 0; i < n; i++) s[i] = c.S[a + i] * 3 + c.S[b + i];
            if (n == 1) { o[0] = (byte)((s[0] * 4 + 8) >> 4); o[1] = (byte)((s[0] * 4 + 7) >> 4); return; }
            o[0] = (byte)((s[0] * 4 + 8) >> 4); o[1] = (byte)((s[0] * 3 + s[1] + 7) >> 4);
            for (int i = 1; i < n - 1; i++) { int t = s[i] * 3; o[2 * i] = (byte)((t + s[i - 1] + 8) >> 4); o[2 * i + 1] = (byte)((t + s[i + 1] + 7) >> 4); }
            int e = n - 1;
            o[2 * e] = (byte)((s[e] * 3 + s[e - 1] + 8) >> 4); o[2 * e + 1] = (byte)((s[e] * 4 + 7) >> 4);
        }
    }
}
