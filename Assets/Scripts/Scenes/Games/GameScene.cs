using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using UnityEngine;

namespace Scenes.Games
{
    public class GameScene : BaseScene
    {
        #region BaseScene

        private void Start()
        {
#if UNITY_EDITOR
            if (ViewModel == null)
            {
                ViewModel = new GameAgent();
                RunSceneFlow();
            }
#endif
        }

        public override async UniTask Enter()
        {
            await base.Enter();
            await gameView.LoadData(ViewModel);
        }

        public override async UniTask Exit()
        {
            await gameView.UnloadData();
            await base.Exit();
        }

        #endregion

        #region GameScene

        [SerializeField] private GameManager gameView;

        public GameAgent ViewModel { get; set; }

        #endregion
    }
}