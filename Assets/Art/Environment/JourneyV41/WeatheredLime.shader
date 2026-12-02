// CON ROI: new functional shader implementation, authored with Codex for the project, 2026-12-03.
// URP resources are referenced from the installed Unity package under its own license.
Shader "ConRoi/V41/WeatheredLime" {
 Properties { _BaseColor("Limewash",Color)=(.6,.5,.4,1) }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass { Tags {"LightMode"="UniversalForward"}
 HLSLPROGRAM

 #pragma vertex SurfaceVertex
 #pragma fragment SurfaceFragment
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct SurfaceInput { float4 positionData:POSITION; float3 direction:NORMAL; };
 struct SurfacePixel { float4 clip:SV_POSITION; float3 positionData:TEXCOORD0; float3 normal:TEXCOORD1; float haze:TEXCOORD2; };
 SurfacePixel SurfaceVertex(SurfaceInput input) {
  SurfacePixel output; VertexPositionInputs position=GetVertexPositionInputs(input.positionData.xyz);
  output.clip=position.positionCS; output.positionData=position.positionWS;
  output.normal=TransformObjectToWorldNormal(input.direction); output.haze=ComputeFogFactor(position.positionCS.z); return output;
 }
 float CellRandom(float2 cell,float2 axes,float multiplier) { return frac(sin(dot(cell,axes))*multiplier); }
 float SmoothRange(float value,float low,float high) { float t=saturate((value-low)/(high-low)); return t*t*(3.0-2.0*t); }
 float RegionWeight(float2 p,float4 bounds,float2 transition) {
  return SmoothRange(p.x,bounds.x,bounds.x+transition.x)*(1-SmoothRange(p.x,bounds.y-transition.x,bounds.y))*SmoothRange(p.y,bounds.z,bounds.z+transition.y)*(1-SmoothRange(p.y,bounds.w-transition.y,bounds.w));
 }

 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile_fog
 CBUFFER_START(UnityPerMaterial)
 half4 _BaseColor;
 CBUFFER_END
 float WallRandom(float3 cell) { return frac(sin(dot(cell,float3(127.1,311.7,74.7)))*43758.5453); }
 float WallVariation(float3 position) {
  float3 lower=floor(position); float3 fraction=frac(position); float3 blend=fraction*fraction*(3-2*fraction);
  float value=0;
  [unroll] for(int z=0;z<2;z++) [unroll] for(int y=0;y<2;y++) [unroll] for(int x=0;x<2;x++) {
   float3 corner=float3(x,y,z);float3 weights=lerp(1-blend,blend,corner);
   value+=weights.x*weights.y*weights.z*WallRandom(lower+corner);
  }
  return value;
 }
 half4 SurfaceFragment(SurfacePixel pixel):SV_Target {
  float3 facing=normalize(pixel.normal);
  float brightness=.82+.18*WallVariation(pixel.positionData*1.8)+.07*WallVariation(pixel.positionData*19)-.22*SmoothRange(WallVariation(pixel.positionData*.35),.62,.85);
  Light key=GetMainLight(TransformWorldToShadowCoord(pixel.positionData));
  float3 incident=SampleSH(facing)+key.color*saturate(dot(facing,key.direction))*key.shadowAttenuation;
  #if defined(_ADDITIONAL_LIGHTS)
  uint count=GetAdditionalLightsCount();
  for(uint lightIndex=0;lightIndex<count;lightIndex++) { Light fill=GetAdditionalLight(lightIndex,pixel.positionData);incident+=fill.color*(fill.distanceAttenuation*fill.shadowAttenuation*saturate(dot(facing,fill.direction))); }
  #endif
  return half4(MixFog(_BaseColor.rgb*brightness*incident,pixel.haze),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }}
