// CON ROI: new functional shader implementation, authored with Codex for the project, 2026-12-03.
// URP resources are referenced from the installed Unity package under its own license.
Shader "ConRoi/R56/ParkTerrainDetail" {
Properties { _BaseColor("Color",Color)=(.32,.32,.30,1) _Tiling("Paving metres (zero for terrain)",Float)=.4 _Urban("Urban ground",Float)=0 _BaseMap("Base",2D)="white"{} _Cutoff("Cutoff",Float)=0 }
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

 float4 _BaseColor; float _Tiling; float _Urban;
 half4 SurfaceFragment(SurfacePixel pixel):SV_Target {
  float2 coordinates=pixel.positionData.xz/max(_Tiling,0.4);
  float mottling=0.94+0.12*CellRandom(floor(pixel.positionData.xz*45),float2(12.9898,78.233),43758.5453)+0.06*sin(pixel.positionData.x*.43)*sin(pixel.positionData.z*.37);
  float3 pigment=_BaseColor.rgb;
  if(_Urban>0.5) {
   float plaza=(1-SmoothRange(abs(pixel.positionData.x-791),23,25))*SmoothRange(pixel.positionData.z,153,159)*(1-SmoothRange(pixel.positionData.z,270,280));
   pigment=lerp(float3(.15,.18,.13),float3(.32,.31,.27),plaza);
  }
  float3 albedo=pigment*mottling;
  if(_Tiling>0) {
   float2 distanceToJoint=min(frac(coordinates),1-frac(coordinates));
   float2 joint=smoothstep(float2(0,0),max(fwidth(coordinates),.001)+.009,distanceToJoint);
   float tile=lerp(.74,1,min(joint.x,joint.y))*(.95+.08*CellRandom(floor(coordinates),float2(23.2,41.3),1471));
   float naturalGround=max(RegionWeight(pixel.positionData.xz,float4(715,755,282,345),float2(3,3)),RegionWeight(pixel.positionData.xz,float4(750,860,310,445),float2(5,5)));
   albedo*=lerp(tile,1,naturalGround);
  }
  float3 normal=normalize(pixel.normal); Light key=GetMainLight(TransformWorldToShadowCoord(pixel.positionData));
  float3 response=SampleSH(normal)+key.color*(.2+.8*saturate(dot(normal,key.direction)))*lerp(.65,1,key.shadowAttenuation);
  return half4(albedo*response,1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }}
