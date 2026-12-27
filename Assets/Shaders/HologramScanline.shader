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
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            Name "HologramPass"
            Tags { "LightMode" = "UniversalForward" }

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

                // 1. Fresnel rim glow (stronger at grazing angles)
                half fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);

                // 2. Animated horizontal world-space scanlines
                half scanWave = sin(IN.positionWS.y * _ScanlineFreq - _Time.y * _ScanlineSpeed);
                half scanline = smoothstep(-0.2, 0.8, scanWave);

                // 3. Subtle hologram pulse
                half pulse = 0.88 + 0.12 * sin(_Time.y * 6.0);

                half3 color = _HoloColor.rgb * (_GlowIntensity * (0.45 + fresnel * 1.4)) * pulse;
                half alpha = saturate(_BaseAlpha + fresnel * 0.72) * (0.55 + 0.45 * scanline);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
