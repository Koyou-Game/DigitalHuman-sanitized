using UnityEngine;

/// <summary>
/// 让摄像机画面里只有 Quad：视锥与 Quad 对齐（Quad 填满画面），且只渲染 Quad 所在层，这样 Scene Color 采到的只有 Quad。
/// </summary>
[RequireComponent(typeof(Camera))]
public class QuadOnlyCameraSetup : MonoBehaviour
{
    [Header("绑定")]
    [Tooltip("要填满画面的 Quad（或任意平面）")]
    [SerializeField] private Transform quad;

    [Header("选项")]
    [Tooltip("勾选后：摄像机只渲染 Quad 所在层，其它物体不画")]
    [SerializeField] private bool onlyRenderQuadLayer = true;

    [Tooltip("勾选后：每帧根据 Quad 位置/缩放更新摄像机，Quad 动时也保持填满")]
    [SerializeField] private bool updateEveryFrame;

    private Camera _cam;
    private int _quadLayer;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        if (quad != null)
            _quadLayer = quad.gameObject.layer;
    }

    private void Start()
    {
        FitCameraToQuad();
        if (onlyRenderQuadLayer && quad != null)
            _cam.cullingMask = 1 << _quadLayer;
    }

    private void LateUpdate()
    {
        if (updateEveryFrame && quad != null)
            FitCameraToQuad();
    }

    /// <summary>
    /// 调整摄像机位置与 FOV，使 Quad 刚好填满画面。
    /// </summary>
    public void FitCameraToQuad()
    {
        if (_cam == null) _cam = GetComponent<Camera>();
        if (quad == null) return;

        // Quad 世界空间中心与法线（默认 Quad 在 XY 平面，法线 -Z）
        Vector3 quadCenter = quad.TransformPoint(Vector3.zero);
        Vector3 quadForward = quad.forward;  // 法线方向
        Vector3 quadUp = quad.up;

        // Quad 世界尺寸（默认 Unity Quad 本地 -0.5~0.5，即 1x1）
        Vector3 lossy = quad.lossyScale;
        float quadHeight = lossy.y;  // 通常 Quad 在 XY 平面，height = scale.y
        float quadWidth = lossy.x;

        float vFov = _cam.fieldOfView * Mathf.Deg2Rad;
        float aspect = _cam.aspect;

        // 使 Quad 在视野内填满：按高度算距离，再校验宽度
        float distanceByHeight = (quadHeight * 0.5f) / Mathf.Tan(vFov * 0.5f);
        float widthAtDist = 2f * distanceByHeight * Mathf.Tan(vFov * 0.5f) * aspect;
        float distanceByWidth = (quadWidth * 0.5f) / (Mathf.Tan(vFov * 0.5f) * aspect);
        float distance = Mathf.Max(distanceByHeight, distanceByWidth);

        // 摄像机放在 Quad 法线正前方
        transform.position = quadCenter - quadForward * distance;
        transform.LookAt(quadCenter, quadUp);
    }

    private void OnValidate()
    {
        if (_cam == null) _cam = GetComponent<Camera>();
    }
}
