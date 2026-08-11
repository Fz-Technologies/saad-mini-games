using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.SceneManagement;

public class CreateWorldSpaceDamageNumber
{
    [MenuItem("Tools/Create World Space Damage Number")]
    public static void Execute()
    {
        // Create root GameObject (NOT as child of Canvas)
        GameObject root = new GameObject("DamageNumber");
        
        // Add Canvas - this will be a standalone world space canvas
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000; // Very high to appear above everything
        
        // Add CanvasGroup to prevent raycast blocking
        CanvasGroup canvasGroup = root.AddComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // Setup RectTransform
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(200, 100);
        rootRect.localScale = new Vector3(0.005f, 0.005f, 0.005f);
        
        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(root.transform, false);
        
        // Add TextMeshProUGUI
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "99";
        tmp.fontSize = 100;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        
        // Setup RectTransform for text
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
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        
        // Now add outline using LoadPrefabContents
        GameObject prefabInstance = PrefabUtility.LoadPrefabContents(path);
        TextMeshProUGUI tmpInstance = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
        if (tmpInstance != null)
        {
            tmpInstance.outlineWidth = 0.3f;
            tmpInstance.outlineColor = Color.black;
        }
        PrefabUtility.SaveAsPrefabAsset(prefabInstance, path);
        PrefabUtility.UnloadPrefabContents(prefabInstance);
        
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
        
        // Save scene
        Scene activeScene = SceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(activeScene);
        
        Debug.Log("World space DamageNumber created successfully!");
    }
}
