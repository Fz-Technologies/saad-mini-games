namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Makes entities pulse and glow for extra juice
    /// </summary>
    public class EntityPulse : MonoBehaviour
    {
        [Header("Pulse Settings")]
        public float pulseSpeed = 2f;
        public float pulseAmount = 0.1f;
        public bool enablePulse = true;
        
        [Header("Rotation")]
        public bool enableRotation = false;
        public float rotationSpeed = 30f;
        
        private Vector3 originalScale;
        private float pulseTimer = 0f;

        private void Start()
        {
            originalScale = transform.localScale;
            pulseTimer = Random.Range(0f, Mathf.PI * 2f); // Random start phase
        }

        private void Update()
        {
            if (enablePulse)
            {
                pulseTimer += Time.deltaTime * pulseSpeed;
                float pulse = 1f + Mathf.Sin(pulseTimer) * pulseAmount;
                transform.localScale = originalScale * pulse;
            }
            
            if (enableRotation)
            {
                transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
            }
        }
    }
}
