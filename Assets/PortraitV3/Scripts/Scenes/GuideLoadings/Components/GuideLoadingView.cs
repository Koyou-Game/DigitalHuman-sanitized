using Cysharp.Threading.Tasks;
using Koyou.Commons.Components;
using Koyou.Frameworks;
using PortraitV3.Scripts.Scenes.GuideLoadings;
using Scenes.Commons;
using UnityEngine;

namespace Scenes.GuideLoadings.Components
{
    public class GuideLoadingView : DataView<GuideLoadingViewModel>
    {
        #region DataView<GuideLoadingViewModel>

        public override async UniTask LoadData(GuideLoadingViewModel data)
        {
            await base.LoadData(data);
            await pagesView.LoadPages();
        }

        public override async UniTask UnloadData()
        {
            await base.UnloadData();
        }

        #endregion

        #region GuideLoadingView

        [SerializeField] private PagesView pagesView;

        #endregion
    }
}