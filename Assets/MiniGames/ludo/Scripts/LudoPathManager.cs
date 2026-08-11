using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages all waypoint positions on the Ludo board for piece movement
/// Defines the path layout, safe zones, home positions, and finish zones
/// </summary>
public class LudoPathManager : MonoBehaviour
{
    public static LudoPathManager Instance { get; private set; }

    [Header("Board Reference")]
    public RectTransform boardTransform;

    [Header("Path Configuration")]
    [Tooltip("Total waypoints around the board (52 common path)")]
    public List<Vector2> commonPath = new List<Vector2>();

    [Header("Home Stretch Paths (6 positions each leading to finish)")]
    public List<Vector2> yellowHomePath = new List<Vector2>();
    public List<Vector2> greenHomePath = new List<Vector2>();
    public List<Vector2> redHomePath = new List<Vector2>();
    public List<Vector2> blueHomePath = new List<Vector2>();

    [Header("Safe Zones (Star Positions)")]
    [Tooltip("Positions where pieces cannot be captured")]
    public List<int> safeZoneIndices = new List<int>();

    [Header("Starting Positions")]
    [Tooltip("Where pieces spawn from home")]
    public Vector2 yellowStartPos;
    public Vector2 greenStartPos;
    public Vector2 redStartPos;
    public Vector2 blueStartPos;

    [Header("Entry Points to Home Stretch")]
    [Tooltip("Index in commonPath where each color enters their home stretch")]
    public int yellowEntryIndex = 36;
    public int greenEntryIndex = 3;
    public int redEntryIndex = 14;
    public int blueEntryIndex = 25;

    [Header("Home Base Positions (Where pieces wait)")]
    public Vector2[] yellowHomePositions = new Vector2[4];
    public Vector2[] greenHomePositions = new Vector2[4];
    public Vector2[] redHomePositions = new Vector2[4];
    public Vector2[] blueHomePositions = new Vector2[4];

    [Header("Debug")]
    public bool showGizmos = true;
    public float gizmoRadius = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Initialize default waypoint positions for a standard Ludo board
    /// Call this in editor or adjust positions manually
    /// </summary>
    public void InitializeDefaultPaths()
    {
        // Clear existing paths
        commonPath.Clear();
        yellowHomePath.Clear();
        greenHomePath.Clear();
        redHomePath.Clear();
        blueHomePath.Clear();
        safeZoneIndices.Clear();

        // Get board dimensions
        float boardWidth = boardTransform != null ? boardTransform.rect.width : 874f;
        float boardHeight = boardTransform != null ? boardTransform.rect.height : 866f;

        // Cell size (board divided into 15x15 grid approximately)
        float cellSize = boardWidth / 15f;

        // COMMON PATH (52 waypoints going around the board)
        // Starting from Yellow's entry point, going clockwise

        // Yellow side (bottom) - Moving right
        for (int i = 0; i < 6; i++)
        {
            commonPath.Add(new Vector2(-6 * cellSize + i * cellSize, -6 * cellSize));
        }

        // Right side - Moving up
        for (int i = 0; i < 5; i++)
        {
            commonPath.Add(new Vector2(0 * cellSize, -6 * cellSize + i * cellSize));
        }

        // Green entry
        commonPath.Add(new Vector2(cellSize, 0));

        // Continue right side up
        for (int i = 0; i < 6; i++)
        {
            commonPath.Add(new Vector2(cellSize, cellSize + i * cellSize));
        }

        // Top side - Moving left
        for (int i = 0; i < 6; i++)
        {
            commonPath.Add(new Vector2(cellSize - i * cellSize, 6 * cellSize));
        }

        // Red entry
        commonPath.Add(new Vector2(-cellSize, 6 * cellSize));

        // Continue top side left
        for (int i = 0; i < 6; i++)
        {
            commonPath.Add(new Vector2(-cellSize - i * cellSize, 6 * cellSize));
        }

        // Left side - Moving down
        for (int i = 0; i < 5; i++)
        {
            commonPath.Add(new Vector2(-6 * cellSize, 6 * cellSize - i * cellSize));
        }

        // Blue entry
        commonPath.Add(new Vector2(-6 * cellSize, cellSize));

        // Continue left side down
        for (int i = 0; i < 6; i++)
        {
            commonPath.Add(new Vector2(-6 * cellSize, cellSize - i * cellSize));
        }

        // Bottom side - Moving right (back to start area)
        for (int i = 0; i < 5; i++)
        {
            commonPath.Add(new Vector2(-6 * cellSize + i * cellSize, -6 * cellSize));
        }

        // HOME STRETCH PATHS (6 positions each)

        // Yellow home stretch (moving up from bottom)
        for (int i = 1; i <= 6; i++)
        {
            yellowHomePath.Add(new Vector2(-cellSize, -6 * cellSize + i * cellSize));
        }

        // Green home stretch (moving left from right)
        for (int i = 1; i <= 6; i++)
        {
            greenHomePath.Add(new Vector2(cellSize - i * cellSize, cellSize));
        }

        // Red home stretch (moving down from top)
        for (int i = 1; i <= 6; i++)
        {
            redHomePath.Add(new Vector2(cellSize, 6 * cellSize - i * cellSize));
        }

        // Blue home stretch (moving right from left)
        for (int i = 1; i <= 6; i++)
        {
            blueHomePath.Add(new Vector2(-6 * cellSize + i * cellSize, -cellSize));
        }

        // SAFE ZONES (Star positions - typically every 13th position)
        safeZoneIndices.Add(0);   // Yellow start
        safeZoneIndices.Add(8);   // Safe zone 1
        safeZoneIndices.Add(13);  // Green start
        safeZoneIndices.Add(21);  // Safe zone 2
        safeZoneIndices.Add(26);  // Red start
        safeZoneIndices.Add(34);  // Safe zone 3
        safeZoneIndices.Add(39);  // Blue start
        safeZoneIndices.Add(47);  // Safe zone 4

        // HOME BASE POSITIONS (Where pieces wait before entering game)

        // Yellow home (bottom-left quadrant)
        yellowHomePositions[0] = new Vector2(-4 * cellSize, -4 * cellSize);
        yellowHomePositions[1] = new Vector2(-2 * cellSize, -4 * cellSize);
        yellowHomePositions[2] = new Vector2(-4 * cellSize, -2 * cellSize);
        yellowHomePositions[3] = new Vector2(-2 * cellSize, -2 * cellSize);

        // Green home (bottom-right quadrant)
        greenHomePositions[0] = new Vector2(2 * cellSize, -4 * cellSize);
        greenHomePositions[1] = new Vector2(4 * cellSize, -4 * cellSize);
        greenHomePositions[2] = new Vector2(2 * cellSize, -2 * cellSize);
        greenHomePositions[3] = new Vector2(4 * cellSize, -2 * cellSize);

        // Red home (top-right quadrant)
        redHomePositions[0] = new Vector2(2 * cellSize, 2 * cellSize);
        redHomePositions[1] = new Vector2(4 * cellSize, 2 * cellSize);
        redHomePositions[2] = new Vector2(2 * cellSize, 4 * cellSize);
        redHomePositions[3] = new Vector2(4 * cellSize, 4 * cellSize);

        // Blue home (top-left quadrant)
        blueHomePositions[0] = new Vector2(-4 * cellSize, 2 * cellSize);
        blueHomePositions[1] = new Vector2(-2 * cellSize, 2 * cellSize);
        blueHomePositions[2] = new Vector2(-4 * cellSize, 4 * cellSize);
        blueHomePositions[3] = new Vector2(-2 * cellSize, 4 * cellSize);

        // STARTING POSITIONS (Entry to common path)
        yellowStartPos = commonPath[yellowEntryIndex];
        greenStartPos = commonPath[greenEntryIndex];
        redStartPos = commonPath[redEntryIndex];
        blueStartPos = commonPath[blueEntryIndex];
    }

    /// <summary>
    /// Get position on common path by index
    /// </summary>
    public Vector2 GetCommonPathPosition(int index)
    {
        if (index < 0 || index >= commonPath.Count)
        {
            return Vector2.zero;
        }
        return commonPath[index];
    }

    /// <summary>
    /// Get home stretch position for a specific color and index
    /// </summary>
    public Vector2 GetHomePathPosition(PlayerColor color, int index)
    {
        List<Vector2> path = GetHomePathForColor(color);
        if (index < 0 || index >= path.Count)
        {
            return Vector2.zero;
        }
        return path[index];
    }

    /// <summary>
    /// Check if a position index is a safe zone
    /// </summary>
    public bool IsSafeZone(int index)
    {
        return safeZoneIndices.Contains(index);
    }

    /// <summary>
    /// Get home base positions for a specific color
    /// </summary>
    public Vector2[] GetHomeBasePositions(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return yellowHomePositions;
            case PlayerColor.Green: return greenHomePositions;
            case PlayerColor.Red: return redHomePositions;
            case PlayerColor.Blue: return blueHomePositions;
            default: return yellowHomePositions;
        }
    }

    /// <summary>
    /// Get the entry index for a specific color
    /// </summary>
    public int GetEntryIndex(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return yellowEntryIndex;
            case PlayerColor.Green: return greenEntryIndex;
            case PlayerColor.Red: return redEntryIndex;
            case PlayerColor.Blue: return blueEntryIndex;
            default: return yellowEntryIndex;
        }
    }

    /// <summary>
    /// Get the starting position for a specific color (where pieces go when unlocked with 6)
    /// </summary>
    public Vector2 GetStartPosition(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return yellowStartPos;
            case PlayerColor.Green: return greenStartPos;
            case PlayerColor.Red: return redStartPos;
            case PlayerColor.Blue: return blueStartPos;
            default: return yellowStartPos;
        }
    }

    /// <summary>
    /// Get home stretch path for a color
    /// </summary>
    private List<Vector2> GetHomePathForColor(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return yellowHomePath;
            case PlayerColor.Green: return greenHomePath;
            case PlayerColor.Red: return redHomePath;
            case PlayerColor.Blue: return blueHomePath;
            default: return yellowHomePath;
        }
    }

    /// <summary>
    /// Convert world position to board-relative position
    /// </summary>
    public Vector2 WorldToBoard(Vector3 worldPos)
    {
        if (boardTransform == null) return Vector2.zero;
        return boardTransform.InverseTransformPoint(worldPos);
    }

    /// <summary>
    /// Convert board-relative position to world position
    /// </summary>
    public Vector3 BoardToWorld(Vector2 boardPos)
    {
        if (boardTransform == null) return Vector3.zero;
        return boardTransform.TransformPoint(boardPos);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!showGizmos || boardTransform == null) return;

        // Draw common path in PURPLE
        for (int i = 0; i < commonPath.Count; i++)
        {
            Vector3 worldPos = BoardToWorld(commonPath[i]);
            worldPos.z -= 10f; // Offset in front of board
            
            // Safe zones in green
            if (safeZoneIndices.Contains(i))
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(worldPos, gizmoRadius * 1.5f);
                Gizmos.DrawSphere(worldPos, gizmoRadius);
            }
            else
            {
                // PURPLE circles for common path
                Gizmos.color = new Color(0.6f, 0.2f, 0.8f, 1f); // Purple color
                Gizmos.DrawWireSphere(worldPos, gizmoRadius);
                Gizmos.DrawSphere(worldPos, gizmoRadius * 0.5f);
            }

            // Draw connection to next waypoint
            if (i < commonPath.Count - 1)
            {
                Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
                Vector3 nextPos = BoardToWorld(commonPath[i + 1]);
                nextPos.z -= 10f;
                Gizmos.DrawLine(worldPos, nextPos);
            }
        }

        // Draw home stretch paths
        DrawHomePath(yellowHomePath, Color.yellow, -15f);
        DrawHomePath(greenHomePath, Color.green, -15f);
        DrawHomePath(redHomePath, Color.red, -15f);
        DrawHomePath(blueHomePath, Color.blue, -15f);

        // Draw home base positions
        DrawHomeBase(yellowHomePositions, Color.yellow, -20f);
        DrawHomeBase(greenHomePositions, Color.green, -20f);
        DrawHomeBase(redHomePositions, Color.red, -20f);
        DrawHomeBase(blueHomePositions, Color.blue, -20f);
    }

    private void DrawHomePath(List<Vector2> path, Color color, float zOffset)
    {
        Gizmos.color = color;
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 worldPos = BoardToWorld(path[i]);
            worldPos.z += zOffset;
            Gizmos.DrawSphere(worldPos, gizmoRadius);
            Gizmos.DrawWireSphere(worldPos, gizmoRadius * 1.2f);

            if (i < path.Count - 1)
            {
                Vector3 nextPos = BoardToWorld(path[i + 1]);
                nextPos.z += zOffset;
                Gizmos.DrawLine(worldPos, nextPos);
            }
        }
    }

    private void DrawHomeBase(Vector2[] positions, Color color, float zOffset)
    {
        Gizmos.color = new Color(color.r, color.g, color.b, 0.5f);
        foreach (var pos in positions)
        {
            Vector3 worldPos = BoardToWorld(pos);
            worldPos.z += zOffset;
            Gizmos.DrawCube(worldPos, Vector3.one * gizmoRadius * 3);
            Gizmos.DrawWireCube(worldPos, Vector3.one * gizmoRadius * 3);
        }
    }
#endif
}

/// <summary>
/// Player color enum for identification
/// </summary>
public enum PlayerColor
{
    Yellow,
    Green,
    Red,
    Blue
}
