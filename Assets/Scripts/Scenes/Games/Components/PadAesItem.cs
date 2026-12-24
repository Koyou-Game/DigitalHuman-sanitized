using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scenes.Games.Components
{
    public class PadAesItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text leftText;
        public Slider slider;
        [SerializeField] private TMP_Text rightText;

        [Space] [SerializeField] private string left;
        [SerializeField] private string right;

#if UNITY_EDITOR
        private void OnValidate()
        {
            leftText.text = left;
            rightText.text = right;
        }
#endif
    }
}