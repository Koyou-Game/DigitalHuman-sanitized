using System;
using System.Linq;
using AlibabaCloud.OpenApiClient.Models;
using AlibabaCloud.SDK.Facebody20191230;
using AlibabaCloud.SDK.Facebody20191230.Models;
using AlibabaCloud.TeaUtil;
using AlibabaCloud.TeaUtil.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 根据人脸图片调用阿里云 Facebody RecognizeFace 接口，返回性别提示。
    /// </summary>
    public static class GetFaceInfoUseCase
    {
        public sealed class FaceInfoResult
        {
            public int? Age { get; set; }

            // 返回性别英文值：Male / Female
            public string GenderEn { get; set; }
        }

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
        /// 返回 { age, genderEn }（genderEn: "Male" / "Female"）
        /// 无法识别时返回 null
        /// </summary>
        public static async UniTask<FaceInfoResult> Execute(string facePath)
        {
            if (string.IsNullOrWhiteSpace(facePath))
            {
                return null;
            }

            // 在本地填写阿里云 AccessKey，不要把真实密钥提交进仓库。
            const string accessKeyId = "";
            const string accessKeySecret = "";

            try
            {
                // 1. 将本地路径上传到 OSS，得到公网 URL
                string imageUrl = await OssUploadUseCase.Execute(facePath);
                if (string.IsNullOrEmpty(imageUrl))
                {
                    Debug.LogError($"[GetFaceInfoUseCase] 无法获取可用的图片 URL，原始路径: {facePath}");
                    return null;
                }

                var client = CreateClient(accessKeyId, accessKeySecret);

                var request = new RecognizeFaceRequest
                {
                    ImageURL = imageUrl,
                    Age = true,
                    Gender = true,
                };

                // 使用 WithOptions 以保持与新版 SDK 示例一致
                var runtime = new RuntimeOptions();

                var response = await client.RecognizeFaceWithOptionsAsync(request, runtime);
                // 为了避免直接依赖具体响应模型结构，这里通过 JSON 解析字段。
                var json = Common.ToJSONString(response.Body);

                // 打印完整响应，便于排查字段结构（注意：正式环境可移除以避免日志过多）
                Debug.Log($"[GetFaceInfoUseCase] RecognizeFace response body: {json}");

                var recognizeFaceResponseBodyData = response.Body.Data;
                var age = recognizeFaceResponseBodyData.AgeList.FirstOrDefault();
                var genderValue = recognizeFaceResponseBodyData.GenderList.FirstOrDefault();

                var genderEn = genderValue == 1 ? "Male" : "Female";

                // 优先用 JSON 结构里 Age.Value；取不到则退回 SDK 模型里的 ageObj。
                var ageValue = age;

                return new FaceInfoResult
                {
                    Age = ageValue,
                    GenderEn = genderEn
                };
            }
            catch (Exception e)
            {
                Debug.LogError($"[GetFaceInfoUseCase] 人脸识别失败: {e.Message}\n{e.StackTrace}");
                return null;
            }
        }
    }
}