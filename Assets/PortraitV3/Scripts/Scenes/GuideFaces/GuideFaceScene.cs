using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideQuestions;
using Scenes.GuideFaces.Components;
using UnityEngine;

namespace PortraitV3.Scripts.Scenes.GuideFaces
{
    public class GuideFaceScene : BaseScene
    {
        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new GuideFaceViewModel();
                RunSceneFlow();
            }
#endif
        }

        #endregion

        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();
            await page2View.LoadData(ViewModel);
        }

        public override async UniTask Exit()
        {
            await page2View.UnloadData();
            await base.Exit();
        }

        #endregion

        #region GuideFaceScene

        public GuideFaceViewModel ViewModel { get; set; }

        [SerializeField] private GuideFacePage2View page2View;

        public void LoadNextScene()
        {
            AppStateMachine.Instance.EnqueueState(new GuideQuestionsAppState());
        }

        #endregion
    }
}