using Koyou.Reactives;
using UnityEngine;

namespace PortraitV3.Scripts.Scenes.Chatings
{
    public class ChattingViewModel
    {
        public Reactive<Texture2D> SourceTexture { get; } = new();
    }
}
