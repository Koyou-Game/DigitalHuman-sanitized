using System;
using Cysharp.Threading.Tasks;
using Koyou.Commons.Components;
using Scenes.Games.Components;
using UnityEngine;

namespace Scenes.Games
{
    public class GameManager : DataView<GameAgent>
    {
        #region DataView<GameViewModel>

        private IDisposable _portraitTextureDisposable;

        public override async UniTask LoadData(GameAgent data)
        {
            await base.LoadData(data);

            // 将 generateWorkflowFilename 存储到 GameViewModel 中
            data.GenerateWorkflowFilename = generateWorkflowFilename;
            data.GenderDetectorWorkflowFilename = genderDetectorWorkflowFilename;
            data.EmotionDetectFilename = emotionDetectFilename;

            await uiView.LoadData(data);
            await drivingView.LoadData(data);
            await chatView.LoadData(data);

            _portraitTextureDisposable = Data.ImageTexture.Collect((previous, current, transition) =>
            {
                if (current != null)
                {
                    portraitLm.SetTexture(current);
                }
            });
        }

        public override async UniTask UnloadData()
        {
            _portraitTextureDisposable.Dispose();

            await chatView.UnloadData();
            await drivingView.UnloadData();
            await uiView.UnloadData();
            await base.UnloadData();
        }

        private void OnSendButtonTriggered(string message)
        {
            // 在这里处理发送按钮被触发后的逻辑
            Debug.Log($"GameView received send button trigger with message: {message}");
            // TODO: 添加你的处理逻辑
        }

        #endregion

        #region GameView

        [SerializeField] private GameUiView uiView;

        [Space] [SerializeField] private DrivingView drivingView;
        [SerializeField] private ChatView chatView;

        [Space] [SerializeField] private LiveMesh backgroundLm;
        [SerializeField] private LiveMesh portraitLm;

        [Space] [Tooltip("用于检测图片表情的workflow文件名")] [SerializeField]
        private string emotionDetectFilename;

        [Space] [Tooltip("用于生成初始角色图片的workflow文件名")] [SerializeField]
        private string generateWorkflowFilename;

        [Tooltip("性别检测用workflow文件名")] [SerializeField]
        private string genderDetectorWorkflowFilename;

        #endregion
    }
}