using UnityEngine;
using UnityEngine.UI;

namespace TubeColorFill
{
    public class DifficultyTextUpdater : MonoBehaviour
    {
        [Header("UI Reference")]
        public Text difficultyText;
        
        void Start()
        {
            UpdateDifficultyText();
        }
        
        void UpdateDifficultyText()
        {
            if (difficultyText == null)
            {
                Debug.LogWarning("Difficulty Text is not assigned!");
                return;
            }
            
            // Load difficulty from PlayerPrefs (same key as LevelGenerator)
            // DifficultyPanelManager saves as string: "Easy", "Medium", "Hard"
            string difficulty = PlayerPrefs.GetString("GameDifficulty", "Medium");
            
            // Update text with uppercase difficulty
            difficultyText.text = difficulty.ToUpper();
        }
    }
}
