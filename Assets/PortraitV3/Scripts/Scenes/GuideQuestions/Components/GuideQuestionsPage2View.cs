using System.Linq;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Utils;
using PortraitV3.Scripts.Scenes.GuideQuestions;
using PortraitV3.Scripts.Scenes.GuideQuestions.Components;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Scenes.GuideQuestions.Components
{
    public class GuideQuestionsPage2View : DataView<GuideQuestionsViewModel>
    {
        #region MonoBehaviour

        private void Awake()
        {
            nextBtn.onClick.AddListener(OnNextClicked);

            const int expectedCount = 12;
            var questionValues = App.Instance.SubjectInfo.QuestionValues;
            if (questionViews == null || questionViews.Length != expectedCount || questionValues.Length != expectedCount)
                return;

            for (var i = 0; i < 12; i++)
            {
                // if (questionViews[i] == null) continue;
                var index = i;
                questionViews[i].ValueChanged += (v) =>
                {
                    questionValues[index] = v;
                    App.Instance.SubjectInfo.Pad.Value = PadUtil.ToPad(App.Instance.SubjectInfo.QuestionValues.Select(x => (float)x).ToArray());
                };
                questionValues[index] = questionViews[i].Value;
            }

            App.Instance.SubjectInfo.Pad.Value = PadUtil.ToPad(App.Instance.SubjectInfo.QuestionValues.Select(x => (float)x).ToArray());
        }

        #endregion

        #region GuideQuestionsPage2View

        [SerializeField] private QuestionView[] questionViews;
        [FormerlySerializedAs("nextButton")] [SerializeField] private Button nextBtn;

        private void OnNextClicked()
        {
            Debug.Log($"QuestionValues: [{string.Join(", ", App.Instance.SubjectInfo.QuestionValues)}]");
        }

        public async void ShowPage() { }

        #endregion
    }
}