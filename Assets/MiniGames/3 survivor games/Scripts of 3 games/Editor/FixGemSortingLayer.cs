using UnityEngine;
using UnityEditor;

public class FixGemSortingLayer
{
    [MenuItem("Tools/Fix Gem Sorting Layer")]
    public static void Execute()
    {
        // Load the gem prefab
        GameObject gemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        
        if (gemPrefab == null)
        {
            Debug.LogError("Could not load Gem prefab");
            return;
        }
        
        SpriteRenderer sr = gemPrefab.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Debug.LogError("Gem prefab has no SpriteRenderer");
            return;
        }
        
        Debug.Log($"Current sorting layer: {sr.sortingLayerName}");
        Debug.Log($"Current sorting order: {sr.sortingOrder}");
        
        // Set sorting layer to Default and order to 10 (above background and player)
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 10;
        
        // Save the prefab
        PrefabUtility.SavePrefabAsset(gemPrefab);
        
        Debug.Log($"Set gem sorting layer to: {sr.sortingLayerName}, order: {sr.sortingOrder}");
        
        // Also check player and background for comparison
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            SpriteRenderer playerSr = player.GetComponent<SpriteRenderer>();
            if (playerSr != null)
            {
                Debug.Log($"Player sorting layer: {playerSr.sortingLayerName}, order: {playerSr.sortingOrder}");
            }
        }
        
        GameObject background = GameObject.Find("Background");
        if (background != null)
        {
            SpriteRenderer bgSr = background.GetComponent<SpriteRenderer>();
            if (bgSr != null)
            {
                Debug.Log($"Background sorting layer: {bgSr.sortingLayerName}, order: {bgSr.sortingOrder}");
            }
        }
    }
}
