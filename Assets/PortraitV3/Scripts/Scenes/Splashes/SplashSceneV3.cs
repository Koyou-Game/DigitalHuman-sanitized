using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using Scenes.GuideHis;

namespace Scenes.Splashes
{
    public class SplashSceneV3 : BaseScene
    {
        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();

            AppStateMachine.Instance.EnqueueState(new GuideHiAppState());
        }

        public override async UniTask Exit()
        {
            await base.Exit();
        }

        #endregion
    }
}