namespace MiniGame_Chess
{
    using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif

    public class CreateChessPiecePrefabs
    {
    public static void Execute()
    {
#if UNITY_EDITOR
        // Ensure the Prefabs/Pieces folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Pieces"))
        {
            AssetDatabase.CreateFolder("Assets/Prefabs", "Pieces");
        }

        PieceType[] pieceTypes = { PieceType.King, PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight, PieceType.Pawn };
        PieceColor[] pieceColors = { PieceColor.White, PieceColor.Black };

        foreach (PieceColor color in pieceColors)
        {
            foreach (PieceType type in pieceTypes)
            {
                CreatePiecePrefab(type, color);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Successfully created all 12 chess piece prefabs in Assets/Prefabs/Pieces/");
#endif
    }

#if UNITY_EDITOR
    private static void CreatePiecePrefab(PieceType type, PieceColor color)
    {
        // Create GameObject
        string pieceName = $"{color}{type}";
        GameObject pieceObj = new GameObject(pieceName);

        // Add ChessPiece component
        ChessPiece piece = pieceObj.AddComponent<ChessPiece>();
        
        // Add SpriteRenderer
        SpriteRenderer renderer = pieceObj.AddComponent<SpriteRenderer>();
        renderer.sprite = SpriteGenerator.GenerateSprite(type, color);
        renderer.sortingOrder = 10;

        // Initialize the piece (this sets up the sprite)
        piece.pieceType = type;
        piece.pieceColor = color;

        // Save as prefab
        string prefabPath = $"Assets/Prefabs/Pieces/{pieceName}.prefab";
        
        // Delete existing prefab if it exists
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            AssetDatabase.DeleteAsset(prefabPath);
        }

        // Create new prefab
        PrefabUtility.SaveAsPrefabAsset(pieceObj, prefabPath);
        
        // Clean up the temporary GameObject
        Object.DestroyImmediate(pieceObj);
        
        Debug.Log($"Created prefab: {prefabPath}");
    }
#endif
    }
}
