using UnityEngine;

namespace BasketBallFlap
{
    public class BallJuice : MonoBehaviour
{
    [Header("Squash and Stretch")]
    [SerializeField] private float squashAmount = 0.8f;
    [SerializeField] private float stretchAmount = 1.3f;
    [SerializeField] private float squashDuration = 0.1f;
    
    [Header("References")]
    [SerializeField] private TrailRenderer trailRenderer;
    
    [Header("Dust Particles")]
    [SerializeField] private GameObject dustParticlePrefab;
    [SerializeField] private float dustSpawnRate = 0.05f;
    
    private Vector3 originalScale;
    private float squashTimer = 0f;
    private bool isSquashing = false;
    private float dustTimer = 0f;
    
    private void Start()
    {
        originalScale = transform.localScale;
        SetupTrail();
    }
    
    private void Update()
    {
        if (isSquashing)
        {
            squashTimer += Time.deltaTime;
            float progress = squashTimer / squashDuration;
            
            if (progress < 0.5f)
            {
                // Squash phase
                float t = progress * 2f;
                float scaleY = Mathf.Lerp(1f, squashAmount, t);
                float scaleX = Mathf.Lerp(1f, stretchAmount, t);
                transform.localScale = new Vector3(originalScale.x * scaleX, originalScale.y * scaleY, originalScale.z);
            }
            else
            {
                // Stretch back phase
                float t = (progress - 0.5f) * 2f;
                float scaleY = Mathf.Lerp(squashAmount, 1f, t);
                float scaleX = Mathf.Lerp(stretchAmount, 1f, t);
                transform.localScale = new Vector3(originalScale.x * scaleX, originalScale.y * scaleY, originalScale.z);
            }
            
            if (progress >= 1f)
            {
                isSquashing = false;
                transform.localScale = originalScale;
            }
        }
        
        // Spawn trail dust particles
        dustTimer += Time.deltaTime;
        if (dustTimer >= dustSpawnRate)
        {
            dustTimer = 0f;
            SpawnDustParticle(false);
        }
    }
    
    public void TriggerSquash()
    {
        squashTimer = 0f;
        isSquashing = true;
        
        // Spawn jump dust burst
        for (int i = 0; i < 8; i++)
        {
            SpawnDustParticle(true);
        }
    }
    
    public void TriggerScoreEffect()
    {
        // Spawn score dust burst
        for (int i = 0; i < 15; i++)
        {
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0f
            ).normalized;
            SpawnDustParticleWithDirection(randomDir * Random.Range(2f, 4f), 0.8f, Random.Range(0.1f, 0.15f));
        }
    }
    
    private void SpawnDustParticle(bool isBurst)
    {
        GameObject dust = new GameObject("Dust");
        dust.transform.position = transform.position;
        
        DustParticle particle = dust.AddComponent<DustParticle>();
        
        if (isBurst)
        {
            Vector3 randomDir = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0f
            ).normalized;
            particle.Initialize(randomDir * Random.Range(1f, 2f), Random.Range(0.3f, 0.6f), Random.Range(0.08f, 0.12f));
        }
        else
        {
            // Trail particles - small and slow
            Vector3 vel = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), 0f);
            particle.Initialize(vel, Random.Range(0.4f, 0.7f), Random.Range(0.05f, 0.08f));
        }
    }
    
    private void SpawnDustParticleWithDirection(Vector3 vel, float lifetime, float size)
    {
        GameObject dust = new GameObject("Dust");
        dust.transform.position = transform.position;
        
        DustParticle particle = dust.AddComponent<DustParticle>();
        particle.Initialize(vel, lifetime, size);
    }
    
    private void SetupTrail()
    {
        if (trailRenderer == null) return;
        
        trailRenderer.time = 0.3f;
        trailRenderer.startWidth = 0.15f;
        trailRenderer.endWidth = 0f;
        trailRenderer.minVertexDistance = 0.05f;
        
        // Create gradient - pure white
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { 
                new GradientColorKey(Color.white, 0.0f), 
                new GradientColorKey(Color.white, 1.0f) 
            },
            new GradientAlphaKey[] { 
                new GradientAlphaKey(1f, 0.0f), 
                new GradientAlphaKey(0f, 1.0f) 
            }
        );
        trailRenderer.colorGradient = gradient;
        
        // Smooth corners
        trailRenderer.numCornerVertices = 8;
        trailRenderer.numCapVertices = 8;
        
        // Set material to default white
        trailRenderer.material = new Material(Shader.Find("Sprites/Default"));
        trailRenderer.material.color = Color.white;
    }
    }
}
