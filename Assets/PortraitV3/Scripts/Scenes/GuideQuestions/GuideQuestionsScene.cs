using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideLoadings;

namespace PortraitV3.Scripts.Scenes.GuideQuestions
{
    public class GuideQuestionsScene : BaseScene
    {
        public GuideQuestionsViewModel ViewModel { get; set; }

        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new GuideQuestionsViewModel();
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
            AppStateMachine.Instance.EnqueueState(new GuideLoadingAppState());
        }

        public override async UniTask Exit()
        {
            await base.Exit();
        }

        #endregion
    }
}
