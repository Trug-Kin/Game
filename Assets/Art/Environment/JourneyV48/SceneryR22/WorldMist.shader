// Newly authored 2026-12-03 for CON ROI; no external shader body used.
// Interface retained for the existing spatial-atmosphere RendererFeature.
Shader "ConRoi/R22/WorldMist"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" }
  Pass
  {
   Name "SpatialAtmosphere"
   ZTest Always ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment ShadeSpatialAtmosphere
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
   float4 _MistCorridors[24];
   int _MistCorridorCount;
   int _MistDebug;
   float4 _MistProfile;
   float4 _MistColor;
   float4x4 _MistInverseVP;
   float3 _MistCamera;
   TEXTURE2D_X_FLOAT(_MistDepthTexture);
   half4 ShadeSpatialAtmosphere(Varyings input) : SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float2 uv=input.texcoord;
    half4 sceneColor=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
    float deviceDepth=SAMPLE_TEXTURE2D_X(_MistDepthTexture,sampler_PointClamp,uv).r;
    #if !UNITY_REVERSED_Z
    deviceDepth=lerp(UNITY_NEAR_CLIP_VALUE,1.0,deviceDepth);
    #endif
    float3 worldPosition=ComputeWorldSpacePosition(uv,deviceDepth,_MistInverseVP);
    float distanceFromCamera=min(length(worldPosition-_MistCamera),10000.0);
    if(_MistDebug!=0) return half4(saturate(distanceFromCamera/1000.0).xxx,sceneColor.a);
    float corridorDistance=10000.0;
    [loop] for(int corridor=0;corridor<min(_MistCorridorCount,24);corridor++)
    {
     float2 start=_MistCorridors[corridor].xy;
     float2 segment=_MistCorridors[corridor].zw-start;
     float along=saturate(dot(worldPosition.xz-start,segment)/max(dot(segment,segment),0.0001));
     corridorDistance=min(corridorDistance,distance(worldPosition.xz,start+segment*along));
    }
    float edge=smoothstep(_MistProfile.x,_MistProfile.x+max(_MistProfile.y,0.001),corridorDistance);
    float density=max(lerp(_MistProfile.z,_MistProfile.w,edge),0.0);
    float opticalDepth=distanceFromCamera*density;
    float opacity=1.0-exp(-opticalDepth*opticalDepth);
    return half4(lerp(sceneColor.rgb,_MistColor.rgb,saturate(opacity)),sceneColor.a);
   }
   ENDHLSL
  }
 }
}
