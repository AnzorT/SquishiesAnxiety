// feTurbulence on the GPU (Vector/Turbulence.cs: the SVG 1.1 spec's reference code, 15.20), for VectorRenderer.Noise:
// each target pixel's centre back into the filtered element's user space (_Inv0, _Inv1: px -> user), the noise summed
// over the octaves per channel from the seed's own lattice and gradients (_Lat: 514 x 1, _Grad: 514 x 4, x = index,
// y = channel, read exactly with Load), fractalNoise mapped to 0..1, out premultiplied (the CPU version's colour
// rows, row 0 = the target's bottom). The CPU version took ~1 s on the A15 for a yard game's whole-layer grain and
// ~34 MB of garbage; the live creatures' fabric grain paid it on their first frame.
Shader "Hidden/SquishSquad/VectorNoise"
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
            Texture2D<float> _Lat;
            Texture2D<float2> _Grad;
            float4 _Inv0, _Inv1;   // (A, C, E), (B, D, F): user = (A x + C y + E, B x + D y + F)
            float4 _Freq;          // base frequency x, y, octaves, fractal (1) or turbulence (0)
            float4 _Size;          // target w, h
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; return o; }

            int Lat (int i) { return (int)_Lat.Load(int3(i, 0, 0)); }
            float2 Grad (int ch, int i) { return _Grad.Load(int3(i, ch, 0)); }
            float SCurve (float t) { return t * t * (3.0 - 2.0 * t); }
            float Noise2 (int ch, float vx, float vy)
            {
                float t = vx + 4096.0;
                int bx0 = ((int)t) & 255, bx1 = (bx0 + 1) & 255;
                float rx0 = t - (int)t, rx1 = rx0 - 1.0;
                t = vy + 4096.0;
                int by0 = ((int)t) & 255, by1 = (by0 + 1) & 255;
                float ry0 = t - (int)t, ry1 = ry0 - 1.0;
                int i = Lat(bx0), j = Lat(bx1);
                int b00 = Lat(i + by0), b10 = Lat(j + by0), b01 = Lat(i + by1), b11 = Lat(j + by1);
                float sx = SCurve(rx0), sy = SCurve(ry0);
                float2 g = Grad(ch, b00); float u = rx0 * g.x + ry0 * g.y;
                g = Grad(ch, b10); float v = rx1 * g.x + ry0 * g.y;
                float a = lerp(u, v, sx);
                g = Grad(ch, b01); u = rx0 * g.x + ry1 * g.y;
                g = Grad(ch, b11); v = rx1 * g.x + ry1 * g.y;
                float b = lerp(u, v, sx);
                return lerp(a, b, sy);
            }
            float Turb (int ch, float2 p)
            {
                float sum = 0, vx = p.x * _Freq.x, vy = p.y * _Freq.y, ratio = 1;
                int oct = (int)_Freq.z;
                for (int o = 0; o < oct; o++)
                {
                    float n = Noise2(ch, vx, vy);
                    sum += _Freq.w > 0.5 ? n / ratio : abs(n) / ratio;
                    vx *= 2; vy *= 2; ratio *= 2;
                }
                if (_Freq.w > 0.5) sum = (sum + 1) / 2;
                return saturate(sum);
            }
            float4 frag (v2f i) : SV_Target
            {
                // this texel: column x, row from the bottom; the target pixel y counts from the top
                float tx = floor(i.uv.x * _Size.x), ty = floor(i.uv.y * _Size.y);
                float2 px = float2(tx + 0.5, (_Size.y - 1 - ty) + 0.5);
                float2 u = float2(_Inv0.x * px.x + _Inv0.y * px.y + _Inv0.z, _Inv1.x * px.x + _Inv1.y * px.y + _Inv1.z);
                float r = Turb(0, u), g = Turb(1, u), b = Turb(2, u), a = Turb(3, u);
                return float4(r * a, g * a, b * a, a);
            }
            ENDCG
        }
    }
}
