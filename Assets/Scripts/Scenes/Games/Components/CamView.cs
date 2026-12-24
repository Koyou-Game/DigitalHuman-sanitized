using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Scenes.Games.Components
{
    public class CamView : MonoBehaviour
    {
        #region MonoBehaviour

        private void Awake()
        {
            // 方案二：铺满父物体，允许被父级方形 Mask 裁剪
            aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }

        private void Start()
        {
            StartWebCamAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        void OnDestroy()
        {
            if (_webCamTexture != null)
            {
                _webCamTexture.Stop();
            }
        }

        #endregion

        #region CamView

        [SerializeField] private RawImage rawImage;
        [SerializeField] private AspectRatioFitter aspectRatioFitter;

        /// <summary> 用于显示摄像头/照片的 RawImage，供外部截图等使用。 </summary>
        public RawImage RawImage => rawImage;

        private WebCamTexture _webCamTexture;

        private async UniTask StartWebCamAsync(CancellationToken cancellationToken)
        {
            WebCamDevice[] devices = WebCamTexture.devices;
            Debug.Log($"[CamView] WebCamTexture.devices count = {devices.Length}");
            for (var i = 0; i < devices.Length; i++)
            {
                var d = devices[i];
                Debug.Log($"[CamView] devices[{i}] name={d.name}, isFrontFacing={d.isFrontFacing}");
            }

            if (devices.Length == 0)
            {
                Debug.Log("[CamView] WebCamTexture.devices is empty, skip webcam.");
                return;
            }

            var picked = devices[^1];
            Debug.Log($"[CamView] using last device: {picked.name}");

            _webCamTexture = new WebCamTexture(picked.name)
            {
                name = "webcamTexture"
            };
            rawImage.texture = _webCamTexture;
            rawImage.material.mainTexture = _webCamTexture;
            _webCamTexture.Play();

            await SetupAspectWhenReadyAsync(cancellationToken);
        }

        private async UniTask SetupAspectWhenReadyAsync(CancellationToken cancellationToken)
        {
            while (_webCamTexture != null && _webCamTexture.width <= 16)
            {
                await UniTask.Yield(cancellationToken);
            }

            if (_webCamTexture != null && aspectRatioFitter != null)
            {
                aspectRatioFitter.aspectRatio = (float)_webCamTexture.width / _webCamTexture.height;
            }
        }

        /// <summary> 停止摄像头，将画面固定为指定照片。拍照成功后由 GuideFacePage2View 调用。 </summary>
        public void FreezeToTexture(Texture2D texture)
        {
            if (texture == null || rawImage == null) return;
            if (_webCamTexture != null)
            {
                _webCamTexture.Stop();
                _webCamTexture = null;
            }
            rawImage.texture = texture;
            if (rawImage.material != null)
                rawImage.material.mainTexture = texture;
            if (aspectRatioFitter != null && texture.width > 0)
                aspectRatioFitter.aspectRatio = (float)texture.width / texture.height;
        }

        /// <summary> 恢复实时摄像头画面。重拍时由 GuideFacePage2View 调用。 </summary>
        public void ResumeLive()
        {
            if (rawImage == null) return;
            if (_webCamTexture != null)
                return;
            _webCamTexture = new WebCamTexture { name = "webcamTexture" };
            rawImage.texture = _webCamTexture;
            if (rawImage.material != null)
                rawImage.material.mainTexture = _webCamTexture;
            _webCamTexture.Play();
            SetupAspectWhenReadyAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        #endregion
    }
}
