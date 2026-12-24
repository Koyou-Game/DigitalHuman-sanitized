using UnityEngine;

namespace Components
{
    /// <summary>
    /// 在两条 <see cref="Gradient"/> 之间按采样插值，用于 VFX 暴露的 Gradient 随滑条 t 过渡（对齐 cf0d9480 场景前后）。
    /// 必须写入<strong>持久</strong>的 <see cref="Gradient"/> 再交给 <see cref="UnityEngine.VFX.VisualEffect.SetGradient"/>，
    /// 避免每帧 new 出的对象被 GC 后 VFX 仍持有悬空引用导致发白/花屏。
    /// </summary>
    internal static class GuideQuestionsVfxGradientBlend
    {
        /// <summary>Unity <see cref="Gradient.SetKeys"/> 最多 8 个 color / alpha 键；超出会被忽略，目标渐变保持默认。</summary>
        public const int MaxSetKeysSamples = 8;

        public static void BlendInto(Gradient destination, Gradient a, Gradient b, float t, int samples = MaxSetKeysSamples)
        {
            if (destination == null || a == null || b == null)
                return;
            if (samples < 2)
                samples = 2;
            if (samples > MaxSetKeysSamples)
                samples = MaxSetKeysSamples;

            var colorKeys = new GradientColorKey[samples];
            var alphaKeys = new GradientAlphaKey[samples];
            for (int i = 0; i < samples; i++)
            {
                float u = i / (float)(samples - 1);
                Color ca = a.Evaluate(u);
                Color cb = b.Evaluate(u);
                Color c = Color.Lerp(ca, cb, t);
                colorKeys[i] = new GradientColorKey(new Color(c.r, c.g, c.b, 1f), u);
                alphaKeys[i] = new GradientAlphaKey(Mathf.Lerp(ca.a, cb.a, t), u);
            }

            destination.SetKeys(colorKeys, alphaKeys);
            destination.mode = GradientMode.Blend;
        }
    }
}
