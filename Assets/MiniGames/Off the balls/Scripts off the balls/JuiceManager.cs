namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Handles screen shake and other visual juice effects
    /// </summary>
    public class JuiceManager : MonoBehaviour
    {
        [Header("Screen Shake Settings")]
        public float shakeDuration = 0.2f;
        public float shakeMagnitude = 0.3f;
        
        private Camera mainCamera;
        private Vector3 originalCameraPosition;
        private float shakeTimer = 0f;

        private void Start()
        {
            mainCamera = Camera.main;
            if (mainCamera != null)
            {
                originalCameraPosition = mainCamera.transform.localPosition;
            }
        }

        private void Update()
        {
            if (shakeTimer > 0)
            {
                shakeTimer -= Time.deltaTime;
                
                if (mainCamera != null)
                {
                    // Apply random shake offset
                    Vector3 shakeOffset = Random.insideUnitCircle * shakeMagnitude;
                    mainCamera.transform.localPosition = originalCameraPosition + shakeOffset;
                }
            }
            else if (mainCamera != null)
            {
                // Reset to original position
                mainCamera.transform.localPosition = originalCameraPosition;
            }
        }

        /// <summary>
        /// Triggers a screen shake effect
        /// </summary>
        public void TriggerScreenShake(float duration = -1f, float magnitude = -1f)
        {
            shakeTimer = duration > 0 ? duration : shakeDuration;
            
            if (magnitude > 0)
            {
                shakeMagnitude = magnitude;
            }
        }

        /// <summary>
        /// Updates the original camera position (called by CameraController)
        /// </summary>
        public void UpdateCameraPosition(Vector3 newPosition)
        {
            originalCameraPosition = newPosition;
        }
    }
}
