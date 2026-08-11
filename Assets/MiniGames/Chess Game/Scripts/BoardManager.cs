namespace MiniGame_Chess
{
    using UnityEngine;

    /// <summary>
    /// Manages the chess board visual representation
    /// </summary>
    public class BoardManager : MonoBehaviour
    {
        private GameManager gameManager;

    private GameObject[,] squares = new GameObject[8, 8];
    private Color[,] originalColors = new Color[8, 8];
    private SpriteRenderer[,] squareRenderers = new SpriteRenderer[8, 8];
    private GameObject moveIndicatorsParent;
    private System.Collections.Generic.List<GameObject> activeIndicators = new System.Collections.Generic.List<GameObject>();

    private Color lightSquareColor = new Color(240f / 255f, 217f / 255f, 181f / 255f);
    private Color darkSquareColor = new Color(181f / 255f, 136f / 255f, 99f / 255f);

    // Square size and spacing - adjusted for perfect fit
    private const float SQUARE_SIZE = 2.4f; // Spacing between squares
    private const float BOARD_OFFSET_X = -8.4f; // Adjusted for 2.4 spacing (7 * 2.4 / 2)
    private const float BOARD_OFFSET_Y = -8.4f; // Adjusted for 2.4 spacing
    
    // Board transform values - adjusted for perfect fit
    private Vector3 boardPosition = new Vector3(0f, -1.57f, 0f); // Adjusted vertical position
    private Vector3 boardScale = new Vector3(1.1f, 0.98f, 1f); // Perfect fit scale

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager)
        {
            gameManager = manager;
        }

    /// <summary>
    /// Generate the 8x8 chess board
    /// </summary>
    public void GenerateBoard()
    {
        // Destroy any existing Board object first
        Transform existingBoard = transform.Find("Board");
        if (existingBoard != null)
        {
            Destroy(existingBoard.gameObject);
        }

        GameObject boardParent = new GameObject("Board");
        boardParent.transform.SetParent(transform);
        
        // Apply the adjusted transform values to fit within the decorative border
        boardParent.transform.localPosition = boardPosition;
        boardParent.transform.localScale = boardScale;

        // Load square prefabs
        GameObject lightSquarePrefab = Resources.Load<GameObject>("Prefabs/Board/LightSquare");
        GameObject darkSquarePrefab = Resources.Load<GameObject>("Prefabs/Board/DarkSquare");

        if (lightSquarePrefab == null || darkSquarePrefab == null)
        {
            Debug.LogError("Failed to load board square prefabs from Resources/Prefabs/Board/");
            return;
        }

        for (int col = 0; col < 8; col++)
        {
            for (int row = 0; row < 8; row++)
            {
                // Determine which prefab to use (checkerboard pattern)
                bool isLightSquare = (col + row) % 2 == 0;
                GameObject prefab = isLightSquare ? lightSquarePrefab : darkSquarePrefab;

                GameObject square = CreateSquare(col, row, prefab, boardParent.transform);
                squares[col, row] = square;

                SpriteRenderer renderer = square.GetComponent<SpriteRenderer>();
                squareRenderers[col, row] = renderer;

                // Store original color
                originalColors[col, row] = renderer.color;
            }
        }
    }

    /// <summary>
    /// Create a single square GameObject from prefab
    /// </summary>
    private GameObject CreateSquare(int col, int row, GameObject prefab, Transform parent)
    {
        GameObject square = Instantiate(prefab, parent); // Set parent immediately
        string squareName = $"Square_{GetChessNotation(col, row)}";
        square.name = squareName;

        // Don't override the prefab's scale - let it use its own scale
        // The prefab scale is already set to (1.35, 1.5, 1) for mobile

        SpriteRenderer renderer = square.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            // Disable sprite tiling/spacing mode
            renderer.drawMode = SpriteDrawMode.Simple;
            // Set sorting order to render above UI
            renderer.sortingOrder = 5;
        }

        // Position the square using LOCAL position (since it's a child of Board)
        Vector3 localPosition = new Vector3(
            BOARD_OFFSET_X + col * SQUARE_SIZE,
            BOARD_OFFSET_Y + row * SQUARE_SIZE,
            -1  // Move forward to render in front of UI board frame
        );
        square.transform.localPosition = localPosition;

        return square;
    }

    /// <summary>
    /// Get the world position of a square
    /// </summary>
    public Vector3 GetSquareWorldPosition(int col, int row)
    {
        if (col < 0 || col >= 8 || row < 0 || row >= 8)
            return Vector3.zero;

        // Calculate local position within the board
        Vector3 localPos = new Vector3(
            BOARD_OFFSET_X + col * SQUARE_SIZE,
            BOARD_OFFSET_Y + row * SQUARE_SIZE,
            -1  // Match square z position
        );

        // Apply board transform (scale and position)
        Vector3 worldPos = new Vector3(
            localPos.x * boardScale.x + boardPosition.x,
            localPos.y * boardScale.y + boardPosition.y,
            localPos.z
        );

        return worldPos;
    }

    /// <summary>
    /// Convert world position to board coordinates
    /// </summary>
    public bool WorldPositionToBoardCoordinates(Vector3 worldPos, out int col, out int row)
    {
        // Apply inverse board transform
        Vector3 localPos = new Vector3(
            (worldPos.x - boardPosition.x) / boardScale.x,
            (worldPos.y - boardPosition.y) / boardScale.y,
            worldPos.z
        );

        // Convert local position to grid coordinates
        col = Mathf.RoundToInt((localPos.x - BOARD_OFFSET_X) / SQUARE_SIZE);
        row = Mathf.RoundToInt((localPos.y - BOARD_OFFSET_Y) / SQUARE_SIZE);

        return col >= 0 && col < 8 && row >= 0 && row < 8;
    }

    /// <summary>
    /// Highlight a square with a specific color
    /// </summary>
    public void HighlightSquare(int col, int row, Color color)
    {
        if (col < 0 || col >= 8 || row < 0 || row >= 8)
            return;

        if (squareRenderers[col, row] != null)
        {
            squareRenderers[col, row].color = color;
        }
    }

    /// <summary>
    /// Clear all square highlights
    /// </summary>
    public void ClearAllHighlights()
    {
        for (int col = 0; col < 8; col++)
        {
            for (int row = 0; row < 8; row++)
            {
                if (squareRenderers[col, row] != null)
                {
                    squareRenderers[col, row].color = originalColors[col, row];
                }
            }
        }
        
        ClearMoveIndicators();
    }

    /// <summary>
    /// Show a circle indicator on a square for valid moves
    /// </summary>
    public void ShowMoveIndicator(int col, int row, Color color)
    {
        if (col < 0 || col >= 8 || row < 0 || row >= 8)
            return;

        // Create parent for indicators if it doesn't exist
        if (moveIndicatorsParent == null)
        {
            moveIndicatorsParent = new GameObject("MoveIndicators");
            moveIndicatorsParent.transform.SetParent(transform);
        }

        // Create circle indicator
        GameObject indicator = new GameObject($"Indicator_{col}_{row}");
        indicator.transform.SetParent(moveIndicatorsParent.transform);
        
        // Position at square center
        Vector3 worldPos = GetSquareWorldPosition(col, row);
        indicator.transform.position = worldPos;
        
        // Add sprite renderer with circle
        SpriteRenderer renderer = indicator.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateCircleSprite();
        // Make color more visible with higher alpha
        renderer.color = new Color(color.r, color.g, color.b, 0.9f);
        renderer.sortingOrder = 15; // Above board squares but below pieces
        
        // Scale the circle to be bigger and more visible (70% of square size)
        indicator.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
        
        activeIndicators.Add(indicator);
    }

    /// <summary>
    /// Clear all move indicators
    /// </summary>
    private void ClearMoveIndicators()
    {
        foreach (GameObject indicator in activeIndicators)
        {
            if (indicator != null)
                Destroy(indicator);
        }
        activeIndicators.Clear();
    }

    /// <summary>
    /// Create a circle sprite
    /// </summary>
    private Sprite CreateCircleSprite()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 2;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 pos = new Vector2(x, y);
                float distance = Vector2.Distance(pos, center);
                
                if (distance <= radius)
                {
                    pixels[y * size + x] = Color.white;
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    /// <summary>
    /// Convert board coordinates to chess notation (e.g., A1, H8)
    /// </summary>
    private string GetChessNotation(int col, int row)
    {
        char file = (char)('A' + col);
        int rank = row + 1;
        return $"{file}{rank}";
    }

    /// <summary>
    /// Get the square GameObject at a position
    /// </summary>
    public GameObject GetSquare(int col, int row)
    {
        if (col < 0 || col >= 8 || row < 0 || row >= 8)
            return null;

        return squares[col, row];
    }
    }
}
