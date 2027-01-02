Shader "Hidden/Game/VolumetricRays"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "VolumetricRays"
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
            float4 _RayParams; // x steps, y density, z intensity, w max distance
            float4 _RayLightDir;
            float4 _RayLightColor;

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

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, input.uv);
                float raw = SampleSceneDepth(input.uv);
                float3 world = ComputeWorldSpacePosition(input.uv, raw, UNITY_MATRIX_I_VP);
                float3 cameraPos = _WorldSpaceCameraPos;
                float3 ray = world - cameraPos;
                float rayLen = min(length(ray), _RayParams.w);
                float3 dir = ray / max(length(ray), 1e-4);
                int steps = max(1, (int)_RayParams.x);
                float stepLen = rayLen / steps;
                float3 lightDir = normalize(_RayLightDir.xyz);
                float scatter = 0;
                [loop]
                for (int i = 0; i < steps; i++)
                {
                    float3 samplePos = cameraPos + dir * (stepLen * (i + 0.5));
                    float4 clip = TransformWorldToHClip(samplePos + lightDir * 0.35);
                    float2 sampleUV = clip.xy / max(clip.w, 1e-4) * 0.5 + 0.5;
                    #if UNITY_UV_STARTS_AT_TOP
                    sampleUV.y = 1 - sampleUV.y;
                    #endif
                    float visible = 1;
                    if (all(sampleUV >= 0) && all(sampleUV <= 1))
                    {
                        float sampleRaw = SampleSceneDepth(sampleUV);
                        float3 surface = ComputeWorldSpacePosition(sampleUV, sampleRaw, UNITY_MATRIX_I_VP);
                        float ahead = distance(samplePos, cameraPos) - distance(surface, cameraPos);
                        visible = ahead > 0.15 ? 0.15 : 1;
                    }
                    float phase = saturate(dot(dir, lightDir) * 0.5 + 0.5);
                    scatter += visible * phase * _RayParams.y * stepLen;
                }
                color.rgb += _RayLightColor.rgb * scatter * _RayParams.z;
                return color;
            }
            ENDHLSL
        }
    }
}
