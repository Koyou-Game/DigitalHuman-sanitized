using UnityEngine;
using UnityEngine.Events;

namespace Scenes.Chattings.Components
{
    /// <summary>
    /// 放松表情驱动器
    ///
    /// 类似像真人一样轻轻摇摆，头部在初始姿态附近做小幅随机晃动。
    /// </summary>
    public class RelaxFaceDriver : MonoBehaviour
    {
        #region MonoBehaviour

        private void OnEnable()
        {
            if (drivingFaceControls == null) return;
            // 记录并应用初始姿态（0.5 = 正前方/中立）
            _currentYaw = _restYaw;
            _currentPitch = _restPitch;
            _currentRoll = _restRoll;
            ApplyHeadRotation();
        }

        private void Update()
        {
            if (drivingFaceControls == null) return;
            _time += Time.deltaTime;
            if (_time < initialDelaySeconds) return;

            // 有慢有快：速度随慢节奏变化
            float speedMod = Mathf.Lerp(speedVariationMin, speedVariationMax,
                Mathf.PerlinNoise(_time * rhythmSpeed, 300f));
            float effectiveSpeed = swaySpeed * speedMod;

            // 有停有摇：幅度随慢节奏变化，有时几乎不动，有时正常摇
            float ampMod = Mathf.Lerp(amplitudeVariationMin, 1f,
                Mathf.PerlinNoise(_time * rhythmSpeed, 400f));
            float effectiveAmplitude = swayAmplitude * ampMod;

            // 用 Perlin 噪声生成平滑的小幅随机偏移
            float offsetYaw = (Mathf.PerlinNoise(_time * effectiveSpeed, 0f) - 0.5f) * 2f * effectiveAmplitude;
            float offsetPitch = (Mathf.PerlinNoise(_time * effectiveSpeed, 100f) - 0.5f) * 2f * effectiveAmplitude;
            float offsetRoll = (Mathf.PerlinNoise(_time * effectiveSpeed, 200f) - 0.5f) * 2f * effectiveAmplitude;
            _currentYaw = Mathf.Clamp01(_restYaw + offsetYaw);
            _currentPitch = Mathf.Clamp01(_restPitch + offsetPitch);
            _currentRoll = Mathf.Clamp01(_restRoll + offsetRoll);
            ApplyHeadRotation();
            onRelaxUpdate?.Invoke();
        }

        #endregion

        #region Private Methods

        private void ApplyHeadRotation()
        {
            drivingFaceControls.SetHeadYaw(_currentYaw);
            drivingFaceControls.SetHeadPitch(_currentPitch);
            drivingFaceControls.SetHeadRoll(_currentRoll);
        }

        #endregion

        #region RelaxFaceDriver

        [Tooltip("放松姿态变化时触发（可绑定 LivePortraitManagerV3.OnDrivingImageChanged 以推送驱动图）")] public UnityEvent onRelaxUpdate;

        [SerializeField] private DrivingFaceControlsV2 drivingFaceControls;

        [Header("Head Rest Pose (0~1, 0.5 = center)")] [SerializeField, Range(0f, 1f)] private float _restYaw = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _restPitch = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _restRoll = 0.5f;

        [Header("Relax Sway")] [Tooltip("开始放松摇摆前的初始延迟（秒）")] [SerializeField, Min(0f)] private float initialDelaySeconds = 1f;
        [SerializeField, Range(0.01f, 0.2f)] private float swayAmplitude = 0.04f;
        [SerializeField, Range(0.1f, 2f)] private float swaySpeed = 0.5f;

        [Header("有停有摇 / 有慢有快")] [Tooltip("节奏周期：多少秒内从「停↔摇」「慢↔快」变化一轮")] [SerializeField, Range(0.05f, 0.5f)] private float rhythmSpeed = 0.12f;
        [Tooltip("幅度变化：最小比例，0=有时几乎不动")] [SerializeField, Range(0f, 0.9f)] private float amplitudeVariationMin = 0.15f;
        [Tooltip("速度变化：最小倍数（慢）")] [SerializeField, Range(0.1f, 1f)] private float speedVariationMin = 0.4f;
        [Tooltip("速度变化：最大倍数（快）")] [SerializeField, Range(0.1f, 1f)] private float speedVariationMax = 0.6f;

        private float _currentYaw;
        private float _currentPitch;
        private float _currentRoll;
        private float _time;

        #endregion
    }
}