using UnityEngine;
using UnityEditor;
using TMPro;

public class CreateDamageNumberFixed
{
    [MenuItem("Tools/Create Damage Number Fixed")]
    public static void Execute()
    {
        // Create root GameObject
        GameObject root = new GameObject("DamageNumber");
        
        // Add Canvas
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(100, 50);
        rootRect.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        
        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(root.transform, false);
        
        // Add TextMeshProUGUI
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "99";
        tmp.fontSize = 80;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        
        // Setup RectTransform
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        // Add DamageNumber script
        DamageNumber script = root.AddComponent<DamageNumber>();
        
        // Set reference
        SerializedObject so = new SerializedObject(script);
        SerializedProperty textProp = so.FindProperty("damageText");
        if (textProp != null)
        {
            textProp.objectReferenceValue = tmp;
            so.ApplyModifiedProperties();
        }
        
        // Save as prefab
        string path = "Assets/Prefabs/DamageNumber.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        
        // Assign to zombie
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        GameObject damageNumberPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        
        if (zombiePrefab != null && damageNumberPrefab != null)
        {
            Enemy enemy = zombiePrefab.GetComponent<Enemy>();
            if (enemy != null)
            {
                SerializedObject enemySo = new SerializedObject(enemy);
                SerializedProperty prop = enemySo.FindProperty("damageNumberPrefab");
                if (prop != null)
                {
                    prop.objectReferenceValue = damageNumberPrefab;
                    enemySo.ApplyModifiedProperties();
                    EditorUtility.SetDirty(zombiePrefab);
                }
            }
        }
        
        AssetDatabase.SaveAssets();
        Debug.Log("DamageNumber prefab created and assigned successfully!");
    }
}
