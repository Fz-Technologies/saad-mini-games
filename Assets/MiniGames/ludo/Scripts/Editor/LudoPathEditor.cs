using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Custom editor for LudoPathManager to easily visualize and adjust waypoints
/// </summary>
[CustomEditor(typeof(LudoPathManager))]
public class LudoPathEditor : Editor
{
    private LudoPathManager pathManager;
    private bool showCommonPath = true;
    private bool showHomePaths = true;
    private bool showHomeBase = true;

    private void OnEnable()
    {
        pathManager = (LudoPathManager)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(20);
        EditorGUILayout.LabelField("Waypoint Tools", EditorStyles.boldLabel);

        // Initialize button
        if (GUILayout.Button("Initialize Default Paths", GUILayout.Height(30)))
        {
            pathManager.InitializeDefaultPaths();
            EditorUtility.SetDirty(pathManager);
            SceneView.RepaintAll();
        }

        EditorGUILayout.Space(10);

        // Visualization toggles
        EditorGUILayout.LabelField("Scene View Visualization", EditorStyles.boldLabel);
        showCommonPath = EditorGUILayout.Toggle("Show Common Path", showCommonPath);
        showHomePaths = EditorGUILayout.Toggle("Show Home Paths", showHomePaths);
        showHomeBase = EditorGUILayout.Toggle("Show Home Base", showHomeBase);

        EditorGUILayout.Space(10);

        // Path statistics
        EditorGUILayout.LabelField("Path Statistics", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Common Path Waypoints: {pathManager.commonPath.Count}");
        EditorGUILayout.LabelField($"Yellow Home Path: {pathManager.yellowHomePath.Count}");
        EditorGUILayout.LabelField($"Green Home Path: {pathManager.greenHomePath.Count}");
        EditorGUILayout.LabelField($"Red Home Path: {pathManager.redHomePath.Count}");
        EditorGUILayout.LabelField($"Blue Home Path: {pathManager.blueHomePath.Count}");
        EditorGUILayout.LabelField($"Safe Zones: {pathManager.safeZoneIndices.Count}");

        EditorGUILayout.Space(10);

        // Clear button
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("Clear All Paths"))
        {
            if (EditorUtility.DisplayDialog("Clear Paths", 
                "Are you sure you want to clear all waypoint data?", "Yes", "Cancel"))
            {
                pathManager.commonPath.Clear();
                pathManager.yellowHomePath.Clear();
                pathManager.greenHomePath.Clear();
                pathManager.redHomePath.Clear();
                pathManager.blueHomePath.Clear();
                pathManager.safeZoneIndices.Clear();
                EditorUtility.SetDirty(pathManager);
            }
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox(
            "1. Click 'Initialize Default Paths' to generate waypoints\n" +
            "2. Enable Gizmos in Scene view to see the paths\n" +
            "3. Adjust positions in the inspector as needed\n" +
            "4. Waypoints are relative to the Board transform", 
            MessageType.Info);
    }

    private void OnSceneGUI()
    {
        if (pathManager == null || pathManager.boardTransform == null) return;

        // Draw common path indices
        if (showCommonPath)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = new Color(0.6f, 0.2f, 0.8f); // Purple
            style.fontStyle = FontStyle.Bold;
            style.fontSize = 14;
            
            for (int i = 0; i < pathManager.commonPath.Count; i++)
            {
                Vector3 worldPos = pathManager.BoardToWorld(pathManager.commonPath[i]);
                worldPos.z -= 8f;
                
                // Color for safe zones
                if (pathManager.safeZoneIndices.Contains(i))
                {
                    style.normal.textColor = Color.green;
                }
                else
                {
                    style.normal.textColor = new Color(0.6f, 0.2f, 0.8f); // Purple
                }
                
                Handles.Label(worldPos, i.ToString(), style);
            }
        }

        // Draw home path indices
        if (showHomePaths)
        {
            DrawHomePathIndices(pathManager.yellowHomePath, Color.yellow);
            DrawHomePathIndices(pathManager.greenHomePath, Color.green);
            DrawHomePathIndices(pathManager.redHomePath, Color.red);
            DrawHomePathIndices(pathManager.blueHomePath, Color.blue);
        }

        // Draw home base indices
        if (showHomeBase)
        {
            DrawHomeBaseIndices(pathManager.yellowHomePositions, Color.yellow);
            DrawHomeBaseIndices(pathManager.greenHomePositions, Color.green);
            DrawHomeBaseIndices(pathManager.redHomePositions, Color.red);
            DrawHomeBaseIndices(pathManager.blueHomePositions, Color.blue);
        }
    }

    private void DrawHomePathIndices(List<Vector2> path, Color color)
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = color;
        style.fontStyle = FontStyle.Bold;
        style.fontSize = 12;
        
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 worldPos = pathManager.BoardToWorld(path[i]);
            worldPos.z -= 13f;
            Handles.Label(worldPos, i.ToString(), style);
        }
    }

    private void DrawHomeBaseIndices(Vector2[] positions, Color color)
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = color;
        style.fontStyle = FontStyle.Bold;
        style.fontSize = 12;
        
        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 worldPos = pathManager.BoardToWorld(positions[i]);
            worldPos.z -= 18f;
            Handles.Label(worldPos, $"H{i}", style);
        }
    }
}
