namespace MiniGame_WordConnect
{
    using System.Collections.Generic;
    using UnityEngine;

    public class GridManager : MonoBehaviour
    {
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private Transform gridParent;
        [SerializeField] private GameObject gridBackground;
        [SerializeField] private ParticleManager particleManager;
        
        private TileView[,] tiles;
        private List<GameObject> tileObjects = new List<GameObject>();
        
        private float tileSize = 0.8f;
        private float tileSpacing = 0.1f;

        public void BuildGrid(LevelData data)
        {
            // Destroy old grid
            DestroyGrid();

            tiles = new TileView[data.gridRows, data.gridCols];

            // Adjust camera zoom based on grid size
            AdjustCameraZoom(data.gridRows, data.gridCols);

            // Scale and position the background
            ScaleGridBackground(data.gridRows, data.gridCols);

            // Calculate grid positioning to center it in the playable area (above footer, below header)
            float totalWidth = data.gridCols * (tileSize + tileSpacing) - tileSpacing;
            float totalHeight = data.gridRows * (tileSize + tileSpacing) - tileSpacing;
            float startX = -totalWidth / 2f + tileSize / 2f;
            
            // Position grid in the middle of the screen, slightly offset up to account for UI
            float startY = totalHeight / 2f - 0.5f; // Centered vertically with slight offset

            // Create tiles
            for (int row = 0; row < data.gridRows; row++)
            {
                for (int col = 0; col < data.gridCols; col++)
                {
                    float posX = startX + col * (tileSize + tileSpacing);
                    float posY = startY - row * (tileSize + tileSpacing);

                    GameObject tileObj = Instantiate(tilePrefab, new Vector3(posX, posY, 0), Quaternion.identity, gridParent);
                    TileView tile = tileObj.GetComponent<TileView>();
                    
                    tile.Initialize(data.grid[row, col], row, col);
                    tiles[row, col] = tile;
                    tileObjects.Add(tileObj);
                }
            }
        }

        private void ScaleGridBackground(int rows, int cols)
        {
            if (gridBackground == null) return;

            // Calculate base padding that scales with grid size
            int maxDimension = Mathf.Max(rows, cols);
            float basePadding = 2.2f; // Your perfect padding for 5x5 grid
            float scalingFactor = maxDimension / 5f; // Scale relative to 5x5 grid
            float dynamicPadding = basePadding * scalingFactor;
            
            // Calculate the total size of the grid with dynamic padding
            float gridWidth = cols * (tileSize + tileSpacing) + dynamicPadding;
            float gridHeight = rows * (tileSize + tileSpacing) + dynamicPadding;

            // Get the sprite renderer
            SpriteRenderer bgRenderer = gridBackground.GetComponent<SpriteRenderer>();
            if (bgRenderer != null && bgRenderer.sprite != null)
            {
                // Get the sprite's original size
                float spriteWidth = bgRenderer.sprite.bounds.size.x;
                float spriteHeight = bgRenderer.sprite.bounds.size.y;

                // Calculate scale to fit the grid
                float scaleX = gridWidth / spriteWidth;
                float scaleY = gridHeight / spriteHeight;

                // Calculate the ratio: if current scale is 0.71, we want it to be 0.44
                // So we multiply by (0.44 / 0.71) = 0.619718...
                float scaleMultiplier = 0.44f / 0.71f;
                
                // Apply the adjusted scale
                gridBackground.transform.localScale = new Vector3(scaleX * scaleMultiplier, scaleY * scaleMultiplier, 1f);

                // Position the background at the center of the grid
                gridBackground.transform.position = new Vector3(0f, -0.12f, 1f); // Z=1 to be behind tiles
            }
        }

        private void AdjustCameraZoom(int rows, int cols)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null) return;

            // Calculate the total grid size in world units
            float gridWidth = cols * (tileSize + tileSpacing);
            float gridHeight = rows * (tileSize + tileSpacing);
            
            // Get screen aspect ratio
            float screenAspect = (float)Screen.width / (float)Screen.height;
            
            // Calculate required camera size to fit the grid with padding
            // Increased padding for better visibility
            float verticalSize = (gridHeight / 2f) + 2.0f; // More padding
            float horizontalSize = (gridWidth / screenAspect / 2f) + 2.0f;
            
            // Use the larger of the two to ensure grid fits
            float newSize = Mathf.Max(verticalSize, horizontalSize);
            
            // Increased max zoom to handle larger grids (removed upper limit restriction)
            newSize = Mathf.Max(newSize, 4.5f); // Only enforce minimum

            mainCamera.orthographicSize = newSize;
        }

        public TileView GetTile(int row, int col)
        {
            if (tiles == null || row < 0 || row >= tiles.GetLength(0) || col < 0 || col >= tiles.GetLength(1))
            {
                return null;
            }
            return tiles[row, col];
        }

        public void HighlightTiles(List<TileView> tilesToHighlight, bool highlight)
        {
            foreach (TileView tile in tilesToHighlight)
            {
                tile.SetSelected(highlight);
            }
        }

        public void MarkTilesAsFound(List<TileView> tilesToMark)
        {
            foreach (TileView tile in tilesToMark)
            {
                tile.FlashCorrect();
                tile.SetFound(true);
                
                // Spawn particles at tile position
                if (particleManager != null)
                {
                    Color particleColor = new Color(1f, 0.84f, 0f, 1f); // Gold
                    particleManager.SpawnWordFoundParticles(tile.transform.position, particleColor);
                }
            }
        }

        public void FlashTilesWrong(List<TileView> tilesToFlash)
        {
            foreach (TileView tile in tilesToFlash)
            {
                tile.FlashWrong();
            }
        }

        private void DestroyGrid()
        {
            foreach (GameObject obj in tileObjects)
            {
                Destroy(obj);
            }
            tileObjects.Clear();
            tiles = null;
        }
    }
}
