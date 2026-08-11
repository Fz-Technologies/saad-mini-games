using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple component to mark waypoint positions visually in the editor
/// Attach to UI elements to help position pieces correctly
/// </summary>
[ExecuteInEditMode]
public class WaypointVisualizer : MonoBehaviour
{
    [Header("Waypoint Info")]
    public int waypointIndex = 0;
    public bool isCommonPath = true;
    public PlayerColor playerColor = PlayerColor.Yellow;
    
    [Header("Visual Settings")]
    public Color normalColor = Color.white;
    public Color safeZoneColor = Color.green;
    public bool isSafeZone = false;

    private Image image;

    private void OnEnable()
    {
        image = GetComponent<Image>();
        if (image != null)
        {
            UpdateVisual();
        }
    }

    private void OnValidate()
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (image == null) return;
        
        image.color = isSafeZone ? safeZoneColor : normalColor;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = isSafeZone ? safeZoneColor : normalColor;
        Gizmos.DrawWireSphere(transform.position, 5f);
        
        UnityEditor.Handles.Label(transform.position + Vector3.up * 20, 
            $"{waypointIndex}", 
            new GUIStyle() { normal = new GUIStyleState() { textColor = Color.white } });
    }
#endif
}
