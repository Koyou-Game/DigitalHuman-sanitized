using UnityEngine;

namespace Components
{
    /// <summary>
    /// 引导题形状/材质视觉控制器的基类；子类实现 <see cref="ChangeValue"/> 以响应答题档位变化。
    /// UnityEvent 等可绑定到具体组件上的 <see cref="ChangeValue"/>。
    /// </summary>
    public abstract class BaseShapeController : MonoBehaviour
    {
        #region MonoBehaviour

        /// <summary>
        /// 进入场景后同步一次材质/VFX；滑条仅在变化时触发 UnityEvent，故需与 <see cref="_initialValueOnStart"/> 对齐。
        /// 子类若再实现 <c>Start</c>，须先调用 <c>base.Start()</c>。
        /// </summary>
        protected virtual void Start()
        {
            ChangeValue(_initialValueOnStart);
        }

        #endregion

        #region BaseShapeController

        [Tooltip("与场景中滑条初始档位一致；Start 时自动调用一次 ChangeValue，无需等首次拖动。")]
        [SerializeField] private int _initialValueOnStart;

        /// <summary>
        /// 根据答题档位更新视觉表现。
        /// </summary>
        /// <param name="value">逻辑输入档位。</param>
        public abstract void ChangeValue(int value);

        #endregion
    }
}
