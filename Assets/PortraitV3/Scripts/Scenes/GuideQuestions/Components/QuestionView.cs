using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PortraitV3.Scripts.Scenes.GuideQuestions.Components
{
    [Serializable]
    public class QuestionViewIntUnityEvent : UnityEvent<int> { }

    public class QuestionView : MonoBehaviour
    {
        #region MonoBehaviour

        private void Awake()
        {
            if (_slider != null)
            {
                _slider.minValue = -4;
                _slider.maxValue = 4;
                _slider.wholeNumbers = true;
                _slider.value = value;
                _slider.onValueChanged.AddListener(OnSliderValueChanged);
            }
        }

        private void OnDestroy()
        {
            if (_slider != null)
                _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (leftText != null)
                leftText.text = leftTitle;
            if (rightText != null)
                rightText.text = rightTitle;
            if (_slider != null)
            {
                _slider.minValue = -4;
                _slider.maxValue = 4;
                _slider.wholeNumbers = true;
                _slider.value = value;
            }
        }
#endif

        #endregion

        #region QuestionView

        [Header("Slider")] [SerializeField] private Slider _slider;

        [Header("Labels")] [SerializeField] private Text leftText;
        [SerializeField] private Text rightText;

        [Space] [SerializeField] [Range(-4, 4)] private int value;
        [SerializeField] private string leftTitle;
        [SerializeField] private string rightTitle;

        [Header("Events")]
        [Tooltip("取值变化时调用（可在 Inspector 中绑定如 Q1ShapeController.ChangeValue）")]
        [SerializeField]
        private QuestionViewIntUnityEvent onValueChangedUnity;

        /// <summary> 当前问题的取值（-4 ~ 4） </summary>
        public int Value => _slider != null ? Mathf.RoundToInt(_slider.value) : value;

        /// <summary> Slider 数值变化时触发，参数为当前 int 值（-4 ~ 4） </summary>
        public event Action<int> ValueChanged;

        private void OnSliderValueChanged(float newValue)
        {
            int intValue = Mathf.RoundToInt(newValue);
            if (intValue == value) return;
            value = intValue;
            ValueChanged?.Invoke(intValue);
            onValueChangedUnity?.Invoke(intValue);
        }

        #endregion
    }
}