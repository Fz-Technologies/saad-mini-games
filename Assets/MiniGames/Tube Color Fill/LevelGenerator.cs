using UnityEngine;
using System.Collections.Generic;

namespace TubeColorFill
{
    public class LevelGenerator : MonoBehaviour
    {
        public static LevelGenerator Instance;
        
        private int currentDifficulty = 1; // 0=Easy, 1=Medium, 2=Hard
        private int currentLevelInDifficulty = 1;
        
        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
                
            // Load difficulty from PlayerPrefs (set by DifficultyPanelManager in main menu)
            // DifficultyPanelManager saves as string: "Easy", "Medium", "Hard"
            string difficultyString = PlayerPrefs.GetString("GameDifficulty", "Medium");
            
            // Convert string to int: 0=Easy, 1=Medium, 2=Hard
            switch (difficultyString)
            {
                case "Easy":
                    currentDifficulty = 0;
                    break;
                case "Medium":
                    currentDifficulty = 1;
                    break;
                case "Hard":
                    currentDifficulty = 2;
                    break;
                default:
                    currentDifficulty = 1; // Default to Medium
                    break;
            }
        }
        
        public List<List<ColorType>> GenerateLevel(int numColors, int numTubes, int tubeCapacity)
        {
            List<List<ColorType>> level = new List<List<ColorType>>();
            
            // Create filled tubes
            List<ColorType> allColors = new List<ColorType>();
            List<ColorType> availableColors = new List<ColorType> 
            { 
                ColorType.Blue, 
                ColorType.Green, 
                ColorType.Orange, 
                ColorType.Pink, 
                ColorType.Yellow 
            };
            
            // Take only the number of colors needed
            for (int i = 0; i < numColors && i < availableColors.Count; i++)
            {
                for (int j = 0; j < tubeCapacity; j++)
                {
                    allColors.Add(availableColors[i]);
                }
            }
            
            // Shuffle colors properly
            System.Random random = new System.Random();
            for (int i = allColors.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                ColorType temp = allColors[i];
                allColors[i] = allColors[j];
                allColors[j] = temp;
            }
            
            // Calculate filled tubes (total tubes - 2 empty tubes at end)
            int filledTubes = numTubes - 2;
            int colorIndex = 0;
            
            // Distribute colors into filled tubes
            for (int i = 0; i < filledTubes; i++)
            {
                List<ColorType> tube = new List<ColorType>();
                for (int j = 0; j < tubeCapacity && colorIndex < allColors.Count; j++)
                {
                    tube.Add(allColors[colorIndex]);
                    colorIndex++;
                }
                level.Add(tube);
            }
            
            // Add exactly 2 empty tubes at the end
            level.Add(new List<ColorType>());
            level.Add(new List<ColorType>());
            
            return level;
        }
        
        public List<List<ColorType>> GenerateCurrentLevel()
        {
            switch (currentDifficulty)
            {
                case 0: // Easy
                    return GenerateEasyLevel();
                case 1: // Medium
                    return GenerateMediumLevel();
                case 2: // Hard
                    return GenerateHardLevel();
                default:
                    return GenerateMediumLevel();
            }
        }
        
        public void NextLevel()
        {
            currentLevelInDifficulty++;
            // Levels get progressively harder by design
        }
        
        public List<List<ColorType>> GenerateMediumLevel()
        {
            return GenerateLevel(5, 7, 4);
        }
        
        public List<List<ColorType>> GenerateEasyLevel()
        {
            return GenerateLevel(4, 6, 4);
        }
        
        public List<List<ColorType>> GenerateHardLevel()
        {
            return GenerateLevel(7, 9, 4);
        }
    }
}
