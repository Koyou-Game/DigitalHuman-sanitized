using UnityEngine;

namespace Utils
{
    /// <summary>
    /// 将 WebCamTexture 转换为 Texture2D 等工具方法。
    /// </summary>
    public static class WebCamUtil
    {
        /// <summary>
        /// 将 WebCamTexture 转换为可编码、保存的 Texture2D。
        /// 调用方负责 Destroy 返回的 Texture2D。
        /// </summary>
        public static Texture2D ToTexture2D(WebCamTexture webCamTexture)
        {
            if (webCamTexture == null)
            {
                Debug.LogError("WebCamTexture is null");
                return null;
            }

            var texture2D = new Texture2D(webCamTexture.width, webCamTexture.height, TextureFormat.RGBA32, false);
            texture2D.SetPixels(webCamTexture.GetPixels());
            texture2D.Apply();
            return texture2D;
        }
    }
}
