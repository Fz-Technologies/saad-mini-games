using UnityEngine;

public class FixBackgroundLayers
{
    public static void Execute()
    {
        Debug.Log("=== FIXING BACKGROUND LAYERS ===");
        
        // Fix Background Layer 1
        FixBackgroundLayer("ParallaxBackground/BackgroundLayer1", -10);
        
        // Fix Background Layer 2
        FixBackgroundLayer("ParallaxBackground/BackgroundLayer2", -5);
        
        // Fix Ground tiles
        FixGroundTile("GroundSystem/GroundTile1");
        FixGroundTile("GroundSystem/GroundTile2");
        FixGroundTile("GroundSystem/GroundTile3");
        
        // Fix Player
        FixPlayer();
        
        Debug.Log("=== COMPLETE ===");
        Debug.Log("✓ Background layers are now behind everything");
        Debug.Log("✓ Ground tiles have correct sorting");
        Debug.Log("✓ Player has correct sorting");
    }
    
    private static void FixBackgroundLayer(string path, int sortingOrder)
    {
        GameObject obj = GameObject.Find(path.Replace("ParallaxBackground/", ""));
        if (obj == null)
        {
            Debug.LogWarning($"Background layer not found: {path}");
            return;
        }
        
        // Fix Z position
        Vector3 pos = obj.transform.position;
        pos.z = 0f;
        obj.transform.position = pos;
        
        // Fix sorting order
        SpriteRenderer renderer = obj.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = sortingOrder;
            Debug.Log($"✓ {path}: sortingOrder = {sortingOrder}, Z = 0");
        }
    }
    
    private static void FixGroundTile(string path)
    {
        GameObject obj = GameObject.Find(path.Replace("GroundSystem/", ""));
        if (obj == null)
        {
            Debug.LogWarning($"Ground tile not found: {path}");
            return;
        }
        
        // Fix Z position
        Vector3 pos = obj.transform.position;
        pos.z = 0f;
        obj.transform.position = pos;
        
        // Fix sorting order
        SpriteRenderer renderer = obj.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 5; // Between background and obstacles
            Debug.Log($"✓ {path}: sortingOrder = 5, Z = 0");
        }
    }
    
    private static void FixPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogWarning("Player not found");
            return;
        }
        
        // Fix Z position
        Vector3 pos = player.transform.position;
        pos.z = 0f;
        player.transform.position = pos;
        
        // Fix sorting order
        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 15; // In front of everything
            Debug.Log("✓ Player: sortingOrder = 15, Z = 0");
        }
    }
}
