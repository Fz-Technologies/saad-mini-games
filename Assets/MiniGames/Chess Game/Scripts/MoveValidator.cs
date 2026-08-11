namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Validates chess moves according to standard chess rules
    /// </summary>
    public static class MoveValidator
    {
        /// <summary>
        /// Get all valid moves for a piece (filtered for check)
        /// </summary>
        public static List<Move> GetValidMoves(ChessPiece piece, BoardState state)
        {
            List<Move> rawMoves = GetRawMoves(piece, state);
            return FilterMovesForCheck(rawMoves, piece, state);
        }

        /// <summary>
        /// Get raw moves without check filtering
        /// </summary>
        public static List<Move> GetRawMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();

            switch (piece.pieceType)
            {
                case PieceType.Pawn:
                    moves.AddRange(GetPawnMoves(piece, state));
                    break;
                case PieceType.Rook:
                    moves.AddRange(GetRookMoves(piece, state));
                    break;
                case PieceType.Knight:
                    moves.AddRange(GetKnightMoves(piece, state));
                    break;
                case PieceType.Bishop:
                    moves.AddRange(GetBishopMoves(piece, state));
                    break;
                case PieceType.Queen:
                    moves.AddRange(GetQueenMoves(piece, state));
                    break;
                case PieceType.King:
                    moves.AddRange(GetKingMoves(piece, state));
                    break;
            }

            return moves;
        }

        private static List<Move> GetPawnMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            int direction = piece.pieceColor == PieceColor.White ? 1 : -1;
            int startRow = piece.pieceColor == PieceColor.White ? 1 : 6;
            int promotionRow = piece.pieceColor == PieceColor.White ? 7 : 0;

            // Forward move
            int newRow = piece.Row + direction;
            if (state.IsWithinBounds(piece.Col, newRow) && state.IsSquareEmpty(piece.Col, newRow))
            {
                if (newRow == promotionRow)
                {
                    moves.Add(new Move(piece.Col, piece.Row, piece.Col, newRow, piece, MoveType.Promotion));
                }
                else
                {
                    moves.Add(new Move(piece.Col, piece.Row, piece.Col, newRow, piece));
                }

                // Double move from start
                if (piece.Row == startRow)
                {
                    int doubleRow = piece.Row + (direction * 2);
                    if (state.IsSquareEmpty(piece.Col, doubleRow))
                    {
                        moves.Add(new Move(piece.Col, piece.Row, piece.Col, doubleRow, piece));
                    }
                }
            }

            // Diagonal captures
            int[] captureCols = { piece.Col - 1, piece.Col + 1 };
            foreach (int col in captureCols)
            {
                if (state.IsWithinBounds(col, newRow))
                {
                    if (state.IsSquareOccupiedByEnemy(col, newRow, piece.pieceColor))
                    {
                        if (newRow == promotionRow)
                        {
                            Move captureMove = new Move(piece.Col, piece.Row, col, newRow, piece, MoveType.Promotion);
                            captureMove.CapturedPiece = state.GetPieceAt(col, newRow);
                            moves.Add(captureMove);
                        }
                        else
                        {
                            Move captureMove = new Move(piece.Col, piece.Row, col, newRow, piece, MoveType.Capture);
                            captureMove.CapturedPiece = state.GetPieceAt(col, newRow);
                            moves.Add(captureMove);
                        }
                    }
                    // En passant
                    else if (state.EnPassantTarget.HasValue && 
                             state.EnPassantTarget.Value.x == col && 
                             state.EnPassantTarget.Value.y == newRow)
                    {
                        Move enPassantMove = new Move(piece.Col, piece.Row, col, newRow, piece, MoveType.EnPassant);
                        enPassantMove.CapturedPiece = state.GetPieceAt(col, piece.Row);
                        moves.Add(enPassantMove);
                    }
                }
            }

            return moves;
        }

        private static List<Move> GetRookMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

            foreach (Vector2Int dir in directions)
            {
                moves.AddRange(GetSlidingMoves(piece, state, dir));
            }

            return moves;
        }

        private static List<Move> GetKnightMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            Vector2Int[] knightOffsets = {
                new Vector2Int(2, 1), new Vector2Int(2, -1),
                new Vector2Int(-2, 1), new Vector2Int(-2, -1),
                new Vector2Int(1, 2), new Vector2Int(1, -2),
                new Vector2Int(-1, 2), new Vector2Int(-1, -2)
            };

            foreach (Vector2Int offset in knightOffsets)
            {
                int newCol = piece.Col + offset.x;
                int newRow = piece.Row + offset.y;

                if (state.IsWithinBounds(newCol, newRow))
                {
                    if (state.IsSquareEmpty(newCol, newRow))
                    {
                        moves.Add(new Move(piece.Col, piece.Row, newCol, newRow, piece));
                    }
                    else if (state.IsSquareOccupiedByEnemy(newCol, newRow, piece.pieceColor))
                    {
                        Move captureMove = new Move(piece.Col, piece.Row, newCol, newRow, piece, MoveType.Capture);
                        captureMove.CapturedPiece = state.GetPieceAt(newCol, newRow);
                        moves.Add(captureMove);
                    }
                }
            }

            return moves;
        }

        private static List<Move> GetBishopMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            Vector2Int[] directions = {
                new Vector2Int(1, 1), new Vector2Int(1, -1),
                new Vector2Int(-1, 1), new Vector2Int(-1, -1)
            };

            foreach (Vector2Int dir in directions)
            {
                moves.AddRange(GetSlidingMoves(piece, state, dir));
            }

            return moves;
        }

        private static List<Move> GetQueenMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            moves.AddRange(GetRookMoves(piece, state));
            moves.AddRange(GetBishopMoves(piece, state));
            return moves;
        }

        private static List<Move> GetKingMoves(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();
            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
                new Vector2Int(1, 1), new Vector2Int(1, -1),
                new Vector2Int(-1, 1), new Vector2Int(-1, -1)
            };

            foreach (Vector2Int dir in directions)
            {
                int newCol = piece.Col + dir.x;
                int newRow = piece.Row + dir.y;

                if (state.IsWithinBounds(newCol, newRow))
                {
                    if (state.IsSquareEmpty(newCol, newRow))
                    {
                        moves.Add(new Move(piece.Col, piece.Row, newCol, newRow, piece));
                    }
                    else if (state.IsSquareOccupiedByEnemy(newCol, newRow, piece.pieceColor))
                    {
                        Move captureMove = new Move(piece.Col, piece.Row, newCol, newRow, piece, MoveType.Capture);
                        captureMove.CapturedPiece = state.GetPieceAt(newCol, newRow);
                        moves.Add(captureMove);
                    }
                }
            }

            // Castling
            if (!piece.HasMoved && !IsInCheck(piece.pieceColor, state))
            {
                // Kingside castling
                ChessPiece kingsideRook = state.GetPieceAt(7, piece.Row);
                if (kingsideRook != null && kingsideRook.pieceType == PieceType.Rook && !kingsideRook.HasMoved)
                {
                    if (state.IsSquareEmpty(5, piece.Row) && state.IsSquareEmpty(6, piece.Row))
                    {
                        // Check if king passes through check
                        if (!IsSquareUnderAttack(5, piece.Row, piece.pieceColor, state) &&
                            !IsSquareUnderAttack(6, piece.Row, piece.pieceColor, state))
                        {
                            moves.Add(new Move(piece.Col, piece.Row, 6, piece.Row, piece, MoveType.Castling));
                        }
                    }
                }

                // Queenside castling
                ChessPiece queensideRook = state.GetPieceAt(0, piece.Row);
                if (queensideRook != null && queensideRook.pieceType == PieceType.Rook && !queensideRook.HasMoved)
                {
                    if (state.IsSquareEmpty(1, piece.Row) && state.IsSquareEmpty(2, piece.Row) && state.IsSquareEmpty(3, piece.Row))
                    {
                        // Check if king passes through check
                        if (!IsSquareUnderAttack(2, piece.Row, piece.pieceColor, state) &&
                            !IsSquareUnderAttack(3, piece.Row, piece.pieceColor, state))
                        {
                            moves.Add(new Move(piece.Col, piece.Row, 2, piece.Row, piece, MoveType.Castling));
                        }
                    }
                }
            }

            return moves;
        }

        private static List<Move> GetSlidingMoves(ChessPiece piece, BoardState state, Vector2Int direction)
        {
            List<Move> moves = new List<Move>();
            int col = piece.Col + direction.x;
            int row = piece.Row + direction.y;

            while (state.IsWithinBounds(col, row))
            {
                if (state.IsSquareEmpty(col, row))
                {
                    moves.Add(new Move(piece.Col, piece.Row, col, row, piece));
                }
                else
                {
                    if (state.IsSquareOccupiedByEnemy(col, row, piece.pieceColor))
                    {
                        Move captureMove = new Move(piece.Col, piece.Row, col, row, piece, MoveType.Capture);
                        captureMove.CapturedPiece = state.GetPieceAt(col, row);
                        moves.Add(captureMove);
                    }
                    break;
                }

                col += direction.x;
                row += direction.y;
            }

            return moves;
        }

        /// <summary>
        /// Check if a color is in check
        /// </summary>
        public static bool IsInCheck(PieceColor color, BoardState state)
        {
            ChessPiece king = state.FindKing(color);
            if (king == null)
            {
                Debug.LogError($"CRITICAL ERROR: {color} king not found on board! This should never happen.");
                return true;
            }

            return IsSquareUnderAttack(king.Col, king.Row, color, state);
        }

        /// <summary>
        /// Check if a square is under attack by the enemy
        /// </summary>
        private static bool IsSquareUnderAttack(int col, int row, PieceColor friendlyColor, BoardState state)
        {
            PieceColor enemyColor = friendlyColor == PieceColor.White ? PieceColor.Black : PieceColor.White;
            List<ChessPiece> enemyPieces = state.GetAllPieces(enemyColor);

            foreach (ChessPiece enemyPiece in enemyPieces)
            {
                if (enemyPiece == null) continue;

                List<Move> enemyMoves = GetRawMovesWithoutCastling(enemyPiece, state);
                foreach (Move move in enemyMoves)
                {
                    if (move.ToCol == col && move.ToRow == row)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static List<Move> GetRawMovesWithoutCastling(ChessPiece piece, BoardState state)
        {
            List<Move> moves = new List<Move>();

            switch (piece.pieceType)
            {
                case PieceType.Pawn:
                    moves.AddRange(GetPawnMoves(piece, state));
                    break;
                case PieceType.Rook:
                    moves.AddRange(GetRookMoves(piece, state));
                    break;
                case PieceType.Knight:
                    moves.AddRange(GetKnightMoves(piece, state));
                    break;
                case PieceType.Bishop:
                    moves.AddRange(GetBishopMoves(piece, state));
                    break;
                case PieceType.Queen:
                    moves.AddRange(GetQueenMoves(piece, state));
                    break;
                case PieceType.King:
                    // King moves without castling to avoid infinite recursion
                    List<Move> kingMoves = new List<Move>();
                    Vector2Int[] directions = {
                        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
                        new Vector2Int(1, 1), new Vector2Int(1, -1),
                        new Vector2Int(-1, 1), new Vector2Int(-1, -1)
                    };

                    foreach (Vector2Int dir in directions)
                    {
                        int newCol = piece.Col + dir.x;
                        int newRow = piece.Row + dir.y;

                        if (state.IsWithinBounds(newCol, newRow))
                        {
                            if (state.IsSquareEmpty(newCol, newRow) || 
                                state.IsSquareOccupiedByEnemy(newCol, newRow, piece.pieceColor))
                            {
                                kingMoves.Add(new Move(piece.Col, piece.Row, newCol, newRow, piece));
                            }
                        }
                    }
                    moves.AddRange(kingMoves);
                    break;
            }

            return moves;
        }

        /// <summary>
        /// Filter moves to remove those that leave the king in check
        /// </summary>
        public static List<Move> FilterMovesForCheck(List<Move> moves, ChessPiece piece, BoardState state)
        {
            List<Move> validMoves = new List<Move>();

            foreach (Move move in moves)
            {
                BoardState simulatedState = state.Clone();
                ChessPiece capturedPiece = simulatedState.GetPieceAt(move.ToCol, move.ToRow);
                
                if (capturedPiece != null && capturedPiece.pieceType == PieceType.King)
                {
                    Debug.LogError($"ILLEGAL MOVE DETECTED: Attempting to capture {capturedPiece.pieceColor} king!");
                    continue;
                }
                
                simulatedState.MovePiece(move.FromCol, move.FromRow, move.ToCol, move.ToRow);
                
                if (move.moveType == MoveType.EnPassant)
                {
                    int captureRow = piece.pieceColor == PieceColor.White ? move.ToRow - 1 : move.ToRow + 1;
                    simulatedState.ClearSquare(move.ToCol, captureRow);
                }

                if (!IsInCheck(piece.pieceColor, simulatedState))
                {
                    validMoves.Add(move);
                }
            }

            return validMoves;
        }

        /// <summary>
        /// Check if a color is in checkmate
        /// </summary>
        public static bool IsCheckmate(PieceColor color, BoardState state)
        {
            if (!IsInCheck(color, state))
                return false;

            return !HasAnyValidMoves(color, state);
        }

        /// <summary>
        /// Check if a color is in stalemate
        /// </summary>
        public static bool IsStalemate(PieceColor color, BoardState state)
        {
            if (IsInCheck(color, state))
                return false;

            return !HasAnyValidMoves(color, state);
        }

        private static bool HasAnyValidMoves(PieceColor color, BoardState state)
        {
            List<ChessPiece> pieces = state.GetAllPieces(color);

            foreach (ChessPiece piece in pieces)
            {
                if (piece == null) continue;

                List<Move> validMoves = GetValidMoves(piece, state);
                if (validMoves.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
