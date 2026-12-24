using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// A4「a4 right」样式：<c>ChangeValue(-4)</c> 对齐 <c>881a60a9^</c>，<c>ChangeValue(4)</c> 对齐 <c>881a60a9</c>（中间档线性插值）。
    /// 提交仅改 <c>A4.mat</c>；VFX 未出现在该 diff 中，不在此脚本里覆盖（保留 <see cref="visualEffect"/> 序列化以免丢引用）。
    /// Shader Graph <c>A4.shadergraph</c>：<c>_</c> 内颜色、<c>__1</c> 外颜色、<c>__2</c> 速度、<c>__3</c> 星星缩放、<c>__4</c> 菲涅尔、<c>__5</c> 裁剪条纹、<c>__6</c> 裁剪速度、<c>__8</c> 惊讶频率、<c>__9</c> 外部变形、<c>__7</c> 光颜色。
    /// </summary>
    public class A4ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A4ShapeController

        private static readonly int InnerColorPropertyId = Shader.PropertyToID("_");
        private static readonly int OuterColorPropertyId = Shader.PropertyToID("__1");
        private static readonly int MotionSpeedPropertyId = Shader.PropertyToID("__2");
        private static readonly int StarScalePropertyId = Shader.PropertyToID("__3");
        private static readonly int FresnelPropertyId = Shader.PropertyToID("__4");
        private static readonly int ClipStripesPropertyId = Shader.PropertyToID("__5");
        private static readonly int ClipSpeedPropertyId = Shader.PropertyToID("__6");
        private static readonly int LightColorPropertyId = Shader.PropertyToID("__7");
        private static readonly int SurpriseFrequencyPropertyId = Shader.PropertyToID("__8");
        private static readonly int OuterDeformPropertyId = Shader.PropertyToID("__9");
        private static readonly int SmoothnessPropertyId = Shader.PropertyToID("_Smoothness");

        private const float StyleMotionSpeedOld = 0.005f;
        private const float StyleMotionSpeedNew = 0.16f;

        private const float StyleFresnelOld = 0.04f;
        private const float StyleFresnelNew = -0.83f;

        private const float StyleClipStripesOld = 0.13f;
        private const float StyleClipStripesNew = 0.11f;

        private const float StyleClipSpeedOld = 0f;
        private const float StyleClipSpeedNew = 0.92f;

        private const float StyleSurpriseFrequencyOld = 0.05f;
        private const float StyleSurpriseFrequencyNew = -1.77f;

        private const float StyleOuterDeformOld = 0.3f;
        private const float StyleOuterDeformNew = 1.09f;

        private static readonly Color StyleInnerColorOld = new Color(0.24476863f, 0.8553459f, 0.68775517f, 0f);
        private static readonly Color StyleInnerColorNew = new Color(0.24313721f, 0.85490197f, 0.38130903f, 0f);

        private static readonly Color StyleOuterColorOld = new Color(0.050729632f, 0.707916f, 0.8490566f, 0.20784314f);
        private static readonly Color StyleOuterColorNew = new Color(0.050980408f, 0.8509804f, 0.20081599f, 0.20784314f);

        [SerializeField] private MeshRenderer meshRenderer;

        [SerializeField]
        [Tooltip("881a60a9 未改 VFX；保留引用以免 Prefab/场景丢绑定。")]
        private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _cachedStarScale = 108.5f;
        private Color _cachedLightColor = new Color(0.15478015f, 0.54088044f, 0.16604547f, 0f);
        private float _cachedSmoothness = 0.5f;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(StarScalePropertyId))
                _cachedStarScale = mat.GetFloat(StarScalePropertyId);
            if (mat.HasProperty(LightColorPropertyId))
                _cachedLightColor = mat.GetColor(LightColorPropertyId);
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
                _mpb.SetFloat(MotionSpeedPropertyId, Mathf.Lerp(StyleMotionSpeedOld, StyleMotionSpeedNew, t));
                _mpb.SetFloat(StarScalePropertyId, _cachedStarScale);
                _mpb.SetFloat(FresnelPropertyId, Mathf.Lerp(StyleFresnelOld, StyleFresnelNew, t));
                _mpb.SetFloat(ClipStripesPropertyId, Mathf.Lerp(StyleClipStripesOld, StyleClipStripesNew, t));
                _mpb.SetFloat(ClipSpeedPropertyId, Mathf.Lerp(StyleClipSpeedOld, StyleClipSpeedNew, t));
                _mpb.SetFloat(SurpriseFrequencyPropertyId, Mathf.Lerp(StyleSurpriseFrequencyOld, StyleSurpriseFrequencyNew, t));
                _mpb.SetFloat(OuterDeformPropertyId, Mathf.Lerp(StyleOuterDeformOld, StyleOuterDeformNew, t));
                _mpb.SetColor(InnerColorPropertyId, Color.Lerp(StyleInnerColorOld, StyleInnerColorNew, t));
                _mpb.SetColor(OuterColorPropertyId, Color.Lerp(StyleOuterColorOld, StyleOuterColorNew, t));
                _mpb.SetColor(LightColorPropertyId, _cachedLightColor);
                _mpb.SetFloat(SmoothnessPropertyId, _cachedSmoothness);
                meshRenderer.SetPropertyBlock(_mpb);
            }
        }

        #endregion
    }
}
