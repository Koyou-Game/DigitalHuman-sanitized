using Cysharp.Threading.Tasks;
using Koyou.ComfyUI;
using Koyou.Commons;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Scenes.Games.Contracts;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 共通：根据 workflow JSON 和 prompt 生成肖像图，下载到本地并返回文件路径。
    /// </summary>
    public static class GeneratePortraitUseCase
    {
        /// <summary>
        /// 用 workflow JSON 填充 seed 与 prompt 后发送到 ComfyUI，获取输出文件 URL 并下载到本地。
        /// </summary>
        /// <param name="workflow">读取到的生成用工作流 JSON 字符串</param>
        /// <param name="prompt">正向提示词，写入节点 6 的 text</param>
        /// <param name="downloadDirectory">下载保存目录，默认 Application.persistentDataPath</param>
        /// <returns>本地文件路径，失败返回 null</returns>
        public static async UniTask<string> Execute(string workflow, string prompt, string downloadDirectory = null)
        {
            if (string.IsNullOrEmpty(workflow))
            {
                Debug.LogError("workflow is null or empty");
                return null;
            }

            downloadDirectory ??= Application.persistentDataPath;

            var jsonObject = JObject.Parse(workflow);
            jsonObject["3"]["inputs"]["seed"] = ComfyUiApi.RandomSeed();
            jsonObject["6"]["inputs"]["text"] += prompt ?? string.Empty;
            var fixedJson = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
            Log.N($"fixedJson:{fixedJson}");

            Log.N("GeneratePortraitUseCase: sending workflow");
            var fileUrl = await ComfyUiApi.SendPromptThenGetOutput(fixedJson, IContract.Text2ImageUrl);
            if (string.IsNullOrEmpty(fileUrl))
            {
                Debug.LogError("Failed to get output file URL from ComfyUI");
                return null;
            }

            Log.N($"fileUrl:{fileUrl}");
            var filePath = await NetUtil.DownloadFile(fileUrl, downloadDirectory);
            Log.N($"filePath:{filePath}");
            return filePath;
        }
    }
}
