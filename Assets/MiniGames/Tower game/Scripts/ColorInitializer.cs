using UnityEngine;

namespace TowerGame
{
public class ColorInitializer : MonoBehaviour
{
    void Awake()
    {
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
        {
            gm.colorPalette = new Color[]
            {
                new Color(1f, 0.0784313725f, 0.5764705882f, 1f),     // Hot Pink (255, 20, 147)
                new Color(1f, 0f, 1f, 1f),                           // Magenta (255, 0, 255)
                new Color(0.7058823529f, 0.2352941176f, 1f, 1f),    // Purple (180, 60, 255)
                new Color(0.1960784314f, 0.5882352941f, 1f, 1f),    // Blue (50, 150, 255)
                new Color(0f, 0.9019607843f, 1f, 1f),               // Cyan (0, 230, 255)
                new Color(0.251f, 0.878f, 0.816f, 1f),              // Turquoise (64, 224, 208)
                new Color(0.2352941176f, 1f, 0.7058823529f, 1f),    // Mint (60, 255, 180)
                new Color(0.1960784314f, 1f, 0.1960784314f, 1f),    // Green (50, 255, 50)
                new Color(0.7843137255f, 1f, 0.1960784314f, 1f),    // Lime (200, 255, 50)
                new Color(1f, 0.9411764706f, 0f, 1f),               // Yellow (255, 240, 0)
                new Color(1f, 0.549f, 0f, 1f),                      // Orange (255, 140, 0)
                new Color(1f, 0.498f, 0.314f, 1f)                   // Coral (255, 127, 80)
            };
            
            Debug.Log("Color palette initialized with bright, vibrant colors!");
        }
    }
}
}
