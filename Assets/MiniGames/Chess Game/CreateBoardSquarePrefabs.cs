using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Editor script to create board square prefabs
/// </summary>
public class CreateBoardSquarePrefabs : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Chess/Create Board Square Prefabs")]
    public static void CreatePrefabs()
    {
        // Create Resources folder structure if it doesn't exist
        string folderPath = "Assets/Resources/Prefabs/Board";
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs"))
            AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Prefabs/Board"))
            AssetDatabase.CreateFolder("Assets/Resources/Prefabs", "Board");

        // Colors
        Color lightSquareColor = new Color(240f / 255f, 217f / 255f, 181f / 255f);
        Color darkSquareColor = new Color(181f / 255f, 136f / 255f, 99f / 255f);

        // Create light square prefab
        CreateSquarePrefab("LightSquare", lightSquareColor, folderPath);

        // Create dark square prefab
        CreateSquarePrefab("DarkSquare", darkSquareColor, folderPath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Board square prefabs created successfully!");
    }

    private static void CreateSquarePrefab(string name, Color color, string folderPath)
    {
        // Create GameObject
        GameObject square = new GameObject(name);

        // Add SpriteRenderer
        SpriteRenderer renderer = square.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSquareSprite();
        renderer.color = color;
        renderer.sortingOrder = 0;

        // Save as prefab
        string prefabPath = $"{folderPath}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(square, prefabPath);

        // Clean up
        DestroyImmediate(square);

        Debug.Log($"Created prefab: {prefabPath}");
    }

    private static Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }
#endif
}
