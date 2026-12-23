// Draws a Squish Sort screen as Unity shows it, with the reference rasteriser: the exported page, then each layer of
// the level (an SVG or a picture in its box, transformed and faded as UiPiece places it; a door projected with its
// perspective, as SortDoorPiece's mesh does) and each card layer; and compares it with the app's screenshot.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SquishSquad.Games.Sort;
using SquishSquad.Ui;
using SquishSquad.Ui.Cards;
using SquishSquad.Vector;

static class Render
{
    const int SS = 2;
    static readonly Dictionary<string, (int, int, float[])> Images = new Dictionary<string, (int, int, float[])>();

    static (int, int, float[]) Load(string href)
    {
        if (Images.TryGetValue(href, out var c)) return c;
        var f = Program.Res(href + ".png");
        if (!File.Exists(f)) return (0, 0, null);
        var (w, h, rgba) = Png.Read(f);
        var px = new float[w * h * 4];
        for (int i = 0; i < px.Length; i++) px[i] = rgba[i] / 255f;
        return Images[href] = (w, h, px);
    }

    static string R(double v) => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

    static string Nest(string svg, string p)
    {
        int a = svg.IndexOf('>') + 1;
        var inner = svg.Substring(a, svg.LastIndexOf("</svg>") - a);
        return inner.Replace("id=\"", "id=\"" + p).Replace("href=\"#", "href=\"#" + p).Replace("url(#", "url(#" + p);
    }

    // a layer as UiPiece shows it: its markup drawn in its box plus its margin, transformed, faded
    static void Layer(StringBuilder sb, ref int n, string markup, string picture, float w, float h, float margin, Affine m, float opacity)
    {
        var p = "p" + n++ + "-";
        sb.Append($"<g transform=\"matrix({R(m.A)} {R(m.B)} {R(m.C)} {R(m.D)} {R(m.E)} {R(m.F)})\"{(opacity < 1 ? $" opacity=\"{R(Math.Max(0, opacity))}\"" : "")}>");
        if (picture != null)
        {
            // UiPiece.SetPicture fills its box: SortGame gives it the picture's contained box
            sb.Append($"<image href=\"{picture}\" x=\"0\" y=\"0\" width=\"{UiSvg.F(w)}\" height=\"{UiSvg.F(h)}\" preserveAspectRatio=\"xMidYMid meet\"/>");
        }
        else
        {
            sb.Append($"<defs><clipPath id=\"{p}room\"><rect x=\"{UiSvg.F(-margin)}\" y=\"{UiSvg.F(-margin)}\" width=\"{UiSvg.F(w + 2 * margin)}\" height=\"{UiSvg.F(h + 2 * margin)}\"/></clipPath></defs>");
            sb.Append($"<g clip-path=\"url(#{p}room)\">{Nest(markup, p)}</g>");
        }
        sb.Append("</g>");
    }

    static ReferenceRaster.Buffer Svg(string svg, int W, int H)
    {
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(svg), W, H, Affine.Identity, href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        return ReferenceRaster.Render(scene, W, H, SS);
    }

    static void Over(ReferenceRaster.Buffer acc, ReferenceRaster.Buffer top)
    {
        for (int i = 0; i < acc.P.Length; i += 4)
        {
            float a = top.P[i + 3];
            if (a <= 0) continue;
            float k = 1 - a;
            acc.P[i] = top.P[i] + acc.P[i] * k; acc.P[i + 1] = top.P[i + 1] + acc.P[i + 1] * k; acc.P[i + 2] = top.P[i + 2] + acc.P[i + 2] * k; acc.P[i + 3] = a + acc.P[i + 3] * k;
        }
    }

    // a door's face: drawn on its own at the screen's density, then laid on the screen as SortDoorPiece's mesh lays it:
    // a grid of View.GridX x View.GridY cells over its box (and margin), each vertex where View.Map puts it, each cell two
    // triangles drawn affine (the texture's place in each found from its corners), sampled bilinearly
    static void Door(ReferenceRaster.Buffer acc, SortLayer l, double k, int W, int H, double ox = 0, double oy = 0)
    {
        var d = l.Door;
        float m = l.Margin;
        int tw = (int)Math.Ceiling((l.W + 2 * m) * k), th = (int)Math.Ceiling((l.H + 2 * m) * k);
        ReferenceRaster.LoadImage = Load;
        var scene = SvgScene.Compile(SvgMarkup.Parse(l.Markup), l.W * k, l.H * k, Affine.Translate(m * k, m * k), href => { var i = Load(href); return i.Item3 == null ? ((int, int)?)null : (i.Item1, i.Item2); });
        var tex = ReferenceRaster.Render(scene, tw, th, SS);
        int TW = tw * SS, TH = th * SS;
        int NX = Math.Max(1, d.GridX), NY = Math.Max(1, d.GridY);
        // the grid's vertices on the screen (samples) and in the texture (its samples)
        var sx = new double[(NX + 1) * (NY + 1)]; var sy = new double[sx.Length]; var tu = new double[sx.Length]; var tv = new double[sx.Length];
        for (int j = 0; j <= NY; j++)
            for (int i = 0; i <= NX; i++)
            {
                int n = j * (NX + 1) + i;
                var p = d.Map(-m + (l.W + 2 * m) * i / NX, -m + (l.H + 2 * m) * j / NY);
                sx[n] = (p.X - ox) * k * SS; sy[n] = (p.Y - oy) * k * SS;
                tu[n] = (double)TW * i / NX; tv[n] = (double)TH * j / NY;
            }
        float op = l.Opacity;
        void Tri(int a, int b, int c)
        {
            double ax = sx[a], ay = sy[a], bx = sx[b], by = sy[b], cx = sx[c], cy = sy[c];
            double area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
            if (Math.Abs(area) < 1e-9) return;
            int x0 = Math.Max(0, (int)Math.Floor(Math.Min(ax, Math.Min(bx, cx)))), x1 = Math.Min(acc.W - 1, (int)Math.Ceiling(Math.Max(ax, Math.Max(bx, cx))));
            int y0 = Math.Max(0, (int)Math.Floor(Math.Min(ay, Math.Min(by, cy)))), y1 = Math.Min(acc.H - 1, (int)Math.Ceiling(Math.Max(ay, Math.Max(by, cy))));
            for (int py = y0; py <= y1; py++)
                for (int px = x0; px <= x1; px++)
                {
                    double qx = px + 0.5, qy = py + 0.5;
                    double w0 = ((bx - qx) * (cy - qy) - (by - qy) * (cx - qx)) / area;
                    double w1 = ((cx - qx) * (ay - qy) - (cy - qy) * (ax - qx)) / area;
                    double w2 = 1 - w0 - w1;
                    // (half-open edges, so neighbouring triangles don't both draw a sample on their shared edge)
                    if (w0 < 0 || w1 < 0 || w2 < 0 || (w0 == 0 && w1 < w2) || (w1 == 0 && w2 < w0)) continue;
                    double ttx = w0 * tu[a] + w1 * tu[b] + w2 * tu[c] - 0.5, tty = w0 * tv[a] + w1 * tv[b] + w2 * tv[c] - 0.5;
                    int ix = (int)Math.Floor(ttx), iy = (int)Math.Floor(tty);
                    if (ix < -1 || iy < -1 || ix >= TW || iy >= TH) continue;
                    double fx = ttx - ix, fy = tty - iy;
                    double r = 0, g = 0, bb = 0, al = 0;
                    for (int q = 0; q < 4; q++)
                    {
                        int X = ix + (q & 1), Y = iy + (q >> 1);
                        if (X < 0 || Y < 0 || X >= TW || Y >= TH) continue;
                        double wgt = ((q & 1) == 1 ? fx : 1 - fx) * ((q >> 1) == 1 ? fy : 1 - fy);
                        int ti = (Y * TW + X) * 4;
                        r += tex.P[ti] * wgt; g += tex.P[ti + 1] * wgt; bb += tex.P[ti + 2] * wgt; al += tex.P[ti + 3] * wgt;
                    }
                    if (al <= 0) continue;
                    r *= op; g *= op; bb *= op; al *= op;
                    int ai = (py * acc.W + px) * 4;
                    double kf = 1 - al;
                    acc.P[ai] = (float)(r + acc.P[ai] * kf); acc.P[ai + 1] = (float)(g + acc.P[ai + 1] * kf); acc.P[ai + 2] = (float)(bb + acc.P[ai + 2] * kf); acc.P[ai + 3] = (float)(al + acc.P[ai + 3] * kf);
                }
        }
        for (int j = 0; j < NY; j++)
            for (int i = 0; i < NX; i++)
            {
                int a = j * (NX + 1) + i, b = a + 1, c = a + NX + 1, e = c + 1;
                Tri(a, b, e); Tri(a, e, c);
            }
    }

    // `view` (x, y, w in dp): only that part of the 832 x 384 screen, scaled to fill W x H (poster crops); null: all of it
    public static byte[] Draw(string bg, IReadOnlyList<SortLayer> layers, IEnumerable<SquishSquad.Ui.Blitz.ICardView> cards, int W, int H, string svgOut = null, string overlay = null, (double x, double y, double w)? view = null)
    {
        var vb = view ?? (0, 0, 832);
        double k = W / vb.w;
        ReferenceRaster.Buffer acc = null;
        var sb = new StringBuilder();
        int n = 0;
        string viewBox = view == null ? "0 0 832 384" : $"{R(vb.x)} {R(vb.y)} {R(vb.w)} {R(vb.w * H / W)}";
        string size = view == null ? "width=\"832\" height=\"384\"" : $"width=\"{R(vb.w)}\" height=\"{R(vb.w * H / W)}\"";
        void Begin() { sb.Clear(); sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" {size} viewBox=\"{viewBox}\">"); }
        var all = new StringBuilder();
        void Flush()
        {
            sb.Append("</svg>");
            all.Append(sb.ToString()).Append('\n');
            var b = Svg(sb.ToString(), W, H);
            if (acc == null) acc = b; else Over(acc, b);
            Begin();
        }
        Begin();
        sb.Append(Nest(bg, "bg-"));
        foreach (var l in layers)
        {
            if (!l.Visible || l.Opacity <= 0) continue;
            if (l.Door != null) { Flush(); Door(acc, l, k, W, H, vb.x, vb.y); continue; }
            if (l.Markup == null && l.Picture == null) continue;
            Layer(sb, ref n, l.Markup, l.Picture, l.W, l.H, l.Margin, l.Transform, l.Opacity);
        }
        foreach (var c in cards)
            foreach (var l in c.Layers())
            {
                if (!l.Visible || l.Opacity <= 0 || l.Markup == null) continue;
                Layer(sb, ref n, l.Sweep?.Now(l.W, l.H) ?? l.Markup, null, l.W, l.H, l.Margin, l.Transform, l.Opacity);
            }
        if (overlay != null) sb.Append(overlay);   // raw markup over everything, in the 832 x 384 frame (TwistShots' arrows)
        Flush();
        if (svgOut != null) File.WriteAllText(svgOut, all.ToString());
        return ReferenceRaster.Resolve(acc, SS, W, H);
    }

    public static (int visible, int total) Compare(string bg, IReadOnlyList<SortLayer> layers, IEnumerable<SquishSquad.Ui.Blitz.ICardView> cards, string appPng, string outPng, string diffPng)
    {
        var (W, H, reference) = Png.Read(appPng);
        var ours = Draw(bg, layers, cards, W, H, Path.ChangeExtension(outPng, ".svg"));
        Png.Write(outPng, W, H, ours);
        int visible = 0, total = W * H;
        var diff = new byte[W * H * 4];
        for (int i = 0; i < W * H * 4; i += 4)
        {
            int d = Math.Max(Math.Abs(reference[i] - ours[i]), Math.Max(Math.Abs(reference[i + 1] - ours[i + 1]), Math.Abs(reference[i + 2] - ours[i + 2])));
            bool v = d > 24;
            if (v) visible++;
            byte gr = (byte)(ours[i] * 0.3 + 150);
            diff[i] = v ? (byte)255 : gr; diff[i + 1] = v ? (byte)0 : gr; diff[i + 2] = v ? (byte)60 : gr; diff[i + 3] = 255;
        }
        Png.Write(diffPng, W, H, diff);
        return (visible, total);
    }
}
