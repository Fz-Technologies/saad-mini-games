using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility to automatically setup all Ludo pieces based on their hierarchy position
/// Also adds context menu for individual piece setup
/// </summary>
public class LudoPieceAutoSetup : EditorWindow
{
    [MenuItem("Window/Ludo/Auto-Setup Pieces")]
    public static void ShowWindow()
    {
        GetWindow<LudoPieceAutoSetup>("Ludo Piece Setup");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Ludo Piece Auto-Setup", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "This tool will automatically:\n" +
            "1. Add LudoPlayerPiece component to all pieces\n" +
            "2. Set the correct Color based on parent folder\n" +
            "3. Set the Index (0-3) based on position in hierarchy\n" +
            "4. Configure default movement settings",
            MessageType.Info);

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Auto-Setup All Pieces", GUILayout.Height(40)))
        {
            SetupAllPieces();
        }

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField("Manual Setup", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Setup Yellow Pieces Only"))
        {
            SetupPlayerPieces("YellowPlayer", PlayerColor.Yellow);
        }
        
        if (GUILayout.Button("Setup Green Pieces Only"))
        {
            SetupPlayerPieces("GreenPlayer", PlayerColor.Green);
        }
        
        if (GUILayout.Button("Setup Red Pieces Only"))
        {
            SetupPlayerPieces("RedPlayer", PlayerColor.Red);
        }
        
        if (GUILayout.Button("Setup Blue Pieces Only"))
        {
            SetupPlayerPieces("BluePlayer", PlayerColor.Blue);
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Remove All LudoPlayerPiece Components"))
        {
            if (EditorUtility.DisplayDialog("Remove Components",
                "Are you sure you want to remove LudoPlayerPiece from all pieces?",
                "Yes", "Cancel"))
            {
                RemoveAllComponents();
            }
        }
    }

    private void SetupAllPieces()
    {
        int totalSetup = 0;

        totalSetup += SetupPlayerPieces("YellowPlayer", PlayerColor.Yellow);
        totalSetup += SetupPlayerPieces("GreenPlayer", PlayerColor.Green);
        totalSetup += SetupPlayerPieces("RedPlayer", PlayerColor.Red);
        totalSetup += SetupPlayerPieces("BluePlayer", PlayerColor.Blue);

        EditorUtility.DisplayDialog("Setup Complete",
            $"Successfully setup {totalSetup} pieces!\n\n" +
            "All pieces now have:\n" +
            "- LudoPlayerPiece component\n" +
            "- Correct Color assigned\n" +
            "- Index (0-3) based on hierarchy order\n" +
            "- Default movement settings",
            "OK");

        Debug.Log($"[Ludo Setup] Completed! {totalSetup} pieces configured.");
    }

    private int SetupPlayerPieces(string playerFolderName, PlayerColor color)
    {
        // Find the player folder in hierarchy
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        GameObject playerFolder = null;

        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains(playerFolderName))
            {
                playerFolder = obj;
                break;
            }
        }

        if (playerFolder == null)
        {
            Debug.LogWarning($"[Ludo Setup] Could not find {playerFolderName} in hierarchy!");
            return 0;
        }

        int setupCount = 0;

        // Get all children (pieces)
        for (int i = 0; i < playerFolder.transform.childCount; i++)
        {
            Transform pieceTransform = playerFolder.transform.GetChild(i);
            GameObject piece = pieceTransform.gameObject;

            // Add or get LudoPlayerPiece component
            LudoPlayerPiece pieceScript = piece.GetComponent<LudoPlayerPiece>();
            if (pieceScript == null)
            {
                pieceScript = piece.AddComponent<LudoPlayerPiece>();
                Debug.Log($"[Ludo Setup] Added LudoPlayerPiece to {piece.name}");
            }

            // Set color
            pieceScript.color = color;

            // Set index based on position in hierarchy (0-3)
            pieceScript.pieceIndex = i;

            // Mark as dirty to save changes
            EditorUtility.SetDirty(piece);

            setupCount++;

            Debug.Log($"[Ludo Setup] {piece.name}: Color={color}, Index={i}");
        }

        return setupCount;
    }

    private void RemoveAllComponents()
    {
        int removedCount = 0;
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            LudoPlayerPiece piece = obj.GetComponent<LudoPlayerPiece>();
            if (piece != null)
            {
                DestroyImmediate(piece);
                removedCount++;
            }
        }

        Debug.Log($"[Ludo Setup] Removed LudoPlayerPiece from {removedCount} objects");
        EditorUtility.DisplayDialog("Remove Complete",
            $"Removed LudoPlayerPiece from {removedCount} objects",
            "OK");
    }
}


/// <summary>
/// Context menu options for individual pieces
/// </summary>
public class LudoPieceContextMenu
{
    [MenuItem("CONTEXT/LudoPlayerPiece/Auto-Detect Index from Hierarchy")]
    private static void AutoDetectIndex(MenuCommand command)
    {
        LudoPlayerPiece piece = (LudoPlayerPiece)command.context;
        Transform parent = piece.transform.parent;
        
        if (parent != null)
        {
            int index = piece.transform.GetSiblingIndex();
            piece.pieceIndex = index;
            
            EditorUtility.SetDirty(piece);
            Debug.Log($"[Ludo] Set {piece.gameObject.name} index to {index} (based on hierarchy position)");
        }
    }
    
    [MenuItem("CONTEXT/LudoPlayerPiece/Auto-Detect Color from Parent")]
    private static void AutoDetectColor(MenuCommand command)
    {
        LudoPlayerPiece piece = (LudoPlayerPiece)command.context;
        Transform parent = piece.transform.parent;
        
        if (parent != null)
        {
            string parentName = parent.name.ToLower();
            
            if (parentName.Contains("yellow"))
            {
                piece.color = PlayerColor.Yellow;
                Debug.Log($"[Ludo] Set {piece.gameObject.name} to Yellow");
            }
            else if (parentName.Contains("green"))
            {
                piece.color = PlayerColor.Green;
                Debug.Log($"[Ludo] Set {piece.gameObject.name} to Green");
            }
            else if (parentName.Contains("red"))
            {
                piece.color = PlayerColor.Red;
                Debug.Log($"[Ludo] Set {piece.gameObject.name} to Red");
            }
            else if (parentName.Contains("blue"))
            {
                piece.color = PlayerColor.Blue;
                Debug.Log($"[Ludo] Set {piece.gameObject.name} to Blue");
            }
            
            EditorUtility.SetDirty(piece);
        }
    }
    
    [MenuItem("CONTEXT/LudoPlayerPiece/Auto-Setup This Piece")]
    private static void AutoSetupPiece(MenuCommand command)
    {
        AutoDetectColor(command);
        AutoDetectIndex(command);
    }
}
