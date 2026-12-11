// Drop the Beat's moving pictures (Games/Club/Beat/BeatScreen.Sprites.cs): a quad of a premultiplied picture (the lights'
// atlas or a squishy's photo sheet, both drawn by VectorRenderer), times its vertex colour: rgb the quad's tint times its
// opacity (more than 1 allowed: brighter than drawn), alpha its opacity, or 0 to add it onto what's under it (the
// sketch's mix-blend-mode screen over a dark club). As VectorShow: premultiplied over, the Transparent queue (the pieces'
// sorting orders decide what's over what).
Shader "Hidden/SquishSquad/BeatSprite"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} }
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
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            v2f vert (appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.color = v.color;
                return o;
            }
            half4 frag (v2f i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                return half4(c.rgb * i.color.rgb, c.a * i.color.a);
            }
            ENDCG
        }
    }
}
