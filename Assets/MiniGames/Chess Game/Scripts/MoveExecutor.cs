namespace MiniGame_Chess
{
    using UnityEngine;

    /// <summary>
    /// Executes chess moves on the actual board
    /// </summary>
    public class MoveExecutor : MonoBehaviour
    {
        private GameManager gameManager;
        private BoardManager boardManager;
        private CapturedPiecesManager capturedPiecesManager;
        private AudioManager audioManager;
        private ParticleEffectsManager particleEffectsManager;

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager, BoardManager board, CapturedPiecesManager captured, AudioManager audio, ParticleEffectsManager particles)
        {
            gameManager = manager;
            boardManager = board;
            capturedPiecesManager = captured;
            audioManager = audio;
            particleEffectsManager = particles;
        }
    /// <summary>
    /// Execute a move on the board
    /// </summary>
    public void ExecuteMove(Move move, BoardState state)
    {
        if (move == null || move.Piece == null)
            return;

        // CRITICAL SAFETY CHECK: Never allow capturing a king
        ChessPiece targetPiece = state.GetPieceAt(move.ToCol, move.ToRow);
        if (targetPiece != null && targetPiece.pieceType == PieceType.King)
        {
            Debug.LogError($"ILLEGAL MOVE BLOCKED: Attempted to capture {targetPiece.pieceColor} king! The game should have ended in checkmate before this.");
            
            // Force checkmate immediately
            gameManager.currentGameState = GameState.GameOver;
            PieceColor winner = targetPiece.pieceColor == PieceColor.White ? PieceColor.Black : PieceColor.White;
            
            UIManager uiManager = gameManager.GetComponent<UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowCheckmate(winner);
            }
            
            return; // Block the move
        }

        // Handle special move types
        switch (move.moveType)
        {
            case MoveType.Capture:
                HandleCapture(move);
                // Play capture sound
                if (audioManager != null)
                {
                    audioManager.PlayCaptureSound();
                }
                // Play capture particle effect
                if (particleEffectsManager != null)
                {
                    Vector3 capturePos = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                    particleEffectsManager.PlayCaptureEffect(capturePos, move.CapturedPiece.pieceColor);
                }
                break;
            case MoveType.EnPassant:
                HandleEnPassant(move);
                // Play capture sound for en passant
                if (audioManager != null)
                {
                    audioManager.PlayCaptureSound();
                }
                // Play capture particle effect
                if (particleEffectsManager != null)
                {
                    Vector3 capturePos = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                    particleEffectsManager.PlayCaptureEffect(capturePos, move.CapturedPiece.pieceColor);
                }
                break;
            case MoveType.Castling:
                HandleCastling(move, state);
                // Play castling sound
                if (audioManager != null)
                {
                    audioManager.PlayCastlingSound();
                }
                // Play castling particle effect
                if (particleEffectsManager != null)
                {
                    bool isKingside = move.ToCol > move.FromCol;
                    int rookFromCol = isKingside ? 7 : 0;
                    int rookToCol = isKingside ? 5 : 3;
                    
                    Vector3 kingFrom = boardManager.GetSquareWorldPosition(move.FromCol, move.FromRow);
                    Vector3 kingTo = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                    Vector3 rookFrom = boardManager.GetSquareWorldPosition(rookFromCol, move.FromRow);
                    Vector3 rookTo = boardManager.GetSquareWorldPosition(rookToCol, move.FromRow);
                    
                    particleEffectsManager.PlayCastlingEffect(kingFrom, kingTo, rookFrom, rookTo);
                }
                break;
            case MoveType.Promotion:
                HandlePromotion(move, state);
                return; // Promotion is handled by UI, don't execute normal move
            default:
                // Play normal move sound
                if (audioManager != null)
                {
                    audioManager.PlayMoveSound();
                }
                // Play normal move particle effect
                if (particleEffectsManager != null)
                {
                    Vector3 fromPos = boardManager.GetSquareWorldPosition(move.FromCol, move.FromRow);
                    Vector3 toPos = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                    particleEffectsManager.PlayMoveEffect(fromPos, toPos);
                }
                break;
        }

        // Update board state
        state.MovePiece(move.FromCol, move.FromRow, move.ToCol, move.ToRow);

        // Move the piece GameObject
        move.Piece.MoveTo(move.ToCol, move.ToRow);

        // Update en passant target
        UpdateEnPassantTarget(move, state);
        
        Debug.Log($"Move executed: {move.Piece.pieceColor} {move.Piece.pieceType} from ({move.FromCol},{move.FromRow}) to ({move.ToCol},{move.ToRow})");
    }

    /// <summary>
    /// Handle capturing an enemy piece
    /// </summary>
    private void HandleCapture(Move move)
    {
        if (move.CapturedPiece != null)
        {
            // Add to captured pieces display
            if (capturedPiecesManager != null)
            {
                capturedPiecesManager.AddCapturedPiece(move.CapturedPiece);
            }
            
            Destroy(move.CapturedPiece.gameObject);
        }
    }

    /// <summary>
    /// Handle en passant capture
    /// </summary>
    private void HandleEnPassant(Move move)
    {
        // The captured pawn is not on the destination square, but adjacent
        int captureRow = move.Piece.pieceColor == PieceColor.White ? move.ToRow - 1 : move.ToRow + 1;
        
        if (move.CapturedPiece != null)
        {
            // Add to captured pieces display
            if (capturedPiecesManager != null)
            {
                capturedPiecesManager.AddCapturedPiece(move.CapturedPiece);
            }
            
            Destroy(move.CapturedPiece.gameObject);
        }

        // Clear the captured pawn from board state
        gameManager.boardState.ClearSquare(move.ToCol, captureRow);
    }

    /// <summary>
    /// Handle castling move
    /// </summary>
    private void HandleCastling(Move move, BoardState state)
    {
        // Determine if kingside or queenside
        bool isKingside = move.ToCol > move.FromCol;

        int rookFromCol = isKingside ? 7 : 0;
        int rookToCol = isKingside ? 5 : 3;
        int row = move.FromRow;

        // Move the rook
        ChessPiece rook = state.GetPieceAt(rookFromCol, row);
        if (rook != null)
        {
            state.MovePiece(rookFromCol, row, rookToCol, row);
            rook.MoveTo(rookToCol, row);
        }
    }

    /// <summary>
    /// Handle pawn promotion
    /// </summary>
    public void HandlePromotion(Move move, BoardState state)
    {
        // Remove the pawn
        state.ClearSquare(move.FromCol, move.FromRow);
        Destroy(move.Piece.gameObject);

        // Spawn the promoted piece using PieceSpawner
        Transform piecesParent = GameObject.Find("Pieces").transform;
        PieceSpawner spawner = gameManager.GetComponent<PieceSpawner>();
        
        GameObject pieceObj = spawner.SpawnPromotedPiece(
            move.PromotionPieceType, 
            move.Piece.pieceColor, 
            move.ToCol, 
            move.ToRow, 
            piecesParent
        );

        if (pieceObj != null)
        {
            ChessPiece promotedPiece = pieceObj.GetComponent<ChessPiece>();
            state.SetPieceAt(move.ToCol, move.ToRow, promotedPiece);
        }

        // Handle capture if promotion was also a capture
        if (move.CapturedPiece != null)
        {
            // Add to captured pieces display
            if (capturedPiecesManager != null)
            {
                capturedPiecesManager.AddCapturedPiece(move.CapturedPiece);
            }
            
            Destroy(move.CapturedPiece.gameObject);
            
            // Play capture sound for promotion with capture
            if (audioManager != null)
            {
                audioManager.PlayCaptureSound();
            }
            
            // Play promotion particle effect with capture
            if (particleEffectsManager != null)
            {
                Vector3 pos = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                particleEffectsManager.PlayPromotionEffect(pos, move.Piece.pieceColor);
            }
        }
        else
        {
            // Play normal move sound for promotion without capture
            if (audioManager != null)
            {
                audioManager.PlayMoveSound();
            }
            
            // Play promotion particle effect
            if (particleEffectsManager != null)
            {
                Vector3 pos = boardManager.GetSquareWorldPosition(move.ToCol, move.ToRow);
                particleEffectsManager.PlayPromotionEffect(pos, move.Piece.pieceColor);
            }
        }
    }

    /// <summary>
    /// Update the en passant target square
    /// </summary>
    private void UpdateEnPassantTarget(Move move, BoardState state)
    {
        // Clear previous en passant target
        state.EnPassantTarget = null;

        // Set new en passant target if pawn moved two squares
        if (move.Piece.pieceType == PieceType.Pawn)
        {
            int rowDiff = Mathf.Abs(move.ToRow - move.FromRow);
            if (rowDiff == 2)
            {
                int enPassantRow = (move.FromRow + move.ToRow) / 2;
                state.EnPassantTarget = new Vector2Int(move.ToCol, enPassantRow);
            }
        }
    }
    }
}
