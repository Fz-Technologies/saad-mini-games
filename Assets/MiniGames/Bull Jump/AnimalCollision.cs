using UnityEngine;
using System.Collections.Generic;

namespace BullJump
{
public class AnimalCollision : MonoBehaviour
{
    public float hitForce = 15f;
    
    private SplineMovement splineMovement;
    private bool hasPassedPlayers = false;
    private HashSet<PlayerController> hitPlayers = new HashSet<PlayerController>();
    
    void Start()
    {
        splineMovement = GetComponent<SplineMovement>();
    }
    
    void OnEnable()
    {
        hasPassedPlayers = false;
        hitPlayers.Clear();
        
        // Reset jump flags for both players
        PlayerController[] players = FindObjectsOfType<PlayerController>();
        foreach (PlayerController player in players)
        {
            player.ResetJumpFlag();
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        
        if (player != null && !hitPlayers.Contains(player))
        {
            // Track that this player was hit
            hitPlayers.Add(player);
            
            // Play hit sound
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayHit();
            }
            
            // Remove heart immediately when hit
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RemoveHeart(player.isBluePlayer);
            }
            
            // Player collided with animal - knock them back
            Vector2 hitDirection = splineMovement.moveLeftToRight ? Vector2.right : Vector2.left;
            hitDirection += Vector2.up * 0.5f;
            hitDirection.Normalize();
            
            player.HitByAnimal(hitDirection, hitForce);
        }
    }
    
    void Update()
    {
        // Check if animal has passed the center (where players are)
        if (!hasPassedPlayers && splineMovement != null)
        {
            float progress = splineMovement.GetProgress();
            
            // If animal is past halfway point, award points to players who jumped
            if ((splineMovement.moveLeftToRight && progress > 0.5f) || 
                (!splineMovement.moveLeftToRight && progress < 0.5f))
            {
                hasPassedPlayers = true;
                CheckAndAwardPoints();
            }
        }
    }
    
    void CheckAndAwardPoints()
    {
        PlayerController[] players = FindObjectsOfType<PlayerController>();
        
        foreach (PlayerController player in players)
        {
            // If player didn't jump AND wasn't physically hit, they failed - remove a heart
            if (!player.HasJumped() && !hitPlayers.Contains(player))
            {
                // Play heart lost sound
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayHeartLost();
                }
                
                GameManager.Instance.RemoveHeart(player.isBluePlayer);
            }
        }
        
        // Notify AI that animal has passed
        if (GameManager.Instance != null)
        {
            AIController blueAI = GameManager.Instance.GetBlueAI();
            if (blueAI != null && blueAI.enabled)
            {
                blueAI.OnAnimalPassed();
            }
        }
    }
}
}
