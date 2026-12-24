using UnityEngine;
using UnityEngine.VFX;

namespace Components
{
    /// <summary>
    /// 引导题 Q1 的形状/材质视觉控制器：根据答题档位（整数）统一驱动外层网格 Shader、内层 URP Lit 与附加 Visual Effect。
    /// 使用 <see cref="MaterialPropertyBlock"/> 改写材质属性，避免运行时克隆材质实例。
    /// 一般由场景中 QuestionView 的 UnityEvent（如滑块值变化）绑定本组件的 <see cref="ChangeValue"/>。
    /// </summary>
    public class Q1ShapeController : BaseShapeController
    {
        #region MonoBehaviour

        /// <summary>预缓存内层材质默认颜色，避免首次 <see cref="ChangeValue"/> 前未初始化。</summary>
        private void Awake()
        {
            CacheInnerMaterialDefaults();
        }

        #endregion

        #region Q1ShapeController

        // 外层 Mesh：Shader Graph 中与噪声形态、滚动与扭曲相关的属性 ID。
        private static readonly int OutNoiseShapeId = Shader.PropertyToID("_OutNoiseShape");
        private static readonly int NoiseScaleId = Shader.PropertyToID("_NoiseScale");
        private static readonly int ScrollSpeedId = Shader.PropertyToID("_scrollSpeed");
        private static readonly int BorderSizeId = Shader.PropertyToID("_BorderSize");
        private static readonly int DistortionSpeedId = Shader.PropertyToID("_DistortionSpeed");

        // 内层 Mesh：URP Lit 的标准材质属性 ID。
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // VFX Graph / Visual Effect：球形约束等相关暴露参数。
        private static readonly int SphereRadiusId = Shader.PropertyToID("sphereRadius");

        private const string VfxSpawnRate = "SpawnRate";
        private const string VfxTurbulenceIntensity = "TurbulenceIntensity";
        private const string VfxConformSphere = "ConformSphere";
        private const string VfxAttractionForce = "AttractionForce";

        [Tooltip("外层物体渲染器，对应 Shader Graph 材质（噪声、边框、扭曲等由 ChangeValue 驱动）。")]
        [SerializeField] private MeshRenderer outerMeshRenderer;

        [Tooltip("内层物体渲染器，URP Lit； emission / base color 会在材质原始色基础上按档位缩放。")]
        [SerializeField] private MeshRenderer innerMeshRenderer;

        [Tooltip("可选粒子/流体 VFX；未赋值则跳过 VFX 参数写入。")]
        [SerializeField] private VisualEffect visualEffect;

        private MaterialPropertyBlock _outerMpb;
        private MaterialPropertyBlock _innerMpb;

        // 从 innerMeshRenderer.sharedMaterial 读取的默认色；ChangeValue 在其上做倍数混合以保留材质原有色相。
        private Color _innerBaseEmission = Color.black;
        private Color _innerBaseColor = Color.white;
        private bool _innerDefaultsCached;

        /// <summary>从 <see cref="innerMeshRenderer"/> 的 sharedMaterial 读取初始颜色，仅执行一次。</summary>
        private void CacheInnerMaterialDefaults()
        {
            if (_innerDefaultsCached || innerMeshRenderer == null)
                return;

            var mat = innerMeshRenderer.sharedMaterial;
            if (mat == null)
                return;

            if (mat.HasProperty(EmissionColorId))
                _innerBaseEmission = mat.GetColor(EmissionColorId);
            if (mat.HasProperty(BaseColorId))
                _innerBaseColor = mat.GetColor(BaseColorId);

            _innerDefaultsCached = true;
        }

        /// <summary>
        /// 根据答题档位更新外层 Shader Graph、内层 URP Lit 与 VFX 暴露参数。
        /// </summary>
        /// <param name="value">逻辑输入，有效范围 <b>-4～4</b>（超出部分会钳制后再映射到 0～1 插值）。</param>
        public override void ChangeValue(int value)
        {
            const float valueMin = -4f;
            const float valueMax = 4f;

            float t = Mathf.InverseLerp(valueMin, valueMax, Mathf.Clamp(value, (int)valueMin, (int)valueMax));

            if (outerMeshRenderer != null)
            {
                _outerMpb ??= new MaterialPropertyBlock();
                outerMeshRenderer.GetPropertyBlock(_outerMpb);
                _outerMpb.SetFloat(OutNoiseShapeId, Mathf.Lerp(2f, 15f, t));
                _outerMpb.SetFloat(NoiseScaleId, Mathf.Lerp(0.08f, 1.25f, t));
                _outerMpb.SetFloat(ScrollSpeedId, Mathf.Lerp(0.08f, 1.85f, t));
                _outerMpb.SetFloat(BorderSizeId, Mathf.Lerp(1.2f, 8.5f, t));
                _outerMpb.SetFloat(DistortionSpeedId, Mathf.Lerp(0.05f, 0.95f, t));
                outerMeshRenderer.SetPropertyBlock(_outerMpb);
            }

            if (innerMeshRenderer != null)
            {
                CacheInnerMaterialDefaults();

                _innerMpb ??= new MaterialPropertyBlock();
                innerMeshRenderer.GetPropertyBlock(_innerMpb);
                _innerMpb.SetFloat(SmoothnessId, Mathf.Lerp(0.02f, 0.98f, t));
                _innerMpb.SetFloat(MetallicId, Mathf.Lerp(0f, 0.55f, t));
                float emissionMul = Mathf.Lerp(0.2f, 8f, t);
                _innerMpb.SetColor(EmissionColorId, _innerBaseEmission * emissionMul);
                float baseMul = Mathf.Lerp(0.55f, 1.45f, t);
                _innerMpb.SetColor(BaseColorId, _innerBaseColor * baseMul);
                innerMeshRenderer.SetPropertyBlock(_innerMpb);
            }

            if (visualEffect != null)
            {
                visualEffect.SetFloat(SphereRadiusId, Mathf.Lerp(0.06f, 0.42f, t));
                visualEffect.SetFloat(VfxSpawnRate, Mathf.Lerp(4f, 95f, t));
                visualEffect.SetFloat(VfxTurbulenceIntensity, Mathf.Lerp(0f, 3.2f, t));
                visualEffect.SetFloat(VfxConformSphere, Mathf.Lerp(0.4f, 6f, t));
                visualEffect.SetFloat(VfxAttractionForce, Mathf.Lerp(1.2f, 12f, t));
            }
        }

        #endregion
    }
}
