// CON ROI: new functional shader implementation, authored with Codex for the project, 2026-12-03.
// URP resources are referenced from the installed Unity package under its own license.
Shader "ConRoi/WorldText" {
 Properties { _MainTex("Font atlas",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass { Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
 HLSLPROGRAM
 #pragma vertex FontVertex
 #pragma fragment FontFragment
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _Color;
 CBUFFER_END
 struct FontInput { float4 positionData:POSITION;float2 atlas:TEXCOORD0;float4 tint:COLOR; };
 struct FontPixel { float4 clip:SV_POSITION;float2 atlas:TEXCOORD0;float4 tint:COLOR; };
 FontPixel FontVertex(FontInput input) { FontPixel output;output.clip=TransformObjectToHClip(input.positionData.xyz);output.atlas=input.atlas;output.tint=input.tint*_Color;return output; }
 half4 FontFragment(FontPixel pixel):SV_Target { half coverage=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,pixel.atlas).a;return half4(pixel.tint.rgb,pixel.tint.a*coverage); }
 ENDHLSL
 }}}
