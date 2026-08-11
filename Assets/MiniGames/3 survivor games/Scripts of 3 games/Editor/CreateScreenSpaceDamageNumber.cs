using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.SceneManagement;

public class CreateScreenSpaceDamageNumber
{
    [MenuItem("Tools/Create Screen Space Damage Number")]
    public static void Execute()
    {
        // Find the main Canvas
        Canvas mainCanvas = Object.FindFirstObjectByType<Canvas>();
        if (mainCanvas == null)
        {
            Debug.LogError("Main Canvas not found!");
            return;
        }
        
        // Create damage number as child of main canvas
        GameObject damageNumberObj = new GameObject("DamageNumber");
        damageNumberObj.transform.SetParent(mainCanvas.transform, false);
        
        // Add RectTransform
        RectTransform rect = damageNumberObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 100);
        
        // Add CanvasGroup to prevent blocking
        CanvasGroup canvasGroup = damageNumberObj.AddComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        // Create text child
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(damageNumberObj.transform, false);
        
        // Add TextMeshProUGUI
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "99";
        tmp.fontSize = 60;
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
        DamageNumber script = damageNumberObj.AddComponent<DamageNumber>();
        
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
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(damageNumberObj, path);
        Object.DestroyImmediate(damageNumberObj);
        
        // Add outline using LoadPrefabContents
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
        
        Debug.Log("Screen space DamageNumber created successfully!");
    }
}
