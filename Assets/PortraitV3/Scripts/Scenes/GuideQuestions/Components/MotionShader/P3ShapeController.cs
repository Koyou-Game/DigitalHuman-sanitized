using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P3ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            EnsureP3StaticGradients();
        }

        private void OnEnable()
        {
            if (visualEffect != null && visualEffect.HasFloat(MiddleRing))
                _middleRingBase = visualEffect.GetFloat(MiddleRing);
            if (float.IsNaN(_middleRingBase))
                _middleRingBase = 1.24f;

            ApplyP3ColorGradient(_sliderT);
        }

        private void LateUpdate()
        {
            if (visualEffect == null)
                return;

            float breathe = 1f + idlePulseAmplitude * Mathf.Sin(Time.time * (Mathf.PI * 2f * idlePulseFrequency));
            visualEffect.SetFloat(F1, Mathf.Lerp(VfxF1Old, VfxF1New, _sliderT) * breathe);
            // visualEffect.SetFloat(Sz, Mathf.Lerp(VfxSzOld, VfxSzNew, _sliderT) * breathe);
            visualEffect.SetFloat(F2, Mathf.Lerp(VfxF2Old, VfxF2New, _sliderT) * breathe);
            if (visualEffect.HasFloat(SpeedInOut))
                visualEffect.SetFloat(SpeedInOut, Mathf.Lerp(VfxSpeedInOutAtMinus4, VfxSpeedInOutAtPlus4, _sliderT));

            float beamBreathe = 1f + beamMiddlePulseAmplitude * Mathf.Sin(Time.time * (Mathf.PI * 2f * idlePulseFrequency * 0.87f));
            visualEffect.SetFloat(MiddleRing, _middleRingBase * beamBreathe);
        }

        #endregion

        #region P3ShapeController

        private static readonly int F1 = Shader.PropertyToID("New float 1");
        private static readonly int Sz = Shader.PropertyToID("Size");
        private static readonly int F2 = Shader.PropertyToID("New float 2");
        /// <summary>P3.vfx 黑板上暴露、驱动 beam 圆底 Set Size 链路的 float（名称与资源一致）。</summary>
        private static readonly int MiddleRing = Shader.PropertyToID("\u4E2D\u95F4\u56ED");
        private static readonly int VfxColorGradient = Shader.PropertyToID("ColorGradient");
        /// <summary>P3.vfx 黑板上「内球颜色」；与 <see cref="VfxColorGradient"/> 同插值：<c>t=0</c> 为 −4 侧、<c>t=1</c> 为 +4 侧。</summary>
        private static readonly int VfxInnerSphereColor = Shader.PropertyToID("\u5185\u7403\u989C\u8272");
        /// <summary>P3.vfx 黑板上「速度与向内向外」，与 Conform to Sphere 等链路一致。</summary>
        private static readonly int SpeedInOut = Shader.PropertyToID("\u901F\u5EA6\u4E0E\u5411\u5185\u5411\u5916");

        /// <summary>与提交极点对齐：t=0 为 −4 侧、t=1 为 +4 侧；Old/New 数值对调以实现滑条方向取反。</summary>
        private const float VfxF1Old = 2.35f;
        private const float VfxF1New = 0.85f;
        private const float VfxSzOld = 2.05f;
        private const float VfxSzNew = 0.95f;
        private const float VfxF2Old = 3.45f;
        private const float VfxF2New = 1.35f;
        /// <summary>滑块 value=-4（t=0）时写入 VFX 的值。</summary>
        private const float VfxSpeedInOutAtMinus4 = 20f;
        /// <summary>滑块 value=+4（t=1）时写入 VFX 的值。</summary>
        private const float VfxSpeedInOutAtPlus4 = -25f;

        [SerializeField] private VisualEffect visualEffect;
        [Tooltip("滑条档位对应的插值系数，由 ChangeValue 更新；LateUpdate 在此基础上叠加快照呼吸动画。")]
        [SerializeField, Range(0f, 0.2f)] private float idlePulseAmplitude = 0.06f;
        [SerializeField, Min(0.05f)] private float idlePulseFrequency = 1.15f;
        [Tooltip("仅用于 beam「中间园」：在资源默认值上的额外起伏倍率。")]
        [SerializeField, Range(0f, 0.25f)] private float beamMiddlePulseAmplitude = 0.1f;

        private float _sliderT;
        private float _middleRingBase = float.NaN;

        /// <summary>附图 1：<c>value == -4</c> 极点（洋红 → 珊瑚）。</summary>
        private static Gradient _p3GradientMinus4;

        /// <summary>附图 2：<c>value == 4</c> 极点（青 / 黄绿 / 蓝 / 黄 多段）。</summary>
        private static Gradient _p3GradientPlus4;

        private Gradient _p3ColorGradientRuntime;

        private static void EnsureP3StaticGradients()
        {
            if (_p3GradientMinus4 != null)
                return;

            // 附图 1：#BC006F → #FF4B4B
            var magenta = new Color(188f / 255f, 0f, 111f / 255f, 1f);
            var coral = new Color(1f, 75f / 255f, 75f / 255f, 1f);
            _p3GradientMinus4 = new Gradient();
            _p3GradientMinus4.mode = GradientMode.Blend;
            _p3GradientMinus4.SetKeys(
                new[] { new GradientColorKey(magenta, 0f), new GradientColorKey(coral, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

            // 附图 2：与编辑器多段渐变一致（0% 青、~35% 黄绿、~38% 亮蓝、~50% 青、~78%→100% 黄）
            var cyan = new Color(0f, 229f / 255f, 1f, 1f);
            var lime = new Color(0.45f, 1f, 0.2f, 1f);
            var brightBlue = new Color(0.1f, 0.35f, 1f, 1f);
            var yellow = new Color(1f, 1f, 0.1f, 1f);
            _p3GradientPlus4 = new Gradient();
            _p3GradientPlus4.mode = GradientMode.Blend;
            _p3GradientPlus4.SetKeys(
                new[]
                {
                    new GradientColorKey(cyan, 0f),
                    new GradientColorKey(lime, 0.35f),
                    new GradientColorKey(brightBlue, 0.38f),
                    new GradientColorKey(cyan, 0.5f),
                    new GradientColorKey(yellow, 0.78f),
                    new GradientColorKey(yellow, 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        }

        private void ApplyP3ColorGradient(float t)
        {
            if (visualEffect == null)
                return;

            EnsureP3StaticGradients();
            if (_p3ColorGradientRuntime == null)
                _p3ColorGradientRuntime = new Gradient();
            GuideQuestionsVfxGradientBlend.BlendInto(_p3ColorGradientRuntime, _p3GradientMinus4, _p3GradientPlus4, t);
            visualEffect.SetGradient(VfxColorGradient, _p3ColorGradientRuntime);
            if (visualEffect.HasGradient(VfxInnerSphereColor))
                visualEffect.SetGradient(VfxInnerSphereColor, _p3ColorGradientRuntime);
        }

        public override void ChangeValue(int value)
        {
            _sliderT = GuideQuestionsShapeInterpolation.NormalizedT(value);
            ApplyP3ColorGradient(_sliderT);
        }

        #endregion
    }
}
