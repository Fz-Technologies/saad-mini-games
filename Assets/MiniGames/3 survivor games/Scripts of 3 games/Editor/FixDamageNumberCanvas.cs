using UnityEngine;
using UnityEditor;
using TMPro;

public class FixDamageNumberCanvas
{
    [MenuItem("Tools/Fix Damage Number Canvas")]
    public static void Execute()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DamageNumber.prefab");
        if (prefab == null)
        {
            Debug.LogError("DamageNumber prefab not found!");
            return;
        }
        
        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(path);
        
        // Get Canvas component
        Canvas canvas = prefabInstance.GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100; // High sorting order to appear above everything
        }
        
        // Add CanvasGroup for better control
        CanvasGroup canvasGroup = prefabInstance.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = prefabInstance.AddComponent<CanvasGroup>();
        }
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // Adjust RectTransform
        RectTransform rect = prefabInstance.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(200, 100);
            rect.localScale = new Vector3(0.005f, 0.005f, 0.005f);
        }
        
        // Save the prefab
        PrefabUtility.SaveAsPrefabAsset(prefabInstance, path);
        PrefabUtility.UnloadPrefabContents(prefabInstance);
        
        AssetDatabase.SaveAssets();
        Debug.Log("DamageNumber canvas fixed!");
    }
}
