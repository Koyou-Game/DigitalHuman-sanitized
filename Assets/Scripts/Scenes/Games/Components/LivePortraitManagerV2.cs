using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Scenes.Games.Components
{
    /// <summary>
    /// 先参考原 LivePortraitManager 实现功能
    /// </summary>
    public class LivePortraitManagerV2 : MonoSingleton<LivePortraitManagerV2>
    {
        // [SerializeField] private TimelineManager timelineManager;
        [SerializeField] private WebsocketManager websocketManager;
        [SerializeField] private MainPageImageView mainPageImageView;

        // [Space] [SerializeField] private SlidersManager slidersManager;
        [SerializeField] private AudioManager audioManager;

        [Space] [SerializeField] private RenderTexture drivingImage;

        public RawImage target;

        private bool isFrameQueued = false;

        #region fanhl

        [FormerlySerializedAs("gameView")]
        [Space]
        [SerializeField] public GameManager gameAgent;
        [SerializeField] private LiveMesh portraitLm;

        #endregion

        void Start()
        {
            // timelineManager.OnCursorMovedEvt += OnCursorMoved;
            websocketManager.onTextureReceived += OnTextureReceived;
            // slidersManager.OnValuesChanged += SendImageRequest;
            audioManager.OnAudioDataReceived += OnAudioDataReceived;
        }

        public override void OnDestroy()
        {
            // timelineManager.OnCursorMovedEvt -= OnCursorMoved;
            websocketManager.onTextureReceived -= OnTextureReceived;
            // slidersManager.OnValuesChanged -= SendImageRequest;
            audioManager.OnAudioDataReceived -= OnAudioDataReceived;

            base.OnDestroy();
        }

        private void Update()
        {
            //if(isFrameQueued && !websocketManager.isSendingMessage)
            //{
            //    websocketManager.SendMessage(drivingImage);
            //    isFrameQueued = false;
            //}
        }

        public void Reset()
        {
            if (!websocketManager.isConnected)
            {
                Debug.LogWarning("Websocket is not connected");
                return;
            }

            if (AssetManager.Instance.GetSourceAssetImage() == null)
            {
                Debug.LogWarning("Source asset is not set");
                return;
            }

            websocketManager.Reset();
            SendImageRequest();
        }

        private void OnCursorMoved(int frameIdx, TimelineData __)
        {
            SendImageRequest(frameIdx);
        }

        private void SendImageRequest(int frameIdx)
        {
            TrySendImageRequest(frameIdx);
        }

        private void SendImageRequest()
        {
            TrySendImageRequest(0);
        }

        public bool TrySendImageRequest(int frameIdx)
        {
            if (!websocketManager.isConnected)
            {
                Debug.LogWarning("Websocket is not connected");
                return false;
            }

            if (websocketManager.isSendingMessage)
            {
                isFrameQueued = true;
                return true;
                Debug.LogWarning("Websocket is already sending a message. Message queued!");
            }

            var sourceImage = gameAgent.Data.ImageTexture.Value;
            // Texture2D sourceImage = AssetManager.Instance.GetSourceAssetImage(frameIdx);
            if (sourceImage == null)
            {
                Debug.LogWarning("Source asset is not set");
                return false;
            }

            // target.texture = sourceImage;
            websocketManager.SendSourceImage(sourceImage);
            websocketManager.SendDrivingImage(drivingImage);
            return true;
        }

        private void OnTextureReceived(Texture texture)
        {
            // mainPageImageView.SetSourceAsset((Texture2D)texture);
            portraitLm.SetTexture(texture);
        }

        private void OnAudioDataReceived(float[] audioData)
        {
            // 这里可以处理音频数据，然后发送图像请求
            SendImageRequest();
        }
    }
}