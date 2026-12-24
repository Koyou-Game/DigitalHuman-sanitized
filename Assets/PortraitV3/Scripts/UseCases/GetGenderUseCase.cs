using Cysharp.Threading.Tasks;
using Koyou.ComfyUI;
using Scenes.Games.Contracts;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 共通：根据本地图片路径获取性别提示（上传到 ComfyUI 后跑性别检测 workflow）。
    /// </summary>
    public static class GetGenderUseCase
    {
        /// <summary>
        /// 上传图片并跑性别检测 workflow，返回 "Male" 或 "Female"。
        /// </summary>
        /// <param name="workflow">性别检测 workflow JSON 字符串</param>
        /// <param name="facePath"></param>
        /// <returns>性别提示字符串，失败返回 null</returns>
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

            string serverFileName = await ComfyUiApi.UploadImage(facePath);
            if (string.IsNullOrEmpty(serverFileName))
            {
                Debug.LogError("Failed to upload image to ComfyUI server");
                return null;
            }

            return await ComfyUiApi.SendPrompt(workflow, GenderDetectorContract.From(serverFileName));
        }
    }
}
