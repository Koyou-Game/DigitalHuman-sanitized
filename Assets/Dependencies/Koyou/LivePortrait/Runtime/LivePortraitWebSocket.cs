using System;
using System.Collections.Generic;
using Koyou.Commons;
using NativeWebSocket;
using UnityEngine;

namespace Koyou.LivePortrait
{
    /// <summary>
    /// LivePortrait WebSocket client.
    /// Architecture mirrors WebsocketManager; connection and message handling follow ComfyUiWebSocket (ClientWebSocket + async receive loop + listeners).
    ///
    /// todo 之前改成 ComfyUiWebSocket 的形式
    /// </summary>
    public class LivePortraitWebSocket : SingletonMonoBehaviour<LivePortraitWebSocket>
    {
        #region MonoBehaviour

        public async void Start()
        {
            _websocket = new WebSocket(url);
            _websocket.OnOpen += () =>
            {
                Debug.Log("Connection open!");
                isConnected = true;

                NotifyConnect();

                Reset();
            };

            _websocket.OnError += (e) =>
            {
                isConnected = false;
                NotifyDisconnect();
                Debug.Log("Error! " + e);
            };

            _websocket.OnClose += (e) =>
            {
                Debug.Log("Connection closed!");
                isConnected = false;

                NotifyDisconnect();
            };

            _websocket.OnMessage += (bytes) =>
            {
                isSendingMessage = false;
                NotifyTextureReceived(TextureUtil.BytesToTexture(bytes));
            };
            await _websocket.Connect();
        }

        public void Update()
        {
            if (!isConnected)
            {
                return;
            }

#if !UNITY_WEBGL || UNITY_EDITOR
            _websocket.DispatchMessageQueue();
#endif

            //if (shouldSendStream && !_waitMessage)
            //{
            //    _waitMessage = true;
            //    SendMessage();
            //}
        }

        #endregion

        #region LivePortraitWebSocket

        private readonly List<ILivePortraitListener> _connectionListeners = new List<ILivePortraitListener>();

        public void AddConnectionListener(ILivePortraitListener listener)
        {
            if (listener != null && !_connectionListeners.Contains(listener))
                _connectionListeners.Add(listener);
        }

        public void RemoveConnectionListener(ILivePortraitListener listener)
        {
            if (listener != null)
                _connectionListeners.Remove(listener);
        }

        private void NotifyConnect()
        {
            for (int i = _connectionListeners.Count - 1; i >= 0; i--)
                _connectionListeners[i].OnConnect();
        }

        private void NotifyDisconnect()
        {
            for (int i = _connectionListeners.Count - 1; i >= 0; i--)
                _connectionListeners[i].OnDisconnect();
        }

        private void NotifyTextureReceived(Texture texture)
        {
            for (int i = _connectionListeners.Count - 1; i >= 0; i--)
                _connectionListeners[i].OnTextureReceived(texture);
        }

        [SerializeField] private string url = "ws://127.0.0.1:9870";

        [HideInInspector] public bool isConnected;
        [HideInInspector] public bool isSendingMessage;

        private WebSocket _websocket;


        public void TryConnect()
        {
            if (isConnected)
            {
                return;
            }

            _websocket.Connect();
        }

        public void Reset()
        {
            _websocket.SendText("RESET");
        }

        public void SendSourceImage(Texture2D sourceAsset)
        {
            // Debug.Log("Sending Source Image...");
            var bytes = sourceAsset.EncodeToJPG();

            //Append 0 to the beginning of the byte array to indicate that this is a source image
            byte[] newBytes = new byte[bytes.Length + 1];
            newBytes[0] = 0;
            Array.Copy(bytes, 0, newBytes, 1, bytes.Length);

            _websocket.Send(newBytes);
        }

        public void SendDrivingImage(RenderTexture drivingImage)
        {
            // Debug.Log("Sending Driving Image...");
            isSendingMessage = true;

            var bytes = TextureUtil.TextureToBytes(drivingImage);

            //Append 1 to the beginning of the byte array to indicate that this is a driving image
            byte[] newBytes = new byte[bytes.Length + 1];
            newBytes[0] = 1;
            Array.Copy(bytes, 0, newBytes, 1, bytes.Length);

            _websocket.Send(newBytes);
        }

        #endregion

        #region Listener

        /// <summary>
        /// Listener for WebSocket connection state and texture received.
        /// </summary>
        public interface ILivePortraitListener
        {
            void OnConnect();
            void OnDisconnect();
            void OnTextureReceived(Texture texture);
        }

        /// <summary>
        /// Default implementation of <see cref="ILivePortraitListener"/> with empty methods.
        /// Inherit from this and override only the methods you need.
        /// </summary>
        public class DefaultLivePortraitListener : ILivePortraitListener
        {
            public virtual void OnConnect() { }

            public virtual void OnDisconnect() { }

            public virtual void OnTextureReceived(Texture texture) { }
        }

        #endregion
    }
}