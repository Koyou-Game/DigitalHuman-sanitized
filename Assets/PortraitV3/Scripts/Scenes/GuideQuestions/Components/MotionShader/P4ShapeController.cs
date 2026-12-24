using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P4ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheDefaults();

        #endregion

        #region P4ShapeController

        private static readonly int UnderscoreId = Shader.PropertyToID("_");
        private static readonly int GradienNoise = Shader.PropertyToID("_GradienNoise");
        private static readonly int Voronoi = Shader.PropertyToID("_Voronoi");
        private static readonly int FloatProp = Shader.PropertyToID("_Float");
        private static readonly int Underscore2 = Shader.PropertyToID("__2");
        private static readonly int Underscore4 = Shader.PropertyToID("__4");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int SpeedId = Shader.PropertyToID("_Speed");

        private static readonly int VfxSwirls = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxHalf = Shader.PropertyToID("HalfCirclesSize");
        private static readonly int VfxParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int VfxParticlesRate = Shader.PropertyToID("ParticlesRate");
        private static readonly int VfxColor = Shader.PropertyToID("Color");
        private static readonly int VfxColor02 = Shader.PropertyToID("Color02");
        private static readonly int VfxParticlesTexture = Shader.PropertyToID("ParticlesTexture");

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect childVisualEffect;
        [Tooltip("+4 子 VFX 粒子贴图（cf0d9480 场景覆盖）。")]
        [SerializeField] private Texture2D childParticlesTexturePlus4;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _baseFloat = 0.01f;
        private float _baseSmooth = 0.5f;

        private const float UnderscoreOld = 1.86f;
        private const float UnderscoreNew = 18.26f;
        private const float GradienNoiseOld = 0.71f;
        private const float GradienNoiseNew = 3.19f;
        private const float VoronoiOld = -3.73f;
        private const float VoronoiNew = 1.95f;
        private const float Underscore2Old = 0.73f;
        private const float Underscore2New = 6.07f;
        private const float Underscore4Old = 0.16f;
        private const float Underscore4New = 1.55f;

        private static readonly Color MainColorOld = new Color(0.9764706f, 0.3136146f, 0.05882355f, 1f);
        private static readonly Color MainColorNew = new Color(0.9764706f, 0.05882355f, 0.14746656f, 1f);
        private static readonly Vector4 SpeedOld = new Vector4(0f, 0.29f, 0f, 0f);
        private static readonly Vector4 SpeedNew = new Vector4(0.3f, 0.06f, 0f, 0f);

        // 子 VFX Color：附图 HDR RGB(191,68,56)、Intensity 1.3139 → 线性 sRGB × 2^Intensity
        private static readonly Vector4 VfxColor0Old = new Vector4(1.2952612f, 0.14371164f, 0.09831696f, 1f);
        private static readonly Vector4 VfxColor0New = new Vector4(2.192955f, 0f, 0.037129045f, 1f);
        private static readonly Vector4 VfxColor1Old = new Vector4(4.688002109527588f, 0.23073433339595796f, 0f, 1f);
        private static readonly Vector4 VfxColor1New = new Vector4(4.688002f, 0f, 0.5272357f, 1f);

        private const float VfxParticlesRateOld = 10f;
        private const float VfxParticlesRateNew = 47.22f;
        private const float VfxParticlesSizeOld = 0.61f;
        private const float VfxParticlesSizeNew = 0.4f;

        private void CacheDefaults()
        {
            if (_cached || meshRenderer == null) return;
            var m = meshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(FloatProp)) _baseFloat = m.GetFloat(FloatProp);
            if (m.HasProperty(SmoothnessId)) _baseSmooth = m.GetFloat(SmoothnessId);
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetFloat(UnderscoreId, Mathf.Lerp(UnderscoreOld, UnderscoreNew, t));
                _mpb.SetFloat(GradienNoise, Mathf.Lerp(GradienNoiseOld, GradienNoiseNew, t));
                _mpb.SetFloat(Voronoi, Mathf.Lerp(VoronoiOld, VoronoiNew, t));
                _mpb.SetFloat(FloatProp, _baseFloat);
                _mpb.SetFloat(Underscore2, Mathf.Lerp(Underscore2Old, Underscore2New, t));
                _mpb.SetFloat(Underscore4, Mathf.Lerp(Underscore4Old, Underscore4New, t));
                _mpb.SetColor(ColorId, Color.Lerp(MainColorOld, MainColorNew, t));
                _mpb.SetVector(SpeedId, Vector4.Lerp(SpeedOld, SpeedNew, t));
                _mpb.SetFloat(SmoothnessId, Mathf.Lerp(0.18f, Mathf.Min(0.92f, _baseSmooth + 0.28f), t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (childVisualEffect != null)
            {
                childVisualEffect.SetFloat(VfxSwirls, 0f);
                childVisualEffect.SetFloat(VfxHalf, 0f);
                childVisualEffect.SetFloat(VfxParticlesSize, Mathf.Lerp(VfxParticlesSizeOld, VfxParticlesSizeNew, t));
                childVisualEffect.SetFloat(VfxParticlesRate, Mathf.Lerp(VfxParticlesRateOld, VfxParticlesRateNew, t));
                childVisualEffect.SetVector4(VfxColor, Vector4.Lerp(VfxColor0Old, VfxColor0New, t));
                childVisualEffect.SetVector4(VfxColor02, Vector4.Lerp(VfxColor1Old, VfxColor1New, t));
                if (childParticlesTexturePlus4 != null && t >= 1f - 1e-4f)
                    childVisualEffect.SetTexture(VfxParticlesTexture, childParticlesTexturePlus4);
            }
        }

        #endregion
    }
}
