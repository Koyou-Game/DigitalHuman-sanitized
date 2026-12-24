using Koyou.Commons;
using PortraitV3.Scripts.Entities;

public class App : SingletonMonoBehaviour<App>
{
    #region MonoBehaviour

    protected override void Awake()
    {
        base.Awake();
        SubjectInfo.LoadFromCache();
    }

    #endregion

    #region App

    public readonly SubjectInfo SubjectInfo = new SubjectInfo();

    #endregion
}