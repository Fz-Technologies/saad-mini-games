using UnityEngine;
using UnityEditor;

/// <summary>
/// Auto-assigns all pieces and dice to the GameManager
/// </summary>
public class LudoGameManagerAutoSetup : EditorWindow
{
    [MenuItem("Window/Ludo/Auto-Assign GameManager References")]
    public static void ShowWindow()
    {
        AutoAssignReferences();
    }

    [MenuItem("GameObject/Ludo/Auto-Assign GameManager", false, 0)]
    private static void AutoAssignFromContextMenu()
    {
        AutoAssignReferences();
    }

    private static void AutoAssignReferences()
    {
        // Find GameManager
        LudoGameManager gameManager = FindObjectOfType<LudoGameManager>();
        
        if (gameManager == null)
        {
            EditorUtility.DisplayDialog("Error", "No LudoGameManager found in scene!", "OK");
            return;
        }

        int piecesAssigned = 0;
        int diceAssigned = 0;

        // Find all pieces
        LudoPlayerPiece[] allPieces = FindObjectsOfType<LudoPlayerPiece>();
        
        SerializedObject serializedManager = new SerializedObject(gameManager);
        
        // Assign Yellow pieces
        SerializedProperty yellowPiecesProp = serializedManager.FindProperty("yellowPieces");
        yellowPiecesProp.arraySize = 4;
        int yellowIndex = 0;
        foreach (LudoPlayerPiece piece in allPieces)
        {
            if (piece.color == PlayerColor.Yellow && yellowIndex < 4)
            {
                yellowPiecesProp.GetArrayElementAtIndex(yellowIndex).objectReferenceValue = piece;
                yellowIndex++;
                piecesAssigned++;
            }
        }

        // Assign Green pieces
        SerializedProperty greenPiecesProp = serializedManager.FindProperty("greenPieces");
        greenPiecesProp.arraySize = 4;
        int greenIndex = 0;
        foreach (LudoPlayerPiece piece in allPieces)
        {
            if (piece.color == PlayerColor.Green && greenIndex < 4)
            {
                greenPiecesProp.GetArrayElementAtIndex(greenIndex).objectReferenceValue = piece;
                greenIndex++;
                piecesAssigned++;
            }
        }

        // Assign Red pieces
        SerializedProperty redPiecesProp = serializedManager.FindProperty("redPieces");
        redPiecesProp.arraySize = 4;
        int redIndex = 0;
        foreach (LudoPlayerPiece piece in allPieces)
        {
            if (piece.color == PlayerColor.Red && redIndex < 4)
            {
                redPiecesProp.GetArrayElementAtIndex(redIndex).objectReferenceValue = piece;
                redIndex++;
                piecesAssigned++;
            }
        }

        // Assign Blue pieces
        SerializedProperty bluePiecesProp = serializedManager.FindProperty("bluePieces");
        bluePiecesProp.arraySize = 4;
        int blueIndex = 0;
        foreach (LudoPlayerPiece piece in allPieces)
        {
            if (piece.color == PlayerColor.Blue && blueIndex < 4)
            {
                bluePiecesProp.GetArrayElementAtIndex(blueIndex).objectReferenceValue = piece;
                blueIndex++;
                piecesAssigned++;
            }
        }

        // Find and assign dice
        LudoDiceController[] allDice = FindObjectsOfType<LudoDiceController>();
        
        foreach (LudoDiceController dice in allDice)
        {
            switch (dice.diceColor)
            {
                case PlayerColor.Yellow:
                    serializedManager.FindProperty("yellowDice").objectReferenceValue = dice;
                    diceAssigned++;
                    break;
                case PlayerColor.Green:
                    serializedManager.FindProperty("greenDice").objectReferenceValue = dice;
                    diceAssigned++;
                    break;
                case PlayerColor.Red:
                    serializedManager.FindProperty("redDice").objectReferenceValue = dice;
                    diceAssigned++;
                    break;
                case PlayerColor.Blue:
                    serializedManager.FindProperty("blueDice").objectReferenceValue = dice;
                    diceAssigned++;
                    break;
            }
        }

        serializedManager.ApplyModifiedProperties();
        
        EditorUtility.SetDirty(gameManager);
        
        string message = $"GameManager Setup Complete!\n\n" +
                        $"✅ {piecesAssigned} pieces assigned\n" +
                        $"✅ {diceAssigned} dice assigned\n\n" +
                        $"Yellow: {yellowIndex} pieces\n" +
                        $"Green: {greenIndex} pieces\n" +
                        $"Red: {redIndex} pieces\n" +
                        $"Blue: {blueIndex} pieces";
        
        EditorUtility.DisplayDialog("Success", message, "OK");
        
        Debug.Log("[Ludo Setup] GameManager auto-assignment complete!");
        Debug.Log($"[Ludo Setup] Assigned {piecesAssigned} pieces and {diceAssigned} dice");
    }
}
