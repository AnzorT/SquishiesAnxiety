// Shows a picture on a quad in the scene: a rendered piece (premultiplied colour in a RenderTexture, _Straight 0) or a
// picture with straight alpha (_Straight 1), at _Opacity; its colour times _Tint and saturated by _Sat (both 1: as is;
// the game intro's night light on Mittens, CSS brightness / saturate); grey above _GreyV (the texture's v, 0 at the
// bottom; 2: none): the result card's characters filling with colour from their feet up (tools/rig/result.html: CSS
// grayscale(1) brightness(1.12) above the colour's edge). _ClipR >= 0: cut to the rounded rectangle _Clip (world px:
// x0, y0, x1, y1) with corners _ClipR px round, its edge smoothed over a pixel (a yard game's moving pictures, cut to
// the game's frame: Games/Yard/View/YardSprites.cs; their SVG can't hold the frame's clip, as they move under it).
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
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Opacity, _Straight, _Sat, _GreyV, _ClipR;
            float4 _Clip;
            fixed4 _Tint;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 wp : TEXCOORD1; };
            v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.wp = mul(unity_ObjectToWorld, v.vertex).xy; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                if (_Straight > 0.5) c.rgb *= c.a;
                float l = dot(c.rgb, float3(0.2126, 0.7152, 0.0722));
                c.rgb = lerp(float3(l, l, l), c.rgb, _Sat) * _Tint.rgb;
                if (i.uv.y > _GreyV) c.rgb = min(float3(l, l, l) * 1.12, c.aaa);
                if (_ClipR >= 0)
                {
                    float2 m = (_Clip.xy + _Clip.zw) * 0.5, h = abs(_Clip.zw - _Clip.xy) * 0.5;
                    float2 q = abs(i.wp - m) - h + _ClipR;
                    float d = length(max(q, 0)) + min(max(q.x, q.y), 0) - _ClipR;
                    c *= saturate(0.5 - d);
                }
                return c * _Opacity;
            }
            ENDCG
        }
    }
}
