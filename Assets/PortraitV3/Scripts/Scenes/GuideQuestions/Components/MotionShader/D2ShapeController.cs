using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// D2「d2 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>b83d2084^</c>，<c>ChangeValue(4)</c> 对齐 <c>b83d2084</c>（中间档线性插值）。
    /// 提交仅改 <c>GuideQuestions.unity</c> 中 D2 VFX 的 <c>Color</c>（含新增 <c>w</c>）与「圆圈向内或向外」动画曲线关键帧；场景 float 覆盖与提交前一致，固定为合并值。
    /// </summary>
    public class D2ShapeController : BaseShapeController
    {
        #region D2ShapeController

        private static readonly int BeamSizePropertyId = Shader.PropertyToID("BeamSize");
        private static readonly int TrailsSizePropertyId = Shader.PropertyToID("TrailsSize");
        private static readonly int TrailsLifetimePropertyId = Shader.PropertyToID("TrailsLifetime");
        private static readonly int TrailsTurbulencePropertyId = Shader.PropertyToID("TrailsTurbulence");
        private static readonly int SmokeSizePropertyId = Shader.PropertyToID("SmokeSize");
        private static readonly int TrailsFrequencyPropertyId = Shader.PropertyToID("TrailsFrequency");
        private static readonly int SpawnRatePropertyId = Shader.PropertyToID("SpawnRate");
        private static readonly int CirclesSizePropertyId = Shader.PropertyToID("CirclesSize");
        private static readonly int CirclesSpawnRatePropertyId = Shader.PropertyToID("CirclesSpawnRate");
        private static readonly int CirclesLifetimePropertyId = Shader.PropertyToID("CirclesLifetime");
        private static readonly int ColorPropertyId = Shader.PropertyToID("Color");

        /// <summary>VFX 暴露名「圆圈向内或向外」。</summary>
        private static readonly int CircleInOutCurvePropertyId = Shader.PropertyToID("\u5706\u5708\u5411\u5185\u6216\u5411\u5916");

        private const float BeamSizeScene = 0.87f;
        private const float TrailsSizeScene = 0.1f;
        private const float TrailsLifetimePrefab = 0.38f;
        private const float TrailsTurbulencePrefab = 0.26f;
        private const float SmokeSizePrefab = 0f;
        private const float TrailsFrequencyScene = 12.59f;
        private const float SpawnRatePrefab = 25.08f;
        private const float CirclesSizePrefab = 5f;
        private const float CirclesSpawnRatePrefab = 4.59f;
        private const float CirclesLifetimePrefab = 1.46f;

        private static readonly Vector4 ColorOld = new Vector4(0.35195544f, 0.39690283f, 0.12451853f, 1f);
        private static readonly Vector4 ColorNew = new Vector4(0.038945906f, 0.13114163f, 0.31755924f, 0.34117648f);

        private const float CurveKey0TimeOld = -0.5063057f;
        private const float CurveKey0TimeNew = -0.50276566f;
        private const float CurveKey0ValueOld = -0.00017905235f;
        private const float CurveKey0ValueNew = 0.7048991f;
        private const float CurveKey0Tangent = -0.18797024f;
        private const float CurveKey0OutWeight = 0.35600883f;

        private const float CurveKey1TimeOld = 1.1718343f;
        private const float CurveKey1TimeNew = 1.4685873f;
        private const float CurveKey1ValueOld = 0.63286984f;
        private const float CurveKey1ValueNew = 0.0017205477f;
        private const float CurveKey1Tangent = -0.8785798f;

        [SerializeField] private VisualEffect visualEffect;

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamSizePropertyId, BeamSizeScene);
            visualEffect.SetFloat(TrailsSizePropertyId, TrailsSizeScene);
            visualEffect.SetFloat(TrailsLifetimePropertyId, TrailsLifetimePrefab);
            visualEffect.SetFloat(TrailsTurbulencePropertyId, TrailsTurbulencePrefab);
            visualEffect.SetFloat(SmokeSizePropertyId, SmokeSizePrefab);
            visualEffect.SetFloat(TrailsFrequencyPropertyId, TrailsFrequencyScene);
            visualEffect.SetFloat(SpawnRatePropertyId, SpawnRatePrefab);
            visualEffect.SetFloat(CirclesSizePropertyId, CirclesSizePrefab);
            visualEffect.SetFloat(CirclesSpawnRatePropertyId, CirclesSpawnRatePrefab);
            visualEffect.SetFloat(CirclesLifetimePropertyId, CirclesLifetimePrefab);

            visualEffect.SetVector4(ColorPropertyId, Vector4.Lerp(ColorOld, ColorNew, t));

            var k0 = new Keyframe(
                Mathf.Lerp(CurveKey0TimeOld, CurveKey0TimeNew, t),
                Mathf.Lerp(CurveKey0ValueOld, CurveKey0ValueNew, t),
                CurveKey0Tangent,
                CurveKey0Tangent,
                0f,
                CurveKey0OutWeight);
            var k1 = new Keyframe(
                Mathf.Lerp(CurveKey1TimeOld, CurveKey1TimeNew, t),
                Mathf.Lerp(CurveKey1ValueOld, CurveKey1ValueNew, t),
                CurveKey1Tangent,
                CurveKey1Tangent);
            var curve = new AnimationCurve(k0, k1)
            {
                preWrapMode = WrapMode.Loop,
                postWrapMode = WrapMode.Loop,
            };
            visualEffect.SetAnimationCurve(CircleInOutCurvePropertyId, curve);
        }

        #endregion
    }
}
