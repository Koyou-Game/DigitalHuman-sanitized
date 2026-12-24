using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Dependencies.Koyou.AiChats.Scripts.Chats;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Scenes.Chatings;
using UnityEngine;
using UnityEngine.UI;

namespace Scenes.Chattings.Components
{
    public class ChatUiView : DataView<ChattingViewModel>
    {
        #region MonoBehaviour

        private void Awake()
        {
            listeningT.enabled = false;
        }

        #endregion

        #region DataView<ChattingViewModel>

        public override async UniTask LoadData(ChattingViewModel data)
        {
            await base.LoadData(data);

            if (voiceBtn != null)
                voiceBtn.OnValueChanged.AddListener(OnVoiceToggled);
        }

        public override async UniTask UnloadData()
        {
            if (voiceBtn != null)
                voiceBtn.OnValueChanged.RemoveListener(OnVoiceToggled);

            _recordCts?.Cancel();
            _recordCts?.Dispose();
            _recordCts = null;

            await base.UnloadData();
        }

        #endregion

        #region ChatUiView

        [SerializeField] private Text chatT;
        [SerializeField] private ToggleButton voiceBtn;
        [SerializeField] private Text listeningT;

        private CancellationTokenSource _recordCts;

        // todo test
        [Space] [SerializeField] private ChatAgent chatAgent;

        /// <summary>
        /// 语音开关变化：开 = 启动录音（最多 5 秒）→ 语音转文字 → 发给 LLM → TTS 播放；关 = 取消录音。
        /// </summary>
        private void OnVoiceToggled(bool isOn)
        {
            listeningT.enabled = isOn;

            if (isOn)
            {
                _recordCts?.Cancel();
                _recordCts?.Dispose();
                _recordCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

                var cts = _recordCts;
                RunVoiceFlow(cts.Token).Forget();
            }
            else
            {
                _recordCts?.Cancel();
            }
        }

        private async UniTaskVoid RunVoiceFlow(CancellationToken token)
        {
            string recordText = null;

            try
            {
                recordText = await chatAgent.Record(token);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("[ChatUiView] 录音被取消（超时或手动取消）");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ChatUiView] 录音过程中发生错误: {ex.Message}");
            }
            finally
            {
                if (voiceBtn != null)
                    voiceBtn.SetOn(false);
            }

            if (string.IsNullOrEmpty(recordText))
                return;

            Debug.Log($"[ChatUiView] 录音识别结果: {recordText}");

            var replyText = await chatAgent.Chat(recordText);

            if (string.IsNullOrEmpty(replyText))
                return;

            Debug.Log($"[ChatUiView] LLM 回复: {replyText}");

            chatT.text = replyText;

            try
            {
                await chatAgent.Speak(replyText);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ChatUiView] 播放回复时发生错误: {ex.Message}");
            }
        }
    }

    #endregion
}