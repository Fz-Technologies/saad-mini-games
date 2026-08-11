using UnityEngine;
using System.Collections;

/// <summary>
/// Manages visual effects and game juice for Ludo
/// Handles particle effects, screen shake, and visual feedback
/// </summary>
public class LudoVFXManager : MonoBehaviour
{
    public static LudoVFXManager Instance { get; private set; }

    [Header("Particle Prefabs")]
    [SerializeField] private ParticleSystem dustParticlePrefab;
    [SerializeField] private ParticleSystem sparkleParticlePrefab;
    [SerializeField] private ParticleSystem captureExplosionPrefab;
    [SerializeField] private ParticleSystem finishConfettiPrefab;
    [SerializeField] private ParticleSystem diceRollPuffPrefab;

    [Header("Parent for Particles")]
    [SerializeField] private Transform particleContainer;

    [Header("Camera Shake Settings")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeIntensity = 0.3f;

    private Camera mainCamera;
    private Vector3 originalCameraPosition;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.localPosition;
        }

        // Create particle container if not assigned
        if (particleContainer == null)
        {
            GameObject container = new GameObject("ParticleContainer");
            container.transform.SetParent(transform);
            particleContainer = container.transform;
        }
    }

    #region Piece Effects

    /// <summary>
    /// Play dust effect when piece lands
    /// </summary>
    public void PlayPieceLandDust(Vector3 worldPosition)
    {
        if (dustParticlePrefab != null)
        {
            SpawnParticle(dustParticlePrefab, worldPosition);
        }
    }

    /// <summary>
    /// Play sparkle trail during piece movement
    /// </summary>
    public void PlayPieceMoveTrail(Vector3 worldPosition)
    {
        if (sparkleParticlePrefab != null)
        {
            SpawnParticle(sparkleParticlePrefab, worldPosition);
        }
    }

    /// <summary>
    /// Play explosion when piece captures another
    /// </summary>
    public void PlayCaptureExplosion(Vector3 worldPosition)
    {
        if (captureExplosionPrefab != null)
        {
            SpawnParticle(captureExplosionPrefab, worldPosition);
            StartCoroutine(ShakeCamera(0.15f, 0.5f));
        }
    }

    /// <summary>
    /// Play confetti when piece reaches finish
    /// </summary>
    public void PlayFinishConfetti(Vector3 worldPosition)
    {
        if (finishConfettiPrefab != null)
        {
            SpawnParticle(finishConfettiPrefab, worldPosition);
        }
    }

    #endregion

    #region Dice Effects

    /// <summary>
    /// Play puff effect when dice is rolled
    /// </summary>
    public void PlayDiceRollPuff(Vector3 worldPosition)
    {
        if (diceRollPuffPrefab != null)
        {
            SpawnParticle(diceRollPuffPrefab, worldPosition);
        }
    }

    /// <summary>
    /// Play special effect for rolling a six
    /// </summary>
    public void PlayDiceSixEffect(Vector3 worldPosition)
    {
        if (sparkleParticlePrefab != null)
        {
            SpawnParticle(sparkleParticlePrefab, worldPosition);
        }
    }

    #endregion

    #region Screen Shake

    /// <summary>
    /// Shake the camera for impact
    /// </summary>
    public void ShakeScreen(float intensity = 1f)
    {
        StartCoroutine(ShakeCamera(shakeDuration, shakeIntensity * intensity));
    }

    private IEnumerator ShakeCamera(float duration, float magnitude)
    {
        if (mainCamera == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCamera.transform.localPosition = originalCameraPosition + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalCameraPosition;
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Spawn a particle effect at position
    /// </summary>
    private void SpawnParticle(ParticleSystem prefab, Vector3 worldPosition)
    {
        if (prefab == null) return;

        ParticleSystem particle = Instantiate(prefab, worldPosition, Quaternion.identity, particleContainer);
        particle.Play();

        // Auto-destroy after particle finishes
        Destroy(particle.gameObject, particle.main.duration + particle.main.startLifetime.constantMax);
    }

    #endregion
}
