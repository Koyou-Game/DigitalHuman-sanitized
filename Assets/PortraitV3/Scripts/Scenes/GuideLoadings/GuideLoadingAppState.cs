using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using Scenes.GuideLoadings;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace PortraitV3.Scripts.Scenes.GuideLoadings
{
    public class GuideLoadingAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new GuideLoadingViewModel();
            await SceneManager.LoadSceneAsync("GuideLoading").ToUniTask();
            var scene = Object.FindFirstObjectByType<GuideLoadingScene>() ?? throw new Exception($"{nameof(GuideLoadingScene)} not found");
            scene.ViewModel = viewModel;
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<GuideLoadingScene>() ?? throw new Exception($"{nameof(GuideLoadingScene)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}
