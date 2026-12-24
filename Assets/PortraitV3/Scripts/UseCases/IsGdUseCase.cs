using System;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using UnityEngine;
using UnityEngine.Networking;

namespace UseCases
{
    /// <summary>
    /// is.gd 短链：GET <c>create.php?format=simple&amp;url=...</c>，成功时响应体为短链纯文本，失败以 <c>Error:</c> 开头。
    /// 参考：<see href="https://is.gd/create.php"/>
    /// </summary>
    public static class IsGdUseCase
    {
        private const string CreateEndpoint = "https://is.gd/create.php";

        /// <summary>
        /// 将一条长链接转为 is.gd 短链接。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址</param>
        /// <returns>成功返回短链 URL；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[IsGdUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[IsGdUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            var query =
                "?format=simple&url=" + UnityWebRequest.EscapeURL(longUrl);
            var fullUrl = CreateEndpoint + query;

            using var request = UnityWebRequest.Get(fullUrl);
            await request.SendWebRequest().ToUniTask();

            var responseText = request.downloadHandler?.text?.Trim();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Log.W($"[IsGdUseCase] HTTP 失败: {request.error}，响应: {responseText}");
                return null;
            }

            if (string.IsNullOrEmpty(responseText))
            {
                Log.W("[IsGdUseCase] 响应体为空。");
                return null;
            }

            if (responseText.StartsWith("Error:", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[IsGdUseCase] is.gd 返回错误: {responseText}");
                return null;
            }

            if (!responseText.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !responseText.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[IsGdUseCase] 响应不是有效短链 URL: {responseText}");
                return null;
            }

            Log.N($"[IsGdUseCase] 短链生成成功: {responseText}");
            return responseText;
        }
    }
}
