namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Magnet ball that pulls the player towards it and kills on contact
    /// </summary>
    public class MagnetBall : MonoBehaviour
    {
        [Header("Magnet Settings")]
        public float pullForce = 150f; // Extremely strong pull force!
        public float pullRadius = 25f; // Large pull radius - pulls from very far away!
        public float killRadius = 2f; // Kill radius matching the bigger size
        
        [Header("Visual")]
        public float rotationSpeed = 50f;
        
        private Transform player;
        private PlayerController playerController;

        private void Start()
        {
            // Find the player by component instead of tag
            playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
            {
                player = playerController.transform;
            }
        }

    private void Update()
    {
        if (player == null) return;
        
        // Rotate the magnet ball for visual effect
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        
        // Calculate distance to player
        float distance = Vector2.Distance(transform.position, player.position);
        
        // Check if player reached the center (death)
        if (distance < killRadius)
        {
            KillPlayer();
            return;
        }
        
        // Pull player if within range
        if (distance < pullRadius)
        {
            PullPlayer(distance);
        }
    }

    /// <summary>
    /// Trigger detection for when player enters the kill zone
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Component-based detection instead of tags
        PlayerController pc = collision.GetComponent<PlayerController>();
        if (pc != null)
        {
            KillPlayer();
        }
    }

    /// <summary>
    /// Pulls the player towards the magnet
    /// </summary>
    private void PullPlayer(float distance)
    {
        if (player == null) return;
        
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;
        
        // Calculate pull direction
        Vector2 pullDirection = (transform.position - player.position).normalized;
        
        // Pull force increases dramatically as player gets closer
        float distanceFactor = 1f - (distance / pullRadius);
        distanceFactor = Mathf.Pow(distanceFactor, 1.2f); // Power of 1.2 for strong exponential pull
        float actualPullForce = pullForce * Mathf.Max(distanceFactor, 0.5f); // Minimum 50% force even at edge
        
        // When very close, apply massive force to overcome any resistance
        if (distance < 5f)
        {
            actualPullForce *= 3f; // Triple force when close!
        }
        
        // Apply very strong pull force!
        playerRb.AddForce(pullDirection * actualPullForce * Time.deltaTime * 300f);
    }

    /// <summary>
    /// Kills the player with disappear effect
    /// </summary>
    private void KillPlayer()
    {
        if (playerController != null)
        {
            playerController.DisappearAndDie();
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw pull radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
        
        // Draw kill radius
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, killRadius);
    }
}

}