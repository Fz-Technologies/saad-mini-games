namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Represents a chess piece on the board
    /// </summary>
    public class ChessPiece : MonoBehaviour
    {
        public PieceType pieceType;
        public PieceColor pieceColor;
        public int Col { get; private set; }
        public int Row { get; private set; }
        public bool HasMoved { get; private set; }

        private SpriteRenderer spriteRenderer;
        private PieceAnimator pieceAnimator;
        private BoardManager boardManager;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            
            pieceAnimator = gameObject.AddComponent<PieceAnimator>();
        }

        /// <summary>
        /// Set references to managers (called by spawner)
        /// </summary>
        public void SetReferences(BoardManager bm)
        {
            boardManager = bm;
        }

        /// <summary>
        /// Initialize the piece with its type, color, and position
        /// </summary>
        public void Initialize(PieceType type, PieceColor color, int col, int row)
        {
            pieceType = type;
            pieceColor = color;
            Col = col;
            Row = row;
            HasMoved = false;

            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = 10;
            }

            // Don't override the prefab's scale - let it use its own scale
            // The prefab scale is already set to (1.1, 1.0, 1) for mobile

            UpdateWorldPosition();
        }

        /// <summary>
        /// Move the piece to a new board position
        /// </summary>
        public void MoveTo(int col, int row)
        {
            Col = col;
            Row = row;
            HasMoved = true;
            
            if (boardManager != null && pieceAnimator != null)
            {
                Vector3 targetPos = boardManager.GetSquareWorldPosition(Col, Row);
                StartCoroutine(pieceAnimator.AnimateMoveTo(targetPos));
            }
            else
            {
                UpdateWorldPosition();
            }
        }

        /// <summary>
        /// Update the GameObject's world position based on board coordinates
        /// </summary>
        private void UpdateWorldPosition()
        {
            if (boardManager != null)
            {
                Vector3 worldPos = boardManager.GetSquareWorldPosition(Col, Row);
                transform.position = worldPos;
            }
        }

        /// <summary>
        /// Get all valid moves for this piece
        /// </summary>
        public List<Move> GetValidMoves(BoardState state)
        {
            return MoveValidator.GetValidMoves(this, state);
        }

        /// <summary>
        /// Set the HasMoved flag (used for castling and pawn double-move)
        /// </summary>
        public void SetHasMoved(bool moved)
        {
            HasMoved = moved;
        }
    }
}
