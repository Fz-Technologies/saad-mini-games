namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Simple chess AI that works on all platforms without external dependencies
    /// </summary>
    public class SimpleChessAI
    {
        private System.Random random = new System.Random();

        /// <summary>
        /// Get the best move for the AI based on difficulty
        /// </summary>
        public Move GetBestMove(BoardState state, PieceColor aiColor, AIDifficulty difficulty)
        {
            List<Move> allMoves = GetAllValidMoves(state, aiColor);
            
            if (allMoves.Count == 0)
            {
                Debug.LogError("No valid moves available for AI!");
                return null;
            }

            switch (difficulty)
            {
                case AIDifficulty.Easy:
                    return GetRandomMove(allMoves);
                
                case AIDifficulty.Hard:
                    return GetSmartMove(allMoves, state);
                
                case AIDifficulty.Extreme:
                    return GetBestMoveWithLookahead(allMoves, state, aiColor);
                
                default:
                    return GetRandomMove(allMoves);
            }
        }

        /// <summary>
        /// Get all valid moves for a color
        /// </summary>
        private List<Move> GetAllValidMoves(BoardState state, PieceColor color)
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

        /// <summary>
        /// Get a random move (Easy difficulty)
        /// </summary>
        private Move GetRandomMove(List<Move> moves)
        {
            int index = random.Next(moves.Count);
            return moves[index];
        }

        /// <summary>
        /// Get a smart move with basic evaluation (Hard difficulty)
        /// </summary>
        private Move GetSmartMove(List<Move> moves, BoardState state)
        {
            // Prioritize captures, then other moves
            List<Move> captureMoves = moves.Where(m => m.CapturedPiece != null).ToList();
            
            if (captureMoves.Count > 0)
            {
                // Choose the best capture (highest value piece)
                Move bestCapture = captureMoves[0];
                int bestValue = GetPieceValue(bestCapture.CapturedPiece.pieceType);
                
                foreach (Move move in captureMoves)
                {
                    int value = GetPieceValue(move.CapturedPiece.pieceType);
                    if (value > bestValue)
                    {
                        bestValue = value;
                        bestCapture = move;
                    }
                }
                
                return bestCapture;
            }
            
            // No captures available, make a random move
            return GetRandomMove(moves);
        }

        /// <summary>
        /// Get best move with 1-ply lookahead (Extreme difficulty)
        /// </summary>
        private Move GetBestMoveWithLookahead(List<Move> moves, BoardState state, PieceColor aiColor)
        {
            Move bestMove = moves[0];
            int bestScore = int.MinValue;
            
            foreach (Move move in moves)
            {
                // Simulate the move
                BoardState simulatedState = SimulateMove(state, move);
                
                // Evaluate the position
                int score = EvaluatePosition(simulatedState, aiColor);
                
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }
            
            return bestMove;
        }

        /// <summary>
        /// Simulate a move and return the resulting board state
        /// </summary>
        private BoardState SimulateMove(BoardState state, Move move)
        {
            BoardState newState = state.Clone();
            
            // Execute the move on the cloned state
            ChessPiece piece = newState.GetPieceAt(move.FromCol, move.FromRow);
            if (piece != null)
            {
                newState.MovePiece(move.FromCol, move.FromRow, move.ToCol, move.ToRow);
            }
            
            return newState;
        }

        /// <summary>
        /// Evaluate the board position (positive = good for AI)
        /// </summary>
        private int EvaluatePosition(BoardState state, PieceColor aiColor)
        {
            int score = 0;
            
            // Count material
            List<ChessPiece> aiPieces = state.GetAllPieces(aiColor);
            List<ChessPiece> opponentPieces = state.GetAllPieces(aiColor == PieceColor.White ? PieceColor.Black : PieceColor.White);
            
            foreach (ChessPiece piece in aiPieces)
            {
                score += GetPieceValue(piece.pieceType);
            }
            
            foreach (ChessPiece piece in opponentPieces)
            {
                score -= GetPieceValue(piece.pieceType);
            }
            
            return score;
        }

        /// <summary>
        /// Get the value of a piece type
        /// </summary>
        private int GetPieceValue(PieceType type)
        {
            switch (type)
            {
                case PieceType.Pawn: return 1;
                case PieceType.Knight: return 3;
                case PieceType.Bishop: return 3;
                case PieceType.Rook: return 5;
                case PieceType.Queen: return 9;
                case PieceType.King: return 1000;
                default: return 0;
            }
        }
    }
}
