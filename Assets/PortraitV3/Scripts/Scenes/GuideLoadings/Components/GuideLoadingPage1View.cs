using System.Linq;
using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Koyou.Commons.Components;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.Chatings;
using PortraitV3.Scripts.Scenes.GuideLoadings;
using PortraitV3.Scripts.Utils;
using Scenes.GuideQuestions.Components;
using UnityEngine;
using UnityEngine.UI;
using UseCases;

namespace Scenes.GuideLoadings.Components
{
    public class GuideLoadingPage1View : DataView<GuideLoadingViewModel>
    {
        #region GuideLoadingPage1View

        [SerializeField] private Text descriptionText;

        public async void ShowPage()
        {
            var subjectInfo = App.Instance.SubjectInfo;

            UpdateProgressText(0);

            // PAD 情绪维度数据检查
            if (subjectInfo.QuestionValues == null || subjectInfo.QuestionValues.Length < 12)
            {
                Log.W($"QuestionValues 为空或长度小于 12，无法计算 PAD。长度: {subjectInfo.QuestionValues?.Length ?? 0}");
                LoadNextScene();
                return;
            }

            // 将 int[] 转换为 float[]
            var questionValues = subjectInfo.QuestionValues.Take(12).Select(x => (float)x).ToArray();

            var pad = PadUtil.ToPad(questionValues);
            subjectInfo.Pad.Value = pad;
            Log.N($"PAD 值已计算 - 愉悦: {pad.x:F2}, 唤醒: {pad.y:F2}, 支配: {pad.z:F2}");
            UpdateProgressText(20);

            var savedPath = subjectInfo.facePath;
            Log.N($"性别检测用例开始执行，保存路径:{savedPath}");

            // 上传一次拿到 URL，供后续人脸/情绪识别共用，避免重复上传
            var uploadedImageUrl = await OssUploadUseCase.Execute(savedPath);

            // Male / Female
            // var getGenderWorkflowPath = "GenderDetector2".EnsureExtension("json");
            // var workflow = FileUtil.ReadStreamingAssetsFile(getGenderWorkflowPath);
            // var gender = await GetGenderUseCase.Execute(workflow, savedPath); // comfyui 检测
            var faceInfo = await GetFaceInfoUseCase.Execute(uploadedImageUrl); // 阿里去检测
            var genderEn = faceInfo?.GenderEn;
            var age = faceInfo?.Age;
            // 这里改性别
            // gender= "Male";
            // gender= "Female";
            Log.N($"性别检测用例执行完成，性别提示:{genderEn}");
            subjectInfo.Gender = genderEn;
            UpdateProgressText(40);

            Log.N($"情绪检测用例开始执行，保存路径:{savedPath}");
            // var getEmotionWorkflowPath = "emotionDetect".EnsureExtension("json");
            // var emotionWorkflow = FileUtil.ReadStreamingAssetsFile(getEmotionWorkflowPath);
            // var emotion = await GetEmotionUseCase.Execute(emotionWorkflow, savedPath);
            var emotion = await GetEmotionV2UseCase.Execute(uploadedImageUrl);
            Log.N($"情绪检测用例执行完成，情绪:{emotion}");
            subjectInfo.Emotion = emotion;
            UpdateProgressText(60);

            var feeling = PadUtil.GetFeeling(pad);
            subjectInfo.Feeling = feeling;

            var color = PadToner.Instance.GetColorFromPad(pad);

            // var prompt = Prompt.Combine(subjectInfo.Gender ?? string.Empty, subjectInfo.Emotion ?? string.Empty);
            // Log.N($"肖像生成用例开始执行，prompt:{prompt}");
            // var generateWorkflowPath = "generate2".EnsureExtension("json");
            // var generateWorkflow = FileUtil.ReadStreamingAssetsFile(generateWorkflowPath);
            // var portraitPath = await GeneratePortraitUseCase.Execute(generateWorkflow, prompt);
            var portraitPath = await GeneratePortraitV3UseCase.Execute(genderEn, emotion, pad, feeling, color, age);
            Log.N($"肖像生成用例执行完成，portraitPath:{portraitPath}");
            subjectInfo.PortraitPath = portraitPath;
            UpdateProgressText(80);

            await UniTask.Delay(2000);
            UpdateProgressText(100);
            LoadNextScene();
        }

        private void LoadNextScene()
        {
            AppStateMachine.Instance.EnqueueState(new ChattingAppState());
        }

        private void UpdateProgressText(int percent)
        {
            if (descriptionText == null) return;

            descriptionText.text = $"你的情绪空间坐标位置.....\n\n正在生成中 {percent}%";
        }

        #endregion
    }
}