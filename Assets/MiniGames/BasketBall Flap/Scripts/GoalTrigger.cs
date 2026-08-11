using UnityEngine;

namespace BasketBallFlap
{
    public class GoalTrigger : MonoBehaviour
{
    private bool hasScored = false;
    
    private void Start()
    {
        // Ensure trigger can detect ball even with layer collision disabled
        GetComponent<Collider2D>().isTrigger = true;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasScored && collision.CompareTag("Player"))
        {
            hasScored = true;
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ScorePoint();
            }
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayScore();
            }
            
            // Trigger score particle effect
            BallJuice ballJuice = collision.GetComponent<BallJuice>();
            if (ballJuice != null)
            {
                ballJuice.TriggerScoreEffect();
            }
            
            // Trigger speed boost through goal
            BallController ballController = collision.GetComponent<BallController>();
            if (ballController != null)
            {
                ballController.TriggerGoalPassSpeedBoost();
            }
            
            Debug.Log("SCORED!");
        }
    }
    }
}
