using UnityEngine;

/// <summary>
/// Marker component to identify enemy entities.
/// Use GetComponent<EnemyController>() instead of CompareTag("Enemy")
/// </summary>
public class EnemyController : MonoBehaviour
{
    // This is a marker component - no logic needed
    // Just identifies this GameObject as an enemy
}
