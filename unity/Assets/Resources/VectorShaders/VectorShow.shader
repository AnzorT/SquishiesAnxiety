// Shows a picture on a quad in the scene: a rendered piece (premultiplied colour in a RenderTexture, _Straight 0) or a
// picture with straight alpha (_Straight 1), at _Opacity; its colour times _Tint and saturated by _Sat (both 1: as is;
// the game intro's night light on Mittens, CSS brightness / saturate); grey above _GreyV (the texture's v, 0 at the
// bottom; 2: none): the result card's characters filling with colour from their feet up (tools/rig/result.html: CSS
// grayscale(1) brightness(1.12) above the colour's edge). _ClipR >= 0: cut to the rounded rectangle _Clip (world px:
// x0, y0, x1, y1) with corners _ClipR px round, its edge smoothed over a pixel (a yard game's moving pictures, cut to
// the game's frame: Games/Yard/View/YardSprites.cs; their SVG can't hold the frame's clip, as they move under it).
// SHOW_SWEEP: a countdown round a pill's border (Ui/Sweep): past _SwEnd.x along it, clockwise from the top's middle, it's
// _SwBack's colour; _SwQuad the quad in the piece's dp, _SwPill the pill's middle line (centre, half its straight, radius).
Shader "Hidden/SquishSquad/VectorShow"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} _Opacity ("Opacity", Float) = 1 _Straight ("Straight alpha", Float) = 0 _Tint ("Tint", Color) = (1,1,1,1) _Sat ("Saturation", Float) = 1 _GreyV ("Grey above v", Float) = 2 _ClipR ("Clip radius", Float) = -1 _Clip ("Clip rect", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always Lighting Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // (2026-11-30) what most pieces don't use is in variants of its own: the tint, saturation and grey (SHOW_FULL), the
            // rounded cut (SHOW_CLIP); and the colours at half precision. A screen of pieces is several screens of fill, each
            // pixel through this: on the A15's Mali, all of it at full precision was a good part of a yard game's GPU time.
            #pragma multi_compile_local _ SHOW_FULL
            #pragma multi_compile_local _ SHOW_CLIP SHOW_SWEEP
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            half _Opacity, _Straight;
#if defined(SHOW_FULL)
            half _Sat; float _GreyV; half4 _Tint;
#endif
#if defined(SHOW_CLIP)
            float _ClipR; float4 _Clip;
#endif
#if defined(SHOW_SWEEP)
            float4 _SwQuad, _SwPill, _SwEnd; half4 _SwBack;
#endif
            struct v2f
            {
                float4 pos : SV_POSITION; float2 uv : TEXCOORD0;
#if defined(SHOW_CLIP) || defined(SHOW_SWEEP)
                float2 wp : TEXCOORD1;
#endif
            };
            v2f vert (appdata_base v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy;
#if defined(SHOW_CLIP)
                o.wp = mul(unity_ObjectToWorld, v.vertex).xy;
#endif
#if defined(SHOW_SWEEP)
                o.wp = _SwQuad.xy + float2(v.texcoord.x, 1 - v.texcoord.y) * _SwQuad.zw - _SwPill.xy;
#endif
                return o;
            }
            half4 frag (v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                if (_Straight > 0.5) c.rgb *= c.a;
#if defined(SHOW_FULL)
                half l = dot(c.rgb, half3(0.2126, 0.7152, 0.0722));
                c.rgb = lerp(half3(l, l, l), c.rgb, _Sat) * _Tint.rgb;
                if (i.uv.y > _GreyV) c.rgb = min(half3(l, l, l) * 1.12, c.aaa);
#endif
#if defined(SHOW_CLIP)
                if (_ClipR >= 0)
                {
                    float2 m = (_Clip.xy + _Clip.zw) * 0.5, h = abs(_Clip.zw - _Clip.xy) * 0.5;
                    float2 q = abs(i.wp - m) - h + _ClipR;
                    float d = length(max(q, 0)) + min(max(q.x, q.y), 0) - _ClipR;
                    c *= saturate(0.5 - d);
                }
#endif
#if defined(SHOW_SWEEP)
                float2 p = i.wp; float a = _SwPill.z, r = _SwPill.w, s, n;
                if (p.x > a) { float2 e = float2(p.x - a, p.y); s = a + r * atan2(e.x, -e.y); n = length(e) - r; }
                else if (p.x < -a) { float2 e = float2(p.x + a, p.y); s = 3 * a + r * (3.14159265 + atan2(-e.x, e.y)); n = length(e) - r; }
                else if (p.y > 0) { s = 2 * a + 3.14159265 * r - p.x; n = p.y - r; }
                else { s = p.x >= 0 ? p.x : 4 * a + 6.2831853 * r + p.x; n = -p.y - r; }
                float past = s - (_SwEnd.x - _SwEnd.y);   // (past the middle of its round end)
                float white = past <= 0 ? 1 : saturate((_SwEnd.y - length(float2(past, n))) * _SwEnd.z + 0.5);
                // (its start's round end, just before the top's middle)
                if (_SwEnd.x > _SwEnd.y) white = max(white, saturate((_SwEnd.y - length(float2(s - 4 * a - 6.2831853 * r, n))) * _SwEnd.z + 0.5));
                c = lerp(half4(_SwBack.rgb * c.a, c.a), c, white);
#endif
                return c * _Opacity;
            }
            ENDCG
        }
    }
}
