using System;
using System.Text;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using UnityEngine;
using UnityEngine.Networking;

namespace UseCases
{
    /// <summary>
    /// shorturl.at 网页短链：POST <c>shortener.php</c>，表单字段 <c>u</c>。
    /// 返回 HTML，从 <c>id="shortenurl"</c> 的 input 解析短链（非官方 JSON API）。
    /// </summary>
    public static class ShorturlUseCase
    {
        private const string ShortenerEndpoint = "https://www.shorturl.at/shortener.php";
        private const string Referer = "https://www.shorturl.at/";

        private static readonly Regex ShortUrlInputRegex = new Regex(
            @"<input[^>]*id=[""']shortenurl[""'][^>]*value=[""']([^""']+)[""']",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// 将一条长链接转为 shorturl.at 短链接。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址</param>
        /// <returns>成功返回短链 URL；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[ShorturlUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[ShorturlUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            var postData = "u=" + UnityWebRequest.EscapeURL(longUrl);
            var bodyBytes = Encoding.UTF8.GetBytes(postData);

            using var request = new UnityWebRequest(ShortenerEndpoint, UnityWebRequest.kHttpVerbPOST);
            request.uploadHandler = new UploadHandlerRaw(bodyBytes);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");
            request.SetRequestHeader("Referer", Referer);

            await request.SendWebRequest().ToUniTask();

            var responseText = request.downloadHandler?.text;
            if (request.result != UnityWebRequest.Result.Success)
            {
                Log.W($"[ShorturlUseCase] HTTP 失败: {request.error}，响应: {responseText}");
                return null;
            }

            if (string.IsNullOrEmpty(responseText))
            {
                Log.W("[ShorturlUseCase] 响应体为空。");
                return null;
            }

            var m = ShortUrlInputRegex.Match(responseText);
            if (!m.Success || m.Groups.Count < 2)
            {
                Log.W("[ShorturlUseCase] 未在 HTML 中解析到 shortenurl（可能为错误页或被拦截）。");
                return null;
            }

            var shortUrl = m.Groups[1].Value?.Trim();
            if (string.IsNullOrEmpty(shortUrl) ||
                (!shortUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                 !shortUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
            {
                Log.W($"[ShorturlUseCase] 解析到的短链无效: {shortUrl}");
                return null;
            }

            Log.N($"[ShorturlUseCase] 短链生成成功: {shortUrl}");
            return shortUrl;
        }
    }
}
