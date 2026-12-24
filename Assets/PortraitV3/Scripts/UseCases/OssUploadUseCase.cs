using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Aliyun.OSS;
using UnityEngine;

namespace UseCases
{
    /// <summary>
    /// 上传图片到 OSS，返回可访问的 URL（预签名）。
    /// 如果传入的是 http/https URL，则直接返回原值（不重复上传）。
    /// </summary>
    public static class OssUploadUseCase
    {
        private const string OssEndpoint = "oss-cn-shanghai.aliyuncs.com";
        private const string OssBucketName = "digitalhuman-face";

        // 在本地填写阿里云 AccessKey，不要把真实密钥提交进仓库。
        private const string AccessKeyId = "";
        private const string AccessKeySecret = "";

        public static UniTask<string> Execute(string facePath)
        {
            if (string.IsNullOrWhiteSpace(facePath))
            {
                return UniTask.FromResult<string>(null);
            }

            // URL 直接返回，避免重复上传
            if (facePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                facePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Debug.Log($"[OssUploadUseCase] facePath 已是 URL，跳过上传: {facePath}");
                return UniTask.FromResult(facePath);
            }

            if (!File.Exists(facePath))
            {
                Debug.LogError($"[OssUploadUseCase] 本地文件不存在: {facePath}");
                return UniTask.FromResult<string>(null);
            }

            try
            {
                var objectKey = Path.GetFileName(facePath);
                var localFileInfo = new FileInfo(facePath);

                Debug.Log(
                    $"[OssUploadUseCase] 准备上传到 OSS。endpoint={OssEndpoint}, bucket={OssBucketName}, key={objectKey}, size={localFileInfo.Length} bytes, path={facePath}");

                var ossClient = new OssClient(OssEndpoint, AccessKeyId, AccessKeySecret);

                // PutObject 本身是同步的；通过 UniTask 包一层，便于在外部保持 await 风格调用。
                using var fileStream = File.OpenRead(facePath);
                var putResult = ossClient.PutObject(OssBucketName, objectKey, fileStream);

                // 生成签名 URL（适用于 Bucket 私有读；注意签名链接有过期时间）
                var expiration = DateTime.UtcNow.AddMinutes(30);
                var signedReq = new GeneratePresignedUriRequest(OssBucketName, objectKey, SignHttpMethod.Get)
                {
                    Expiration = expiration
                };

                var signedUri = ossClient.GeneratePresignedUri(signedReq);
                var signedUrl = signedUri.ToString();

                Debug.Log(
                    $"[OssUploadUseCase] OSS 上传成功。etag={putResult?.ETag}, signedUrl(expiresUtc)={expiration:o}, url= {signedUrl}");
                return UniTask.FromResult(signedUrl);
            }
            catch (Exception e)
            {
                Debug.LogError($"[OssUploadUseCase] 上传到 OSS 失败: {e.Message}\n{e.StackTrace}");
                return UniTask.FromResult<string>(null);
            }
        }
    }
}

