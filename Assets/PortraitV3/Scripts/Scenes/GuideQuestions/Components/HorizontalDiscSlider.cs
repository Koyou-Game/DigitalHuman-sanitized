using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Shapes;

namespace PortraitV3.Scripts.Scenes.GuideQuestions.Components
{
    /// <summary>
    /// 自定义水平滑块：左右拖拽 -4~4。225°~-45° 按角度 9 等份；
    /// value=0 只显示正中间一份，value=-4 从最左到中间，value=4 从中间到最右。
    /// 垂直滑动时转发给父级 ScrollRect，不拦截。
    /// </summary>
    public class HorizontalDiscSlider : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private const float AngleDegLeft = 225f;   // 最左
        private const float AngleDegRight = -45f;  // 最右
        private const int SegmentCount = 9;        // 9 等份，中间一份为 index 4
        private const float DragDirectionThreshold = 5f;

        [SerializeField] private RectTransform _dragArea;
        [SerializeField] private Disc _disc;
        [SerializeField] private Disc _discHandle;

        [SerializeField] [Range(-4, 4)] private int _value;

        private Vector2 _dragStartPosition;
        private bool _dragDirectionDecided;
        private bool _dragIsVertical;
        private ScrollRect _parentScrollRect;

        /// <summary> 当前取值（-4 ~ 4） </summary>
        public int Value => _value;

        /// <summary> 数值变化时触发 </summary>
        public event Action<int> ValueChanged;

        private void Awake()
        {
            if (_dragArea == null)
                _dragArea = GetComponent<RectTransform>();
            ApplyValueToDisc();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            ApplyValueToDisc();
        }
#endif

        /// <summary> 外部设置当前值（如初始化） </summary>
        public void SetValue(int newValue)
        {
            newValue = Mathf.Clamp(newValue, -4, 4);
            if (_value == newValue) return;
            _value = newValue;
            ApplyValueToDisc();
            ValueChanged?.Invoke(_value);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dragDirectionDecided = false;
            _dragStartPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_dragDirectionDecided)
            {
                Vector2 delta = eventData.position - _dragStartPosition;
                if (delta.sqrMagnitude < DragDirectionThreshold * DragDirectionThreshold)
                    return;
                _dragDirectionDecided = true;
                _dragIsVertical = Mathf.Abs(delta.y) >= Mathf.Abs(delta.x);
                if (_dragIsVertical)
                {
                    _parentScrollRect ??= GetComponentInParent<ScrollRect>();
                    if (_parentScrollRect != null)
                        ExecuteEvents.Execute(_parentScrollRect.gameObject, eventData, ExecuteEvents.beginDragHandler);
                }
            }

            if (_dragIsVertical)
            {
                if (_parentScrollRect != null)
                    ExecuteEvents.Execute(_parentScrollRect.gameObject, eventData, ExecuteEvents.dragHandler);
            }
            else
            {
                SetValueFromScreenPoint(eventData);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dragDirectionDecided && _dragIsVertical && _parentScrollRect != null)
                ExecuteEvents.Execute(_parentScrollRect.gameObject, eventData, ExecuteEvents.endDragHandler);
        }

        private void SetValueFromScreenPoint(PointerEventData eventData)
        {
            RectTransform rect = _dragArea != null ? _dragArea : GetComponent<RectTransform>();
            if (rect == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rect, eventData.position, eventData.pressEventCamera, out Vector2 local))
                return;
            float w = rect.rect.width;
            if (w <= 0f) return;
            float t = Mathf.Clamp01((local.x + w * 0.5f) / w);
            int newValue = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(-4f, 4f, t)), -4, 4);
            if (newValue == _value) return;
            _value = newValue;
            ApplyValueToDisc();
            ValueChanged?.Invoke(_value);
        }

        private void ApplyValueToDisc()
        {
            if (_disc == null) return;
            // 225°~-45° 共 270°，9 等份每份 30°；边界 0..9 对应 225° 到 -45°
            float segmentDeg = (AngleDegLeft - AngleDegRight) / SegmentCount;
            int centerIndex = SegmentCount / 2; // 4，正中间一份为 [4,5)
            int leftBound = centerIndex + Mathf.Min(0, _value);   // value=-4→0, 0→4, 4→4
            int rightBound = centerIndex + 1 + Mathf.Max(0, _value); // value=-4→5, 0→5, 4→9
            float startDeg = AngleDegLeft - leftBound * segmentDeg;
            float endDeg = AngleDegLeft - rightBound * segmentDeg;
            _disc.AngRadiansStart = startDeg * Mathf.Deg2Rad;
            _disc.AngRadiansEnd = endDeg * Mathf.Deg2Rad;

            // 同步 DiscHandle 角度：用 Disc 的起止角度，value -4→225°，value 4→-45°
            if (_discHandle != null)
            {
                float t = (_value + 4f) / 8f;
                float handleAngleDeg = Mathf.Lerp(AngleDegLeft, AngleDegRight, t);
                float handleAngleRad = handleAngleDeg * Mathf.Deg2Rad;
                const float halfArcDeg = 5f; // 把手弧宽 ±5°
                float halfArcRad = halfArcDeg * Mathf.Deg2Rad;
                _discHandle.AngRadiansStart = handleAngleRad - halfArcRad;
                _discHandle.AngRadiansEnd = handleAngleRad + halfArcRad;
            }
        }
    }
}
