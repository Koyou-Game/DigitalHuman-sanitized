using Koyou.ComfyUI;
using Koyou.Commons;
using Koyou.LivePortrait;
using Scenes.Games.Components;
using UnityEngine;

namespace PortraitV3.Scripts.Components
{
    public class DebugUiView : SingletonMonoBehaviour<DebugUiView>
    {
        #region DebugUiView

        [SerializeField] private Signal comfyUiSignal;
        [SerializeField] private Signal livePortraitSignal;

        private ComfyUiWebSocket.IResponseListener _comfyUiResponseListener;
        private LivePortraitWebSocket.ILivePortraitListener _livePortraitConnectionListener;

        private void Start()
        {
            _comfyUiResponseListener = new ComfyUiResponseListener(this);
            ComfyUiWebSocket.Instance.AddResponseListener(_comfyUiResponseListener);

            _livePortraitConnectionListener = new LivePortraitConnectionListener(this);
            LivePortraitWebSocket.Instance.AddConnectionListener(_livePortraitConnectionListener);
        }

        private void OnDestroy()
        {
            if (_comfyUiResponseListener != null)
            {
                ComfyUiWebSocket.Instance.RemoveResponseListener(_comfyUiResponseListener);
                _comfyUiResponseListener = null;
            }

            if (_livePortraitConnectionListener != null)
            {
                LivePortraitWebSocket.Instance.RemoveConnectionListener(_livePortraitConnectionListener);
                _livePortraitConnectionListener = null;
            }
        }

        private class ComfyUiResponseListener : ComfyUiWebSocket.IResponseListener
        {
            private readonly DebugUiView _owner;

            public ComfyUiResponseListener(DebugUiView owner)
            {
                _owner = owner;
            }

            public void OnResponseReceived(string response)
            {
                if (_owner.comfyUiSignal != null)
                {
                    _owner.comfyUiSignal.State = Signal.SignalState.Success;
                }
            }
        }

        private class LivePortraitConnectionListener : LivePortraitWebSocket.DefaultLivePortraitListener
        {
            private readonly DebugUiView _owner;

            public LivePortraitConnectionListener(DebugUiView owner)
            {
                _owner = owner;
            }

            public override void OnConnect()
            {
                if (_owner.livePortraitSignal != null)
                    _owner.livePortraitSignal.State = Signal.SignalState.Hang;
            }

            public override void OnDisconnect()
            {
                if (_owner.livePortraitSignal != null)
                    _owner.livePortraitSignal.State = Signal.SignalState.Failure;
            }

            public override void OnTextureReceived(Texture texture)
            {
                if (_owner.livePortraitSignal != null)
                    _owner.livePortraitSignal.State = Signal.SignalState.Success;
            }
        }

        #endregion
    }
}