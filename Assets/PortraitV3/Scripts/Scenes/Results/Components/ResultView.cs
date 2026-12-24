using Cysharp.Threading.Tasks;
using Koyou.Commons.Components;
using PortraitV3.Scripts.Scenes.Results;
using PortraitV3.Scripts.Scenes.Results.Components;
using UnityEngine;
using UnityEngine.Serialization;

namespace Scenes.Results.Components
{
    public class ResultView : DataView<ResultViewModel>
    {
        #region DataView<ResultViewModel>

        public override async UniTask LoadData(ResultViewModel data)
        {
            await base.LoadData(data);
            Data.InitData(App.Instance.SubjectInfo);
            await resultDocView.LoadData(App.Instance.SubjectInfo);
        }

        public override async UniTask UnloadData()
        {
            await resultDocView.UnloadData();
            await base.UnloadData();
        }

        #endregion

        #region ResultView

        [FormerlySerializedAs("_resultDocView")] [SerializeField] private ResultDocView resultDocView;

        #endregion
    }
}