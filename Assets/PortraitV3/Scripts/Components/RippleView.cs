using System.Collections;
using UnityEngine;

namespace PortraitV3.Scripts.Components
{
    public class RippleView : MonoBehaviour
    {
        #region MonoBehaviour

        private void Start()
        {
            var meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                Destroy(gameObject, LifetimeSeconds);
                return;
            }

            _fadeMaterial = meshRenderer.material;
            _initialDistortionStrength = _fadeMaterial.GetFloat(DistortionStrengthPropertyId);
            StartCoroutine(FadeOutDistortionAndDestroyCoroutine());
        }

        #endregion

        #region Fade

        private IEnumerator FadeOutDistortionAndDestroyCoroutine()
        {
            float elapsed = 0f;
            while (elapsed < LifetimeSeconds)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / LifetimeSeconds);
                float strength = Mathf.Lerp(_initialDistortionStrength, 0f, t);
                _fadeMaterial.SetFloat(DistortionStrengthPropertyId, strength);
                yield return null;
            }

            _fadeMaterial.SetFloat(DistortionStrengthPropertyId, 0f);
            Destroy(gameObject);
        }

        #endregion

        #region RippleView

        private const float LifetimeSeconds = 5f;
        private static readonly int DistortionStrengthPropertyId = Shader.PropertyToID("_DistortionStrength");

        private Material _fadeMaterial;
        private float _initialDistortionStrength;

        #endregion
    }
}
