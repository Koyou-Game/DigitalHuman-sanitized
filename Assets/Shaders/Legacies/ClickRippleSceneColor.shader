Shader "Custom/ClickRippleSceneColor"
{
    Properties
    {
        _RippleStrength ("扭曲强度", Range(0, 0.2)) = 0.08
        _RippleScale ("波纹密度（层数）", Range(5, 50)) = 20
        _RippleSpread ("扩散范围", Range(0.5, 2)) = 1
        _MaskRadius ("遮罩半径", Range(0.1, 1)) = 0.8
        _MaskFeather ("边缘羽化", Range(0.01, 0.3)) = 0.1
        _RadialFade ("径向衰减", Range(0, 2)) = 1
        [NoScaleOffset] _QuadRT ("Quad 采集纹理（透明 Quad 用）", 2D) = "black" {}
        _UseQuadRT ("使用 QuadRT 而非 Scene Color", Float) = 0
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
            Name "RippleSceneColor"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            float2 _ClickPosition;
            float _ElapsedTime;
            float _RippleStrength;
            float _RippleScale;
            float _RippleSpread;
            float _MaskRadius;
            float _MaskFeather;
            float _RadialFade;
            TEXTURE2D(_QuadRT);
            SAMPLER(sampler_QuadRT);
            float _UseQuadRT;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 screenUV  : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                // 视口 UV 0~1，用于采样 Scene Color
                output.screenUV = output.positionCS.xy * 0.5 + 0.5;
                #if UNITY_UV_STARTS_AT_TOP
                output.screenUV.y = 1.0 - output.screenUV.y;
                #endif
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.screenUV;
                // 点击位置与 screenUV 同坐标系（viewport 左下角为 0,0，Shader 里可能 flip Y）
                float2 clickUV = _ClickPosition;
                #if UNITY_UV_STARTS_AT_TOP
                clickUV.y = 1.0 - clickUV.y;
                #endif
                float2 d = uv - clickUV;
                float r = length(d);
                float2 dir = r > 1e-5 ? d / r : float2(0, 0);

                // 扩散环：波前位置 = 归一化时间 × 扩散范围，环随时间从中心向外移动
                // 相位 = (半径 - 波前)，这样 sin(相位) 的波峰会从中心依次向外扩散
                float waveFront = _ElapsedTime * _RippleSpread;
                float phase = (r - waveFront) * _RippleScale;
                float wave = sin(phase);
                // 强度 0~1，并随时间衰减
                float normalizedTime = saturate(_ElapsedTime);
                float waveIntensity = saturate((wave + 1.0) * 0.5) * (1.0 - normalizedTime) * 2.0;
                
                // 径向衰减：从中心到边缘逐渐减弱（中间明显，边缘弱化）
                float radialFade = 1.0 - saturate(r / _MaskRadius);
                radialFade = pow(radialFade, _RadialFade); // 用幂函数控制衰减曲线
                float intensity = waveIntensity * radialFade;
                
                float2 offset = dir * intensity * _RippleStrength;

                float2 sampleUV = uv + offset;
                sampleUV = saturate(sampleUV);
                half3 sceneColor;
                
                // 圆形遮罩 + 边缘羽化：避免露出方形QUAD边缘
                float maskStart = _MaskRadius - _MaskFeather;
                float maskEnd = _MaskRadius;
                float maskAlpha = smoothstep(maskEnd, maskStart, r); // 从 maskEnd 到 maskStart 平滑过渡
                maskAlpha *= radialFade; // 结合径向衰减
                
                half alpha = maskAlpha;
                if (_UseQuadRT > 0.5)
                {
                    half4 quadSample = SAMPLE_TEXTURE2D(_QuadRT, sampler_QuadRT, sampleUV);
                    sceneColor = quadSample.rgb;
                    alpha = min(alpha, quadSample.a); // 取较小值，保留原纹理的透明度
                }
                else
                {
                    sceneColor = SampleSceneColor(sampleUV).rgb;
                }
                return half4(sceneColor, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
