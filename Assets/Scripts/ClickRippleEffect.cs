using UnityEngine;

/// <summary>
/// 配合 Ripple 2 使用：只有点击 Quad 时 ripple 层才显示，涟漪出现在点击位置；播完后自动隐藏。
/// </summary>
[RequireComponent(typeof(Collider))]
public class ClickRippleEffect : MonoBehaviour
{
    [Header("绑定（对应 Hierarchy）")]
    [Tooltip("涟漪层，使用 Ripple 2 材质的 Renderer（ripple 物体）。默认隐藏，点击 Quad 时显示在点击位置")]
    [SerializeField] private Renderer ripple;

    [Tooltip("被点击的背景层（Quad），只有点中它时才会显示 ripple")]
    [SerializeField] private Transform clickTarget;

    [Header("涟漪")]
    [Tooltip("一次涟漪持续时间（秒）。越小 = 播得越快，越大 = 播得越慢")]
    [SerializeField] [Min(1.5f)] private float duration = 1.5f;

    [Tooltip("扩散速度（波前移动快慢）。0=使用材质；>0 时覆盖材质：2=默认，>2 更快，<2 更慢")]
    [SerializeField] [Range(0f, 3f)] private float rippleSpread = 2f;

    [Tooltip("涟漪结束后是否隐藏 ripple 层")]
    [SerializeField] private bool hideRippleWhenFinished = true;

    [Header("位置")]
    [Tooltip("勾选后：每次点击时把 ripple 物体移动到鼠标点击的世界坐标位置")]
    [SerializeField] private bool positionRippleAtClick = true;

    [Tooltip("相对命中点向相机方向偏移，保证 ripple 在 Quad 前面显示（如 0.05）")]
    [SerializeField] private float positionOffset = 0.05f;

    [Tooltip("ripple 材质的渲染队列，比 Quad 大则始终画在前面（默认 3005）")]
    [SerializeField] private int rippleRenderQueue = 3005;

    [Header("射线")]
    [SerializeField] private LayerMask raycastLayer = -1;

    [Header("调试")]
    [SerializeField] private bool debugLog;

    [Header("可选：Ripple 2 扭曲强度")]
    [Tooltip(">0 时每帧设置 _RippleStrenge，看不到扭曲时可试 0.3～0.5")]
    [SerializeField] [Range(0f, 1f)] private float overrideRippleStrength;

    [Header("可选：涟漪形状（需 Shader 支持）")]
    [Tooltip(">0 时每帧设置 _RippleDistortion，崎岖圆环强度，0=标准圆")]
    [SerializeField] [Range(0f, 0.3f)] private float overrideRippleDistortion;
    [Tooltip(">0 时每帧设置 _RingWidth，环宽系数，1=默认，>1 环更宽，<1 环更细")]
    [SerializeField] [Range(0f, 3f)] private float overrideRingWidth;

    private Material _mat;
    private float _elapsed;
    private bool _playing;

    private static readonly int ClickPositionId = Shader.PropertyToID("_ClickPosition");
    private static readonly int ElapsedTimeId = Shader.PropertyToID("_ElapsedTime");
    private static readonly int RippleStrengthId = Shader.PropertyToID("_RippleStrenge");
    private static readonly int RippleSpreadId = Shader.PropertyToID("_RippleSpread");
    private static readonly int RippleDistortionId = Shader.PropertyToID("_RippleDistortion");
    private static readonly int RingWidthId = Shader.PropertyToID("_RingWidth");

    private void Awake()
    {
        if (ripple == null) ripple = GetComponent<Renderer>();
        if (ripple != null)
        {
            _mat = ripple.material;
            _mat.renderQueue = rippleRenderQueue; // 比 Quad 大，保证始终画在 Quad 前面
            ripple.enabled = false;
        }
    }

    private void Update()
    {
        if (_mat == null) return;

        if (overrideRippleStrength > 0f)
            _mat.SetFloat(RippleStrengthId, overrideRippleStrength);
        if (rippleSpread > 0f)
            _mat.SetFloat(RippleSpreadId, rippleSpread);
        if (overrideRippleDistortion > 0f)
            _mat.SetFloat(RippleDistortionId, overrideRippleDistortion);
        if (overrideRingWidth > 0f)
            _mat.SetFloat(RingWidthId, overrideRingWidth);

        // 检查输入并触发涟漪（必须在累加时间之前）
        bool clickedThisFrame = Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
        if (clickedThisFrame)
        {
            TryTriggerRipple(Input.mousePosition);
            // 点击后直接返回，避免同一帧累加时间
            return;
        }

        if (!_playing)
        {
            // 不播放时每帧强制把 _ElapsedTime 设为 0，避免 Shader Graph 里 Time 节点导致第二次播放变快
            _mat.SetFloat(ElapsedTimeId, 0f);
            return;
        }

        // 累加时间
        _elapsed += Time.deltaTime;
        
        // 传递归一化时间值（0-1），确保扩散速度恒定
        float normalizedTime = Mathf.Clamp01(_elapsed / duration);
        _mat.SetFloat(ElapsedTimeId, normalizedTime);

        if (_elapsed >= duration)
        {
            _playing = false;
            _elapsed = 0f;
            _mat.SetFloat(ElapsedTimeId, 0f);
            if (hideRippleWhenFinished && ripple != null)
                ripple.enabled = false;
        }
    }

    private void TryTriggerRipple(Vector2 screenPos)
    {
        if (_mat == null || ripple == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit, cam.farClipPlane, raycastLayer)) return;

        // 只有打中 clickTarget（背景 Quad）时才触发
        if (clickTarget != null)
        {
            if (hit.collider.transform != clickTarget && !hit.collider.transform.IsChildOf(clickTarget))
                return;
        }
        else
        {
            if (hit.collider.transform != ripple.transform && !hit.collider.transform.IsChildOf(ripple.transform))
                return;
        }

        // 可选：把 ripple 物体移到点击位置，并沿「命中点→相机」方向前移，保证在 Quad 前面
        if (positionRippleAtClick)
        {
            Vector3 toCamera = (cam.transform.position - hit.point).normalized;
            ripple.transform.position = hit.point + toCamera * positionOffset;
            // 涟漪从 Quad 中心扩散，中心即点击位置
            _mat.SetVector(ClickPositionId, new Vector4(0.5f, 0.5f, 0f, 0f));
        }
        else
        {
            Vector2 uv = GetClickUV(hit, ripple.transform);
            _mat.SetVector(ClickPositionId, new Vector4(uv.x, uv.y, 0f, 0f));
        }

        // 重置时间状态，确保每次点击都从 0 开始
        // 必须先重置时间值，再设置 _playing，避免时间累积
        _elapsed = 0f;
        _mat.SetFloat(ElapsedTimeId, 0f); // 立即重置shader中的时间值
        _playing = true;
        ripple.enabled = true;

        if (debugLog)
            Debug.Log($"[Ripple] 触发 @ 世界位置={hit.point}，物体: {ripple.gameObject.name}");
    }

    /// <summary>
    /// 根据射线命中点得到 ripple Quad 上的 UV(0~1)，供 Ripple 2 的 _ClickPosition 使用。
    /// </summary>
    private static Vector2 GetClickUV(RaycastHit hit, Transform quadTransform)
    {
        if (hit.collider is MeshCollider && hit.textureCoord != Vector2.zero)
            return hit.textureCoord;

        Vector3 local = quadTransform.InverseTransformPoint(hit.point);
        float u = Mathf.Clamp01(local.x + 0.5f);
        float v = Mathf.Clamp01(local.y + 0.5f);
        return new Vector2(u, v);
    }

    private void OnDestroy()
    {
        if (_mat != null && ripple != null && _mat != ripple.sharedMaterial)
            Destroy(_mat);
    }
}
