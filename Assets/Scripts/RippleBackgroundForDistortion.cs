using UnityEngine;

/// <summary>
/// URP 的 Scene Color / Opaque Texture 不含透明物体（如 Sprite），涟漪 Shader 若只采样它则看不到 Sprite。
/// 本脚本用一台与主相机同步的辅助相机，先渲染到 RT（从主相机剔除指定层，通常只放涟漪 Quad），
/// 再把 RT 传给材质，使 Shader 采样后景时包含 Sprite。
/// </summary>
public class RippleBackgroundForDistortion : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Renderer rippleRenderer;
    [SerializeField] private Material rippleMaterialOverride;

    [Tooltip("从「后景采集」里剔除的层；请把涟漪 Quad 单独放到这些层上（例如 User Layer 8）")]
    [SerializeField] private LayerMask excludeFromBackgroundCapture;

    [SerializeField] private int depthBufferBits = 24;

    private Camera _bgCam;
    private RenderTexture _rt;
    private Material _mat;
    private static readonly int BackgroundRTId = Shader.PropertyToID("_BackgroundRT");
    private static readonly int UseBackgroundRTId = Shader.PropertyToID("_UseBackgroundRT");

    private void OnEnable()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        if (rippleRenderer != null)
            _mat = rippleMaterialOverride != null ? rippleMaterialOverride : rippleRenderer.material;
        else if (rippleMaterialOverride != null)
            _mat = rippleMaterialOverride;

        if (mainCamera == null || _mat == null)
            return;

        var go = new GameObject("RippleBackgroundCamera");
        go.hideFlags = HideFlags.HideAndDontSave;
        _bgCam = go.AddComponent<Camera>();
        _bgCam.CopyFrom(mainCamera);
        _bgCam.depth = mainCamera.depth - 1f;
        _bgCam.clearFlags = mainCamera.clearFlags;
        _bgCam.backgroundColor = mainCamera.backgroundColor;
        _bgCam.cullingMask = mainCamera.cullingMask & ~excludeFromBackgroundCapture;
        _bgCam.targetTexture = null;
        _bgCam.enabled = true;

        EnsureRenderTarget();
        _bgCam.targetTexture = _rt;

        _mat.SetTexture(BackgroundRTId, _rt);
        _mat.SetFloat(UseBackgroundRTId, 1f);

        SyncFromMain();
    }

    private void SyncFromMain()
    {
        if (_bgCam == null || mainCamera == null)
            return;

        _bgCam.transform.SetPositionAndRotation(mainCamera.transform.position, mainCamera.transform.rotation);
        _bgCam.fieldOfView = mainCamera.fieldOfView;
        _bgCam.nearClipPlane = mainCamera.nearClipPlane;
        _bgCam.farClipPlane = mainCamera.farClipPlane;
        _bgCam.orthographic = mainCamera.orthographic;
        if (mainCamera.orthographic)
            _bgCam.orthographicSize = mainCamera.orthographicSize;
        _bgCam.rect = mainCamera.rect;
        _bgCam.pixelRect = mainCamera.pixelRect;
        _bgCam.cullingMask = mainCamera.cullingMask & ~excludeFromBackgroundCapture;
    }

    private void OnDisable()
    {
        if (_mat != null)
            _mat.SetFloat(UseBackgroundRTId, 0f);

        if (_bgCam != null)
        {
            _bgCam.targetTexture = null;
            Destroy(_bgCam.gameObject);
            _bgCam = null;
        }

        ReleaseRt();
    }

    private void LateUpdate()
    {
        if (_bgCam == null || mainCamera == null)
            return;

        SyncFromMain();
        EnsureRenderTarget();
    }

    private void EnsureRenderTarget()
    {
        int w = Mathf.Max(1, mainCamera.pixelWidth);
        int h = Mathf.Max(1, mainCamera.pixelHeight);
        if (_rt != null && (_rt.width != w || _rt.height != h))
        {
            _bgCam.targetTexture = null;
            ReleaseRt();
        }

        if (_rt == null)
        {
            var fmt = mainCamera.allowHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.ARGB32;
            _rt = new RenderTexture(w, h, depthBufferBits, fmt) { name = "RippleBackgroundRT" };
            _rt.Create();
            if (_bgCam != null)
                _bgCam.targetTexture = _rt;
            if (_mat != null)
                _mat.SetTexture(BackgroundRTId, _rt);
        }
    }

    private void ReleaseRt()
    {
        if (_rt == null)
            return;
        _rt.Release();
        Destroy(_rt);
        _rt = null;
    }

}
