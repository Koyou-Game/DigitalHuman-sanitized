using UnityEngine;

/// <summary>
/// 用单独摄像机把「透明 Quad」渲染到 RenderTexture，再传给涟漪材质，这样涟漪采到的只有 Quad（不依赖 Scene Color / Opaque Texture）。
/// </summary>
public class QuadCaptureToTexture : MonoBehaviour
{
    [Header("绑定")]
    [Tooltip("要采集的 Quad（透明材质也会被采进 RT）")]
    [SerializeField] private Transform quad;

    [Tooltip("使用该 RT 的材质（涟漪层材质），会设置 _QuadRT 和 _UseQuadRT")]
    [SerializeField] private Material rippleMaterial;

    [Tooltip("主摄像机，用于对齐视角；不填则用 Main Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("RT 设置")]
    [SerializeField] private int textureWidth = 1920;
    [SerializeField] private int textureHeight = 1080;
    [Tooltip("不填则脚本会创建")]
    [SerializeField] private RenderTexture customRenderTexture;

    private Camera _quadCam;
    private RenderTexture _rt;
    private static readonly int QuadRTId = Shader.PropertyToID("_QuadRT");
    private static readonly int UseQuadRTId = Shader.PropertyToID("_UseQuadRT");

    private void OnEnable()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (quad == null || rippleMaterial == null) return;

        _rt = customRenderTexture != null ? customRenderTexture : new RenderTexture(textureWidth, textureHeight, 24, RenderTextureFormat.ARGB32);
        _rt.name = "QuadCapture";
        if (customRenderTexture == null)
            _rt.Create();

        var go = new GameObject("QuadCaptureCamera");
        go.hideFlags = HideFlags.HideAndDontSave;
        _quadCam = go.AddComponent<Camera>();
        _quadCam.CopyFrom(mainCamera);
        _quadCam.depth = mainCamera.depth - 1f;           // 比主摄像机先画
        _quadCam.cullingMask = 1 << quad.gameObject.layer; // 只画 Quad 所在层
        _quadCam.targetTexture = _rt;
        _quadCam.clearFlags = CameraClearFlags.SolidColor;
        _quadCam.backgroundColor = new Color(0, 0, 0, 0); // 透明背景，不采到背景
        _quadCam.enabled = true;

        rippleMaterial.SetTexture(QuadRTId, _rt);
        rippleMaterial.SetFloat(UseQuadRTId, 1f);
    }

    private void LateUpdate()
    {
        if (_quadCam != null && mainCamera != null)
        {
            _quadCam.transform.SetPositionAndRotation(mainCamera.transform.position, mainCamera.transform.rotation);
            _quadCam.fieldOfView = mainCamera.fieldOfView;
            _quadCam.orthographic = mainCamera.orthographic;
            if (mainCamera.orthographic)
                _quadCam.orthographicSize = mainCamera.orthographicSize;
        }
    }

    private void OnDisable()
    {
        if (rippleMaterial != null)
            rippleMaterial.SetFloat(UseQuadRTId, 0f);
        if (_quadCam != null)
            Destroy(_quadCam.gameObject);
        if (_rt != null && customRenderTexture == null)
        {
            _rt.Release();
            Destroy(_rt);
        }
    }
}
