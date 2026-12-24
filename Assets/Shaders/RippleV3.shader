Shader "Custom/RippleV3"
{
    Properties
    {
        _DistortionStrength ("Distortion Strength", Range(0, 0.2)) = 0.08
        _RippleScale ("Ripple Scale", Range(1, 80)) = 32
        _RippleSpeed ("Ripple Speed", Range(0, 10)) = 2
        _RippleWidth ("Ripple Width", Range(0.1, 2)) = 1.2
        _Center ("Ripple Center (UV)", Vector) = (0.5, 0.5, 0, 0)
        _MaskRadius ("Mask Radius (UV r)", Range(0.1, 1)) = 0.85
        _MaskFeather ("Mask Feather (UV)", Range(0.001, 0.3)) = 0.08
        _EdgeFalloffOuter ("Edge Falloff Outer (UV r)", Range(0.1, 1)) = 0.55
        _EdgeFalloffFeather ("Edge Falloff Feather (UV)", Range(0.02, 0.5)) = 0.12
        [NoScaleOffset] _BackgroundRT ("Background RT (transparent)", 2D) = "black" {}
        _UseBackgroundRT ("Use Background RT", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }
        LOD 100
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "RippleDistortion"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            TEXTURE2D(_BackgroundRT);
            SAMPLER(sampler_BackgroundRT);
            float _UseBackgroundRT;

            float _DistortionStrength;
            float _RippleScale;
            float _RippleSpeed;
            float _RippleWidth;
            float4 _Center;
            float _MaskRadius;
            float _MaskFeather;
            float _EdgeFalloffOuter;
            float _EdgeFalloffFeather;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 objOriginCS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                // 物体轴点在裁剪空间（各顶点相同，用于屏幕空间扭曲方向）
                output.objOriginCS = TransformObjectToHClip(float3(0, 0, 0));
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 屏幕 UV：采样 Opaque Texture / Background RT 与相机画面一致
                float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
                float2 centerScreen = GetNormalizedScreenSpaceUV(input.objOriginCS);
                float2 dScreen = screenUV - centerScreen;
                float lenScreen = length(dScreen);
                float2 dir = lenScreen > 1e-5 ? dScreen / lenScreen : float2(0, 0);

                // 涟漪相位/遮罩：相对网格 UV 中心（默认 0.5），随 GameObject 在画面中移动
                float2 centerUV = _Center.xy;
                float2 dUV = input.uv - centerUV;
                float r = length(dUV);

                float t = _Time.y * _RippleSpeed;
                // 用更宽的径向包络，避免只在中心一个很小区域可见。
                float wave = sin(r * _RippleScale - t);
                float radialEnvelope = saturate(1.0 - r / max(_RippleWidth, 1e-4));
                radialEnvelope = radialEnvelope * radialEnvelope;
                float intensity = wave * radialEnvelope;

                // 边缘衰减：与涟漪同一套 UV 径向距离 r（相对 _Center）
                float outer = max(_EdgeFalloffOuter, 1e-4);
                float feather = max(_EdgeFalloffFeather, 1e-4);
                float inner = max(outer - feather, 0.0);
                float edgeFalloff = 1.0 - smoothstep(inner, outer, r);

                float distort = intensity * _DistortionStrength * edgeFalloff;
                float2 sampleUV = screenUV + dir * distort;
                sampleUV = saturate(sampleUV);

                half3 col;
                if (_UseBackgroundRT > 0.5)
                    col = SAMPLE_TEXTURE2D(_BackgroundRT, sampler_BackgroundRT, sampleUV).rgb;
                else
                    col = SampleSceneColor(sampleUV).rgb;

                float maskStart = _MaskRadius - _MaskFeather;
                float alpha = smoothstep(_MaskRadius, maskStart, r);
                alpha *= edgeFalloff;
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
