namespace MiniGame_BallJumper
{
    using UnityEngine;

    /// <summary>
    /// Creates an infinite scrolling background that follows the camera
    /// Tiles the background in all 4 directions and flips vertically when looping upward
    /// </summary>
    public class ScrollingBackground : MonoBehaviour
    {
    [Header("Background Settings")]
    public Sprite backgroundSprite;
    public float backgroundWidth = 10f;
    public float backgroundHeight = 10f;
    
    [Header("Camera Reference")]
    public Camera mainCamera;
    
    [Header("Tile Settings")]
    public int tilesHorizontal = 5; // Number of tiles horizontally
    public int tilesVertical = 5; // Number of tiles vertically
    
    private GameObject[,] tiles;
    private Vector2 lastCameraPosition;

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        // Get background dimensions from sprite if available
        if (backgroundSprite != null)
        {
            backgroundWidth = backgroundSprite.bounds.size.x;
            backgroundHeight = backgroundSprite.bounds.size.y;
        }
        
        CreateTileGrid();
        lastCameraPosition = mainCamera.transform.position;
    }

    private void Update()
    {
        Vector2 cameraPosition = mainCamera.transform.position;
        
        // Check if camera moved significantly
        if (Vector2.Distance(cameraPosition, lastCameraPosition) > backgroundHeight * 0.5f ||
            Vector2.Distance(cameraPosition, lastCameraPosition) > backgroundWidth * 0.5f)
        {
            UpdateTilePositions();
            lastCameraPosition = cameraPosition;
        }
    }

    /// <summary>
    /// Creates the initial grid of background tiles
    /// </summary>
    private void CreateTileGrid()
    {
        tiles = new GameObject[tilesHorizontal, tilesVertical];
        
        for (int x = 0; x < tilesHorizontal; x++)
        {
            for (int y = 0; y < tilesVertical; y++)
            {
                GameObject tile = CreateTile(x, y);
                tiles[x, y] = tile;
            }
        }
    }

    /// <summary>
    /// Creates a single background tile
    /// </summary>
    private GameObject CreateTile(int gridX, int gridY)
    {
        GameObject tile = new GameObject($"BG_Tile_{gridX}_{gridY}");
        tile.transform.parent = transform;
        
        // Add sprite renderer
        SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
        sr.sprite = backgroundSprite;
        sr.sortingOrder = -100; // Behind everything
        
        // Calculate position relative to camera
        Vector2 cameraPos = mainCamera.transform.position;
        float offsetX = (gridX - tilesHorizontal / 2) * backgroundWidth;
        float offsetY = (gridY - tilesVertical / 2) * backgroundHeight;
        
        tile.transform.position = new Vector3(
            cameraPos.x + offsetX,
            cameraPos.y + offsetY,
            10f // Behind gameplay
        );
        
        // Rotate 180 degrees on Y-axis for alternating rows
        // Even rows (0, 2, 4...) are normal, odd rows (1, 3, 5...) are rotated
        if (gridY % 2 == 1)
        {
            tile.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        
        return tile;
    }

    /// <summary>
    /// Updates tile positions to follow camera and create infinite scrolling
    /// </summary>
    private void UpdateTilePositions()
    {
        Vector2 cameraPos = mainCamera.transform.position;
        
        for (int x = 0; x < tilesHorizontal; x++)
        {
            for (int y = 0; y < tilesVertical; y++)
            {
                GameObject tile = tiles[x, y];
                if (tile == null) continue;
                
                Vector3 tilePos = tile.transform.position;
                
                // Wrap horizontally
                if (tilePos.x < cameraPos.x - backgroundWidth * (tilesHorizontal / 2 + 1))
                {
                    tilePos.x += backgroundWidth * tilesHorizontal;
                }
                else if (tilePos.x > cameraPos.x + backgroundWidth * (tilesHorizontal / 2 + 1))
                {
                    tilePos.x -= backgroundWidth * tilesHorizontal;
                }
                
                // Wrap vertically
                if (tilePos.y < cameraPos.y - backgroundHeight * (tilesVertical / 2 + 1))
                {
                    tilePos.y += backgroundHeight * tilesVertical;
                    // Flip when wrapping from bottom to top
                    SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
                    if (sr != null) sr.flipY = true;
                }
                else if (tilePos.y > cameraPos.y + backgroundHeight * (tilesVertical / 2 + 1))
                {
                    tilePos.y -= backgroundHeight * tilesVertical;
                    // Flip when wrapping from top to bottom
                    SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
                    if (sr != null) sr.flipY = false;
                }
                
                tile.transform.position = tilePos;
            }
        }
    }
}

}