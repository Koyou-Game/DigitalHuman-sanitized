using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideLoadings;
using Scenes.GuideLoadings.Components;
using UnityEngine;

namespace Scenes.GuideLoadings
{
    public class GuideLoadingScene : BaseScene
    {
        public GuideLoadingViewModel ViewModel { get; set; }

        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            // 测试
            if (ViewModel == null)
            {
                App.Instance.SubjectInfo.QuestionValues = new int[12];

                ViewModel = new GuideLoadingViewModel();
                RunSceneFlow();
            }
#endif
        }

        #endregion

        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();
            await guideLoadingView.LoadData(ViewModel);
        }

        public override async UniTask Exit()
        {
            await guideLoadingView.UnloadData();
            await base.Exit();
        }

        #endregion

        #region GuideLoadingScene

        [SerializeField] private GuideLoadingView guideLoadingView;

        #endregion
    }
}