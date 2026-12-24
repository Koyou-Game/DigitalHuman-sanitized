using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using UnityEngine;

namespace Koyou.Xunfei
{
    [Obsolete]
    public static class HttpUtil
    {
        public static string DoPost(string url, Dictionary<string, string> headers, string body)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";

                // Add headers
                foreach (var header in headers)
                {
                    // Skip Content-type as it's set separately
                    if (header.Key.Equals("Content-type", StringComparison.OrdinalIgnoreCase))
                    {
                        request.ContentType = header.Value;
                        continue;
                    }
                    request.Headers.Add(header.Key, header.Value);
                }

                // Add body
                byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
                request.ContentLength = bodyBytes.Length;

                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bodyBytes, 0, bodyBytes.Length);
                }

                // Get response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (Stream errorStream = ex.Response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(errorStream, Encoding.UTF8))
                    {
                        string errorResponse = reader.ReadToEnd();
                        Debug.LogError($"HTTP Error: {errorResponse}");
                    }
                }
                Debug.LogError($"Web Exception: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError($"HTTP Request Error: {ex.Message}");
                return null;
            }
        }
    }
} 