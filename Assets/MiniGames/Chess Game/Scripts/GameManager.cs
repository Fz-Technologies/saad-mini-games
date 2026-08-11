namespace MiniGame_Chess
{
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using System.Collections.Generic;

    /// <summary>
    /// Main game manager - controls the chess game flow
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private PieceSpawner pieceSpawner;
        [SerializeField] private MoveExecutor moveExecutor;
        [SerializeField] private InputHandler inputHandler;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private ChessAI chessAI;
        [SerializeField] private CapturedPiecesManager capturedPiecesManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ParticleEffectsManager particleEffectsManager;

        public BoardState boardState;
        public PieceColor currentTurn;
        public GameState currentGameState;
        public bool isAIEnabled = true;

        private Move pendingPromotionMove;
        private AIDifficulty selectedDifficulty;

        private void Awake()
        {
            InitializeComponents();
        }

        private void Start()
        {
            // Find UI manager
            uiManager = FindObjectOfType<UIManager>();
            
            // Inject reference to GameManager into UIManager
            if (uiManager != null)
            {
                uiManager.SetReferences(this);
            }
            
            // Check if difficulty was set from main menu
            if (PlayerPrefs.HasKey("GameDifficulty"))
            {
                string mainMenuDifficulty = PlayerPrefs.GetString("GameDifficulty");
                Debug.Log($"GameManager: Difficulty from main menu: {mainMenuDifficulty}");
                
                // Map main menu difficulty to chess difficulty
                // Main Menu: Easy -> Chess: Easy
                // Main Menu: Medium -> Chess: Hard
                // Main Menu: Hard -> Chess: Extreme
                AIDifficulty chessDifficulty = AIDifficulty.Easy;
                
                switch (mainMenuDifficulty)
                {
                    case "Easy":
                        chessDifficulty = AIDifficulty.Easy;
                        break;
                    case "Medium":
                        chessDifficulty = AIDifficulty.Hard;
                        break;
                    case "Hard":
                        chessDifficulty = AIDifficulty.Extreme;
                        break;
                }
                
                Debug.Log($"GameManager: Starting with difficulty: {chessDifficulty}");
                StartGameWithDifficulty(chessDifficulty);
                
                // Clear the PlayerPrefs key so it doesn't affect next launch
                PlayerPrefs.DeleteKey("GameDifficulty");
                PlayerPrefs.Save();
            }
            // Skip difficulty selection if panel doesn't exist, start with Easy difficulty
            else if (uiManager != null && uiManager.difficultyPanel != null)
            {
                Debug.Log("GameManager: Showing difficulty selection");
                uiManager.ShowDifficultySelection();
            }
            else
            {
                Debug.Log("GameManager: No difficulty panel found, starting with Easy difficulty");
                StartGameWithDifficulty(AIDifficulty.Easy);
            }
        }

        /// <summary>
        /// Initialize all game components
        /// </summary>
        private void InitializeComponents()
        {
            // Add all manager components
            boardManager = gameObject.AddComponent<BoardManager>();
            pieceSpawner = gameObject.AddComponent<PieceSpawner>();
            moveExecutor = gameObject.AddComponent<MoveExecutor>();
            inputHandler = gameObject.AddComponent<InputHandler>();
            chessAI = gameObject.AddComponent<ChessAI>();
            capturedPiecesManager = gameObject.AddComponent<CapturedPiecesManager>();
            audioManager = gameObject.AddComponent<AudioManager>();
            particleEffectsManager = gameObject.AddComponent<ParticleEffectsManager>();

            // Initialize board state
            boardState = new BoardState();
            currentTurn = PieceColor.White;
            currentGameState = GameState.DifficultySelection;

            // Inject references into all components
            boardManager.SetReferences(this);
            pieceSpawner.SetReferences(this, boardManager);
            moveExecutor.SetReferences(this, boardManager, capturedPiecesManager, audioManager, particleEffectsManager);
            inputHandler.SetReferences(this, boardManager, particleEffectsManager);
            chessAI.SetReferences(this);
            capturedPiecesManager.SetReferences(this);
        }

    /// <summary>
    /// Start the game with selected difficulty
    /// </summary>
    public void StartGameWithDifficulty(AIDifficulty difficulty)
    {
        Debug.Log($"StartGameWithDifficulty called with difficulty: {difficulty}");
        selectedDifficulty = difficulty;
        chessAI.difficulty = difficulty;

        InitializeGame();
    }

    /// <summary>
    /// Initialize the game
    /// </summary>
    private void InitializeGame()
    {
        Debug.Log("InitializeGame() called - starting game initialization");
        
        // Generate board
        Debug.Log("Generating board...");
        boardManager.GenerateBoard();

        // Create captured piece areas
        Debug.Log("Creating captured piece areas...");
        capturedPiecesManager.CreateCapturedPieceAreas();

        // Spawn pieces
        Debug.Log("Spawning pieces...");
        pieceSpawner.SpawnAllPieces(boardState);
        Debug.Log("Pieces spawned!");

        // Update UI
        if (uiManager != null)
        {
            uiManager.UpdateTurnText(currentTurn);
            uiManager.ClearStatus();
        }

        currentGameState = GameState.WaitingForInput;
        Debug.Log("Game initialization complete!");
    }

    /// <summary>
    /// Execute a player's move
    /// </summary>
    public void ExecutePlayerMove(Move move)
    {
        if (move == null)
            return;

        // CRITICAL: Verify both kings exist before executing move
        if (!VerifyGameIntegrity())
        {
            Debug.LogError("Game integrity check failed! Cannot execute move.");
            currentGameState = GameState.GameOver;
            return;
        }

        // Execute the move
        moveExecutor.ExecuteMove(move, boardState);

        // Switch turns
        SwitchTurn();

        // Check game state
        CheckGameState();

        // If it's AI's turn, make AI move
        if (isAIEnabled && currentTurn == PieceColor.Black && currentGameState == GameState.WaitingForInput)
        {
            Debug.Log("It's AI's turn (Black), calling AI.MakeMove()");
            chessAI.MakeMove(boardState);
        }
        else
        {
            Debug.Log($"Not calling AI - isAIEnabled: {isAIEnabled}, currentTurn: {currentTurn}, gameState: {currentGameState}");
        }
    }

    /// <summary>
    /// Execute AI promotion move
    /// </summary>
    public void ExecuteAIPromotionMove(Move move)
    {
        // CRITICAL: Verify both kings exist before executing move
        if (!VerifyGameIntegrity())
        {
            Debug.LogError("Game integrity check failed! Cannot execute AI promotion move.");
            currentGameState = GameState.GameOver;
            return;
        }

        moveExecutor.HandlePromotion(move, boardState);

        // Switch turns
        SwitchTurn();

        // Check game state
        CheckGameState();
    }

    /// <summary>
    /// Handle a promotion move (requires UI input)
    /// </summary>
    public void HandlePromotionMove(Move move)
    {
        pendingPromotionMove = move;
        currentGameState = GameState.Promotion;

        if (uiManager != null)
        {
            uiManager.ShowPromotionPanel(currentTurn, OnPromotionPieceSelected);
        }
    }

    /// <summary>
    /// Called when player selects a promotion piece
    /// </summary>
    private void OnPromotionPieceSelected(PieceType pieceType)
    {
        if (pendingPromotionMove != null)
        {
            // CRITICAL: Verify both kings exist before executing promotion
            if (!VerifyGameIntegrity())
            {
                Debug.LogError("Game integrity check failed! Cannot execute promotion.");
                currentGameState = GameState.GameOver;
                pendingPromotionMove = null;
                return;
            }

            pendingPromotionMove.PromotionPieceType = pieceType;
            moveExecutor.HandlePromotion(pendingPromotionMove, boardState);
            pendingPromotionMove = null;

            // Switch turns
            SwitchTurn();

            // Check game state
            CheckGameState();

            // If it's AI's turn, make AI move
            if (isAIEnabled && currentTurn == PieceColor.Black && currentGameState == GameState.WaitingForInput)
            {
                Debug.Log("After promotion, it's AI's turn (Black), calling AI.MakeMove()");
                chessAI.MakeMove(boardState);
            }
            else
            {
                Debug.Log($"After promotion, not calling AI - isAIEnabled: {isAIEnabled}, currentTurn: {currentTurn}, gameState: {currentGameState}");
            }
        }
    }

    /// <summary>
    /// Switch to the next player's turn
    /// </summary>
    private void SwitchTurn()
    {
        currentTurn = currentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
        currentGameState = GameState.WaitingForInput;

        if (uiManager != null)
        {
            uiManager.UpdateTurnText(currentTurn);
        }
    }

    /// <summary>
    /// Check for check, checkmate, or stalemate
    /// </summary>
    private void CheckGameState()
    {
        if (uiManager != null)
        {
            uiManager.ClearStatus();
        }

        Debug.Log($"CheckGameState called for {currentTurn}");

        // Verify both kings exist
        ChessPiece whiteKing = boardState.FindKing(PieceColor.White);
        ChessPiece blackKing = boardState.FindKing(PieceColor.Black);
        
        if (whiteKing == null || blackKing == null)
        {
            Debug.LogError($"King missing! White: {(whiteKing != null ? "exists" : "MISSING")}, Black: {(blackKing != null ? "exists" : "MISSING")}");
            currentGameState = GameState.GameOver;
            
            // Declare winner based on which king is missing
            PieceColor winner = whiteKing != null ? PieceColor.White : PieceColor.Black;
            if (uiManager != null)
            {
                uiManager.ShowCheckmate(winner);
            }
            return;
        }

        // Check for checkmate FIRST (most important)
        bool isInCheck = MoveValidator.IsInCheck(currentTurn, boardState);
        bool hasValidMoves = HasAnyValidMoves(currentTurn);
        
        Debug.Log($"{currentTurn} - In check: {isInCheck}, Has valid moves: {hasValidMoves}");

        if (isInCheck && !hasValidMoves)
        {
            // CHECKMATE - game over
            currentGameState = GameState.GameOver;
            PieceColor winner = currentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            
            Debug.Log($"CHECKMATE! {winner} wins!");
            
            // Play checkmate sound
            if (audioManager != null)
            {
                audioManager.PlayCheckmateSound();
            }
            
            // Play checkmate particle effect
            if (particleEffectsManager != null)
            {
                ChessPiece king = boardState.FindKing(currentTurn);
                if (king != null)
                {
                    Vector3 kingPos = boardManager.GetSquareWorldPosition(king.Col, king.Row);
                    particleEffectsManager.PlayCheckmateEffect(kingPos, currentTurn);
                }
            }
            
            if (uiManager != null)
            {
                uiManager.ShowCheckmate(winner);
            }
            
            if (inputHandler != null)
            {
                inputHandler.ClearSelection();
            }
            
            return;
        }

        // Check for stalemate (no check, but no legal moves)
        if (!isInCheck && !hasValidMoves)
        {
            currentGameState = GameState.GameOver;
            
            Debug.Log("STALEMATE!");
            
            if (uiManager != null)
            {
                uiManager.ShowStalemate();
            }
            
            if (inputHandler != null)
            {
                inputHandler.ClearSelection();
            }
            
            return;
        }

        // Check for check (but not checkmate)
        if (isInCheck)
        {
            Debug.Log($"{currentTurn} is in CHECK!");
            
            // Play check sound
            if (audioManager != null)
            {
                audioManager.PlayCheckSound();
            }
            
            // Play check particle effect
            if (particleEffectsManager != null)
            {
                ChessPiece king = boardState.FindKing(currentTurn);
                if (king != null)
                {
                    Vector3 kingPos = boardManager.GetSquareWorldPosition(king.Col, king.Row);
                    particleEffectsManager.PlayCheckEffect(kingPos);
                }
            }
            
            if (uiManager != null)
            {
                uiManager.ShowCheck(currentTurn);
            }
            
            // Double-check: verify the player actually has legal moves to escape check
            if (!hasValidMoves)
            {
                Debug.LogError("CRITICAL: Player is in check but has no valid moves - this should have been checkmate!");
                currentGameState = GameState.GameOver;
                PieceColor winner = currentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
                
                // Play checkmate sound
                if (audioManager != null)
                {
                    audioManager.PlayCheckmateSound();
                }
                
                // Play checkmate particle effect
                if (particleEffectsManager != null)
                {
                    ChessPiece king = boardState.FindKing(currentTurn);
                    if (king != null)
                    {
                        Vector3 kingPos = boardManager.GetSquareWorldPosition(king.Col, king.Row);
                        particleEffectsManager.PlayCheckmateEffect(kingPos, currentTurn);
                    }
                }
                
                if (uiManager != null)
                {
                    uiManager.ShowCheckmate(winner);
                }
            }
        }
    }

    /// <summary>
    /// Check if a color has any valid moves
    /// </summary>
    private bool HasAnyValidMoves(PieceColor color)
    {
        List<ChessPiece> pieces = boardState.GetAllPieces(color);
        int totalMoves = 0;
        int piecesChecked = 0;

        foreach (ChessPiece piece in pieces)
        {
            if (piece == null) continue;
            
            piecesChecked++;
            List<Move> validMoves = MoveValidator.GetValidMoves(piece, boardState);
            totalMoves += validMoves.Count;
            
            if (validMoves.Count > 0)
            {
                Debug.Log($"{piece.pieceColor} {piece.pieceType} at ({piece.Col},{piece.Row}) has {validMoves.Count} valid moves");
                return true;
            }
        }

        Debug.Log($"{color} has NO valid moves! Total pieces checked: {piecesChecked}, Total moves: {totalMoves}");
        return false;
    }

    /// <summary>
    /// Restart the game
    /// </summary>
    public void RestartGame()
    {
        // Show ad before restarting
        if (AdManager.Instance != null)
        {
            AdManager.Instance.ShowInterstitial();
        }
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Verify that both kings are still on the board
    /// </summary>
    private bool VerifyGameIntegrity()
    {
        ChessPiece whiteKing = boardState.FindKing(PieceColor.White);
        ChessPiece blackKing = boardState.FindKing(PieceColor.Black);

        if (whiteKing == null)
        {
            Debug.LogError("CRITICAL: White king is missing from the board!");
            if (uiManager != null)
            {
                uiManager.ShowCheckmate(PieceColor.Black);
            }
            return false;
        }

        if (blackKing == null)
        {
            Debug.LogError("CRITICAL: Black king is missing from the board!");
            if (uiManager != null)
            {
                uiManager.ShowCheckmate(PieceColor.White);
            }
            return false;
        }

        return true;
    }
    }
}
