using Cysharp.Threading.Tasks;
using Koyou.ComfyUI;
using Koyou.Commons;
using PortraitV3.Scripts.Utils;
using Scenes.Games.Contracts;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 共通：根据本地图片路径获取情感提示（上传到 ComfyUI 后跑情感检测 workflow）。
    /// </summary>
    public static class GetEmotionUseCase
    {
        /// <summary>
        /// 上传图片并跑情感检测 workflow，返回情感结果。
        /// </summary>
        /// <param name="workflow">情感检测 workflow JSON 字符串</param>
        /// <param name="facePath">本地图片路径</param>
        /// <returns>情感提示字符串（中文），失败返回 null</returns>
        public static async UniTask<string> Execute(string workflow, string facePath)
        {
            if (string.IsNullOrEmpty(facePath))
            {
                Debug.LogError("savedPath is null or empty");
                return null;
            }

            if (string.IsNullOrEmpty(workflow))
            {
                Debug.LogError("workflow is null or empty");
                return null;
            }

            Log.N($"GetEmotionUseCase savedPath:{facePath}");

            var serverFileName = await ComfyUiApi.UploadImage(facePath);
            if (string.IsNullOrEmpty(serverFileName))
            {
                Debug.LogError("Failed to upload image to ComfyUI server");
                return null;
            }

            // 发送情感检测请求
            // 拿到 ComfyUI 服务器返回的情感结果
            var emotionEn = await ComfyUiApi.SendPrompt(workflow, new EmotionDetectContract(serverFileName));
            var emotion = EmotionUtil.ToChinese(emotionEn);
            Log.N($"emotionEn:{emotionEn} emotion:{emotion}");
            return emotion;
        }
    }
}