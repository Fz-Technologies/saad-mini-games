namespace MiniGame_Chess
{
    using UnityEngine;
    using UnityEngine.InputSystem;
    using System.Collections.Generic;

    /// <summary>
    /// Handles player input for selecting and moving pieces
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        private GameManager gameManager;
        private BoardManager boardManager;
        private ParticleEffectsManager particleEffectsManager;

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager, BoardManager board, ParticleEffectsManager particles)
        {
            gameManager = manager;
            boardManager = board;
            particleEffectsManager = particles;
        }
    private ChessPiece selectedPiece;
    private List<Move> validMoves;

    private Color selectedSquareColor = new Color(1f, 1f, 0f, 0.5f); // Yellow
    private Color validMoveColor = new Color(0.95f, 0.85f, 0.7f, 0.6f); // Very light brown
    private Color captureColor = new Color(1f, 0f, 0f, 0.4f); // Red

    private void Update()
    {
        if (gameManager.currentGameState != GameState.WaitingForInput &&
            gameManager.currentGameState != GameState.PieceSelected)
        {
            return;
        }

        // Don't allow input during AI's turn
        if (gameManager.isAIEnabled && gameManager.currentTurn == PieceColor.Black)
        {
            return;
        }

        // Handle touch input for mobile
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            HandleInput(touchPos);
        }
        // Handle mouse input for PC
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            HandleInput(mousePos);
        }
    }

    /// <summary>
    /// Handle input at screen position (works for both mouse and touch)
    /// </summary>
    private void HandleInput(Vector2 screenPos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0));
        worldPos.z = 0;

        int col, row;
        if (boardManager.WorldPositionToBoardCoordinates(worldPos, out col, out row))
        {
            if (selectedPiece == null)
            {
                TrySelectPiece(col, row);
            }
            else
            {
                TryMoveOrReselect(col, row);
            }
        }
    }

    /// <summary>
    /// <summary>
    /// Try to select a piece at the clicked position
    /// </summary>
    private void TrySelectPiece(int col, int row)
    {
        ChessPiece piece = gameManager.boardState.GetPieceAt(col, row);

        if (piece != null && piece.pieceColor == gameManager.currentTurn)
        {
            selectedPiece = piece;
            validMoves = piece.GetValidMoves(gameManager.boardState);

            Debug.Log($"Selected {piece.pieceColor} {piece.pieceType} at ({col},{row}), found {validMoves.Count} valid moves");

            if (validMoves.Count > 0)
            {
                gameManager.currentGameState = GameState.PieceSelected;
                HighlightSelectedPiece();
                HighlightValidMoves();
                
                // Play selection particle effect
                if (particleEffectsManager != null)
                {
                    Vector3 piecePos = boardManager.GetSquareWorldPosition(col, row);
                    particleEffectsManager.PlaySelectionEffect(piecePos, piece.pieceColor);
                }
                
                // Log the valid moves for debugging
                foreach (Move move in validMoves)
                {
                    Debug.Log($"  Valid move: ({move.FromCol},{move.FromRow}) -> ({move.ToCol},{move.ToRow}) [{move.moveType}]");
                }
            }
            else
            {
                Debug.Log($"No valid moves for {piece.pieceColor} {piece.pieceType} at ({col},{row})");
                selectedPiece = null;
            }
        }
    }

    /// <summary>
    /// Try to move the selected piece or reselect a different piece
    /// </summary>
    private void TryMoveOrReselect(int col, int row)
    {
        // Check if clicking on own piece (reselect)
        ChessPiece clickedPiece = gameManager.boardState.GetPieceAt(col, row);
        if (clickedPiece != null && clickedPiece.pieceColor == gameManager.currentTurn)
        {
            DeselectPiece();
            TrySelectPiece(col, row);
            return;
        }

        // Check if the move is valid
        Move selectedMove = null;
        foreach (Move move in validMoves)
        {
            if (move.ToCol == col && move.ToRow == row)
            {
                selectedMove = move;
                break;
            }
        }

        if (selectedMove != null)
        {
            DeselectPiece();

            // Handle promotion separately
            if (selectedMove.moveType == MoveType.Promotion)
            {
                gameManager.HandlePromotionMove(selectedMove);
            }
            else
            {
                gameManager.ExecutePlayerMove(selectedMove);
            }
        }
        else
        {
            DeselectPiece();
        }
    }

    /// <summary>
    /// Deselect the currently selected piece
    /// </summary>
    private void DeselectPiece()
    {
        selectedPiece = null;
        validMoves = null;
        boardManager.ClearAllHighlights();
        gameManager.currentGameState = GameState.WaitingForInput;
    }

    /// <summary>
    /// Highlight the selected piece's square
    /// </summary>
    private void HighlightSelectedPiece()
    {
        if (selectedPiece != null)
        {
            boardManager.HighlightSquare(selectedPiece.Col, selectedPiece.Row, selectedSquareColor);
        }
    }

    /// <summary>
    /// Highlight all valid move squares
    /// </summary>
    private void HighlightValidMoves()
    {
        if (validMoves == null)
            return;

        foreach (Move move in validMoves)
        {
            Color indicatorColor = (move.moveType == MoveType.Capture || move.CapturedPiece != null) 
                ? captureColor 
                : validMoveColor;

            boardManager.ShowMoveIndicator(move.ToCol, move.ToRow, indicatorColor);
        }
    }

    /// <summary>
    /// Clear selection (called externally)
    /// </summary>
    public void ClearSelection()
    {
        DeselectPiece();
    }
    }
}
