using System;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

namespace Koyou.Extensions
{
    public static class ButtonExtensions
    {
        public static void AddClickAsyncListener(this Button button, Func<UniTask> asyncAction)
        {
            button.onClick.AddListener(() => WrapButtonClick(button, asyncAction));
        }

        /// <summary>
        /// todo 这里remove能remove成功吗？
        /// 
        /// </summary>
        /// <param name="button"></param>
        /// <param name="asyncAction"></param>
        public static void RemoveClickAsyncListener(this Button button, Func<UniTask> asyncAction)
        {
            button.onClick.RemoveListener(() => WrapButtonClick(button, asyncAction));
        }

        private static void WrapButtonClick(Button button, Func<UniTask> asyncAction)
        {
            // 禁用按钮，防止重复点击
            button.interactable = false;

            // 执行异步操作并在完成后恢复按钮状态
            asyncAction().ContinueWith(() =>
            {
                // 操作完成后恢复按钮可交互状态
                button.interactable = true;
            }).Forget();
        }
    }
} 