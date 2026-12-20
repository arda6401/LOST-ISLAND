Shader "LostIsland/CoastalWater"
{
    Properties
    {
        _Deep ("Deep water", Color) = (0.015,0.20,0.43,1)
        _Mid ("Ocean", Color) = (0.015,0.49,0.66,1)
        _Shallow ("Shallows", Color) = (0.07,0.78,0.76,1)
        _Foam ("Foam", Color) = (0.70,0.96,0.91,1)
        _Speed ("Wave speed", Range(0,2)) = 0.55
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Mid, _Shallow, _Foam;
            float _Speed;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 ws : TEXCOORD0; float shore : TEXCOORD1; float fog : TEXCOORD2; };
            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }
            float noise2(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f*f*(3.0-2.0*f);
                return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),
                    lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
            }
            float facetNoise(float2 p)
            {
                float2 i=floor(p), f=frac(p);
                float a=hash21(i), b=hash21(i+float2(1,0));
                float c=hash21(i+float2(0,1)), d=hash21(i+1);
                return f.x+f.y<1 ? a+(b-a)*f.x+(c-a)*f.y
                    : d+(c-d)*(1-f.x)+(b-d)*(1-f.y);
            }
            float waves(float2 p, float t)
            {
                float bend = noise2(p*0.065 + float2(t*0.025,0))*3.5;
                return sin(dot(p,float2(0.48,1.08)) + bend - t*1.2)*0.52
                    + sin(dot(p,float2(-0.82,1.71)) + bend*0.7 - t*1.65)*0.27
                    + sin(dot(p,float2(1.55,2.48)) - t*2.1)*0.12;
            }
            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 p = TransformObjectToWorld(v.positionOS.xyz);
                float shore = v.color.r;
                p.y += waves(p.xz, _Time.y*_Speed)*0.095*smoothstep(0.0,0.10,shore);
                o.ws=p; o.shore=shore;
                o.positionCS=TransformWorldToHClip(p);
                o.fog=ComputeFogFactor(o.positionCS.z);
                return o;
            }
            float3 cell(float2 p)
            {
                float2 base = floor(p), f=frac(p);
                float d1=8, d2=8, tone=0.5;
                [unroll] for(int y=-1;y<=1;y++)
                [unroll] for(int x=-1;x<=1;x++)
                {
                    float2 g=float2(x,y);
                    float2 h=float2(hash21(base+g),hash21(base+g+17.3));
                    float d=length(g+0.18+0.64*h-f);
                    if(d<d1){d2=d1;d1=d;tone=hash21(base+g+38.7);} else if(d<d2){d2=d;}
                }
                return float3(d1,d2,tone);
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 p=i.ws.xz;
                float t=_Time.y*_Speed;
                float w=waves(p,t);
                float broad=noise2(p*0.105 + float2(t*0.025,0));
                float distanceToShore=i.shore*24.0;
                float shallow=1.0-smoothstep(1.0,18.0,distanceToShore);
                float3 col=lerp(_Deep.rgb,_Mid.rgb,0.36+broad*0.16+w*0.055);
                col=lerp(col,_Shallow.rgb,shallow*0.62);
                float phase=dot(p,float2(0.65,2.65))-t*1.5
                    +noise2(p*0.19+float2(t*0.035,0))*6.0;
                float crest=sin(phase);
                float breaks=noise2(p*float2(0.38,0.55)+float2(t*0.04,0));
                float whitecap=smoothstep(0.86,0.998,crest)*smoothstep(0.72,0.88,breaks);
                float fine=sin(dot(p,float2(-0.8,4.1))-t*1.9+noise2(p*0.35)*4);
                whitecap=max(whitecap,smoothstep(0.96,1.0,fine)*smoothstep(0.82,0.94,breaks)*0.3);
                col=lerp(col,_Foam.rgb,whitecap*0.56);
                float edge=1.0-smoothstep(0.18,0.52,abs(distanceToShore-(0.55+0.20*sin(t*1.3+p.x*1.5))));
                float surf=1.0-smoothstep(0.04,0.18,abs(distanceToShore-(1.65+0.25*sin(p.x*0.8-t))));
                col=lerp(col,_Foam.rgb,saturate(edge*0.8+surf*0.45));
                float detail=sin(dot(p,float2(3.1,5.2))-t*2.4)*0.035
                    +sin(dot(p,float2(-4.3,3.7))-t*2.9)*0.025;
                float dx=(waves(p+float2(0.06,0),t)-w)/0.06;
                float dz=(waves(p+float2(0,0.06),t)-w)/0.06;
                float3 n=normalize(float3(-dx*0.30+detail,1,-dz*0.30+detail));
                col*=0.96+0.085*saturate(0.5-dz*0.45+dx*0.15);
                float3 view=GetWorldSpaceNormalizeViewDir(i.ws);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.ws));
                float spec=pow(saturate(dot(n,normalize(sun.direction+view))),80);
                col+=sun.color*spec*0.35;
                col*=lerp(0.72,1.0,sun.shadowAttenuation);
                col=lerp(col,lerp(_Shallow.rgb,unity_FogColor.rgb,0.35),pow(1-saturate(dot(n,view)),4)*0.32);
                return half4(MixFog(col,i.fog),1);
            }
            ENDHLSL
        }
    }
}
