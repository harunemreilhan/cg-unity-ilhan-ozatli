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

                Varyings vert(Attributes IN)
                {
                    Varyings OUT;
                    // MVP zinciri: Object Space -> World Space -> Clip Space
                    VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                    OUT.positionHCS = pos.positionCS;
                    OUT.positionWS  = pos.positionWS;
                    OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                    return OUT;
                }

                half4 frag(Varyings IN) : SV_Target
                {
                    float3 N = normalize(IN.normalWS);
                    float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                    Light mainLight = GetMainLight();
                    float3 L = normalize(mainLight.direction);

                    // 1. Ambient
                    half3 ambient = _BaseColor.rgb * _AmbientStrength;

                    // 2. Lambert Diffuse
                    half NdotL = saturate(dot(N, L));
                    half3 diffuse = _BaseColor.rgb * mainLight.color * NdotL;

                    // 3. Blinn-Phong Specular (Halfway vector H)
                    float3 H = normalize(L + V);
                    half spec = pow(saturate(dot(N, H)), _Shininess) * step(0.001, NdotL);
                    half3 specular = _SpecColor.rgb * mainLight.color * spec * _SpecStrength;

                    // 4. Fresnel Clearcoat Rim
                    half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);
                    half3 rim = _FresnelColor.rgb * fresnel * _FresnelStrength;

                    return half4(ambient + diffuse + specular + rim, 1.0);
                }
                ENDHLSL
            }

            // Gölge düşürmesi için URP ShadowCaster pass
            UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        }
    }