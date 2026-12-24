using System;
using System.Net.Http;
using System.Text;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Newtonsoft.Json.Linq;

namespace UseCases
{
    /// <summary>
    /// 小码短链：POST <c>https://api.xiaomark.com/v2/sl/link/create</c>，JSON 字段见
    /// <see href="https://xiaomark.com/help/api/shortlink-api-create-link"/>。
    /// </summary>
    public static class XiaoMarkShortUrlUseCase
    {
        private const string CreateEndpoint = "https://api.xiaomark.com/v2/sl/link/create";

        private const string ApiKey = "";
        private const string GroupId = "2ptci7pl";

        /// <summary>
        /// 将一条长链接转为小码短链接。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址（作为 <c>target_url</c>）</param>
        /// <returns>成功返回短链 URL；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[XiaoMarkShortUrlUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[XiaoMarkShortUrlUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var body = new JObject
                {
                    ["apikey"] = ApiKey,
                    ["group_id"] = GroupId,
                    ["target_url"] = longUrl
                };

                using var request = new HttpRequestMessage(HttpMethod.Post, CreateEndpoint);
                request.Content = new StringContent(body.ToString(), Encoding.UTF8, "application/json");

                using var response = await client.SendAsync(request);
                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Log.W($"[XiaoMarkShortUrlUseCase] HTTP {(int)response.StatusCode}: {responseText}");
                    return null;
                }

                if (string.IsNullOrEmpty(responseText))
                {
                    Log.W("[XiaoMarkShortUrlUseCase] 响应体为空。");
                    return null;
                }

                var root = JObject.Parse(responseText);
                if (!IsSuccessCode(root["code"]))
                {
                    var msg = root["message"]?.Value<string>();
                    Log.W($"[XiaoMarkShortUrlUseCase] 业务失败 code={root["code"]}, message={msg}，响应: {responseText}");
                    return null;
                }

                var shortUrl = root["data"]?["link_url"]?.Value<string>()?.Trim();
                if (string.IsNullOrEmpty(shortUrl))
                {
                    Log.W($"[XiaoMarkShortUrlUseCase] 未解析到 data.link_url: {responseText}");
                    return null;
                }

                if (!shortUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !shortUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    Log.W($"[XiaoMarkShortUrlUseCase] link_url 不是有效 URL: {shortUrl}");
                    return null;
                }

                Log.N($"[XiaoMarkShortUrlUseCase] 短链生成成功: {shortUrl}");
                return shortUrl;
            }
            catch (Exception e)
            {
                Log.W($"[XiaoMarkShortUrlUseCase] 异常: {e.Message}");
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
    }
}
