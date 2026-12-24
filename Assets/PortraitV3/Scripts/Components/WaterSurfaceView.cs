using Koyou.Commons;
using UnityEngine;

namespace PortraitV3.Scripts.Components
{
    /// <summary>
    /// 用来处理点击后生成涟漪
    /// </summary>
    public class WaterSurfaceView : SingletonMonoBehaviour<WaterSurfaceView>
    {
        #region MonoBehaviour

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0) || rippleViewPfb == null || _collider == null)
            {
                return;
            }

            if (!TryGetClickWorldPoint(out Vector3 worldPoint))
            {
                return;
            }

            worldPoint.z = transform.position.z;
            Instantiate(rippleViewPfb, worldPoint, Quaternion.identity, transform);
        }

        #endregion

        #region Input

        private bool TryGetClickWorldPoint(out Vector3 worldPoint)
        {
            worldPoint = default;
            Camera cam = _camera != null ? _camera : Camera.main;
            if (cam == null)
            {
                return false;
            }

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(transform.forward, transform.position);
            if (!plane.Raycast(ray, out float distance))
            {
                return false;
            }

            worldPoint = ray.GetPoint(distance);
            return _collider.OverlapPoint(new Vector2(worldPoint.x, worldPoint.y));
        }

        #endregion

        #region WaterSurfaceView

        [SerializeField] private RippleView rippleViewPfb;
        [SerializeField] private Camera _camera;

        private Collider2D _collider;

        #endregion
    }
}
