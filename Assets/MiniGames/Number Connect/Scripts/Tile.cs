using UnityEngine;
using UnityEngine.UI;


namespace NumberConnectGame
{
public class Tile : MonoBehaviour
{
    [SerializeField] private Image tileImage;
    private TileTrail tileTrail;
    
    public int Value { get; private set; }
    private int gridColumn;
    private int gridRow;

    private void Awake()
    {
        if (tileImage == null)
        {
            tileImage = GetComponent<Image>();
        }
        
        // Ensure the tile image can be raycasted for touch detection
        if (tileImage != null)
        {
            tileImage.raycastTarget = true;
        }
        
        // Add trail component (disabled for Candy Crush style)
        tileTrail = gameObject.AddComponent<TileTrail>();
    }

    public void Initialize(int value, Sprite sprite)
    {
        if (tileImage == null)
        {
            tileImage = GetComponent<Image>();
        }
        
        Value = value;
        
        if (tileImage != null && sprite != null)
        {
            tileImage.sprite = sprite;
            tileImage.SetNativeSize(); // Set to native size as requested
            tileImage.enabled = true;
            tileImage.raycastTarget = true; // Ensure raycast is enabled
            
            // Set trail color based on tile value (disabled for now)
            if (tileTrail != null)
            {
                Color trailColor = GetColorForValue(value);
                tileTrail.SetTrailColor(trailColor);
            }
        }
        else
        {
            Debug.LogError($"Tile initialization failed! tileImage={tileImage}, sprite={sprite}");
        }
    }

    private Color GetColorForValue(int value)
    {
        // Return color based on tile value - matching the tile colors
        switch (value)
        {
            case 2: return new Color(1f, 0.4f, 0.7f, 1f); // Pink
            case 4: return new Color(0.8f, 0.3f, 0.8f, 1f); // Purple
            case 8: return new Color(1f, 0.8f, 0.2f, 1f); // Yellow
            case 16: return new Color(1f, 0.6f, 0.2f, 1f); // Orange
            case 32: return new Color(1f, 0.3f, 0.3f, 1f); // Red
            case 64: return new Color(0.3f, 0.7f, 1f, 1f); // Light Blue
            case 128: return new Color(0.4f, 0.9f, 0.4f, 1f); // Green
            case 256: return new Color(0.2f, 0.8f, 0.8f, 1f); // Cyan
            case 512: return new Color(0.9f, 0.5f, 0.9f, 1f); // Magenta
            case 1024: return new Color(1f, 0.9f, 0.3f, 1f); // Gold
            case 2048: return new Color(1f, 0.8f, 0f, 1f); // Bright Gold
            default: return new Color(1f, 1f, 1f, 1f); // White
        }
    }

    public void UpdateValue(int newValue, Sprite newSprite)
    {
        Value = newValue;
        if (tileImage != null)
        {
            tileImage.sprite = newSprite;
            tileImage.SetNativeSize();
        }
        
        // Update trail color when value changes
        if (tileTrail != null)
        {
            Color trailColor = GetColorForValue(newValue);
            tileTrail.SetTrailColor(trailColor);
        }
    }

    public void EnableTrail()
    {
        // Trail disabled for Candy Crush style gameplay
        /*
        if (tileTrail != null)
        {
            tileTrail.EnableTrail();
        }
        */
    }

    public void DisableTrail()
    {
        // Trail disabled for Candy Crush style gameplay
        /*
        if (tileTrail != null)
        {
            tileTrail.DisableTrail();
        }
        */
    }

    public void ClearTrail()
    {
        if (tileTrail != null)
        {
            tileTrail.ClearTrail();
        }
    }

    public void SetGridPosition(int column, int row)
    {
        gridColumn = column;
        gridRow = row;
    }

    public int GetColumn()
    {
        return gridColumn;
    }

    public int GetRow()
    {
        return gridRow;
    }
}
}
