using UnityEngine;

namespace ColorFill2
{
    /// <summary>
    /// Manages sprite references for tiles
    /// </summary>
    public class SpriteGenerator : MonoBehaviour
{
    public static SpriteGenerator Instance { get; private set; }
    
    [Header("Tile Sprites")]
    [SerializeField] private Sprite squareSprite;
    [SerializeField] private Sprite circleSprite;
    [SerializeField] private Sprite starSprite;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public Sprite GetSquareSprite()
    {
        if (squareSprite != null)
            return squareSprite;
        
        // Fallback: generate a square if not assigned
        Debug.LogWarning("Square sprite not assigned in SpriteGenerator. Generating fallback.");
        return GenerateSquareSprite();
    }
    
    public Sprite GetCircleSprite()
    {
        if (circleSprite != null)
            return circleSprite;
        
        return GenerateCircleSprite();
    }
    
    public Sprite GetStarSprite()
    {
        if (starSprite != null)
            return starSprite;
        
        return GenerateStarSprite();
    }
    
    private static Sprite GenerateSquareSprite()
    {
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        
        return Sprite.Create(
            texture,
            new Rect(0, 0, 64, 64),
            new Vector2(0.5f, 0.5f),
            64f
        );
    }
    
    private static Sprite GenerateCircleSprite()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        float center = size / 2f;
        float radius = size / 2f - 2;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                
                // Create circle with smooth edges
                if (distance <= radius)
                {
                    pixels[y * size + x] = Color.white;
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        
        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
    }
    
    private static Sprite GenerateStarSprite()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        // Initialize to transparent
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.clear;
        }
        
        float center = size / 2f;
        float outerRadius = size / 2f - 2;
        float innerRadius = outerRadius * 0.4f;
        int points = 5;
        
        // Create star shape
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float angle = Mathf.Atan2(dy, dx) + Mathf.PI;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                
                // Calculate if point is inside star
                float anglePerPoint = (Mathf.PI * 2f) / points;
                float pointAngle = (angle % anglePerPoint) / anglePerPoint;
                
                float currentRadius;
                if (pointAngle < 0.5f)
                {
                    currentRadius = Mathf.Lerp(outerRadius, innerRadius, pointAngle * 2f);
                }
                else
                {
                    currentRadius = Mathf.Lerp(innerRadius, outerRadius, (pointAngle - 0.5f) * 2f);
                }
                
                if (distance <= currentRadius)
                {
                    pixels[y * size + x] = Color.white;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        
        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
    }
    }
}
