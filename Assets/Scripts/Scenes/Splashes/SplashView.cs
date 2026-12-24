using Cysharp.Threading.Tasks;
using Koyou.Commons;
using Koyou.Commons.Components;
using Koyou.Frameworks;
using Scenes.Games;

namespace Scenes.Splashes
{
    public class SplashView : DataView<object>
    {
        #region DataView<object>

        public override async UniTask LoadData(object data)
        {
            await base.LoadData(data);
            await UniTask.Delay(200);
            LaunchComfyUi();
            AppStateMachine.Instance.EnqueueState(new GameState());
        }

        public override async UniTask UnloadData()
        {
            await base.UnloadData();
        }

        #endregion

        private void LaunchComfyUi()
        {
            Log.N($"Launching Comfy UI");
        }
    }
}