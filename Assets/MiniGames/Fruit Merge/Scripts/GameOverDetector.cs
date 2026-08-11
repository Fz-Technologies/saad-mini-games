using UnityEngine;

namespace FruitMerge
{
    /// <summary>
    /// Detects when fruits overflow the basket and triggers game over
    /// </summary>
    public class GameOverDetector : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float detectionDelay = 2f; // How long fruit must stay in trigger to cause game over
        
        private FruitMergeGameManager gameManager;
        
        private void Start()
        {
            gameManager = FindObjectOfType<FruitMergeGameManager>();
        }
        
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Check if a fruit entered the danger zone
            Fruit fruit = collision.GetComponent<Fruit>();
            
            if (fruit != null && !fruit.GetComponent<Rigidbody2D>().isKinematic)
            {
                // Start checking if fruit stays in danger zone
                StartCoroutine(CheckGameOver(fruit));
            }
        }
        
        private System.Collections.IEnumerator CheckGameOver(Fruit fruit)
        {
            // Wait to see if fruit stays in danger zone
            yield return new WaitForSeconds(detectionDelay);
            
            // Check if fruit still exists and is still in danger zone
            if (fruit != null && fruit.gameObject != null)
            {
                // Trigger game over
                if (gameManager != null)
                {
                    gameManager.TriggerGameOver();
                }
            }
        }
    }
}
