using UnityEngine;

/// <summary>
/// 配合 FaceRippleSg 使用：模拟水面照镜子效果。
/// 默认就显示、无需点击，波纹由时间驱动持续波动。
/// </summary>
[RequireComponent(typeof(Renderer))]
public class FaceRippleMirror : MonoBehaviour
{
    [Header("绑定")]
    [Tooltip("使用 FaceRippleSg 材质的 Renderer，默认即本物体")]
    [SerializeField] private Renderer rippleRenderer;

    [Header("波纹（时间驱动）")]
    [Tooltip("波纹循环周期（秒）。一次 0→1 的动画时长，越小波动越快")]
    [SerializeField] [Min(0.5f)] private float loopDuration = 2f;

    [Tooltip("涟漪中心在画面中的位置 (0~1)。(0.5, 0.5) = 正中心")]
    [SerializeField] private Vector2 rippleCenter = new Vector2(0.5f, 0.5f);

    [Tooltip("扩散速度，传给 _RippleSpread。越大波前移动越快")]
    [SerializeField] [Range(0.1f, 3f)] private float rippleSpread = 1.5f;

    [Tooltip("扭曲强度，传给 _RippleStrenge。0 无扭曲")]
    [SerializeField] [Range(0f, 1f)] private float rippleStrength = 0.3f;

    [Header("中心实心（需 Shader 接线）")]
    [Tooltip("中心圆形区域内不扭曲、实心显示。0=无实心，0.5=大半实心")]
    [SerializeField] [Range(0f, 0.5f)] private float solidCenterRadius = 0.2f;

    [Header("可选")]
    [Tooltip(">0 时每帧设置 _RippleDistortion（崎岖圆环）")]
    [SerializeField] [Range(0f, 0.3f)] private float overrideRippleDistortion;
    [Tooltip(">0 时每帧设置 _RingWidth（环宽）")]
    [SerializeField] [Range(0f, 3f)] private float overrideRingWidth;

    [Header("贴图比例")]
    [Tooltip("勾选后根据 Main Tex 宽高比自动设置 Tiling/Offset，贴图按比例完整显示在物体上（需 Shader 中接 Tiling And Offset 节点）")]
    [SerializeField] private bool aspectFit = true;

    private Material _mat;
    private static readonly int ClickPositionId = Shader.PropertyToID("_ClickPosition");
    private static readonly int ElapsedTimeId = Shader.PropertyToID("_ElapsedTime");
    private static readonly int RippleSpreadId = Shader.PropertyToID("_RippleSpread");
    private static readonly int RippleStrengthId = Shader.PropertyToID("_RippleStrenge");
    private static readonly int RippleDistortionId = Shader.PropertyToID("_RippleDistortion");
    private static readonly int RingWidthId = Shader.PropertyToID("_RingWidth");
    private static readonly int SolidCenterRadiusId = Shader.PropertyToID("_SolidCenterRadius");

    private void Awake()
    {
        if (rippleRenderer == null)
            rippleRenderer = GetComponent<Renderer>();

        if (rippleRenderer != null)
        {
            _mat = rippleRenderer.material;
            rippleRenderer.enabled = true; // 默认就显示
        }
    }

    private void Start()
    {
        if (aspectFit)
            ApplyMainTexAspectFit();
    }

    /// <summary>
    /// 根据 Main Tex 宽高比设置材质的 Tiling 和 Offset，使贴图按比例完整显示（不拉伸）。
    /// 需在 Shader Graph 中把 Main Tex 的 Tiling/Offset 接到 Tiling And Offset 节点再连到 Sample Texture 2D 的 UV。
    /// </summary>
    public void ApplyMainTexAspectFit()
    {
        if (_mat == null) return;
        Texture tex = _mat.mainTexture;
        if (tex == null) return;

        int w = tex.width;
        int h = tex.height;
        if (w <= 0 || h <= 0) return;

        float aspect = (float)w / h;
        Vector2 scale;
        Vector2 offset;

        if (aspect >= 1f)
        {
            // 宽图：占满宽度，上下留空
            scale = new Vector2(1f, aspect);
            offset = new Vector2(0f, 0.5f * (1f - aspect));
        }
        else
        {
            // 高图：占满高度，左右留空
            scale = new Vector2(1f / aspect, 1f);
            offset = new Vector2(0.5f * (1f - 1f / aspect), 0f);
        }

        _mat.mainTextureScale = scale;
        _mat.mainTextureOffset = offset;
    }

    private void Update()
    {
        if (_mat == null) return;

        // 中心固定，时间循环 0→1，形成持续波纹
        _mat.SetVector(ClickPositionId, new Vector4(rippleCenter.x, rippleCenter.y, 0f, 0f));
        float t = Mathf.Repeat(Time.time, loopDuration) / loopDuration;
        _mat.SetFloat(ElapsedTimeId, t);

        _mat.SetFloat(RippleSpreadId, rippleSpread);
        _mat.SetFloat(RippleStrengthId, rippleStrength);
        _mat.SetFloat(SolidCenterRadiusId, solidCenterRadius);

        if (overrideRippleDistortion > 0f)
            _mat.SetFloat(RippleDistortionId, overrideRippleDistortion);
        if (overrideRingWidth > 0f)
            _mat.SetFloat(RingWidthId, overrideRingWidth);
    }

    private void OnDestroy()
    {
        if (_mat != null && rippleRenderer != null && _mat != rippleRenderer.sharedMaterial)
            Destroy(_mat);
    }
}
