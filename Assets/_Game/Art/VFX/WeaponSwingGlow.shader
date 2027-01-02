// Glow, lasers, swoosh trail and wind strands for WeaponSwingVfx.
// uv.z selects the shape: 0 trail, 1 laser, 2 glow, 3 wind.
Shader "Game/VFX/WeaponSwingGlow"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 4)) = 1.3
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "WeaponSwingGlow"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Intensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 extra : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 extra : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv;
                output.extra = input.extra;
                return output;
            }

            float Hash(float n)
            {
                return frac(sin(n * 127.1) * 43758.5453);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float n = i.x + i.y * 57.0;
                return lerp(lerp(Hash(n), Hash(n + 1.0), f.x), lerp(Hash(n + 57.0), Hash(n + 58.0), f.x), f.y);
            }

            // Keeps the hue saturated so a bright core never reads as a white telegraph.
            float3 Hot(float3 c, float amount)
            {
                return c * (1.0 + amount * 0.9) + amount * 0.06;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float along = input.uv.x;
                float across = input.uv.y;
                float mode = input.uv.z;
                float seed = input.uv.w;
                float3 secondary = input.extra.rgb;
                float dist = input.extra.w;
                float3 tint = input.color.rgb;
                float alpha = input.color.a;
                float t = _Time.y;

                float3 rgb;
                float cover;

                if (mode < 0.5)
                {
                    across = saturate(across);
                    float life = 1.0 - saturate(along);
                    float streak = Noise(float2(dist * 1.6 + seed * 31.0, across * 14.0));
                    float fine = Noise(float2(dist * 4.0 + seed * 11.0, across * 40.0));
                    float body = (0.15 + 0.85 * across * sqrt(across)) * (0.35 + 0.9 * streak);
                    float edge = smoothstep(0.78, 0.93, across) * (1.0 - smoothstep(0.95, 1.0, across));
                    float erode = smoothstep(along - 0.35, along - 0.05, streak * 0.6 + fine * 0.4 + 0.15);
                    // Faint scan bands give the swoosh a digital texture.
                    float scan = 0.82 + 0.18 * step(0.5, frac(across * 18.0));
                    float fade = smoothstep(0.0, 0.7, life);
                    float shape = (body * 0.85 * scan + edge * 1.1) * erode * fade * smoothstep(0.0, 0.25, across) * alpha;
                    float3 c = lerp(secondary, tint, saturate(across * 1.1 * (0.4 + life)));
                    rgb = Hot(c, edge * life) * shape;
                    cover = saturate(shape * 0.6);
                }
                else if (mode < 1.5)
                {
                    float d = abs(across);
                    float core = 1.0 - smoothstep(0.0, 0.35, d);
                    float halo = (1.0 - d) * (1.0 - d);
                    float pulse = 0.8 + 0.35 * smoothstep(0.6, 1.0, frac(dist * 2.5 - t * 9.0 + seed));
                    float shape = (core * 1.2 + halo * 0.6) * pulse * alpha;
                    rgb = Hot(tint, core) * shape;
                    cover = saturate(core * alpha * 0.6);
                }
                else if (mode < 2.5)
                {
                    float d = abs(across);
                    float g = saturate(1.0 - d);
                    g = g * g;
                    float shape = g * alpha;
                    rgb = tint * shape * 0.7;
                    cover = shape * 0.15;
                }
                else
                {
                    float d = abs(across);
                    float g = saturate(1.0 - d);
                    float gust = 0.25 + 0.75 * smoothstep(0.25, 0.7, Noise(float2(dist * 1.8 - t * 6.0, seed * 50.0)));
                    float shape = g * (0.5 + 0.5 * g) * gust * alpha;
                    rgb = tint * shape * 0.9;
                    cover = shape * 0.35;
                }

                return half4(rgb * _Intensity, cover);
            }
            ENDHLSL
        }
    }
}
