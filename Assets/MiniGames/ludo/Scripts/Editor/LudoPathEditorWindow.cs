using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Interactive editor window for placing Ludo waypoints by clicking on the board
/// </summary>
public class LudoPathEditorWindow : EditorWindow
{
    private LudoPathManager pathManager;
    private bool isPlacingCommonPath = true;
    private PlayerColor selectedColor = PlayerColor.Yellow;
    private bool isPlacingHomePath = false;
    private bool isPlacingHomeBase = false;
    private bool isPlacingStartPosition = false;
    private int homeBaseIndex = 0;

    private Vector2 scrollPos;
    private int selectedWaypointIndex = -1;

    [MenuItem("Window/Ludo/Path Editor")]
    public static void ShowWindow()
    {
        GetWindow<LudoPathEditorWindow>("Ludo Path Editor");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
        FindPathManager();
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void FindPathManager()
    {
        if (pathManager == null)
        {
            pathManager = FindObjectOfType<LudoPathManager>();
        }
    }

    private void OnGUI()
    {
        FindPathManager();

        if (pathManager == null)
        {
            EditorGUILayout.HelpBox("No LudoPathManager found in scene!", MessageType.Error);
            if (GUILayout.Button("Find PathManager"))
            {
                FindPathManager();
            }
            return;
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Ludo Waypoint Placement Tool", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Click on the board in Scene View to place waypoints.\n" +
            "Select what you want to place below, then click on the board.",
            MessageType.Info);

        EditorGUILayout.Space(10);

        // Mode Selection
        EditorGUILayout.LabelField("Placement Mode", EditorStyles.boldLabel);
        
        GUI.backgroundColor = isPlacingCommonPath && !isPlacingHomePath && !isPlacingHomeBase && !isPlacingStartPosition ? Color.green : Color.white;
        if (GUILayout.Button("Place Common Path Waypoints", GUILayout.Height(30)))
        {
            isPlacingCommonPath = true;
            isPlacingHomePath = false;
            isPlacingHomeBase = false;
            isPlacingStartPosition = false;
        }

        GUI.backgroundColor = isPlacingStartPosition ? Color.magenta : Color.white;
        if (GUILayout.Button("Place Starting Positions (Unlock with 6)", GUILayout.Height(30)))
        {
            isPlacingCommonPath = false;
            isPlacingHomePath = false;
            isPlacingHomeBase = false;
            isPlacingStartPosition = true;
        }

        GUI.backgroundColor = isPlacingHomePath ? Color.yellow : Color.white;
        if (GUILayout.Button("Place Home Stretch Waypoints", GUILayout.Height(30)))
        {
            isPlacingCommonPath = false;
            isPlacingHomePath = true;
            isPlacingHomeBase = false;
            isPlacingStartPosition = false;
        }

        GUI.backgroundColor = isPlacingHomeBase ? Color.cyan : Color.white;
        if (GUILayout.Button("Place Home Base Positions", GUILayout.Height(30)))
        {
            isPlacingCommonPath = false;
            isPlacingHomePath = false;
            isPlacingHomeBase = true;
            isPlacingStartPosition = false;
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(10);

        // Color selection for home paths, home bases, and start positions
        if (isPlacingHomePath || isPlacingHomeBase || isPlacingStartPosition)
        {
            EditorGUILayout.LabelField("Select Player Color", EditorStyles.boldLabel);
            selectedColor = (PlayerColor)EditorGUILayout.EnumPopup("Color", selectedColor);
            
            if (isPlacingHomeBase)
            {
                homeBaseIndex = EditorGUILayout.IntSlider("Home Position Index (0-3)", homeBaseIndex, 0, 3);
            }
            
            if (isPlacingStartPosition)
            {
                EditorGUILayout.HelpBox(
                    "Click on the board to set where " + selectedColor + " pieces go when unlocked with a 6.\n" +
                    "Hold SHIFT + Click on the board.",
                    MessageType.Info);
            }
        }

        EditorGUILayout.Space(10);

        // Current path statistics
        EditorGUILayout.LabelField("Path Statistics", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Common Path: {pathManager.commonPath.Count} waypoints");
        EditorGUILayout.LabelField("Starting Positions:", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"  Yellow Start: {pathManager.yellowStartPos}");
        EditorGUILayout.LabelField($"  Green Start: {pathManager.greenStartPos}");
        EditorGUILayout.LabelField($"  Red Start: {pathManager.redStartPos}");
        EditorGUILayout.LabelField($"  Blue Start: {pathManager.blueStartPos}");
        EditorGUILayout.LabelField($"Yellow Home: {pathManager.yellowHomePath.Count} waypoints");
        EditorGUILayout.LabelField($"Green Home: {pathManager.greenHomePath.Count} waypoints");
        EditorGUILayout.LabelField($"Red Home: {pathManager.redHomePath.Count} waypoints");
        EditorGUILayout.LabelField($"Blue Home: {pathManager.blueHomePath.Count} waypoints");

        EditorGUILayout.Space(10);

        // Quick actions
        EditorGUILayout.LabelField("Quick Actions", EditorStyles.boldLabel);

        if (GUILayout.Button("Clear Common Path"))
        {
            Undo.RecordObject(pathManager, "Clear Common Path");
            pathManager.commonPath.Clear();
            EditorUtility.SetDirty(pathManager);
        }

        if (GUILayout.Button("Clear All Home Paths"))
        {
            Undo.RecordObject(pathManager, "Clear Home Paths");
            pathManager.yellowHomePath.Clear();
            pathManager.greenHomePath.Clear();
            pathManager.redHomePath.Clear();
            pathManager.blueHomePath.Clear();
            EditorUtility.SetDirty(pathManager);
        }

        if (GUILayout.Button("Clear All Home Bases"))
        {
            Undo.RecordObject(pathManager, "Clear Home Bases");
            for (int i = 0; i < 4; i++)
            {
                pathManager.yellowHomePositions[i] = Vector2.zero;
                pathManager.greenHomePositions[i] = Vector2.zero;
                pathManager.redHomePositions[i] = Vector2.zero;
                pathManager.blueHomePositions[i] = Vector2.zero;
            }
            EditorUtility.SetDirty(pathManager);
        }

        if (GUILayout.Button("Clear All Starting Positions"))
        {
            Undo.RecordObject(pathManager, "Clear Starting Positions");
            pathManager.yellowStartPos = Vector2.zero;
            pathManager.greenStartPos = Vector2.zero;
            pathManager.redStartPos = Vector2.zero;
            pathManager.blueStartPos = Vector2.zero;
            EditorUtility.SetDirty(pathManager);
        }

        EditorGUILayout.Space(10);

        // Waypoint list with edit/delete
        EditorGUILayout.LabelField("Edit Waypoints", EditorStyles.boldLabel);
        
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(200));
        
        if (isPlacingCommonPath)
        {
            DrawWaypointList(pathManager.commonPath, "Common Path");
        }
        else if (isPlacingHomePath)
        {
            List<Vector2> homePath = GetHomePathForColor(selectedColor);
            DrawWaypointList(homePath, $"{selectedColor} Home Path");
        }
        
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(10);

        // Safe zones
        EditorGUILayout.LabelField("Safe Zones", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        
        int newSafeZone = EditorGUILayout.IntField("Add Index", 0);
        if (GUILayout.Button("Add Safe Zone", GUILayout.Width(120)))
        {
            if (!pathManager.safeZoneIndices.Contains(newSafeZone))
            {
                Undo.RecordObject(pathManager, "Add Safe Zone");
                pathManager.safeZoneIndices.Add(newSafeZone);
                EditorUtility.SetDirty(pathManager);
            }
        }
        
        EditorGUILayout.EndHorizontal();

        // Display safe zones
        EditorGUILayout.LabelField($"Safe Zones: {string.Join(", ", pathManager.safeZoneIndices)}");

        if (GUILayout.Button("Clear Safe Zones"))
        {
            Undo.RecordObject(pathManager, "Clear Safe Zones");
            pathManager.safeZoneIndices.Clear();
            EditorUtility.SetDirty(pathManager);
        }

        EditorGUILayout.Space(10);

        // Entry indices
        EditorGUILayout.LabelField("Entry Indices", EditorStyles.boldLabel);
        pathManager.yellowEntryIndex = EditorGUILayout.IntField("Yellow Entry", pathManager.yellowEntryIndex);
        pathManager.greenEntryIndex = EditorGUILayout.IntField("Green Entry", pathManager.greenEntryIndex);
        pathManager.redEntryIndex = EditorGUILayout.IntField("Red Entry", pathManager.redEntryIndex);
        pathManager.blueEntryIndex = EditorGUILayout.IntField("Blue Entry", pathManager.blueEntryIndex);
    }

    private void DrawWaypointList(List<Vector2> waypoints, string label)
    {
        EditorGUILayout.LabelField($"{label} ({waypoints.Count} points)");
        
        for (int i = 0; i < waypoints.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            
            GUI.backgroundColor = selectedWaypointIndex == i ? Color.yellow : Color.white;
            
            EditorGUILayout.LabelField($"[{i}]", GUILayout.Width(40));
            waypoints[i] = EditorGUILayout.Vector2Field("", waypoints[i]);
            
            if (GUILayout.Button("Select", GUILayout.Width(60)))
            {
                selectedWaypointIndex = i;
                SceneView.RepaintAll();
            }
            
            GUI.backgroundColor = Color.red;
            if (GUILayout.Button("X", GUILayout.Width(30)))
            {
                Undo.RecordObject(pathManager, "Delete Waypoint");
                waypoints.RemoveAt(i);
                EditorUtility.SetDirty(pathManager);
                break;
            }
            GUI.backgroundColor = Color.white;
            
            EditorGUILayout.EndHorizontal();
        }
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (pathManager == null || pathManager.boardTransform == null) return;

        Event e = Event.current;

        // Handle mouse click to place waypoints
        if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            
            // Check if clicking on board
            RectTransform board = pathManager.boardTransform;
            Vector3[] corners = new Vector3[4];
            board.GetWorldCorners(corners);
            
            Plane boardPlane = new Plane(board.forward, board.position);
            float enter;
            
            if (boardPlane.Raycast(ray, out enter))
            {
                Vector3 hitPoint = ray.GetPoint(enter);
                Vector2 boardPos = pathManager.WorldToBoard(hitPoint);
                
                Undo.RecordObject(pathManager, "Place Waypoint");
                
                if (isPlacingCommonPath)
                {
                    pathManager.commonPath.Add(boardPos);
                }
                else if (isPlacingStartPosition)
                {
                    SetStartPosition(selectedColor, boardPos);
                }
                else if (isPlacingHomePath)
                {
                    GetHomePathForColor(selectedColor).Add(boardPos);
                }
                else if (isPlacingHomeBase)
                {
                    GetHomeBasePositions(selectedColor)[homeBaseIndex] = boardPos;
                }
                
                EditorUtility.SetDirty(pathManager);
                e.Use();
                Repaint();
            }
        }

        // Draw instructions
        Handles.BeginGUI();
        GUILayout.BeginArea(new Rect(10, 10, 300, 100));
        
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.normal.textColor = Color.white;
        style.fontSize = 12;
        
        string mode = isPlacingCommonPath ? "Common Path" :
                     isPlacingStartPosition ? $"{selectedColor} Start Position" :
                     isPlacingHomePath ? $"{selectedColor} Home Path" :
                     isPlacingHomeBase ? $"{selectedColor} Home Base [{homeBaseIndex}]" : "None";
        
        GUILayout.Box($"Mode: {mode}\n\nHold SHIFT + Click to place waypoint", style);
        
        GUILayout.EndArea();
        Handles.EndGUI();

        // Draw handles for selected waypoint
        if (selectedWaypointIndex >= 0)
        {
            List<Vector2> currentList = isPlacingCommonPath ? pathManager.commonPath :
                                       isPlacingHomePath ? GetHomePathForColor(selectedColor) : null;
            
            if (currentList != null && selectedWaypointIndex < currentList.Count)
            {
                Vector3 worldPos = pathManager.BoardToWorld(currentList[selectedWaypointIndex]);
                worldPos.z -= 5f;
                
                EditorGUI.BeginChangeCheck();
                Vector3 newWorldPos = Handles.PositionHandle(worldPos, Quaternion.identity);
                
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(pathManager, "Move Waypoint");
                    currentList[selectedWaypointIndex] = pathManager.WorldToBoard(newWorldPos);
                    EditorUtility.SetDirty(pathManager);
                }
            }
        }
    }

    private List<Vector2> GetHomePathForColor(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return pathManager.yellowHomePath;
            case PlayerColor.Green: return pathManager.greenHomePath;
            case PlayerColor.Red: return pathManager.redHomePath;
            case PlayerColor.Blue: return pathManager.blueHomePath;
            default: return pathManager.yellowHomePath;
        }
    }

    private Vector2[] GetHomeBasePositions(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return pathManager.yellowHomePositions;
            case PlayerColor.Green: return pathManager.greenHomePositions;
            case PlayerColor.Red: return pathManager.redHomePositions;
            case PlayerColor.Blue: return pathManager.blueHomePositions;
            default: return pathManager.yellowHomePositions;
        }
    }

    private void SetStartPosition(PlayerColor color, Vector2 position)
    {
        switch (color)
        {
            case PlayerColor.Yellow:
                pathManager.yellowStartPos = position;
                break;
            case PlayerColor.Green:
                pathManager.greenStartPos = position;
                break;
            case PlayerColor.Red:
                pathManager.redStartPos = position;
                break;
            case PlayerColor.Blue:
                pathManager.blueStartPos = position;
                break;
        }
        EditorUtility.SetDirty(pathManager);
    }
}
