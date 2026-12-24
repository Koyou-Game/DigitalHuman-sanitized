using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// A2「a2 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>191888f1^</c>，<c>ChangeValue(4)</c> 对齐 <c>191888f1</c>（中间档线性插值）。
    /// Shader Graph <c>A2.shadergraph</c>：<c>__1</c> 外颜色、<c>__2</c> 速度、<c>__3</c> 星星缩放、<c>__4</c> 凸起值、<c>__5</c> 裁剪条纹、<c>__6</c> 裁剪速度、<c>__8</c> 菲涅尔；<c>_</c> 内颜色。
    /// VFX 极点：提交前场景仅覆盖 SwirlsSize / ParticlesRate（与 Prefab 的 BeamSize）；「转圈速度」「HalfCirclesSize」「Color」的 Old 取 <c>A2.vfx</c> 暴露默认值。
    /// </summary>
    public class A2ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A2ShapeController

        private static readonly int InnerColorPropertyId = Shader.PropertyToID("_");
        private static readonly int OuterColorPropertyId = Shader.PropertyToID("__1");
        private static readonly int MotionSpeedPropertyId = Shader.PropertyToID("__2");
        private static readonly int StarScalePropertyId = Shader.PropertyToID("__3");
        private static readonly int BumpProminencePropertyId = Shader.PropertyToID("__4");
        private static readonly int ClipStripesPropertyId = Shader.PropertyToID("__5");
        private static readonly int ClipSpeedPropertyId = Shader.PropertyToID("__6");
        private static readonly int FresnelPropertyId = Shader.PropertyToID("__8");
        private static readonly int SmoothnessPropertyId = Shader.PropertyToID("_Smoothness");

        private static readonly int VfxSwirlsSizePropertyId = Shader.PropertyToID("SwirlsSize");
        private static readonly int VfxBeamSizePropertyId = Shader.PropertyToID("BeamSize");
        private static readonly int VfxParticlesRatePropertyId = Shader.PropertyToID("ParticlesRate");

        /// <summary>VFX 暴露名「转圈速度」。</summary>
        private static readonly int VfxRingRotationSpeedPropertyId = Shader.PropertyToID("\u8F6C\u5708\u901F\u5EA6");

        private static readonly int VfxHalfCirclesSizePropertyId = Shader.PropertyToID("HalfCirclesSize");
        private static readonly int VfxColorPropertyId = Shader.PropertyToID("Color");

        private static readonly Color StyleInnerColorOld = new Color(0.21518122f, 0.8050314f, 0.7414201f, 0f);
        private static readonly Color StyleInnerColorNew = new Color(0.99371064f, 0.30311283f, 0.4634846f, 0f);

        private static readonly Color StyleOuterColorOld = new Color(0.18956918f, 0.49231422f, 0.8490566f, 0.20784314f);
        private static readonly Color StyleOuterColorNew = new Color(0.8509804f, 0.18823528f, 0.34131482f, 0.20784314f);

        private const float StyleStarScaleOld = 50f;
        private const float StyleStarScaleNew = 78.6f;

        private const float StyleBumpProminenceOld = 0f;
        private const float StyleBumpProminenceNew = 0.5f;

        private const float VfxSwirlsSizeScene = 6f;
        private const float VfxBeamSizePrefab = 10.38f;
        private const float VfxParticlesRateScene = 78.26f;

        private const float VfxRingRotationSpeedOld = 4.11f;
        private const float VfxRingRotationSpeedNew = 0.73f;

        private const float VfxHalfCirclesSizeOld = 3.69f;
        private const float VfxHalfCirclesSizeNew = 6.08f;

        private static readonly Vector4 VfxColorOld = new Vector4(2.817262f, 7.3531466f, 2.7978945f, 1f);
        private static readonly Vector4 VfxColorNew = new Vector4(9.693543f, 3.1397312f, 4.1812305f, 1f);

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _cachedMotionSpeed = 0.005f;
        private float _cachedClipStripes = 0.6f;
        private float _cachedClipSpeed = 0f;
        private float _cachedFresnel = 0.16f;
        private float _cachedSmoothness = 0.5f;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(MotionSpeedPropertyId))
                _cachedMotionSpeed = mat.GetFloat(MotionSpeedPropertyId);
            if (mat.HasProperty(ClipStripesPropertyId))
                _cachedClipStripes = mat.GetFloat(ClipStripesPropertyId);
            if (mat.HasProperty(ClipSpeedPropertyId))
                _cachedClipSpeed = mat.GetFloat(ClipSpeedPropertyId);
            if (mat.HasProperty(FresnelPropertyId))
                _cachedFresnel = mat.GetFloat(FresnelPropertyId);
            if (mat.HasProperty(SmoothnessPropertyId))
                _cachedSmoothness = mat.GetFloat(SmoothnessPropertyId);
            _cached = true;
        }

        public override void ChangeValue(int value)
        {
            float t = GuideQuestionsShapeInterpolation.NormalizedT(value);

            if (meshRenderer != null)
            {
                CacheMeshDefaults();
                _mpb ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_mpb);
                _mpb.SetColor(InnerColorPropertyId, Color.Lerp(StyleInnerColorOld, StyleInnerColorNew, t));
                _mpb.SetColor(OuterColorPropertyId, Color.Lerp(StyleOuterColorOld, StyleOuterColorNew, t));
                _mpb.SetFloat(MotionSpeedPropertyId, _cachedMotionSpeed);
                _mpb.SetFloat(StarScalePropertyId, Mathf.Lerp(StyleStarScaleOld, StyleStarScaleNew, t));
                _mpb.SetFloat(BumpProminencePropertyId, Mathf.Lerp(StyleBumpProminenceOld, StyleBumpProminenceNew, t));
                _mpb.SetFloat(ClipStripesPropertyId, _cachedClipStripes);
                _mpb.SetFloat(ClipSpeedPropertyId, _cachedClipSpeed);
                _mpb.SetFloat(FresnelPropertyId, _cachedFresnel);
                _mpb.SetFloat(SmoothnessPropertyId, _cachedSmoothness);
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxSwirlsSizePropertyId, VfxSwirlsSizeScene);
                visualEffect.SetFloat(VfxBeamSizePropertyId, VfxBeamSizePrefab);
                visualEffect.SetFloat(VfxParticlesRatePropertyId, VfxParticlesRateScene);
                visualEffect.SetFloat(VfxRingRotationSpeedPropertyId, Mathf.Lerp(VfxRingRotationSpeedOld, VfxRingRotationSpeedNew, t));
                visualEffect.SetFloat(VfxHalfCirclesSizePropertyId, Mathf.Lerp(VfxHalfCirclesSizeOld, VfxHalfCirclesSizeNew, t));
                visualEffect.SetVector4(VfxColorPropertyId, Vector4.Lerp(VfxColorOld, VfxColorNew, t));
            }
        }

        #endregion
    }
}
