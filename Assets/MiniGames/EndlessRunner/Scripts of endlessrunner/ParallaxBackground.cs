namespace MiniGame_FlappyDragon
{
    using UnityEngine;

    /// <summary>
    /// Simple infinite scrolling background for Flappy Dragon mini-game
    /// </summary>
    public class ParallaxBackground : MonoBehaviour
    {
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;

        [Header("Scroll Settings")]
        [SerializeField] private float scrollSpeed = 2f;
        [SerializeField] private bool scrollOnlyWhenPlaying = true;

        private SpriteRenderer originalSprite;
        private GameObject[] backgroundCopies;
        private float spriteWidth;

        private void Start()
        {
            // Find references if not assigned
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();
            }

            SetupBackgrounds();
        }

    private void SetupBackgrounds()
    {
        // Get the original background sprite
        originalSprite = GetComponentInChildren<SpriteRenderer>();
        
        if (originalSprite == null || originalSprite.sprite == null) return;

        // Calculate sprite width
        spriteWidth = originalSprite.sprite.bounds.size.x * originalSprite.transform.localScale.x;

        // Create 2 additional copies (total 3 backgrounds)
        backgroundCopies = new GameObject[3];
        backgroundCopies[0] = originalSprite.gameObject;

        for (int i = 1; i < 3; i++)
        {
            GameObject copy = Instantiate(originalSprite.gameObject, transform);
            copy.name = "BackgroundCopy" + i;
            copy.transform.position = originalSprite.transform.position + new Vector3(spriteWidth * i, 0, 0);
            backgroundCopies[i] = copy;
        }

        Debug.Log($"Background setup complete. Width: {spriteWidth}, Copies: {backgroundCopies.Length}");
    }

    private void Update()
    {
        if (scrollOnlyWhenPlaying && (gameManager == null || gameManager.currentState != GameManager.GameState.Playing))
            return;

        ScrollBackgrounds();
    }

    private void ScrollBackgrounds()
    {
        if (backgroundCopies == null || backgroundCopies.Length == 0) return;

        // Move all backgrounds left
        foreach (GameObject bg in backgroundCopies)
        {
            if (bg == null) continue;
            
            bg.transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

            // If this background moved completely off screen to the left
            if (bg.transform.position.x < -spriteWidth)
            {
                // Find the rightmost background
                float rightmostX = -9999f;
                foreach (GameObject otherBg in backgroundCopies)
                {
                    if (otherBg != null && otherBg.transform.position.x > rightmostX)
                    {
                        rightmostX = otherBg.transform.position.x;
                    }
                }

                // Move this background to the right of the rightmost one
                Vector3 newPos = bg.transform.position;
                newPos.x = rightmostX + spriteWidth;
                bg.transform.position = newPos;
            }
        }
    }
    }
}
