using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace TicTacToe
{
    public class TicTacToeGameManager : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject playerTurnTitle;
        public GameObject aiBotTurnTitle;

        [Header("Sprites")]
        public Sprite xSprite;
        public Sprite oSprite;

        [Header("Board Cells")]
        public TicTacToeCell[] cells = new TicTacToeCell[9];

        [Header("Game Settings")]
        public float aiMoveDelay = 0.5f;

        [Header("Game Over/Win Panels")]
        public GameObject gameOverPanel; // Canvas/GameOverPanel
        public GameObject levelCompletePanel; // Canvas/LevelCompletePanel

        private int[] board = new int[9]; // 0 = empty, 1 = player (X), 2 = AI (O)
        private bool isPlayerTurn = true;
        private bool gameActive = true;
        private TicTacToeAI ai;
        private Difficulty currentDifficulty;

        private void Start()
        {
            // Get difficulty from PlayerPrefs (set by MenuManager)
            int difficultyValue = PlayerPrefs.GetInt("TicTacToeDifficulty", 1); // Default to Normal
            currentDifficulty = (Difficulty)difficultyValue;

            // Initialize AI
            ai = new TicTacToeAI(currentDifficulty);

            // Initialize cells
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] != null)
                {
                    cells[i].Initialize(this, i);
                }
            }

            // Initialize board
            for (int i = 0; i < 9; i++)
            {
                board[i] = 0;
            }

            // Hide panels at start
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (levelCompletePanel != null) levelCompletePanel.SetActive(false);

            // Player starts first
            SetPlayerTurn(true);
        }

        public void OnCellClicked(int cellIndex)
        {
            // Validate move
            if (!gameActive || !isPlayerTurn || board[cellIndex] != 0)
                return;

            // Play cell click sound
            if (TicTacToeAudioManager.Instance != null)
                TicTacToeAudioManager.Instance.PlayCellClick();

            // Play cell click effect (particles + animation)
            if (TicTacToeGameJuice.Instance != null && cells[cellIndex] != null)
            {
                Vector3 cellWorldPos = cells[cellIndex].transform.position;
                TicTacToeGameJuice.Instance.PlayCellClickEffect(cellWorldPos, cells[cellIndex].transform);
            }

            // Make player move
            MakeMove(cellIndex, 1, xSprite);

            // Check game state
            if (CheckGameEnd())
                return;

            // Switch to AI turn
            SetPlayerTurn(false);
            
            // Play turn switch sound
            if (TicTacToeAudioManager.Instance != null)
                TicTacToeAudioManager.Instance.PlayTurnSwitch();
            
            StartCoroutine(AITurnRoutine());
        }

        private IEnumerator AITurnRoutine()
        {
            yield return new WaitForSeconds(aiMoveDelay);

            if (!gameActive)
                yield break;

            // Get AI move
            int aiMove = ai.GetMove(board);

            if (aiMove != -1)
            {
                // Play AI move sound
                if (TicTacToeAudioManager.Instance != null)
                    TicTacToeAudioManager.Instance.PlayAIMove();

                // Play AI move effect (different particle color)
                if (TicTacToeGameJuice.Instance != null && cells[aiMove] != null)
                {
                    Vector3 cellWorldPos = cells[aiMove].transform.position;
                    TicTacToeGameJuice.Instance.PlayAIMoveEffect(cellWorldPos, cells[aiMove].transform);
                }

                MakeMove(aiMove, 2, oSprite);

                // Wait a bit so player can see the AI's move before game ends
                yield return new WaitForSeconds(0.5f);

                // Check game state
                if (CheckGameEnd())
                    yield break;

                // Switch back to player
                SetPlayerTurn(true);
                
                // Play turn switch sound
                if (TicTacToeAudioManager.Instance != null)
                    TicTacToeAudioManager.Instance.PlayTurnSwitch();
            }
        }

        private void MakeMove(int cellIndex, int player, Sprite sprite)
        {
            board[cellIndex] = player;
            if (cells[cellIndex] != null)
            {
                cells[cellIndex].SetSymbol(sprite);
            }
        }

        private bool CheckGameEnd()
        {
            int winner = CheckWinner();

            if (winner != 0)
            {
                gameActive = false;
                // Hide turn indicators
                if (playerTurnTitle != null) playerTurnTitle.SetActive(false);
                if (aiBotTurnTitle != null) aiBotTurnTitle.SetActive(false);
                
                if (winner == 1)
                {
                    // Player wins!
                    Debug.Log("Player Wins!");
                    
                    // Play win sound
                    if (TicTacToeAudioManager.Instance != null)
                        TicTacToeAudioManager.Instance.PlayPlayerWin();
                    
                    // Play win celebration effect
                    if (TicTacToeGameJuice.Instance != null)
                    {
                        Vector3 centerPos = Vector3.zero; // Board center
                        TicTacToeGameJuice.Instance.PlayWinCelebration(centerPos);
                    }
                    
                    ShowLevelCompletePanel();
                }
                else
                {
                    // AI wins
                    Debug.Log("AI Wins!");
                    
                    // Play lose sound
                    if (TicTacToeAudioManager.Instance != null)
                        TicTacToeAudioManager.Instance.PlayPlayerLose();
                    
                    // Play lose effect (shake)
                    if (TicTacToeGameJuice.Instance != null)
                        TicTacToeGameJuice.Instance.AnimateLoseEffect();
                    
                    ShowGameOverPanel();
                }
                return true;
            }

            if (IsBoardFull())
            {
                gameActive = false;
                // Hide turn indicators
                if (playerTurnTitle != null) playerTurnTitle.SetActive(false);
                if (aiBotTurnTitle != null) aiBotTurnTitle.SetActive(false);
                
                Debug.Log("Draw!");
                
                // Play draw sound
                if (TicTacToeAudioManager.Instance != null)
                    TicTacToeAudioManager.Instance.PlayDraw();
                
                // For draw, show level complete (it's still a valid outcome)
                ShowLevelCompletePanel();
                return true;
            }

            return false;
        }

        private void ShowGameOverPanel()
        {
            // Play panel show sound
            if (TicTacToeAudioManager.Instance != null)
                TicTacToeAudioManager.Instance.PlayPanelShow();

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                
                // Animate panel appearance
                if (TicTacToeGameJuice.Instance != null)
                    TicTacToeGameJuice.Instance.AnimatePanelAppear(gameOverPanel.transform);
            }
        }

        private void ShowLevelCompletePanel()
        {
            // Play panel show sound
            if (TicTacToeAudioManager.Instance != null)
                TicTacToeAudioManager.Instance.PlayPanelShow();

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
                
                // Animate panel appearance
                if (TicTacToeGameJuice.Instance != null)
                    TicTacToeGameJuice.Instance.AnimatePanelAppear(levelCompletePanel.transform);
            }
        }

        /// <summary>
        /// Call this from Retry/Next button onClick events
        /// Shows ad then resets the game
        /// </summary>
        public void OnRetryOrNextButton()
        {
            // Play button click sound
            if (TicTacToeAudioManager.Instance != null)
                TicTacToeAudioManager.Instance.PlayButtonClick();

            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitialWithCallback(() =>
                {
                    // Ad closed or not available, reset game
                    HidePanelsAndResetGame();
                });
            }
            else
            {
                // No ad manager, just reset
                HidePanelsAndResetGame();
            }
        }

        private void HidePanelsAndResetGame()
        {
            // Hide both panels
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (levelCompletePanel != null) levelCompletePanel.SetActive(false);

            // Reset the game
            ResetGame();
        }

        private int CheckWinner()
        {
            int[,] winPatterns = new int[,]
            {
                {0, 1, 2}, {3, 4, 5}, {6, 7, 8}, // Rows
                {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, // Columns
                {0, 4, 8}, {2, 4, 6}             // Diagonals
            };

            for (int i = 0; i < 8; i++)
            {
                int a = board[winPatterns[i, 0]];
                int b = board[winPatterns[i, 1]];
                int c = board[winPatterns[i, 2]];

                if (a != 0 && a == b && b == c)
                    return a;
            }

            return 0;
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0) return false;
            }
            return true;
        }

        private void SetPlayerTurn(bool playerTurn)
        {
            isPlayerTurn = playerTurn;

            if (playerTurnTitle != null)
            {
                playerTurnTitle.SetActive(isPlayerTurn);
                
                // Animate turn indicator
                if (isPlayerTurn && TicTacToeGameJuice.Instance != null)
                    TicTacToeGameJuice.Instance.AnimateTurnIndicator(playerTurnTitle.transform);
            }

            if (aiBotTurnTitle != null)
            {
                aiBotTurnTitle.SetActive(!isPlayerTurn);
                
                // Animate turn indicator
                if (!isPlayerTurn && TicTacToeGameJuice.Instance != null)
                    TicTacToeGameJuice.Instance.AnimateTurnIndicator(aiBotTurnTitle.transform);
            }
        }

        private void ResetGame()
        {
            // Clear board
            for (int i = 0; i < 9; i++)
            {
                board[i] = 0;
                if (cells[i] != null)
                {
                    cells[i].Clear();
                }
            }

            gameActive = true;
            SetPlayerTurn(true);
        }
    }
}
