using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

public class CreateDamageNumberPrefab
{
    [MenuItem("Tools/Create Damage Number Prefab")]
    public static void Execute()
    {
        // Create the damage number GameObject
        GameObject damageNumberObj = new GameObject("DamageNumber");
        
        // Add Canvas component for world space UI
        Canvas canvas = damageNumberObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        // Set canvas size
        RectTransform canvasRect = damageNumberObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(1, 0.5f);
        canvasRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        
        // Add CanvasScaler for better scaling
        CanvasScaler scaler = damageNumberObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 100;
        
        // Create Text GameObject
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(damageNumberObj.transform);
        
        // Add TextMeshProUGUI component
        TextMeshProUGUI textComponent = textObj.AddComponent<TextMeshProUGUI>();
        
        // Configure text properties
        textComponent.text = "99";
        textComponent.fontSize = 80;
        textComponent.fontStyle = FontStyles.Bold;
        textComponent.alignment = TextAlignmentOptions.Center;
        textComponent.color = Color.white;
        
        // Add outline (black stroke)
        textComponent.outlineWidth = 0.3f;
        textComponent.outlineColor = Color.black;
        textComponent.enableAutoSizing = false;
        
        // Set RectTransform
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        // Add DamageNumber script
        DamageNumber damageNumberScript = damageNumberObj.AddComponent<DamageNumber>();
        
        // Use SerializedObject to set the damageText reference
        SerializedObject serializedDamageNumber = new SerializedObject(damageNumberScript);
        SerializedProperty damageTextProp = serializedDamageNumber.FindProperty("damageText");
        if (damageTextProp != null)
        {
            damageTextProp.objectReferenceValue = textComponent;
        }
        serializedDamageNumber.ApplyModifiedProperties();
        
        // Create prefab
        string prefabPath = "Assets/Prefabs/DamageNumber.prefab";
        PrefabUtility.SaveAsPrefabAsset(damageNumberObj, prefabPath);
        Object.DestroyImmediate(damageNumberObj);
        
        Debug.Log($"Created DamageNumber prefab at: {prefabPath}");
    }
}
