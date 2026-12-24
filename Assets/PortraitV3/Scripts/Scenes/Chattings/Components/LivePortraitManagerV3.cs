using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Koyou.Commons.Components;
using Koyou.LivePortrait;
using PortraitV3.Scripts.Scenes.Chatings;
using R3;
using Scenes.Games.Components;
using UnityEngine;
using UnityEngine.Serialization;

namespace Scenes.Chattings.Components
{
    /// <summary>
    /// LivePortraitManagerV3 负责管理直播画像的生成和更新流程。
    /// 
    /// 输入 原始图片 + 表情
    /// 输出 表情图片
    /// </summary>
    public class LivePortraitManagerV3 : DataView<ChattingViewModel>
    {
        #region DataView<ChattingViewModel>

        public override async UniTask LoadData(ChattingViewModel data)
        {
            await base.LoadData(data);

            // Data.SourceTexture.Collect((_, current, _) =>
            // {
            //     if (current == null) return;
            //     Log.N($"Source texture changed: {current}");
            //     LivePortraitWebSocket.Instance.SendSourceImage(current);
            // }).AddTo(_disposable);

            _textureListener = new TextureReceivedListener(this);
            LivePortraitWebSocket.Instance.AddConnectionListener(_textureListener);
        }

        public override async UniTask UnloadData()
        {
            if (_textureListener != null)
            {
                LivePortraitWebSocket.Instance.RemoveConnectionListener(_textureListener);
                _textureListener = null;
            }
            _portraitTextureReceivedOnce = false;
            _disposable?.Dispose();
            await base.UnloadData();
        }

        #endregion

        #region LivePortraitManagerV3

        [FormerlySerializedAs("audioSource")] [SerializeField] private AudioSource drivingAs;
        [SerializeField] private LiveMesh portraitLm;

        [Space] [SerializeField] private RenderTexture drivingTexture;

        private readonly CompositeDisposable _disposable = new();
        private LivePortraitWebSocket.DefaultLivePortraitListener _textureListener;
        private int _lastDrivingImageFrame = -1;
        private bool _portraitTextureReceivedOnce;

        /// <summary>
        /// 当驱动图像变化时，触发此方法。
        /// 可由多处调用；同一帧内仅会实际发送一次（本帧已调用过则直接 return）。
        /// </summary>
        public void OnDrivingImageChanged()
        {
            if (_lastDrivingImageFrame == Time.frameCount) return;
            _lastDrivingImageFrame = Time.frameCount;

            var sourceTexture = Data.SourceTexture.Value;
            if (sourceTexture == null) return;
            // if (drivingAs == null || !drivingAs.isPlaying) return;
            LivePortraitWebSocket.Instance.SendSourceImage(sourceTexture);
            LivePortraitWebSocket.Instance.SendDrivingImage(drivingTexture);
        }

        private void OnPortraitTextureReceived(Texture texture)
        {
            if (!_portraitTextureReceivedOnce)
            {
                _portraitTextureReceivedOnce = true;
                return;
            }
            // Log.N($"Received portrait texture: {texture}");
            portraitLm.SetTexture(texture);
        }

        private class TextureReceivedListener : LivePortraitWebSocket.DefaultLivePortraitListener
        {
            private readonly LivePortraitManagerV3 _owner;

            public TextureReceivedListener(LivePortraitManagerV3 owner) => _owner = owner;

            public override void OnTextureReceived(Texture texture) => _owner.OnPortraitTextureReceived(texture);
        }

        #endregion
    }
}