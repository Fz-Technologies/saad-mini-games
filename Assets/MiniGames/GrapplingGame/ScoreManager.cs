namespace MiniGame_GrapplingHook
{
    using UnityEngine;
    using UnityEngine.UI;

    public class ScoreManager : MonoBehaviour
    {
        // Removed singleton to avoid conflicts with other mini-games
        public int score = 0;
        [SerializeField] private Text scoreText;
        
        void Start()
        {
            UpdateScoreUI();
        }
        
        public void AddScore(int amount)
        {
            score += amount;
            UpdateScoreUI();
        }
        
        void UpdateScoreUI()
        {
            if (scoreText != null)
            {
                scoreText.text = score.ToString();
            }
        }
    }
}
