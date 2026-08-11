using UnityEngine;

namespace ColorFill2
{
    /// <summary>
    /// Represents a single tile in the grid
    /// </summary>
    public class GridTile : MonoBehaviour
{
    [Header("Visual")]
    public SpriteRenderer tileRenderer;
    public SpriteRenderer colorRenderer;
    public SpriteRenderer circleIndicator; // Grey circle for start points
    public SpriteRenderer starIndicator; // Grey star for completion
    
    [Header("Tile Appearance")]
    public Color emptyTileColor = Color.white; // Color for unfilled tiles - change in Inspector
    
    [Header("State")]
    public bool isObstacle = false;
    public bool isFilled = false;
    public int colorID = -1; // -1 = empty, 0+ = color index
    public bool isStartPoint = false;
    
    [Header("Grid Position")]
    public int gridX;
    public int gridY;
    
    private Color originalColor;
    private Color targetColor;
    private ParticleSystem fillParticles;
    
    private void Awake()
    {
        if (tileRenderer == null)
            tileRenderer = GetComponent<SpriteRenderer>();
        
        // Create sprite if missing
        if (tileRenderer != null && tileRenderer.sprite == null && SpriteGenerator.Instance != null)
        {
            tileRenderer.sprite = SpriteGenerator.Instance.GetSquareSprite();
        }
        
        if (colorRenderer != null && colorRenderer.sprite == null && SpriteGenerator.Instance != null)
        {
            colorRenderer.sprite = SpriteGenerator.Instance.GetSquareSprite();
        }
        
        // Create visual indicators
        CreateVisualIndicators();
    }
    
    private void CreateVisualIndicators()
    {
        // Create circle indicator for start points
        if (circleIndicator == null)
        {
            GameObject circleObj = new GameObject("CircleIndicator");
            circleObj.transform.SetParent(transform);
            circleObj.transform.localPosition = Vector3.zero;
            circleObj.transform.localScale = Vector3.one * 0.5f;
            
            circleIndicator = circleObj.AddComponent<SpriteRenderer>();
            if (SpriteGenerator.Instance != null)
            {
                circleIndicator.sprite = SpriteGenerator.Instance.GetCircleSprite();
            }
            circleIndicator.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Grey
            circleIndicator.sortingOrder = 7; // Above color renderer
            circleIndicator.enabled = false;
        }
        
        // Create star indicator for completion
        if (starIndicator == null)
        {
            GameObject starObj = new GameObject("StarIndicator");
            starObj.transform.SetParent(transform);
            starObj.transform.localPosition = Vector3.zero;
            starObj.transform.localScale = Vector3.one * 0.6f;
            
            starIndicator = starObj.AddComponent<SpriteRenderer>();
            if (SpriteGenerator.Instance != null)
            {
                starIndicator.sprite = SpriteGenerator.Instance.GetStarSprite();
            }
            starIndicator.color = new Color(0.5f, 0.5f, 0.5f, 1f); // Grey
            starIndicator.sortingOrder = 10; // Ensure star is on top of everything
            starIndicator.enabled = false;
        }
    }
    
    public void Initialize(int x, int y, bool obstacle, bool isStart = false)
    {
        gridX = x;
        gridY = y;
        isObstacle = obstacle;
        isStartPoint = isStart;
        
        if (isObstacle)
        {
            gameObject.SetActive(false);
        }
        else
        {
            // Set empty tile color (customizable in Inspector)
            if (tileRenderer != null)
            {
                tileRenderer.color = emptyTileColor; // Use public field value
                tileRenderer.transform.localScale = Vector3.one * 1.15f; // Scale up to fill space (sprite has padding)
                tileRenderer.sortingOrder = 5; // Above background
            }
            
            // Hide color renderer initially (no outline)
            if (colorRenderer != null)
            {
                colorRenderer.enabled = false;
                colorRenderer.transform.localScale = Vector3.one * 1.15f; // Scale up to fill space (sprite has padding)
                colorRenderer.sortingOrder = 6; // Above tile renderer
            }
            
            originalColor = tileRenderer.color;
            
            // Show circle indicator on start points
            if (isStartPoint && circleIndicator != null)
            {
                circleIndicator.enabled = true;
            }
        }
    }
    
    public void SetColor(Color color, int id)
    {
        if (isObstacle) return;
        
        colorID = id;
        isFilled = true;
        
        // Play melodic piano note
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTilePaintSound();
        }
        
        if (colorRenderer != null)
        {
            // Enable the color renderer (was hidden initially)
            colorRenderer.enabled = true;
            
            // ENHANCED GLOW EFFECT - More prominent and satisfying
            colorRenderer.color = new Color(color.r, color.g, color.b, 1f);
            
            // Cancel any ongoing animations
            LeanTween.cancel(colorRenderer.gameObject);
            
            // Multi-stage glow animation for extra juice
            
            // Stage 1: Quick scale up with bright glow (0-0.2s)
            colorRenderer.transform.localScale = Vector3.one * 0.8f;
            Color brightGlow = new Color(
                Mathf.Min(color.r * 1.8f, 1f),
                Mathf.Min(color.g * 1.8f, 1f),
                Mathf.Min(color.b * 1.8f, 1f),
                1f
            );
            colorRenderer.color = brightGlow;
            
            LeanTween.scale(colorRenderer.gameObject, Vector3.one * 1.38f, 0.2f) // 1.2 * 1.15 = 1.38
                .setEaseOutBack()
                .setOnComplete(() => {
                    // Stage 2: Settle back with slight bounce (0.2-0.4s)
                    LeanTween.scale(colorRenderer.gameObject, Vector3.one * 1.13f, 0.15f) // 0.98 * 1.15 = 1.13
                        .setEaseInOutQuad()
                        .setOnComplete(() => {
                            // Stage 3: Final settle (0.4-0.5s)
                            LeanTween.scale(colorRenderer.gameObject, Vector3.one * 1.15f, 0.1f) // Base scale
                                .setEaseOutQuad();
                        });
                });
            
            // Color glow fade from bright to normal (0-0.35s)
            LeanTween.value(colorRenderer.gameObject, brightGlow, color, 0.35f)
                .setOnUpdate((Color val) => {
                    if (colorRenderer != null)
                        colorRenderer.color = val;
                })
                .setEaseOutQuad();
            
            // Subtle pulse effect after main animation (0.5s onwards)
            LeanTween.delayedCall(0.5f, () => {
                if (colorRenderer != null && colorRenderer.gameObject != null)
                {
                    LeanTween.scale(colorRenderer.gameObject, Vector3.one * 1.17f, 0.3f) // 1.02 * 1.15 = 1.17
                        .setEaseInOutSine()
                        .setLoopPingPong(1);
                }
            });
        }
        
        // Play fill particles
        PlayFillEffect(color);
    }
    
    public void PlayFillEffect(Color color)
    {
        // Create particle effect at tile position
        ParticleManager.Instance?.PlayFillParticle(transform.position, color);
    }
    
    public void ResetTile()
    {
        isFilled = false;
        colorID = -1;
        
        // Play unpaint sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTileUnpaintSound();
        }
        
        if (colorRenderer != null)
        {
            // Enhanced fade out animation
            LeanTween.cancel(colorRenderer.gameObject);
            
            // Scale down while fading
            LeanTween.scale(colorRenderer.gameObject, Vector3.one * 0.8f, 0.2f)
                .setEaseInBack();
            
            LeanTween.alpha(colorRenderer.gameObject, 0f, 0.2f)
                .setEaseInQuad()
                .setOnComplete(() => {
                    // Reset scale and disable renderer
                    if (colorRenderer != null && colorRenderer.gameObject != null)
                    {
                        colorRenderer.enabled = false;
                        colorRenderer.transform.localScale = Vector3.one * 1.15f; // Base scale
                    }
                });
        }
    }
    
    public void Highlight(bool active)
    {
        if (isObstacle || !isFilled) return;
        
        float scale = active ? 1.05f : 1f;
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector3.one * scale, 0.15f).setEaseOutCubic();
    }
    
    public void ShowStar(bool show)
    {
        if (starIndicator != null)
        {
            starIndicator.enabled = show;
            
            if (show)
            {
                // Hide circle indicator when star appears
                if (circleIndicator != null)
                {
                    circleIndicator.enabled = false;
                }
                
                // Animate star appearance
                starIndicator.transform.localScale = Vector3.zero;
                LeanTween.scale(starIndicator.gameObject, Vector3.one * 0.6f, 0.3f)
                    .setDelay(0.2f)
                    .setEaseOutBack();
            }
        }
    }
    }
}
