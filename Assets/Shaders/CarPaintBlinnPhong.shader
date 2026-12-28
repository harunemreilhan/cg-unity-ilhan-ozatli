// Car paint with our own lighting model:
// color = ambient + Lambert diffuse + Blinn-Phong specular + Fresnel rim
Shader "CarShowroom/CarPaintBlinnPhong"
{
    Properties
    {
        _BaseColor ("Paint Color", Color) = (0.75, 0.08, 0.10, 1.0)
        _AmbientStrength ("Ambient Strength", Range(0, 1)) = 0.22
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(2, 256)) = 96
        _SpecStrength ("Specular Strength", Range(0, 3)) = 1.2
        _FresnelColor ("Fresnel Rim Color", Color) = (0.95, 0.98, 1, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 3.5
        _FresnelStrength ("Fresnel Strength", Range(0, 2)) = 0.65
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            // OS = object space, WS = world space, HCS = homogeneous clip space
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _AmbientStrength;
                half4 _SpecColor;
                half _Shininess;
                half _SpecStrength;
                half4 _FresnelColor;
                half _FresnelPower;
                half _FresnelStrength;
            CBUFFER_END

            // Runs once per vertex: the Model -> View -> Projection chain
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS  = TransformObjectToWorld(IN.positionOS.xyz);  // Model
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);      // View + Projection
                OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            // Runs once per pixel: the lighting
            half4 frag(Varyings IN) : SV_Target
            {
                Light light = GetMainLight();                              // the directional light
                float3 N = normalize(IN.normalWS);                         // surface normal
                float3 L = light.direction;                                // to the light
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS)); // to the camera
                float3 H = normalize(L + V);                               // halfway between L and V

                // 1. Ambient: a constant minimum of light
                half3 ambient = _BaseColor.rgb * _AmbientStrength;

                // 2. Lambert diffuse: brighter when the surface faces the light
                half NdotL = saturate(dot(N, L));
                half3 diffuse = _BaseColor.rgb * light.color * NdotL;

                // 3. Blinn-Phong specular: a highlight where N is close to H
                half highlight = pow(saturate(dot(N, H)), _Shininess);
                highlight *= step(0.001, NdotL);                           // none on the dark side
                half3 specular = _SpecColor.rgb * light.color * highlight * _SpecStrength;

                // 4. Fresnel rim: brighter at the edges, where N is perpendicular to V
                half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);
                half3 rim = _FresnelColor.rgb * fresnel * _FresnelStrength;

                return half4(ambient + diffuse + specular + rim, 1.0);
            }
            ENDHLSL
        }

        // Reuse the URP shadow pass so the car casts a shadow
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
