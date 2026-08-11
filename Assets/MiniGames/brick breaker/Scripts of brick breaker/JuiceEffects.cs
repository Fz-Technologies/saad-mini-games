namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using System.Collections;

    public class JuiceEffects : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CameraShake cameraShake;
        
        [Header("Combo System")]
        private int comboCount = 0;
        private float comboTimer = 0f;
        private float comboResetTime = 2f;
        
        void Update()
        {
            // Reset combo if timer expires
            if (comboTimer > 0)
            {
                comboTimer -= Time.deltaTime;
                if (comboTimer <= 0)
                {
                    comboCount = 0;
                }
            }
        }
        
        public void OnBrickHit(Vector3 position, bool destroyed, BrickType brickType = BrickType.Normal)
        {
            if (destroyed)
            {
                // Play destroy sound with brick type
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayBrickDestroy(brickType);
                }
                
                // Increment combo
                comboCount++;
                comboTimer = comboResetTime;
                
                // Play combo sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCombo(comboCount);
                }
                
                // Shake based on combo
                float shakeMagnitude = 0.05f + (comboCount * 0.01f);
                shakeMagnitude = Mathf.Min(shakeMagnitude, 0.2f);
                
                if (cameraShake != null)
                {
                    cameraShake.Shake(0.1f, shakeMagnitude);
                }
                
                // MASSIVELY INCREASED combo effects!
                if (comboCount >= 5)
                {
                    // Insane combo - rainbow explosion!
                    Color gold = new Color(1f, 0.8f, 0f, 1f);
                    Color orange = new Color(1f, 0.5f, 0f, 1f);
                    Color pink = new Color(1f, 0.3f, 0.7f, 1f);
                    SimpleParticleSpawner.CreateSparkParticles(position, gold, 120, 0.08f);
                    SimpleParticleSpawner.CreateSparkParticles(position, orange, 100, 0.07f);
                    SimpleParticleSpawner.CreateDustParticles(position, pink, 90, 0.06f);
                    SimpleParticleSpawner.CreateTinyDustPuff(position, gold, 80);
                }
                else if (comboCount >= 3)
                {
                    // High combo - golden effect
                    Color comboColor = new Color(1f, 0.8f, 0f, 1f);
                    Color lightGold = new Color(1f, 0.95f, 0.6f, 1f);
                    SimpleParticleSpawner.CreateSparkParticles(position, comboColor, 100, 0.08f);
                    SimpleParticleSpawner.CreateDustParticles(position, lightGold, 80, 0.06f);
                    SimpleParticleSpawner.CreateTinyDustPuff(position, comboColor, 70);
                }
            }
            else
            {
                // Play hit sound with brick type
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayBrickHit(brickType);
                }
                
                // Small shake for hit but not destroyed
                if (cameraShake != null)
                {
                    cameraShake.Shake(0.05f, 0.02f);
                }
            }
        }
        
        public void OnExplosion(Vector3 position)
        {
            if (cameraShake != null)
            {
                cameraShake.Shake(0.3f, 0.3f);
            }
        }
        
        public void OnWallHit(Vector3 position)
        {
            // Play wall bounce sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWallBounce();
            }
            
            // INCREASED wall hit particles!
            Color wallDustColor = new Color(0.7f, 0.7f, 0.7f, 0.6f);
            Color lightGray = new Color(0.85f, 0.85f, 0.85f, 0.5f);
            SimpleParticleSpawner.CreateTinyDustPuff(position, wallDustColor, 40);
            SimpleParticleSpawner.CreateDustParticles(position, lightGray, 30, 0.04f);
            SimpleParticleSpawner.CreateSparkParticles(position, Color.white, 20, 0.02f);
        }
        
        public void OnPaddleHit(Vector3 position)
        {
            // Play paddle hit sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPaddleHit();
            }
            
            if (cameraShake != null)
            {
                cameraShake.Shake(0.08f, 0.03f);
            }
        }
        
        public void OnBallDuplicated()
        {
            if (cameraShake != null)
            {
                cameraShake.Shake(0.15f, 0.1f);
            }
        }
        
        public void OnWaveComplete()
        {
            comboCount = 0;
            comboTimer = 0f;
            
            // Play wave complete sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWaveComplete();
            }
            
            if (cameraShake != null)
            {
                cameraShake.Shake(0.5f, 0.15f);
            }
        }
        
        public int GetComboCount()
        {
            return comboCount;
        }
    }
}
