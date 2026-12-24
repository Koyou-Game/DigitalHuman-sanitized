using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace PortraitV3.Scripts.Scenes.GuideQuestions
{
    public class GuideQuestionsAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new GuideQuestionsViewModel();
            await SceneManager.LoadSceneAsync("GuideQuestions").ToUniTask();
            var scene = Object.FindFirstObjectByType<GuideQuestionsScene>() ?? throw new Exception($"{nameof(GuideQuestionsScene)} not found");
            scene.ViewModel = viewModel;
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<GuideQuestionsScene>() ?? throw new Exception($"{nameof(GuideQuestionsScene)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}
