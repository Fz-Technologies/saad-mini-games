using UnityEngine;
using System.Collections.Generic;

namespace ColorFill2
{
    /// <summary>
    /// Handles touch/mouse input for drag-to-paint color expansion with undo support
    /// </summary>
    public class InputManager : MonoBehaviour
{
    private Camera mainCamera;
    
    [Header("Drag State")]
    private bool isDragging = false;
    private int selectedColorID = -1;
    private Color selectedColor;
    private GridTile startTile = null;
    private List<GridTile> dragPath = new List<GridTile>(); // Ordered list of painted tiles in this drag
    
    private void Start()
    {
        mainCamera = Camera.main;
    }
    
    private void Update()
    {
        HandleInput();
    }
    
    private void HandleInput()
    {
        // Handle touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    StartDrag(touch.position);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    ContinueDrag(touch.position);
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    EndDrag();
                    break;
            }
        }
        // Handle mouse input (for testing in editor)
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                StartDrag(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                ContinueDrag(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                EndDrag();
            }
        }
    }
    
    private void StartDrag(Vector2 screenPosition)
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPos.z = 0;
        
        // Raycast to find starting tile
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 0.1f);
        
        if (hit.collider != null)
        {
            GridTile tile = hit.collider.GetComponent<GridTile>();
            
            if (tile != null && tile.isFilled)
            {
                // Start dragging this color
                isDragging = true;
                selectedColorID = tile.colorID;
                selectedColor = tile.colorRenderer.color;
                startTile = tile;
                dragPath.Clear();
                
                // Reset melody for new drag sequence
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.ResetMelody();
                }
                
                // Get current paint order BEFORE unpainting
                List<GridTile> existingTiles = GridManager.Instance.GetPaintOrderForColor(selectedColorID);
                
                // When starting from a colored tile, unpaint all tiles that were painted AFTER this one
                // (but not this tile itself or tiles before it)
                GridManager.Instance.UnpaintTilesAfter(tile, selectedColorID);
                
                // Populate dragPath with tiles that remain (up to and including start tile)
                existingTiles = GridManager.Instance.GetPaintOrderForColor(selectedColorID);
                
                // Find where we are in the paint order
                int startIndex = existingTiles.IndexOf(tile);
                
                // Add all tiles from 0 to startIndex (including start tile this time!)
                // This way the startTile is the LAST tile in dragPath, making CanPaintTile work
                for (int i = 0; i <= startIndex; i++)
                {
                    dragPath.Add(existingTiles[i]);
                }
                
                Debug.Log($"Started dragging color {selectedColorID} from ({tile.gridX}, {tile.gridY}), dragPath has {dragPath.Count} tiles including start");
            }
        }
    }
    
    private void ContinueDrag(Vector2 screenPosition)
    {
        if (!isDragging) return;
        
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPos.z = 0;
        
        // Raycast to find tile under finger
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 0.1f);
        
        if (hit.collider != null)
        {
            GridTile tile = hit.collider.GetComponent<GridTile>();
            
            if (tile != null)
            {
                // Check if dragPath has any items before accessing
                if (dragPath.Count == 0)
                    return;
                
                // Check if we're dragging backwards (undo)
                if (dragPath.Contains(tile) && tile != dragPath[dragPath.Count - 1])
                {
                    // Undo tiles until we reach this tile
                    UndoToTile(tile);
                }
                // Check if we can paint forward (not the current last tile)
                else if (tile != dragPath[dragPath.Count - 1] && CanPaintTile(tile))
                {
                    // Paint this tile (even if already filled with same color - allows passing through)
                    if (!tile.isObstacle)
                    {
                        // Only add to path if it's NOT already filled
                        if (!tile.isFilled)
                        {
                            GridManager.Instance.PaintTile(tile, selectedColor, selectedColorID);
                            dragPath.Add(tile);
                            
                            Debug.Log($"Painted tile at ({tile.gridX}, {tile.gridY})");
                        }
                        else if (tile.colorID == selectedColorID)
                        {
                            // Passing through same color - just add to path without repainting
                            dragPath.Add(tile);
                            Debug.Log($"Passed through tile at ({tile.gridX}, {tile.gridY})");
                        }
                    }
                }
            }
        }
    }
    
    private void EndDrag()
    {
        if (isDragging)
        {
            Debug.Log($"Ended drag, final path length: {dragPath.Count} tiles");
            
            isDragging = false;
            selectedColorID = -1;
            startTile = null;
            dragPath.Clear();
            
            // Check win condition after drag completes with a small delay
            LeanTween.delayedCall(0.2f, () => {
                if (GridManager.Instance != null)
                {
                    GridManager.Instance.CheckWinCondition();
                }
            });
        }
    }
    
    private bool CanPaintTile(GridTile tile)
    {
        // Cannot paint obstacles
        if (tile.isObstacle) return false;
        
        // Cannot paint tiles of OTHER colors
        if (tile.isFilled && tile.colorID != selectedColorID) return false;
        
        // CAN paint empty tiles or tiles of the SAME color (allows passing through)
        
        // Must be adjacent to the LAST tile in the drag path (prevents diagonal jumps)
        GridTile lastTile = dragPath.Count > 0 ? dragPath[dragPath.Count - 1] : startTile;
        
        return IsAdjacent(tile, lastTile);
    }
    
    private bool IsAdjacent(GridTile tile1, GridTile tile2)
    {
        if (tile1 == null || tile2 == null) return false;
        
        int dx = Mathf.Abs(tile1.gridX - tile2.gridX);
        int dy = Mathf.Abs(tile1.gridY - tile2.gridY);
        
        return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
    }
    
    private bool IsAdjacentToColor(GridTile tile, int colorID)
    {
        // Check if tile is adjacent to any tile with the given colorID
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            int nx = tile.gridX + dir.x;
            int ny = tile.gridY + dir.y;
            
            GridTile neighbor = GridManager.Instance.GetTile(nx, ny);
            
            if (neighbor != null && neighbor.isFilled && neighbor.colorID == colorID)
            {
                return true;
            }
        }
        
        return false;
    }
    
    private void UndoToTile(GridTile targetTile)
    {
        // Find the index of target tile in drag path
        int targetIndex = dragPath.IndexOf(targetTile);
        
        if (targetIndex == -1) return;
        
        // Unpaint all tiles after this one
        for (int i = dragPath.Count - 1; i > targetIndex; i--)
        {
            GridTile tileToUnpaint = dragPath[i];
            GridManager.Instance.UnpaintTile(tileToUnpaint, selectedColorID);
            dragPath.RemoveAt(i);
            
            Debug.Log($"Unpainted tile at ({tileToUnpaint.gridX}, {tileToUnpaint.gridY})");
        }
    }
    
    private void UndoAllTiles()
    {
        // Unpaint all tiles in the drag path
        for (int i = dragPath.Count - 1; i >= 0; i--)
        {
            GridTile tileToUnpaint = dragPath[i];
            GridManager.Instance.UnpaintTile(tileToUnpaint, selectedColorID);
            
            Debug.Log($"Unpainted tile at ({tileToUnpaint.gridX}, {tileToUnpaint.gridY})");
        }
        dragPath.Clear();
    }
    }
}
