using System;
using System.Linq;
using AlibabaCloud.OpenApiClient.Models;
using AlibabaCloud.SDK.Facebody20191230;
using AlibabaCloud.SDK.Facebody20191230.Models;
using AlibabaCloud.TeaUtil;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 情绪 V2：基于阿里云 Facebody RecognizeExpression 接口，返回情感中文名。
    ///
    /// 识别结果与接口返回英文 key 对应：
    /// neutral / happiness / surprise / sadness / anger / disgust / fear
    /// </summary>
    public static class GetEmotionV2UseCase
    {
        private const string Endpoint = "facebody.cn-shanghai.aliyuncs.com";

        private static Client CreateClient(string accessKeyId, string accessKeySecret)
        {
            var config = new Config
            {
                AccessKeyId = accessKeyId,
                AccessKeySecret = accessKeySecret,
                Endpoint = Endpoint
            };

            return new Client(config);
        }

        /// <summary>
        /// V2 主入口：识别表情并映射为中文情绪名。
        /// 无法识别时返回 null。
        /// </summary>
        public static async UniTask<string> Execute(string facePath)
        {
            if (string.IsNullOrWhiteSpace(facePath))
            {
                Debug.LogError("[GetEmotionV2UseCase] facePath is null or empty");
                return null;
            }

            // 在本地填写阿里云 AccessKey，不要把真实密钥提交进仓库。
            const string accessKeyId = "";
            const string accessKeySecret = "";

            try
            {
                // 1) 上传到 OSS，拿到可访问 URL
                var imageUrl = await OssUploadUseCase.Execute(facePath);
                if (string.IsNullOrEmpty(imageUrl))
                {
                    Debug.LogError($"[GetEmotionV2UseCase] 无法获取可用的图片 URL，原始路径: {facePath}");
                    return null;
                }

                // 2) 调用 Facebody RecognizeExpression
                var client = CreateClient(accessKeyId, accessKeySecret);
                var request = new RecognizeExpressionRequest
                {
                    ImageURL = imageUrl
                };

                // 按你的要求使用 RecognizeExpressionAsync
                var response = await client.RecognizeExpressionAsync(request);

                // 3) 从 Data.Elements 中取最高概率的 Expression
                // 返回 Expression 取值：neutral / happiness / surprise / sadness / anger / disgust / fear
                var json = Common.ToJSONString(response.Body);
                Debug.Log($"[GetEmotionV2UseCase] RecognizeExpressionAsync response.Body: {json}");

                var expressionEn = response.Body.Data.Elements.FirstOrDefault()?.Expression;

                // 4) 英文 key -> 中文情绪
                return ExpressionEnToChinese(expressionEn);
            }
            catch (Exception e)
            {
                Debug.LogError($"[GetEmotionV2UseCase] 情绪识别失败: {e.Message}\n{e.StackTrace}");
                return null;
            }
        }

        private static string ExpressionEnToChinese(string expressionEn)
        {
            if (string.IsNullOrEmpty(expressionEn))
                return expressionEn;

            return expressionEn.Trim().ToLowerInvariant() switch
            {
                // "neutral" => "中性",
                "neutral" => "平静",
                "happiness" => "高兴",
                "surprise" => "惊讶",
                "sadness" => "伤心",
                "anger" => "生气",
                "disgust" => "厌恶",
                "fear" => "害怕",
                "pouty" => "嘟嘴",
                "grimace" => "鬼脸",
                _ => expressionEn
            };
        }
    }
}