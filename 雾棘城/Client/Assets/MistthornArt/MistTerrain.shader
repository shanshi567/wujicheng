Shader "Mistthorn/Weathered Terrain"
{
    Properties
    {
        _MainTex ("Dominant ground", 2D) = "white" {}
        _PatchTex ("Exposed patches", 2D) = "white" {}
        _Normal ("Normal map", 2D) = "bump" {}
        _PatchNormal ("Patch normal", 2D) = "bump" {}
        _Color ("Ground tint", Color) = (1,1,1,1)
        _MainScale ("Dominant repeats per metre", Float) = 0.43
        _PatchScale ("Patch repeats per metre", Float) = 0.32
        _Blend ("Ground blend", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 280

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0
        sampler2D _MainTex, _PatchTex, _Normal, _PatchNormal;
        half4 _Color;
        float _MainScale, _PatchScale, _Blend;

        struct Input { float3 worldPos; };

        float hashGrid(float2 p)
        {
            return frac(sin(dot(p, float2(127.1,311.7))) * 43758.5453);
        }

        float softNoise(float2 p)
        {
            float2 cell=floor(p);
            float2 f=frac(p);
            float2 t=f*f*(3.0-2.0*f);
            return lerp(lerp(hashGrid(cell),hashGrid(cell+float2(1,0)),t.x),
                        lerp(hashGrid(cell+float2(0,1)),hashGrid(cell+float2(1,1)),t.x),t.y);
        }

        void surf(Input i,inout SurfaceOutputStandard o)
        {
            float2 world=i.worldPos.xz;
            float coarse=softNoise(world*.16);
            float detail=softNoise(world*.49+float2(11,5));
            float grit=softNoise(world*2.8);
            float exposed=smoothstep(.32,.78,coarse*.64+detail*.28+grit*.08+(2*_Blend-1)*.34);
            float2 mainUV=world*_MainScale;
            float2 patchUV=float2(world.x*.81+world.y*.58,world.y*.81-world.x*.58)*_PatchScale;
            half3 a=tex2D(_MainTex,mainUV).rgb;
            half3 b=tex2D(_PatchTex,patchUV).rgb;
            o.Albedo=lerp(a,b,exposed)*_Color.rgb*lerp(.84,1.12,detail);
            o.Normal=normalize(lerp(UnpackNormal(tex2D(_Normal,mainUV)),UnpackNormal(tex2D(_PatchNormal,patchUV)),exposed));
            o.Metallic=0;
            o.Smoothness=lerp(.19,.34,exposed);
            o.Alpha=1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
