namespace MiniGame_WordConnect
{
    using UnityEngine;
    using System.Collections;

    public class ParticleManager : MonoBehaviour
    {
        [Header("Particle Settings")]
        [SerializeField] private GameObject particlePrefab;
        [SerializeField] private int particlePoolSize = 1000; // Massive pool for tons of confetti
        
        private GameObject[] particlePool;
        private int currentParticleIndex = 0;

        void Start()
        {
            InitializeParticlePool();
        }

        private void InitializeParticlePool()
        {
            particlePool = new GameObject[particlePoolSize];
            for (int i = 0; i < particlePoolSize; i++)
            {
                GameObject particle = new GameObject($"Particle_{i}");
                particle.transform.SetParent(transform);
                
                SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
                sr.sprite = CreateCircleSprite(16);
                sr.sortingOrder = 10;
                
                particle.SetActive(false);
                particlePool[i] = particle;
            }
        }

        public void SpawnWordFoundParticles(Vector3 position, Color color)
        {
            int particleCount = Random.Range(5, 10); // Reduced from 15-25
            for (int i = 0; i < particleCount; i++)
            {
                SpawnParticle(position, color, Random.Range(0.3f, 0.8f)); // Reduced lifetime
            }
        }

        public void SpawnTileSelectParticles(Vector3 position)
        {
            Color color = new Color(1f, 0.9f, 0.5f, 1f); // Bright yellow
            int particleCount = Random.Range(3, 6);
            for (int i = 0; i < particleCount; i++)
            {
                SpawnParticle(position, color, Random.Range(0.3f, 0.6f));
            }
        }

        public void SpawnLevelCompleteParticles()
        {
            // Play confetti burst sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayConfettiBurst();
            }
            
            // Spawn TONS of confetti particles across the entire screen
            for (int i = 0; i < 800; i++) // Massive amount of particles
            {
                Vector3 randomPos = new Vector3(
                    Random.Range(-10f, 10f),
                    Random.Range(6f, 10f),
                    0f
                );
                Color randomColor = Random.ColorHSV(0f, 1f, 0.9f, 1f, 0.9f, 1f);
                SpawnConfetti(randomPos, randomColor, Random.Range(4f, 7f)); // Longer lifetime
            }
        }

        private void SpawnConfetti(Vector3 position, Color color, float lifetime)
        {
            GameObject particle = GetPooledParticle();
            if (particle == null) return;

            particle.transform.position = position;
            particle.SetActive(true);

            SpriteRenderer sr = particle.GetComponent<SpriteRenderer>();
            sr.color = color;

            // Small confetti shapes
            float width = Random.Range(0.08f, 0.15f); // Small confetti
            float height = Random.Range(0.12f, 0.25f); // Small confetti
            particle.transform.localScale = new Vector3(width, height, 1f);

            // Much slower velocity
            Vector2 velocity = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-0.5f, 0.5f));
            float rotationSpeed = Random.Range(-360f, 360f); // Slower rotation
            
            StartCoroutine(AnimateConfetti(particle, velocity, lifetime, rotationSpeed));
        }

        private IEnumerator AnimateConfetti(GameObject particle, Vector2 velocity, float lifetime, float rotationSpeed)
        {
            float elapsed = 0f;
            Vector3 startPos = particle.transform.position;
            SpriteRenderer sr = particle.GetComponent<SpriteRenderer>();
            Color startColor = sr.color;
            float startRotation = Random.Range(0f, 360f); // Random starting rotation

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / lifetime;

                // Move particle with gentle gravity and wind - MUCH SLOWER
                float windEffect = Mathf.Sin(elapsed * 1.5f) * 0.3f; // Gentle wind sway
                particle.transform.position = startPos + new Vector3(
                    velocity.x * elapsed + windEffect,
                    velocity.y * elapsed - 2.5f * elapsed * elapsed, // Much gentler gravity
                    0f
                );

                // Rotate slowly
                particle.transform.rotation = Quaternion.Euler(0f, 0f, startRotation + rotationSpeed * elapsed);

                // Fade out near the end
                if (t > 0.8f)
                {
                    Color newColor = startColor;
                    newColor.a = Mathf.Lerp(1f, 0f, (t - 0.8f) / 0.2f);
                    sr.color = newColor;
                }

                yield return null;
            }

            particle.SetActive(false);
            particle.transform.rotation = Quaternion.identity;
        }

        private void SpawnParticle(Vector3 position, Color color, float lifetime)
        {
            GameObject particle = GetPooledParticle();
            if (particle == null) return;

            particle.transform.position = position;
            particle.SetActive(true);

            SpriteRenderer sr = particle.GetComponent<SpriteRenderer>();
            sr.color = color;

            Vector2 velocity = Random.insideUnitCircle * Random.Range(1.5f, 3f); // Reduced speed
            StartCoroutine(AnimateParticle(particle, velocity, lifetime));
        }

        private IEnumerator AnimateParticle(GameObject particle, Vector2 velocity, float lifetime)
        {
            float elapsed = 0f;
            Vector3 startPos = particle.transform.position;
            SpriteRenderer sr = particle.GetComponent<SpriteRenderer>();
            Color startColor = sr.color;
            float startScale = Random.Range(0.2f, 0.4f); // Smaller particles

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / lifetime;

                // Move particle
                particle.transform.position = startPos + new Vector3(
                    velocity.x * elapsed,
                    velocity.y * elapsed - 4.9f * elapsed * elapsed, // Gravity
                    0f
                );

                // Fade out
                Color newColor = startColor;
                newColor.a = Mathf.Lerp(1f, 0f, t);
                sr.color = newColor;

                // Scale down
                float scale = Mathf.Lerp(startScale, 0f, t);
                particle.transform.localScale = Vector3.one * scale;

                yield return null;
            }

            particle.SetActive(false);
            particle.transform.localScale = Vector3.one;
        }

        private GameObject GetPooledParticle()
        {
            for (int i = 0; i < particlePoolSize; i++)
            {
                currentParticleIndex = (currentParticleIndex + 1) % particlePoolSize;
                if (!particlePool[currentParticleIndex].activeInHierarchy)
                {
                    return particlePool[currentParticleIndex];
                }
            }
            return particlePool[currentParticleIndex]; // Reuse oldest if all active
        }

        private Sprite CreateCircleSprite(int size)
        {
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            float center = size / 2f;
            float radiusSquared = (size / 2f) * (size / 2f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distSquared = dx * dx + dy * dy;
                    
                    pixels[y * size + x] = distSquared <= radiusSquared ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
