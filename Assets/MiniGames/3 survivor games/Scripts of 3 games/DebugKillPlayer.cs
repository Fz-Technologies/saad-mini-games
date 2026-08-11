using UnityEngine;

public class DebugKillPlayer : MonoBehaviour
{
    private void Update()
    {
        // Press K to kill player for testing
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("DEBUG: Killing player...");
            PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1000f);
            }
        }
    }
}
