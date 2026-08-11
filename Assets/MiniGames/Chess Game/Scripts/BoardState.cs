namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Stores the logical state of the chess board
    /// </summary>
    public class BoardState
    {
        private ChessPiece[,] board;
        public Vector2Int? EnPassantTarget { get; set; }

        public BoardState()
        {
            board = new ChessPiece[8, 8];
            EnPassantTarget = null;
        }

        /// <summary>
        /// Get the piece at the specified position
        /// </summary>
        public ChessPiece GetPieceAt(int col, int row)
        {
            if (!IsWithinBounds(col, row))
                return null;
            return board[col, row];
        }

        /// <summary>
        /// Set a piece at the specified position
        /// </summary>
        public void SetPieceAt(int col, int row, ChessPiece piece)
        {
            if (!IsWithinBounds(col, row))
                return;
            board[col, row] = piece;
        }

        /// <summary>
        /// Clear the square at the specified position
        /// </summary>
        public void ClearSquare(int col, int row)
        {
            if (!IsWithinBounds(col, row))
                return;
            board[col, row] = null;
        }

        /// <summary>
        /// Move a piece from one position to another
        /// </summary>
        public void MovePiece(int fromCol, int fromRow, int toCol, int toRow)
        {
            if (!IsWithinBounds(fromCol, fromRow) || !IsWithinBounds(toCol, toRow))
                return;

            ChessPiece piece = board[fromCol, fromRow];
            board[fromCol, fromRow] = null;
            board[toCol, toRow] = piece;
        }

        /// <summary>
        /// Check if a square is empty
        /// </summary>
        public bool IsSquareEmpty(int col, int row)
        {
            if (!IsWithinBounds(col, row))
                return false;
            return board[col, row] == null;
        }

        /// <summary>
        /// Check if a square is occupied by an enemy piece
        /// </summary>
        public bool IsSquareOccupiedByEnemy(int col, int row, PieceColor color)
        {
            if (!IsWithinBounds(col, row))
                return false;
            ChessPiece piece = board[col, row];
            return piece != null && piece.pieceColor != color;
        }

        /// <summary>
        /// Check if coordinates are within board bounds
        /// </summary>
        public bool IsWithinBounds(int col, int row)
        {
            return col >= 0 && col < 8 && row >= 0 && row < 8;
        }

        /// <summary>
        /// Create a deep copy of the board state for simulation
        /// </summary>
        public BoardState Clone()
        {
            BoardState clone = new BoardState();
            for (int col = 0; col < 8; col++)
            {
                for (int row = 0; row < 8; row++)
                {
                    clone.board[col, row] = this.board[col, row];
                }
            }
            clone.EnPassantTarget = this.EnPassantTarget;
            return clone;
        }

        /// <summary>
        /// Get all pieces of a specific color
        /// </summary>
        public List<ChessPiece> GetAllPieces(PieceColor color)
        {
            List<ChessPiece> pieces = new List<ChessPiece>();
            for (int col = 0; col < 8; col++)
            {
                for (int row = 0; row < 8; row++)
                {
                    ChessPiece piece = board[col, row];
                    if (piece != null && piece.pieceColor == color)
                    {
                        pieces.Add(piece);
                    }
                }
            }
            return pieces;
        }

        /// <summary>
        /// Find the king of a specific color
        /// </summary>
        public ChessPiece FindKing(PieceColor color)
        {
            for (int col = 0; col < 8; col++)
            {
                for (int row = 0; row < 8; row++)
                {
                    ChessPiece piece = board[col, row];
                    if (piece != null && piece.pieceColor == color && piece.pieceType == PieceType.King)
                    {
                        return piece;
                    }
                }
            }
            return null;
        }
    }
}
