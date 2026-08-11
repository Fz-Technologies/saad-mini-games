namespace MiniGame_Chess
{
    using UnityEngine;

    /// <summary>
    /// Represents a chess move with all necessary information
    /// </summary>
    [System.Serializable]
    public class Move
    {
        public int FromCol;
        public int FromRow;
        public int ToCol;
        public int ToRow;
        public ChessPiece Piece;
        public MoveType moveType;
        public ChessPiece CapturedPiece;
        public PieceType PromotionPieceType;

        public Move(int fromCol, int fromRow, int toCol, int toRow, ChessPiece piece, MoveType type = MoveType.Normal)
        {
            FromCol = fromCol;
            FromRow = fromRow;
            ToCol = toCol;
            ToRow = toRow;
            Piece = piece;
            moveType = type;
            CapturedPiece = null;
            PromotionPieceType = PieceType.Queen;
        }
    }

    public enum MoveType
    {
        Normal,
        Capture,
        EnPassant,
        Castling,
        Promotion
    }

    public enum PieceType
    {
        King,
        Queen,
        Rook,
        Bishop,
        Knight,
        Pawn
    }

    public enum PieceColor
    {
        White,
        Black
    }

    public enum AIDifficulty
    {
        Easy,
        Hard,
        Extreme
    }

    public enum GameState
    {
        WaitingForInput,
        PieceSelected,
        GameOver,
        Promotion,
        DifficultySelection
    }
}
