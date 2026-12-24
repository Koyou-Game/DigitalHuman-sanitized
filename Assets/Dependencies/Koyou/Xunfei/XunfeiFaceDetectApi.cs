using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Koyou.Xunfei
{
    [Obsolete]
    public class XunfeiFaceDetectApi
    {
        private static class Property
        {
            public const string RequestUrl = "https://api.xf-yun.com/v1/private/s67c9c78c";
            // public const string AppId = "xxxxxxxx"; // Please fill in the APPID from the console
            // public const string ApiSecret = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"; // Please fill in the APISecret from the console
            // public const string ApiKey = "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"; // Please fill in the APIKey from the console

            // 参考 https://console.xfyun.cn/services/face_detect
            public const string AppId = ""; // Please fill in the APPID from the console
            public const string ApiSecret = ""; // Please fill in the APISecret from the console
            public const string ApiKey = ""; // Please fill in the APIKey from the console
            public const string ServiceId = "s67c9c78c";
        }

        private string GetXParam(string imageBase641, string imageEncoding1)
        {
            var jso = new Dictionary<string, object>();

            // header
            var header = new Dictionary<string, object>
            {
                { "app_id", Property.AppId },
                { "status", 3 }
            };
            jso["header"] = header;

            // parameter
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

            // payload
            var payload = new Dictionary<string, object>();
            var inputImage1 = new Dictionary<string, object>
            {
                { "encoding", imageEncoding1 },
                { "image", imageBase641 }
            };
            payload["input1"] = inputImage1;

            jso["payload"] = payload;
            string jsonString = JsonUtility.ToJson(new Wrapper<Dictionary<string, object>>(jso));
            Debug.Log(jsonString);
            return jsonString;
        }

        private byte[] ReadImage(string imagePath)
        {
            return File.ReadAllBytes(imagePath);
        }

        public ResponseData FaceContrast(string imageFirstUrl)
        {
            try
            {
                string url = AssembleRequestUrl(Property.RequestUrl, Property.ApiKey, Property.ApiSecret);

                string imageBase641 = Convert.ToBase64String(ReadImage(imageFirstUrl));
                string imageEncoding1 = Path.GetExtension(imageFirstUrl).TrimStart('.');

                return HandleFaceContrastRes(url, GetXParam(imageBase641, imageEncoding1));
            }
            catch (Exception ex)
            {
                Debug.LogError($"Face contrast error: {ex.Message}");
                return null;
            }
        }

        private ResponseData HandleFaceContrastRes(string url, string bodyParam)
        {
            try
            {
                var headers = new Dictionary<string, string>
                {
                    { "Content-type", "application/json" }
                };

                string result = HttpUtil.DoPost(url, headers, bodyParam);
                if (result != null)
                {
                    Debug.Log($"Face detection and attribute analysis result: {result}");
                    return JsonUtility.FromJson<ResponseData>(result);
                }

                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Handle face contrast response error: {ex.Message}");
                return null;
            }
        }

        private static string AssembleRequestUrl(string requestUrl, string apiKey, string apiSecret)
        {
            try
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
            catch (Exception ex)
            {
                throw new Exception($"Assemble requestUrl error: {ex.Message}");
            }
        }
    }

    [Serializable]
    public class ResponseData
    {
        public Header header;
        public PayLoad payload;
    }

    [Serializable]
    public class Header
    {
        public int code;
        public string message;
        public string sid;
    }

    [Serializable]
    public class PayLoad
    {
        public FaceResult face_detect_result;
    }

    [Serializable]
    public class FaceResult
    {
        public string compress;
        public string encoding;
        public string format;
        public string text;
    }

    [Serializable]
    public class Wrapper<T>
    {
        public T data;

        public Wrapper(T data)
        {
            this.data = data;
        }
    }
}