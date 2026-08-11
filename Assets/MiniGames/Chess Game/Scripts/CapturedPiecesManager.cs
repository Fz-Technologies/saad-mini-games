namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections.Generic;

    /// <summary>
    /// Manages the display of captured pieces
    /// </summary>
    public class CapturedPiecesManager : MonoBehaviour
    {
        private GameManager gameManager;

    private List<GameObject> capturedWhitePieces = new List<GameObject>();
    private List<GameObject> capturedBlackPieces = new List<GameObject>();

    // Positions for captured pieces display
    // Left panel: x from -21.9 to -19.4, y from -5.0 to 5.5715
    // Right panel: x from 19.4 to 21.9, y from -5.0 to 5.5715
    private Vector3 blackCapturedStartPos = new Vector3(-23.31f, 5.0f, 0); // Top-left of left panel
    private Vector3 whiteCapturedStartPos = new Vector3(18.28f, 5.0f, 0);  // Top-left of right panel
    private float capturedPieceSpacingX = 5.03f; // Spacing to reach right column (-18.28 and 23.31)
    private float capturedPieceSpacingY = 2.5f; // Lots of vertical spacing between rows
    private float capturedPieceScale = 3.0f; // Significantly bigger pieces

        /// <summary>
        /// Set references to required managers
        /// </summary>
        public void SetReferences(GameManager manager)
        {
            gameManager = manager;
        }

    /// <summary>
    /// Add a captured piece to the display
    /// </summary>
    public void AddCapturedPiece(ChessPiece piece)
    {
        if (piece == null)
            return;

        Debug.Log($"Adding captured piece: {piece.pieceColor} {piece.pieceType}");

        // Create a visual copy of the piece using its actual sprite
        GameObject capturedPieceObj = new GameObject($"Captured_{piece.pieceColor}_{piece.pieceType}");
        capturedPieceObj.transform.SetParent(transform);

        // Add sprite renderer and copy the sprite from the original piece
        SpriteRenderer renderer = capturedPieceObj.AddComponent<SpriteRenderer>();
        SpriteRenderer originalRenderer = piece.GetComponent<SpriteRenderer>();
        if (originalRenderer != null && originalRenderer.sprite != null)
        {
            renderer.sprite = originalRenderer.sprite;
        }
        renderer.sortingOrder = 20;

        // Scale down the captured piece
        capturedPieceObj.transform.localScale = Vector3.one * capturedPieceScale;

        // Position the captured piece
        if (piece.pieceColor == PieceColor.White)
        {
            // White pieces captured by Black go to the RIGHT panel (BLACK CAPTURED)
            int index = capturedWhitePieces.Count;
            int row = index / 2; // 2 columns
            int col = index % 2;
            
            Vector3 position = whiteCapturedStartPos + new Vector3(col * capturedPieceSpacingX, -row * capturedPieceSpacingY, 0);
            capturedPieceObj.transform.position = position;
            
            Debug.Log($"White piece #{index} positioned at {position} (row {row}, col {col})");
            capturedWhitePieces.Add(capturedPieceObj);
        }
        else
        {
            // Black pieces captured by White go to the LEFT panel (WHITE CAPTURED)
            int index = capturedBlackPieces.Count;
            int row = index / 2; // 2 columns
            int col = index % 2;
            
            Vector3 position = blackCapturedStartPos + new Vector3(col * capturedPieceSpacingX, -row * capturedPieceSpacingY, 0);
            capturedPieceObj.transform.position = position;
            
            Debug.Log($"Black piece #{index} positioned at {position} (row {row}, col {col})");
            capturedBlackPieces.Add(capturedPieceObj);
        }
    }

    /// <summary>
    /// Clear all captured pieces (for game restart)
    /// </summary>
    public void ClearAllCapturedPieces()
    {
        foreach (GameObject piece in capturedWhitePieces)
        {
            if (piece != null)
                Destroy(piece);
        }
        
        foreach (GameObject piece in capturedBlackPieces)
        {
            if (piece != null)
                Destroy(piece);
        }
        
        capturedWhitePieces.Clear();
        capturedBlackPieces.Clear();
    }

    /// <summary>
    /// Create visual backgrounds for captured piece areas
    /// </summary>
    public void CreateCapturedPieceAreas()
    {
        // No panels or labels - just empty parent objects for organization
        GameObject leftPanel = new GameObject("LeftCapturedPanel");
        leftPanel.transform.SetParent(transform);
        leftPanel.transform.position = new Vector3(-20.65f, 0f, 0);
        
        GameObject rightPanel = new GameObject("RightCapturedPanel");
        rightPanel.transform.SetParent(transform);
        rightPanel.transform.position = new Vector3(20.65f, 0f, 0);
    }
    }
}
