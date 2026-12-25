// PSX-style snowflake for URP particles.
// Unlit, no texture: the flake is drawn procedurally as a chunky low-res
// pattern, alpha is ordered-dithered (15-bit-era look) and vertices can
// snap to a virtual low-res grid for the classic PSX wobble.
Shader "ALittleMemory/PSX/Snowflake"
{
    Properties
    {
        [Header(Flake)]
        _BaseColor ("Tint (alpha = flake opacity)", Color) = (0.87, 0.91, 1.0, 0.85)
        _PixelGrid ("Pixel Grid (cells across flake)", Range(4, 16)) = 8
        _FlakeRadius ("Body Radius", Range(0.05, 0.45)) = 0.3
        _ArmWidth ("Arm Width", Range(0.02, 0.2)) = 0.1
        _ArmLength ("Arm Length", Range(0.1, 0.5)) = 0.42

        [Header(PSX)]
        _Dither ("Alpha Dithering", Range(0, 1)) = 0.6
        [Toggle(_JITTER_ON)] _JitterOn ("Vertex Jitter (PSX wobble)", Float) = 1
        _JitterRes ("Jitter Resolution", Vector) = (320, 240, 0, 0)

        [Header(Distance)]
        _FarFadeStart ("Far Fade Start (m)", Float) = 30
        _FarFadeEnd ("Far Fade End (m)", Float) = 50
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local_vertex _JITTER_ON
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // Custom vertex streams (set on the renderer):
            // Position, Color, UV, Custom1.Center
            struct Attributes
            {
                float4 positionOS : POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                float3 centerOS   : TEXCOORD1; // particle center, lets far flakes melt away
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                float  fogFactor  : TEXCOORD1;
                float3 centerWS   : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                half4  _BaseColor;
                float  _PixelGrid;
                float  _FlakeRadius;
                float  _ArmWidth;
                float  _ArmLength;
                float  _Dither;
                float  _FarFadeStart;
                float  _FarFadeEnd;
                float4 _JitterRes;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float4 positionCS = TransformObjectToHClip(input.positionOS.xyz);

                #if defined(_JITTER_ON)
                // Classic PSX vertex snapping: quantize screen position
                // to a virtual low-res grid, in perspective (divide by w).
                float w = max(positionCS.w, 1e-4);
                float2 grid = max(_JitterRes.xy, float2(2.0, 2.0));
                positionCS.xyz /= w;
                positionCS.xy = floor(positionCS.xy * grid * 0.5 + 0.5) / (grid * 0.5);
                positionCS.xyz *= w;
                #endif

                output.positionCS = positionCS;
                output.color = input.color * _BaseColor;
                output.uv = input.uv;
                output.fogFactor = ComputeFogFactor(positionCS.z);
                output.centerWS = TransformObjectToWorld(input.centerOS);
                return output;
            }

            // 4x4 ordered Bayer matrix from two 2x2 lookups, range ~[0, 0.94]
            float Bayer2(float2 a)
            {
                a = floor(a);
                return frac(a.x / 2.0 + a.y * a.y * 0.75);
            }
            #define Bayer4(a) (Bayer2(0.5 * (a)) * 0.25 + Bayer2(a))

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                // Chunky pixelated flake: quantize UV to a grid of cells,
                // then draw a fat body plus 4 arms inside that grid.
                float2 grid = max(_PixelGrid, 2.0);
                float2 p = (floor(input.uv * grid) + 0.5) / grid - 0.5;

                float d = length(p);
                float2 a = abs(p);
                float body = step(d, _FlakeRadius);
                float arms = max(step(a.x, _ArmWidth) * step(a.y, _ArmLength),
                                 step(a.y, _ArmWidth) * step(a.x, _ArmLength));
                float mask = saturate(max(body, arms * 0.85));

                // Fade far flakes out so snowfall melts into the night
                // instead of popping at the edge of the snow box.
                float dist = distance(input.centerWS, _WorldSpaceCameraPos);
                float fade = smoothstep(_FarFadeEnd, _FarFadeStart, dist);

                half alpha = input.color.a * mask * fade;

                // Ordered dithering instead of smooth alpha — hard PSX sparkle
                UNITY_BRANCH
                if (_Dither > 0.0)
                {
                    float bayer = Bayer4(input.positionCS.xy);
                    alpha = lerp(alpha, step(bayer, alpha), _Dither);
                }

                half3 color = MixFog(input.color.rgb, input.fogFactor);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
