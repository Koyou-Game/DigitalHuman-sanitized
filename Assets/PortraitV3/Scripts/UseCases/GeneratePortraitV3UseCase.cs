using System;
using System.Text;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace UseCases
{
    /// <summary>
    /// 直接调用阿里云 DashScope 千问图像生成 API 生图。
    /// https://dashscope.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation
    /// </summary>
    public static class GeneratePortraitV3UseCase
    {
        private const string DashScopeGenerationUrl = "https://dashscope.aliyuncs.com/api/v1/services/aigc/multimodal-generation/generation";
        private const string ModelQwenImage = "qwen-image";
        private const string SizeDefault = "1024*1024";
        private const string NegativePrompt = "人物背影,数字，文字,中文,画面中出现字母,画面中出现留白,画面出现色块,写实,电脑绘图,AI感,色卡,闭眼";

        /// <summary>
        /// DashScope API Key，需在调用前设置（如从配置或 Inspector 注入）。
        /// </summary>
        public const string DashScopeApiKey = "";

        /// <summary>与 prompt 中主色一致：RGB 六位十六进制（无 #）。</summary>
        public static string GetColorHex(Color color) => ColorUtility.ToHtmlStringRGB(color);

        /// <summary>与 <see cref="GetShapeSymbolFromPad"/> 同一分段；prompt 用水彩图形中文描述。</summary>
        private static readonly string[] ShapeNames =
        {
            "圆角四边形",
            "三角形",
            "多缺角三角形",
            "散射尖锐碎片",
            "大圆角五角星",
            "圆弧花瓣",
            "圆弧，四分之三圆",
            "圆形"
        };

        /// <summary>与 <see cref="ShapeNames"/> 一一对应，用于结果页「情绪图形」单字符符号。</summary>
        private static readonly string[] ShapeSymbols =
        {
            "\u25FB", // ◻ 白方
            "\u25B3", // △
            "\u25EC", // ◬ 三角带心/缺角感
            "\u2726", // ✦ 四芒
            "\u2605", // ★
            "\u273F", // ✿ 花形
            "\u25F7", // ◷ 圆缺一角（四分之三圆意象）
            "\u25CF"  // ●
        };

        private static int GetShapeBandIndex(float p)
        {
            if (p >= -1f && p <= 0f)
                return 0;
            if (p >= -2f && p < -1f)
                return 1;
            if (p >= -3f && p < -2f)
                return 2;
            if (p >= -4f && p < -3f)
                return 3;
            if (p >= 0f && p < 1f)
                return 4;
            if (p >= 1f && p < 2f)
                return 5;
            if (p >= 2f && p < 3f)
                return 6;
            if (p >= 3f && p <= 4f)
                return 7;
            return 0;
        }

        /// <summary>与 prompt 中水彩背景图形描述一致：由 PAD 的 P（愉悦）分量分段得到。</summary>
        public static string GetShapeFromPad(Vector3 pad) => ShapeNames[GetShapeBandIndex(pad.x)];

        /// <summary>与 <see cref="GetShapeFromPad"/> 分段一致，返回 UI 用符号（单字）。</summary>
        public static string GetShapeSymbolFromPad(Vector3 pad) => ShapeSymbols[GetShapeBandIndex(pad.x)];

        /// <summary>
        /// 直接调用 DashScope 千问生图接口，根据参数生成 prompt 并下载图片到本地。
        /// </summary>
        /// <param name="gender">性别：Male / Female</param>
        /// <param name="emotion">表情，用于主体表情/氛围</param>
        /// <param name="pad">PAD 情绪向量</param>
        /// <param name="feeling">情绪，PAD 映射出的情感标签</param>
        /// <param name="color">主色调；未指定时使用默认 #7ECF74</param>
        /// <param name="age">年龄（当前暂未用于 prompt，仅透传占位）</param>
        /// <param name="downloadDirectory">下载保存目录，默认 Application.persistentDataPath</param>
        /// <returns>本地文件路径，失败返回 null</returns>
        public static async UniTask<string> Execute(
            string gender,
            string emotion,
            Vector3 pad,
            string feeling,
            Color color,
            int? age = null,
            string downloadDirectory = null
        )
        {
            if (string.IsNullOrEmpty(DashScopeApiKey))
            {
                Log.N("GeneratePortraitV3UseCase: DashScopeApiKey is not set.");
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
            var colorHex = GetColorHex(color);
            var shape = GetShapeFromPad(pad);
            // age is currently not used for prompt generation; kept for future expansion.
            Log.N($"GeneratePortraitV3UseCase.Execute 入参: gender={gender}, emotion={emotion}, feeling={feeling}, age={age}, color={colorHex}, downloadDirectory={downloadDirectory}");

            var p = pad.x;
            var a = pad.y;
            var d = pad.z;

            var cheekSkin = a > 0 ? "脸颊暖色且脸颊通红，人物肤色暖色" : "脸颊冷色且脸颊没有血色，人物肤色冷色";
            string hairLength;
            if (gender == "Male")
                hairLength = d > 0 ? "寸头" : "短碎发";
            else
                hairLength = d > 0 ? "短发" : "长发";

            var promptText = $@"主体描述：生成一个{hairLength}{subject}正面，表情{expression}，情绪{feeling}，{cheekSkin}，睁眼
场景描述：在一片水彩背景中，色调 color#{colorHex}（6位色彩编码），上面有大大小小的水彩画的{shape}，多个大大小小的{shape}，极简，四散在画面上错落有致
定义风格：水彩风格，水渍明细，水彩笔触明显，粗颗粒，朦胧感，梦幻风格，充满童趣，很温馨，背景色和主题色保持一致
色彩：主色调是颜色 color#{colorHex}（6位色彩编码），严格按照主色调 color#{colorHex}（6位色彩编码）出图，同类色之间有微小的渐变
镜头语言：中景，{subject}半身像，正面
氛围词：梦幻
细节修饰：模糊，虚实关系";

            Log.N($"GeneratePortraitV3UseCase promptText:\n{promptText}");

            var requestBody = new JObject
            {
                ["model"] = ModelQwenImage,
                ["input"] = new JObject
                {
                    ["messages"] = new JArray
                    {
                        new JObject
                        {
                            ["role"] = "user",
                            ["content"] = new JArray
                            {
                                new JObject { ["text"] = promptText }
                            }
                        }
                    }
                },
                ["parameters"] = new JObject
                {
                    ["negative_prompt"] = NegativePrompt,
                    ["prompt_extend"] = true,
                    ["watermark"] = false,
                    ["size"] = SizeDefault
                }
            };

            var bodyJson = requestBody.ToString();
            Log.N($"GeneratePortraitV3UseCase: sending request to DashScope");

            var fileUrl = await CallDashScopeGeneration(bodyJson);
            if (string.IsNullOrEmpty(fileUrl))
            {
                Log.N("GeneratePortraitV3UseCase: Failed to get image URL from DashScope.");
                return null;
            }

            Log.N($"fileUrl:{fileUrl}");
            var filePath = await NetUtil.DownloadFile(fileUrl, downloadDirectory);
            Log.N($"filePath:{filePath}");
            return filePath;
        }

        /// <summary>
        /// POST 请求 DashScope 生图接口，解析响应中的图片 URL。
        /// 响应中 URL 路径： output.choices[0].message.content[0].image
        /// </summary>
        private static async UniTask<string> CallDashScopeGeneration(string bodyJson)
        {
            var bodyBytes = Encoding.UTF8.GetBytes(bodyJson);
            using var request = new UnityWebRequest(DashScopeGenerationUrl, "POST");
            request.uploadHandler = new UploadHandlerRaw(bodyBytes);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + DashScopeApiKey);

            await request.SendWebRequest().ToUniTask();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Log.N($"DashScope request failed: {request.error}");
                return null;
            }

            var responseText = request.downloadHandler.text;
            if (string.IsNullOrEmpty(responseText))
            {
                Log.N("DashScope response is empty.");
                return null;
            }

            try
            {
                var json = JObject.Parse(responseText);
                var imageUrl = json["output"]?["choices"]?[0]?["message"]?["content"]?[0]?["image"]?.Value<string>();
                return imageUrl;
            }
            catch (Exception e)
            {
                Log.N($"DashScope response parse error: {e.Message}");
                return null;
            }
        }
    }
}