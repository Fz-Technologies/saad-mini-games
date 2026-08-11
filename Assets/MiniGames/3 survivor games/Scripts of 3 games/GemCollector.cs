using UnityEngine;

public class GemCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if it's a gem
        Gem gem = collision.GetComponent<Gem>();
        if (gem != null)
        {
            // Get the player's collider
            Transform player = transform.parent;
            if (player != null)
            {
                Collider2D playerCollider = player.GetComponent<Collider2D>();
                if (playerCollider != null)
                {
                    // Manually call the gem's trigger with the player's collider
                    gem.SendMessage("OnTriggerEnter2D", playerCollider, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
}
