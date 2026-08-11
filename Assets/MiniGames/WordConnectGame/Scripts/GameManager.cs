namespace MiniGame_WordConnect
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelGenerator levelGenerator;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private WordListUI wordListUI;
        [SerializeField] private Text wordListText;
        // [SerializeField] private LevelCompleteEffect levelCompleteEffect; // REMOVED - Using panel only
        [SerializeField] private LevelCompletePanel levelCompletePanel;
        [SerializeField] private Text levelNumberText;
        [SerializeField] private Text wordCountText;
        [SerializeField] private Text timerText;
        [SerializeField] private Button hintButton;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject revivePanel;
        [SerializeField] private CircularCountdownTimer circularCountdownTimer;
        [SerializeField] private ParticleManager particleManager;
        [SerializeField] private CameraShake cameraShake;
        [SerializeField] private FloatingText floatingText;

        private int currentLevel = 0;
        private LevelData currentLevelData;
        private List<string> foundWords = new List<string>();
        private List<string> wordsUsedInCurrentLevel = new List<string>();
        private List<string> allUsedWordsEver = new List<string>();
        private float timeRemaining;
        private bool timerRunning = false;
        private List<TileView> currentHintTiles = new List<TileView>();
        private bool isLevelCompleting = false; // Flag to prevent duplicate level complete

        // Revive system
        private float savedTimeRemaining;

        void Start()
        {
            if (hintButton != null)
            {
                hintButton.onClick.AddListener(OnHintButtonClicked);
            }
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            if (revivePanel != null)
            {
                revivePanel.SetActive(false);
            }
            if (levelCompletePanel != null)
            {
                levelCompletePanel.Initialize(this);
            }
            LoadLevel(0);
        }

        void Update()
        {
            if (timerRunning)
            {
                timeRemaining -= Time.deltaTime;
                if (timeRemaining <= 0)
                {
                    timeRemaining = 0;
                    timerRunning = false;
                    OnTimeUp();
                }
                UpdateTimerDisplay();
            }
        }

        public void LoadLevel(int levelNumber)
        {
            currentLevel = levelNumber;
            wordsUsedInCurrentLevel.Clear();
            foundWords.Clear();
            isLevelCompleting = false; // Reset flag when loading new level

            // Generate level
            currentLevelData = levelGenerator.GenerateLevel(levelNumber, allUsedWordsEver);
            
            // Add words to the global used list
            foreach (string word in currentLevelData.targetWords)
            {
                if (!allUsedWordsEver.Contains(word))
                {
                    allUsedWordsEver.Add(word);
                }
                wordsUsedInCurrentLevel.Add(word);
            }

            // Build UI
            gridManager.BuildGrid(currentLevelData);
            
            // Update word list display with colors
            if (wordListText != null)
            {
                UpdateWordListDisplay();
            }

            // Update level display
            if (levelNumberText != null)
            {
                levelNumberText.text = $"LEVEL {levelNumber}";
            }

            // Update word count
            UpdateWordCount();

            // Start timer
            StartTimer();
        }

        private void UpdateWordListDisplay()
        {
            if (wordListText == null) return;

            // Define colors for each word
            Color[] wordColors = new Color[]
            {
                new Color(0f, 118f/255f, 1f), // Blue
                new Color(56f/255f, 178f/255f, 28f/255f), // Green
                new Color(1f, 87f/255f, 61f/255f), // Red/Orange
                new Color(1f, 165f/255f, 0f), // Orange
                new Color(138f/255f, 43f/255f, 226f/255f), // Purple
                new Color(1f, 20f/255f, 147f/255f) // Pink
            };

            List<string> displayWords = new List<string>();
            for (int i = 0; i < currentLevelData.targetWords.Count; i++)
            {
                string word = currentLevelData.targetWords[i];
                Color color = wordColors[i % wordColors.Length];
                string hexColor = ColorUtility.ToHtmlStringRGB(color);
                
                if (foundWords.Contains(word))
                {
                    // Found words shown in gray
                    displayWords.Add($"<color=#808080>{word}</color>");
                }
                else
                {
                    displayWords.Add($"<color=#{hexColor}>{word}</color>");
                }
            }
            wordListText.text = string.Join(" | ", displayWords);
            
            // Dynamically adjust font size based on content
            AdjustWordListFontSize();
        }
        
        private void AdjustWordListFontSize()
        {
            if (wordListText == null) return;
            
            // Get the RectTransform to know the available width
            RectTransform rectTransform = wordListText.GetComponent<RectTransform>();
            if (rectTransform == null) return;
            
            float availableWidth = rectTransform.rect.width;
            
            // Adjust font size based on number of words
            int wordCount = currentLevelData.targetWords.Count;
            int baseFontSize = 80;
            int minFontSize = 35;
            
            // Scale down font size based on word count
            int adjustedFontSize = baseFontSize;
            
            if (wordCount <= 2)
            {
                adjustedFontSize = 80; // Large for 1-2 words
            }
            else if (wordCount == 3)
            {
                adjustedFontSize = 70; // Medium-large for 3 words
            }
            else if (wordCount == 4)
            {
                adjustedFontSize = 60; // Medium for 4 words
            }
            else if (wordCount == 5)
            {
                adjustedFontSize = 52; // Medium-small for 5 words
            }
            else if (wordCount == 6)
            {
                adjustedFontSize = 46; // Small for 6 words
            }
            else
            {
                // For 7+ words, calculate dynamically
                adjustedFontSize = Mathf.Max(minFontSize, 80 - (wordCount - 2) * 7);
            }
            
            // Apply the font size
            wordListText.fontSize = adjustedFontSize;
            
            // Disable horizontal overflow to prevent text going outside
            wordListText.horizontalOverflow = HorizontalWrapMode.Wrap;
            
            // Use TextGenerator to verify it fits
            TextGenerator textGen = new TextGenerator();
            TextGenerationSettings settings = wordListText.GetGenerationSettings(new Vector2(availableWidth, rectTransform.rect.height));
            settings.fontSize = adjustedFontSize;
            settings.horizontalOverflow = HorizontalWrapMode.Wrap;
            
            float actualWidth = textGen.GetPreferredWidth(wordListText.text, settings);
            
            // If still overflowing after wrapping, reduce font size further
            int iterations = 0;
            while (actualWidth > availableWidth && adjustedFontSize > minFontSize && iterations < 15)
            {
                adjustedFontSize -= 3;
                adjustedFontSize = Mathf.Max(adjustedFontSize, minFontSize);
                settings.fontSize = adjustedFontSize;
                actualWidth = textGen.GetPreferredWidth(wordListText.text, settings);
                iterations++;
            }
            
            wordListText.fontSize = adjustedFontSize;
        }

        private void UpdateWordCount()
        {
            if (wordCountText != null)
            {
                wordCountText.text = $"{foundWords.Count}/{currentLevelData.targetWords.Count}";
            }
        }

        private void StartTimer()
        {
            // Calculate time based on level
            if (currentLevel <= 10)
            {
                timeRemaining = 120f; // 2 minutes
            }
            else if (currentLevel <= 20)
            {
                timeRemaining = 90f; // 1:30 minutes
            }
            else if (currentLevel <= 30)
            {
                timeRemaining = 60f; // 1 minute
            }
            else
            {
                timeRemaining = 45f; // 45 seconds
            }
            
            timerRunning = true;
            UpdateTimerDisplay();
        }

        private void UpdateTimerDisplay()
        {
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(timeRemaining / 60f);
                int seconds = Mathf.FloorToInt(timeRemaining % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
                
                // Start warning sound when 10 seconds left
                if (timeRemaining <= 10f && timeRemaining > 0f && timerRunning)
                {
                    if (AudioManager.Instance != null && !AudioManager.Instance.GetComponent<AudioSource>().isPlaying)
                    {
                        AudioManager.Instance.StartTimerWarning();
                    }
                }
            }
        }

        private void OnTimeUp()
        {
            // Save state for potential revive
            savedTimeRemaining = GetInitialTimeForLevel(currentLevel);
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopTimerWarning();
                AudioManager.Instance.PlayTimeUp();
            }
            
            // Show revive panel with countdown instead of game over immediately
            if (revivePanel != null)
            {
                revivePanel.SetActive(true);
                
                // Start the circular countdown timer
                if (circularCountdownTimer != null)
                {
                    circularCountdownTimer.StartCountdown(OnReviveCountdownComplete);
                }
                else
                {
                    // Fallback: Show game over after 5 seconds if no timer
                    StartCoroutine(ShowGameOverAfterDelay(5f));
                }
            }
            else
            {
                // Fallback: Show game over immediately if no revive panel
                if (gameOverPanel != null)
                {
                    gameOverPanel.SetActive(true);
                }
            }
        }
        
        private IEnumerator ShowGameOverAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            OnReviveCountdownComplete();
        }
        
        /// <summary>
        /// Called when the revive countdown reaches 0
        /// </summary>
        private void OnReviveCountdownComplete()
        {
            // Hide revive panel
            if (revivePanel != null)
            {
                revivePanel.SetActive(false);
            }
            
            // Show game over panel
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }

        private float GetInitialTimeForLevel(int level)
        {
            if (level <= 10)
            {
                return 120f; // 2 minutes
            }
            else if (level <= 20)
            {
                return 90f; // 1:30 minutes
            }
            else if (level <= 30)
            {
                return 60f; // 1 minute
            }
            else
            {
                return 45f; // 45 seconds
            }
        }

        /// <summary>
        /// Revive the player by watching a rewarded ad
        /// </summary>
        public void OnReviveButtonClicked()
        {
            Debug.Log("[WordConnect] ===== REVIVE BUTTON CLICKED =====");

            Debug.Log($"[WordConnect] Can revive: Unlimited");
            
            // Try to find AdManager if Instance is null
            AdManager adManager = AdManager.Instance;
            if (adManager == null)
            {
                Debug.LogWarning("[WordConnect] AdManager.Instance is null, searching for AdManager in scene...");
                adManager = FindFirstObjectByType<AdManager>();
            }
            
            Debug.Log($"[WordConnect] AdManager exists: {adManager != null}");

            if (adManager != null)
            {
                bool isAdReady = adManager.IsRewardedAdReady();
                Debug.Log($"[WordConnect] Rewarded ad ready: {isAdReady}");
                
                if (!isAdReady)
                {
                    Debug.LogWarning("[WordConnect] ⚠️ Rewarded ad is not ready yet. Trying to load...");
                    adManager.LoadRewardedAd();
                    // Show message to user that ad is loading
                    return;
                }

                Debug.Log("[WordConnect] Showing rewarded ad...");
                adManager.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        Debug.Log("[WordConnect] ✅ Revive ad watched - restoring game");
                        RevivePlayer();
                    },
                    onFailed: () =>
                    {
                        Debug.Log("[WordConnect] ❌ Revive ad failed or skipped");
                        // Keep game over panel open
                    }
                );
            }
            else
            {
                Debug.LogError("[WordConnect] ❌ AdManager not found in scene! Make sure AdManager exists in the scene or is loaded from MainMenu.");
                // Fallback: Just revive without ad (for testing)
                Debug.LogWarning("[WordConnect] ⚠️ FALLBACK: Reviving without ad (testing only)");
                RevivePlayer();
            }
        }

        private void RevivePlayer()
        {
            // Stop the countdown timer if still running
            if (circularCountdownTimer != null)
            {
                circularCountdownTimer.StopCountdown();
            }
            
            // Hide revive panel
            if (revivePanel != null)
            {
                revivePanel.SetActive(false);
            }
            
            // Restore time
            timeRemaining = savedTimeRemaining;
            timerRunning = true;

            // Hide game over panel (in case it was shown)
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            // Play revival sound/effect
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayLevelComplete(); // Reuse success sound
            }

            Debug.Log($"[WordConnect] Player revived! Time restored to {timeRemaining}s. Unlimited revives available.");
        }

        public void RestartGame()
        {
            // Show ad before restarting
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitial();
            }
            
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            allUsedWordsEver.Clear();
            LoadLevel(0);
        }

        public void OnWordSubmitted(string word, List<TileView> selectedTiles)
        {
            word = word.ToUpper();

            // Check if word is valid and not already found
            if (currentLevelData.targetWords.Contains(word) && !foundWords.Contains(word))
            {
                // Valid word found!
                foundWords.Add(word);
                gridManager.MarkTilesAsFound(selectedTiles);
                
                // Play correct word sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayWordCorrect();
                }
                
                // Camera shake for correct word
                if (cameraShake != null)
                {
                    cameraShake.Shake(0.2f, 0.1f);
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayCameraShake();
                    }
                }
                
                // Show floating text
                if (floatingText != null && selectedTiles.Count > 0)
                {
                    Vector3 centerPos = Vector3.zero;
                    foreach (TileView tile in selectedTiles)
                    {
                        centerPos += tile.transform.position;
                    }
                    centerPos /= selectedTiles.Count;
                    
                    int points = word.Length * 10;
                    floatingText.ShowFloatingText($"+{points}!", centerPos, new Color(1f, 0.84f, 0f));
                    
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayScorePopup();
                    }
                }
                
                // Update word list display
                UpdateWordListDisplay();
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayWordListUpdate();
                }
                
                // Update word count with animation
                UpdateWordCount();
                StartCoroutine(AnimateWordCount());

                // Check if level is complete
                if (foundWords.Count == currentLevelData.targetWords.Count && !isLevelCompleting)
                {
                    isLevelCompleting = true; // Set flag to prevent duplicate calls
                    timerRunning = false;
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.StopTimerWarning();
                    }
                    StartCoroutine(OnLevelCompleteCoroutine());
                }
            }
            else
            {
                // Invalid or already found
                gridManager.FlashTilesWrong(selectedTiles);
                
                // Play wrong word sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayWordWrong();
                }
                
                // Small shake for wrong word
                if (cameraShake != null)
                {
                    cameraShake.Shake(0.15f, 0.05f);
                }
            }
        }

        private IEnumerator AnimateWordCount()
        {
            if (wordCountText == null) yield break;

            // Play sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWordCountUpdate();
            }

            Vector3 originalScale = wordCountText.transform.localScale;
            float duration = 0.2f;
            float elapsed = 0f;

            // Scale up
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                wordCountText.transform.localScale = Vector3.Lerp(originalScale, originalScale * 1.3f, t);
                yield return null;
            }

            // Scale back
            elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                wordCountText.transform.localScale = Vector3.Lerp(originalScale * 1.3f, originalScale, t);
                yield return null;
            }

            wordCountText.transform.localScale = originalScale;
        }

        private IEnumerator OnLevelCompleteCoroutine()
        {
            timerRunning = false;

            // Play level complete sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayLevelComplete();
                AudioManager.Instance.PlayConfettiBurst();
            }

            // Spawn celebration particles
            if (particleManager != null)
            {
                particleManager.SpawnLevelCompleteParticles();
            }

            // Big camera shake
            if (cameraShake != null)
            {
                cameraShake.Shake(0.5f, 0.2f);
            }

            // Short delay for particles and effects to be visible
            yield return new WaitForSeconds(0.5f);

            // Play transition sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayLevelTransition();
            }

            // Show level complete panel (NO overlay effect - removed to prevent double panels)
            if (levelCompletePanel != null)
            {
                levelCompletePanel.ShowPanel();
            }
            else
            {
                // Fallback: Load next level automatically if panel doesn't exist
                LoadLevel(currentLevel + 1);
            }
        }
        
        public void LoadNextLevel()
        {
            LoadLevel(currentLevel + 1);
        }

        public void OnHintButtonClicked()
        {
            // MUST show rewarded ad before giving hint
            if (AdManager.Instance != null)
            {
                Debug.Log("[WordConnect] Showing REWARDED ad for hint button");
                
                // Check if rewarded ad is ready
                if (AdManager.Instance.IsRewardedAdReady())
                {
                    // Show rewarded ad and only provide hint after user watches it
                    AdManager.Instance.ShowRewardedAd(
                        onRewarded: () =>
                        {
                            Debug.Log("[WordConnect] ✅ User watched rewarded ad - providing hint");
                            ProvideHint();
                        },
                        onFailed: () =>
                        {
                            Debug.Log("[WordConnect] ❌ User did not watch ad - no hint provided");
                            // Optionally show a message to the user
                        }
                    );
                }
                else
                {
                    Debug.LogWarning("[WordConnect] ⚠️ Rewarded ad not ready - cannot provide hint");
                    // Optionally show a message: "Ad not available, please try again"
                }
            }
            else
            {
                Debug.LogWarning("[WordConnect] AdManager not found - providing hint anyway");
                ProvideHint();
            }
        }
        
        /// <summary>
        /// Provides a hint to the player after they've watched the rewarded ad
        /// </summary>
        private void ProvideHint()
        {
            // Play hint button sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayHintButton();
            }
            
            // Find a word that hasn't been found yet
            List<string> unfoundWords = new List<string>();
            foreach (string word in currentLevelData.targetWords)
            {
                if (!foundWords.Contains(word))
                {
                    unfoundWords.Add(word);
                }
            }

            if (unfoundWords.Count == 0)
            {
                Debug.Log("[WordConnect] No unfound words - all words already found");
                return;
            }

            // Pick a random unfound word
            string hintWord = unfoundWords[Random.Range(0, unfoundWords.Count)];
            
            // Find tiles for this word
            StartCoroutine(ShowHintForWord(hintWord));
        }

        private IEnumerator ShowHintForWord(string word)
        {
            // Find the word in the grid
            List<TileView> wordTiles = FindWordTilesInGrid(word);
            
            if (wordTiles.Count > 0)
            {
                // Store original colors
                List<Color> originalColors = new List<Color>();
                foreach (TileView tile in wordTiles)
                {
                    SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        originalColors.Add(sr.color);
                        // Change to brown
                        sr.color = new Color(0.6f, 0.4f, 0.2f, 1f);
                    }
                }

                // Wait 1.5 seconds
                yield return new WaitForSeconds(1.5f);

                // Restore original colors
                for (int i = 0; i < wordTiles.Count; i++)
                {
                    SpriteRenderer sr = wordTiles[i].GetComponent<SpriteRenderer>();
                    if (sr != null && i < originalColors.Count)
                    {
                        sr.color = originalColors[i];
                    }
                }
            }
        }

        private List<TileView> FindWordTilesInGrid(string word)
        {
            List<TileView> tiles = new List<TileView>();
            
            // Search in all 8 directions from each position
            for (int row = 0; row < currentLevelData.gridRows; row++)
            {
                for (int col = 0; col < currentLevelData.gridCols; col++)
                {
                    // Try all 8 directions
                    int[] dRow = { -1, -1, -1, 0, 0, 1, 1, 1 };
                    int[] dCol = { -1, 0, 1, -1, 1, -1, 0, 1 };

                    for (int dir = 0; dir < 8; dir++)
                    {
                        List<TileView> currentPath = new List<TileView>();
                        bool found = true;

                        for (int i = 0; i < word.Length; i++)
                        {
                            int newRow = row + dRow[dir] * i;
                            int newCol = col + dCol[dir] * i;

                            if (newRow < 0 || newRow >= currentLevelData.gridRows || 
                                newCol < 0 || newCol >= currentLevelData.gridCols)
                            {
                                found = false;
                                break;
                            }

                            TileView tile = gridManager.GetTile(newRow, newCol);
                            if (tile == null || tile.Letter != word[i])
                            {
                                found = false;
                                break;
                            }

                            currentPath.Add(tile);
                        }

                        if (found && currentPath.Count == word.Length)
                        {
                            return currentPath;
                        }
                    }
                }
            }

            return tiles;
        }
    }
}
