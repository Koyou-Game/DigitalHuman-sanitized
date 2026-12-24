using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// A3「a3 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>4c3986fa^</c>（仅 Prefab 默认），<c>ChangeValue(4)</c> 对齐 <c>4c3986fa</c> 在 <c>GuideQuestions.unity</c> 中为 A3 VFX 追加的覆盖；中间档线性插值。
    /// 「中间颜色」「换颜色」的 Old 取 <c>A3.vfx</c> 暴露默认值（提交前场景未写这两项）。
    /// </summary>
    public class A3ShapeController : BaseShapeController
    {
        #region A3ShapeController

        private static readonly int BeamSizePropertyId = Shader.PropertyToID("BeamSize");
        private static readonly int ParticlesRatePropertyId = Shader.PropertyToID("ParticlesRate");
        private static readonly int ParticlesSizePropertyId = Shader.PropertyToID("ParticlesSize");
        private static readonly int RaysSizePropertyId = Shader.PropertyToID("RaysSize");
        private static readonly int SmokeSizePropertyId = Shader.PropertyToID("SmokeSize");
        private static readonly int SwirlsSizePropertyId = Shader.PropertyToID("SwirlsSize");
        private static readonly int ColorPropertyId = Shader.PropertyToID("Color");
        private static readonly int Color02PropertyId = Shader.PropertyToID("Color02");

        private static readonly int MiddleColorPropertyId = Shader.PropertyToID("\u4E2D\u95F4\u989C\u8272");
        private static readonly int SwapColorPropertyId = Shader.PropertyToID("\u6362\u989C\u8272");

        private const float PrefabBeamSize = 4.35f;
        private const float PrefabParticlesRate = 1.38f;
        private const float PrefabParticlesSize = 1.77f;
        private const float PrefabRaysSize = 4.1f;

        private const float SmokeSizeOld = 7f;
        private const float SmokeSizeNew = 6.07f;

        private const float SwirlsSizeOld = 2.68f;
        private const float SwirlsSizeNew = 2.18f;

        private static readonly Vector4 ColorPrefab = new Vector4(1.7045028f, 0.32126755f, 0.665804f, 1f);
        private static readonly Vector4 Color02Prefab = new Vector4(0.99371064f, 0f, 0.0627451f, 1f);

        private static readonly Vector4 MiddleColorOld = new Vector4(0.6778492f, 1.0936728f, 0.3060907f, 1f);
        private static readonly Vector4 MiddleColorNew = new Vector4(0.15204363f, 0.74384445f, 0.62355405f, 1f);

        private static readonly Vector4 SwapColorOld = new Vector4(0.5607425f, 4.1468925f, 0.8296526f, 1f);
        private static readonly Vector4 SwapColorNew = new Vector4(0.19711977f, 2.739333f, 3.299173f, 1f);

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamSizePropertyId, PrefabBeamSize);
            visualEffect.SetFloat(ParticlesRatePropertyId, PrefabParticlesRate);
            visualEffect.SetFloat(ParticlesSizePropertyId, PrefabParticlesSize);
            visualEffect.SetFloat(RaysSizePropertyId, PrefabRaysSize);
            visualEffect.SetFloat(SmokeSizePropertyId, Mathf.Lerp(SmokeSizeOld, SmokeSizeNew, t));
            visualEffect.SetFloat(SwirlsSizePropertyId, Mathf.Lerp(SwirlsSizeOld, SwirlsSizeNew, t));

            visualEffect.SetVector4(ColorPropertyId, ColorPrefab);
            visualEffect.SetVector4(Color02PropertyId, Color02Prefab);
            visualEffect.SetVector4(MiddleColorPropertyId, Vector4.Lerp(MiddleColorOld, MiddleColorNew, t));
            visualEffect.SetVector4(SwapColorPropertyId, Vector4.Lerp(SwapColorOld, SwapColorNew, t));
        }

        #endregion
    }
}
