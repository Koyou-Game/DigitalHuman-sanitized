using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using TMPro;
using PortraitV3.Scripts.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Scenes.Games.Components
{
    public class PadAesPanel : MonoBehaviour
    {
        private const string SLIDER_VALUE_KEY_PREFIX = "PadAesSlider_";
        private const string PAD_VALUE_KEY = "PAD_Value";

        [SerializeField] private PadAesItem[] padAesItems;
        [SerializeField] private TMP_Text emotionText;
        [SerializeField] private Button confirmBtn;

        [Space] [SerializeField] private Vector3 pad;

        [Space] [SerializeField] private GameObject chatInfoGo;

        [Space] [SerializeField] private ChatView chatView;


        private CancellationTokenSource _updateCts = new();
        private bool _isUpdating;

        [Serializable]
        public class EmotionData
        {
            public int index; // 序号
            public string nameCn; // 中文名称
            public string nameEn; // 英文名称
            public Vector3 padValue; // PAD值 (P, A, D)

            public EmotionData(int index, string nameCn, string nameEn, float p, float a, float d)
            {
                this.index = index;
                this.nameCn = nameCn;
                this.nameEn = nameEn;
                this.padValue = new Vector3(p, a, d);
            }
        }

        private static readonly EmotionData[] EmotionTypes = new[]
        {
            new EmotionData(1, "喜悦", "Joy", 2.77f, 1.21f, 1.42f),
            new EmotionData(2, "乐观", "Optimistic", 2.48f, 1.05f, 1.75f),
            new EmotionData(3, "轻松", "Relaxed", 2.19f, -0.66f, 1.05f),
            new EmotionData(4, "惊奇", "Surprised", 1.72f, 1.71f, 0.22f),
            new EmotionData(5, "温和", "Mild", 1.57f, -0.79f, 0.38f),
            new EmotionData(6, "依赖", "Dependent", 0.39f, -0.81f, -1.48f),
            new EmotionData(7, "无聊", "Bored", -0.53f, -1.25f, -0.84f),
            new EmotionData(8, "悲伤", "Sad", -0.89f, 0.17f, -0.70f),
            new EmotionData(9, "恐惧", "Fearful", -0.93f, 1.30f, -0.64f),
            new EmotionData(10, "焦虑", "Anxious", -0.95f, 0.32f, -0.63f),
            new EmotionData(11, "蔑视", "Disdainful", -1.58f, 0.32f, 1.02f),
            new EmotionData(12, "厌恶", "Disgusted", -1.80f, 0.40f, 0.67f),
            new EmotionData(13, "愤怒", "Angry", -1.98f, 1.10f, 0.60f),
            new EmotionData(14, "敌意", "Hostile", -2.08f, 1.00f, 1.12f)
        };

        private async UniTask<EmotionData?> GetNearestEmotionAsync(CancellationToken cancellationToken)
        {
            await UniTask.SwitchToThreadPool();

            try
            {
                // 如果pad是默认值(0,0,0)，返回null
                if (pad == Vector3.zero)
                {
                    return null;
                }

                EmotionData nearest = EmotionTypes[0];
                float minDistance = float.MaxValue;

                foreach (var emotion in EmotionTypes)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    float distance = Vector3.Distance(pad, emotion.padValue);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearest = emotion;
                    }
                }

                return nearest;
            }
            finally
            {
                await UniTask.SwitchToMainThread();
            }
        }

        private void Start()
        {
            LoadSliderValues();
            LoadPadValues();
            confirmBtn.onClick.AddListener(OnConfirmClick);

            // 为每个slider添加监听
            foreach (var item in padAesItems)
            {
                item.slider.onValueChanged.AddListener(_ => OnSliderValueChanged().Forget());
            }
        }

        private async UniTaskVoid OnSliderValueChanged()
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                // 取消之前的更新
                _updateCts.Cancel();
                _updateCts = new CancellationTokenSource();

                // 添加小延迟，避免频繁更新
                await UniTask.Delay(TimeSpan.FromMilliseconds(50), cancellationToken: _updateCts.Token);

                // 实时计算PAD值
                float[] sliderValues = new float[12];
                for (int i = 0; i < padAesItems.Length; i++)
                {
                    sliderValues[i] = padAesItems[i].slider.value;
                }
                pad = PadUtil.ToPad(sliderValues);
                Debug.Log($"PAD Values - Pleasure: {pad.x:F2}, Arousal: {pad.y:F2}, Dominance: {pad.z:F2}");

                // 更新情感文本
                await UpdateEmotionTextAsync(_updateCts.Token);
            }
            catch (OperationCanceledException)
            {
                // 忽略取消的操作
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private async UniTask UpdateEmotionTextAsync(CancellationToken cancellationToken)
        {
            var nearestEmotion = await GetNearestEmotionAsync(cancellationToken);
            emotionText.text = nearestEmotion?.nameCn ?? "未知情感";
        }

        private void LoadSliderValues()
        {
            for (int i = 0; i < padAesItems.Length; i++)
            {
                if (PlayerPrefs.HasKey(SLIDER_VALUE_KEY_PREFIX + i))
                {
                    padAesItems[i].slider.value = PlayerPrefs.GetFloat(SLIDER_VALUE_KEY_PREFIX + i);
                }
            }
        }

        private void LoadPadValues()
        {
            if (PlayerPrefs.HasKey(PAD_VALUE_KEY))
            {
                string jsonPad = PlayerPrefs.GetString(PAD_VALUE_KEY);
                pad = JsonUtil.DeserializeObject<Vector3>(jsonPad);
                Debug.Log($"Loaded PAD Values - Pleasure: {pad.x:F2}, Arousal: {pad.y:F2}, Dominance: {pad.z:F2}");
                UniTask.Void(async () =>
                {
                    await UpdateEmotionTextAsync(_updateCts.Token);
                    chatView.UpdatePrompt(
                        emotion: emotionText.text
                    );
                });
            }
        }

        private void SavePadValues()
        {
            string jsonPad = JsonUtil.SerializeObject(pad);
            PlayerPrefs.SetString(PAD_VALUE_KEY, jsonPad);
            PlayerPrefs.Save();
        }

        private void OnConfirmClick()
        {
            // Save slider values
            for (int i = 0; i < padAesItems.Length; i++)
            {
                PlayerPrefs.SetFloat(SLIDER_VALUE_KEY_PREFIX + i, padAesItems[i].slider.value);
            }

            PlayerPrefs.Save();

            // Calculate PAD values
            float[] sliderValues = new float[12];
            for (int i = 0; i < padAesItems.Length; i++)
            {
                sliderValues[i] = padAesItems[i].slider.value;
            }
            pad = PadUtil.ToPad(sliderValues);

            // Save PAD values
            SavePadValues();

            // Update emotion text
            UpdateEmotionTextAsync(_updateCts.Token).Forget();

            gameObject.SetActive(false);
            chatInfoGo.SetActive(true);

            chatView.UpdatePrompt(
                emotion: emotionText.text
            );
        }

        // 添加公共方法以获取当前情感数据
        public async UniTask<EmotionData?> GetCurrentEmotionAsync()
        {
            return await GetNearestEmotionAsync(_updateCts.Token);
        }

        public Vector3 GetPad()
        {
            return pad;
        }

        private void OnDestroy()
        {
            _updateCts.Cancel();
            _updateCts.Dispose();
        }
    }
}