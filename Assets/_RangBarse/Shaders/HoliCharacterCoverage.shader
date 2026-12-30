Shader "RangBarse/HoliCharacterCoverage"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Albedo (Clothing / Skin)", 2D) = "white" {}
        [MainColor] _BaseColor("Base Tint", Color) = (1, 1, 1, 1)
        _BumpMap("Normal Map (Fabric Folds)", 2D) = "bump" {}
        _BumpScale("Normal Scale", Range(0, 2)) = 1.0
        _Smoothness("Smoothness", Range(0, 1)) = 0.22
        _Metallic("Metallic", Range(0, 1)) = 0.0

        [Header(Multi Pigment Splat Coverage)]
        _ColorCoverage("Overall Coverage", Range(0, 1)) = 0.0
        _PigmentColor0("Pigment Color 0", Color) = (0.90, 0.16, 0.56, 1)
        _PigmentColor1("Pigment Color 1", Color) = (0.97, 0.80, 0.14, 1)
        _PigmentColor2("Pigment Color 2", Color) = (0.18, 0.56, 0.95, 1)
        _PigmentColor3("Pigment Color 3", Color) = (0.20, 0.78, 0.36, 1)
        _SplatCenter0("Splat Center OS 0 (xyz, active)", Vector) = (0, 0, 0, 0)
        _SplatCenter1("Splat Center OS 1 (xyz, active)", Vector) = (0, 0, 0, 0)
        _SplatCenter2("Splat Center OS 2 (xyz, active)", Vector) = (0, 0, 0, 0)
        _SplatCenter3("Splat Center OS 3 (xyz, active)", Vector) = (0, 0, 0, 0)
        _SplatRadii("Splat Radii (0..3)", Vector) = (0.32, 0.32, 0.32, 0.32)
        _PigmentNoiseScale("Powder Grain Scale", Float) = 18.0
        _DetailPreserve("Fabric Detail Preservation", Range(0, 1)) = 0.65

        [Header(Temporary Snow Foam)]
        _FoamAmount("Snow Foam Amount", Range(0, 1)) = 0.0
        _FoamColor("Snow Foam Color", Color) = (0.96, 0.99, 1.0, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                half3 normalWS : TEXCOORD3;
                half4 tangentWS : TEXCOORD4;
                float fogCoord : TEXCOORD5;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                float _BumpScale;
                half _Smoothness;
                half _Metallic;
                half _ColorCoverage;
                half4 _PigmentColor0;
                half4 _PigmentColor1;
                half4 _PigmentColor2;
                half4 _PigmentColor3;
                float4 _SplatCenter0;
                float4 _SplatCenter1;
                float4 _SplatCenter2;
                float4 _SplatCenter3;
                float4 _SplatRadii;
                float _PigmentNoiseScale;
                half _DetailPreserve;
                half _FoamAmount;
                half4 _FoamColor;
            CBUFFER_END

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            half ComputeSplatMask(float3 posOS, float4 centerActive, float radius, float grain)
            {
                if (centerActive.w < 0.5 || radius <= 0.001)
                {
                    return 0.0;
                }

                float d = length(posOS - centerActive.xyz);
                float noisyDist = d + (grain - 0.5) * radius * 0.42;
                return (half)smoothstep(radius, radius * 0.25, noisyDist);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionHCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.positionOS = input.positionOS.xyz;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.normalWS = normInputs.normalWS;
                output.tangentWS = half4(normInputs.tangentWS, input.tangentOS.w);
                output.fogCoord = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 baseSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = baseSample.rgb * _BaseColor.rgb;
                half lum = dot(albedo, half3(0.299, 0.587, 0.114));
                half detailFactor = lerp(1.0, saturate(lum * 1.15 + 0.18), _DetailPreserve);

                // Object-space grain follows character animation with zero sliding or floating quads.
                float grain = Hash31(floor(input.positionOS * _PigmentNoiseScale));
                half m0 = ComputeSplatMask(input.positionOS, _SplatCenter0, _SplatRadii.x, grain);
                half m1 = ComputeSplatMask(input.positionOS, _SplatCenter1, _SplatRadii.y, grain);
                half m2 = ComputeSplatMask(input.positionOS, _SplatCenter2, _SplatRadii.z, grain);
                half m3 = ComputeSplatMask(input.positionOS, _SplatCenter3, _SplatRadii.w, grain);

                half3 litAlbedo = albedo;
                litAlbedo = lerp(litAlbedo, _PigmentColor0.rgb * detailFactor, m0 * 0.88);
                litAlbedo = lerp(litAlbedo, _PigmentColor1.rgb * detailFactor, m1 * 0.88);
                litAlbedo = lerp(litAlbedo, _PigmentColor2.rgb * detailFactor, m2 * 0.88);
                litAlbedo = lerp(litAlbedo, _PigmentColor3.rgb * detailFactor, m3 * 0.88);

                // Subtle overall accumulated powder patina when coverage > 0 without erasing fabric folds.
                half maxSplat = max(max(m0, m1), max(m2, m3));
                half patina = saturate(_ColorCoverage * 0.22 * (1.0 - maxSplat));
                litAlbedo = lerp(litAlbedo, _PigmentColor0.rgb * detailFactor, patina);

                // Temporary Snow Foam overlay blends cleanly over permanent pigment.
                half foamMask = saturate(_FoamAmount * (0.65 + 0.35 * grain));
                litAlbedo = lerp(litAlbedo, _FoamColor.rgb * lerp(1.0, detailFactor, 0.35), foamMask * 0.78);

                // Normal mapping preserves cloth creases beneath pigment.
                half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
                half3 bitangentWS = cross(input.normalWS, input.tangentWS.xyz) * input.tangentWS.w;
                half3 normalWS = normalize(mul(normalTS, half3x3(input.tangentWS.xyz, bitangentWS, input.normalWS)));

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = normalWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = input.fogCoord;
                inputData.bakedGI = SampleSH(normalWS);

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = litAlbedo;
                surfaceData.metallic = _Metallic;
                surfaceData.smoothness = lerp(_Smoothness, 0.04, saturate(maxSplat * 0.85));
                surfaceData.smoothness = lerp(surfaceData.smoothness, 0.62, foamMask);
                surfaceData.normalTS = normalTS;
                surfaceData.occlusion = 1.0;
                surfaceData.alpha = 1.0;

                half4 col = UniversalFragmentPBR(inputData, surfaceData);
                col.rgb = MixFog(col.rgb, input.fogCoord);
                return col;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Lit"
}
