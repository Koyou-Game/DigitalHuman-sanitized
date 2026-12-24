namespace PortraitV3.Scripts.Utils
{
    /// <summary>
    /// 情绪英文名与中文名转换工具。
    /// 对应检测结果：angry, disgust, fear, happy, sad, surprise, neutral。
    /// </summary>
    public static class EmotionUtil
    {
        /// <summary>
        /// 将英文情绪名转为中文。
        /// </summary>
        /// <param name="emotionEn">英文情绪名（如 angry, sad）</param>
        /// <returns>中文情绪名，未知或空则返回原字符串</returns>
        public static string ToChinese(string emotionEn)
        {
            if (string.IsNullOrEmpty(emotionEn))
                return emotionEn;

            return emotionEn.Trim().ToLowerInvariant() switch
            {
                "angry" => "愤怒",
                "disgust" => "厌恶",
                "fear" => "恐惧",
                "happy" => "开心",
                "sad" => "悲伤",
                "surprise" => "惊讶",
                "neutral" => "平静",
                _ => emotionEn
            };
        }
    }
}
