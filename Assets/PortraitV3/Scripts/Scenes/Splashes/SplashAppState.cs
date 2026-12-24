#if UNITASK_SUPPORT
using System;
using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using Object = UnityEngine.Object;

namespace Scenes.Splashes
{
    public class SplashAppState : AppState
    {
        public override async UniTask Enter()
        {
            await base.Enter();
            var scene = Object.FindFirstObjectByType<SplashSceneV3>() ?? throw new Exception($"{nameof(SplashSceneV3)} not found");
            await scene.Enter();
        }

        public override async UniTask Exit()
        {
            var scene = Object.FindFirstObjectByType<SplashSceneV3>() ?? throw new Exception($"{nameof(SplashSceneV3)} not found");
            await scene.Exit();

            await base.Exit();
        }
    }
}
#endif