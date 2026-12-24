using UnityEngine;
using UnityEngine.UI;

namespace PortraitV3.Scripts.Scenes.GuideQuestions.Components
{
    /// <summary>
    /// 与 <see cref="Slider"/> 同物体：取值在 [min,max] 时，高亮区域为「轨道水平中点 → 当前值对应位置」；
    /// 值为区间中点时无高亮；负值向左揭开，正值向右揭开。子级 <see cref="Image"/> 保持整轨宽度并平移，避免波形被横向拉伸。
    /// </summary>
    [RequireComponent(typeof(Slider))]
    public class SliderCenterRevealFill : MonoBehaviour
    {
        #region MonoBehaviour

        private Slider _slider;

        private void Awake()
        {
            _slider = GetComponent<Slider>();
        }

        private void OnEnable()
        {
            if (_slider != null)
                _slider.onValueChanged.AddListener(OnSliderValueChanged);
            Refresh();
        }

        private void Start()
        {
            Refresh();
        }

        private void OnDisable()
        {
            if (_slider != null)
                _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _slider ??= GetComponent<Slider>();
            Refresh();
        }
#endif

        #endregion

        #region Slider

        private void OnSliderValueChanged(float _) => Refresh();

        private void Refresh()
        {
            if (_fillArea == null || _clipRect == null || _fillImageRoot == null || _slider == null)
                return;

            float n = Mathf.InverseLerp(_slider.minValue, _slider.maxValue, _slider.value);
            float centerN = Mathf.InverseLerp(_slider.minValue, _slider.maxValue, 0f);
            float leftN = Mathf.Min(n, centerN);
            float rightN = Mathf.Max(n, centerN);
            float span = rightN - leftN;

            if (span < 1e-5f)
            {
                _clipRect.gameObject.SetActive(false);
                return;
            }

            _clipRect.gameObject.SetActive(true);
            _clipRect.anchorMin = new Vector2(leftN, 0f);
            _clipRect.anchorMax = new Vector2(rightN, 1f);
            _clipRect.offsetMin = Vector2.zero;
            _clipRect.offsetMax = Vector2.zero;

            float w = _fillArea.rect.width;
            float h = _fillArea.rect.height;
            if (w <= 1f || h <= 1f)
                return;

            RectTransform fill = _fillImageRoot;
            fill.anchorMin = new Vector2(0f, 0.5f);
            fill.anchorMax = new Vector2(0f, 0.5f);
            fill.pivot = new Vector2(0f, 0.5f);
            fill.sizeDelta = new Vector2(w, h);
            fill.anchoredPosition = new Vector2(-leftN * w, 0f);
        }

        #endregion

        #region SliderCenterRevealFill

        [SerializeField] private RectTransform _fillArea;
        [SerializeField] private RectTransform _clipRect;
        [SerializeField] private RectTransform _fillImageRoot;

        #endregion
    }
}
