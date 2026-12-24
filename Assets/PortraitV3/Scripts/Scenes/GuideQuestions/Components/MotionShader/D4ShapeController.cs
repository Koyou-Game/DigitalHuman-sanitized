using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// D4「d4 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>4a02911e^</c>，<c>ChangeValue(4)</c> 对齐 <c>4a02911e</c>（中间档线性插值）。
    /// 依据 <c>GuideQuestions.unity</c> 中 D4 VFX（<c>8998516863449527638</c>）的 diff；渐变 <c>Color</c> 用 <see cref="GuideQuestionsVfxGradientBlend"/> 写入持久 <see cref="Gradient"/>。
    /// </summary>
    public class D4ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            EnsureD4ColorGradients();
            _colorGradientRuntime ??= new Gradient();
        }

        #endregion

        #region D4ShapeController

        private static readonly int BeamIntensityPropertyId = Shader.PropertyToID("BeamIntensity");
        private static readonly int BeamSizePropertyId = Shader.PropertyToID("BeamSize");
        private static readonly int WaveFrequencyPropertyId = Shader.PropertyToID("WaveFrequency");
        private static readonly int MaxSizePropertyId = Shader.PropertyToID("MaxSize");
        private static readonly int SpawnRatePropertyId = Shader.PropertyToID("SpawnRate");
        private static readonly int SphereRadiusPropertyId = Shader.PropertyToID("SphereRadius");
        private static readonly int MinSizePropertyId = Shader.PropertyToID("MinSize");
        private static readonly int WaveIntensityPropertyId = Shader.PropertyToID("WaveIntensity");
        private static readonly int ColorGradientPropertyId = Shader.PropertyToID("Color");

        private const float BeamIntensityScene = 20.2f;

        private const float BeamSizeOld = 0.82f;
        private const float BeamSizeNew = 0.45f;

        private const float WaveFrequencyPrefab = 2.24f;

        private const float MaxSizeOld = 0.8f;
        private const float MaxSizeNew = -0.4f;

        private const float SpawnRateOld = 200f;
        private const float SpawnRateNew = 100f;

        private const float SphereRadiusScene = 1.41f;

        private const float MinSizeOld = 0.08f;
        private const float MinSizeNew = 0.001f;

        private static readonly Vector2 WaveIntensityScene = new Vector2(4.53f, 11.61f);

        private static Gradient _colorGradientOld;
        private static Gradient _colorGradientNew;

        private Gradient _colorGradientRuntime;

        [SerializeField] private VisualEffect visualEffect;

        private static void EnsureD4ColorGradients()
        {
            if (_colorGradientOld != null)
                return;

            _colorGradientOld = new Gradient { mode = GradientMode.Blend };
            _colorGradientOld.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1.7649077f, 0.18307407f, 0.16095053f, 1f), 0f),
                    new GradientColorKey(new Color(48.408894f, 4.721198f, 4.1101813f, 1f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

            _colorGradientNew = new Gradient { mode = GradientMode.Blend };
            _colorGradientNew.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.011550443f, 0.023100886f, 0.11319434f, 1f), 0f),
                    new GradientColorKey(new Color(0.11088421f, 0.41185564f, 2.3919308f, 1f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);
            if (visualEffect == null)
                return;

            visualEffect.SetFloat(BeamIntensityPropertyId, BeamIntensityScene);
            visualEffect.SetFloat(BeamSizePropertyId, Mathf.Lerp(BeamSizeOld, BeamSizeNew, t));
            visualEffect.SetFloat(WaveFrequencyPropertyId, WaveFrequencyPrefab);
            visualEffect.SetFloat(MaxSizePropertyId, Mathf.Lerp(MaxSizeOld, MaxSizeNew, t));
            visualEffect.SetFloat(SpawnRatePropertyId, Mathf.Lerp(SpawnRateOld, SpawnRateNew, t));
            visualEffect.SetFloat(SphereRadiusPropertyId, SphereRadiusScene);
            visualEffect.SetFloat(MinSizePropertyId, Mathf.Lerp(MinSizeOld, MinSizeNew, t));
            visualEffect.SetVector2(WaveIntensityPropertyId, WaveIntensityScene);

            EnsureD4ColorGradients();
            GuideQuestionsVfxGradientBlend.BlendInto(_colorGradientRuntime, _colorGradientOld, _colorGradientNew, t);
            visualEffect.SetGradient(ColorGradientPropertyId, _colorGradientRuntime);
        }

        #endregion
    }
}
