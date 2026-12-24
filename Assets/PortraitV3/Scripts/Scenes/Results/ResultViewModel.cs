using JetBrains.Annotations;
using PortraitV3.Scripts.Entities;

namespace PortraitV3.Scripts.Scenes.Results
{
    public class ResultViewModel
    {
        /// <summary>Left emotion label (e.g. 平静). </summary>
        public string LeftEmotionA { get; set; }

        /// <summary>Right emotion label (e.g. 焦虑). </summary>
        public string LeftEmotionB { get; set; }

        /// <summary>Score value (e.g. 25). </summary>
        public string ScoreValue { get; set; }

        /// <summary>Date string (e.g. 2025/11). </summary>
        public string DateValue { get; set; }

        /// <summary>面部识别 value. </summary>
        public string HeaderFaceValue { get; set; }

        /// <summary>主观量表 value. </summary>
        public string HeaderSubjectiveValue { get; set; }

        /// <summary>情绪色彩：RGB 六位十六进制（无 #），与肖像生成主色一致。 </summary>
        public string HeaderColorHex { get; set; }

        /// <summary>情绪图形 value（与肖像 prompt 背景图形文案一致）。 </summary>
        public string HeaderShapeValue { get; set; }

        public void InitData([NotNull] SubjectInfo subjectInfo)
        {
            var face = subjectInfo.Emotion;
            var subjective = subjectInfo.Feeling;

            HeaderFaceValue = string.IsNullOrEmpty(face) ? "平静" : face;
            HeaderSubjectiveValue = string.IsNullOrEmpty(subjective) ? "温和" : subjective;
            LeftEmotionA = HeaderFaceValue;
            LeftEmotionB = HeaderSubjectiveValue;

            HeaderColorHex = subjectInfo.PortraitColorHex ?? "";
            HeaderShapeValue = string.IsNullOrEmpty(subjectInfo.PortraitShape) ? "◇" : subjectInfo.PortraitShape;
        }
    }
}
