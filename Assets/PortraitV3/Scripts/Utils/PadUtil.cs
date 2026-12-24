using System;
using UnityEngine;

namespace PortraitV3.Scripts.Utils
{
    /// <summary>
    /// PAD 情绪数值计算工具。
    /// P = 愉悦 (Pleasure), A = 激活 (Activation), D = 掌控 (Control)。
    /// </summary>
    public static class PadUtil
    {
        /// <summary>
        /// 根据 12 个情绪维度值计算 PAD 向量。
        /// </summary>
        /// <param name="v">V1～V12，对应 v[0]～v[11]</param>
        /// <returns>Vector3(P, A, D)</returns>
        /// <remarks>
        /// P = (V1 - V2 + V3 - V4) / 4
        /// A = (-V5 + V6 - V7 + V8) / 4
        /// D = (V9 - V10 + V11 - V12) / 4
        /// </remarks>
        public static Vector3 ToPad(float[] v)
        {
            if (v == null || v.Length < 12)
                throw new ArgumentException("数组至少需要 12 个元素 (V1～V12)", nameof(v));

            float P = (v[0] - v[1] + v[2] - v[3]) / 4f;
            float A = (-v[4] + v[5] - v[6] + v[7]) / 4f;
            float D = (v[8] - v[9] + v[10] - v[11]) / 4f;

            return new Vector3(P, A, D);
        }

        /// <summary>
        /// 根据 PAD 向量获取最接近的情感类型。
        /// 通过计算与 14 个标准情感点的欧氏距离，返回距离最近的情感名称。
        /// </summary>
        /// <param name="pad">PAD 向量 (x=P, y=A, z=D)</param>
        /// <returns>最接近的情感类型名称</returns>
        public static string GetFeeling(Vector3 pad)
        {
            float minDist = float.MaxValue;
            string best = PadFeelings[0].Name;

            for (int i = 0; i < PadFeelings.Length; i++)
            {
                ref readonly var entry = ref PadFeelings[i];
                float sqrDist = (pad - entry.Point).sqrMagnitude;
                if (sqrDist < minDist)
                {
                    minDist = sqrDist;
                    best = entry.Name;
                }
            }

            return best;
        }

        /// <summary>
        /// 情感条目：PAD 参考点 + 情感名称。
        /// </summary>
        private readonly struct PadFeelingEntry
        {
            public readonly Vector3 Point;
            public readonly string Name;

            public PadFeelingEntry(Vector3 point, string name)
            {
                Point = point;
                Name = name;
            }
        }

        /// <summary>
        /// 14 种情感的标准 PAD 参考点与名称。
        /// </summary>
        private static readonly PadFeelingEntry[] PadFeelings =
        {
            new(new Vector3(2.77f, 1.21f, 1.42f), "喜悦"),
            new(new Vector3(2.48f, 1.05f, 1.75f), "乐观"),
            new(new Vector3(2.19f, -0.66f, 1.05f), "轻松"),
            new(new Vector3(1.72f, 1.71f, 0.22f), "惊奇"),
            new(new Vector3(1.57f, -0.79f, 0.38f), "温和"),
            new(new Vector3(0.39f, -0.81f, -1.48f), "依赖"),
            new(new Vector3(-0.53f, -1.25f, -0.84f), "无聊"),
            new(new Vector3(-0.89f, 0.17f, -0.70f), "悲伤"),
            new(new Vector3(-0.93f, 1.30f, -0.64f), "恐惧"),
            new(new Vector3(-0.95f, 0.32f, -0.63f), "焦虑"),
            new(new Vector3(-1.58f, 0.32f, 1.02f), "藐视"),
            new(new Vector3(-1.80f, 0.40f, 0.67f), "厌恶"),
            new(new Vector3(-1.98f, 1.10f, 0.60f), "愤懑"),
            new(new Vector3(-2.08f, 1.00f, 1.12f), "敌意"),
        };
    }
}