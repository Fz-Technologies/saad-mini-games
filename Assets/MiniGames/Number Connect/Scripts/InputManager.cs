using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;


namespace NumberConnectGame
{
public class InputManager : MonoBehaviour
{
    [Header("Visual Feedback")]
    public LineRenderer selectionLineRenderer; // Line showing connection between tiles
    public float selectedTileScale = 1.2f; // How much bigger selected tiles get
    
    [Header("References")]
    public GridManager gridManager;
    public Camera uiCamera; // For raycast detection

    private bool inputEnabled = true;
    private bool isDragging = false;
    private Tile lastProcessedTile = null;
    private List<RectTransform> scaledTiles = new List<RectTransform>(); // Track scaled tiles

    private void Update()
    {
        if (!inputEnabled || GameManager.Instance.IsGameOver())
            return;

        HandleInput();
    }

    private void HandleInput()
    {
        // Mouse/Touch input for drag-to-connect
        if (Input.GetMouseButtonDown(0))
        {
            OnTouchStart(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            OnTouchDrag(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            OnTouchEnd(Input.mousePosition);
        }
    }

    private void OnTouchStart(Vector2 screenPosition)
    {
        // Always clean up previous state first
        CleanupDragState();
        
        if (IsPointerOverButton(screenPosition))
        {
            return;
        }

        // Detect which tile was touched
        Tile tile = GetTileAtScreenPosition(screenPosition);
        
        if (tile != null)
        {
            isDragging = true;
            lastProcessedTile = tile;
            gridManager.StartDragSelection(tile);
            
            // Scale up the tile
            ScaleTile(tile.GetComponent<RectTransform>(), selectedTileScale);
            
            // Initialize line renderer
            if (selectionLineRenderer != null)
            {
                selectionLineRenderer.positionCount = 0;
                selectionLineRenderer.enabled = true;
                UpdateSelectionLine();
            }
            
            // Play selection sound
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayTileSelect();
            
            // Play haptic feedback
            if (HapticFeedback.Instance != null)
                HapticFeedback.Instance.TileDrop();
        }
    }

    private void OnTouchDrag(Vector2 screenPosition)
    {
        if (!isDragging)
            return;

        // Continuously check for tile under finger
        Tile tileUnderFinger = GetTileAtScreenPosition(screenPosition);
        
        // If we found a tile and it's different from the last processed tile
        if (tileUnderFinger != null && tileUnderFinger != lastProcessedTile)
        {
            bool tileAdded = gridManager.DragOverTile(tileUnderFinger);
            
            if (tileAdded)
            {
                lastProcessedTile = tileUnderFinger;
                
                // Scale up the newly selected tile
                ScaleTile(tileUnderFinger.GetComponent<RectTransform>(), selectedTileScale);
                
                // Update line renderer
                UpdateSelectionLine();
                
                // Play tile add sound
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayTileAdd();
                
                // Play haptic feedback
                if (HapticFeedback.Instance != null)
                    HapticFeedback.Instance.TileDrop();
            }
        }
    }

    private void OnTouchEnd(Vector2 screenPosition)
    {
        if (!isDragging)
            return;
        
        gridManager.EndDragSelection();
        
        // Clean up
        CleanupDragState();
    }
    
    private void CleanupDragState()
    {
        isDragging = false;
        lastProcessedTile = null;
        
        // Reset all scaled tiles
        ResetAllScaledTiles();
        
        // Hide line renderer
        if (selectionLineRenderer != null)
        {
            selectionLineRenderer.enabled = false;
            selectionLineRenderer.positionCount = 0;
        }
    }
    
    private void ScaleTile(RectTransform tileRect, float scale)
    {
        if (tileRect == null) return;
        
        tileRect.localScale = Vector3.one * scale;
        
        if (!scaledTiles.Contains(tileRect))
        {
            scaledTiles.Add(tileRect);
        }
    }
    
    private void ResetAllScaledTiles()
    {
        foreach (RectTransform tileRect in scaledTiles)
        {
            if (tileRect != null)
            {
                tileRect.localScale = Vector3.one;
            }
        }
        scaledTiles.Clear();
    }
    
    private void UpdateSelectionLine()
    {
        if (selectionLineRenderer == null) return;
        
        List<Tile> selectedTiles = gridManager.GetSelectedTiles();
        if (selectedTiles == null || selectedTiles.Count == 0)
        {
            selectionLineRenderer.positionCount = 0;
            return;
        }
        
        selectionLineRenderer.positionCount = selectedTiles.Count;
        
        for (int i = 0; i < selectedTiles.Count; i++)
        {
            if (selectedTiles[i] != null)
            {
                Vector3 worldPos = selectedTiles[i].transform.position;
                selectionLineRenderer.SetPosition(i, worldPos);
            }
        }
    }

    private Tile GetTileAtScreenPosition(Vector2 screenPosition)
    {
        // Use EventSystem raycast to find tiles
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPosition;
        
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        // Find the first tile in the results
        foreach (RaycastResult result in results)
        {
            // Try to get Tile component directly
            Tile tile = result.gameObject.GetComponent<Tile>();
            if (tile != null)
            {
                return tile;
            }
            
            // Try to get Tile component from parent (in case we hit a child object)
            tile = result.gameObject.GetComponentInParent<Tile>();
            if (tile != null)
            {
                return tile;
            }
        }

        return null;
    }

    private bool IsPointerOverButton(Vector2 screenPosition)
    {
        // Check if touching UI buttons
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPosition;
        
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            // Check if it's a button
            if (result.gameObject.GetComponent<Button>() != null)
            {
                return true;
            }
        }

        return false;
    }

    public void EnableInput()
    {
        inputEnabled = true;
    }

    public void DisableInput()
    {
        inputEnabled = false;
        CleanupDragState();
    }
}
}
