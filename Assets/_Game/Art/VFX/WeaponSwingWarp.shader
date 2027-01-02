// Air distortion around a swung weapon. Needs the URP opaque texture,
// which WeaponSwingVfx turns on for the camera while a swing is visible.
Shader "Game/VFX/WeaponSwingWarp"
{
    Properties
    {
        _Distortion ("Distortion", Range(0, 0.1)) = 0.045
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "WeaponSwingWarp"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Distortion;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 uv : TEXCOORD0;
                float4 extra : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 uv : TEXCOORD0;
                float3 flow : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                float3 flowVS = mul((float3x3)UNITY_MATRIX_V, input.extra.xyz);
                output.flow = float3(flowVS.xy, input.extra.w);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float along = input.uv.x;
                float across = input.uv.y;
                float strength = min(input.uv.z, 1.3);
                float seed = input.uv.w * 40.0;
                float dist = input.flow.z;
                float t = _Time.y;

                float mask = sin(saturate(across) * 3.14159);
                mask *= mask;

                // Ripples travel back along the swing and bend across it.
                float w1 = sin(dist * 9.0 - t * 28.0 + across * 7.0 + seed);
                float w2 = sin(dist * 17.0 - t * 41.0 - across * 13.0 + seed * 1.7);
                float w3 = sin(across * 22.0 + dist * 3.0 + t * 12.0);
                float2 flow = input.flow.xy / max(length(input.flow.xy), 0.2);
                float2 perp = float2(-flow.y, flow.x);
                float2 offset = (flow * (0.6 + 0.5 * w1) + perp * (0.7 * w2 + 0.4 * w3)) * (_Distortion * strength * mask);
                offset.x *= _ScreenParams.y / _ScreenParams.x;

                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 scene = SampleSceneColor(uv + offset);
                // Faint bright and dark bands keep the bent air readable on flat backgrounds.
                float band = smoothstep(0.55, 1.0, w1 * 0.7 + w3 * 0.3) * mask * strength * (1.0 - along);
                scene = scene * (1.0 + 0.15 * w2 * mask * strength) + float3(0.025, 0.04, 0.055) * band;

                return half4(scene, saturate(mask * strength * 2.5));
            }
            ENDHLSL
        }
    }
}
