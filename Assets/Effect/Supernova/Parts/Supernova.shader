Shader "Supernova/SolarFire" {
 Properties {
 [HDR] _Hot("Core",Color)=(4,2,.45,1)
 [HDR] _Fire("Flame",Color)=(2,.14,.01,1)
 _Map("Grayscale",2D)="white"{}
 _Kind("Layer",Float)=0
 _State("Time Heat Fade Burst",Vector)=(0,0,1,0)
 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
 Blend One OneMinusSrcAlpha
 Cull Back ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_Map); SAMPLER(sampler_Map);
 CBUFFER_START(UnityPerMaterial)
 float4 _Hot,_Fire,_State;
 float _Kind;
 CBUFFER_END
 struct A {float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct V {float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float3 view:TEXCOORD2; half4 color:COLOR;};
 V vert(A i){
 UNITY_SETUP_INSTANCE_ID(i);
 V o;
 float3 w=TransformObjectToWorld(i.p.xyz);
 if(_Kind==1){
 float s=length(mul((float3x3)unity_ObjectToWorld,float3(1,0,0)));
 w=TransformObjectToWorld(float3(0,0,0))+mul((float3x3)UNITY_MATRIX_I_V,float3(i.p.xy*s,0));
 }
 o.p=TransformWorldToHClip(w);
 o.view=GetWorldSpaceViewDir(w);
 o.n=i.n;
 o.uv=i.uv; o.color=i.color;
 return o;
 }
 half4 frag(V i):SV_Target{
 float2 p=i.uv*2-1;
 float r=length(p),t=_State.x,h=_State.y,f=_State.z,b=_State.w;
 half3 hot=_Hot.rgb, fire=_Fire.rgb;
 if(_Kind>2.5){
 half a=SAMPLE_TEXTURE2D(_Map,sampler_Map,i.uv).r*i.color.a;
 return half4(hot*i.color.rgb*a,0);
 }
 if(_Kind>1.5){
 float n=SAMPLE_TEXTURE2D(_Map,sampler_Map,p*1.8+t*.23).r;
 float d=r+n*.035;
 float edge=1-smoothstep(.009,.027,abs(d-.92));
 float trail=smoothstep(.52,.92,d)*(1-smoothstep(.91,.945,d));
 float inner=1-smoothstep(.003,.014,abs(d-.73-.07*n));
 return half4((hot*edge+fire*(trail+inner*.6))*f,0);
 }
 if(_Kind>.5){
 float2 q=abs(p);
 float rays=pow(saturate(1-min(q.x,q.y)*32),5)*pow(saturate(1-r),2);
 float glow=pow(saturate(1-r),3);
 return half4((fire*glow*2+hot*(glow*h+2*rays*(.15+h)))*f,0);
 }
 float3 N=normalize(i.n);
 float facing=saturate(dot(TransformObjectToWorldNormal(N),normalize(i.view)));
 float2 uv=N.xy+N.z*float2(.38,.61);
 float noise=SAMPLE_TEXTURE2D(_Map,sampler_Map,uv*.8-float2(t*.12,t*.42)).r;
 noise+=.32*SAMPLE_TEXTURE2D(_Map,sampler_Map,uv*2+t*.31).r;
 float v=facing*.68+noise*.75-.36-b*(1-f)*.82;
 half3 c=lerp(half3(.72,.009,.003),fire,smoothstep(.15,.18,v));
 c=lerp(c,half3(2.3,.57,.025),smoothstep(.44,.47,v));
 c=lerp(c,hot,smoothstep(.66,.69,v));
 c=lerp(c,half3(4,3.6,1.8),h);
 c+=hot*(1-smoothstep(.09,.15,facing))*.55;
 float a=f*lerp(1,smoothstep(-.12,.04,v),b);
 return half4(c*a,a);
 }
 ENDHLSL
 }
 }
}
