// Stencil-then-cover, step 1: a shape's polygons as triangle fans into the stencil, no colour.
//   pass 0 NonZero: front faces increment, back faces decrement (the winding number)
//   pass 1 EvenOdd: every triangle inverts (the parity)
//   pass 2 Union:   every triangle sets 1 (stroke pieces, clip unions)
// Vertices are in output pixels (y down); _PxToClip maps them (set by VectorRenderer).
//
// The stencil byte is two fields (2026-11-27): the low 5 bits count the winding (passes 0-2; the cover pass reads and
// clears only them), the high 3 bits are the clip level a clip-path drawn in place has set (VectorRenderer.ClipInPlace:
// no layer target of its own, which on a phone's tiled GPU cost a whole-target round trip each). Passes 0-2 count only
// where the level is this material's (_ClipRef = level << 5), so a shape inside a clip is covered only inside it.
//   pass 3 Clip set: a quad over a clip shape's box: where its fans left a winding, the level goes up by one
//                    (_ClipNext = (level + 1) << 5) and the winding is cleared
//   pass 4 Clip pop: a quad over the clip's box: where the level is this material's, it goes back down by one (the
//                    winding bits are 0 there, so DecrSat lands on the level below with them still 0)
// VectorRenderer makes one material per level (render state can't come from a property block).
Shader "Hidden/SquishSquad/VectorStencil"
{
    Properties { _ClipRef ("Clip level << 5", Float) = 0 _UnionRef ("Clip level << 5 | 1", Float) = 1 _ClipNext ("Next level << 5", Float) = 32 }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Off ZWrite Off ZTest Always ColorMask 0
        CGINCLUDE
        #include "UnityCG.cginc"
        float4x4 _PxToClip;
        float4 vert (float3 px : POSITION) : SV_POSITION { return mul(_PxToClip, float4(px.xy, 0, 1)); }
        fixed4 frag () : SV_Target { return 0; }
        ENDCG
        // (CompFront / CompBack spelled out: with PassFront / PassBack a plain `Comp Equal` isn't applied to the faces,
        //  and nothing was counted: every non-zero fill vanished, the strokes alone left)
        Pass { Stencil { Ref [_ClipRef] ReadMask 224 WriteMask 31 CompFront Equal PassFront IncrWrap CompBack Equal PassBack DecrWrap } CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
        Pass { Stencil { Ref [_ClipRef] ReadMask 224 WriteMask 31 Comp Equal Pass Invert } CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
        Pass { Stencil { Ref [_UnionRef] ReadMask 224 WriteMask 31 Comp Equal Pass Replace } CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
        Pass { Stencil { Ref [_ClipNext] ReadMask 31 WriteMask 255 Comp NotEqual Pass Replace } CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
        Pass { Stencil { Ref [_ClipRef] ReadMask 224 WriteMask 224 Comp Equal Pass DecrSat } CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
    }
}
