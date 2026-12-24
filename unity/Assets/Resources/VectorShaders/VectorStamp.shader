// The quads of Games/Yard/View/YardStamps.cs: a picture's part (premultiplied colour), each at its own opacity (the
// texture coordinate's z), cut to the game's frame (the rounded rectangle _Clip, world px: x0, y0, x1, y1, corners _ClipR
// px round; _ClipR < 0: not cut), as VectorShow's SHOW_CLIP.
Shader "Hidden/SquishSquad/VectorStamp"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} _ClipR ("Clip radius", Float) = -1 _Clip ("Clip rect", Vector) = (0,0,0,0) }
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
            float _ClipR; float4 _Clip;
            struct a2v { float4 vertex : POSITION; float3 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; float2 wp : TEXCOORD1; };
            v2f vert (a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.wp = mul(unity_ObjectToWorld, v.vertex).xy; return o; }
            half4 frag (v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv.xy) * (half)i.uv.z;
                if (_ClipR >= 0)
                {
                    float2 m = (_Clip.xy + _Clip.zw) * 0.5, h = abs(_Clip.zw - _Clip.xy) * 0.5;
                    float2 q = abs(i.wp - m) - h + _ClipR;
                    float d = length(max(q, 0)) + min(max(q.x, q.y), 0) - _ClipR;
                    c *= saturate(0.5 - d);
                }
                return c;
            }
            ENDCG
        }
    }
}
