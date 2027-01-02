Shader "Hidden/Game/ContactShadows"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "ContactShadows"
            ZTest Always
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D_X(_BlitTexture);
            SAMPLER(sampler_BlitTexture);
            float4 _ContactParams; // x length, y steps, z thickness, w intensity
            float4 _ContactLightDir;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(uint id : SV_VertexID)
            {
                Varyings output;
                output.positionCS = GetFullScreenTriangleVertexPosition(id);
                output.uv = GetFullScreenTriangleTexCoord(id);
                return output;
            }

            float ContactShadow(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
                #if UNITY_REVERSED_Z
                if (raw <= 0.00001)
                    return 1;
                #else
                if (raw >= 0.99999)
                    return 1;
                #endif
                float3 origin = ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
                float3 dir = normalize(_ContactLightDir.xyz);
                int steps = max(1, (int)_ContactParams.y);
                float stepLen = _ContactParams.x / steps;
                [loop]
                for (int i = 1; i <= steps; i++)
                {
                    float3 samplePos = origin + dir * (stepLen * i);
                    float4 clip = TransformWorldToHClip(samplePos);
                    float2 sampleUV = clip.xy / clip.w * 0.5 + 0.5;
                    #if UNITY_UV_STARTS_AT_TOP
                    sampleUV.y = 1 - sampleUV.y;
                    #endif
                    if (any(sampleUV < 0) || any(sampleUV > 1))
                        break;
                    float sampleRaw = SampleSceneDepth(sampleUV);
                    float3 surface = ComputeWorldSpacePosition(sampleUV, sampleRaw, UNITY_MATRIX_I_VP);
                    float delta = distance(samplePos, _WorldSpaceCameraPos) - distance(surface, _WorldSpaceCameraPos);
                    if (delta > 0.002 && delta < _ContactParams.z)
                        return 1 - _ContactParams.w;
                }
                return 1;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, input.uv);
                color.rgb *= ContactShadow(input.uv);
                return color;
            }
            ENDHLSL
        }
    }
}
