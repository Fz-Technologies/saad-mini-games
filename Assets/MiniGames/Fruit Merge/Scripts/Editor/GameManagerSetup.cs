using UnityEngine;
using UnityEditor;

namespace FruitMerge
{
    /// <summary>
    /// Editor script to auto-configure GameManager references
    /// </summary>
    public class GameManagerSetup : EditorWindow
    {
        [MenuItem("Fruit Merge/Setup Game Manager")]
        public static void SetupGameManager()
        {
            // Find GameManager in scene
            FruitMergeGameManager manager = GameObject.FindObjectOfType<FruitMergeGameManager>();
            
            if (manager == null)
            {
                Debug.LogError("GameManager not found in scene!");
                return;
            }
            
            // Load all fruit data assets in order
            string[] fruitNames = new string[]
            {
                "Blue Berries",
                "Red Strawberries",
                "Purple Plums",
                "Yellow Lemons",
                "Red Tomatoes",
                "Green Apples",
                "Pink Peach",
                "Orange Oranges",
                "Brown Coconut",
                "Yellow Pineapple",
                "Green Watermelon"
            };
            
            FruitData[] allFruits = new FruitData[fruitNames.Length];
            
            for (int i = 0; i < fruitNames.Length; i++)
            {
                string path = $"Assets/MiniGames/Fruit Merge/FruitData/{fruitNames[i]}.asset";
                allFruits[i] = AssetDatabase.LoadAssetAtPath<FruitData>(path);
                
                if (allFruits[i] == null)
                {
                    Debug.LogError($"Failed to load fruit data: {fruitNames[i]}");
                }
            }
            
            // Assign to manager
            SerializedObject so = new SerializedObject(manager);
            SerializedProperty allFruitsProp = so.FindProperty("allFruits");
            
            allFruitsProp.arraySize = allFruits.Length;
            for (int i = 0; i < allFruits.Length; i++)
            {
                allFruitsProp.GetArrayElementAtIndex(i).objectReferenceValue = allFruits[i];
            }
            
            // Find and assign references
            GameObject fruitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MiniGames/Fruit Merge/Prefabs/Fruit.prefab");
            so.FindProperty("fruitPrefab").objectReferenceValue = fruitPrefab;
            
            GameObject spawnPoint = GameObject.Find("SpawnPoint");
            if (spawnPoint != null)
                so.FindProperty("spawnPoint").objectReferenceValue = spawnPoint.transform;
            
            GameObject dropLine = GameObject.Find("DropLine");
            if (dropLine != null)
                so.FindProperty("dropLine").objectReferenceValue = dropLine;
            
            GameObject fruitContainer = GameObject.Find("FruitContainer");
            if (fruitContainer != null)
                so.FindProperty("fruitContainer").objectReferenceValue = fruitContainer.transform;
            
            // Find UI elements
            GameObject scoreObj = GameObject.Find("Canvas/Score");
            if (scoreObj != null)
            {
                UnityEngine.UI.Text scoreText = scoreObj.GetComponentInChildren<UnityEngine.UI.Text>();
                if (scoreText != null)
                    so.FindProperty("scoreText").objectReferenceValue = scoreText;
            }
            
            GameObject nextObj = GameObject.Find("Canvas/Next");
            if (nextObj != null)
            {
                UnityEngine.UI.Image nextImage = nextObj.GetComponentInChildren<UnityEngine.UI.Image>();
                if (nextImage != null)
                    so.FindProperty("nextFruitImage").objectReferenceValue = nextImage;
            }
            
            so.ApplyModifiedProperties();
            
            Debug.Log("GameManager configured successfully!");
        }
    }
}
