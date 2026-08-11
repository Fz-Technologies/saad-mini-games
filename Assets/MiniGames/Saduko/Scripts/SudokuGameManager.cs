using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Main game manager for Sudoku mini game
    /// Handles game flow, timer, puzzle generation, validation, and user input
    /// Completely isolated singleton for mini game
    /// </summary>
    public class SudokuGameManager : MonoBehaviour
    {
        public static SudokuGameManager Instance { get; private set; }

        [Header("Game Board")]
        [SerializeField] private SudokuCell[,] cells = new SudokuCell[9, 9];

        [Header("UI References")]
        [SerializeField] private SudokuNumberPanel numberPanel;
        [SerializeField] private Text timerText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text highScoreText;
        [SerializeField] private SudokuLevelCompletePanel levelCompletePanel;

        [Header("Game Settings")]
        [SerializeField] private SudokuPuzzleGenerator.Difficulty currentDifficulty = SudokuPuzzleGenerator.Difficulty.Easy;
        [SerializeField] private bool autoCheckErrors = true;
        [SerializeField] private int hintsRemaining = 3;

        // Game state
        private int[,] currentPuzzle = new int[9, 9];
        private int[,] currentSolution = new int[9, 9];
        private int[,] playerBoard = new int[9, 9];
        private SudokuCell selectedCell = null;
        private bool isGameActive = false;
        private bool isPaused = false;
        private float gameTime = 0f;
        
        // Scoring
        private int currentScore = 0;
        private int highScore = 0;
        private const int POINTS_PER_CORRECT = 10;
        private const int POINTS_PER_ERROR = -5;
        private const string HIGH_SCORE_KEY = "SudokuHighScore";

        // Undo system
        private Stack<(int row, int col, int previousValue)> undoStack = new Stack<(int, int, int)>();
        private const int MAX_UNDO_STEPS = 50;

        private SudokuPuzzleGenerator puzzleGenerator;

        private void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            puzzleGenerator = new SudokuPuzzleGenerator();
        }

        private void Start()
        {
            // Load high score
            highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
            UpdateScoreDisplay();
            
            InitializeCells();
            
            // Auto-start with Easy difficulty when scene loads
            StartNewGame(currentDifficulty);
        }

        private void Update()
        {
            if (isGameActive && !isPaused)
            {
                gameTime += Time.deltaTime;
                UpdateTimerDisplay();
            }
        }
        
        private void UpdateScoreDisplay()
        {
            if (scoreText != null)
                scoreText.text = currentScore.ToString();
            
            if (highScoreText != null)
                highScoreText.text = highScore.ToString();
        }

        /// <summary>
        /// Initialize cells - use existing cells in the scene
        /// </summary>
        private void InitializeCells()
        {
            Transform board = GameObject.Find("Canvas")?.transform.Find("Board ");
            
            if (board == null)
            {
                Debug.LogError("[SudokuGameManager] Board not found!");
                return;
            }

            int foundCount = 0;
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    string cellName = $"Cell_{row}_{col}";
                    Transform cellTransform = board.Find(cellName);
                    
                    if (cellTransform != null)
                    {
                        SudokuCell cell = cellTransform.GetComponent<SudokuCell>();
                        if (cell != null)
                        {
                            cells[row, col] = cell;
                            cell.Initialize(row, col);
                            foundCount++;
                        }
                    }
                }
            }
        }


        /// <summary>
        /// Set difficulty from main menu (called externally)
        /// </summary>
        public void SetDifficulty(int difficultyLevel)
        {
            // 0 = Easy, 1 = Medium, 2 = Hard
            currentDifficulty = (SudokuPuzzleGenerator.Difficulty)difficultyLevel;
        }

        /// <summary>
        /// Get current difficulty
        /// </summary>
        public SudokuPuzzleGenerator.Difficulty GetCurrentDifficulty()
        {
            return currentDifficulty;
        }

        /// <summary>
        /// Start a new game with selected difficulty
        /// </summary>
        public void StartNewGame(SudokuPuzzleGenerator.Difficulty difficulty)
        {
            currentDifficulty = difficulty;

            var puzzleData = puzzleGenerator.GeneratePuzzle(difficulty);
            currentPuzzle = puzzleData.puzzle;
            currentSolution = puzzleData.solution;

            System.Array.Copy(currentPuzzle, playerBoard, currentPuzzle.Length);

            gameTime = 0f;
            isGameActive = true;
            isPaused = false;
            hintsRemaining = 3;
            undoStack.Clear();
            selectedCell = null;
            
            // Reset score
            currentScore = 0;
            UpdateScoreDisplay();

            UpdateAllCells();

            if (numberPanel != null)
                numberPanel.SetInteractable(true);
        }

        /// <summary>
        /// Update all cells on the board
        /// </summary>
        private void UpdateAllCells()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (cells[row, col] != null)
                    {
                        int value = currentPuzzle[row, col];
                        bool isFixed = value != 0;
                        cells[row, col].SetValue(value, isFixed);

                        // Update player-entered values
                        if (!isFixed && playerBoard[row, col] != 0)
                        {
                            cells[row, col].SetValue(playerBoard[row, col], false);
                        }
                        
                        // Force update visuals to apply transparent background
                        cells[row, col].ForceUpdateVisuals();
                    }
                }
            }

            UpdateHighlighting();
            if (autoCheckErrors)
                CheckForErrors();
        }

        /// <summary>
        /// Called when a cell is clicked
        /// </summary>
        public void OnCellClicked(SudokuCell cell)
        {
            if (!isGameActive || isPaused) return;

            // If clicking the same cell, keep it selected
            if (selectedCell == cell)
            {
                cell.Select();
                UpdateHighlighting();
                return;
            }

            // Deselect previous cell
            if (selectedCell != null)
            {
                selectedCell.Deselect();
            }

            // Select new cell
            selectedCell = cell;
            cell.Select();

            UpdateHighlighting();
        }

        /// <summary>
        /// Input a number into the selected cell
        /// </summary>
        public void InputNumber(int number)
        {
            if (selectedCell == null || !isGameActive || isPaused)
                return;

            if (selectedCell.IsFixed())
                return;

            int row = selectedCell.row;
            int col = selectedCell.col;

            if (undoStack.Count >= MAX_UNDO_STEPS)
            {
                var temp = new Stack<(int, int, int)>();
                int count = 0;
                foreach (var item in undoStack)
                {
                    if (count < MAX_UNDO_STEPS - 1)
                        temp.Push(item);
                    count++;
                }
                undoStack = new Stack<(int, int, int)>(temp);
            }

            undoStack.Push((row, col, playerBoard[row, col]));

            playerBoard[row, col] = number;
            selectedCell.SetValue(number, false);

            // Play number input sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayNumberInput();

            // Update score and play correct/wrong sound
            if (number == currentSolution[row, col])
            {
                currentScore += POINTS_PER_CORRECT;
                if (SudokuAudioManager.Instance != null)
                    SudokuAudioManager.Instance.PlayCorrectNumber();
            }
            else
            {
                currentScore += POINTS_PER_ERROR;
                if (currentScore < 0) currentScore = 0;
                if (SudokuAudioManager.Instance != null)
                    SudokuAudioManager.Instance.PlayWrongNumber();
            }
            UpdateScoreDisplay();

            UpdateHighlighting();

            if (autoCheckErrors)
            {
                CheckForErrors();
            }

            if (SudokuValidator.IsSolved(playerBoard))
            {
                OnPuzzleSolved();
            }
        }

        /// <summary>
        /// Erase the selected cell (with rewarded ad)
        /// </summary>
        public void EraseCell()
        {
            if (selectedCell == null || !isGameActive || isPaused)
                return;

            if (selectedCell.IsFixed())
                return;

            int row = selectedCell.row;
            int col = selectedCell.col;

            undoStack.Push((row, col, playerBoard[row, col]));

            playerBoard[row, col] = 0;
            selectedCell.Clear();

            // Play erase sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayErase();

            if (autoCheckErrors)
                CheckForErrors();
        }

        /// <summary>
        /// Toggle note for a number in selected cell (with rewarded ad)
        /// </summary>
        public void ToggleNote(int number)
        {
            if (selectedCell == null || !isGameActive || isPaused)
                return;

            if (selectedCell.IsFixed())
                return;

            selectedCell.ToggleNote(number);
        }

        /// <summary>
        /// Use a hint on the selected cell (with rewarded ad)
        /// </summary>
        public void UseHint()
        {
            if (selectedCell == null || !isGameActive || isPaused)
                return;

            if (selectedCell.IsFixed())
                return;

            if (hintsRemaining <= 0)
                return;

            int row = selectedCell.row;
            int col = selectedCell.col;

            int correctValue = currentSolution[row, col];

            undoStack.Push((row, col, playerBoard[row, col]));

            playerBoard[row, col] = correctValue;
            selectedCell.SetValue(correctValue, false);

            hintsRemaining--;

            // Play hint sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayHint();

            if (autoCheckErrors)
                CheckForErrors();

            if (SudokuValidator.IsSolved(playerBoard))
            {
                OnPuzzleSolved();
            }
        }

        /// <summary>
        /// Undo last move (with rewarded ad)
        /// </summary>
        public void Undo()
        {
            if (undoStack.Count == 0 || !isGameActive || isPaused)
                return;

            var (row, col, previousValue) = undoStack.Pop();

            playerBoard[row, col] = previousValue;

            if (cells[row, col] != null)
            {
                if (previousValue == 0)
                {
                    cells[row, col].Clear();
                }
                else
                {
                    cells[row, col].SetValue(previousValue, false);
                }
            }

            // Play undo sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayUndo();

            if (autoCheckErrors)
                CheckForErrors();
        }

        /// <summary>
        /// Check for errors in the current board
        /// </summary>
        private void CheckForErrors()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (cells[row, col] != null && playerBoard[row, col] != 0)
                    {
                        bool hasError = SudokuValidator.HasConflict(playerBoard, row, col);
                        cells[row, col].ShowError(hasError);
                    }
                    else if (cells[row, col] != null)
                    {
                        cells[row, col].ShowError(false);
                    }
                }
            }
        }

        /// <summary>
        /// Check if the solution is correct
        /// </summary>
        public void CheckSolution()
        {
            if (!isGameActive || isPaused)
                return;

            if (SudokuValidator.IsSolved(playerBoard))
            {
                OnPuzzleSolved();
            }
            else
            {
                CheckForErrors();
            }
        }

        /// <summary>
        /// Update cell highlighting based on selected cell
        /// </summary>
        private void UpdateHighlighting()
        {
            if (selectedCell == null)
                return;

            int selectedRow = selectedCell.row;
            int selectedCol = selectedCell.col;

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (cells[row, col] != null)
                    {
                        // Don't update the selected cell itself, it already has the selected color
                        if (cells[row, col] == selectedCell)
                            continue;
                        
                        bool isRelated = cells[row, col].IsRelatedTo(selectedRow, selectedCol);
                        cells[row, col].SetHighlight(isRelated);
                    }
                }
            }
        }



        /// <summary>
        /// Called when puzzle is solved
        /// </summary>
        private void OnPuzzleSolved()
        {
            isGameActive = false;
            
            // Play puzzle complete sound
            if (SudokuAudioManager.Instance != null)
                SudokuAudioManager.Instance.PlayPuzzleComplete();
            
            // Update high score
            if (currentScore > highScore)
            {
                highScore = currentScore;
                PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
                PlayerPrefs.Save();
                UpdateScoreDisplay();
            }

            if (numberPanel != null)
                numberPanel.SetInteractable(false);
            
            // Show level complete panel
            if (levelCompletePanel != null)
            {
                levelCompletePanel.ShowPanel();
            }
        }

        /// <summary>
        /// Update timer display
        /// </summary>
        private void UpdateTimerDisplay()
        {
            if (timerText != null)
            {
                timerText.text = FormatTime(gameTime);
            }
        }

        /// <summary>
        /// Format time as MM:SS
        /// </summary>
        private string FormatTime(float time)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            return $"{minutes:00}:{seconds:00}";
        }


    }
}
