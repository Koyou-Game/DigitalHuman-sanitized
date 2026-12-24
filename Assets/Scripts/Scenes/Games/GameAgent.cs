using System;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Koyou.Frameworks;
using Koyou.Reactives;
using UnityEngine;

namespace Scenes.Games
{
    public class GameAgent : BaseViewModel
    {
        #region BaseViewModel

        public override async UniTask LoadData()
        {
            await base.LoadData();
            Log.N("GameViewModel LoadData");

            // 在这里添加加载游戏数据的逻辑
            // 例如：加载游戏配置、玩家数据、关卡信息等
        }

        public override async UniTask UnloadData()
        {
            // 在这里添加卸载游戏数据的逻辑
            // 例如：保存游戏进度、释放资源等

            Log.N("GameViewModel UnloadData");
            await base.UnloadData();
        }

        #endregion

        #region GameAgent

        /// <summary>
        /// 用于生成初始角色图片的workflow文件名
        /// </summary>
        public string GenerateWorkflowFilename { get; set; }

        public string GenderDetectorWorkflowFilename { get; set; }
        public string EmotionDetectFilename { get; set; }

        public Reactive<Texture2D> ImageTexture { get; private set; } = new();

        // 用于触发发送按钮事件的响应式属性
        // todo 用于测试嘴唇同步
        public Reactive<object> PlayTrigger { get; } = new();
        public Reactive<AudioClip> RecordTrigger { get; } = new();

        #endregion

        public string GetGenderDetectorWorkflow()
        {
            var filename = GenderDetectorWorkflowFilename;
            Log.N($"Using workflow file: {filename}");
            if (!filename.EndsWith(".json"))
            {
                filename += ".json";
            }

            // 读取原始文件
            var json = FileUtil.ReadStreamingAssetsFile(filename) ?? throw new Exception("workflow file not found");
            Log.N($"json:{json}");
            return json;
        }

        public string GetEmotionDetectWorkflow()
        {
            var filename = EmotionDetectFilename;
            Log.N($"Using workflow file: {filename}");
            if (!filename.EndsWith(".json"))
            {
                filename += ".json";
            }

            // 读取原始文件
            var json = FileUtil.ReadStreamingAssetsFile(filename) ?? throw new Exception("workflow file not found");
            Log.N($"json:{json}");
            return json;
        }
    }
}