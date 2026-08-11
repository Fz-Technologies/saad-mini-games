namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Coin identifier component for Flappy Dragon mini-game
    /// </summary>
    public class CoinIdentifier : MonoBehaviour { }

    /// <summary>
    /// Individual coin behavior - movement, collection, and cleanup
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(CoinIdentifier))]
    public class Coin : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ParticleEffectsManager particleManager;
        [SerializeField] private GameJuice gameJuice;

        [Header("Settings")]
        [SerializeField] private float moveSpeed = 4f; // Match pipe speed
        [SerializeField] private float rotationSpeed = 180f;

        private bool collected = false;

        public void SetReferences(GameManager gm, ParticleEffectsManager pm, GameJuice gj)
        {
            gameManager = gm;
            particleManager = pm;
            gameJuice = gj;
        }

    private void Start()
    {
        // Find references if not assigned
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        if (particleManager == null)
        {
            particleManager = FindFirstObjectByType<ParticleEffectsManager>();
        }
        if (gameJuice == null)
        {
            gameJuice = FindFirstObjectByType<GameJuice>();
        }

        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Update()
    {
        if (gameManager == null || gameManager.currentState != GameManager.GameState.Playing)
            return;

        // Move left at same speed as pipes (4 units/sec)
        transform.position += Vector3.left * 4f * Time.deltaTime;

        // Rotate for visual effect
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        
        // Pulse scale for extra juice
        float pulse = 1f + Mathf.Sin(Time.time * 5f) * 0.1f;
        transform.localScale = Vector3.one * 1.0f * pulse;

        // Destroy when off screen (left side)
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }

    public void Collect()
    {
        if (collected) return;

        collected = true;
        
        // Scale pop effect
        if (gameJuice != null)
        {
            gameJuice.ScalePop(transform, 1.5f, 0.15f);
        }
        
        // Trigger coin collect particles
        if (particleManager != null)
        {
            particleManager.PlayCoinCollectEffect(transform.position);
        }
        
        if (gameManager != null)
        {
            gameManager.AddCoin();
        }
        
        // Delay destruction to show scale pop
        Destroy(gameObject, 0.2f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Component-based detection instead of tags
        if (collision.GetComponent<Player>() != null)
        {
            Collect();
        }
    }
    }
}
