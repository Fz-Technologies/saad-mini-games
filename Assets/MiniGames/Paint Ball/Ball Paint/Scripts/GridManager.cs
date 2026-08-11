using UnityEngine;
using System.Collections.Generic;

namespace BallPaintGame
{
    /// <summary>
    /// Manages the maze grid, tile tracking, and win condition
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        [Header("References")]
        public Transform gridContainer;
        public GameObject tilePrefab;
        public BallController ballController;
        
        [Header("Grid Settings")]
        public float tileSize = 100f;
        public float tileSpacing = 5f;
        
        [Header("Current Level")]
        public LevelData currentLevel;
        
        [Header("Paint Settings")]
        public Color[] paintColors = new Color[]
        {
            new Color(1f, 0.2f, 0.2f, 1f),    // Red
            new Color(0.2f, 0.8f, 0.3f, 1f),  // Green
            new Color(0.3f, 0.5f, 1f, 1f),    // Blue
            new Color(1f, 0.8f, 0.2f, 1f),    // Yellow
            new Color(1f, 0.4f, 0.8f, 1f),    // Pink
            new Color(0.8f, 0.3f, 1f, 1f),    // Purple
            new Color(1f, 0.6f, 0.2f, 1f),    // Orange
        };
        
        private Dictionary<Vector2Int, Tile> tiles = new Dictionary<Vector2Int, Tile>();
        private List<Vector2Int> paintableTiles = new List<Vector2Int>();
        private int paintedTileCount = 0;
        private Color currentPaintColor;
        private GameManager gameManager;
        
        public void Initialize(LevelData level, GameManager manager)
        {
            currentLevel = level;
            gameManager = manager;
            
            // Clear existing grid
            ClearGrid();
            
            // Setup grid container anchors for proper centering
            SetupGridContainer();
            
            // Choose random paint color (before generating grid)
            currentPaintColor = paintColors[Random.Range(0, paintColors.Length)];
            
            // Generate new grid (this will mark starting tile as painted)
            GenerateGrid();
            
            // Setup ball AFTER grid is fully generated and centered
            Vector2Int startPos = currentLevel.GetStartPosition();
            if (ballController != null)
            {
                ballController.Initialize(startPos, currentPaintColor, this);
                
                // Position ball at starting tile AFTER CenterGrid is called
                StartCoroutine(PositionBallAfterFrame(startPos));
            }
        }
        
        /// <summary>
        /// Setup grid container for proper centering
        /// </summary>
        private void SetupGridContainer()
        {
            if (gridContainer == null) return;
            
            RectTransform containerRect = gridContainer.GetComponent<RectTransform>();
            if (containerRect == null) return;
            
            // Set anchors to center of parent
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            
            // Reset position
            containerRect.anchoredPosition = Vector2.zero;
        }
        
        /// <summary>
        /// Position ball after one frame to ensure grid is properly laid out
        /// </summary>
        private System.Collections.IEnumerator PositionBallAfterFrame(Vector2Int startPos)
        {
            yield return null; // Wait one frame for layout
            yield return null; // Wait another frame to be safe
            
            if (ballController != null)
            {
                // Force ball to update its position based on the tile's world position
                ballController.ForceUpdatePosition();
            }
        }
        
        /// <summary>
        /// Generate grid from level data
        /// </summary>
        private void GenerateGrid()
        {
            tiles.Clear();
            paintableTiles.Clear();
            paintedTileCount = 0;
            
            // FIRST PASS: Create all tiles and count paintable tiles BEFORE painting any
            for (int y = 0; y < currentLevel.gridHeight; y++)
            {
                for (int x = 0; x < currentLevel.gridWidth; x++)
                {
                    int tileType = currentLevel.GetTileType(x, y);
                    
                    // Skip empty tiles
                    if (tileType == 0) continue;
                    
                    // Create tile
                    Vector2Int gridPos = new Vector2Int(x, y);
                    GameObject tileObj = Instantiate(tilePrefab, gridContainer);
                    tileObj.name = $"Tile_{x}_{y}";
                    
                    // Position tile with proper anchoring for centering
                    RectTransform rectTransform = tileObj.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        // Set anchors to center for proper positioning
                        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                        rectTransform.pivot = new Vector2(0.5f, 0.5f);
                        
                        // Position will be set by CenterGrid()
                        Vector2 tempPosition = new Vector2(
                            x * (tileSize + tileSpacing),
                            -y * (tileSize + tileSpacing)
                        );
                        rectTransform.anchoredPosition = tempPosition;
                        rectTransform.sizeDelta = new Vector2(tileSize, tileSize);
                    }
                    
                    // Setup tile component
                    Tile tile = tileObj.GetComponent<Tile>();
                    if (tile == null)
                        tile = tileObj.AddComponent<Tile>();
                    
                    bool isObstacle = (tileType == 2);
                    tile.Initialize(gridPos, isObstacle, this);
                    
                    // Track tile
                    tiles[gridPos] = tile;
                    
                    // Track paintable tiles (not obstacles) - COUNT THEM FIRST
                    if (!isObstacle)
                    {
                        paintableTiles.Add(gridPos);
                    }
                }
            }
            
            // SECOND PASS: Now mark the starting tile (after paintableTiles list is complete)
            for (int y = 0; y < currentLevel.gridHeight; y++)
            {
                for (int x = 0; x < currentLevel.gridWidth; x++)
                {
                    int tileType = currentLevel.GetTileType(x, y);
                    
                    if (tileType == 3) // Starting tile
                    {
                        Vector2Int gridPos = new Vector2Int(x, y);
                        if (tiles.ContainsKey(gridPos))
                        {
                            tiles[gridPos].SetAsStartingTile(currentPaintColor);
                        }
                    }
                }
            }
            
            // Center grid
            CenterGrid();
        }
        
        /// <summary>
        /// Center the grid in the container - Ensures perfect centering for irregular shapes
        /// </summary>
        private void CenterGrid()
        {
            if (gridContainer == null || tiles.Count == 0) return;
            
            RectTransform containerRect = gridContainer.GetComponent<RectTransform>();
            if (containerRect == null) return;
            
            // Find the actual bounds of tiles (min/max x and y in grid coordinates)
            int minX = int.MaxValue, maxX = int.MinValue;
            int minY = int.MaxValue, maxY = int.MinValue;
            
            foreach (var gridPos in tiles.Keys)
            {
                if (gridPos.x < minX) minX = gridPos.x;
                if (gridPos.x > maxX) maxX = gridPos.x;
                if (gridPos.y < minY) minY = gridPos.y;
                if (gridPos.y > maxY) maxY = gridPos.y;
            }
            
            // Calculate the CENTER of the actual maze in grid coordinates
            float centerX = (minX + maxX) / 2f;
            float centerY = (minY + maxY) / 2f;
            
            // Calculate actual grid dimensions based on tiles that exist
            float gridWidth = (maxX - minX + 1) * (tileSize + tileSpacing) - tileSpacing;
            float gridHeight = (maxY - minY + 1) * (tileSize + tileSpacing) - tileSpacing;
            
            // Set container size
            containerRect.sizeDelta = new Vector2(gridWidth, gridHeight);
            
            // Update all tile positions - position them relative to the maze center
            foreach (var kvp in tiles)
            {
                RectTransform tileRect = kvp.Value.GetComponent<RectTransform>();
                if (tileRect != null)
                {
                    Vector2Int gridPos = kvp.Key;
                    
                    // Calculate position relative to the center of the maze
                    float relativeX = (gridPos.x - centerX) * (tileSize + tileSpacing);
                    float relativeY = -(gridPos.y - centerY) * (tileSize + tileSpacing);
                    
                    // Set anchors to center
                    tileRect.anchorMin = new Vector2(0.5f, 0.5f);
                    tileRect.anchorMax = new Vector2(0.5f, 0.5f);
                    tileRect.pivot = new Vector2(0.5f, 0.5f);
                    
                    // Position tile
                    tileRect.anchoredPosition = new Vector2(relativeX, relativeY);
                    tileRect.sizeDelta = new Vector2(tileSize, tileSize);
                }
            }
        }
        
        /// <summary>
        /// Check if ball can move to target position
        /// </summary>
        public bool CanMoveTo(Vector2Int targetPosition)
        {
            // Check if tile exists
            if (!tiles.ContainsKey(targetPosition))
                return false;
            
            Tile tile = tiles[targetPosition];
            return tile.IsWalkable();
        }
        
        /// <summary>
        /// Paint tile at position
        /// </summary>
        public void PaintTile(Vector2Int position, Color color)
        {
            if (!tiles.ContainsKey(position))
                return;
            
            Tile tile = tiles[position];
            if (!tile.isPainted && !tile.isObstacle)
            {
                tile.Paint(color);
            }
        }
        
        /// <summary>
        /// Called when a tile is painted
        /// </summary>
        public void OnTilePainted(Tile tile)
        {
            paintedTileCount++;
            
            // Check win condition
            if (paintedTileCount >= paintableTiles.Count)
            {
                OnLevelComplete();
            }
        }
        
        /// <summary>
        /// Level completed
        /// </summary>
        private void OnLevelComplete()
        {
            // Play level complete sound
            if (BallPaintAudioManager.Instance != null)
            {
                BallPaintAudioManager.Instance.PlayLevelCompleteSound();
            }
            
            // Disable ball movement
            if (ballController != null)
                ballController.SetCanMove(false);
            
            // Notify game manager
            if (gameManager != null)
                gameManager.OnLevelComplete();
        }
        
        /// <summary>
        /// Get world position of grid cell
        /// </summary>
        public Vector3 GetWorldPosition(Vector2Int gridPosition)
        {
            if (tiles.ContainsKey(gridPosition))
            {
                return tiles[gridPosition].transform.position;
            }
            
            return Vector3.zero;
        }
        
        /// <summary>
        /// Reset level to initial state
        /// </summary>
        public void ResetLevel()
        {
            // Reset painted count to 1 (starting tile)
            paintedTileCount = 1;
            
            // Reset all tiles except starting tile
            foreach (var tile in tiles.Values)
            {
                tile.ResetTile();
            }
            
            // Reset ball
            Vector2Int startPos = currentLevel.GetStartPosition();
            if (ballController != null)
            {
                ballController.ResetToStart(startPos);
                ballController.SetCanMove(true);
            }
        }
        
        /// <summary>
        /// Clear entire grid
        /// </summary>
        private void ClearGrid()
        {
            tiles.Clear();
            paintableTiles.Clear();
            
            if (gridContainer != null)
            {
                foreach (Transform child in gridContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        /// <summary>
        /// Get all painted tiles for hint system
        /// </summary>
        public List<Vector2Int> GetPaintedTiles()
        {
            List<Vector2Int> painted = new List<Vector2Int>();
            
            foreach (var kvp in tiles)
            {
                if (kvp.Value.isPainted)
                    painted.Add(kvp.Key);
            }
            
            return painted;
        }
        
        /// <summary>
        /// Get all unpainted tiles
        /// </summary>
        public List<Vector2Int> GetUnpaintedTiles()
        {
            List<Vector2Int> unpainted = new List<Vector2Int>();
            
            foreach (var kvp in tiles)
            {
                if (!kvp.Value.isPainted && !kvp.Value.isObstacle)
                    unpainted.Add(kvp.Key);
            }
            
            return unpainted;
        }
        
        /// <summary>
        /// Get neighbors of a tile
        /// </summary>
        public List<Vector2Int> GetNeighbors(Vector2Int position)
        {
            List<Vector2Int> neighbors = new List<Vector2Int>();
            
            Vector2Int[] directions = new Vector2Int[]
            {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };
            
            foreach (Vector2Int dir in directions)
            {
                Vector2Int neighbor = position + dir;
                if (CanMoveTo(neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }
            
            return neighbors;
        }
    }
}
