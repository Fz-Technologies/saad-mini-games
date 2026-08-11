using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class ApplyTankTheme : MonoBehaviour
{
    [MenuItem("Tools/Apply Tank Theme to Current Scene")]
    public static void ApplyTheme()
    {
        // Update UI elements
        UpdateUIElement("Canvas/JoystickCanvas/JoystickBackground", "Assets/TANK Survivor.io ui/JOYSTICK BG.png");
        UpdateUIElement("Canvas/JoystickCanvas/JoystickBackground/JoystickHandle", "Assets/TANK Survivor.io ui/JOYSTICK.png");
        UpdateUIElement("Canvas/PlayerHealthBar/Background", "Assets/TANK Survivor.io ui/BAR BACK.png");
        UpdateUIElement("Canvas/PlayerHealthBar/Fill", "Assets/TANK Survivor.io ui/LIFE BAR GREEN.png");
        UpdateUIElement("Canvas/ScatterShotButton", "Assets/TANK Survivor.io ui/SCATTER SHOT.png");
        UpdateUIElement("Canvas/SurvivalTimer", "Assets/TANK Survivor.io ui/TIMER BG.png");
        UpdateUIElement("Canvas/ScoreDisplay", "Assets/TANK Survivor.io ui/SCORE.png");
        UpdateUIElement("Canvas/BestScorePanel", "Assets/TANK Survivor.io ui/SCORE.png");
        
        // Update EnemySpawner
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            GameObject tankEnemy = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tank/TankEnemy.prefab");
            if (tankEnemy != null)
            {
                SerializedObject so = new SerializedObject(spawner);
                so.FindProperty("enemyPrefab").objectReferenceValue = tankEnemy;
                so.ApplyModifiedProperties();
                Debug.Log("✓ Updated EnemySpawner to use Tank enemy");
            }
        }
        
        EditorUtility.SetDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()[0]);
        
        Debug.Log("========================================");
        Debug.Log("✅ TANK THEME APPLIED!");
        Debug.Log("========================================");
    }
    
    private static void UpdateUIElement(string path, string spritePath)
    {
        GameObject obj = GameObject.Find(path);
        if (obj != null)
        {
            Image img = obj.GetComponent<Image>();
            if (img != null)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite != null)
                {
                    img.sprite = sprite;
                    EditorUtility.SetDirty(obj);
                    Debug.Log($"✓ Updated {path}");
                }
            }
        }
    }
}
