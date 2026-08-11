using UnityEngine;

namespace AnimalStack
{
    /// <summary>
    /// Makes the platform follow the camera upward to stay below the stack
    /// </summary>
    public class PlatformFollowCamera : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Distance below camera that platform should maintain")]
        public float distanceBelowCamera = 8f;
        
        [Header("References")]
        public Camera mainCamera;
        
        private float initialOffsetFromCamera;
        
        void Start()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            
            if (mainCamera != null)
            {
                // Calculate initial offset
                initialOffsetFromCamera = mainCamera.transform.position.y - transform.position.y;
            }
        }
        
        void LateUpdate()
        {
            if (mainCamera != null)
            {
                // Keep platform at a fixed distance below camera
                Vector3 newPos = transform.position;
                newPos.y = mainCamera.transform.position.y - distanceBelowCamera;
                transform.position = newPos;
            }
        }
    }
}
