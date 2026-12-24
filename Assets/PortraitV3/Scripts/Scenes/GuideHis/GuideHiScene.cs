using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideFaces;
using Scenes.GuideFaces;

namespace Scenes.GuideHis
{
    public class GuideHiScene : BaseScene
    {
        public GuideHiViewModel ViewModel { get; set; }

        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new GuideHiViewModel();
                RunSceneFlow();
            }
#endif
        }

        #endregion

        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();
        }

        public void LoadNextScene()
        {
            AppStateMachine.Instance.EnqueueState(new GuideFaceAppState());
        }

        public override async UniTask Exit()
        {
            await base.Exit();
        }

        #endregion
    }
}
