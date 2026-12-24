using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.Results.Components;
using Scenes.Results.Components;
using UnityEngine;

namespace PortraitV3.Scripts.Scenes.Results
{
    public class ResultScene : BaseScene
    {
        #region MonoBehaviour

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new ResultViewModel();
                RunSceneFlow();
            }
#endif
        }

        #endregion

        #region BaseScene

        public override async UniTask Enter()
        {
            await base.Enter();
            await resultView.LoadData(ViewModel);
        }

        public override async UniTask Exit()
        {
            await resultView.UnloadData();
            await base.Exit();
        }

        #endregion

        #region ResultScene

        public ResultViewModel ViewModel { get; set; }

        [SerializeField] private ResultView resultView;

        #endregion
    }
}