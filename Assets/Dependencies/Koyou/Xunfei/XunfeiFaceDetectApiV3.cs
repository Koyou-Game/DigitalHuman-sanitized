using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using UnityEngine;

namespace Koyou.Xunfei
{
    [Obsolete("不好用，别用这个")]
    [Serializable]
    public class XunfeiExpressionResponse
    {
        public int code;
        public string desc;
        public string sid;
        public ExpressionData data;
    }

    [Serializable]
    public class ExpressionData
    {
        public FileInfo[] fileList;
        public int reviewCount;
        public int[] statistic;
    }

    [Serializable]
    public class FileInfo
    {
        public int label;
        public string name;
        public float rate;
        public bool review;
    }

    /// <summary>
    /// see
    /// https://www.xfyun.cn/doc/face/face-feature-analysis/expressionAPI.html#%E8%BF%94%E5%9B%9E%E7%BB%93%E6%9E%9C
    /// </summary>
    public static class XunfeiFaceDetectApiV3
    {
        private static string X_APPID = ""; // TODO: Set your app ID
        private static string API_KEY = ""; // TODO: Set your API key
        private const string API_URL = "http://tupapi.xfyun.cn/v1/expression";

        private static string Md5(string s)
        {
            using (MD5 md5 = new MD5CryptoServiceProvider())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(s);
                bytes = md5.ComputeHash(bytes);
                string ret = "";
                for (int i = 0; i < bytes.Length; i++)
                {
                    ret += Convert.ToString(bytes[i], 16).PadLeft(2, '0');
                }

                return ret.PadLeft(32, '0');
            }
        }

        /// <summary>
        /// 获取人脸表情分析结果
        /// </summary>
        /// <param name="facePath">人脸图片路径</param>
        /// <returns>表情英文名</returns>
        /// <exception cref="Exception">API调用失败时抛出</exception>
        /// <exception cref="FileNotFoundException">图片文件不存在时抛出</exception>
        public static async UniTask<string> FaceContrast(string facePath)
        {
            Log.N($"facePath:{facePath}");
            try
            {
                if (string.IsNullOrEmpty(X_APPID) || string.IsNullOrEmpty(API_KEY))
                {
                    throw new Exception("Please set X_APPID and API_KEY first");
                }

                if (!File.Exists(facePath))
                {
                    throw new FileNotFoundException($"Face image not found at path: {facePath}");
                }

                string imageName = Path.GetFileName(facePath);
                string param = $"{{\"image_name\":\"{imageName}\"}}";
                byte[] bytedata = Encoding.ASCII.GetBytes(param);
                string x_param = Convert.ToBase64String(bytedata);

                TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                string curTime = Convert.ToInt64(ts.TotalSeconds).ToString();

                string result = $"{API_KEY}{curTime}{x_param}";
                string x_checksum = Md5(result);

                byte[] imagebyte = File.ReadAllBytes(facePath);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(API_URL);
                request.Method = "POST";
                request.ContentType = "Content-Type: application/octet-stream";
                request.Headers["X-Appid"] = X_APPID;
                request.Headers["X-CurTime"] = curTime;
                request.Headers["X-Param"] = x_param;
                request.Headers["X-Checksum"] = x_checksum;

                request.ContentLength = imagebyte.Length;
                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(imagebyte, 0, imagebyte.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    string jsonResponse = await reader.ReadToEndAsync();
                    Log.N($"API Response: {jsonResponse}");

                    var apiResponse = JsonUtility.FromJson<XunfeiExpressionResponse>(jsonResponse);

                    if (apiResponse.code != 0)
                    {
                        Log.E($"API Error: {apiResponse.desc} (Code: {apiResponse.code})");
                        return null;
                    }

                    if (apiResponse.data?.fileList == null || !apiResponse.data.fileList.Any())
                    {
                        Log.E("No emotion detected in the image");
                        return null;
                    }

                    int label = apiResponse.data.fileList[0].label;
                    if (label is 0 or 1 or > 7)
                    {
                        Log.N($"Detected label: {label}, expression: null (other/other_expression)");
                        return null;
                    }

                    string expression = LabelToExpression(label);
                    Log.N($"Detected label: {label}, expression: {expression}");
                    return expression;
                }
            }
            catch (Exception ex)
            {
                Log.E($"Face contrast failed: {ex.Message}");
                return null;
            }
        }

        private static string LabelToExpression(int label)
        {
            switch (label)
            {
                case 0: return "other";
                case 1: return "other_expression";
                case 2: return "happy";
                case 3: return "angry";
                case 4: return "sad";
                case 5: return "fear";
                case 6: return "disgust";
                case 7: return "neutral";
                default: return "unknown";
            }
        }
    }
}