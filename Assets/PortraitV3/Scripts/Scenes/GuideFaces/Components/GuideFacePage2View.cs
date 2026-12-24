using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Scenes.GuideFaces;
using Scenes.Games.Components;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Scenes.GuideFaces.Components
{
    public class GuideFacePage2View : DataView<GuideFaceViewModel>
    {
        #region GuideFacePage2View

        [SerializeField] private Text countdownT;

        /// <summary> 摄像头视图，用于截图与拍照成功后固定显示该照片。 </summary>
        [SerializeField] private CamView camView;

        [SerializeField] private Button recaptureBtn;
        [SerializeField] private Button nextBtn;

        #region MonoBehaviour

        private void Awake()
        {
            if (recaptureBtn != null)
            {
                recaptureBtn.gameObject.SetActive(false);
                recaptureBtn.onClick.AddListener(OnRecaptureClicked);
            }
        }

        #endregion

        #region Recapture

        private void OnRecaptureClicked()
        {
            if (recaptureBtn != null)
                recaptureBtn.gameObject.SetActive(false);
            if (nextBtn != null)
                nextBtn.interactable = false;
            if (camView != null)
                camView.ResumeLive();
            ShowPage();
        }

        #endregion

        public async void ShowPage()
        {
            Debug.Log("ShowPage called");

            // 拍照保存前，Next 按钮不可点击
            if (nextBtn != null)
                nextBtn.interactable = false;

            // 3 -> 2 -> 1，0 不显示，到 0 时打日志
            for (int i = 3; i >= 0; i--)
            {
                if (i > 0)
                {
                    countdownT.text = i.ToString();
                    // countdownT.gameObject.SetActive(true);
                }
                else
                {
                    countdownT.text = "";
                    // countdownT.gameObject.SetActive(false);
                }

                if (i > 0)
                    await UniTask.Delay(1000);
            }

            Debug.Log("Countdown reached 0");

            // 倒计时结束后，从 CamView 的 WebCamTexture 截图为 PNG（与 GameUiView 一致）
            var webCamTexture = camView.RawImage?.texture as WebCamTexture;
            var texture2D = WebCamUtil.ToTexture2D(webCamTexture);
            string path = null;
            if (texture2D != null)
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                path = Application.persistentDataPath + $"/screenshot_{timestamp}.png";
                await File.WriteAllBytesAsync(path, texture2D.EncodeToPNG());
                // UnityEngine.Object.Destroy(texture2D);
                Debug.Log("Screenshot saved to " + path);
            }
            else
            {
                Debug.LogError("Failed to capture screenshot: camView or WebCamTexture is null.");
            }

            if (texture2D != null && !string.IsNullOrEmpty(path))
            {
                App.Instance.SubjectInfo.FaceTexture = texture2D;
                App.Instance.SubjectInfo.facePath = path;
                // 拍照成功后，CamView 固定显示该照片
                camView.FreezeToTexture(texture2D);
                // 拍照保存成功后，Next 按钮可点击，并显示重拍按钮
                if (nextBtn != null)
                    nextBtn.interactable = true;
                if (recaptureBtn != null)
                    recaptureBtn.gameObject.SetActive(true);
            }
        }

        #endregion
    }
}