using UnityEngine;

namespace MiniGame_BallJumper
{
    public class FixRendererCulling : MonoBehaviour
    {
        private void Start()
        {
            // Disable frustum culling for this object
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.allowOcclusionWhenDynamic = false;
            }
        }
    }
}
