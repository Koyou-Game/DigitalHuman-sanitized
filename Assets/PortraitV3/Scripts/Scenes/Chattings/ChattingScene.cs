using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.Results;
using Scenes.Chattings.Components;
using UnityEngine;

namespace PortraitV3.Scripts.Scenes.Chatings
{
    public class ChattingScene : BaseScene
    {
        public ChattingViewModel ViewModel { get; set; }

        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new ChattingViewModel();
                RunSceneFlow();
            }
#endif
        }

        #endregion

        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();
            await chattingView.LoadData(ViewModel);
        }

        public void LoadNextScene()
        {
            AppStateMachine.Instance.EnqueueState(new ResultAppState());
        }

        public override async UniTask Exit()
        {
            await chattingView.UnloadData();
            await base.Exit();
        }

        #endregion

        #region ChattingScene

        [SerializeField] private ChattingView chattingView;

        #endregion
    }
}