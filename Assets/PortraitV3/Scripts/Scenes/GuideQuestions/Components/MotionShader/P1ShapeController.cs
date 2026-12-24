using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P1ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheMeshDefaults();
            EnsureWhiteFallback();
        }

        #endregion

        #region P1ShapeController

        private static readonly int UnderscoreId = Shader.PropertyToID("_");
        private static readonly int FloatId = Shader.PropertyToID("_Float");
        private static readonly int VertexOffsetId = Shader.PropertyToID("_VertexOffset");
        private static readonly int Underscore1Id = Shader.PropertyToID("__1");
        private static readonly int BorderColorId = Shader.PropertyToID("_BorderColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int ScanlineSpeedId = Shader.PropertyToID("_scanlinspeed");

        private static readonly int VfxParticlesRate = Shader.PropertyToID("ParticlesRate");
        private static readonly int VfxParticlesSize = Shader.PropertyToID("ParticlesSize");
        private static readonly int VfxSwirlsSize = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxHalfCirclesSize = Shader.PropertyToID("HalfCirclesSize");
        private static readonly int VfxBeamSize = Shader.PropertyToID("BeamSize");
        private static readonly int VfxBeamDarkSize = Shader.PropertyToID("BeamDarkSize");
        private static readonly int VfxColor = Shader.PropertyToID("Color");
        private static readonly int VfxColor02 = Shader.PropertyToID("Color02");
        private static readonly int VfxParticlesTexture = Shader.PropertyToID("ParticlesTexture");
        private static readonly int VfxParticleGradient = Shader.PropertyToID("\u7C92\u5B50\u989C\u8272");

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;
        [Tooltip("+4 极点粒子贴图（cf0d9480 场景：VFX专用粒子）。−4 为内置白贴或下方可选覆盖。")]
        [SerializeField] private Texture2D particlesTexturePlus4;

        private MaterialPropertyBlock _outerMpb;
        private bool _meshDefaultsCached;
        private Texture2D _white1x1;

        private float _baseOutNoise = 6.24f;
        private float _baseNoiseScale = 0.48f;
        private float _baseScroll = 0.71f;
        private float _baseBorder = 2f;
        private float _baseDistortion = 0.25f;
        private float _baseSmoothness = 0.5f;
        private float _baseMetallic = 0f;

        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");

        private const float StyleUnderscoreOld = 6.96f;
        private const float StyleUnderscoreNew = 0f;
        private const float StyleFloatOld = 0.32f;
        private const float StyleFloatNew = 0.03f;
        private const float StyleVertexOffsetOld = -0.16f;
        private const float StyleVertexOffsetNew = 0f;
        private const float StyleUnderscore1Old = 1.22f;
        private const float StyleUnderscore1New = -0.01f;

        private static readonly Color StyleBorderColorOld = new Color(0.70440245f, 0.07518779f, 0f, 0f);
        private static readonly Color StyleBorderColorNew = new Color(0.61420405f, 1f, 0.37421376f, 0f);
        private static readonly Color StyleMainColorOld = new Color(1f, 0.24705881f, 0.3923451f, 1f);
        private static readonly Color StyleMainColorNew = new Color(0.77896154f, 1f, 0.24705881f, 1f);
        private static readonly Vector4 StyleScanlineOld = new Vector4(0.85f, 0.61f, 0f, 0f);
        private static readonly Vector4 StyleScanlineNew = new Vector4(0.05f, 0.03f, 0f, 0f);

        private const float VfxRateOld = 77.12f;
        private const float VfxRateNew = 10f;
        private const float VfxSizeOld = 3.21f;
        private const float VfxSizeNew = 2.82f;
        private const float VfxSwirlsOld = 0f;
        private const float VfxSwirlsNew = 2.85f;
        private const float VfxHalfOld = 0f;
        private const float VfxHalfNew = 0f;
        private const float VfxBeamOld = 6.28f;
        private const float VfxBeamNew = 6.28f;
        private const float VfxBeamDarkOld = 4.46f;
        private const float VfxBeamDarkNew = 4.46f;
        // private const float VfxSurroundOld = 2.26f;
        private const float VfxSurroundOld = 0.26f;
        private const float VfxSurroundNew = 0.17f;

        private static readonly Vector4 VfxColor0Old = new Vector4(3.552954f, 5.2777147f, 0.116175234f, 1f);
        private static readonly Vector4 VfxColor0New = new Vector4(0.4828242f, 1.7701683f, 0.18535788f, 1f);
        private static readonly Vector4 VfxColor1Old = new Vector4(4.630421f, 0f, 0.024243368f, 1f);
        private static readonly Vector4 VfxColor1New = new Vector4(0.85991246f, 2.3975508f, 0.113091715f, 1f);

        private static Gradient _p1GradientOld;
        private static Gradient _p1GradientNew;

        /// <summary>供 SetGradient 复用，避免临时 Gradient 被 GC 后 VFX 引用失效。</summary>
        private Gradient _p1ParticleGradientRuntime;

        private void EnsureWhiteFallback()
        {
            if (_white1x1 != null)
                return;
            _white1x1 = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            _white1x1.SetPixel(0, 0, Color.white);
            _white1x1.Apply(false, true);
        }

        private static void EnsureP1Gradients()
        {
            if (_p1GradientOld != null)
                return;

            const float inv = 1f / 65535f;
            _p1GradientOld = new Gradient();
            _p1GradientOld.mode = GradientMode.Blend;
            _p1GradientOld.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.04248567f, 0f), 129f * inv),
                    new GradientColorKey(new Color(0.32704395f, 0.056433078f, 0f), 31483f * inv),
                    new GradientColorKey(new Color(0.5411765f, 0f, 0.20107985f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

            _p1GradientNew = new Gradient();
            _p1GradientNew.mode = GradientMode.Blend;
            _p1GradientNew.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0f, 0.99166656f, 1f), 0f),
                    new GradientColorKey(new Color(0.45000005f, 1f, 0f), 21627f * inv),
                    new GradientColorKey(new Color(0f, 0.4333334f, 1f), 24576f * inv),
                    new GradientColorKey(new Color(0f, 0.85000014f, 1f), 32768f * inv),
                    new GradientColorKey(new Color(1f, 0.81166667f, 0f), 49151f * inv),
                    new GradientColorKey(new Color(1f, 0.8000001f, 0f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        }

        private void CacheMeshDefaults()
        {
            if (_meshDefaultsCached || outerMeshRenderer == null)
                return;
            var mat = outerMeshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(OutNoiseShapeId)) _baseOutNoise = mat.GetFloat(OutNoiseShapeId);
            if (mat.HasProperty(NoiseScaleId)) _baseNoiseScale = mat.GetFloat(NoiseScaleId);
            if (mat.HasProperty(ScrollSpeedId)) _baseScroll = mat.GetFloat(ScrollSpeedId);
            if (mat.HasProperty(BorderSizeId)) _baseBorder = mat.GetFloat(BorderSizeId);
            if (mat.HasProperty(DistortionSpeedId)) _baseDistortion = mat.GetFloat(DistortionSpeedId);
            if (mat.HasProperty(SmoothnessId)) _baseSmoothness = mat.GetFloat(SmoothnessId);
            if (mat.HasProperty(MetallicId)) _baseMetallic = mat.GetFloat(MetallicId);
            _meshDefaultsCached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (outerMeshRenderer != null)
            {
                CacheMeshDefaults();
                _outerMpb ??= new MaterialPropertyBlock();
                outerMeshRenderer.GetPropertyBlock(_outerMpb);

                _outerMpb.SetFloat(UnderscoreId, Mathf.Lerp(StyleUnderscoreOld, StyleUnderscoreNew, t));
                _outerMpb.SetFloat(FloatId, Mathf.Lerp(StyleFloatOld, StyleFloatNew, t));
                _outerMpb.SetFloat(VertexOffsetId, Mathf.Lerp(StyleVertexOffsetOld, StyleVertexOffsetNew, t));
                _outerMpb.SetFloat(Underscore1Id, Mathf.Lerp(StyleUnderscore1Old, StyleUnderscore1New, t));
                _outerMpb.SetColor(BorderColorId, Color.Lerp(StyleBorderColorOld, StyleBorderColorNew, t));
                _outerMpb.SetColor(ColorId, Color.Lerp(StyleMainColorOld, StyleMainColorNew, t));
                _outerMpb.SetVector(ScanlineSpeedId, Vector4.Lerp(StyleScanlineOld, StyleScanlineNew, t));

                float calm = 0.55f;
                float agitated = 1.35f;
                float motionT = t;
                _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(_baseOutNoise * calm, _baseOutNoise * agitated, motionT));
                _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(_baseNoiseScale * 0.45f, _baseNoiseScale * 1.25f, motionT));
                _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(_baseScroll * 0.35f, _baseScroll * 1.5f, motionT));
                _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(_baseBorder * 0.7f, _baseBorder * 1.8f, motionT));
                _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(_baseDistortion * 0.4f, _baseDistortion * 1.8f, motionT));
                _outerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.12f, Mathf.Min(0.98f, _baseSmoothness + 0.35f), motionT));
                _outerMpb.SetFloat(MetallicId, Mathf.Lerp(_baseMetallic, Mathf.Min(0.55f, _baseMetallic + 0.45f), motionT));
                outerMeshRenderer.SetPropertyBlock(_outerMpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxParticlesRate, Mathf.Lerp(VfxRateOld, VfxRateNew, t));
                visualEffect.SetFloat(VfxParticlesSize, Mathf.Lerp(VfxSizeOld, VfxSizeNew, t));
                visualEffect.SetFloat(VfxSwirlsSize, Mathf.Lerp(VfxSwirlsOld, VfxSwirlsNew, t));
                visualEffect.SetFloat(VfxHalfCirclesSize, Mathf.Lerp(VfxHalfOld, VfxHalfNew, t));
                visualEffect.SetFloat(VfxBeamSize, Mathf.Lerp(VfxBeamOld, VfxBeamNew, t));
                visualEffect.SetFloat(VfxBeamDarkSize, Mathf.Lerp(VfxBeamDarkOld, VfxBeamDarkNew, t));
                visualEffect.SetFloat(Shader.PropertyToID("\u5706\u5708\u5927\u5C0F"), 0f);
                visualEffect.SetFloat(Shader.PropertyToID("\u5468\u56F4\u7C92\u5B50\u5927\u5C0F"), Mathf.Lerp(VfxSurroundOld, VfxSurroundNew, t));
                visualEffect.SetVector4(VfxColor, Vector4.Lerp(VfxColor0Old, VfxColor0New, t));
                visualEffect.SetVector4(VfxColor02, Vector4.Lerp(VfxColor1Old, VfxColor1New, t));

                // EnsureP1Gradients();
                // if (_p1ParticleGradientRuntime == null)
                //     _p1ParticleGradientRuntime = new Gradient();
                // GuideQuestionsVfxGradientBlend.BlendInto(_p1ParticleGradientRuntime, _p1GradientOld, _p1GradientNew, t);
                // visualEffect.SetGradient(VfxParticleGradient, _p1ParticleGradientRuntime);

                // if (particlesTexturePlus4 != null)
                //     visualEffect.SetTexture(VfxParticlesTexture, t >= 1f - 1e-4f ? particlesTexturePlus4 : _white1x1);
            }
        }

        #endregion
    }
}
