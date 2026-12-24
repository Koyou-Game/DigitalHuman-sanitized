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
    /// 百度短网址 dwz.cn API v3：长链接转短链接。
    /// 文档：<see href="https://dwz.cn/console/apidoc/v3"/>
    /// </summary>
    public static class DwzShortUrlUseCase
    {
        private const string ApiUrl = "https://dwz.cn/api/v3/short-urls";

        /// <summary>控制台「接口设置」中申请的 Token，对应请求头 Dwz-Token。</summary>
        private const string DwzToken = "";

        /// <summary>
        /// 短链有效期，取值以控制台文档为准；若接口报错可改为文档中的枚举值。
        /// </summary>
        private const string DefaultTermOfValidity = "permanent";

        /// <summary>
        /// 将一条长链接转为 dwz.cn 短链接。
        /// </summary>
        /// <param name="longUrl">完整 http/https 地址</param>
        /// <param name="termOfValidity">覆盖默认有效期；为 null 时使用 <see cref="DefaultTermOfValidity"/></param>
        /// <returns>成功返回 ShortUrl；失败返回 null</returns>
        public static async UniTask<string> Execute(string longUrl, string termOfValidity = null)
        {
            if (string.IsNullOrWhiteSpace(longUrl))
            {
                Log.W("[DwzShortUrlUseCase] longUrl 为空。");
                return null;
            }

            if (!longUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !longUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Log.W($"[DwzShortUrlUseCase] 长链接必须以 http/https 开头: {longUrl}");
                return null;
            }

            var term = string.IsNullOrEmpty(termOfValidity) ? DefaultTermOfValidity : termOfValidity;

            var bodyArray = new JArray
            {
                new JObject
                {
                    ["LongUrl"] = longUrl,
                    ["TermOfValidity"] = term
                }
            };

            var bodyBytes = Encoding.UTF8.GetBytes(bodyArray.ToString());
            using var request = new UnityWebRequest(ApiUrl, UnityWebRequest.kHttpVerbPOST);
            request.uploadHandler = new UploadHandlerRaw(bodyBytes);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json; charset=UTF-8");
            request.SetRequestHeader("Dwz-Token", DwzToken);

            await request.SendWebRequest().ToUniTask();

            var responseText = request.downloadHandler?.text;
            if (request.result != UnityWebRequest.Result.Success)
            {
                Log.W($"[DwzShortUrlUseCase] HTTP 失败: {request.error}，响应: {responseText}");
                return null;
            }

            if (string.IsNullOrEmpty(responseText))
            {
                Log.W("[DwzShortUrlUseCase] 响应体为空。");
                return null;
            }

            try
            {
                var root = JObject.Parse(responseText);
                var topCode = root["Code"];
                var topErr = root["ErrMsg"]?.Value<string>();
                var list = root["ShortUrls"] as JArray;

                if (list == null || list.Count == 0)
                {
                    Log.W($"[DwzShortUrlUseCase] ShortUrls 为空。Code={topCode}, ErrMsg={topErr}");
                    return null;
                }

                var first = list[0] as JObject;
                if (first == null)
                {
                    Log.W("[DwzShortUrlUseCase] ShortUrls[0] 解析失败。");
                    return null;
                }

                var shortUrl = first["ShortUrl"]?.Value<string>();
                if (!string.IsNullOrEmpty(shortUrl))
                {
                    Log.N($"[DwzShortUrlUseCase] 短链生成成功: {shortUrl}");
                    return shortUrl;
                }

                var itemCode = first["Code"];
                var itemErr = first["ErrMsg"]?.Value<string>();
                var itemLong = first["LongUrl"]?.Value<string>();
                Log.W($"[DwzShortUrlUseCase] 单条失败: Code={itemCode}, LongUrl={itemLong}, ErrMsg={itemErr}；顶层 Code={topCode}, ErrMsg={topErr}");
                return null;
            }
            catch (Exception e)
            {
                Log.W($"[DwzShortUrlUseCase] 解析响应异常: {e.Message}\n{responseText}");
                return null;
            }
        }
    }
}
