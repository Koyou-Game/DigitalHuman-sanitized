using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Scenes.GuideHis
{
    public class GuideHiAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new GuideHiViewModel();
            await SceneManager.LoadSceneAsync("GuideHi").ToUniTask();
            var scene = Object.FindFirstObjectByType<GuideHiScene>() ?? throw new Exception($"{nameof(GuideHiScene)} not found");
            scene.ViewModel = viewModel;
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<GuideHiScene>() ?? throw new Exception($"{nameof(GuideHiScene)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}