using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    public class P2ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake()
        {
            CacheOuterDefaults();
            CacheInnerDefaults();
            EnsureP2Gradients();
        }

        #endregion

        #region P2ShapeController

        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int BorderPowerId = Shader.PropertyToID("_BorderPower");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int BorderColorId = Shader.PropertyToID("_BorderColor");
        private static readonly int TextColorId = Shader.PropertyToID("_textColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly int VfxSpawnRate = Shader.PropertyToID("SpawnRate");
        private static readonly int VfxStickDistance = Shader.PropertyToID("StickDistance");
        private static readonly int VfxStickForce = Shader.PropertyToID("StickForce");
        private static readonly int VfxAttractionForce = Shader.PropertyToID("AttractionForce");
        private static readonly int VfxAttractionSpeed = Shader.PropertyToID("AtrractionSpeed");
        private static readonly int VfxConformSphere = Shader.PropertyToID("ConformSphere");
        private static readonly int VfxMinLife = Shader.PropertyToID("MinLifeTime");
        private static readonly int VfxMaxLife = Shader.PropertyToID("MaxLifeTime");
        private static readonly int VfxSphereRadius = Shader.PropertyToID("sphereRadius");
        private static readonly int VfxCoarse = Shader.PropertyToID("\u7C97\u7EC6");
        private static readonly int VfxColorGradient = Shader.PropertyToID("ColorGradient");

        [SerializeField] private MeshRenderer outerMeshRenderer;
        [SerializeField] private MeshRenderer innerMeshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private MaterialPropertyBlock _innerMpb;

        private bool _outerCached;
        private float _oShape = 7.98f;
        private float _oNoise = 0.48f;
        private float _oScroll = 0.71f;
        private float _oBorder = 4.15f;
        private float _oDist = 0.25f;
        private float _oSmooth = 0.5f;

        private bool _innerCached;
        private float _iShape = 7.98f;
        private float _iNoise = 0.48f;
        private float _iScroll = 0.71f;
        private float _iBorder = 4.15f;
        private float _iDist = 0.25f;
        private float _iSmooth = 0.5f;

        private const float OuterBorderPowerOld = 0.97f;
        private const float OuterBorderPowerNew = 1.87f;
        private const float OuterBorderSizeOld = 4.15f;
        private const float OuterBorderSizeNew = 2.62f;
        private const float OuterDistOld = 0f;
        private const float OuterDistNew = 0.34f;
        private const float OuterNoiseScaleOld = 0.48f;
        private const float OuterNoiseScaleNew = 0.37f;
        private const float OuterOutShapeOld = 0.2f;
        private const float OuterOutShapeNew = 0.74f;
        private const float OuterScrollOld = 0.14f;
        private const float OuterScrollNew = 0.04f;

        private static readonly Color OuterBorderColorOld = new Color(0.16648851f, 0.8679245f, 0.23300403f, 0f);
        private static readonly Color OuterBorderColorNew = new Color(0.48878005f, 0.16470587f, 0.8666667f, 0f);
        private static readonly Color OuterTextColorOld = new Color(0.89657533f, 1f, 0.035294116f, 1f);
        private static readonly Color OuterTextColorNew = new Color(1f, 0.035294116f, 0.9826508f, 1f);

        private static readonly Color InnerBaseOld = new Color(0.5846132f, 1f, 0.33018857f, 1f);
        private static readonly Color InnerBaseNew = new Color(1f, 0.32941175f, 0.8963494f, 1f);
        private static readonly Color InnerMainOld = new Color(0.58461314f, 1f, 0.33018854f, 1f);
        private static readonly Color InnerMainNew = new Color(1f, 0.32941172f, 0.8963494f, 1f);
        private static readonly Color InnerEmissionOld = new Color(0.13549943f, 0.3862745f, 0.36807308f, 1f);
        private static readonly Color InnerEmissionNew = new Color(0.38431373f, 0.13725491f, 0.20984936f, 1f);

        private static Gradient _p2GradientOld;
        private static Gradient _p2GradientNew;

        private Gradient _p2ColorGradientRuntime;

        private void CacheOuterDefaults()
        {
            if (_outerCached || outerMeshRenderer == null) return;
            var m = outerMeshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(OutNoiseShapeId)) _oShape = m.GetFloat(OutNoiseShapeId);
            if (m.HasProperty(NoiseScaleId)) _oNoise = m.GetFloat(NoiseScaleId);
            if (m.HasProperty(ScrollSpeedId)) _oScroll = m.GetFloat(ScrollSpeedId);
            if (m.HasProperty(BorderSizeId)) _oBorder = m.GetFloat(BorderSizeId);
            if (m.HasProperty(DistortionSpeedId)) _oDist = m.GetFloat(DistortionSpeedId);
            if (m.HasProperty(SmoothnessId)) _oSmooth = m.GetFloat(SmoothnessId);
            _outerCached = true;
        }

        private void CacheInnerDefaults()
        {
            if (_innerCached || innerMeshRenderer == null) return;
            var m = innerMeshRenderer.sharedMaterial;
            if (m == null) return;
            if (m.HasProperty(OutNoiseShapeId)) _iShape = m.GetFloat(OutNoiseShapeId);
            if (m.HasProperty(NoiseScaleId)) _iNoise = m.GetFloat(NoiseScaleId);
            if (m.HasProperty(ScrollSpeedId)) _iScroll = m.GetFloat(ScrollSpeedId);
            if (m.HasProperty(BorderSizeId)) _iBorder = m.GetFloat(BorderSizeId);
            if (m.HasProperty(DistortionSpeedId)) _iDist = m.GetFloat(DistortionSpeedId);
            if (m.HasProperty(SmoothnessId)) _iSmooth = m.GetFloat(SmoothnessId);
            _innerCached = true;
        }

        private static void EnsureP2Gradients()
        {
            if (_p2GradientOld != null)
                return;

            const float inv = 1f / 65535f;
            float t1 = 19275f * inv;
            float t2 = 34952f * inv;
            _p2GradientOld = new Gradient();
            _p2GradientOld.mode = GradientMode.Blend;
            _p2GradientOld.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0f, 0.078467846f, 1f), 0f),
                    new GradientColorKey(new Color(0.027478456f, 0.5213884f, 0.982735f), t1),
                    new GradientColorKey(new Color(0f, 0.5361202f, 1f), t2),
                    new GradientColorKey(new Color(0f, 0.19713102f, 0.8490566f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

            _p2GradientNew = new Gradient();
            _p2GradientNew.mode = GradientMode.Blend;
            _p2GradientNew.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0f, 0.58875084f), 0f),
                    new GradientColorKey(new Color(0.20002145f, 0.027450953f, 0.9843137f), t1),
                    new GradientColorKey(new Color(1f, 0f, 0.21308708f), t2),
                    new GradientColorKey(new Color(0f, 0.19713102f, 0.8490566f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        }

        private void ApplyOuterStyle(float t)
        {
            if (outerMeshRenderer == null) return;
            CacheOuterDefaults();
            _outerMpb ??= new MaterialPropertyBlock();
            outerMeshRenderer.GetPropertyBlock(_outerMpb);

            var outerMat = outerMeshRenderer.sharedMaterial;
            if (outerMat != null)
            {
                if (outerMat.HasProperty(BorderPowerId))
                    _outerMpb.SetFloat(BorderPowerId, Mathf.Lerp(OuterBorderPowerOld, OuterBorderPowerNew, t));
                if (outerMat.HasProperty(BorderSizeId))
                    _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(OuterBorderSizeOld, OuterBorderSizeNew, t));
                if (outerMat.HasProperty(DistortionSpeedId))
                    _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(OuterDistOld, OuterDistNew, t));
                if (outerMat.HasProperty(NoiseScaleId))
                    _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(OuterNoiseScaleOld, OuterNoiseScaleNew, t));
                if (outerMat.HasProperty(OutNoiseShapeId))
                    _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(OuterOutShapeOld, OuterOutShapeNew, t));
                if (outerMat.HasProperty(ScrollSpeedId))
                {
                    float scrollOldSigned = Mathf.Abs(OuterScrollOld) * Mathf.Sign(_oScroll == 0f ? 1f : _oScroll);
                    float scrollNewSigned = Mathf.Abs(OuterScrollNew) * Mathf.Sign(_oScroll == 0f ? 1f : _oScroll);
                    _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(scrollOldSigned, scrollNewSigned, t));
                }

                if (outerMat.HasProperty(BorderColorId))
                    _outerMpb.SetColor(BorderColorId, Color.Lerp(OuterBorderColorOld, OuterBorderColorNew, t));
                if (outerMat.HasProperty(TextColorId))
                    _outerMpb.SetColor(TextColorId, Color.Lerp(OuterTextColorOld, OuterTextColorNew, t));
                if (outerMat.HasProperty(SmoothnessId))
                    _outerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.1f, Mathf.Min(0.95f, _oSmooth + 0.38f), t));
            }

            outerMeshRenderer.SetPropertyBlock(_outerMpb);
        }

        private void ApplyInnerStyle(float t)
        {
            if (innerMeshRenderer == null) return;
            CacheInnerDefaults();
            _innerMpb ??= new MaterialPropertyBlock();
            innerMeshRenderer.GetPropertyBlock(_innerMpb);

            var innerMat = innerMeshRenderer.sharedMaterial;
            _innerMpb.SetColor(BaseColorId, Color.Lerp(InnerBaseOld, InnerBaseNew, t));
            _innerMpb.SetColor(ColorId, Color.Lerp(InnerMainOld, InnerMainNew, t));
            _innerMpb.SetColor(EmissionColorId, Color.Lerp(InnerEmissionOld, InnerEmissionNew, t));

            if (innerMat != null)
            {
                float motionT = t * 0.92f;
                if (innerMat.HasProperty(OutNoiseShapeId))
                    _innerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(_iShape * 0.5f, _iShape * 1.28f, motionT));
                if (innerMat.HasProperty(NoiseScaleId))
                    _innerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(_iNoise * 0.4f, _iNoise * 1.35f, motionT));
                if (innerMat.HasProperty(ScrollSpeedId))
                    _innerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(Mathf.Abs(_iScroll) * 0.25f, Mathf.Abs(_iScroll) * 1.45f, motionT) * Mathf.Sign(_iScroll == 0f ? 1f : _iScroll));
                if (innerMat.HasProperty(BorderSizeId))
                    _innerMpb.SetFloat(BorderSizeId, Mathf.Lerp(_iBorder * 0.55f, _iBorder * 1.35f, motionT));
                if (innerMat.HasProperty(DistortionSpeedId))
                    _innerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(_iDist * 0.35f, _iDist * 1.65f, motionT));
                if (innerMat.HasProperty(SmoothnessId))
                    _innerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.1f, Mathf.Min(0.95f, _iSmooth + 0.38f), motionT));
            }

            innerMeshRenderer.SetPropertyBlock(_innerMpb);
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            ApplyOuterStyle(t);
            ApplyInnerStyle(t);

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSpawnRate, 24.55f);
                visualEffect.SetFloat(VfxStickDistance, Mathf.Lerp(0.08f, 1.57f, t));
                visualEffect.SetFloat(VfxStickForce, Mathf.Lerp(3.22f, 3.68f, t));
                visualEffect.SetFloat(VfxAttractionForce, Mathf.Lerp(5f, 5.3f, t));
                visualEffect.SetFloat(VfxAttractionSpeed, Mathf.Lerp(2f, 2f, t));
                visualEffect.SetFloat(VfxConformSphere, 2.86f);
                visualEffect.SetFloat(VfxMinLife, 0.04f);
                visualEffect.SetFloat(VfxMaxLife, 0.53f);
                visualEffect.SetFloat(VfxSphereRadius, 0.5f);
                visualEffect.SetFloat(VfxCoarse, Mathf.Lerp(0.59f, 1.15f, t));

                if (_p2ColorGradientRuntime == null)
                    _p2ColorGradientRuntime = new Gradient();
                GuideQuestionsVfxGradientBlend.BlendInto(_p2ColorGradientRuntime, _p2GradientOld, _p2GradientNew, t);
                visualEffect.SetGradient(VfxColorGradient, _p2ColorGradientRuntime);
            }
        }

        #endregion
    }
}
