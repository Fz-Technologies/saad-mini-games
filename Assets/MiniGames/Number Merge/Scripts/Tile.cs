using UnityEngine;
using UnityEngine.UI;


namespace NumberMergeGame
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
        
        // Add trail component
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
            
            // Set trail color based on tile value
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
        // Return color based on tile value - matching the tile colors from screenshot
        switch (value)
        {
            case 2: return new Color(1f, 0.4f, 0.7f, 1f); // Pink - #FF6BB3
            case 4: return new Color(0.67f, 0.4f, 0.85f, 1f); // Purple - #AB66D9
            case 8: return new Color(1f, 0.8f, 0.2f, 1f); // Yellow - #FFCC33
            case 16: return new Color(0.4f, 0.8f, 0.2f, 1f); // Green - #66CC33
            case 32: return new Color(0.2f, 0.75f, 0.95f, 1f); // Cyan/Light Blue - #33BFF2
            case 64: return new Color(1f, 0.6f, 0.2f, 1f); // Orange - #FF9933
            case 128: return new Color(0.67f, 0.4f, 0.85f, 1f); // Purple - #AB66D9
            case 256: return new Color(0.2f, 0.75f, 0.75f, 1f); // Teal/Dark Cyan - #33BFBF
            case 512: return new Color(0.85f, 0.35f, 0.2f, 1f); // Dark Orange/Brown - #D95933
            case 1024: return new Color(0.2f, 0.85f, 0.5f, 1f); // Bright Green - #33D980
            case 2048: return new Color(0.5f, 0.3f, 0.85f, 1f); // Deep Purple - #804DD9
            case 4096: return new Color(0.35f, 0.4f, 0.85f, 1f); // Blue/Indigo - #5966D9
            case 8192: return new Color(0.95f, 0.35f, 0.5f, 1f); // Pink/Red - #F25980
            case 16384: return new Color(1f, 0.75f, 0.2f, 1f); // Gold/Yellow - #FFBF33
            // For values beyond 16384, cycle through rainbow colors to avoid crash
            case 32768: return new Color(1f, 0.2f, 0.2f, 1f); // Bright Red
            case 65536: return new Color(0.2f, 1f, 0.2f, 1f); // Bright Green
            case 131072: return new Color(0.2f, 0.2f, 1f, 1f); // Bright Blue
            default:
                // For any value beyond 131072, use rainbow based on log scale
                float hue = (Mathf.Log(value, 2) * 0.1f) % 1f;
                return Color.HSVToRGB(hue, 0.8f, 1f);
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
        if (tileTrail != null)
        {
            tileTrail.EnableTrail();
        }
    }

    public void DisableTrail()
    {
        if (tileTrail != null)
        {
            tileTrail.DisableTrail();
        }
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
