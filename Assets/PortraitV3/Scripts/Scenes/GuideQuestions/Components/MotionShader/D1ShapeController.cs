using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// D1「d1 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>ece07f7f^</c>，<c>ChangeValue(4)</c> 对齐 <c>ece07f7f</c> 在 <c>GuideQuestions.unity</c> 中对 D1 VFX 的覆盖（中间档线性插值）。
    /// <c>ParticlesRate</c> 提交前后均为 <c>0.44</c>；提交前未覆盖 <c>ParticlesSize</c>（索引 3）→ Old 用 <c>D1.prefab</c> 的 <c>0.18</c>。
    /// </summary>
    public class D1ShapeController : BaseShapeController
    {
        #region D1ShapeController

        private static readonly int ParticlesRatePropertyId = Shader.PropertyToID("ParticlesRate");
        private static readonly int BeamDarkSizePropertyId = Shader.PropertyToID("BeamDarkSize");
        private static readonly int CircleSizePropertyId = Shader.PropertyToID("CircleSize");
        private static readonly int ParticlesSizePropertyId = Shader.PropertyToID("ParticlesSize");
        private static readonly int BeamSizePropertyId = Shader.PropertyToID("BeamSize");
        private static readonly int SwirlSizePropertyId = Shader.PropertyToID("SwirlSize");
        private static readonly int ColorPropertyId = Shader.PropertyToID("Color");
        private static readonly int Color02PropertyId = Shader.PropertyToID("Color02");

        /// <summary>VFX 暴露名「中间圈颜色」。</summary>
        private static readonly int MiddleCircleColorPropertyId = Shader.PropertyToID("\u4E2D\u95F4\u5708\u989C\u8272");

        private const float ParticlesRateScene = 0.44f;

        private const float BeamDarkSizeOld = -4.97f;
        private const float BeamDarkSizeNew = 5.88f;

        private const float CircleSizeOld = 3.57f;
        private const float CircleSizeNew = 0.11f;

        private const float ParticlesSizeOld = 0.18f;
        private const float ParticlesSizeNew = 0.66f;

        private const float BeamSizeOld = 7.26f;
        private const float BeamSizeNew = 5.88f;

        private const float SwirlSizeOld = 0.85f;
        private const float SwirlSizeNew = 0.41f;

        private static readonly Vector4 Color02Old = new Vector4(0.16670522f, 0.54001415f, 0.93004024f, 1f);
        private static readonly Vector4 Color02New = new Vector4(0.39831161f, 0.7484276f, 0.26595065f, 1f);

        private static readonly Vector4 ColorOld = new Vector4(0f, 0.28410113f, 1.846656f, 1f);
        private static readonly Vector4 ColorNew = new Vector4(0.3195023f, 0.59748423f, 0.11461165f, 1f);

        private static readonly Vector4 MiddleCircleColorOld = new Vector4(0.09433951f, 0.12624928f, 0.66666657f, 1f);
        private static readonly Vector4 MiddleCircleColorNew = new Vector4(0.37708592f, 0.9882353f, 0.109803915f, 1f);

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(ParticlesRatePropertyId, ParticlesRateScene);
            visualEffect.SetFloat(BeamDarkSizePropertyId, Mathf.Lerp(BeamDarkSizeOld, BeamDarkSizeNew, t));
            visualEffect.SetFloat(CircleSizePropertyId, Mathf.Lerp(CircleSizeOld, CircleSizeNew, t));
            visualEffect.SetFloat(ParticlesSizePropertyId, Mathf.Lerp(ParticlesSizeOld, ParticlesSizeNew, t));
            visualEffect.SetFloat(BeamSizePropertyId, Mathf.Lerp(BeamSizeOld, BeamSizeNew, t));
            visualEffect.SetFloat(SwirlSizePropertyId, Mathf.Lerp(SwirlSizeOld, SwirlSizeNew, t));

            visualEffect.SetVector4(Color02PropertyId, Vector4.Lerp(Color02Old, Color02New, t));
            visualEffect.SetVector4(ColorPropertyId, Vector4.Lerp(ColorOld, ColorNew, t));
            visualEffect.SetVector4(MiddleCircleColorPropertyId, Vector4.Lerp(MiddleCircleColorOld, MiddleCircleColorNew, t));
        }

        #endregion
    }
}
