using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace BallPaintGame
{
    /// <summary>
    /// Hint system that shows the next best move using pathfinding
    /// </summary>
    public class HintSystem : MonoBehaviour
    {
        [Header("References")]
        public GridManager gridManager;
        public BallController ballController;
        
        [Header("Hint Visual")]
        public GameObject hintArrowPrefab; // Optional arrow indicator
        public float hintDisplayDuration = 2f;
        
        [Header("Hint Settings")]
        public int maxHintsPerLevel = 3;
        private int hintsUsed = 0;
        
        private GameObject currentHintVisual;
        
        /// <summary>
        /// Show hint for next move - Moves ball to nearest unpainted tile
        /// </summary>
        public void ShowHint()
        {
            if (hintsUsed >= maxHintsPerLevel)
            {
                return;
            }
            
            hintsUsed++;
            
            // Find nearest unpainted tile
            Vector2Int targetTile = FindNearestUnpaintedTile();
            
            if (targetTile != Vector2Int.zero)
            {
                // Move ball to the unpainted tile
                MoveBallToTile(targetTile);
            }
        }
        
        /// <summary>
        /// Find the nearest unpainted tile from current ball position
        /// </summary>
        private Vector2Int FindNearestUnpaintedTile()
        {
            Vector2Int currentPos = ballController.currentGridPosition;
            List<Vector2Int> unpaintedTiles = gridManager.GetUnpaintedTiles();
            
            if (unpaintedTiles.Count == 0)
                return Vector2Int.zero; // All tiles painted
            
            // Find closest unpainted tile
            Vector2Int closest = unpaintedTiles[0];
            float minDistance = Vector2Int.Distance(currentPos, closest);
            
            foreach (Vector2Int tile in unpaintedTiles)
            {
                float distance = Vector2Int.Distance(currentPos, tile);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = tile;
                }
            }
            
            return closest;
        }
        
        /// <summary>
        /// Move ball to target tile position
        /// </summary>
        private void MoveBallToTile(Vector2Int targetTile)
        {
            if (ballController == null || gridManager == null)
                return;
            
            // Get world position of target tile
            Vector3 worldPos = gridManager.GetWorldPosition(targetTile);
            
            // Move ball transform directly
            ballController.transform.position = worldPos;
            
            // Update ball's grid position
            ballController.currentGridPosition = targetTile;
            
            // Paint the tile with the ball's color
            gridManager.PaintTile(targetTile, ballController.paintColor);
        }
        
        /// <summary>
        /// Find the best next move using BFS pathfinding
        /// </summary>
        private Vector2Int FindBestNextMove()
        {
            Vector2Int currentPos = ballController.currentGridPosition;
            List<Vector2Int> unpaintedTiles = gridManager.GetUnpaintedTiles();
            
            if (unpaintedTiles.Count == 0)
                return Vector2Int.zero; // All tiles painted
            
            // Find closest unpainted tile using BFS
            Vector2Int closestUnpainted = FindClosestUnpaintedTile(currentPos, unpaintedTiles);
            
            // Get path to closest unpainted tile
            List<Vector2Int> path = FindPath(currentPos, closestUnpainted);
            
            if (path != null && path.Count > 1)
            {
                // Return first move in path (next tile)
                return path[1];
            }
            
            // Fallback: check immediate neighbors
            List<Vector2Int> neighbors = gridManager.GetNeighbors(currentPos);
            foreach (Vector2Int neighbor in neighbors)
            {
                if (unpaintedTiles.Contains(neighbor))
                    return neighbor;
            }
            
            return Vector2Int.zero;
        }
        
        /// <summary>
        /// Find closest unpainted tile to current position
        /// </summary>
        private Vector2Int FindClosestUnpaintedTile(Vector2Int start, List<Vector2Int> unpaintedTiles)
        {
            Vector2Int closest = unpaintedTiles[0];
            float minDistance = Vector2Int.Distance(start, closest);
            
            foreach (Vector2Int tile in unpaintedTiles)
            {
                float distance = Vector2Int.Distance(start, tile);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = tile;
                }
            }
            
            return closest;
        }
        
        /// <summary>
        /// Find path between two positions using BFS
        /// </summary>
        private List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
        {
            Queue<Vector2Int> frontier = new Queue<Vector2Int>();
            Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            
            frontier.Enqueue(start);
            cameFrom[start] = start;
            
            while (frontier.Count > 0)
            {
                Vector2Int current = frontier.Dequeue();
                
                if (current == goal)
                {
                    // Reconstruct path
                    return ReconstructPath(cameFrom, start, goal);
                }
                
                // Check neighbors
                List<Vector2Int> neighbors = gridManager.GetNeighbors(current);
                foreach (Vector2Int next in neighbors)
                {
                    if (!cameFrom.ContainsKey(next))
                    {
                        frontier.Enqueue(next);
                        cameFrom[next] = current;
                    }
                }
            }
            
            return null; // No path found
        }
        
        /// <summary>
        /// Reconstruct path from BFS result
        /// </summary>
        private List<Vector2Int> ReconstructPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int start, Vector2Int goal)
        {
            List<Vector2Int> path = new List<Vector2Int>();
            Vector2Int current = goal;
            
            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }
            
            path.Add(start);
            path.Reverse();
            
            return path;
        }
        
        /// <summary>
        /// Display hint visual
        /// </summary>
        private IEnumerator DisplayHint(Vector2Int hintPosition)
        {
            // Clear previous hint
            if (currentHintVisual != null)
                Destroy(currentHintVisual);
            
            // Calculate direction from current position to hint
            Vector2Int currentPos = ballController.currentGridPosition;
            Vector2Int direction = hintPosition - currentPos;
            
            // Create visual hint (optional - arrow or highlight)
            if (hintArrowPrefab != null)
            {
                Vector3 worldPos = gridManager.GetWorldPosition(hintPosition);
                currentHintVisual = Instantiate(hintArrowPrefab, worldPos, Quaternion.identity);
                
                // Rotate arrow to point in direction
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                currentHintVisual.transform.rotation = Quaternion.Euler(0, 0, angle - 90);
            }
            
            // Wait and then remove hint
            yield return new WaitForSeconds(hintDisplayDuration);
            
            if (currentHintVisual != null)
                Destroy(currentHintVisual);
        }
        
        /// <summary>
        /// Get readable direction name
        /// </summary>
        private string GetDirectionName(Vector2Int direction)
        {
            if (direction == Vector2Int.up) return "UP";
            if (direction == Vector2Int.down) return "DOWN";
            if (direction == Vector2Int.left) return "LEFT";
            if (direction == Vector2Int.right) return "RIGHT";
            return "UNKNOWN";
        }
        
        /// <summary>
        /// Reset hints for new level
        /// </summary>
        public void ResetHints()
        {
            hintsUsed = 0;
            
            if (currentHintVisual != null)
                Destroy(currentHintVisual);
        }
        
        /// <summary>
        /// Get remaining hints
        /// </summary>
        public int GetRemainingHints()
        {
            return maxHintsPerLevel - hintsUsed;
        }
    }
}
