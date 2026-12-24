using UnityEngine;

namespace Components
{
    /// <summary>
    /// 引导题滑块 [-4, 4] → [0, 1]，用于左/右文案极点之间插值。
    /// </summary>
    public static class GuideQuestionsShapeInterpolation
    {
        public const float ValueMin = -4f;
        public const float ValueMax = 4f;

        public static float NormalizedT(int value)
        {
            int clamped = Mathf.Clamp(value, (int)ValueMin, (int)ValueMax);
            return Mathf.InverseLerp(ValueMin, ValueMax, clamped);
        }
    }
}
