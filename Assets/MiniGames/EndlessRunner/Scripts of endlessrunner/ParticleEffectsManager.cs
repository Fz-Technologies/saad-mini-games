namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Manages all particle effects and game juice for Flappy Dragon mini-game
    /// </summary>
    public class ParticleEffectsManager : MonoBehaviour
    {

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem flapParticles;
    [SerializeField] private ParticleSystem coinCollectParticles;
    [SerializeField] private ParticleSystem deathExplosionParticles;
    [SerializeField] private ParticleSystem trailParticles;
    [SerializeField] private ParticleSystem scoreParticles;

    private void Awake()
    {
        // No singleton pattern
    }

    public void PlayFlapEffect(Vector3 position)
    {
        if (flapParticles != null)
        {
            flapParticles.transform.position = position;
            flapParticles.Play();
        }
    }

    public void PlayCoinCollectEffect(Vector3 position)
    {
        if (coinCollectParticles != null)
        {
            coinCollectParticles.transform.position = position;
            coinCollectParticles.Play();
        }
    }

    public void PlayDeathExplosion(Vector3 position)
    {
        if (deathExplosionParticles != null)
        {
            deathExplosionParticles.transform.position = position;
            deathExplosionParticles.Play();
        }
    }

    public void PlayScoreEffect(Vector3 position)
    {
        if (scoreParticles != null)
        {
            scoreParticles.transform.position = position;
            scoreParticles.Play();
        }
    }

    public void EnableTrail(bool enable)
    {
        if (trailParticles != null)
        {
            if (enable)
                trailParticles.Play();
            else
                trailParticles.Stop();
        }
    }
    }
}
