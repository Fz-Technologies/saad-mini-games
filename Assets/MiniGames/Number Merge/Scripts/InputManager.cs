using UnityEngine;
using UnityEngine.EventSystems;


namespace NumberMergeGame
{
public class InputManager : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public Transform columnIndicator; // Optional visual indicator

    [Header("Settings")]
    public float holdThreshold = 0.2f; // Time to hold before showing column selection
    public float dragSpeed = 1.5f; // How responsive the drag is

    private bool inputEnabled = true;
    private bool isHolding = false;
    private bool isDragging = false;
    private float holdTimer = 0f;
    private int selectedColumn = -1;
    private Vector2 touchStartPosition;
    private RectTransform currentTileRect;

    private void Update()
    {
        if (!inputEnabled || GameManager.Instance.IsGameOver())
            return;

        HandleInput();
    }

    private void HandleInput()
    {
        // Mouse/Touch input
        if (Input.GetMouseButtonDown(0))
        {
            OnTouchStart(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0))
        {
            OnTouchHold(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            OnTouchEnd(Input.mousePosition);
        }
    }

    private void OnTouchStart(Vector2 screenPosition)
    {
        if (IsPointerOverUI(screenPosition))
            return;

        touchStartPosition = screenPosition;
        holdTimer = 0f;
        isHolding = false;
        isDragging = false;
        
        // Get reference to current tile for dragging
        if (gridManager != null)
        {
            var currentTile = gridManager.GetCurrentTile();
            if (currentTile != null)
            {
                currentTileRect = currentTile.GetComponent<RectTransform>();
                // Enable trail when starting to touch
                currentTile.EnableTrail();
            }
        }
    }

    private void OnTouchHold(Vector2 screenPosition)
    {
        holdTimer += Time.deltaTime;

        if (holdTimer >= holdThreshold && !isHolding)
        {
            isHolding = true;
            isDragging = true;
        }

        if (isDragging && currentTileRect != null)
        {
            // Move the current tile horizontally based on drag
            int column = GetColumnFromScreenPosition(screenPosition);
            
            if (column >= 0 && column < gridManager.columns)
            {
                selectedColumn = column;
                
                // Get target X position for this column
                float targetX = gridManager.GetColumnXPosition(column);
                
                // Smoothly move tile to target column
                Vector2 currentPos = currentTileRect.anchoredPosition;
                float newX = Mathf.Lerp(currentPos.x, targetX, dragSpeed * Time.deltaTime * 10f);
                currentTileRect.anchoredPosition = new Vector2(newX, currentPos.y);
                
                // GAME JUICE: Only camera shake during drag (no particles)
                if (CameraShake.Instance != null && Random.value < 0.05f)
                    CameraShake.Instance.ShakeTileDrag();
                
                // Show indicator if available
                if (columnIndicator != null)
                {
                    columnIndicator.gameObject.SetActive(true);
                    Vector2 indicatorPos = new Vector2(targetX, currentPos.y + 150f);
                    columnIndicator.GetComponent<RectTransform>().anchoredPosition = indicatorPos;
                }
            }
        }
    }

    private void OnTouchEnd(Vector2 screenPosition)
    {
        if (IsPointerOverUI(screenPosition))
            return;

        int column;
        
        if (isDragging && selectedColumn >= 0)
        {
            // Use the column we were dragging over
            column = selectedColumn;
        }
        else
        {
            // Quick tap - detect column at touch position
            column = GetColumnFromScreenPosition(screenPosition);
        }

        if (gridManager == null)
        {
            Debug.LogError("GridManager is null!");
            return;
        }

        // Keep trail enabled - GridManager will disable it after tile lands
        // This allows trail to be visible during the entire drop animation

        if (column >= 0 && column < gridManager.columns)
        {
            gridManager.DropTileInColumn(column);
        }

        // Hide column indicator
        if (columnIndicator != null)
            columnIndicator.gameObject.SetActive(false);

        isHolding = false;
        isDragging = false;
        holdTimer = 0f;
        selectedColumn = -1;
        currentTileRect = null;
    }

    private void ShowColumnSelection(Vector2 screenPosition)
    {
        // Removed - now handled in OnTouchHold
    }

    private void UpdateColumnSelection(Vector2 screenPosition)
    {
        // Removed - now handled in OnTouchHold
    }

    private int GetColumnFromScreenPosition(Vector2 screenPosition)
    {
        RectTransform gridAreaRect = gridManager.GetComponent<RectTransform>();
        if (gridAreaRect == null)
        {
            Debug.LogError("GridArea RectTransform is null!");
            return -1;
        }

        // Find the canvas and get the appropriate camera
        Canvas canvas = gridAreaRect.GetComponentInParent<Canvas>();
        Camera cam = null;
        
        if (canvas != null)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                cam = null;
            }
            else
            {
                cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
            }
        }

        // Convert screen position to local position in grid
        bool success = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridAreaRect,
            screenPosition,
            cam,
            out Vector2 localPoint
        );

        if (!success)
        {
            Debug.LogError("Failed to convert screen point to local point");
            return -1;
        }

        // The columns are positioned at: -240, -120, 0, 120, 240 (spacing of 120)
        float[] columnPositions = { -240f, -120f, 0f, 120f, 240f };
        float detectionRange = 60f; // Half of 120 spacing
        
        for (int i = 0; i < columnPositions.Length; i++)
        {
            if (localPoint.x >= columnPositions[i] - detectionRange && 
                localPoint.x <= columnPositions[i] + detectionRange)
            {
                return i;
            }
        }

        // Return closest column if outside exact range
        if (localPoint.x < -240f)
            return 0;
        if (localPoint.x > 240f)
            return 4;

        return -1;
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        // Check if touching UI elements (buttons, etc.)
        if (EventSystem.current == null)
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPosition;
        
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            // Ignore if it's the grid area itself
            if (gridManager != null && 
                (result.gameObject.GetComponent<GridManager>() != null ||
                result.gameObject.transform.IsChildOf(gridManager.transform)))
            {
                continue;
            }

            // Check if it's a button or other UI element
            if (result.gameObject.GetComponent<UnityEngine.UI.Button>() != null)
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
        if (columnIndicator != null)
            columnIndicator.gameObject.SetActive(false);
    }
}
}
