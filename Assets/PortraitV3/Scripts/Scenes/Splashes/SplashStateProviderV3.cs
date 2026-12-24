using Koyou.Frameworks;

namespace Scenes.Splashes
{
    public class SplashStateProviderV3 : AppStateProvider
    {
        public override IAppState GetState() => new SplashAppState();
    }
}