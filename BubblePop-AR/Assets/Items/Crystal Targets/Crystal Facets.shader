Shader "BubblePop/Crystal Facets"
{
    Properties
    {
        _Color ("Crystal", Color) = (0.12, 0.69, 0.86, 1)
        _Edge ("Facet edge", Color) = (0.55, 0.95, 1, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.5
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct Attributes
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 facetUV : TEXCOORD0;
                fixed4 tint : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 worldPosition : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half2 facetUV : TEXCOORD2;
                half2 variation : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            half4 _Color;
            half4 _Edge;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = UnityObjectToClipPos(input.position);
                output.worldPosition = mul(unity_ObjectToWorld, input.position).xyz;
                output.normal = UnityObjectToWorldNormal(input.normal);
                output.facetUV = input.facetUV;
                output.variation = half2(input.tint.r, input.position.y);
                return output;
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half3 normal = normalize(input.normal);
                half3 view = normalize(_WorldSpaceCameraPos.xyz - input.worldPosition);
                half light = saturate(dot(normal, half3(-0.49, 0.73, -0.48)));
                half height = saturate(input.variation.y + 0.5);
                half rim = 1.0 - saturate(dot(view, normal));
                half2 sides = min(input.facetUV, 1.0 - input.facetUV);
                half boundary = 1.0 - smoothstep(0.008, 0.048, min(sides.x, sides.y));
                half glint = saturate(1.0 - abs(input.facetUV.x - 0.38 + input.facetUV.y * 0.22) * 9.0);
                half3 color = _Color.rgb * (0.38 + light * 0.55 + height * 0.18 + input.variation.x * 0.15);
                color = lerp(color, _Edge.rgb, saturate(boundary * 0.58 + rim * rim * 0.48 + glint * light * 0.14));
                return fixed4(color, 1.0);
            }
            ENDCG
        }
    }
}
