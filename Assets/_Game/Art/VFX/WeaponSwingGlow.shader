// Glow, lasers, swoosh trail and wind strands for WeaponSwingVfx.
// uv.z selects the shape: 0 trail, 1 laser, 2 glow, 3 wind, 4 dashed laser.
Shader "Game/VFX/WeaponSwingGlow"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 4)) = 1.4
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
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.color = input.color;
                // Fade out close to the camera so a swing never fills the screen.
                output.color.a *= saturate((distance(positionWS, _WorldSpaceCameraPos) - 0.6) / 1.2);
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

            // Brightens without washing out the hue, so nothing reads as a white telegraph.
            float3 Capped(float3 c)
            {
                float peak = max(c.r, max(c.g, c.b));
                float low = min(c.r, min(c.g, c.b));
                c -= max(low - peak * 0.3, 0.0);
                peak = max(c.r, max(c.g, c.b));
                return c * (peak > 1.0 ? (1.0 + (peak - 1.0) * 0.35) / peak : 1.0);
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
                    // Swoosh: hard bright outer edge, translucent streaked body.
                    float y = saturate(across);
                    float age = saturate(along);
                    float life = 1.0 - age;
                    float streak = Noise(float2(dist * 0.9 + seed * 31.0, y * 9.0));
                    float fine = Noise(float2(dist * 2.5 + seed * 11.0, y * 28.0));
                    float grain = streak * 0.65 + fine * 0.35;

                    float body = y * y * (0.4 + 0.8 * grain);
                    float edge = smoothstep(0.8, 0.94, y) * (1.0 - smoothstep(0.96, 1.0, y));
                    // Dissolves from the inside out, along the streaks.
                    float threshold = age * 1.1 - 0.35 - y * 0.3;
                    float keep = smoothstep(threshold, threshold + 0.2, grain);
                    float fade = smoothstep(0.0, 0.45, life) * smoothstep(0.0, 0.3, y) * alpha;

                    float shape = (body * 0.75 + edge * 1.3) * keep * fade;
                    float3 c = lerp(secondary, tint, saturate(y * 1.3 - age * 0.7));
                    rgb = c * shape;
                    // A little coverage under the body keeps it readable on bright scenes.
                    cover = saturate((body * 0.5 + edge * 0.5 + y * 0.18) * keep * fade);
                }
                else if (mode < 1.5 || mode > 3.5)
                {
                    // Laser: thin hard core inside a narrow halo.
                    float d = abs(across);
                    float core = 1.0 - smoothstep(0.12, 0.4, d);
                    float halo = saturate(1.0 - d);
                    halo *= halo;
                    float gate = 1.0;
                    if (mode > 3.5)
                    {
                        float cell = frac(dist * 1.6 - t * 5.0 + seed * 3.0);
                        gate = smoothstep(0.0, 0.06, cell) * (1.0 - smoothstep(0.55, 0.62, cell));
                    }
                    else
                    {
                        gate = 0.9 + 0.25 * smoothstep(0.7, 1.0, frac(dist * 1.5 - t * 8.0 + seed));
                    }
                    float a = alpha * gate;
                    rgb = tint * (core * 1.5 + halo * 0.5) * a + core * a * 0.08;
                    cover = saturate(core * a * 0.7 + halo * a * 0.15);
                }
                else if (mode < 2.5)
                {
                    float g = saturate(1.0 - abs(across));
                    float shape = g * g * alpha;
                    rgb = tint * shape * 0.6;
                    cover = shape * 0.12;
                }
                else
                {
                    // Wind: soft, broken wisps with almost no colour.
                    float g = saturate(1.0 - abs(across));
                    g = g * g * (3.0 - 2.0 * g);
                    float gust = smoothstep(0.3, 0.75, Noise(float2(dist * 0.8 - t * 2.5, seed * 50.0)));
                    float shape = g * gust * alpha;
                    rgb = tint * shape * 0.55;
                    cover = shape * 0.25;
                }

                return half4(Capped(rgb * _Intensity), cover);
            }
            ENDHLSL
        }
    }
}
