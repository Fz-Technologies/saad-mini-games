using UnityEngine;

public class DebugPlayerDamage : MonoBehaviour
{
    private void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        GUILayout.BeginArea(new Rect(10, 100, 400, 400));
        GUILayout.Label("=== DAMAGE SYSTEM DEBUG ===");
        
        // Find player using component
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            PlayerHealth ph = playerController.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                GUILayout.Label($"Player HP: {ph.GetCurrentHealth()}/{ph.GetMaxHealth()}");
            }
            else
            {
                GUILayout.Label("PlayerHealth component NOT FOUND!");
            }
            
            // Check for nearby enemies using component detection
            Collider2D[] nearby = Physics2D.OverlapCircleAll(playerController.transform.position, 0.5f);
            int enemyCount = 0;
            foreach (Collider2D col in nearby)
            {
                Enemy enemy = col.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemyCount++;
                    float dist = Vector2.Distance(playerController.transform.position, col.transform.position);
                    GUILayout.Label($"Enemy at distance: {dist:F3}");
                }
            }
            GUILayout.Label($"Total enemies nearby: {enemyCount}");
        }
        else
        {
            GUILayout.Label("PLAYER NOT FOUND!");
        }
        
        // Count all enemies using component detection
        Enemy[] allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        GUILayout.Label($"Total enemies in scene: {allEnemies.Length}");
        
        GUILayout.EndArea();
    }
}
