namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Infinite scrolling ground system for Flappy Dragon mini-game
    /// </summary>
    public class GroundScroller : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;

        [Header("Ground Settings")]
        [SerializeField] private float groundWidth = 10f;
        [SerializeField] private Transform[] groundTiles;

        [Header("Auto Setup")]
        [SerializeField] private bool autoFindTiles = true;

        private void Start()
        {
            // Find references if not assigned
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();
            }

            if (autoFindTiles)
            {
                groundTiles = new Transform[transform.childCount];
                for (int i = 0; i < transform.childCount; i++)
                {
                    groundTiles[i] = transform.GetChild(i);
                }
            }
        }

        private void Update()
        {
            if (gameManager == null || gameManager.currentState != GameManager.GameState.Playing)
                return;

            // Move all ground tiles
            foreach (Transform tile in groundTiles)
            {
                tile.Translate(Vector3.left * gameManager.CurrentGameSpeed * Time.deltaTime);

                // Reposition tile when it goes off screen
                if (tile.position.x < -groundWidth)
                {
                    RepositionTile(tile);
                }
            }
        }

        private void RepositionTile(Transform tile)
        {
            // Find the rightmost tile
            float maxX = float.MinValue;
            foreach (Transform t in groundTiles)
            {
                if (t.position.x > maxX)
                {
                    maxX = t.position.x;
                }
            }

            // Position this tile to the right of the rightmost tile
            Vector3 newPos = tile.position;
            newPos.x = maxX + groundWidth;
            tile.position = newPos;
        }
    }
}
