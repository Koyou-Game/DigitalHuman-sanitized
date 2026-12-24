using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;

namespace Koyou.Xunfei
{
    public static class XunfeiFaceDetectApiV2
    {
        [Obsolete]
        private static class Property
        {
            public const string RequestUrl = "https://api.xf-yun.com/v1/private/s67c9c78c";
            public const string AppId = "";
            public const string ApiSecret = "";
            public const string ApiKey = "";
            public const string ServiceId = "s67c9c78c";
        }

        public static async UniTask<string> FaceContrast(string facePath)
        {
            try
            {
                await UniTask.SwitchToThreadPool();
                string url = AssembleRequestUrl(Property.RequestUrl, Property.ApiKey, Property.ApiSecret);
                string imageBase64 = Convert.ToBase64String(await File.ReadAllBytesAsync(facePath));
                string imageEncoding = Path.GetExtension(facePath).TrimStart('.');
                string body = GetXParam(imageBase64, imageEncoding);
                var headers = new Dictionary<string, string> { { "Content-type", "application/json" } };
                string result = await DoPostAsync(url, headers, body);
                return result;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"FaceContrast error: {ex.Message}");
                return null;
            }
        }

        private static string GetXParam(string imageBase641, string imageEncoding1)
        {
            var jso = new Dictionary<string, object>();
            var header = new Dictionary<string, object>
            {
                { "app_id", Property.AppId },
                { "status", 3 }
            };
            jso["header"] = header;
            var parameter = new Dictionary<string, object>();
            var service = new Dictionary<string, object>
            {
                { "service_kind", "face_detect" }
            };
            var faceCompareResult = new Dictionary<string, object>
            {
                { "encoding", "utf8" },
                { "format", "json" },
                { "compress", "raw" }
            };
            service["face_detect_result"] = faceCompareResult;
            parameter[Property.ServiceId] = service;
            jso["parameter"] = parameter;
            var payload = new Dictionary<string, object>();
            var inputImage1 = new Dictionary<string, object>
            {
                { "encoding", imageEncoding1 },
                { "image", imageBase641 }
            };
            payload["input1"] = inputImage1;
            jso["payload"] = payload;
            return UnityEngine.JsonUtility.ToJson(new Wrapper<Dictionary<string, object>>(jso));
        }

        private static string AssembleRequestUrl(string requestUrl, string apiKey, string apiSecret)
        {
            string httpRequestUrl = requestUrl.Replace("ws://", "http://").Replace("wss://", "https://");
            var uri = new Uri(httpRequestUrl);
            string date = DateTime.UtcNow.ToString("R");
            string host = uri.Host;
            if (uri.Port != 80 && uri.Port != 443)
            {
                host = $"{host}:{uri.Port}";
            }

            StringBuilder builder = new StringBuilder()
                .Append("host: ").Append(host).Append("\n")
                .Append("date: ").Append(date).Append("\n")
                .Append("POST ").Append(uri.AbsolutePath).Append(" HTTP/1.1");
            byte[] keyBytes = Encoding.UTF8.GetBytes(apiSecret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(builder.ToString());
            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(messageBytes);
                string sha = Convert.ToBase64String(hashBytes);
                string authorization = $"api_key=\"{apiKey}\", algorithm=\"hmac-sha256\", headers=\"host date request-line\", signature=\"{sha}\"";
                string authBase = Convert.ToBase64String(Encoding.UTF8.GetBytes(authorization));
                return $"{requestUrl}?authorization={WebUtility.UrlEncode(authBase)}&host={WebUtility.UrlEncode(host)}&date={WebUtility.UrlEncode(date)}";
            }
        }

        private static async UniTask<string> DoPostAsync(string url, Dictionary<string, string> headers, string body)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            foreach (var header in headers)
            {
                if (header.Key.Equals("Content-type", StringComparison.OrdinalIgnoreCase))
                {
                    request.ContentType = header.Value;
                    continue;
                }

                request.Headers.Add(header.Key, header.Value);
            }

            byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
            request.ContentLength = bodyBytes.Length;
            using (var requestStream = await request.GetRequestStreamAsync())
            {
                await requestStream.WriteAsync(bodyBytes, 0, bodyBytes.Length);
            }

            using (var response = (HttpWebResponse)await request.GetResponseAsync())
            using (var responseStream = response.GetResponseStream())
            using (var reader = new StreamReader(responseStream, Encoding.UTF8))
            {
                return await reader.ReadToEndAsync();
            }
        }

        [Serializable]
        private class Wrapper<T>
        {
            public T data;

            public Wrapper(T data)
            {
                this.data = data;
            }
        }
    }
}