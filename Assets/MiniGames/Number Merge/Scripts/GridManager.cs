using UnityEngine;
using System.Collections;
using System.Collections.Generic;


namespace NumberMergeGame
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
    private bool isDropping = false;

    private Stack<GameState> undoStack = new Stack<GameState>();
    private const int MAX_UNDO_STATES = 10;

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
        // Use simple vertical stacking within each column
        // Row 0 is at bottom, row increases going up
        // Column height is 958.67, pivot is at center (0.5, 0.5)
        // So we need to offset down by half the height
        float columnHeight = 958.67f;
        float bottomOffset = -columnHeight / 2f; // Start from bottom
        float tileHeight = 140f; // Approximate tile height
        float yPos = bottomOffset + (row * tileHeight) + (tileHeight / 2f); // Position from bottom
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
    }

    public void SpawnNextTile()
    {
        if (currentTile != null)
            Destroy(currentTile.gameObject);

        if (nextTile != null)
        {
            currentTile = nextTile;
            currentTile.transform.SetParent(currentTilePosition);
            currentTile.transform.localPosition = Vector3.zero;
            currentTile.transform.localScale = Vector3.one;
        }
        else
        {
            int value = GameManager.Instance.GetRandomTileValue();
            currentTile = CreateTile(value, currentTilePosition);
        }

        // Create next tile
        int nextValue = GameManager.Instance.GetRandomTileValue();
        nextTile = CreateTile(nextValue, nextTilePosition);
        nextTile.transform.localPosition = Vector3.zero;
        nextTile.transform.localScale = Vector3.one * 0.8f; // Slightly smaller

        GameManager.Instance.uiManager.UpdateNextTile(nextValue);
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
        
        // GAME JUICE: Drop effects (no particles, just sound/shake/haptic)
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
        
        // GAME JUICE: Merge effects
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTileMerge();
        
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
        // Check if all columns are filled to row 7 (index 6)
        int fullColumns = 0;
        for (int col = 0; col < columns; col++)
        {
            if (gridArray[col, rows - 1] != null)
            {
                fullColumns++;
            }
        }

        if (fullColumns >= columns)
        {
            GameManager.Instance.GameOver();
        }
    }

    public Sprite GetSpriteForValue(int value)
    {
        Sprite result = null;
        
        switch (value)
        {
            case 2: result = sprite2; break;
            case 4: result = sprite4; break;
            case 8: result = sprite8; break;
            case 16: result = sprite16; break;
            case 32: result = sprite32; break;
            case 64: result = sprite64; break;
            case 128: result = sprite128; break;
            case 256: result = sprite256; break;
            case 512: result = sprite512; break;
            case 1024: result = sprite1024; break;
            case 2048: result = sprite2048; break;
            case 4096: result = sprite4096; break;
            case 8192: result = sprite8192; break;
            case 16384: result = sprite16384; break;
            default:
                // For values beyond 16384, return the highest sprite we have
                // This prevents crashes when tiles exceed expected maximum
                result = sprite16384;
                break;
        }
        
        // Safety check - if sprite is null OR if we're using fallback for high values
        if (result == null)
        {
            // Ultimate fallback to prevent crash
            result = sprite2 != null ? sprite2 : null;
        }
        
        return result;
    }

    private void SaveStateForUndo()
    {
        // Don't save if currentTile is null (already been placed)
        if (currentTile == null || nextTile == null)
            return;
            
        GameState state = new GameState();
        state.gridState = new int[columns, rows];
        
        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                state.gridState[col, row] = gridArray[col, row] != null ? gridArray[col, row].Value : 0;
            }
        }

        state.currentTileValue = currentTile.Value;
        state.nextTileValue = nextTile.Value;
        state.score = GameManager.Instance.uiManager.GetCurrentScore();

        undoStack.Push(state);

        // Limit undo stack size to 1 (only store last move)
        if (undoStack.Count > 1)
        {
            // Keep only the most recent state
            GameState mostRecent = undoStack.Pop();
            undoStack.Clear();
            undoStack.Push(mostRecent);
        }
    }

    public void Undo()
    {
        if (undoStack.Count == 0 || isDropping)
            return;

        // Play undo sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUndo();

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

        // Restore current and next tiles
        if (currentTile != null)
            Destroy(currentTile.gameObject);
        if (nextTile != null)
            Destroy(nextTile.gameObject);

        currentTile = CreateTile(state.currentTileValue, currentTilePosition);
        currentTile.transform.localPosition = Vector3.zero;
        currentTile.transform.localScale = Vector3.one;

        nextTile = CreateTile(state.nextTileValue, nextTilePosition);
        nextTile.transform.localPosition = Vector3.zero;
        nextTile.transform.localScale = Vector3.one * 0.8f;

        // Restore score
        GameManager.Instance.uiManager.SetScore(state.score);
        GameManager.Instance.uiManager.UpdateNextTile(state.nextTileValue);
    }

    public bool CanUndo()
    {
        return undoStack.Count > 0 && !isDropping;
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
