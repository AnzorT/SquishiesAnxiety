// Stencil-then-cover, step 2: a quad over the shape's box draws its paint where the stencil isn't 0, and clears it.
// Paint (VectorRenderer sets it per draw): 0 solid _Color; 3 a picture (_Img); 1 linear / 2 radial gradient, sampled from row _RampV of
// _Ramp (256 stops' worth of straight sRGB colour per gradient). _G0/_G1: output px -> gradient space (2x3 rows:
// the shape's user space, objectBoundingBox units and the inverse gradientTransform folded in). Output premultiplied.
Shader "Hidden/SquishSquad/VectorCover"
{
    // (_Ramp isn't a property: it comes as a global from VectorRenderer's command buffer, and a property declared here
    //  would be the material's own default instead: every gradient white. _Img comes in each draw's property block.)
    // (_DstBlend: OneMinusSrcAlpha (10), premultiplied "over"; VectorRenderer's additive copy sets One (1): plus-lighter)
    Properties { _Img ("Image", 2D) = "white" {} _DstBlend ("Dst blend", Float) = 10 }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend One [_DstBlend]
        CGINCLUDE
            #include "UnityCG.cginc"
            float4x4 _PxToClip;
            sampler2D _Ramp, _Img;
            float _Kind, _Spread, _RampV, _Opacity;
            float4 _Color, _G0, _G1, _Lin, _Rad, _Foc;
            struct v2f { float4 pos : SV_POSITION; float2 px : TEXCOORD0; };
            v2f vert (float3 px : POSITION) { v2f o; o.pos = mul(_PxToClip, float4(px.xy, 0, 1)); o.px = px.xy; return o; }
            float spread (float t)
            {
                if (_Spread > 1.5) return t - floor(t);                       // repeat
                if (_Spread > 0.5) { t = abs(t) % 2; return t > 1 ? 2 - t : t; } // reflect
                return saturate(t);                                           // pad
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float4 c = _Color;
                // a premultiplied picture (a texture VectorRenderer drew: House/PatternTex.cs PrepareUses), as it is
                if (_Kind > 3.5) return tex2D(_Img, float2(dot(_G0.xy, i.px) + _G0.z, dot(_G1.xy, i.px) + _G1.z)) * _Opacity;
                if (_Kind > 2.5)
                {
                    // a picture (straight alpha), _G0/_G1: px -> its uv
                    c = tex2D(_Img, float2(dot(_G0.xy, i.px) + _G0.z, dot(_G1.xy, i.px) + _G1.z));
                }
                else if (_Kind > 0.5)
                {
                    float2 g = float2(dot(_G0.xy, i.px) + _G0.z, dot(_G1.xy, i.px) + _G1.z);
                    float t;
                    if (_Kind < 1.5)
                    {
                        float2 d = _Lin.zw - _Lin.xy;
                        float l2 = dot(d, d);
                        t = l2 > 0 ? dot(g - _Lin.xy, d) / l2 : 0;
                    }
                    else
                    {
                        // the largest t with g on the circle centred at f + t (c - f), radius t r
                        float2 e = g - _Foc.xy, d = _Rad.xy - _Foc.xy;
                        float r = _Rad.z;
                        if (dot(d, d) < 1e-12) t = length(e) / r;
                        else
                        {
                            float qa = dot(d, d) - r * r, qb = dot(e, d), qc = dot(e, e);
                            if (abs(qa) < 1e-9) t = qb == 0 ? 0 : qc / (2 * qb);
                            else { float disc = qb * qb - qa * qc; t = disc < 0 ? 1 : max((qb + sqrt(max(disc, 0))) / qa, (qb - sqrt(max(disc, 0))) / qa); if (t < 0) t = 1; }
                        }
                    }
                    c = tex2Dlod(_Ramp, float4((spread(t) * 255 + 0.5) / 256, _RampV, 0, 0));
                }
                c.a *= _Opacity;
                c.rgb *= c.a;
                return c;
            }
        ENDCG
        // pass 0: the cover quad over the shape's box, where the winding (the stencil's low 5 bits; the high 3 are the
        // clip level, VectorStencil.shader, and stay) isn't 0; it clears it
        Pass
        {
            Stencil { Ref 0 ReadMask 31 WriteMask 31 Comp NotEqual Pass Zero }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
        // pass 1 (2026-11-28): a convex fill's own fan drawn straight, no stencil (VectorRenderer.Shape, only at clip level
        // 0, where the stencil is all 0): each sample inside it once, as the stencil-then-cover pair gives, in one pass
        // over the shape instead of two (the second over its whole box)
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
        // pass 2 (2026-11-28): a run of solid convex fills in one draw (VectorRenderer.Batch), each fill's colour and
        // opacity on its vertices, flat (as given, not interpolated); the same arithmetic as frag's solid paint
        Pass
        {
            CGPROGRAM
            #pragma vertex vertB
            #pragma fragment fragB
            struct appB { float3 px : POSITION; float4 col : COLOR; float op : TEXCOORD0; };
            struct v2fB { float4 pos : SV_POSITION; nointerpolation float4 col : TEXCOORD1; nointerpolation float op : TEXCOORD2; };
            v2fB vertB (appB v) { v2fB o; o.pos = mul(_PxToClip, float4(v.px.xy, 0, 1)); o.col = v.col; o.op = v.op; return o; }
            fixed4 fragB (v2fB i) : SV_Target
            {
                float4 c = i.col;
                c.a *= i.op;
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
