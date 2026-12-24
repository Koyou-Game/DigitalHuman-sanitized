using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace PortraitV3.Scripts.Scenes.Results
{
    public class ResultAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new ResultViewModel();
            await SceneManager.LoadSceneAsync("Result").ToUniTask();
            var scene = Object.FindFirstObjectByType<ResultScene>() ?? throw new Exception($"{nameof(ResultScene)} not found");
            scene.ViewModel = viewModel;
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<ResultScene>() ?? throw new Exception($"{nameof(ResultScene)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}
