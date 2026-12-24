using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Scenes.Chattings.Components
{
    public class BlinkControllerV2 : MonoBehaviour
    {
        public SkinnedMeshRenderer skinnedMeshRenderer;
        public int[] blinkBlendIndices = { 6, 7 }; // 眨眼表情在BlendShapes中的索引（可多个）
        public float blinkWeight = 0.0f; // 眨眼表情的初始权重值
        public float blinkDuration = 0.1f; // 眨眼动画持续时间
        [Tooltip("开始眨眼前的初始延迟（秒）")]
        public float initialDelaySeconds = 1f;
        [Tooltip("眨眼间隔时间（秒）")]
        public float blinkInterval = 3.0f;
        [Range(0f, 1f), Tooltip("间隔随机偏移比例，如 0.2 表示 ±20%")]
        public float blinkIntervalRandomRange = 0.2f;

        [Tooltip("眨眼动画每帧触发（可绑定 LivePortraitManagerV3.OnDrivingImageChanged 以推送驱动图）")]
        public UnityEvent onBlinkUpdate;

        private float _warmupTimer;
        private float blinkTimer;
        private float _nextBlinkInterval;

        void Start()
        {
            foreach (int index in blinkBlendIndices)
                skinnedMeshRenderer.SetBlendShapeWeight(index, blinkWeight);
            _nextBlinkInterval = GetRandomBlinkInterval();
        }

        void Update()
        {
            _warmupTimer += Time.deltaTime;
            if (_warmupTimer < initialDelaySeconds) return;

            blinkTimer += Time.deltaTime;
            if (blinkTimer >= _nextBlinkInterval)
            {
                StartCoroutine(BlinkCoroutine());
                blinkTimer = 0f;
                _nextBlinkInterval = GetRandomBlinkInterval();
            }
        }

        private float GetRandomBlinkInterval()
        {
            float t = Random.Range(1f - blinkIntervalRandomRange, 1f + blinkIntervalRandomRange);
            return blinkInterval * Mathf.Clamp(t, 0.1f, 10f);
        }

        IEnumerator BlinkCoroutine()
        {
            // 将眨眼表情的权重值逐渐变为100，然后再逐渐恢复为0，实现眨眼动画
            for (float t = 0.0f; t < blinkDuration; t += Time.deltaTime)
            {
                float weight = Mathf.Lerp(blinkWeight, 100.0f, t / blinkDuration);
                foreach (int index in blinkBlendIndices)
                    skinnedMeshRenderer.SetBlendShapeWeight(index, weight);
                onBlinkUpdate?.Invoke();
                yield return null;
            }

            for (float t = 0.0f; t < blinkDuration; t += Time.deltaTime)
            {
                float weight = Mathf.Lerp(100.0f, blinkWeight, t / blinkDuration);
                foreach (int index in blinkBlendIndices)
                    skinnedMeshRenderer.SetBlendShapeWeight(index, weight);
                onBlinkUpdate?.Invoke();
                yield return null;
            }

            // 将眨眼表情的权重值恢复为初始值
            foreach (int index in blinkBlendIndices)
                skinnedMeshRenderer.SetBlendShapeWeight(index, blinkWeight);
        }
    }
}
