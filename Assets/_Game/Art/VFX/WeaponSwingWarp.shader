// Air distortion around a swung weapon. Needs the URP opaque texture,
// which WeaponSwingVfx turns on for the camera while a swing is visible.
Shader "Game/VFX/WeaponSwingWarp"
{
    Properties
    {
        _Distortion ("Distortion", Range(0, 0.1)) = 0.05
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
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = input.uv;
                output.uv.z *= saturate((distance(positionWS, _WorldSpaceCameraPos) - 0.8) / 1.5);
                float3 flowVS = mul((float3x3)UNITY_MATRIX_V, input.extra.xyz);
                output.flow = float3(flowVS.xy, input.extra.w);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float age = saturate(input.uv.x);
                float across = saturate(input.uv.y);
                float strength = min(input.uv.z, 1.6);
                float seed = input.uv.w * 40.0;
                float dist = input.flow.z;
                float t = _Time.y;

                float mask = sin(across * 3.14159);
                mask *= mask;

                // A pressure wave rolls outward across the sheet as the air settles.
                float wave = sin((across * 2.5 - age * 3.0) * 6.2832 + dist * 1.5 + seed);
                float shear = sin(dist * 6.0 - t * 16.0 + across * 5.0 + seed);
                float2 push = input.flow.xy / max(length(input.flow.xy), 0.35);
                float2 perp = float2(-push.y, push.x);
                float2 offset = (push * (0.8 + 0.6 * wave) + perp * (0.45 * shear)) * (_Distortion * strength * mask);
                offset.x *= _ScreenParams.y / _ScreenParams.x;

                // Pull the background along behind the blade.
                float2 uv = GetNormalizedScreenSpaceUV(input.positionCS);
                float3 scene = SampleSceneColor(uv - offset);

                // Faint light and shade on the wave keep it readable against flat surfaces.
                float crest = wave * mask * strength * (1.0 - age);
                scene = scene * (1.0 + 0.22 * crest) + float3(0.016, 0.022, 0.03) * saturate(crest);

                return half4(scene, saturate(mask * strength * 3.0));
            }
            ENDHLSL
        }
    }
}
