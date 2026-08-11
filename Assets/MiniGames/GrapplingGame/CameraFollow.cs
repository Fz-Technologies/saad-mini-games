namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private CameraShake cameraShake;
        
        public float smoothSpeed = 0.125f;
        public Vector3 offset = new Vector3(0, 0, -10);
        
        public float minZoom = 5f;
        public float maxZoom = 12f;
        public float zoomSpeed = 2f;
        public float speedThreshold = 15f;
        
        private Camera cam;
        private Rigidbody2D targetRb;
        
        void Start()
        {
            cam = GetComponent<Camera>();
            
            if (target == null)
            {
                // Find player by component instead of name
                GrapplingHook player = FindFirstObjectByType<GrapplingHook>();
                if (player != null)
                {
                    target = player.transform;
                    targetRb = player.GetComponent<Rigidbody2D>();
                }
            }
            else
            {
                targetRb = target.GetComponent<Rigidbody2D>();
            }
        }
        
        void LateUpdate()
        {
            if (target == null) return;
            
            // Follow player
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            
            // Apply camera shake offset
            if (cameraShake != null)
            {
                smoothedPosition += cameraShake.shakeOffset;
            }
            
            transform.position = smoothedPosition;
            
            // Dynamic zoom based on speed
            if (targetRb != null)
            {
                float speed = targetRb.linearVelocity.magnitude;
                float targetZoom = Mathf.Lerp(minZoom, maxZoom, speed / speedThreshold);
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSpeed);
            }
        }
    }
}
