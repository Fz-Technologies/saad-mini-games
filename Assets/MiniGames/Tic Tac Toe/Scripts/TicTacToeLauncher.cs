using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Call this script's SaveDifficultyAndLaunch method from a button in the main menu
    /// to save the selected difficulty before loading the Tic Tac Toe scene.
    /// </summary>
    public class TicTacToeLauncher : MonoBehaviour
    {
        /// <summary>
        /// Saves difficulty to PlayerPrefs for Tic Tac Toe
        /// </summary>
        /// <param name="difficulty">0 = Easy, 1 = Normal, 2 = Hard</param>
        public static void SaveDifficulty(int difficulty)
        {
            PlayerPrefs.SetInt("TicTacToeDifficulty", difficulty);
            PlayerPrefs.Save();
            Debug.Log($"[TicTacToe] Difficulty saved: {difficulty}");
        }
        
        /// <summary>
        /// Call this from a UI button passing the slider value
        /// </summary>
        public void SaveDifficultyFromSlider(float sliderValue)
        {
            int difficulty = Mathf.RoundToInt(sliderValue);
            SaveDifficulty(difficulty);
        }
    }
}
