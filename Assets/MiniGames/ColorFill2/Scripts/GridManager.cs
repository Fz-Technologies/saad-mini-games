using System.Collections.Generic;
using UnityEngine;

namespace ColorFill2
{
    /// <summary>
    /// Manages the game grid and tiles
    /// </summary>
    public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }
    
    [Header("Prefabs")]
    public GameObject tilePrefab;
    
    [Header("Grid Settings")]
    public float tileSize = 1.0f;
    public float tileSpacing = 0f; // No spacing - tiles touch each other
    
    [Header("Current Grid")]
    private GridTile[,] grid;
    private int gridWidth;
    private int gridHeight;
    private List<ColorStartPoint> colorStartPoints = new List<ColorStartPoint>();
    
    private Dictionary<int, HashSet<GridTile>> colorTiles = new Dictionary<int, HashSet<GridTile>>();
    private Dictionary<int, List<GridTile>> paintOrderPerColor = new Dictionary<int, List<GridTile>>(); // Tracks paint order
    
    private GameObject connectionLinesContainer;
    private Dictionary<string, LineRenderer> connectionLines = new Dictionary<string, LineRenderer>(); // Tracks connection lines
    
    public int GridWidth => gridWidth;
    public int GridHeight => gridHeight;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void GenerateGrid(LevelData levelData)
    {
        ClearGrid();
        
        gridWidth = levelData.width;
        gridHeight = levelData.height;
        grid = new GridTile[gridWidth, gridHeight];
        colorStartPoints = levelData.startPoints;
        colorTiles.Clear();
        paintOrderPerColor.Clear();
        
        // Create container for connection lines
        if (connectionLinesContainer == null)
        {
            connectionLinesContainer = new GameObject("ConnectionLines");
            connectionLinesContainer.transform.SetParent(transform);
            connectionLinesContainer.transform.localPosition = new Vector3(0, 0, -0.5f); // Slightly in front
        }
        
        // Calculate grid centering (offset down to avoid UI)
        float totalWidth = gridWidth * (tileSize + tileSpacing) - tileSpacing;
        float totalHeight = gridHeight * (tileSize + tileSpacing) - tileSpacing;
        Vector3 startPos = new Vector3(-totalWidth / 2f + 0.5f, -totalHeight / 2f, 0);
        
        // Create tiles
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                bool isObstacle = levelData.obstacles.Contains(new Vector2Int(x, y));
                
                Vector3 pos = startPos + new Vector3(
                    x * (tileSize + tileSpacing),
                    y * (tileSize + tileSpacing),
                    0
                );
                
                GameObject tileObj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                tileObj.name = $"Tile_{x}_{y}";
                
                GridTile tile = tileObj.GetComponent<GridTile>();
                if (tile == null)
                    tile = tileObj.AddComponent<GridTile>();
                
                // Check if this is a start point
                bool isStart = false;
                foreach (var sp in levelData.startPoints)
                {
                    if (sp.x == x && sp.y == y)
                    {
                        isStart = true;
                        break;
                    }
                }
                
                tile.Initialize(x, y, isObstacle, isStart);
                grid[x, y] = tile;
                
                // Scale animation
                tileObj.transform.localScale = Vector3.zero;
                LeanTween.scale(tileObj, Vector3.one, 0.3f)
                    .setDelay((x + y) * 0.02f)
                    .setEaseOutBack();
            }
        }
        
        // Set starting colors
        foreach (var startPoint in colorStartPoints)
        {
            if (IsValidPosition(startPoint.x, startPoint.y))
            {
                GridTile tile = grid[startPoint.x, startPoint.y];
                tile.SetColor(startPoint.color, startPoint.colorID);
                
                if (!colorTiles.ContainsKey(startPoint.colorID))
                    colorTiles[startPoint.colorID] = new HashSet<GridTile>();
                
                colorTiles[startPoint.colorID].Add(tile);
                
                // Initialize paint order tracking
                if (!paintOrderPerColor.ContainsKey(startPoint.colorID))
                    paintOrderPerColor[startPoint.colorID] = new List<GridTile>();
                
                paintOrderPerColor[startPoint.colorID].Add(tile);
            }
        }
    }
    
    public void ClearGrid()
    {
        if (grid != null)
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }
        
        // Clear connection lines
        connectionLines.Clear();
        if (connectionLinesContainer != null)
        {
            Destroy(connectionLinesContainer);
            connectionLinesContainer = null;
        }
        
        grid = null;
        colorTiles.Clear();
        paintOrderPerColor.Clear();
    }
    
    public GridTile GetTile(int x, int y)
    {
        if (IsValidPosition(x, y))
            return grid[x, y];
        return null;
    }
    
    public bool IsValidPosition(int x, int y)
    {
        return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
    }
    
    public bool CanExpand(int colorID)
    {
        if (!colorTiles.ContainsKey(colorID)) return false;
        
        foreach (var tile in colorTiles[colorID])
        {
            // Check all four directions
            if (HasEmptyNeighbor(tile.gridX, tile.gridY))
                return true;
        }
        
        return false;
    }
    
    private bool HasEmptyNeighbor(int x, int y)
    {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            int nx = x + dir.x;
            int ny = y + dir.y;
            
            if (IsValidPosition(nx, ny))
            {
                GridTile neighbor = grid[nx, ny];
                if (!neighbor.isObstacle && !neighbor.isFilled)
                    return true;
            }
        }
        
        return false;
    }
    
    public void ExpandColor(int colorID, Color color)
    {
        if (!colorTiles.ContainsKey(colorID)) return;
        
        List<GridTile> newTiles = new List<GridTile>();
        
        foreach (var tile in colorTiles[colorID])
        {
            // Check all four directions
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            foreach (var dir in directions)
            {
                int nx = tile.gridX + dir.x;
                int ny = tile.gridY + dir.y;
                
                if (IsValidPosition(nx, ny))
                {
                    GridTile neighbor = grid[nx, ny];
                    if (!neighbor.isObstacle && !neighbor.isFilled)
                    {
                        newTiles.Add(neighbor);
                    }
                }
            }
        }
        
        // Fill new tiles with animation delay
        for (int i = 0; i < newTiles.Count; i++)
        {
            int index = i;
            LeanTween.delayedCall(index * 0.03f, () => {
                if (newTiles[index] != null)
                {
                    newTiles[index].SetColor(color, colorID);
                    colorTiles[colorID].Add(newTiles[index]);
                }
            });
        }
        
        // Check win condition after expansion
        LeanTween.delayedCall(newTiles.Count * 0.03f + 0.2f, () => {
            CheckWinCondition();
        });
    }
    
    public void PaintTile(GridTile tile, Color color, int colorID)
    {
        if (tile == null || tile.isObstacle || tile.isFilled) return;
        
        tile.SetColor(color, colorID);
        
        if (!colorTiles.ContainsKey(colorID))
            colorTiles[colorID] = new HashSet<GridTile>();
        
        colorTiles[colorID].Add(tile);
        
        // Track paint order
        if (!paintOrderPerColor.ContainsKey(colorID))
            paintOrderPerColor[colorID] = new List<GridTile>();
        
        List<GridTile> paintOrder = paintOrderPerColor[colorID];
        
        // Create line from previous tile to this tile (following paint path)
        if (paintOrder.Count > 0)
        {
            GridTile previousTile = paintOrder[paintOrder.Count - 1];
            CreateConnectionLine(previousTile, tile);
        }
        
        paintOrder.Add(tile);
    }
    
    private void UpdateConnectionLines(GridTile tile)
    {
        // This method is no longer needed - we create lines based on paint order, not adjacency
    }
    
    private void CreateConnectionLine(GridTile tile1, GridTile tile2)
    {
        // Create unique key for this connection (sorted to avoid duplicates)
        string key = GetConnectionKey(tile1, tile2);
        
        if (connectionLines.ContainsKey(key)) return; // Already exists
        
        // Calculate positions
        Vector3 pos1 = tile1.transform.position;
        Vector3 pos2 = tile2.transform.position;
        
        // Create line renderer
        GameObject lineObj = new GameObject($"Line_{key}");
        lineObj.transform.SetParent(connectionLinesContainer.transform);
        lineObj.transform.position = Vector3.zero;
        
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        
        // Configure line renderer
        lr.positionCount = 2;
        lr.SetPosition(0, new Vector3(pos1.x, pos1.y, -0.5f));
        lr.SetPosition(1, new Vector3(pos2.x, pos2.y, -0.5f));
        
        // Line appearance
        lr.startWidth = tileSize * 0.25f;
        lr.endWidth = tileSize * 0.25f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(0.5f, 0.5f, 0.5f, 1f); // Grey
        lr.endColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        lr.sortingOrder = 8; // Above tiles but below stars
        lr.numCapVertices = 5; // Rounded ends
        
        connectionLines[key] = lr;
    }
    
    private void RemoveConnectionLine(GridTile tile1, GridTile tile2)
    {
        string key = GetConnectionKey(tile1, tile2);
        
        if (connectionLines.ContainsKey(key))
        {
            if (connectionLines[key] != null)
            {
                Destroy(connectionLines[key].gameObject);
            }
            connectionLines.Remove(key);
        }
    }
    
    private string GetConnectionKey(GridTile tile1, GridTile tile2)
    {
        // Create sorted key to avoid duplicates (A-B same as B-A)
        int x1 = tile1.gridX, y1 = tile1.gridY;
        int x2 = tile2.gridX, y2 = tile2.gridY;
        
        if (x1 < x2 || (x1 == x2 && y1 < y2))
            return $"{x1}_{y1}_{x2}_{y2}";
        else
            return $"{x2}_{y2}_{x1}_{y1}";
    }
    
    public void UnpaintTile(GridTile tile, int colorID)
    {
        if (tile == null || !tile.isFilled) return;
        
        // Find this tile's position in the paint order
        if (paintOrderPerColor.ContainsKey(colorID))
        {
            List<GridTile> paintOrder = paintOrderPerColor[colorID];
            int index = paintOrder.IndexOf(tile);
            
            if (index >= 0)
            {
                // Remove the line connecting TO this tile (from previous tile)
                if (index > 0)
                {
                    GridTile previousTile = paintOrder[index - 1];
                    RemoveConnectionLine(previousTile, tile);
                }
                
                // Remove the line connecting FROM this tile (to next tile, if exists)
                if (index < paintOrder.Count - 1)
                {
                    GridTile nextTile = paintOrder[index + 1];
                    RemoveConnectionLine(tile, nextTile);
                }
            }
        }
        
        tile.ResetTile();
        
        if (colorTiles.ContainsKey(colorID))
        {
            colorTiles[colorID].Remove(tile);
        }
        
        if (paintOrderPerColor.ContainsKey(colorID))
        {
            paintOrderPerColor[colorID].Remove(tile);
        }
    }
    
    private void RemoveConnectionLinesForTile(GridTile tile)
    {
        // This method is no longer needed - handled in UnpaintTile
    }
    
    public void UnpaintTilesAfter(GridTile startTile, int colorID)
    {
        if (!paintOrderPerColor.ContainsKey(colorID)) return;
        
        List<GridTile> paintOrder = paintOrderPerColor[colorID];
        int startIndex = paintOrder.IndexOf(startTile);
        
        if (startIndex == -1) return;
        
        // Unpaint all tiles after this one (in reverse order)
        for (int i = paintOrder.Count - 1; i > startIndex; i--)
        {
            GridTile tileToUnpaint = paintOrder[i];
            
            // Remove the line connecting TO this tile (from previous tile)
            if (i > 0)
            {
                GridTile previousTile = paintOrder[i - 1];
                RemoveConnectionLine(previousTile, tileToUnpaint);
            }
            
            tileToUnpaint.ResetTile();
            
            if (colorTiles.ContainsKey(colorID))
            {
                colorTiles[colorID].Remove(tileToUnpaint);
            }
            
            paintOrder.RemoveAt(i);
            
            Debug.Log($"Unpainted tile at ({tileToUnpaint.gridX}, {tileToUnpaint.gridY}) - was after start tile");
        }
    }
    
    public void CheckWinCondition()
    {
        // Count filled tiles
        int filledCount = 0;
        int totalNonObstacle = 0;
        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                GridTile tile = grid[x, y];
                if (!tile.isObstacle)
                {
                    totalNonObstacle++;
                    if (tile.isFilled)
                        filledCount++;
                }
            }
        }
        
        if (filledCount == totalNonObstacle)
        {
            // Victory!
            GameManager.Instance?.OnLevelComplete();
        }
    }
    
    public List<GridTile> GetColorTiles(int colorID)
    {
        if (colorTiles.ContainsKey(colorID))
            return new List<GridTile>(colorTiles[colorID]);
        return new List<GridTile>();
    }
    
    public List<GridTile> GetPaintOrderForColor(int colorID)
    {
        if (paintOrderPerColor.ContainsKey(colorID))
            return new List<GridTile>(paintOrderPerColor[colorID]);
        return new List<GridTile>();
    }
    }

    [System.Serializable]
    public class ColorStartPoint
    {
        public int x;
        public int y;
        public Color color;
        public int colorID;
    }
}
