using Shapes;
using TMPro;
using UnityEngine;

namespace Scenes.Games.Components
{
    public class Signal : MonoBehaviour
    {
        #region MonoBehaviour

        private void Start()
        {
            UpdateVisuals();
        }

        private void OnValidate()
        {
            UpdateVisuals();
        }

        #endregion

        #region Signal

        [SerializeField] private Disc disc;
        [SerializeField] private TMP_Text text;

        [Space] [SerializeField] private Color hangColor = Color.yellow;
        [SerializeField] private Color successColor = Color.green;
        [SerializeField] private Color failureColor = Color.red;

        
        [Space] [SerializeField] private SignalState state;
        
        [SerializeField] private string title;

        public SignalState State
        {
            get => state;
            set
            {
                state = value;
                UpdateVisuals();
            }
        }

        public string Title
        {
            get => title;
            set
            {
                title = value;
                UpdateVisuals();
            }
        }

        public enum SignalState
        {
            Hang,
            Success,
            Failure,
        }

        private void UpdateVisuals()
        {
            if (disc == null || text == null)
                return;

            // 更新文本
            text.text = title;

            // 根据状态更新颜色
            switch (state)
            {
                case SignalState.Hang:
                    disc.Color = hangColor;
                    break;
                case SignalState.Success:
                    disc.Color = successColor;
                    break;
                case SignalState.Failure:
                    disc.Color = failureColor;
                    break;
            }
        }

        #endregion
    }
}