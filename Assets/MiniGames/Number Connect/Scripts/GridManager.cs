using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


namespace NumberConnectGame
{
public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int columns = 5;
    public int rows = 7;
    public float cellSpacing = 100f;
    public float dropSpeed = 15f; // Faster for more excitement!

    [Header("Tile Settings")]
    public GameObject tilePrefab;
    public Transform gridParent;
    public Transform currentTilePosition;
    public Transform nextTilePosition;
    
    [Header("Column Containers")]
    public Transform column0;
    public Transform column1;
    public Transform column2;
    public Transform column3;
    public Transform column4;
    
    private Transform[] columnContainers;

    [Header("Tile Sprites")]
    public Sprite sprite2;
    public Sprite sprite4;
    public Sprite sprite8;
    public Sprite sprite16;
    public Sprite sprite32;
    public Sprite sprite64;
    public Sprite sprite128;
    public Sprite sprite256;
    public Sprite sprite512;
    public Sprite sprite1024;
    public Sprite sprite2048;
    public Sprite sprite4096;
    public Sprite sprite8192;
    public Sprite sprite16384;

    private Tile[,] gridArray;
    private Tile currentTile;
    private Tile nextTile;
    private Vector2 gridStartPosition;
    private bool isDropping = false; // Not used in Candy Crush style
    private bool isMerging = false; // NEW: Track if merge is in progress
    
    // NEW: Drag-to-connect system
    private List<Tile> selectedTiles = new List<Tile>();
    private bool isDragging = false;
    private int requiredMatchValue = 0;

    private Stack<GameState> undoStack = new Stack<GameState>();
    private const int MAX_UNDO_STATES = 5; // Allow up to 5 undos
    
    // Game state for undo system
    [System.Serializable]
    private class GameState
    {
        public int[,] gridState;
        public int score;
    }

    private void Awake()
    {
        gridArray = new Tile[columns, rows];
        CalculateGridStartPosition();
        
        // Initialize column containers array
        columnContainers = new Transform[] { column0, column1, column2, column3, column4 };
    }

    private void CalculateGridStartPosition()
    {
        // Calculate the bottom-left corner of the grid
        float totalWidth = (columns - 1) * cellSpacing;
        float totalHeight = (rows - 1) * cellSpacing;
        
        gridStartPosition = new Vector2(-totalWidth / 2f, -totalHeight / 2f);
    }

    public Vector2 GetCellPosition(int column, int row)
    {
        // Get the actual column height from the column container
        float columnHeight = 1154.4f; // Column height from Unity
        
        if (column >= 0 && column < columnContainers.Length && columnContainers[column] != null)
        {
            RectTransform columnRect = columnContainers[column].GetComponent<RectTransform>();
            if (columnRect != null)
            {
                columnHeight = columnRect.sizeDelta.y;
            }
        }
        
        // Calculate tile height to fit 7 tiles exactly in the column
        float tileHeight = columnHeight / (float)rows;
        
        // Position tiles from bottom to top
        // Row 0 is at bottom, row increases going up
        // Column pivot is at center (0.5, 0.5)
        float bottomOffset = -columnHeight / 2f; // Start from bottom edge
        float yPos = bottomOffset + (row * tileHeight) + (tileHeight / 2f); // Center of each tile
        
        return new Vector2(0, yPos);
    }

    public void ClearGrid()
    {
        // Clear existing tiles
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (gridArray[col, row] != null)
                {
                    Destroy(gridArray[col, row].gameObject);
                    gridArray[col, row] = null;
                }
            }
        }

        if (currentTile != null)
            Destroy(currentTile.gameObject);
        if (nextTile != null)
            Destroy(nextTile.gameObject);

        undoStack.Clear();
        selectedTiles.Clear();
    }

    // NEW: Fill the entire grid with random tiles
    public void FillGrid()
    {
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (gridArray[col, row] == null)
                {
                    SpawnTileAt(col, row);
                }
            }
        }
    }
    
    // NEW: Spawn a tile at specific grid position with optional drop animation
    private void SpawnTileAt(int column, int row, bool withDropAnimation = false)
    {
        int value = GameManager.Instance.GetRandomTileValue();
        GameObject tileObj = Instantiate(tilePrefab, columnContainers[column]);
        Tile tile = tileObj.GetComponent<Tile>();
        
        RectTransform rectTransform = tileObj.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
            rectTransform.localRotation = Quaternion.identity;
            
            if (withDropAnimation)
            {
                // Start from above the column and drop down
                float columnHeight = 1154.4f;
                RectTransform columnRect = columnContainers[column].GetComponent<RectTransform>();
                if (columnRect != null)
                {
                    columnHeight = columnRect.sizeDelta.y;
                }
                
                float startY = columnHeight / 2f + 200f; // Start above the column
                rectTransform.anchoredPosition = new Vector2(0, startY);
            }
            else
            {
                rectTransform.anchoredPosition = GetCellPosition(column, row);
            }
        }
        
        tile.Initialize(value, GetSpriteForValue(value));
        tile.SetGridPosition(column, row); // ALWAYS set position immediately
        gridArray[column, row] = tile; // ALWAYS register in grid immediately
        
        if (withDropAnimation && rectTransform != null)
        {
            // Start the drop animation (tile is already in grid)
            StartCoroutine(DropNewTile(rectTransform, column, row));
        }
    }
    
    // NEW: Animate new tile dropping from top
    private IEnumerator DropNewTile(RectTransform tileRect, int column, int row)
    {
        Vector2 startPos = tileRect.anchoredPosition;
        Vector2 targetPos = GetCellPosition(column, row);
        
        float duration = 0.3f; // Drop animation duration
        float elapsed = 0f;
        
        while (elapsed < duration && tileRect != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Use ease-out for more natural drop
            float easeT = 1f - Mathf.Pow(1f - t, 3f);
            tileRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, easeT);
            yield return null;
        }
        
        if (tileRect != null)
        {
            tileRect.anchoredPosition = targetPos;
            
            // Ensure tile knows its grid position (critical!)
            Tile tile = tileRect.GetComponent<Tile>();
            if (tile != null)
            {
                tile.SetGridPosition(column, row);
            }
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTileDrop();
        }
    }

    public void SpawnNextTile()
    {
        // No longer needed for Candy Crush style gameplay
        // Kept for compatibility, does nothing
    }
    
    // NEW: Start drag selection
    public void StartDragSelection(Tile tile)
    {
        if (tile == null || isDragging || isMerging)
            return;
        
        isDragging = true;
        selectedTiles.Clear();
        selectedTiles.Add(tile);
        requiredMatchValue = tile.Value;
    }
    
    // NEW: Continue drag over tile
    public bool DragOverTile(Tile tile)
    {
        if (!isDragging || tile == null)
            return false;
        
        // Check if tile matches required value
        if (tile.Value != requiredMatchValue)
            return false;
        
        // Check if already selected
        if (selectedTiles.Contains(tile))
            return false;
        
        // Check if adjacent to last selected tile (including diagonal)
        if (selectedTiles.Count > 0)
        {
            Tile lastTile = selectedTiles[selectedTiles.Count - 1];
            if (!IsAdjacent(lastTile, tile))
                return false;
        }
        
        // Add to selection
        selectedTiles.Add(tile);
        
        return true; // Tile was added
    }
    
    // NEW: Get selected tiles for line drawing
    public List<Tile> GetSelectedTiles()
    {
        return selectedTiles;
    }
    
    // NEW: Get required match value for current selection
    public int GetRequiredMatchValue()
    {
        return requiredMatchValue;
    }
    
    // NEW: End drag and merge
    public void EndDragSelection()
    {
        if (!isDragging)
            return;
        
        isDragging = false;
        
        // Need at least 2 tiles to merge
        if (selectedTiles.Count >= 2)
        {
            StartCoroutine(MergeSelectedTiles());
        }
        else
        {
            // Clear selection without merging - just reset scales
            foreach (Tile tile in selectedTiles)
            {
                if (tile != null)
                {
                    RectTransform tileRect = tile.GetComponent<RectTransform>();
                    if (tileRect != null)
                    {
                        tileRect.localScale = Vector3.one;
                    }
                }
            }
            selectedTiles.Clear();
        }
    }
    
    // NEW: Check if two tiles are adjacent (including diagonal)
    private bool IsAdjacent(Tile tile1, Tile tile2)
    {
        int col1 = tile1.GetColumn();
        int row1 = tile1.GetRow();
        int col2 = tile2.GetColumn();
        int row2 = tile2.GetRow();
        
        int colDiff = Mathf.Abs(col1 - col2);
        int rowDiff = Mathf.Abs(row1 - row2);
        
        // Adjacent if within 1 tile (horizontal, vertical, or diagonal)
        // Must be different tiles (colDiff + rowDiff > 0)
        return colDiff <= 1 && rowDiff <= 1 && (colDiff + rowDiff) > 0;
    }
    
    // NEW: Merge all selected tiles
    private IEnumerator MergeSelectedTiles()
    {
        if (selectedTiles.Count < 2) yield break;
        
        isMerging = true; // Block new selections during merge
        
        // Save state BEFORE merge for undo
        SaveStateForUndo();
        
        // Calculate new value (ADD all tile values together)
        int totalValue = 0;
        foreach (Tile tile in selectedTiles)
        {
            totalValue += tile.Value;
        }
        
        // Round up to nearest power of 2
        int newValue = RoundUpToPowerOf2(totalValue);
        
        // Keep the first tile as the merge target
        Tile targetTile = selectedTiles[0];
        int targetCol = targetTile.GetColumn();
        int targetRow = targetTile.GetRow();
        
        // Add score
        GameManager.Instance.AddScore(newValue);
        
        // Play merge sound based on result value
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTileMerge(newValue);
        
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.PlayTileMergeEffect(targetTile.GetComponent<RectTransform>().position, selectedTiles[0].Value, newValue);
        
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeTileMerge(newValue);
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.TileMerge(newValue);
        
        // Check for achievement (reached 16384)
        if (newValue >= 16384)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayAchievement();
            
            if (ParticleManager.Instance != null)
                ParticleManager.Instance.PlayAchievementEffect(targetTile.GetComponent<RectTransform>().position);
            
            if (CameraShake.Instance != null)
                CameraShake.Instance.ShakeAchievement();
            
            if (HapticFeedback.Instance != null)
                HapticFeedback.Instance.Achievement();
        }
        
        // Destroy all selected tiles except the first one
        for (int i = 1; i < selectedTiles.Count; i++)
        {
            Tile tile = selectedTiles[i];
            if (tile != null)
            {
                int col = tile.GetColumn();
                int row = tile.GetRow();
                
                Destroy(tile.gameObject);
                gridArray[col, row] = null;
            }
        }
        
        // Update the target tile with new value
        targetTile.UpdateValue(newValue, GetSpriteForValue(newValue));
        
        // Reset scale to normal (no color to reset)
        RectTransform targetRect = targetTile.GetComponent<RectTransform>();
        if (targetRect != null)
        {
            targetRect.localScale = Vector3.one; // Reset scale
        }
        
        // Pop effect
        StartCoroutine(PopEffect(targetTile.GetComponent<RectTransform>()));
        
        selectedTiles.Clear();
        
        yield return new WaitForSeconds(0.3f);
        
        // Drop tiles and fill gaps
        yield return StartCoroutine(DropAllTilesAndFill());
        
        isMerging = false; // Re-enable input after merge completes
    }
    
    // Helper function to round up to nearest power of 2
    private int RoundUpToPowerOf2(int value)
    {
        // Powers of 2 in our game: 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384
        int[] powersOf2 = { 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384 };
        
        foreach (int power in powersOf2)
        {
            if (value <= power)
            {
                return power;
            }
        }
        
        // If value exceeds 16384, cap at 16384
        return 16384;
    }
    
    // NEW: Drop all tiles and fill empty spaces
    private IEnumerator DropAllTilesAndFill()
    {
        // Drop tiles in all columns
        for (int col = 0; col < columns; col++)
        {
            yield return StartCoroutine(DropTilesInColumn(col, 0));
        }
        
        yield return new WaitForSeconds(0.2f);
        
        // Fill empty spaces with new tiles from top (with drop animation)
        for (int col = 0; col < columns; col++)
        {
            for (int row = rows - 1; row >= 0; row--) // Start from top
            {
                if (gridArray[col, row] == null)
                {
                    SpawnTileAt(col, row, true); // true = with drop animation
                    yield return new WaitForSeconds(0.05f); // Small delay between spawns for staggered effect
                }
            }
        }
    }
    
    // NEW: Get tile at grid position
    public Tile GetTileAt(int column, int row)
    {
        if (column < 0 || column >= columns || row < 0 || row >= rows)
            return null;
        
        return gridArray[column, row];
    }

    private Tile CreateTile(int value, Transform parent)
    {
        GameObject tileObj = Instantiate(tilePrefab, parent);
        Tile tile = tileObj.GetComponent<Tile>();
        
        // Ensure proper UI setup
        RectTransform rectTransform = tileObj.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
            rectTransform.localRotation = Quaternion.identity;
        }
        
        tile.Initialize(value, GetSpriteForValue(value));
        
        return tile;
    }

    public void DropTileInColumn(int column)
    {
        if (isDropping || GameManager.Instance.IsGameOver())
            return;

        if (column < 0 || column >= columns)
            return;

        StartCoroutine(DropTileCoroutine(column));
    }

    private IEnumerator DropTileCoroutine(int column)
    {
        isDropping = true;

        // Find the lowest empty row in this column
        int targetRow = GetLowestEmptyRow(column);

        if (targetRow == -1)
        {
            // Column is full, check for game over
            isDropping = false;
            CheckGameOver();
            yield break;
        }
        
        // Save state BEFORE dropping (while currentTile and nextTile are still valid)
        SaveStateForUndo();

        RectTransform currentTileRect = currentTile.GetComponent<RectTransform>();
        Vector2 startPosition = currentTileRect.anchoredPosition;

        // PHASE 1: Move horizontally to align with target column
        float targetColumnX = columnContainers[column].GetComponent<RectTransform>().anchoredPosition.x;
        Vector2 horizontalTargetPos = new Vector2(targetColumnX, startPosition.y);
        
        float horizontalDuration = 0.15f; // Faster horizontal movement
        float elapsed = 0f;

        while (elapsed < horizontalDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / horizontalDuration;
            currentTileRect.anchoredPosition = Vector2.Lerp(startPosition, horizontalTargetPos, t);
            yield return null;
        }

        currentTileRect.anchoredPosition = horizontalTargetPos;

        // PHASE 2: Now parent to column and drop straight down
        currentTile.transform.SetParent(columnContainers[column]);
        
        // After reparenting, we need to recalculate the position
        // The tile should start from a high position and drop down
        float dropStartY = 500f; // Start from above the column
        currentTileRect.anchoredPosition = new Vector2(0, dropStartY);
        
        Vector2 dropStartPos = currentTileRect.anchoredPosition;
        Vector2 dropTargetPos = GetCellPosition(column, targetRow);
        
        float dropDuration = 0.25f; // Faster drop animation
        elapsed = 0f;

        while (elapsed < dropDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dropDuration;
            currentTileRect.anchoredPosition = Vector2.Lerp(dropStartPos, dropTargetPos, t);
            yield return null;
        }

        currentTileRect.anchoredPosition = dropTargetPos;

        // Place tile in grid
        gridArray[column, targetRow] = currentTile;
        currentTile.SetGridPosition(column, targetRow);
        
        // GAME JUICE: Drop effects
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTileDrop();
        
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeTileDrop();
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.TileDrop();
        
        // NOW disable trail after tile has landed (trail will fade naturally)
        if (currentTile != null)
        {
            currentTile.DisableTrail(); // Stop spawning new trail pieces, let existing ones fade
        }
        
        // Clear currentTile reference so SpawnNextTile doesn't destroy it
        currentTile = null;

        // Check for merges
        yield return StartCoroutine(CheckAndMergeTiles(column, targetRow));

        // Spawn next tile
        SpawnNextTile();

        isDropping = false;

        // Check game over after tile is placed
        CheckGameOver();
    }

    private int GetLowestEmptyRow(int column)
    {
        for (int row = 0; row < rows; row++)
        {
            if (gridArray[column, row] == null)
                return row;
        }
        return -1; // Column is full
    }

    private IEnumerator CheckAndMergeTiles(int column, int startRow)
    {
        // Keep merging until no more merges are possible (chain reaction)
        bool keepChecking = true;
        
        while (keepChecking)
        {
            keepChecking = false;
            
            // Check the entire grid for any touching tiles with same values
            for (int col = 0; col < columns; col++)
            {
                for (int row = 0; row < rows; row++)
                {
                    if (gridArray[col, row] != null)
                    {
                        bool merged = false;
                        yield return StartCoroutine(CheckAndMergeSingleTile(col, row, (result) => merged = result));
                        
                        if (merged)
                        {
                            keepChecking = true; // Found a merge, check again
                            yield return new WaitForSeconds(0.05f); // Faster chain reactions!
                            break;
                        }
                    }
                }
                if (keepChecking)
                    break; // Exit outer loop if we found a merge
            }
        }
        
        yield return null;
    }

    private IEnumerator CheckAndMergeSingleTile(int column, int row, System.Action<bool> callback)
    {
        Tile currentTile = gridArray[column, row];
        if (currentTile == null)
        {
            callback(false);
            yield break;
        }

        int currentValue = currentTile.Value;

        // Check all 4 directions: down, left, right, up
        
        // 1. Check tile BELOW (down)
        if (row > 0)
        {
            Tile tileBelow = gridArray[column, row - 1];
            if (tileBelow != null && tileBelow.Value == currentValue)
            {
                yield return StartCoroutine(MergeTwoTiles(column, row, column, row - 1));
                callback(true); // Merge happened
                yield break;
            }
        }

        // 2. Check tile to the LEFT
        if (column > 0)
        {
            Tile tileLeft = gridArray[column - 1, row];
            if (tileLeft != null && tileLeft.Value == currentValue)
            {
                yield return StartCoroutine(MergeTwoTiles(column, row, column - 1, row));
                callback(true); // Merge happened
                yield break;
            }
        }

        // 3. Check tile to the RIGHT
        if (column < columns - 1)
        {
            Tile tileRight = gridArray[column + 1, row];
            if (tileRight != null && tileRight.Value == currentValue)
            {
                yield return StartCoroutine(MergeTwoTiles(column, row, column + 1, row));
                callback(true); // Merge happened
                yield break;
            }
        }

        // 4. Check tile ABOVE (up)
        if (row < rows - 1)
        {
            Tile tileAbove = gridArray[column, row + 1];
            if (tileAbove != null && tileAbove.Value == currentValue)
            {
                yield return StartCoroutine(MergeTwoTiles(column, row, column, row + 1));
                callback(true); // Merge happened
                yield break;
            }
        }

        callback(false); // No merge
    }

    private IEnumerator MergeTwoTiles(int col1, int row1, int col2, int row2)
    {
        Tile tile1 = gridArray[col1, row1];
        Tile tile2 = gridArray[col2, row2];

        if (tile1 == null || tile2 == null)
            yield break;

        // Merge into tile2
        int oldValue = tile1.Value;
        int newValue = oldValue * 2;

        // Add score
        GameManager.Instance.AddScore(newValue);
        
        // Play merge sound based on result value
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTileMerge(newValue);
        
        if (ParticleManager.Instance != null)
            ParticleManager.Instance.PlayTileMergeEffect(tile2.GetComponent<RectTransform>().position, oldValue, newValue);
        
        if (CameraShake.Instance != null)
            CameraShake.Instance.ShakeTileMerge(newValue);
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.TileMerge(newValue);
        
        // Check for achievement (reached 2048)
        if (newValue == 2048)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayAchievement();
            
            if (ParticleManager.Instance != null)
                ParticleManager.Instance.PlayAchievementEffect(tile2.GetComponent<RectTransform>().position);
            
            if (CameraShake.Instance != null)
                CameraShake.Instance.ShakeAchievement();
            
            if (HapticFeedback.Instance != null)
                HapticFeedback.Instance.Achievement();
        }

        // Destroy tile1
        Destroy(tile1.gameObject);
        gridArray[col1, row1] = null;

        // Update tile2
        tile2.UpdateValue(newValue, GetSpriteForValue(newValue));

        // Add a small scale pop effect
        StartCoroutine(PopEffect(tile2.GetComponent<RectTransform>()));

        // ALWAYS drop tiles in BOTH columns after any merge (fixes gravity)
        yield return StartCoroutine(DropTilesInColumn(col1, 0));
        
        // If different columns, also drop tiles in the second column
        if (col1 != col2)
        {
            yield return StartCoroutine(DropTilesInColumn(col2, 0));
        }

        yield return null;
    }

    private IEnumerator PopEffect(RectTransform tileRect)
    {
        if (tileRect == null) yield break;
        
        // Quick scale up and down for merge effect
        Vector3 originalScale = tileRect.localScale;
        Vector3 bigScale = originalScale * 1.3f; // Bigger pop!

        float duration = 0.12f; // Snappier animation
        float elapsed = 0f;

        // Scale up
        while (elapsed < duration && tileRect != null)
        {
            elapsed += Time.deltaTime;
            tileRect.localScale = Vector3.Lerp(originalScale, bigScale, elapsed / duration);
            yield return null;
        }

        if (tileRect == null) yield break;

        elapsed = 0f;
        // Scale back down
        while (elapsed < duration && tileRect != null)
        {
            elapsed += Time.deltaTime;
            tileRect.localScale = Vector3.Lerp(bigScale, originalScale, elapsed / duration);
            yield return null;
        }

        if (tileRect != null)
            tileRect.localScale = originalScale;
    }

    private IEnumerator DropTilesInColumn(int column, int startRow)
    {
        // Process from bottom to top, moving tiles down to fill gaps
        bool moved = true;
        
        // Keep looping until no more moves are possible (handles stacked gaps)
        while (moved)
        {
            moved = false;
            
            for (int row = 1; row < rows; row++) // Start from row 1 (second from bottom)
            {
                if (gridArray[column, row] != null && gridArray[column, row - 1] == null)
                {
                    // There's a tile here and empty space below - drop it
                    Tile tile = gridArray[column, row];
                    int targetRow = row - 1;
                    
                    // Find the lowest empty row
                    while (targetRow > 0 && gridArray[column, targetRow - 1] == null)
                    {
                        targetRow--;
                    }
                    
                    // Move tile
                    gridArray[column, row] = null;
                    gridArray[column, targetRow] = tile;
                    tile.SetGridPosition(column, targetRow);

                    Vector2 targetPosition = GetCellPosition(column, targetRow);
                    
                    // Animate
                    float duration = 0.15f; // Faster drop
                    float elapsed = 0f;
                    RectTransform tileRect = tile.GetComponent<RectTransform>();
                    Vector2 startPosition = tileRect.anchoredPosition;

                    while (elapsed < duration)
                    {
                        elapsed += Time.deltaTime;
                        tileRect.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsed / duration);
                        yield return null;
                    }

                    tileRect.anchoredPosition = targetPosition;
                    moved = true; // We moved something, check again
                }
            }
        }
    }

    private void CheckGameOver()
    {
        // In Candy Crush style, game over occurs when no more moves are possible
        // For now, we'll keep the grid always playable by constantly refilling
        // Can implement a "no moves available" check later if needed
        
        // Check if grid is completely full (should never happen with refill system)
        bool gridFull = true;
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (gridArray[col, row] == null)
                {
                    gridFull = false;
                    break;
                }
            }
            if (!gridFull) break;
        }
        
        // Could add additional check here for "no matching adjacent tiles"
        // But for now, the game continues as long as tiles exist
    }

    public Sprite GetSpriteForValue(int value)
    {
        switch (value)
        {
            case 2: return sprite2;
            case 4: return sprite4;
            case 8: return sprite8;
            case 16: return sprite16;
            case 32: return sprite32;
            case 64: return sprite64;
            case 128: return sprite128;
            case 256: return sprite256;
            case 512: return sprite512;
            case 1024: return sprite1024;
            case 2048: return sprite2048;
            case 4096: return sprite4096;
            case 8192: return sprite8192;
            case 16384: return sprite16384;
            default: return sprite2;
        }
    }

    private void SaveStateForUndo()
    {
        GameState state = new GameState();
        state.gridState = new int[columns, rows];
        
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                state.gridState[col, row] = gridArray[col, row] != null ? gridArray[col, row].Value : 0;
            }
        }

        state.score = GameManager.Instance.uiManager.GetCurrentScore();

        undoStack.Push(state);

        // Limit undo stack size
        if (undoStack.Count > MAX_UNDO_STATES)
        {
            // Remove oldest state
            var tempStack = new Stack<GameState>();
            for (int i = 0; i < MAX_UNDO_STATES; i++)
            {
                tempStack.Push(undoStack.Pop());
            }
            undoStack.Clear();
            while (tempStack.Count > 0)
            {
                undoStack.Push(tempStack.Pop());
            }
        }
    }

    public void Undo()
    {
        if (undoStack.Count == 0 || isDragging || isMerging)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUndo();
        
        if (HapticFeedback.Instance != null)
            HapticFeedback.Instance.ButtonPress();

        GameState state = undoStack.Pop();

        // Clear current grid
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (gridArray[col, row] != null)
                {
                    Destroy(gridArray[col, row].gameObject);
                    gridArray[col, row] = null;
                }
            }
        }

        // Restore grid state - spawn tiles in correct column containers
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (state.gridState[col, row] > 0)
                {
                    // Create tile in the correct column container
                    GameObject tileObj = Instantiate(tilePrefab, columnContainers[col]);
                    Tile tile = tileObj.GetComponent<Tile>();
                    tile.Initialize(state.gridState[col, row], GetSpriteForValue(state.gridState[col, row]));
                    tile.SetGridPosition(col, row);
                    
                    RectTransform tileRect = tileObj.GetComponent<RectTransform>();
                    tileRect.localScale = Vector3.one;
                    tileRect.anchoredPosition = GetCellPosition(col, row);
                    gridArray[col, row] = tile;
                }
            }
        }

        // Restore score
        GameManager.Instance.uiManager.SetScore(state.score);
    }

    public bool CanUndo()
    {
        return undoStack.Count > 0 && !isDragging && !isMerging;
    }

    public int GetHighestTileValue()
    {
        int highest = 0;
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                if (gridArray[col, row] != null && gridArray[col, row].Value > highest)
                {
                    highest = gridArray[col, row].Value;
                }
            }
        }
        return highest;
    }

    public Tile GetCurrentTile()
    {
        return currentTile;
    }

    public float GetColumnXPosition(int column)
    {
        if (column >= 0 && column < columnContainers.Length && columnContainers[column] != null)
        {
            return columnContainers[column].GetComponent<RectTransform>().anchoredPosition.x;
        }
        return 0f;
    }
}

[System.Serializable]
public class GameState
{
    public int[,] gridState;
    public int currentTileValue;
    public int nextTileValue;
    public int score;
}
}
