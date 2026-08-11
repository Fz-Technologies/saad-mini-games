namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Obstacle identifier component for Flappy Dragon mini-game
    /// </summary>
    public class ObstacleIdentifier : MonoBehaviour { }

    /// <summary>
    /// Individual obstacle behavior - movement and cleanup
    /// </summary>
    [RequireComponent(typeof(ObstacleIdentifier))]
    public class Obstacle : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;

        [Header("Settings")]
        [SerializeField] private float despawnX = -15f;

        public void SetReferences(GameManager gm)
        {
            gameManager = gm;
        }

        private void Start()
        {
            // Find references if not assigned
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();
            }
        }

        private void Update()
        {
            if (gameManager == null || gameManager.currentState != GameManager.GameState.Playing)
                return;

            // Move obstacle left
            transform.Translate(Vector3.left * gameManager.CurrentGameSpeed * Time.deltaTime);

            // Destroy when off screen
            if (transform.position.x < despawnX)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Component-based detection instead of tags
            if (collision.GetComponent<Player>() != null)
            {
                Debug.Log("Player hit obstacle - GAME OVER!");
                if (gameManager != null)
                {
                    gameManager.GameOver();
                }
            }
        }
    }
}
