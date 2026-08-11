using UnityEngine;

namespace NumberConnectGame
{
    public class TilePulse : MonoBehaviour
    {
        private Vector3 originalScale;
        private bool isPulsing = false;
        private float pulseSpeed = 8f;
        private float pulseAmount = 0.1f;
        
        private void Start()
        {
            originalScale = transform.localScale;
        }
        
        private void Update()
        {
            if (isPulsing)
            {
                float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
                transform.localScale = originalScale * scale;
            }
        }
        
        public void StartPulse()
        {
            isPulsing = true;
            originalScale = Vector3.one; // Reset to base scale
        }
        
        public void StopPulse()
        {
            isPulsing = false;
            transform.localScale = originalScale;
        }
    }
}
