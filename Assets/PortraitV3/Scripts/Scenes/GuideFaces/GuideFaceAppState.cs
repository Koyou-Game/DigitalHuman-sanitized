using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideFaces;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Scenes.GuideFaces
{
    public class GuideFaceAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new GuideFaceViewModel();
            await SceneManager.LoadSceneAsync("GuideFace").ToUniTask();
            var scene = Object.FindFirstObjectByType<GuideFaceScene>() ?? throw new Exception($"{nameof(GuideFaceScene)} not found");
            scene.ViewModel = viewModel;
        }

        public override async UniTask Exit()
        {
            await base.Exit();
        }
    }
}
