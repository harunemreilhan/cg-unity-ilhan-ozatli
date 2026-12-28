// Transparent hologram: glowing edges (Fresnel) + moving horizontal lines (sine wave)
Shader "CarShowroom/HologramScanline"
{
    Properties
    {
        _HoloColor ("Hologram Color", Color) = (0.10, 0.85, 1.0, 1.0)
        _FresnelPower ("Fresnel Power", Range(0.5, 8.0)) = 2.5
        _ScanlineFreq ("Scanline Frequency", Range(5.0, 120.0)) = 38.0
        _ScanlineSpeed ("Scanline Speed", Range(-15.0, 15.0)) = 4.5
        _BaseAlpha ("Base Alpha", Range(0.0, 1.0)) = 0.22
        _GlowIntensity ("Glow Intensity", Range(0.5, 4.0)) = 1.8
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha // new color * alpha + background * (1 - alpha)
        ZWrite Off                      // transparent objects do not write to the depth buffer
        Cull Back

        Pass
        {
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
                half4 _HoloColor;
                half _FresnelPower;
                half _ScanlineFreq;
                half _ScanlineSpeed;
                half _BaseAlpha;
                half _GlowIntensity;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS  = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));

                // 1. Fresnel: 0 when we look straight at the surface, 1 at the edges
                half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);

                // 2. Scanlines: a sine wave over the world height that moves with time
                float wave = sin(IN.positionWS.y * _ScanlineFreq - _Time.y * _ScanlineSpeed);
                half scanline = smoothstep(-0.2, 0.8, wave);

                // 3. Edges are brighter and less transparent; the gaps between lines are fainter
                half3 color = _HoloColor.rgb * _GlowIntensity * (0.45 + fresnel * 1.4);
                half alpha = saturate(_BaseAlpha + fresnel * 0.72) * (0.55 + 0.45 * scanline);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
