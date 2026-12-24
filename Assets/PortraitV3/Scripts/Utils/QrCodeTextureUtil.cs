using System;
using Koyou.Commons;
using UnityEngine;
using ZXing;
using ZXing.QrCode;
using ZXing.QrCode.Internal;
using ZXing.Rendering;

namespace Utils
{
    /// <summary>使用 ZXing.Net 将文本编码为 <see cref="Texture2D"/>（RGBA，点过滤）。</summary>
    public static class QrCodeTextureUtil
    {
        public static Texture2D CreateFromText(string text, int sizePixels = 256)
        {
            if (string.IsNullOrEmpty(text))
            {
                Log.W("[QrCodeTextureUtil] 文本为空，跳过 QR 生成。");
                return null;
            }

            sizePixels = Mathf.Clamp(sizePixels, 64, 2048);

            var writer = new BarcodeWriter<PixelData>
            {
                Format = BarcodeFormat.QR_CODE,
                Renderer = new PixelDataRenderer(),
                Options = new QrCodeEncodingOptions
                {
                    CharacterSet = "UTF-8",
                    DisableECI = true,
                    ErrorCorrection = ErrorCorrectionLevel.H,
                    Width = sizePixels,
                    Height = sizePixels,
                    Margin = 1
                }
            };

            PixelData pixelData;
            try
            {
                pixelData = writer.Write(text);
            }
            catch (Exception ex)
            {
                Log.W($"[QrCodeTextureUtil] QR 编码失败: {ex.Message}");
                return null;
            }

            var tex = PixelDataToTexture(pixelData);
            if (tex == null)
                return null;

            Log.N($"[QrCodeTextureUtil] QR 生成成功: {tex.width}x{tex.height}，目标边长 {sizePixels}，文本长度 {text.Length}。");
            return tex;
        }

        /// <summary>PixelData 为 BGRA 顺序，转换为 Unity RGBA32。</summary>
        private static Texture2D PixelDataToTexture(PixelData pixelData)
        {
            var w = pixelData.Width;
            var h = pixelData.Height;
            var bytes = pixelData.Pixels;
            if (bytes == null || w <= 0 || h <= 0 || bytes.Length < w * h * 4)
            {
                Log.W(
                    $"[QrCodeTextureUtil] PixelData 无效: {w}x{h}，bytes={(bytes == null ? "null" : bytes.Length.ToString())}。");
                return null;
            }

            var colors = new Color32[w * h];
            for (var i = 0; i < w * h; i++)
            {
                var o = i * 4;
                colors[i] = new Color32(bytes[o + 2], bytes[o + 1], bytes[o + 0], bytes[o + 3]);
            }

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixels32(colors);
            tex.Apply();
            return tex;
        }
    }
}
