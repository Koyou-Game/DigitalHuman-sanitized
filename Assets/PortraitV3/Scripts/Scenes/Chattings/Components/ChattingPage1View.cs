using Koyou.Frameworks;
using Scenes.GuideHis;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Scenes.Chattings.Components
{
    public class ChattingPage1View : MonoBehaviour
    {
        #region MonoBehaviour

        private void Awake()
        {
            if (homeBtn != null)
            {
                homeBtn.onClick.AddListener(OnHomeClicked);
            }

            // if (resultBtn != null)
            // {
            //     resultBtn.onClick.AddListener(OnResultClicked);
            // }
            if (qrPanelGo != null)
                qrPanelGo.SetActive(false);
        }

        private void Start()
        {
            var subjectInfo = App.Instance.SubjectInfo;
            if (emotionT != null)
                emotionT.text = subjectInfo?.Emotion ?? string.Empty;
            if (feelingT != null)
                feelingT.text = subjectInfo?.Feeling ?? string.Empty;
        }

        #endregion

        #region ChattingPage1View

        [SerializeField] private Button homeBtn;

        // [Space] [SerializeField] private Button resultBtn;

        [FormerlySerializedAs("faceEmotionT")] [Space] [SerializeField] private Text emotionT;
        [FormerlySerializedAs("measureEmotionT")] [SerializeField] private Text feelingT;

        [SerializeField] private GameObject qrPanelGo;
        [SerializeField] private RawImage qrCodeImg;

        private void OnHomeClicked()
        {
            AppStateMachine.Instance.EnqueueState(new GuideHiAppState());
        }

        // private void OnResultClicked()
        // {
        //     AppStateMachine.Instance.EnqueueState(new ResultAppState());
        // }

        public void SetQrCode(Texture2D qrTexture)
        {
            if (qrCodeImg == null || qrPanelGo == null)
                return;

            qrCodeImg.texture = qrTexture;
            qrPanelGo.SetActive(qrTexture != null);
        }

        /// <summary>去掉 RawImage 引用，便于外部 <c>Destroy</c> 纹理。</summary>
        public void ClearQrCode()
        {
            if (qrCodeImg != null)
                qrCodeImg.texture = null;
            if (qrPanelGo != null)
                qrPanelGo.SetActive(false);
        }

        #endregion
    }
}