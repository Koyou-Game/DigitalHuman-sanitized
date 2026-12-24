using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Scenes.Games
{
    public class GameState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();
            await SceneManager.LoadSceneAsync("Game").ToUniTask();
            var scene = Object.FindFirstObjectByType<GameScene>() ?? throw new Exception($"{nameof(GameScene)} not found");
            scene.ViewModel = new GameAgent();
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<GameScene>() ?? throw new Exception($"{nameof(GameScene)} not found");
            await scene.Exit();
            await base.Exit();
        }
    }
}