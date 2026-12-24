using UnityEngine;

namespace Scenes.Games.Components
{
    public class LiveMesh : MonoBehaviour
    {
        [SerializeField] private MeshRenderer meshRenderer;

        public void SetTexture(Texture texture)
        {
            meshRenderer.material.mainTexture = texture;
        }
    }
}