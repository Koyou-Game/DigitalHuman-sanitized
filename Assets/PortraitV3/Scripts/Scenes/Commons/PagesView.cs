using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Scenes.Commons
{
    /// <summary>
    /// 多页面视图管理器
    /// 用于管理多个页面的显示和切换，支持顺序导航
    /// 适用于向导流程、教程、多步骤表单等场景
    /// </summary>
    public class PagesView : MonoBehaviour
    {
        #region MonoBehaviour

        /// <summary>
        /// Unity 生命周期方法：对象初始化时调用
        /// </summary>
        private void Awake()
        {
            if (loadPagesOnAwake)
            {
                LoadPages().Forget();
            }
        }

        #endregion

        #region PagesView

        /// <summary>
        /// 是否在 Awake 时自动调用 InitPages，默认为 true
        /// </summary>
        [FormerlySerializedAs("initPagesOnAwake")] [SerializeField] private bool loadPagesOnAwake = true;

        /// <summary>
        /// 页面视图数组
        /// 在 Unity Inspector 中配置，按顺序排列
        /// </summary>
        [SerializeField] private PageView[] pageViews;

        /// <summary>
        /// 当前显示中的页面索引，-1 表示尚未显示过任何页
        /// </summary>
        private int _currentPageIndex = -1;

        /// <summary>
        /// 最后一个页面的"下一步"按钮点击事件
        /// 当用户点击最后一页的"下一步"按钮时触发
        /// 可在 Unity Inspector 中配置回调
        /// </summary>
        [SerializeField] private UnityEvent onLastPageNext;

        /// <summary>
        /// 初始化所有页面（异步），设置初始显示状态并绑定每个页面的导航事件
        /// </summary>
        public async UniTask LoadPages()
        {
            // 检查页面数组是否有效
            if (pageViews is not { Length: > 0 }) return;

            // 默认显示第一个页面（索引 0），等待其 OnPageShown 异步完成
            await ShowPageAsync(0);

            // 遍历所有页面，为每个页面绑定"下一步"按钮的点击事件
            for (var i = 0; i < pageViews.Length; i++)
            {
                // 跳过空引用
                if (pageViews[i] == null) continue;

                // 保存当前索引到局部变量，避免闭包问题
                var currentIndex = i;

                if (i == pageViews.Length - 1)
                {
                    // 最后一个页面：点击"下一步"时触发 onLastPageNext 事件
                    pageViews[i].SetOnNextClick(() => { onLastPageNext?.Invoke(); });
                }
                else
                {
                    // 非最后一个页面：点击"下一步"时跳转到下一个页面（异步，不阻塞点击）
                    pageViews[i].SetOnNextClick(() => _ = ShowPageAsync(currentIndex + 1));
                }
            }
        }

        /// <summary>
        /// 显示指定索引的页面（异步）
        /// 先等待被隐藏页的 OnPageHidden 完成，再显示目标页并等待其 OnPageShown 完成
        /// </summary>
        /// <param name="index">要显示的页面索引（从 0 开始）</param>
        private async Task ShowPageAsync(int index)
        {
            // 检查页面数组是否有效
            if (pageViews is not { Length: > 0 }) return;

            // 检查索引是否在有效范围内
            if (index < 0 || index >= pageViews.Length) return;

            // 1. 先调用当前页的 OnPageHidden（若有且与目标页不同），并等待其异步完成
            if (_currentPageIndex >= 0 && _currentPageIndex != index && pageViews[_currentPageIndex] != null)
            {
                await pageViews[_currentPageIndex].InvokePageHiddenAsync();
            }

            // 2. 隐藏所有页面
            foreach (var pageView in pageViews)
            {
                if (pageView != null)
                {
                    pageView.gameObject.SetActive(false);
                }
            }

            // 3. 显示目标页面
            if (pageViews[index] != null)
            {
                pageViews[index].gameObject.SetActive(true);
            }

            // 4. 再调用目标页的 OnPageShown，并等待其异步完成
            if (pageViews[index] != null)
            {
                await pageViews[index].InvokePageShownAsync();
            }

            _currentPageIndex = index;
        }

        #endregion
    }
}