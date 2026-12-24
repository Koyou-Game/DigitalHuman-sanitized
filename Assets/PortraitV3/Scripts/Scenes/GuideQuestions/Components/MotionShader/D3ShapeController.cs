using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// D3「d3 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>d734e704^</c>，<c>ChangeValue(4)</c> 对齐 <c>d734e704</c>（中间档线性插值）。
    /// 依据 <c>D3.mat</c>、<c>D3-inner.mat</c> 与 <c>GuideQuestions.unity</c>（D3 VFX）在提交中的 diff。
    /// </summary>
    public class D3ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheOuterDefaults();
            CacheInnerDefaults();
        }

        #endregion

        #region D3ShapeController

        private static readonly int BorderPowerId = Shader.PropertyToID("_BorderPower");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int SurfaceMovementSpeedId = Shader.PropertyToID("_SurfaceMovementSpeed");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderColorId = Shader.PropertyToID("_BorderColor");
        private static readonly int TextColorId = Shader.PropertyToID("_textColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
        private static readonly int OuterBaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int OuterColorId = Shader.PropertyToID("_Color");

        private static readonly int InnerBaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int InnerColorId = Shader.PropertyToID("_Color");
        private static readonly int InnerEmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly int VfxCircleSize = Shader.PropertyToID("CircleSize");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int VfxBeamDarkSize = Shader.PropertyToID("BeamDarkSize");
        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxParticlesSpawnRate = Shader.PropertyToID("ParticlesSpawnRate");
        private static readonly int VfxNoiseParticlesSize = Shader.PropertyToID("NoiseParticlesSize");
        private static readonly int VfxParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int VfxNoiseParticlesColor = Shader.PropertyToID("NoiseParticlesColor");
        private static readonly int VfxNoiseParticlesSpawnRate = Shader.PropertyToID("NoiseParticlesSpawnRate");
        private static readonly int VfxParticleMotionIntensity = Shader.PropertyToID("\u7C92\u5B50\u8FD0\u52A8\u5F3A\u5EA6");
        private static readonly int VfxColor = Shader.PropertyToID("Color");
        private static readonly int VfxColor02 = Shader.PropertyToID("Color02");

        private const float StyleBorderPowerOld = 0.66f;
        private const float StyleBorderPowerNew = 0.58f;

        private const float StyleBorderSizeOld = 2.45f;
        private const float StyleBorderSizeNew = 1.17f;

        private const float StyleDistortionSpeedOld = 0.83f;
        private const float StyleDistortionSpeedNew = 0.45f;

        private const float StyleNoiseScaleOld = 0.12f;
        private const float StyleNoiseScaleNew = 0.62f;

        private const float StyleOutNoiseShapeOld = 0.72f;
        private const float StyleOutNoiseShapeNew = 3.46f;

        private const float StyleSurfaceMovementSpeedOld = 0.016f;
        private const float StyleSurfaceMovementSpeedNew = 0.99f;

        private const float StyleScrollSpeedOld = 0.006f;
        private const float StyleScrollSpeedNew = 1.39f;

        private static readonly Color StyleBorderColorOld = new Color(0.2013171f, 0.21816179f, 0.735849f, 0f);
        private static readonly Color StyleBorderColorNew = new Color(0.8616352f, 0.08941488f, 0.48655665f, 0f);

        private static readonly Color StyleTextColorOld = new Color(0.17722417f, 0.10196077f, 0.48235294f, 0.47058824f);
        private static readonly Color StyleTextColorNew = new Color(0.354f, 0.07482926f, 0.3194635f, 0.47058824f);

        private static readonly Color StyleInnerBaseOld = new Color(0.13818665f, 0.33110607f, 0.8616352f, 1f);
        private static readonly Color StyleInnerBaseNew = new Color(0.8627451f, 0.13725488f, 0.833052f, 1f);

        private static readonly Color StyleInnerColorOld = new Color(0.1381866f, 0.33110604f, 0.8616352f, 1f);
        private static readonly Color StyleInnerColorNew = new Color(0.8627451f, 0.13725483f, 0.8330519f, 1f);

        private static readonly Color StyleInnerEmissionOld = new Color(0.11124943f, 0.12246468f, 0.78616345f, 1f);
        private static readonly Color StyleInnerEmissionNew = new Color(0.836478f, 0.04997808f, 0.5194909f, 1f);

        private const float VfxCircleSizeScene = 0.33f;
        private const float VfxBeamSizePrefab = 0f;
        private const float VfxBeamDarkSizePrefab = 0f;
        private const float VfxSwirlsSizeScene = 0.15f;
        private const float VfxParticlesSpawnRateScene = 0.13f;
        // private const float VfxNoiseParticlesSizeOld = 0.71f;
        private const float VfxNoiseParticlesSizeOld = 0.14f;
        private const float VfxNoiseParticlesSizeNew = 0.14f;
        private const float VfxParticlesSizeScene = 1.23f;
        private const float VfxParticleMotionIntensityOld = 0.16f;
        private const float VfxParticleMotionIntensityNew = 4.24f;

        private const int VfxNoiseParticlesSpawnRateOld = 3;
        private const int VfxNoiseParticlesSpawnRateNew = 2460;

        private static readonly Vector4 VfxNoiseParticlesColorOld = new Vector4(5.7980714f, 10.936889f, 12.542769f, 1f);
        private static readonly Vector4 VfxNoiseParticlesColorNew = new Vector4(15.376446f, 3.3363967f, 9.724325f, 1f);

        private static readonly Vector4 VfxColorScene = new Vector4(0.2789661f, 0.38377103f, 0.009247495f, 1f);
        private static readonly Vector4 VfxColor02Scene = new Vector4(2.8600664f, 0.086233154f, 0.21558289f, 1f);

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private MeshRenderer innerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private MaterialPropertyBlock _innerMpb;

        private bool _outerCached;
        private float _outerSmooth = 0.5f;
        private float _outerMetallic = 0f;
        private Color _outerBase = Color.white;
        private Color _outerMain = Color.white;

        private bool _innerCached;
        private float _innerSmooth = 0.609f;

        private void CacheOuterDefaults()
        {
            if (_outerCached || outerMeshRenderer == null)
                return;
            var m = outerMeshRenderer.sharedMaterial;
            if (m == null)
                return;
            if (m.HasProperty(SmoothnessId))
                _outerSmooth = m.GetFloat(SmoothnessId);
            if (m.HasProperty(MetallicId))
                _outerMetallic = m.GetFloat(MetallicId);
            if (m.HasProperty(OuterBaseColorId))
                _outerBase = m.GetColor(OuterBaseColorId);
            if (m.HasProperty(OuterColorId))
                _outerMain = m.GetColor(OuterColorId);
            _outerCached = true;
        }

        private void CacheInnerDefaults()
        {
            if (_innerCached || innerMeshRenderer == null)
                return;
            var m = innerMeshRenderer.sharedMaterial;
            if (m == null)
                return;
            if (m.HasProperty(SmoothnessId))
                _innerSmooth = m.GetFloat(SmoothnessId);
            _innerCached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (outerMeshRenderer != null)
            {
                CacheOuterDefaults();
                _outerMpb ??= new MaterialPropertyBlock();
                outerMeshRenderer.GetPropertyBlock(_outerMpb);
                _outerMpb.SetFloat(BorderPowerId, Mathf.Lerp(StyleBorderPowerOld, StyleBorderPowerNew, t));
                _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(StyleBorderSizeOld, StyleBorderSizeNew, t));
                _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(StyleDistortionSpeedOld, StyleDistortionSpeedNew, t));
                _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(StyleNoiseScaleOld, StyleNoiseScaleNew, t));
                _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(StyleOutNoiseShapeOld, StyleOutNoiseShapeNew, t));
                _outerMpb.SetFloat(SurfaceMovementSpeedId, Mathf.Lerp(StyleSurfaceMovementSpeedOld, StyleSurfaceMovementSpeedNew, t));
                _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(StyleScrollSpeedOld, StyleScrollSpeedNew, t));
                _outerMpb.SetColor(BorderColorId, Color.Lerp(StyleBorderColorOld, StyleBorderColorNew, t));
                _outerMpb.SetColor(TextColorId, Color.Lerp(StyleTextColorOld, StyleTextColorNew, t));
                _outerMpb.SetFloat(SmoothnessId, _outerSmooth);
                _outerMpb.SetFloat(MetallicId, _outerMetallic);
                _outerMpb.SetColor(OuterBaseColorId, _outerBase);
                _outerMpb.SetColor(OuterColorId, _outerMain);
                outerMeshRenderer.SetPropertyBlock(_outerMpb);
            }

            if (innerMeshRenderer != null)
            {
                CacheInnerDefaults();
                _innerMpb ??= new MaterialPropertyBlock();
                innerMeshRenderer.GetPropertyBlock(_innerMpb);
                _innerMpb.SetColor(InnerBaseColorId, Color.Lerp(StyleInnerBaseOld, StyleInnerBaseNew, t));
                _innerMpb.SetColor(InnerColorId, Color.Lerp(StyleInnerColorOld, StyleInnerColorNew, t));
                _innerMpb.SetColor(InnerEmissionColorId, Color.Lerp(StyleInnerEmissionOld, StyleInnerEmissionNew, t));
                _innerMpb.SetFloat(SmoothnessId, _innerSmooth);
                innerMeshRenderer.SetPropertyBlock(_innerMpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxCircleSize, VfxCircleSizeScene);
                visualEffect.SetFloat(VfxBeamSize, VfxBeamSizePrefab);
                visualEffect.SetFloat(VfxBeamDarkSize, VfxBeamDarkSizePrefab);
                visualEffect.SetFloat(VfxSwirlsSize, VfxSwirlsSizeScene);
                visualEffect.SetFloat(VfxParticlesSpawnRate, VfxParticlesSpawnRateScene);
                visualEffect.SetFloat(VfxNoiseParticlesSize, Mathf.Lerp(VfxNoiseParticlesSizeOld, VfxNoiseParticlesSizeNew, t));
                visualEffect.SetFloat(VfxParticlesSize, VfxParticlesSizeScene);
                visualEffect.SetFloat(VfxParticleMotionIntensity, Mathf.Lerp(VfxParticleMotionIntensityOld, VfxParticleMotionIntensityNew, t));
                visualEffect.SetInt(VfxNoiseParticlesSpawnRate, Mathf.RoundToInt(Mathf.Lerp(VfxNoiseParticlesSpawnRateOld, VfxNoiseParticlesSpawnRateNew, t)));
                visualEffect.SetVector4(VfxNoiseParticlesColor, Vector4.Lerp(VfxNoiseParticlesColorOld, VfxNoiseParticlesColorNew, t));
                visualEffect.SetVector4(VfxColor, VfxColorScene);
                visualEffect.SetVector4(VfxColor02, VfxColor02Scene);
            }
        }

        #endregion
    }
}
