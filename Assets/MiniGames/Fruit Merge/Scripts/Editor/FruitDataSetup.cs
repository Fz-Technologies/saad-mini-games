using UnityEngine;
using UnityEditor;

namespace FruitMerge
{
    /// <summary>
    /// Editor script to auto-create all fruit data assets
    /// </summary>
    public class FruitDataSetup : EditorWindow
    {
        [MenuItem("Fruit Merge/Setup Fruit Data")]
        public static void SetupAllFruits()
        {
            // Ensure directory exists
            string directory = "Assets/MiniGames/Fruit Merge/FruitData";
            if (!AssetDatabase.IsValidFolder(directory))
            {
                AssetDatabase.CreateFolder("Assets/MiniGames/Fruit Merge", "FruitData");
            }
            
            // Fruit configurations (name, sprite path, level, radius in world units, score)
            var fruitConfigs = new[]
            {
                ("Blue Berries", "Blue Berrires.png", 0, 0.25f, 10),
                ("Red Strawberries", "Red strawberries.png", 1, 0.30f, 20),
                ("Purple Plums", "dragonfruits.png", 2, 0.35f, 30),
                ("Yellow Lemons", "yellow lemons.png", 3, 0.40f, 40),
                ("Red Tomatoes", "Red tomatoes.png", 4, 0.45f, 50),
                ("Green Apples", "Green apples.png", 5, 0.50f, 60),
                ("Pink Peach", "Pink peach.png", 6, 0.60f, 80),
                ("Orange Oranges", "Orange oranges.png", 7, 0.70f, 100),
                ("Brown Coconut", "Brown coconut.png", 8, 0.80f, 150),
                ("Yellow Pineapple", "Yellow pineapple (large).png", 9, 0.90f, 200),
                ("Green Watermelon", "Green watermelon (largest).png", 10, 1.0f, 300)
            };
            
            FruitData[] createdFruits = new FruitData[fruitConfigs.Length];
            
            // Create all fruit data assets
            for (int i = 0; i < fruitConfigs.Length; i++)
            {
                var config = fruitConfigs[i];
                
                // Create ScriptableObject
                FruitData fruitData = ScriptableObject.CreateInstance<FruitData>();
                fruitData.fruitName = config.Item1;
                fruitData.fruitLevel = config.Item3;
                fruitData.radius = config.Item4;
                fruitData.scoreValue = config.Item5;
                
                // Load sprite
                string spritePath = $"Assets/MiniGames/Fruit Merge/Fruit Merge/{config.Item2}";
                fruitData.fruitSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                
                // Save asset
                string assetPath = $"Assets/MiniGames/Fruit Merge/FruitData/{config.Item1}.asset";
                AssetDatabase.CreateAsset(fruitData, assetPath);
                
                createdFruits[i] = fruitData;
            }
            
            // Link nextFruit references (each fruit merges into the next level)
            for (int i = 0; i < createdFruits.Length - 1; i++)
            {
                createdFruits[i].nextFruit = createdFruits[i + 1];
                EditorUtility.SetDirty(createdFruits[i]);
            }
            
            // Watermelon has no next fruit (can't merge)
            createdFruits[createdFruits.Length - 1].nextFruit = null;
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log($"Created {createdFruits.Length} fruit data assets!");
        }
    }
}
