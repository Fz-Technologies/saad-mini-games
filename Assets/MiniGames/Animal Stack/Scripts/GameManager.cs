using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace AnimalStack
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        
        [Header("References")]
        public AnimalSpawner animalSpawner;
        public Text scoreText;
        public Transform platform;
        public GameObject gameOverPanel;
        public Text finalScoreText;
        
        [Header("Game State")]
        public int score = 0;
        public bool gameOver = false;
        
        void Awake()
        {
            Instance = this;
        }
        
        void Start()
        {
            // Make sure game over panel is hidden at start
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            
            UpdateUI();
            SpawnNewAnimal();
        }
        
        public void OnAnimalLanded()
        {
            if (gameOver) return;
            
            // Play landing sound
            if (AnimalStackAudioManager.Instance != null)
            {
                AnimalStackAudioManager.Instance.PlayAnimalLand();
            }
            
            // Add score for successfully stacking an animal
            score++;
            
            // Play score sound
            if (AnimalStackAudioManager.Instance != null)
            {
                AnimalStackAudioManager.Instance.PlayScorePoint();
            }
            
            UpdateUI();
            
            // Spawn next animal after short delay
            Invoke("SpawnNewAnimal", 0.5f);
        }
        
        public void OnAnimalFellOff()
        {
            gameOver = true;
            
            // Play game over sound
            if (AnimalStackAudioManager.Instance != null)
            {
                AnimalStackAudioManager.Instance.PlayGameOver();
            }
            
            // Show game over panel
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            // Update final score text
            if (finalScoreText != null)
            {
                finalScoreText.text = "Score: " + score;
            }
            
            Debug.Log("Game Over! Final Score: " + score);
        }
        
        public void RetryGame()
        {
            // Play button click sound
            if (AnimalStackAudioManager.Instance != null)
            {
                AnimalStackAudioManager.Instance.PlayButtonClick();
            }
            
            // Show interstitial ad first
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitialWithCallback(() =>
                {
                    // Reload the current scene after ad
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                });
            }
            else
            {
                // No ad manager, just restart directly
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
        
        public void GoToMainMenu()
        {
            // Play button click sound
            if (AnimalStackAudioManager.Instance != null)
            {
                AnimalStackAudioManager.Instance.PlayButtonClick();
                // Stop background music when leaving game
                AnimalStackAudioManager.Instance.StopBackgroundMusic();
            }
            
            // Show interstitial ad first
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitialWithCallback(() =>
                {
                    // Load main menu after ad
                    if (LoadingManager.Instance != null)
                    {
                        LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
                    }
                    else
                    {
                        SceneManager.LoadScene("MainMenu");
                    }
                });
            }
            else
            {
                // No ad manager, go directly to main menu
                if (LoadingManager.Instance != null)
                {
                    LoadingManager.Instance.LoadSceneWithLoading("MainMenu");
                }
                else
                {
                    SceneManager.LoadScene("MainMenu");
                }
            }
        }
        
        void SpawnNewAnimal()
        {
            if (gameOver) return;
            animalSpawner.SpawnRandomAnimal();
        }
        
        void UpdateUI()
        {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + score;
            }
        }
    }
}
