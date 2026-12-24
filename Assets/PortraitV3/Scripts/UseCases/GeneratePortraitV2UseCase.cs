using Cysharp.Threading.Tasks;
using Koyou.ComfyUI;
using Koyou.ComfyUI.Contracts;
using Koyou.Commons;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 根据 workflow JSON 和 prompt 生成肖像图（V2），下载到本地并返回文件路径。
    ///
    /// 这里用最新的 nunchaku-qwen-image-lora
    /// </summary>
    public static class GeneratePortraitV2UseCase
    {
        /// <summary>
        /// 用 workflow JSON 填充 seed 与 prompt 后发送到 ComfyUI，获取输出文件 URL 并下载到本地。
        /// </summary>
        /// <param name="gender">性别：Male / Female</param>
        /// <param name="emotion">表情，用于主体表情/氛围</param>
        /// <param name="feeling">情绪，PAD 映射出的情感标签，用于进一步描述情绪</param>
        /// <param name="pad">pad</param>
        /// <param name="color">主色调，用于场景与色彩描述；null 时使用默认 #7ECF74</param>
        /// <param name="downloadDirectory">下载保存目录，默认 Application.persistentDataPath</param>
        /// <returns>本地文件路径，失败返回 null</returns>
        public static async UniTask<string> Execute(
            string gender,
            string emotion,
            Vector3 pad,
            string feeling,
            Color color,
            string downloadDirectory = null
        )
        {
            var filename = "nunchaku-qwen-image-lora".EnsureExtension("json");
            var workflow = FileUtil.ReadStreamingAssetsFile(filename);

            if (string.IsNullOrEmpty(workflow))
            {
                Debug.LogError("workflow is null or empty");
                return null;
            }

            downloadDirectory ??= Application.persistentDataPath;

            var subject = gender switch
            {
                "Male" => "男孩",
                "Female" => "女孩",
                _ => "男孩"
            };
            var expression = emotion.Trim();
            var colorHex = ColorUtility.ToHtmlStringRGB(color);
            Log.N($"GeneratePortraitV2UseCase.Execute 入参: gender={gender}, emotion={emotion}, feeling={feeling}, color={colorHex}, downloadDirectory={downloadDirectory}");

            var p = pad.x;
            var a = pad.y;
            var d = pad.z;

            var cheekSkin = a > 0 ? "脸颊暖色且脸颊通红，人物肤色暖色" : "脸颊冷色且脸颊没有血色，人物肤色冷色";
            var hairLength = d > 0 ? "长发" : "短发";

            string shape;
            if (p >= -1f && p <= 0f)
                shape = "圆角四边形";
            else if (p >= -2f && p < -1f)
                shape = "三角形";
            else if (p >= -3f && p < -2f)
                shape = "多缺角三角形";
            else if (p >= -4f && p < -3f)
                shape = "散射尖锐碎片";
            else if (p >= 0f && p < 1f)
                shape = "大圆角五角星";
            else if (p >= 1f && p < 2f)
                shape = "圆弧花瓣";
            else if (p >= 2f && p < 3f)
                shape = "圆弧，四分之三圆";
            else if (p >= 3f && p <= 4f)
                shape = "圆形";
            else
                shape = "圆角四边形";

            var jsonObject = JObject.Parse(workflow);
            // jsonObject["3"]["inputs"]["seed"] = ComfyUiApi.RandomSeed();
            jsonObject["9"]["inputs"]["text"] =
                $@"主色调： color #{colorHex}
主体描述：生成一个{hairLength}{subject}，表情{expression}，情绪{feeling}，{cheekSkin}
场景描述：在一片朦胧的渐变色的环境里，纯色色调： color #{colorHex}，上面有大大小小的水彩画的{shape}，多个大大小小的{shape}，极简，四散在画面上错落有致
定义风格：水彩风格，水渍明细，水彩笔触明显，粗颗粒，朦胧感，梦幻风格，充满童趣，很温馨，主色调： color #{colorHex}，背景色和主题色保持一致
镜头语言：中景，{subject}半身像，正面
氛围词： 梦幻
细节修饰： 模糊，虚实关系";
            var fixedJson = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);
            Log.N($"fixedJson:{fixedJson}");

            Log.N("GeneratePortraitV2UseCase: sending workflow");
            var fileUrl = await ComfyUiApi.SendPrompt(fixedJson, Text2ImageUrlContractV2.Default);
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