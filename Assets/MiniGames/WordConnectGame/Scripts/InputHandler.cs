namespace MiniGame_WordConnect
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SelectionTrail selectionTrail;

        private List<TileView> selectedTiles = new List<TileView>();
        private bool isDragging = false;
        private Camera mainCamera;
        private Mouse mouse;
        private Touchscreen touchscreen;
        private bool wasPressed = false;
        private TileView lastHoveredTile = null;
        
        // Optimization: Cache for faster lookups
        private Vector2 lastInputPosition;
        private float inputSmoothingThreshold = 0.01f; // Minimum movement to process

        void Start()
        {
            mainCamera = Camera.main;
            mouse = Mouse.current;
            touchscreen = Touchscreen.current;
            
            if (selectionTrail == null)
            {
                selectionTrail = gameObject.AddComponent<SelectionTrail>();
            }
            
            // Set target frame rate for mobile
            Application.targetFrameRate = 60;
        }

        void Update()
        {
            HandleInput();
        }

        private void HandleInput()
        {
            bool isPressed = false;
            Vector2 inputPosition = Vector2.zero;

            // Check for touch input first (mobile)
            if (touchscreen != null && touchscreen.primaryTouch.press.isPressed)
            {
                isPressed = true;
                inputPosition = touchscreen.primaryTouch.position.ReadValue();
            }
            // Fall back to mouse input (PC)
            else if (mouse != null && mouse.leftButton.isPressed)
            {
                isPressed = true;
                inputPosition = mouse.position.ReadValue();
            }

            // Mouse/Touch Down
            if (isPressed && !wasPressed)
            {
                StartSelection(inputPosition);
            }

            // Mouse/Touch Drag
            if (isPressed && isDragging)
            {
                ContinueSelection(inputPosition);
            }

            // Mouse/Touch Up
            if (!isPressed && wasPressed && isDragging)
            {
                EndSelection();
            }

            wasPressed = isPressed;
        }

        private void StartSelection(Vector2 inputPosition)
        {
            isDragging = true;
            selectedTiles.Clear();
            lastHoveredTile = null;
            lastInputPosition = inputPosition;

            TileView tile = GetTileAtPosition(inputPosition);
            if (tile != null)
            {
                selectedTiles.Add(tile);
                lastHoveredTile = tile;
                gridManager.HighlightTiles(selectedTiles, true);
                
                // Play tile select sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayTileSelect();
                }
                
                if (selectionTrail != null)
                {
                    selectionTrail.UpdateTrail(selectedTiles);
                }
            }
        }

        private void ContinueSelection(Vector2 inputPosition)
        {
            // Skip if input hasn't moved enough (reduces unnecessary raycasts)
            if (Vector2.Distance(inputPosition, lastInputPosition) < inputSmoothingThreshold)
                return;
                
            lastInputPosition = inputPosition;
            
            TileView tile = GetTileAtPosition(inputPosition);
            
            // Only process if we're hovering over a different tile than last frame
            if (tile != null && tile != lastHoveredTile && !selectedTiles.Contains(tile))
            {
                // Check if tile is adjacent to the last selected tile
                if (selectedTiles.Count > 0)
                {
                    TileView lastTile = selectedTiles[selectedTiles.Count - 1];
                    if (IsAdjacent(lastTile, tile))
                    {
                        selectedTiles.Add(tile);
                        lastHoveredTile = tile;
                        gridManager.HighlightTiles(selectedTiles, true);
                        
                        // Play tile select sound
                        if (AudioManager.Instance != null)
                        {
                            AudioManager.Instance.PlayTileSelect();
                        }
                        
                        if (selectionTrail != null)
                        {
                            selectionTrail.UpdateTrail(selectedTiles);
                        }
                    }
                }
            }
        }

        private void EndSelection()
        {
            isDragging = false;
            lastHoveredTile = null;

            if (selectedTiles.Count > 0)
            {
                string word = GetWordFromTiles(selectedTiles);
                gameManager.OnWordSubmitted(word, new List<TileView>(selectedTiles));
            }

            // Clear selection
            gridManager.HighlightTiles(selectedTiles, false);
            selectedTiles.Clear();
            
            if (selectionTrail != null)
            {
                selectionTrail.ClearTrail();
            }
        }

        private TileView GetTileAtPosition(Vector2 screenPosition)
        {
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0));
            worldPos.z = 0;

            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
            
            if (hit.collider != null)
            {
                return hit.collider.GetComponent<TileView>();
            }

            return null;
        }

        private bool IsAdjacent(TileView tile1, TileView tile2)
        {
            int rowDiff = Mathf.Abs(tile1.Row - tile2.Row);
            int colDiff = Mathf.Abs(tile1.Col - tile2.Col);

            // Adjacent includes all 8 directions (including diagonals)
            return rowDiff <= 1 && colDiff <= 1 && (rowDiff + colDiff > 0);
        }

        private string GetWordFromTiles(List<TileView> tiles)
        {
            string word = "";
            foreach (TileView tile in tiles)
            {
                word += tile.Letter;
            }
            return word;
        }
    }
}
