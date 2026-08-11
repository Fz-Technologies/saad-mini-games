using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

/// <summary>
/// Editor utility to automatically setup all Ludo dice
/// </summary>
public class LudoDiceAutoSetup : EditorWindow
{
    private Sprite[] diceFaceSprites = new Sprite[6];

    [MenuItem("Window/Ludo/Auto-Setup Dice")]
    public static void ShowWindow()
    {
        GetWindow<LudoDiceAutoSetup>("Ludo Dice Setup");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Ludo Dice Auto-Setup", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "This tool will automatically:\n" +
            "1. Add LudoDiceController to all 4 dice\n" +
            "2. Add Button component if missing\n" +
            "3. Set the correct Color for each dice\n" +
            "4. Link to the correct Dice Container Image\n" +
            "5. Assign dice face sprites (1-6)",
            MessageType.Info);

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField("Dice Face Sprites (1-6)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Drag the 6 dice face sprites from LODU folder (1.png through 6.png)", MessageType.None);

        for (int i = 0; i < 6; i++)
        {
            diceFaceSprites[i] = (Sprite)EditorGUILayout.ObjectField($"Dice {i + 1}", diceFaceSprites[i], typeof(Sprite), false);
        }

        EditorGUILayout.Space(10);

        GUI.enabled = AllSpritesAssigned();
        if (GUILayout.Button("Auto-Setup All Dice", GUILayout.Height(40)))
        {
            SetupAllDice();
        }
        GUI.enabled = true;

        if (!AllSpritesAssigned())
        {
            EditorGUILayout.HelpBox("Please assign all 6 dice face sprites before setup!", MessageType.Warning);
        }

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField("Manual Setup", EditorStyles.boldLabel);

        if (GUILayout.Button("Setup Yellow Dice Only"))
        {
            SetupDice("Yellow Dice", PlayerColor.Yellow, "Yellow's Dice Container");
        }

        if (GUILayout.Button("Setup Green Dice Only"))
        {
            SetupDice("Green Dice", PlayerColor.Green, "Green's Dice Container");
        }

        if (GUILayout.Button("Setup Red Dice Only"))
        {
            SetupDice("Red Dice", PlayerColor.Red, "Red's Dice Container");
        }

        if (GUILayout.Button("Setup Blue Dice Only"))
        {
            SetupDice("Blue Dice", PlayerColor.Blue, "Blue's Dice Container");
        }
    }

    private bool AllSpritesAssigned()
    {
        foreach (Sprite sprite in diceFaceSprites)
        {
            if (sprite == null) return false;
        }
        return true;
    }

    private void SetupAllDice()
    {
        int totalSetup = 0;

        totalSetup += SetupDice("Yellow Dice", PlayerColor.Yellow, "Yellow's Dice Container") ? 1 : 0;
        totalSetup += SetupDice("Green Dice", PlayerColor.Green, "Green's Dice Container") ? 1 : 0;
        totalSetup += SetupDice("Red Dice", PlayerColor.Red, "Red's Dice Container") ? 1 : 0;
        totalSetup += SetupDice("Blue Dice", PlayerColor.Blue, "Blue's Dice Container") ? 1 : 0;

        EditorUtility.DisplayDialog("Dice Setup Complete",
            $"Successfully setup {totalSetup} dice!\n\n" +
            "All dice now have:\n" +
            "- LudoDiceController component\n" +
            "- Button component\n" +
            "- Correct Color assigned\n" +
            "- Linked to Dice Container Image\n" +
            "- All 6 dice face sprites assigned",
            "OK");

        Debug.Log($"[Ludo Dice Setup] Completed! {totalSetup} dice configured.");
    }

    private bool SetupDice(string diceName, PlayerColor color, string containerName)
    {
        // Find the dice GameObject
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        GameObject dice = null;

        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains(diceName))
            {
                dice = obj;
                break;
            }
        }

        if (dice == null)
        {
            Debug.LogWarning($"[Ludo Dice Setup] Could not find {diceName} in hierarchy!");
            return false;
        }

        // Add Button if missing
        Button button = dice.GetComponent<Button>();
        if (button == null)
        {
            button = dice.AddComponent<Button>();
            Debug.Log($"[Ludo Dice Setup] Added Button to {diceName}");
        }

        // Add or get LudoDiceController
        LudoDiceController diceController = dice.GetComponent<LudoDiceController>();
        if (diceController == null)
        {
            diceController = dice.AddComponent<LudoDiceController>();
            Debug.Log($"[Ludo Dice Setup] Added LudoDiceController to {diceName}");
        }

        // Set color
        diceController.diceColor = color;

        // Find the dice container and its image
        GameObject container = null;
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains(containerName))
            {
                container = obj;
                break;
            }
        }

        if (container != null)
        {
            // Find Image component in container or its children
            Image diceNumberImage = container.GetComponentInChildren<Image>();
            
            if (diceNumberImage == null)
            {
                // If no image found, check container itself
                diceNumberImage = container.GetComponent<Image>();
            }

            if (diceNumberImage != null)
            {
                // Use SerializedObject to set the field
                SerializedObject serializedController = new SerializedObject(diceController);
                SerializedProperty diceImageProp = serializedController.FindProperty("diceNumberImage");
                diceImageProp.objectReferenceValue = diceNumberImage;
                serializedController.ApplyModifiedProperties();

                Debug.Log($"[Ludo Dice Setup] Linked {diceName} to {containerName} Image");
            }
            else
            {
                Debug.LogWarning($"[Ludo Dice Setup] Could not find Image in {containerName}!");
            }
        }
        else
        {
            Debug.LogWarning($"[Ludo Dice Setup] Could not find {containerName} in hierarchy!");
        }

        // Assign dice face sprites
        if (AllSpritesAssigned())
        {
            SerializedObject serializedController = new SerializedObject(diceController);
            SerializedProperty diceFacesProp = serializedController.FindProperty("diceFaces");
            
            diceFacesProp.arraySize = 6;
            for (int i = 0; i < 6; i++)
            {
                diceFacesProp.GetArrayElementAtIndex(i).objectReferenceValue = diceFaceSprites[i];
            }
            
            serializedController.ApplyModifiedProperties();
            Debug.Log($"[Ludo Dice Setup] Assigned 6 dice sprites to {diceName}");
        }

        // Mark as dirty
        EditorUtility.SetDirty(dice);

        Debug.Log($"[Ludo Dice Setup] {diceName}: Color={color}, Container={containerName}");
        return true;
    }
}
