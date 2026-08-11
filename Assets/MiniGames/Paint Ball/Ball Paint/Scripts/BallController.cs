using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BallPaintGame
{
    /// <summary>
    /// Controls ball movement via touch/swipe input
    /// </summary>
    public class BallController : MonoBehaviour
    {
        [Header("References")]
        public Transform ballTransform;
        public SpriteRenderer ballRenderer; // For Sprite-based balls
        public UnityEngine.UI.Image ballImage; // For UI-based balls
        public TrailRenderer trailRenderer; // Legacy 3D trail (not recommended for UI)
        public UITrailEffect uiTrail; // New UI trail system
        public PaintDropletEffect dropletEffect; // Paint droplet particles
        
        [Header("Movement Settings")]
        public float moveSpeed = 25f; // Increased from 10f
        public float swipeThreshold = 50f;
        
        [Header("Animation Settings")]
        public float squashAmount = 0.3f; // How much to squash (0-1)
        public float stretchAmount = 0.2f; // How much to stretch (0-1)
        public AnimationCurve movementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("Trail Settings")]
        public float trailWidth = 0.5f;
        public float trailTime = 0.5f;
        public bool enableTrail = true;
        
        [Header("Current State")]
        public Vector2Int currentGridPosition;
        public Color paintColor;
        
        private GridManager gridManager;
        private bool isMoving = false;
        private Vector2 touchStartPos;
        private Vector2 touchEndPos;
        private bool canMove = true;
        
        public void Initialize(Vector2Int startPosition, Color color, GridManager manager)
        {
            currentGridPosition = startPosition;
            paintColor = color;
            gridManager = manager;
            
            // Enable movement for new level
            canMove = true;
            isMoving = false;
            
            // DON'T change ball color - keep it white
            // The trail will show the paint color instead
            
            // Setup trail renderer with paint color
            SetupTrail(color);
            
            // Position ball at starting tile - will be updated after grid layout
            UpdatePosition();
        }
        
        /// <summary>
        /// Setup trail renderer with ball color
        /// </summary>
        private void SetupTrail(Color color)
        {
            // Setup droplet effect
            if (dropletEffect != null)
            {
                dropletEffect.SetColor(color);
                dropletEffect.SetEnabled(enableTrail);
            }
            
            // Try UI trail first (recommended for Canvas)
            if (uiTrail != null)
            {
                uiTrail.SetTrailColor(color);
                uiTrail.SetEnabled(enableTrail);
                uiTrail.ClearTrail();
            }
            // Fallback to 3D TrailRenderer (may not work well with UI Canvas)
            else if (trailRenderer != null && enableTrail)
            {
                trailRenderer.enabled = true;
                trailRenderer.time = trailTime;
                trailRenderer.startWidth = trailWidth;
                trailRenderer.endWidth = 0.1f;
                
                // Create gradient from opaque to transparent
                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new GradientColorKey[] { 
                        new GradientColorKey(color, 0f), 
                        new GradientColorKey(color, 1f) 
                    },
                    new GradientAlphaKey[] { 
                        new GradientAlphaKey(0.8f, 0f), 
                        new GradientAlphaKey(0f, 1f) 
                    }
                );
                trailRenderer.colorGradient = gradient;
                
                // Clear any existing trail
                trailRenderer.Clear();
            }
        }
        
        private void Update()
        {
            if (!canMove || isMoving) return;
            
            HandleInput();
        }
        
        /// <summary>
        /// Handle touch/swipe input
        /// </summary>
        private void HandleInput()
        {
            // Touch/Mouse input
            if (Input.GetMouseButtonDown(0))
            {
                touchStartPos = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                touchEndPos = Input.mousePosition;
                DetectSwipe();
            }
            
            // Keyboard input for testing (arrow keys and WASD)
            // Grid coordinates: Y increases downward (row 0 = top)
            // Visual: Up arrow should move UP on screen (decrease grid Y)
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                TryMove(Vector2Int.down); // Up key = move up visually (decrease grid Y)
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                TryMove(Vector2Int.up); // Down key = move down visually (increase grid Y)
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                TryMove(Vector2Int.left); // Left key = move left
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                TryMove(Vector2Int.right); // Right key = move right
        }
        
        /// <summary>
        /// Detect swipe direction
        /// FIXED: Corrected screen-to-grid mapping
        /// Screen space: swipe up = +Y, swipe down = -Y
        /// Grid space: row 0 is top, row N is bottom (Y increases downward)
        /// Visual space: up on screen = decrease grid Y, down on screen = increase grid Y
        /// BUT Unity's UI coordinates have Y increasing upward, matching screen swipes!
        /// </summary>
        private void DetectSwipe()
        {
            Vector2 swipeDelta = touchEndPos - touchStartPos;
            
            if (swipeDelta.magnitude < swipeThreshold)
                return; // Too short to be a swipe
            
            // Determine direction
            if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
            {
                // Horizontal swipe
                if (swipeDelta.x > 0)
                    TryMove(Vector2Int.right); // Swipe right = move right
                else
                    TryMove(Vector2Int.left); // Swipe left = move left
            }
            else
            {
                // Vertical swipe
                // Screen: swipe UP = positive delta Y
                // Visual: should move UP on screen
                // Grid: UP on screen = negative Y (because grid row 0 is at top)
                // So we INVERT: positive screen swipe = Vector2Int.down (which moves UP visually)
                if (swipeDelta.y > 0)
                    TryMove(Vector2Int.down); // Swipe up on screen = move up visually (decrease grid Y)
                else
                    TryMove(Vector2Int.up); // Swipe down on screen = move down visually (increase grid Y)
            }
        }
        
        /// <summary>
        /// Try to move ball in specified direction - slides until hitting obstacle or edge
        /// </summary>
        public void TryMove(Vector2Int direction)
        {
            if (isMoving || !canMove) return;
            
            // Find the final position by sliding in the direction
            Vector2Int finalPosition = FindFinalPosition(direction);
            
            // Check if we actually moved
            if (finalPosition == currentGridPosition)
            {
                // Can't move - play bounce animation
                StartCoroutine(BounceAnimation());
                return;
            }
            
            // Move to final position
            StartCoroutine(SlideToPosition(finalPosition, direction));
        }
        
        /// <summary>
        /// Find the final position after sliding in a direction
        /// </summary>
        private Vector2Int FindFinalPosition(Vector2Int direction)
        {
            Vector2Int testPosition = currentGridPosition;
            Vector2Int lastValidPosition = currentGridPosition;
            
            // Keep sliding in the direction until we hit an obstacle or edge
            while (true)
            {
                testPosition += direction;
                
                // Check if this position is valid
                if (gridManager.CanMoveTo(testPosition))
                {
                    lastValidPosition = testPosition;
                }
                else
                {
                    // Hit obstacle or edge - return last valid position
                    break;
                }
            }
            
            return lastValidPosition;
        }
        
        /// <summary>
        /// Slide ball to final position with smooth animation and squash/stretch
        /// </summary>
        private IEnumerator SlideToPosition(Vector2Int finalPosition, Vector2Int direction)
        {
            isMoving = true;
            
            Vector2Int startPosition = currentGridPosition;
            Vector3 originalScale = ballTransform.localScale;
            
            // Calculate all positions to paint along the path
            List<Vector2Int> pathPositions = new List<Vector2Int>();
            Vector2Int pos = startPosition;
            
            while (pos != finalPosition)
            {
                pos += direction;
                pathPositions.Add(pos);
            }
            
            // Calculate total distance for speed calculation
            int totalSteps = pathPositions.Count;
            float stepDuration = 0.08f; // Faster: 0.08s per tile (was 0.15s)
            
            // Stretch ball in movement direction at start
            yield return StartCoroutine(StretchAnimation(direction, originalScale));
            
            // Animate sliding through each tile
            foreach (Vector2Int tilePos in pathPositions)
            {
                currentGridPosition = tilePos;
                
                Vector3 startWorldPos = ballTransform.position;
                Vector3 targetWorldPos = gridManager.GetWorldPosition(tilePos);
                
                float elapsed = 0f;
                
                while (elapsed < stepDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Clamp01(elapsed / stepDuration);
                    
                    // Apply smooth curve for more fluid motion
                    float curveT = movementCurve.Evaluate(t);
                    
                    ballTransform.position = Vector3.Lerp(startWorldPos, targetWorldPos, curveT);
                    
                    yield return null;
                }
                
                ballTransform.position = targetWorldPos;
                
                // Paint the tile we moved to
                gridManager.PaintTile(tilePos, paintColor);
                
                // Play guitar note sound
                if (BallPaintAudioManager.Instance != null)
                {
                    BallPaintAudioManager.Instance.PlayPaintTileSound();
                }
                
                // Spawn droplet burst when landing on tile
                if (dropletEffect != null)
                {
                    dropletEffect.SpawnBurst();
                }
            }
            
            // Squash ball when it stops
            yield return StartCoroutine(SquashAnimation(originalScale));
            
            isMoving = false;
        }
        
        /// <summary>
        /// Stretch animation in movement direction
        /// </summary>
        private IEnumerator StretchAnimation(Vector2Int direction, Vector3 originalScale)
        {
            // Determine stretch direction (horizontal or vertical)
            Vector3 stretchScale;
            if (direction.x != 0)
            {
                // Horizontal movement - stretch horizontally
                stretchScale = new Vector3(
                    originalScale.x * (1f + stretchAmount),
                    originalScale.y * (1f - stretchAmount * 0.5f),
                    originalScale.z
                );
            }
            else
            {
                // Vertical movement - stretch vertically
                stretchScale = new Vector3(
                    originalScale.x * (1f - stretchAmount * 0.5f),
                    originalScale.y * (1f + stretchAmount),
                    originalScale.z
                );
            }
            
            float elapsed = 0f;
            float duration = 0.08f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                ballTransform.localScale = Vector3.Lerp(originalScale, stretchScale, t);
                yield return null;
            }
        }
        
        /// <summary>
        /// Squash animation when ball stops
        /// </summary>
        private IEnumerator SquashAnimation(Vector3 originalScale)
        {
            Vector3 squashScale = new Vector3(
                originalScale.x * (1f + squashAmount),
                originalScale.y * (1f - squashAmount),
                originalScale.z
            );
            
            float elapsed = 0f;
            float squashDuration = 0.08f;
            
            // Squash
            while (elapsed < squashDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / squashDuration;
                ballTransform.localScale = Vector3.Lerp(originalScale, squashScale, t);
                yield return null;
            }
            
            // Return to normal with bounce
            elapsed = 0f;
            float bounceDuration = 0.12f;
            
            while (elapsed < bounceDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / bounceDuration;
                
                // Add slight overshoot for bounce effect
                float bounceT = Mathf.Sin(t * Mathf.PI);
                Vector3 bounceScale = Vector3.Lerp(squashScale, originalScale, t);
                bounceScale.y += (originalScale.y * 0.1f) * bounceT;
                
                ballTransform.localScale = bounceScale;
                yield return null;
            }
            
            ballTransform.localScale = originalScale;
        }
        
        /// <summary>
        /// Bounce animation for invalid move
        /// </summary>
        private IEnumerator BounceAnimation()
        {
            // Play bounce sound
            if (BallPaintAudioManager.Instance != null)
            {
                BallPaintAudioManager.Instance.PlayBounceSound();
            }
            
            Vector3 originalScale = ballTransform.localScale;
            Vector3 squashScale = new Vector3(originalScale.x * 1.2f, originalScale.y * 0.8f, originalScale.z);
            
            // Squash
            float elapsed = 0f;
            float duration = 0.1f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                ballTransform.localScale = Vector3.Lerp(originalScale, squashScale, t);
                yield return null;
            }
            
            // Return to normal
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                ballTransform.localScale = Vector3.Lerp(squashScale, originalScale, t);
                yield return null;
            }
            
            ballTransform.localScale = originalScale;
        }
        
        /// <summary>
        /// Update ball's world position to match grid position
        /// </summary>
        private void UpdatePosition()
        {
            if (gridManager != null)
            {
                ballTransform.position = gridManager.GetWorldPosition(currentGridPosition);
            }
        }
        
        /// <summary>
        /// Force update ball position (called after grid layout completes)
        /// </summary>
        public void ForceUpdatePosition()
        {
            UpdatePosition();
        }
        
        /// <summary>
        /// Enable/disable ball movement
        /// </summary>
        public void SetCanMove(bool enabled)
        {
            canMove = enabled;
        }
        
        /// <summary>
        /// Reset ball to starting position
        /// </summary>
        public void ResetToStart(Vector2Int startPosition)
        {
            currentGridPosition = startPosition;
            UpdatePosition();
            isMoving = false;
            
            // Clear trails
            if (uiTrail != null)
            {
                uiTrail.ClearTrail();
            }
            if (trailRenderer != null)
            {
                trailRenderer.Clear();
            }
            if (dropletEffect != null)
            {
                dropletEffect.Clear();
            }
            
            // Reset scale
            ballTransform.localScale = Vector3.one;
        }
        
        /// <summary>
        /// Enable or disable trail effect
        /// </summary>
        public void SetTrailEnabled(bool enabled)
        {
            enableTrail = enabled;
            
            if (uiTrail != null)
            {
                uiTrail.SetEnabled(enabled);
            }
            if (trailRenderer != null)
            {
                trailRenderer.enabled = enabled;
            }
            if (dropletEffect != null)
            {
                dropletEffect.SetEnabled(enabled);
            }
        }
    }
}
