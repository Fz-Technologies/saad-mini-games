using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.SceneManagement;

public class FixGameIssues
{
    [MenuItem("Tools/Fix Game Issues")]
    public static void Execute()
    {
        FixPlayerMovement();
        FixDamageNumberPrefab();
        AssignDamageNumberToZombie();
        
        // Save scene
        Scene activeScene = SceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(activeScene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(activeScene);
        
        Debug.Log("All game issues fixed!");
    }
    
    private static void FixPlayerMovement()
    {
        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            SerializedObject so = new SerializedObject(player);
            SerializedProperty speedProp = so.FindProperty("moveSpeed");
            if (speedProp != null)
            {
                speedProp.floatValue = 3f;
                so.ApplyModifiedProperties();
                Debug.Log("Player movement speed set to 3");
            }
        }
    }
    
    private static void FixDamageNumberPrefab()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DamageNumber.prefab");
        if (prefab == null)
        {
            Debug.LogError("DamageNumber prefab not found!");
            return;
        }
        
        // Check if it has TextMeshProUGUI
        TextMeshProUGUI tmp = prefab.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null)
        {
            // Need to recreate with TMP
            Debug.Log("Recreating DamageNumber prefab with TextMeshProUGUI...");
            
            // Delete old text component
            UnityEngine.UI.Text oldText = prefab.GetComponentInChildren<UnityEngine.UI.Text>();
            if (oldText != null)
            {
                GameObject textObj = oldText.gameObject;
                Object.DestroyImmediate(oldText);
                
                // Add TextMeshProUGUI
                tmp = textObj.AddComponent<TextMeshProUGUI>();
                tmp.text = "99";
                tmp.fontSize = 80;
                tmp.fontStyle = FontStyles.Bold;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
                tmp.outlineWidth = 0.3f;
                tmp.outlineColor = Color.black;
                
                // Set RectTransform
                RectTransform rect = textObj.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.sizeDelta = Vector2.zero;
                rect.anchoredPosition = Vector2.zero;
            }
        }
        
        // Update DamageNumber script reference
        DamageNumber damageScript = prefab.GetComponent<DamageNumber>();
        if (damageScript != null && tmp != null)
        {
            SerializedObject so = new SerializedObject(damageScript);
            SerializedProperty textProp = so.FindProperty("damageText");
            if (textProp != null)
            {
                textProp.objectReferenceValue = tmp;
                so.ApplyModifiedProperties();
            }
        }
        
        EditorUtility.SetDirty(prefab);
        AssetDatabase.SaveAssets();
        Debug.Log("DamageNumber prefab fixed");
    }
    
    private static void AssignDamageNumberToZombie()
    {
        GameObject zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Zombie.prefab");
        GameObject damageNumberPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DamageNumber.prefab");
        
        if (zombiePrefab != null && damageNumberPrefab != null)
        {
            Enemy enemy = zombiePrefab.GetComponent<Enemy>();
            if (enemy != null)
            {
                SerializedObject so = new SerializedObject(enemy);
                SerializedProperty prop = so.FindProperty("damageNumberPrefab");
                if (prop != null)
                {
                    prop.objectReferenceValue = damageNumberPrefab;
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(zombiePrefab);
                    AssetDatabase.SaveAssets();
                    Debug.Log("Damage number assigned to zombie");
                }
            }
        }
    }
}
