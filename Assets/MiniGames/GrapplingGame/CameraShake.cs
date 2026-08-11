namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class CameraShake : MonoBehaviour
    {
        // Removed singleton to avoid conflicts with other mini-games
        
        private float shakeIntensity = 0f;
        private float shakeDuration = 0f;
        private float shakeTimer = 0f;
        public Vector3 shakeOffset = Vector3.zero;
        
        void Update()
        {
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
                
                // Calculate shake intensity with decay
                float intensity = shakeIntensity * (shakeTimer / shakeDuration);
                
                // Generate smooth random shake using Perlin noise
                float x = (Mathf.PerlinNoise(Time.time * 20f, 0f) - 0.5f) * 2f * intensity;
                float y = (Mathf.PerlinNoise(0f, Time.time * 20f) - 0.5f) * 2f * intensity;
                
                shakeOffset = new Vector3(x, y, 0f);
            }
            else
            {
                // Smoothly return to zero
                shakeOffset = Vector3.Lerp(shakeOffset, Vector3.zero, Time.deltaTime * 10f);
            }
        }
        
        public void Shake(float intensity, float duration)
        {
            if (float.IsNaN(intensity) || float.IsNaN(duration)) return;
            
            shakeIntensity = Mathf.Max(shakeIntensity, intensity);
            shakeDuration = duration;
            shakeTimer = Mathf.Max(shakeTimer, duration);
        }
    }
}
