Shader "MagicVR/Observatory Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.025, 0.045, 0.16, 1)
        _Horizon ("Horizon", Color) = (0.36, 0.31, 0.57, 1)
        _MoonColor ("Moon", Color) = (0.86, 0.96, 1, 1)
        _MoonDirection ("Moon direction", Vector) = (-0.23, 0.28, 1, 0)
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Zenith;
                float4 _Horizon;
                float4 _MoonColor;
                float4 _MoonDirection;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.direction = input.positionOS;
                return output;
            }

            float Hash(float3 value)
            {
                value = frac(value * 0.1031);
                value += dot(value, value.yzx + 33.33);
                return frac((value.x + value.y) * value.z);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 direction = normalize(input.direction);
                float altitude = saturate(direction.y);
                float3 moon = normalize(_MoonDirection.xyz);
                float elevation = smoothstep(-0.2, 0.56, direction.y);
                float3 color = lerp(_Horizon.rgb, _Zenith.rgb, elevation);

                float sunset = exp(-abs(direction.y - 0.035) * 7.0)
                    * pow(saturate(dot(direction, normalize(float3(0.65, 0.03, 1)))), 4.0);
                color += sunset * float3(0.16, 0.05, 0.022);

                float3 grid = direction * 108.0;
                float seed = Hash(floor(grid));
                float distanceToStar = length(frac(grid) - 0.5);
                float stars = (1.0 - smoothstep(0.025, 0.135, distanceToStar))
                    * step(0.88, seed) * smoothstep(0.03, 0.38, altitude);
                color += stars * lerp(float3(0.38, 0.64, 1.0), float3(1.0, 0.82, 0.64), seed)
                    * lerp(0.42, 1.4, seed);

                float lunarDistance = distance(direction, moon);
                float disc = 1.0 - smoothstep(0.051, 0.054, lunarDistance);
                float halo = exp(-lunarDistance * 13.0) * 0.19
                    + exp(-lunarDistance * 5.0) * 0.045;
                float3 lunarSample = direction - moon;
                float craters = 0.91 + 0.09 * sin(lunarSample.x * 104.0 + lunarSample.y * 41.0)
                    * sin(lunarSample.y * 138.0 - lunarSample.x * 18.0);
                color = lerp(color + halo * _MoonColor.rgb, _MoonColor.rgb * (1.55 * craters), disc);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
