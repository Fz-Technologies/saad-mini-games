namespace MiniGame_Chess
{
    using UnityEngine;

    /// <summary>
    /// Spawns all chess pieces in their starting positions
    /// </summary>
    public class PieceSpawner : MonoBehaviour
    {
        private GameManager gameManager;
        private BoardManager boardManager;

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager, BoardManager board)
        {
            gameManager = manager;
            boardManager = board;
        }
    /// <summary>
    /// Get the prefab for a specific piece type and color
    /// </summary>
    private GameObject GetPiecePrefab(PieceType type, PieceColor color)
    {
        string colorName = color == PieceColor.White ? "White" : "Black";
        string typeName = type.ToString();
        string prefabPath = $"Prefabs/Pieces/{colorName}{typeName}";
        
        GameObject prefab = Resources.Load<GameObject>(prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"Failed to load prefab at path: {prefabPath}");
        }
        return prefab;
    }

    /// <summary>
    /// Spawn all 32 pieces in standard chess starting positions
    /// </summary>
    public void SpawnAllPieces(BoardState boardState)
    {
        GameObject piecesParent = new GameObject("Pieces");
        piecesParent.transform.SetParent(transform);

        // White pieces (rows 0 and 1)
        SpawnBackRank(PieceColor.White, 0, piecesParent.transform, boardState);
        SpawnPawnRank(PieceColor.White, 1, piecesParent.transform, boardState);

        // Black pieces (rows 6 and 7)
        SpawnPawnRank(PieceColor.Black, 6, piecesParent.transform, boardState);
        SpawnBackRank(PieceColor.Black, 7, piecesParent.transform, boardState);
    }

    /// <summary>
    /// Spawn the back rank (Rook, Knight, Bishop, Queen, King, Bishop, Knight, Rook)
    /// </summary>
    private void SpawnBackRank(PieceColor color, int row, Transform parent, BoardState boardState)
    {
        PieceType[] backRank = {
            PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
            PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook
        };

        for (int col = 0; col < 8; col++)
        {
            SpawnPiece(backRank[col], color, col, row, parent, boardState);
        }
    }

    /// <summary>
    /// Spawn a rank of pawns
    /// </summary>
    private void SpawnPawnRank(PieceColor color, int row, Transform parent, BoardState boardState)
    {
        for (int col = 0; col < 8; col++)
        {
            SpawnPiece(PieceType.Pawn, color, col, row, parent, boardState);
        }
    }

    /// <summary>
    /// Spawn a single piece
    /// </summary>
    private void SpawnPiece(PieceType type, PieceColor color, int col, int row, Transform parent, BoardState boardState)
    {
        GameObject prefab = GetPiecePrefab(type, color);
        if (prefab == null)
        {
            Debug.LogError($"Cannot spawn {color} {type} - prefab not found");
            return;
        }

        GameObject pieceObj = Instantiate(prefab, parent);
        string pieceName = $"{color}{type}_{col}_{row}";
        pieceObj.name = pieceName;
        
        // Increase piece scale significantly for better visibility
        pieceObj.transform.localScale = Vector3.one * 3f;

        ChessPiece piece = pieceObj.GetComponent<ChessPiece>();
        if (piece != null)
        {
            piece.SetReferences(boardManager);  // Set references FIRST
            piece.Initialize(type, color, col, row);  // Then initialize (which calls UpdateWorldPosition)
            boardState.SetPieceAt(col, row, piece);
        }
        else
        {
            Debug.LogError($"Prefab {prefab.name} does not have ChessPiece component");
        }
    }

    /// <summary>
    /// Spawn a promoted piece (used by MoveExecutor)
    /// </summary>
    public GameObject SpawnPromotedPiece(PieceType type, PieceColor color, int col, int row, Transform parent)
    {
        GameObject prefab = GetPiecePrefab(type, color);
        if (prefab == null)
        {
            Debug.LogError($"Cannot spawn promoted {color} {type} - prefab not found");
            return null;
        }

        GameObject pieceObj = Instantiate(prefab, parent);
        string pieceName = $"{color}{type}_{col}_{row}";
        pieceObj.name = pieceName;
        
        // Increase piece scale significantly for better visibility
        pieceObj.transform.localScale = Vector3.one * 3f;

        ChessPiece piece = pieceObj.GetComponent<ChessPiece>();
        if (piece != null)
        {
            piece.SetReferences(boardManager);  // Set references FIRST
            piece.Initialize(type, color, col, row);  // Then initialize
            piece.SetHasMoved(true);
        }

        return pieceObj;
    }
    }
}
