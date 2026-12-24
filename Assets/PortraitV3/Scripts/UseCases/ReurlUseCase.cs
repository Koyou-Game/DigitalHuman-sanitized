using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace UseCases
{
    /// <summary>
    /// reurl.cc 短链：<see href="https://reurl.cc/main/en"/> 开发者流程为 POST <c>/shorten/v4</c>。
    /// 需先 GET 首页取得会话 Cookie 与 <c>x-csrf-token</c>（HTML 内 <c>&lt;span ref="csrf"&gt;</c>）。
    /// 成功响应含 <c>shorten_id</c>，短链为 <c>https://reurl.cc/{shorten_id}</c>。
    /// </summary>
    public static class ReurlUseCase
    {
        private const string MainPageUrl = "https://reurl.cc/main/en";
        private const string ShortenEndpoint = "https://reurl.cc/shorten/v4";
        private const string ShortUrlPrefix = "https://reurl.cc/";

        private static readonly Regex CsrfSpanRegex = new Regex(
            @"<span\s+ref=[""']csrf[""'][^>]*>([^<]+)</span>",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// 将长链接转为 reurl.cc 短链。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址（站点限制最长约 768 字符）</param>
        /// <returns>成功返回 <c>https://reurl.cc/短码</c>；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[ReurlUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[ReurlUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            if (longUrl.Length > 768)
            {
                Log.W($"[ReurlUseCase] 长链接超过 reurl 限制（约 768 字符）。");
                return null;
            }

            try
            {
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer(),
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
                };

                using var client = new HttpClient(handler, disposeHandler: true);
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

                using (var getResponse = await client.GetAsync(MainPageUrl))
                {
                    var html = await getResponse.Content.ReadAsStringAsync();
                    if (!getResponse.IsSuccessStatusCode)
                    {
                        Log.W($"[ReurlUseCase] 获取首页失败: {(int)getResponse.StatusCode}，片段: {html?.Substring(0, Math.Min(200, html?.Length ?? 0))}");
                        return null;
                    }

                    var csrfMatch = CsrfSpanRegex.Match(html ?? string.Empty);
                    if (!csrfMatch.Success || csrfMatch.Groups.Count < 2)
                    {
                        Log.W("[ReurlUseCase] 未解析到 CSRF（span ref=csrf），无法调用 shorten/v4。");
                        return null;
                    }

                    var csrfToken = csrfMatch.Groups[1].Value.Trim();
                    if (string.IsNullOrEmpty(csrfToken))
                    {
                        Log.W("[ReurlUseCase] CSRF 为空。");
                        return null;
                    }

                    var payload = new JObject { ["url"] = longUrl };
                    var jsonBody = payload.ToString(Formatting.None);

                    using var post = new HttpRequestMessage(HttpMethod.Post, ShortenEndpoint)
                    {
                        Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
                    };
                    post.Headers.TryAddWithoutValidation("x-csrf-token", csrfToken);
                    post.Headers.TryAddWithoutValidation("Referer", MainPageUrl);
                    post.Headers.TryAddWithoutValidation("Accept", "application/json, text/plain, */*");

                    using var postResponse = await client.SendAsync(post);
                    var responseText = await postResponse.Content.ReadAsStringAsync();

                    if (!postResponse.IsSuccessStatusCode)
                    {
                        Log.W($"[ReurlUseCase] shorten/v4 HTTP {(int)postResponse.StatusCode}: {responseText}");
                        return null;
                    }

                    if (string.IsNullOrEmpty(responseText))
                    {
                        Log.W("[ReurlUseCase] 响应体为空。");
                        return null;
                    }

                    var root = JObject.Parse(responseText);
                    var shortenId = root["shorten_id"]?.Value<string>();
                    if (!string.IsNullOrEmpty(shortenId))
                    {
                        var shortUrl = ShortUrlPrefix + shortenId.TrimStart('/');
                        Log.N($"[ReurlUseCase] 短链生成成功: {shortUrl}");
                        return shortUrl;
                    }

                    var code = root["code"];
                    var message = root["message"]?.Value<string>();
                    Log.W($"[ReurlUseCase] 响应无 shorten_id: code={code}, message={message}，原文: {responseText}");
                    return null;
                }
            }
            catch (Exception e)
            {
                Log.W($"[ReurlUseCase] 异常: {e.Message}");
                return null;
            }
        }
    }
}
