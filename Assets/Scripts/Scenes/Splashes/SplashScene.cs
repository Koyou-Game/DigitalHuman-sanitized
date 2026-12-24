using Cysharp.Threading.Tasks;
using Koyou.Frameworks;
using Scenes.Games;
using UnityEngine;

namespace Scenes.Splashes
{
    public class SplashScene : BaseScene
    {
        #region BaseScene

        private void Start()
        {
#if UNITY_EDITOR
            RunSceneFlow();
#endif
        }

        public override async UniTask Enter()
        {
            await base.Enter();
            await splashView.LoadData(null);
         }

        public override async UniTask Exit()
        {
            await splashView.UnloadData();
            await base.Exit();
        }

        #endregion

        #region SplashScene

        [SerializeField] private SplashView splashView;

        #endregion
    }
}