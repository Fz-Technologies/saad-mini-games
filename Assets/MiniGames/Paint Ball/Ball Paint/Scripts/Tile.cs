using UnityEngine;
using UnityEngine.UI;

namespace BallPaintGame
{
    /// <summary>
    /// Individual tile in the maze grid - tracks painted state and color
    /// </summary>
    public class Tile : MonoBehaviour
    {
        [Header("References")]
        public Image tileImage;
        public GameObject obstacleIndicator; // Optional visual for obstacles
        
        [Header("Tile Properties")]
        public Vector2Int gridPosition;
        public bool isObstacle = false;
        public bool isPainted = false;
        public bool isStartingTile = false;
        
        [Header("Colors")]
        public Color unpaintedColor = new Color(1f, 1f, 1f, 1f); // White
        public Color paintedColor = Color.red; // Will be set randomly
        public Color obstacleColor = new Color(0.2f, 0.2f, 0.2f, 1f); // Dark gray
        
        private GridManager gridManager;
        
        public void Initialize(Vector2Int position, bool obstacle, GridManager manager)
        {
            gridPosition = position;
            isObstacle = obstacle;
            gridManager = manager;
            
            if (tileImage == null)
                tileImage = GetComponent<Image>();
            
            UpdateVisual();
        }
        
        /// <summary>
        /// Paint this tile with the specified color
        /// </summary>
        public void Paint(Color color)
        {
            if (isObstacle || isPainted) return;
            
            isPainted = true;
            paintedColor = color;
            UpdateVisual();
            
            // Notify grid manager
            if (gridManager != null)
                gridManager.OnTilePainted(this);
        }
        
        /// <summary>
        /// Mark as starting tile and paint it
        /// </summary>
        public void SetAsStartingTile(Color color)
        {
            isStartingTile = true;
            isPainted = true;
            paintedColor = color;
            UpdateVisual();
            
            // Notify grid manager that this tile is painted
            if (gridManager != null)
                gridManager.OnTilePainted(this);
        }
        
        /// <summary>
        /// Update tile visual based on state
        /// </summary>
        public void UpdateVisual()
        {
            if (tileImage == null) return;
            
            if (isObstacle)
            {
                tileImage.color = obstacleColor;
                if (obstacleIndicator != null)
                    obstacleIndicator.SetActive(true);
            }
            else if (isPainted)
            {
                tileImage.color = paintedColor;
                if (obstacleIndicator != null)
                    obstacleIndicator.SetActive(false);
            }
            else
            {
                tileImage.color = unpaintedColor;
                if (obstacleIndicator != null)
                    obstacleIndicator.SetActive(false);
            }
        }
        
        /// <summary>
        /// Reset tile to unpainted state
        /// </summary>
        public void ResetTile()
        {
            if (!isStartingTile)
            {
                isPainted = false;
                UpdateVisual();
            }
        }
        
        /// <summary>
        /// Check if ball can move to this tile
        /// </summary>
        public bool IsWalkable()
        {
            return !isObstacle;
        }
    }
}
