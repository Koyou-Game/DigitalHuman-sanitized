using System;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Koyou.Commons.Components;
using R3;
using UnityEngine;

namespace Scenes.Games.Components
{
    public class ChatView : DataView<GameAgent>
    {
        #region DataView<GameViewModel>

        public override async UniTask LoadData(GameAgent data)
        {
            await base.LoadData(data);
            _recordTriggerDisposable = Data.RecordTrigger.AsFlow()
                .Skip(1)
                .Subscribe(tuple => { RecognizeAudioClip(tuple.Item2); });
        }

        public override async UniTask UnloadData()
        {
            _recordTriggerDisposable?.Dispose();
            await base.UnloadData();
        }

        #endregion

        #region ChatView

        /// <summary>
        /// 旧聊天入口
        /// </summary>
        [SerializeField] private ChatSample chatSample;

        /// <summary>
        /// 聊天配置
        /// </summary>
        [SerializeField] private ChatSetting m_ChatSettings;

        private IDisposable _recordTriggerDisposable;

        private void RecognizeAudioClip(AudioClip clip)
        {
            m_ChatSettings.m_SpeechToText.SpeechToText(clip, DealingTextCallback);
        }

        private void DealingTextCallback(string _msg)
        {
            // m_RecordTips.text = _msg;
            // StartCoroutine(SetTextVisible(m_RecordTips));
            //自动发送
            // if (m_AutoSend)
            // {
            chatSample.SendData(_msg);
            //     return;
            // }

            // m_InputWord.text = _msg;
        }

        public void UpdatePrompt(
            [CanBeNull] string emotion = null
        )
        {
            m_ChatSettings.m_ChatModel.UpdateEmotion(emotion);
        }

        #endregion
    }
}