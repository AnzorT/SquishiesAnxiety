// The Dance Room's renovated floor (House/HouseFlat.cs Render) drawn by the GPU: each pixel of the picture traced back
// onto the CSS 3D plane and its tile layers read there, as HouseFlat.Render does on the CPU (2 x 2 samples a pixel, the
// mip level a sample row's, bilinear with wrapping on the premultiplied pyramid, the layers over the floor's colour, the
// top one last; straight colour, alpha = the share of samples on the plane). The CPU version took seconds on the A15
// and ~35 MB of garbage a picture (House/View/HouseRoomView.cs FlatPicture). Each layer's tile comes as an RGBAFloat
// texture holding HouseFlat's own pyramid as its mip levels (read with Load: exact, no filtering).
Shader "Hidden/SquishSquad/HouseFlat"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always Blend Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            Texture2D<float4> _T0, _T1, _T2, _T3;
            float4 _Plane;      // the plane's box: L, T, W, H
            float4 _Orig;       // Ox, Oy (its transform-origin), Px, Py (the perspective's origin)
            float4 _Cam;        // rotateX (rad), perspective D, K (picture px a container px), layer count
            float4 _Box;        // the picture's box: X0, Y0 (container px), its size W, H (px)
            float4 _Bg;         // the floor's colour
            float4 _LBox[4];    // a layer's X, Y, W, H on the plane
            float4 _LInfo[4];   // its tile's w, h, mip levels, repeat (1) or not (0)
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; return o; }

            float4 LoadL (int li, int3 c)
            {
                if (li == 0) return _T0.Load(c);
                if (li == 1) return _T1.Load(c);
                if (li == 2) return _T2.Load(c);
                return _T3.Load(c);
            }
            // HouseFlat.Sample: bilinear on mip level `lev` (mw x mh), wrapping or clamped (fx, fy: 0..1 of the tile)
            float4 SampleL (int li, int lev, float fx, float fy, bool rep, int mw, int mh)
            {
                float x = fx * mw - 0.5, y = fy * mh - 0.5; int ix = (int)floor(x), iy = (int)floor(y); float tx = x - ix, ty = y - iy;
                float4 o = 0;
                [unroll] for (int j = 0; j < 2; j++)
                [unroll] for (int i = 0; i < 2; i++)
                {
                    int xx = ix + i, yy = iy + j;
                    if (rep) { xx = ((xx % mw) + mw) % mw; yy = ((yy % mh) + mh) % mh; }
                    else { xx = clamp(xx, 0, mw - 1); yy = clamp(yy, 0, mh - 1); }
                    float wgt = (i == 0 ? 1 - tx : tx) * (j == 0 ? 1 - ty : ty);
                    o += LoadL(li, int3(xx, yy, lev)) * wgt;
                }
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                // (the picture's row 0 is its top: the texture's last row, as the CPU version's Color32 rows)
                int px = (int)floor(i.uv.x * _Box.z), py = (int)_Box.w - 1 - (int)floor(i.uv.y * _Box.w);
                float a0 = _Cam.x, ca = cos(a0), sa = sin(a0), D = _Cam.y, K = _Cam.z; int N = (int)_Cam.w;
                float A = _Plane.y + _Orig.y - _Orig.w, X0 = _Plane.x + _Orig.x - _Orig.z;
                float3 acc = 0; float cov = 0;
                [unroll] for (int sy = 0; sy < 2; sy++)
                {
                    float y = _Box.y + (py + (sy + 0.5) / 2.0) / K, dy = y - _Orig.w, den = D * ca + dy * sa;
                    if (abs(den) < 1e-9) continue;
                    float Y = D * (dy - A) / den, k = D / (D - Y * sa), v = Y + _Orig.y;
                    if (k <= 0 || v < 0 || v > _Plane.w) continue;
                    float dy2 = dy + 1 / K, Y2 = D * (dy2 - A) / (D * ca + dy2 * sa), dv = abs(Y2 - Y), du = 1 / (k * K);
                    int lev[4];
                    [unroll] for (int l = 0; l < 4; l++)
                    {
                        float texels = sqrt(du * _LInfo[l].x / _LBox[l].z * dv * _LInfo[l].y / _LBox[l].w) / 2;
                        lev[l] = (int)clamp(round(log2(max(1.0, texels))), 0, _LInfo[l].z - 1);
                    }
                    [unroll] for (int sx = 0; sx < 2; sx++)
                    {
                        float x = _Box.x + (px + (sx + 0.5) / 2.0) / K, u = (x - _Orig.z) / k - X0 + _Orig.x;
                        if (u < 0 || u > _Plane.z) continue;
                        float3 c = _Bg.rgb;
                        [unroll] for (int li = 3; li >= 0; li--)
                        {
                            if (li >= N || _LInfo[li].x < 1) continue;
                            float lu = (u - _LBox[li].x) / _LBox[li].z, lv = (v - _LBox[li].y) / _LBox[li].w;
                            bool rep = _LInfo[li].w > 0.5;
                            if (!rep && (lu < 0 || lu > 1 || lv < 0 || lv > 1)) continue;
                            int L = lev[li], mw = max(1, (int)_LInfo[li].x >> L), mh = max(1, (int)_LInfo[li].y >> L);
                            float4 o = SampleL(li, L, lu - floor(lu), lv - floor(lv), rep, mw, mh);
                            c = o.rgb + c * (1 - o.a);
                        }
                        acc += c; cov += 1;
                    }
                }
                return float4(cov > 0 ? acc / cov : float3(0, 0, 0), cov / 4);
            }
            ENDCG
        }
    }
}
