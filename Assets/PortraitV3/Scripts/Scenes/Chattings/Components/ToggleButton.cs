using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Scenes.Chattings.Components
{
    public class ToggleButton : MonoBehaviour
    {
        #region MonoBehaviour

        private void Start()
        {
            if (button != null)
                button.onClick.AddListener(Toggle);

            ApplySprite();
        }
#if UNITY_EDITOR

        private void OnValidate()
        {
            if (button != null && button.image != null && offSprite != null && onSprite != null)
                ApplySprite();
        }

#endif

        #endregion

        #region ToggleButton

        [SerializeField] private Button button;

        [Space] [SerializeField] private Sprite offSprite;
        [SerializeField] private Sprite onSprite;

        [SerializeField] private bool isOn = false;

        [Space] [SerializeField] private UnityEvent<bool> onValueChanged;

        /// <summary> 供代码订阅 isOn 变化。Inspector 中仍使用 onValueChanged。 </summary>
        public UnityEvent<bool> OnValueChanged => onValueChanged;

        public bool IsOn
        {
            get => isOn;
            set
            {
                if (isOn == value) return;

                isOn = value;
                ApplySprite();
                onValueChanged?.Invoke(isOn);
            }
        }

        public void SetOn(bool value) => IsOn = value;

        public void Toggle()
        {
            IsOn = !isOn;
        }

        private void ApplySprite()
        {
            if (button == null || button.image == null) return;
            button.image.sprite = isOn ? onSprite : offSprite;
        }

        #endregion
    }
}