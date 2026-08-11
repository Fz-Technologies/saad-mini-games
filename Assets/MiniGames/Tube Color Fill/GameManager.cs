using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace TubeColorFill
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        
        [Header("Test Tubes")]
        public List<TestTubeController> tubes = new List<TestTubeController>();
        public TestTubeController lockedTube;
        public TestTubeController unlockedTube;
        public GameObject tubesContainer; // Container to hide when win panel shows
        
        [Header("UI Buttons")]
        public Button undoButton;
        public Button hintButton;
        public Button restartButton;
        public Button homeButton;
        public Button nextLevelButton;
        public GameObject winPanel;
        
        [Header("Color Sprites")]
        public Sprite blueLayer1;
        public Sprite blueLayer2;
        public Sprite blueLayer3;
        public Sprite blueLayer4;
        public Sprite greenLayer1;
        public Sprite greenLayer2;
        public Sprite greenLayer3;
        public Sprite greenLayer4;
        public Sprite orangeLayer1;
        public Sprite orangeLayer2;
        public Sprite orangeLayer3;
        public Sprite orangeLayer4;
        public Sprite pinkLayer1;
        public Sprite pinkLayer2;
        public Sprite pinkLayer3;
        public Sprite pinkLayer4;
        public Sprite yellowLayer1;
        public Sprite yellowLayer2;
        public Sprite yellowLayer3;
        public Sprite yellowLayer4;
        
        [Header("Game State")]
        public int hintsRemaining = 3;
        public Text hintText;
        
        private TestTubeController selectedTube;
        private Stack<GameMove> moveHistory = new Stack<GameMove>();
        private bool isAnimating = false;
        
        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }
        
        void Start()
        {
            SetupTubes();
            SetupUI();
            StartNewGame();
        }
        
        void SetupTubes()
        {
            for (int i = 0; i < tubes.Count; i++)
            {
                tubes[i].Setup(i);
            }
        }
        
        void SetupUI()
        {
            if (undoButton != null)
                undoButton.onClick.AddListener(UndoMove);
            
            if (hintButton != null)
                hintButton.onClick.AddListener(ShowHint);
            
            if (restartButton != null)
                restartButton.onClick.AddListener(RestartGame);
            
            if (homeButton != null)
                homeButton.onClick.AddListener(GoHome);
            
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(NextLevel);
            
            if (winPanel != null)
                winPanel.SetActive(false);
            
            UpdateHintText();
        }
        
        public void StartNewGame()
        {
            ClearAllTubes();
            moveHistory.Clear();
            selectedTube = null;
            
            // Show tubes container if it was hidden
            if (tubesContainer != null)
                tubesContainer.SetActive(true);
            
            // Ensure tube 8 is in locked state at game start
            // Only lock if the unlocked tube is currently active
            if (unlockedTube != null && unlockedTube.gameObject.activeSelf)
            {
                // Don't auto-lock on first start, but do lock on restart
                // This preserves the unlock across restart but locks on next level
            }
            
            // Generate a level based on difficulty
            if (LevelGenerator.Instance != null)
            {
                List<List<ColorType>> levelData = LevelGenerator.Instance.GenerateCurrentLevel();
                
                // Apply level data to tubes (only active tubes in the list)
                for (int i = 0; i < levelData.Count && i < tubes.Count; i++)
                {
                    foreach (ColorType color in levelData[i])
                    {
                        tubes[i].AddColor(color);
                    }
                }
            }
            
            UpdateAllVisuals();
        }
        
        void ClearAllTubes()
        {
            foreach (TestTubeController tube in tubes)
            {
                tube.colors.Clear();
                tube.UpdateVisuals();
            }
        }
        
        void UpdateAllVisuals()
        {
            foreach (TestTubeController tube in tubes)
            {
                tube.UpdateVisuals();
            }
        }
        
        public void OnTubeClicked(TestTubeController clickedTube)
        {
            if (isAnimating) return;
            
            if (selectedTube == null)
            {
                // First selection
                if (!clickedTube.IsEmpty())
                {
                    selectedTube = clickedTube;
                    selectedTube.SetSelected(true);
                    
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySelectSound();
                }
            }
            else
            {
                if (clickedTube == selectedTube)
                {
                    // Deselect
                    selectedTube.SetSelected(false);
                    selectedTube = null;
                }
                else
                {
                    // Try to pour
                    if (CanPour(selectedTube, clickedTube))
                    {
                        // Deselect BEFORE starting animation
                        selectedTube.SetSelected(false);
                        TestTubeController fromTube = selectedTube;
                        selectedTube = null;
                        
                        PourLiquid(fromTube, clickedTube);
                        
                        if (AudioManager.Instance != null)
                            AudioManager.Instance.PlayPourSound();
                        
                        CheckWinCondition();
                    }
                    else
                    {
                        // Invalid move
                        if (AudioManager.Instance != null)
                            AudioManager.Instance.PlayInvalidMove();
                        
                        selectedTube.SetSelected(false);
                        selectedTube = null;
                    }
                }
            }
        }
        
        bool CanPour(TestTubeController from, TestTubeController to)
        {
            // Cannot pour from empty tube
            if (from.IsEmpty()) return false;
            
            // Cannot pour into full tube
            if (to.IsFull()) return false;
            
            // Can pour into empty tube
            if (to.IsEmpty()) return true;
            
            // Can only pour if top colors match
            return from.GetTopColor() == to.GetTopColor();
        }
        
        void PourLiquid(TestTubeController from, TestTubeController to)
        {
            isAnimating = true;
            
            ColorType pourColor = from.GetTopColor();
            int pourCount = Mathf.Min(from.GetTopColorCount(), to.capacity - to.colors.Count);
            
            List<ColorType> movedColors = new List<ColorType>();
            
            // Start animation
            if (PourAnimation.Instance != null)
            {
                StartCoroutine(PourAnimation.Instance.AnimatePour(from, to, () =>
                {
                    // After animation, update the actual colors
                    for (int i = 0; i < pourCount; i++)
                    {
                        ColorType color = from.RemoveTopColor();
                        to.AddColor(color);
                        movedColors.Add(color);
                    }
                    
                    // Save move for undo
                    GameMove move = new GameMove(from.tubeIndex, to.tubeIndex, movedColors);
                    moveHistory.Push(move);
                    
                    UpdateAllVisuals();
                    isAnimating = false;
                    
                    // Check win condition after animation completes
                    CheckWinCondition();
                }));
            }
            else
            {
                // Fallback without animation
                for (int i = 0; i < pourCount; i++)
                {
                    ColorType color = from.RemoveTopColor();
                    to.AddColor(color);
                    movedColors.Add(color);
                }
                
                GameMove move = new GameMove(from.tubeIndex, to.tubeIndex, movedColors);
                moveHistory.Push(move);
                
                UpdateAllVisuals();
                isAnimating = false;
                
                // Check win condition after pour completes
                CheckWinCondition();
            }
        }
        
        public void UndoMove()
        {
            if (moveHistory.Count == 0) return;
            
            GameMove lastMove = moveHistory.Pop();
            TestTubeController fromTube = tubes[lastMove.fromTubeIndex];
            TestTubeController toTube = tubes[lastMove.toTubeIndex];
            
            // Reverse the move
            for (int i = lastMove.movedColors.Count - 1; i >= 0; i--)
            {
                toTube.RemoveTopColor();
                fromTube.AddColor(lastMove.movedColors[i]);
            }
            
            // Play undo sound
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayUndoSound();
            
            UpdateAllVisuals();
        }
        
        public void ShowHint()
        {
            if (hintsRemaining <= 0) return;
            
            hintsRemaining--;
            UpdateHintText();
            
            // Simple hint: find first valid move
            for (int i = 0; i < tubes.Count; i++)
            {
                if (tubes[i].IsEmpty()) continue;
                
                for (int j = 0; j < tubes.Count; j++)
                {
                    if (i == j) continue;
                    
                    if (CanPour(tubes[i], tubes[j]))
                    {
                        // Highlight these tubes briefly
                        StartCoroutine(HighlightHint(tubes[i], tubes[j]));
                        return;
                    }
                }
            }
        }
        
        System.Collections.IEnumerator HighlightHint(TestTubeController from, TestTubeController to)
        {
            from.SetSelected(true);
            yield return new WaitForSeconds(0.5f);
            to.SetSelected(true);
            yield return new WaitForSeconds(1.0f);
            from.SetSelected(false);
            to.SetSelected(false);
        }
        
        void UpdateHintText()
        {
            if (hintText != null)
            {
                hintText.text = hintsRemaining.ToString();
            }
        }
        
        public void RestartGame()
        {
            StartNewGame();
        }
        
        public void GoHome()
        {
            // Load main menu scene
            Debug.Log("Go to home menu");
        }
        
        public void OnLockedTubeClicked()
        {
            Debug.Log("[TubeColorFill] Locked tube clicked - showing rewarded ad to unlock");
            
            if (AdManager.Instance != null && AdManager.Instance.IsRewardedAdReady())
            {
                AdManager.Instance.ShowRewardedAd(
                    onRewarded: () =>
                    {
                        Debug.Log("[TubeColorFill] ✅ Rewarded ad watched - unlocking tube 8");
                        UnlockTube8();
                    },
                    onFailed: () =>
                    {
                        Debug.Log("[TubeColorFill] ❌ Rewarded ad failed or skipped");
                    }
                );
            }
            else
            {
                Debug.LogWarning("[TubeColorFill] AdManager not available or rewarded ad not ready");
                // For testing, unlock anyway
                #if UNITY_EDITOR
                Debug.Log("[TubeColorFill] EDITOR MODE: Unlocking tube without ad");
                UnlockTube8();
                #endif
            }
        }
        
        private void UnlockTube8()
        {
            // Hide locked tube
            if (lockedTube != null)
            {
                lockedTube.gameObject.SetActive(false);
            }
            
            // Show unlocked tube
            if (unlockedTube != null)
            {
                unlockedTube.gameObject.SetActive(true);
                
                // Make sure it's properly set up in the tubes list if not already
                if (!tubes.Contains(unlockedTube))
                {
                    tubes.Add(unlockedTube);
                    unlockedTube.Setup(tubes.Count - 1);
                }
            }
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySelectSound();
        }
        
        private void LockTube8()
        {
            // Show locked tube
            if (lockedTube != null)
            {
                lockedTube.gameObject.SetActive(true);
            }
            
            // Hide unlocked tube
            if (unlockedTube != null)
            {
                unlockedTube.gameObject.SetActive(false);
                
                // Remove from tubes list
                if (tubes.Contains(unlockedTube))
                {
                    tubes.Remove(unlockedTube);
                }
            }
        }
        
        void CheckWinCondition()
        {
            int sortedCount = 0;
            int emptyCount = 0;
            
            foreach (TestTubeController tube in tubes)
            {
                if (tube.IsEmpty())
                {
                    emptyCount++;
                    continue;
                }
                
                // Must be full (4 layers) and all same color
                if (tube.IsSorted() && tube.colors.Count == 4)
                {
                    sortedCount++;
                }
                else
                {
                    // Still has mixed colors or not full
                    return;
                }
            }
            
            // Win condition: All tubes must be either:
            // 1. Fully sorted (4 layers of same color), OR
            // 2. Empty
            // There should be NO tubes with mixed colors or partial fills
            
            // Check if we have at least one sorted tube and at least one empty tube
            if (sortedCount > 0 && emptyCount > 0)
            {
                ShowWinScreen();
            }
        }
        
        void ShowWinScreen()
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWinSound();
            
            // Hide tubes container to prevent rendering overlap
            if (tubesContainer != null)
                tubesContainer.SetActive(false);
            
            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }
        }
        
        public void NextLevel()
        {
            if (winPanel != null)
                winPanel.SetActive(false);
            
            // Re-lock tube 8 for next level
            LockTube8();
            
            // Tell level generator to advance to next level
            if (LevelGenerator.Instance != null)
                LevelGenerator.Instance.NextLevel();
            
            StartNewGame();
        }
        
        public Sprite GetColorSprite(ColorType color, int layerNum)
        {
            switch (color)
            {
                case ColorType.Blue:
                    if (layerNum == 1) return blueLayer1;
                    if (layerNum == 2) return blueLayer2;
                    if (layerNum == 3) return blueLayer3;
                    if (layerNum == 4) return blueLayer4;
                    break;
                case ColorType.Green:
                    if (layerNum == 1) return greenLayer1;
                    if (layerNum == 2) return greenLayer2;
                    if (layerNum == 3) return greenLayer3;
                    if (layerNum == 4) return greenLayer4;
                    break;
                case ColorType.Orange:
                    if (layerNum == 1) return orangeLayer1;
                    if (layerNum == 2) return orangeLayer2;
                    if (layerNum == 3) return orangeLayer3;
                    if (layerNum == 4) return orangeLayer4;
                    break;
                case ColorType.Pink:
                    if (layerNum == 1) return pinkLayer1;
                    if (layerNum == 2) return pinkLayer2;
                    if (layerNum == 3) return pinkLayer3;
                    if (layerNum == 4) return pinkLayer4;
                    break;
                case ColorType.Yellow:
                    if (layerNum == 1) return yellowLayer1;
                    if (layerNum == 2) return yellowLayer2;
                    if (layerNum == 3) return yellowLayer3;
                    if (layerNum == 4) return yellowLayer4;
                    break;
            }
            return null;
        }
    }
}
