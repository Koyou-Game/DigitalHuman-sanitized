using System;
using System.Collections.Generic;
using System.Net.Http;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Newtonsoft.Json.Linq;

namespace UseCases
{
    /// <summary>
    /// c1n.cn 短链：POST <c>https://c1n.cn/link/short</c>，请求头 <c>token</c>，表单字段 <c>url</c> 等。
    /// </summary>
    public static class C1nUseCase
    {
        private const string ShortenEndpoint = "https://c1n.cn/link/short";

        /// <summary>控制台申请的 token，对应请求头 <c>token</c>。</summary>
        private const string Token = ""; // https://www.c1n.cn/helpCenter/apihelp/api-createSlink

        /// <summary>
        /// 将一条长链接转为 c1n.cn 短链接。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址</param>
        /// <returns>成功返回短链 URL；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[C1nUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[C1nUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            if (string.IsNullOrEmpty(Token))
            {
                Log.W("[C1nUseCase] 未配置 Token，请在 C1nUseCase 中填写控制台 token。");
                return null;
            }

            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                using var request = new HttpRequestMessage(HttpMethod.Post, ShortenEndpoint);
                request.Headers.TryAddWithoutValidation("token", Token);
                request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "url", longUrl },
                    { "key", "" },
                    { "remark", "" },
                    { "expiryDate", "" },
                    { "domainName", "" }
                });

                using var response = await client.SendAsync(request);
                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Log.W($"[C1nUseCase] HTTP {(int)response.StatusCode}: {responseText}");
                    return null;
                }

                if (string.IsNullOrEmpty(responseText))
                {
                    Log.W("[C1nUseCase] 响应体为空。");
                    return null;
                }

                var root = JObject.Parse(responseText);
                if (!IsSuccessCode(root["code"]))
                {
                    var msg = root["msg"]?.Value<string>();
                    Log.W($"[C1nUseCase] 业务失败 code={root["code"]}, msg={msg}，响应: {responseText}");
                    return null;
                }

                var shortUrl = ExtractShortUrl(root["data"]);
                if (string.IsNullOrEmpty(shortUrl))
                {
                    Log.W($"[C1nUseCase] 未解析到短链 data: {responseText}");
                    return null;
                }

                if (!shortUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !shortUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    Log.W($"[C1nUseCase] data 不是有效 URL: {shortUrl}");
                    return null;
                }

                Log.N($"[C1nUseCase] 短链生成成功: {shortUrl}");
                return shortUrl;
            }
            catch (Exception e)
            {
                Log.W($"[C1nUseCase] 异常: {e.Message}");
                return null;
            }
        }

        private static bool IsSuccessCode(JToken codeToken)
        {
            if (codeToken == null || codeToken.Type == JTokenType.Null)
                return false;
            if (codeToken.Type == JTokenType.Integer)
                return codeToken.Value<int>() == 0;
            if (codeToken.Type == JTokenType.String)
                return string.Equals(codeToken.Value<string>(), "0", StringComparison.Ordinal);
            return false;
        }

        private static string ExtractShortUrl(JToken data)
        {
            if (data == null || data.Type == JTokenType.Null)
                return null;

            if (data.Type == JTokenType.String)
                return data.Value<string>()?.Trim();

            if (data.Type == JTokenType.Object)
            {
                return data["url"]?.Value<string>()
                    ?? data["shortUrl"]?.Value<string>()
                    ?? data["link"]?.Value<string>();
            }

            return data.ToString();
        }
    }
}
