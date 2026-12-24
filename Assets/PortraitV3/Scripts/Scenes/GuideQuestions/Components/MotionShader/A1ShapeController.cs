using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// A1「困倦」样式：<c>ChangeValue(-4)</c> 对齐 <c>a904c422^</c>，<c>ChangeValue(4)</c> 对齐 <c>a904c422</c>（中间档线性插值）。
    /// </summary>
    public class A1ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        private void Awake() => CacheMeshDefaults();

        #endregion

        #region A1ShapeController

        private static readonly int Underscore1Id = Shader.PropertyToID("__1");
        private static readonly int P2 = Shader.PropertyToID("__2");
        private static readonly int P3 = Shader.PropertyToID("__3");
        private static readonly int P4 = Shader.PropertyToID("__4");
        private static readonly int P5 = Shader.PropertyToID("__5");
        private static readonly int P6 = Shader.PropertyToID("__6");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        /// <summary>VFX 暴露名「旋转速度」（与 GuideQuestions.unity 中 PropertySheet 一致）。</summary>
        private static readonly int VfxRotationSpeed = Shader.PropertyToID("\u65CB\u8F6C\u901F\u5EA6");

        private static readonly int VfxColor = Shader.PropertyToID("Color");

        private const float StyleFloat4Old = 0.08f;
        private const float StyleFloat4New = 0.27f;

        private static readonly Color StyleColor1Old = new Color(0.53144646f, 1f, 0.62988204f, 0.20784314f);
        private static readonly Color StyleColor1New = new Color(0.28319678f, 0.6981132f, 0.65227956f, 0.20784314f);

        private const float VfxRotationSpeedOld = 1.06f;
        private const float VfxRotationSpeedNew = 10f;

        private static readonly Vector4 VfxColorOld = new Vector4(2.378742f, 9.57006f, 2.3172777f, 1f);
        private static readonly Vector4 VfxColorNew = new Vector4(0.16337906f, 2.078187f, 1.7568207f, 1f);

        [SerializeField] private MeshRenderer meshRenderer;
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _mpb;
        private bool _cached;
        private float _b2 = 0.01f;
        private float _b3 = 109.44f;
        private float _b5 = 0.13f;
        private float _b6 = 0.09f;
        private float _smooth = 0.5f;

        private void CacheMeshDefaults()
        {
            if (_cached || meshRenderer == null)
                return;
            var mat = meshRenderer.sharedMaterial;
            if (mat == null)
                return;
            if (mat.HasProperty(P2))
                _b2 = mat.GetFloat(P2);
            if (mat.HasProperty(P3))
                _b3 = mat.GetFloat(P3);
            if (mat.HasProperty(P5))
                _b5 = mat.GetFloat(P5);
            if (mat.HasProperty(P6))
                _b6 = mat.GetFloat(P6);
            if (mat.HasProperty(SmoothnessId))
                _smooth = mat.GetFloat(SmoothnessId);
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
                _mpb.SetFloat(P2, _b2);
                _mpb.SetFloat(P3, _b3);
                _mpb.SetFloat(P4, Mathf.Lerp(StyleFloat4Old, StyleFloat4New, t));
                _mpb.SetFloat(P5, _b5);
                _mpb.SetFloat(P6, _b6);
                _mpb.SetFloat(SmoothnessId, _smooth);
                _mpb.SetColor(Underscore1Id, Color.Lerp(StyleColor1Old, StyleColor1New, t));
                meshRenderer.SetPropertyBlock(_mpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(VfxRotationSpeed, Mathf.Lerp(VfxRotationSpeedOld, VfxRotationSpeedNew, t));
                visualEffect.SetVector4(VfxColor, Vector4.Lerp(VfxColorOld, VfxColorNew, t));
            }
        }

        #endregion
    }
}
