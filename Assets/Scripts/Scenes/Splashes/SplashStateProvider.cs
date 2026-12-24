#if UNITASK_SUPPORT
using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using Object = UnityEngine.Object;

namespace Scenes.Splashes
{
    public class SplashStateProvider : AppStateProvider
    {
        public override IAppState GetState()
        {
            return new SplashState();
        }
    }

    public class SplashState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();
            var scene = Object.FindFirstObjectByType<SplashScene>() ?? throw new Exception($"{nameof(SplashScene)} not found");
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<SplashScene>() ?? throw new Exception($"{nameof(SplashScene)} not found");
            await scene.Exit();
            await base.Exit();
        }
    }
}
#endif