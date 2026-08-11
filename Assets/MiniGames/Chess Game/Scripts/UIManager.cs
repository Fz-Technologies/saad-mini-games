namespace MiniGame_Chess
{
    using UnityEngine;
    using UnityEngine.UI;
    using System;

    /// <summary>
    /// Manages the game UI
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public Text turnText;
        public Text statusText;
        public Button restartButton;
        public GameObject promotionPanel;
        public Button queenButton;
        public Button rookButton;
        public Button bishopButton;
        public Button knightButton;
        public GameObject difficultyPanel;
        public Button easyButton;
        public Button hardButton;
        public Button extremeButton;
        
        // Turn indicator images
        public GameObject whiteTurnIndicator;
        public GameObject blackTurnIndicator;

        private Action<PieceType> onPromotionChoice;
        private GameManager gameManager;

        /// <summary>
        /// Set references to managers
        /// </summary>
        public void SetReferences(GameManager gm)
        {
            gameManager = gm;
        }

        private void Start()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(OnRestartClicked);
            }

            if (queenButton != null)
                queenButton.onClick.AddListener(() => OnPromotionSelected(PieceType.Queen));
            if (rookButton != null)
                rookButton.onClick.AddListener(() => OnPromotionSelected(PieceType.Rook));
            if (bishopButton != null)
                bishopButton.onClick.AddListener(() => OnPromotionSelected(PieceType.Bishop));
            if (knightButton != null)
                knightButton.onClick.AddListener(() => OnPromotionSelected(PieceType.Knight));

            if (easyButton != null)
                easyButton.onClick.AddListener(() => OnDifficultySelected(AIDifficulty.Easy));
            if (hardButton != null)
                hardButton.onClick.AddListener(() => OnDifficultySelected(AIDifficulty.Hard));
            if (extremeButton != null)
                extremeButton.onClick.AddListener(() => OnDifficultySelected(AIDifficulty.Extreme));

            HidePromotionPanel();
            
            // Initialize turn indicators (White starts first)
            if (whiteTurnIndicator != null)
            {
                whiteTurnIndicator.SetActive(true);
            }
            if (blackTurnIndicator != null)
            {
                blackTurnIndicator.SetActive(false);
            }
        }

        public void UpdateTurnText(PieceColor currentTurn)
        {
            if (turnText != null)
            {
                turnText.text = $"{currentTurn}'s Turn";
            }
            
            // Show/hide turn indicators
            if (whiteTurnIndicator != null)
            {
                whiteTurnIndicator.SetActive(currentTurn == PieceColor.White);
            }
            
            if (blackTurnIndicator != null)
            {
                blackTurnIndicator.SetActive(currentTurn == PieceColor.Black);
            }
        }

        public void ShowCheck(PieceColor colorInCheck)
        {
            if (statusText != null)
            {
                statusText.text = "CHECK!";
                statusText.color = Color.red;
            }
        }

        public void ShowCheckmate(PieceColor winner)
        {
            if (statusText != null)
            {
                statusText.text = $"CHECKMATE! {winner} Wins!";
                statusText.color = Color.yellow;
            }
        }

        public void ShowStalemate()
        {
            if (statusText != null)
            {
                statusText.text = "STALEMATE! Draw!";
                statusText.color = Color.gray;
            }
        }

        public void ClearStatus()
        {
            if (statusText != null)
            {
                statusText.text = "";
            }
        }

        public void ShowPromotionPanel(PieceColor color, Action<PieceType> onChoice)
        {
            onPromotionChoice = onChoice;
            
            if (promotionPanel != null)
            {
                promotionPanel.SetActive(true);
            }
        }

        public void HidePromotionPanel()
        {
            if (promotionPanel != null)
            {
                promotionPanel.SetActive(false);
            }
        }

        private void OnPromotionSelected(PieceType pieceType)
        {
            HidePromotionPanel();
            onPromotionChoice?.Invoke(pieceType);
        }

        private void OnRestartClicked()
        {
            if (gameManager != null)
            {
                gameManager.RestartGame();
            }
        }

        public void ShowDifficultySelection()
        {
            if (difficultyPanel != null)
            {
                difficultyPanel.SetActive(true);
            }
        }

        public void HideDifficultySelection()
        {
            if (difficultyPanel != null)
            {
                difficultyPanel.SetActive(false);
            }
        }

        private void OnDifficultySelected(AIDifficulty difficulty)
        {
            HideDifficultySelection();
            if (gameManager != null)
            {
                gameManager.StartGameWithDifficulty(difficulty);
            }
        }
    }
}
