using UnityEngine;

/// <summary>
/// Marker component to identify player entities.
/// Use GetComponent<PlayerController>() instead of CompareTag("Player")
/// </summary>
public class PlayerController : MonoBehaviour
{
    // This is a marker component - no logic needed
    // Just identifies this GameObject as a player
}
