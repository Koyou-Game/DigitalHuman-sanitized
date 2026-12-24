using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Scenes.Commons
{
    public class PageView : MonoBehaviour
    {
        #region PageView

        [SerializeField] private Button nextBtn;

        /// <summary>
        /// 页面显示时触发（如 SetActive(true) 或首次启用时）
        /// 可在 Unity Inspector 中配置回调
        /// </summary>
        [SerializeField] private UnityEvent onPageShown;

        /// <summary>
        /// 页面隐藏时触发（如 SetActive(false) 时）
        /// 可在 Unity Inspector 中配置回调
        /// </summary>
        [SerializeField] private UnityEvent onPageHidden;

        public void SetOnNextClick(UnityAction call)
        {
            nextBtn?.onClick.AddListener(call);
        }

        /// <summary>
        /// 由 PagesView 在切换页时调用，先触发同步事件再执行异步逻辑（可重写以加入耗时操作）
        /// </summary>
        public async Task InvokePageHiddenAsync()
        {
            onPageHidden?.Invoke();
            await OnPageHiddenAsync();
        }

        /// <summary>
        /// 由 PagesView 在切换页时调用，先触发同步事件再执行异步逻辑（可重写以加入耗时操作）
        /// </summary>
        public async Task InvokePageShownAsync()
        {
            onPageShown?.Invoke();
            await OnPageShownAsync();
        }

        /// <summary>
        /// 页面隐藏时的异步逻辑，子类重写以执行加载、动画等耗时操作
        /// </summary>
        protected virtual Task OnPageHiddenAsync() => Task.CompletedTask;

        /// <summary>
        /// 页面显示时的异步逻辑，子类重写以执行加载、动画等耗时操作
        /// </summary>
        protected virtual Task OnPageShownAsync() => Task.CompletedTask;

        #endregion
    }
}