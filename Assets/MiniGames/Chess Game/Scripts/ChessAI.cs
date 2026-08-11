namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// AI controller for playing as Black using Stockfish engine
    /// </summary>
    public class ChessAI : MonoBehaviour
    {
        private GameManager gameManager;

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager)
        {
            gameManager = manager;
            Debug.Log($"ChessAI references set - GameManager: {(gameManager != null ? "OK" : "NULL")}");
        }

        public AIDifficulty difficulty = AIDifficulty.Easy;
    private bool isThinking = false;
    private StockfishWebAPI webAPI;
    private bool useLocalAI = false; // Fallback to local AI if web API fails
    private System.Random random = new System.Random();
    
    private void Awake()
    {
        Debug.Log("ChessAI Awake() called");
        // Use web API for all platforms
        webAPI = gameObject.AddComponent<StockfishWebAPI>();
        if (webAPI == null)
        {
            Debug.LogError("Failed to create StockfishWebAPI component!");
        }
        else
        {
            Debug.Log("StockfishWebAPI component created successfully");
        }
    }

    /// <summary>
    /// Make an AI move using Stockfish web API or local AI fallback
    /// </summary>
    public void MakeMove(BoardState state)
    {
        if (isThinking)
        {
            Debug.Log("AI is already thinking, skipping move request");
            return;
        }

        Debug.Log("AI MakeMove called - starting to think...");
        
        // Use local AI if web API has failed before or if explicitly set
        if (useLocalAI)
        {
            Debug.Log("Using local SimpleChessAI");
            MakeMoveWithLocalAI(state);
        }
        else
        {
            Debug.Log("Attempting to use web API");
            StartCoroutine(ThinkAndMoveWithWebAPI(state));
        }
    }
    
    /// <summary>
    /// Make a move using the local simple AI
    /// </summary>
    private void MakeMoveWithLocalAI(BoardState state)
    {
        isThinking = true;
        
        // Get all valid moves
        List<Move> allMoves = GetAllValidMovesForAI(state, PieceColor.Black);
        
        if (allMoves.Count == 0)
        {
            Debug.LogError("No valid moves available for AI!");
            isThinking = false;
            return;
        }
        
        // Select move based on difficulty
        Move bestMove = null;
        switch (difficulty)
        {
            case AIDifficulty.Easy:
                // Random move
                bestMove = allMoves[random.Next(allMoves.Count)];
                break;
                
            case AIDifficulty.Hard:
            case AIDifficulty.Extreme:
                // Prioritize captures
                List<Move> captureMoves = new List<Move>();
                foreach (Move m in allMoves)
                {
                    if (m.CapturedPiece != null)
                        captureMoves.Add(m);
                }
                
                if (captureMoves.Count > 0)
                    bestMove = captureMoves[random.Next(captureMoves.Count)];
                else
                    bestMove = allMoves[random.Next(allMoves.Count)];
                break;
        }
        
        if (bestMove != null)
        {
            Debug.Log($"Local AI selected move: {bestMove.FromCol},{bestMove.FromRow} -> {bestMove.ToCol},{bestMove.ToRow}");
            
            // Handle promotion
            if (bestMove.moveType == MoveType.Promotion)
            {
                bestMove.PromotionPieceType = PieceType.Queen; // Always promote to queen
                gameManager.ExecuteAIPromotionMove(bestMove);
            }
            else
            {
                gameManager.ExecutePlayerMove(bestMove);
            }
        }
        else
        {
            Debug.LogError("Local AI failed to find a move!");
        }
        
        isThinking = false;
    }
    
    /// <summary>
    /// Get all valid moves for AI
    /// </summary>
    private List<Move> GetAllValidMovesForAI(BoardState state, PieceColor color)
    {
        List<Move> allMoves = new List<Move>();
        List<ChessPiece> pieces = state.GetAllPieces(color);
        
        foreach (ChessPiece piece in pieces)
        {
            if (piece != null)
            {
                List<Move> pieceMoves = MoveValidator.GetValidMoves(piece, state);
                allMoves.AddRange(pieceMoves);
            }
        }
        
        return allMoves;
    }
    
    private IEnumerator ThinkAndMoveWithWebAPI(BoardState state)
    {
        isThinking = true;
        Debug.Log("ThinkAndMoveWithWebAPI started");

        // Convert board state to FEN
        string fen = StockfishEngine.BoardStateToFEN(state, PieceColor.Black);
        Debug.Log($"Generated FEN: {fen}");

        // Get best move from web API asynchronously
        Debug.Log($"Requesting best move from API with difficulty: {difficulty}");
        Task<string> moveTask = webAPI.GetBestMoveAsync(fen, difficulty);

        // Wait for the task to complete
        while (!moveTask.IsCompleted)
        {
            yield return null;
        }

        string bestMoveUCI = moveTask.Result;
        Debug.Log($"Received best move from API: {bestMoveUCI}");

        if (string.IsNullOrEmpty(bestMoveUCI))
        {
            Debug.LogWarning("Web API failed! Switching to local AI fallback");
            useLocalAI = true; // Switch to local AI for future moves
            isThinking = false;
            
            // Use local AI immediately
            MakeMoveWithLocalAI(state);
            yield break;
        }

        // Parse and execute move (same as local Stockfish)
        Debug.Log($"Executing AI move: {bestMoveUCI}");
        ExecuteMove(state, bestMoveUCI);
        
        isThinking = false;
        Debug.Log("AI move execution complete");
    }
    
    private void ExecuteMove(BoardState state, string bestMoveUCI)
    {
        // Parse UCI move
        int fromCol, fromRow, toCol, toRow;
        PieceType promotion;
        if (!StockfishEngine.ParseUCIMove(bestMoveUCI, out fromCol, out fromRow, out toCol, out toRow, out promotion))
        {
            Debug.LogError($"Failed to parse UCI move: {bestMoveUCI}");
            Debug.LogWarning("Switching to local AI due to parse error");
            useLocalAI = true;
            MakeMoveWithLocalAI(state);
            return;
        }

        // Validate coordinates are within board bounds
        if (fromCol < 0 || fromCol > 7 || fromRow < 0 || fromRow > 7 ||
            toCol < 0 || toCol > 7 || toRow < 0 || toRow > 7)
        {
            Debug.LogError($"Invalid move coordinates: ({fromCol},{fromRow}) -> ({toCol},{toRow}) from UCI: {bestMoveUCI}");
            Debug.LogWarning("Switching to local AI due to invalid coordinates");
            useLocalAI = true;
            MakeMoveWithLocalAI(state);
            return;
        }

        // Find the piece and create the move
        ChessPiece piece = state.GetPieceAt(fromCol, fromRow);
        if (piece == null)
        {
            Debug.LogError($"No piece found at {fromCol},{fromRow}");
            Debug.LogWarning("Switching to local AI due to missing piece");
            useLocalAI = true;
            MakeMoveWithLocalAI(state);
            return;
        }

        // Determine move type
        MoveType moveType = MoveType.Normal;
        ChessPiece capturedPiece = state.GetPieceAt(toCol, toRow);
        
        if (capturedPiece != null)
        {
            moveType = MoveType.Capture;
        }
        else if (piece.pieceType == PieceType.Pawn && Mathf.Abs(toCol - fromCol) == 1)
        {
            // En passant
            moveType = MoveType.EnPassant;
            int captureRow = piece.pieceColor == PieceColor.White ? toRow - 1 : toRow + 1;
            capturedPiece = state.GetPieceAt(toCol, captureRow);
        }
        else if (piece.pieceType == PieceType.King && Mathf.Abs(toCol - fromCol) == 2)
        {
            // Castling
            moveType = MoveType.Castling;
        }
        else if (piece.pieceType == PieceType.Pawn && (toRow == 0 || toRow == 7))
        {
            // Promotion
            moveType = MoveType.Promotion;
        }

        Move move = new Move(fromCol, fromRow, toCol, toRow, piece, moveType);
        move.CapturedPiece = capturedPiece;

        if (moveType == MoveType.Promotion)
        {
            move.PromotionPieceType = promotion;
            gameManager.ExecuteAIPromotionMove(move);
        }
        else
        {
            gameManager.ExecutePlayerMove(move);
        }
    }

    private void OnDestroy()
    {
        // Cleanup if needed
    }
    }
}
