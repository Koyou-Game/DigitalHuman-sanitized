using System;
using Cysharp.Threading.Tasks;
using Koyou.Commons.Components;
using R3;
using UnityEngine;

namespace Scenes.Games.Components
{
    public class DrivingView : DataView<GameAgent>
    {
        #region DataView<GameViewModel>

        private IDisposable _playTriggerDisposable;

        public override async UniTask LoadData(GameAgent data)
        {
            await base.LoadData(data);

            // Add PlayTrigger listener
            _playTriggerDisposable = Data.PlayTrigger.AsFlow()
                .Skip(1)
                .Subscribe(_ => { voiceAs.Play(); });
        }

        public override async UniTask UnloadData()
        {
            _playTriggerDisposable.Dispose();
            await base.UnloadData();
        }

        #endregion

        #region DrivingView

        [SerializeField] private AudioSource voiceAs;

        #endregion
    }
}