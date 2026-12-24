using System;
using Koyou.Commons;
using UnityEngine;

namespace Scenes.GuideQuestions.Components
{
    /// <summary>
    /// 基于 pad 值更新颜色的组件
    /// </summary>
    public class PadToner : SingletonMonoBehaviour<PadToner>
    {
        #region MonoBehaviour

        private void Start()
        {
            _padDisposable = App.Instance.SubjectInfo.Pad.Collect((prev, current, transition) => ApplyPad(current));
        }

        private void OnDestroy()
        {
            _padDisposable?.Dispose();
        }

        #endregion

        #region PadToner

        [SerializeField] private AnimationCurve p2HCurve;
        [SerializeField] private AnimationCurve a2SCurve;
        [SerializeField] private AnimationCurve d2BCurve;

        [Space] [SerializeField] private MeshRenderer targetMeshRenderer;

        private IDisposable _padDisposable;

        private void ApplyPad(Vector3 pad)
        {
            Log.N($"PadToner ApplyPad (raw):   ({pad.x:F2}, {pad.y:F2}, {pad.z:F2})");
            if (p2HCurve == null || a2SCurve == null || d2BCurve == null) return;
            if (targetMeshRenderer == null) return;

            var color = GetColorFromPad(pad);
            Log.N($"PadToner ApplyPad (color): {color}");
            var mat = targetMeshRenderer.material;
            mat.SetColor("_ColorA", color);
            mat.SetColor("_ColorB", color);
        }

        /// <summary>
        /// 基于 pad 计算颜色：映射到 (0,1) 后经曲线得到 HSV，再转为 RGB。
        /// </summary>
        public Color GetColorFromPad(Vector3 pad)
        {
            float MapMinus4To4To01(float value)
            {
                var mapped = (value + 4f) / 8f;
                return Mathf.Clamp01(mapped);
            }

            var mappedPad = new Vector3(
                MapMinus4To4To01(pad.x),
                MapMinus4To4To01(pad.y),
                MapMinus4To4To01(pad.z)
            );
            var h = p2HCurve.Evaluate(mappedPad.x);
            var s = a2SCurve.Evaluate(mappedPad.y);
            var b = d2BCurve.Evaluate(mappedPad.z);
            return Color.HSVToRGB(h, s, b);
        }

        #endregion
    }
}