using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace TapMatch
{
    public class TapMatchUIParticles : MonoBehaviour
    {
        public static TapMatchUIParticles Instance;
        
        [Header("Particle Settings")]
        public Sprite particleSprite;
        public int ambientParticleCount = 15;
        public float particleSize = 20f;
        public Color particleColor = new Color(1f, 1f, 1f, 0.5f);
        
        private List<UIParticle> particles = new List<UIParticle>();
        private RectTransform canvasRect;
        
        private class UIParticle
        {
            public GameObject gameObject;
            public RectTransform rectTransform;
            public Image image;
            public Vector2 velocity;
            public float lifetime;
            public float maxLifetime;
        }
        
        private void Awake()
        {
            Instance = this;
            canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
        }
        
        private void Start()
        {
            SpawnAmbientParticles();
        }
        
        private void Update()
        {
            UpdateParticles();
        }
        
        void SpawnAmbientParticles()
        {
            for (int i = 0; i < ambientParticleCount; i++)
            {
                float x = Random.Range(-400f, 400f);
                float y = Random.Range(-600f, 600f);
                CreateParticle(new Vector2(x, y), Random.Range(3f, 6f));
            }
        }
        
        void CreateParticle(Vector2 position, float lifetime)
        {
            GameObject particleObj = new GameObject("UIParticle");
            particleObj.transform.SetParent(transform, false);
            
            RectTransform rect = particleObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(particleSize, particleSize);
            rect.localScale = Vector3.one;
            
            Image img = particleObj.AddComponent<Image>();
            img.sprite = particleSprite;
            img.color = particleColor;
            img.raycastTarget = false;
            
            UIParticle particle = new UIParticle
            {
                gameObject = particleObj,
                rectTransform = rect,
                image = img,
                velocity = new Vector2(Random.Range(-30f, 30f), Random.Range(50f, 100f)),
                lifetime = 0f,
                maxLifetime = lifetime
            };
            
            particles.Add(particle);
        }
        
        void UpdateParticles()
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                UIParticle p = particles[i];
                
                p.rectTransform.anchoredPosition += p.velocity * Time.deltaTime;
                
                p.lifetime += Time.deltaTime;
                float alpha = Mathf.Lerp(particleColor.a, 0f, p.lifetime / p.maxLifetime);
                Color color = p.image.color;
                color.a = alpha;
                p.image.color = color;
                
                if (p.lifetime >= p.maxLifetime)
                {
                    p.rectTransform.anchoredPosition = new Vector2(
                        Random.Range(-400f, 400f),
                        Random.Range(-600f, 600f)
                    );
                    p.velocity = new Vector2(Random.Range(-30f, 30f), Random.Range(50f, 100f));
                    p.lifetime = 0f;
                    p.maxLifetime = Random.Range(3f, 6f);
                }
            }
        }
        
        public void SpawnBurst(Vector2 position, int count = 8)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = (360f / count) * i;
                Vector2 direction = new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );
                
                GameObject particleObj = new GameObject("BurstParticle");
                particleObj.transform.SetParent(transform, false);
                
                RectTransform rect = particleObj.AddComponent<RectTransform>();
                rect.anchoredPosition = position;
                rect.sizeDelta = new Vector2(15f, 15f);
                
                Image img = particleObj.AddComponent<Image>();
                img.sprite = particleSprite;
                img.color = new Color(1f, 0.8f, 0.3f, 0.8f);
                img.raycastTarget = false;
                
                StartCoroutine(AnimateBurstParticle(rect, img, direction));
            }
        }
        
        private System.Collections.IEnumerator AnimateBurstParticle(RectTransform rect, Image img, Vector2 direction)
        {
            float duration = 0.5f;
            float elapsed = 0f;
            Vector2 startPos = rect.anchoredPosition;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                rect.anchoredPosition = startPos + direction * 100f * t;
                
                Color color = img.color;
                color.a = Mathf.Lerp(0.8f, 0f, t);
                img.color = color;
                
                yield return null;
            }
            
            Destroy(rect.gameObject);
        }
    }
}
