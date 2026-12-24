using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace PortraitV3.Scripts.Scenes.Chatings
{
    public class ChattingAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            var viewModel = new ChattingViewModel();
            await SceneManager.LoadSceneAsync("Chatting").ToUniTask();
            var scene = Object.FindFirstObjectByType<ChattingScene>() ?? throw new Exception($"{nameof(ChattingScene)} not found");
            scene.ViewModel = viewModel;
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<ChattingScene>() ?? throw new Exception($"{nameof(ChattingScene)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}
