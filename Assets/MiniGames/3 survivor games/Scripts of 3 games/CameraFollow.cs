using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;
    
    [Header("Follow Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
    
    private void Start()
    {
        // Find player at start if not assigned
        if (target == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
                Debug.Log("CameraFollow: Found player target");
            }
            else
            {
                Debug.LogWarning("CameraFollow: Player not found!");
            }
        }
    }
    
    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }
        
        // Follow player directly without smoothing (like Survivor.io)
        Vector3 desiredPosition = target.position + offset;
        transform.position = desiredPosition;
    }
}
