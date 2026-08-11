using UnityEngine;

namespace BullJump
{
public class AIController : MonoBehaviour
{
    public PlayerController playerController;
    public int difficulty = 1;
    
    [Header("AI Jump Timing")]
    [Tooltip("Distance threshold to trigger jump. Adjust this value to tune AI timing.")]
    public float jumpTriggerDistance = 10f;
    
    private float reactionDelay;
    private float accuracy;
    private GameObject currentAnimal;
    private SplineMovement animalMovement;
    private bool hasJumpedForThisAnimal = false;
    private GameObject lastAnimal = null;
    
    void Start()
    {
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
        }
        
        SetDifficulty(difficulty);
    }
    
    public void SetDifficulty(int diff)
    {
        difficulty = diff;
        
        switch (difficulty)
        {
            case 0: // Easy
                reactionDelay = Random.Range(0.3f, 0.5f);
                accuracy = 0.6f;
                break;
            case 1: // Normal
                reactionDelay = Random.Range(0.15f, 0.25f);
                accuracy = 0.85f;
                break;
            case 2: // Hard (Perfect AI)
                reactionDelay = 0.001f;
                accuracy = 1.0f;
                break;
        }
    }
    
    void FixedUpdate()
    {
        if (!enabled)
        {
            return;
        }
        
        // Check if we have a valid animal
        if (currentAnimal == null || !currentAnimal.activeInHierarchy || animalMovement == null)
        {
            // Reset if current animal is invalid
            if (currentAnimal != null && !currentAnimal.activeInHierarchy)
            {
                ResetForNextAnimal();
            }
            return;
        }
        
        // If this is a different animal than before, reset the jump flag
        if (currentAnimal != lastAnimal)
        {
            hasJumpedForThisAnimal = false;
            lastAnimal = currentAnimal;
        }
        
        // Don't process if we already jumped for this animal
        if (hasJumpedForThisAnimal)
        {
            return;
        }
        
        // Calculate distance
        Vector3 aiPos = transform.position;
        Vector3 animalPos = currentAnimal.transform.position;
        float distance = Vector3.Distance(aiPos, animalPos);
        
        // When animal is close enough, trigger jump
        if (distance <= jumpTriggerDistance)
        {
            hasJumpedForThisAnimal = true;
            
            // Try to jump immediately
            if (playerController != null && playerController.IsGrounded && playerController.IsAlive)
            {
                Invoke("ExecuteJump", reactionDelay);
            }
            else
            {
                // Keep trying until grounded
                InvokeRepeating("TryJumpWhenReady", reactionDelay, 0.02f);
            }
        }
    }
    
    void TryJumpWhenReady()
    {
        if (playerController != null && playerController.IsGrounded && playerController.IsAlive)
        {
            CancelInvoke("TryJumpWhenReady");
            ExecuteJump();
        }
    }
    
    void ExecuteJump()
    {
        if (playerController != null && playerController.IsAlive && playerController.IsGrounded)
        {
            // Accuracy check (100% on hard)
            if (Random.value <= accuracy)
            {
                ForceJump();
            }
        }
    }
    
    public void OnAnimalSpawned(GameObject animal)
    {
        // Cancel any pending jump attempts from previous animal
        CancelInvoke("TryJumpWhenReady");
        CancelInvoke("ExecuteJump");
        
        // Set new animal
        currentAnimal = animal;
        lastAnimal = animal;
        animalMovement = animal.GetComponent<SplineMovement>();
        
        // CRITICAL: Reset the jump flag for the new animal
        hasJumpedForThisAnimal = false;
        
        SetDifficulty(difficulty);
    }
    
    public void ForceJump()
    {
        if (playerController != null)
        {
            playerController.Jump();
        }
    }
    
    public void OnAnimalPassed()
    {
        ResetForNextAnimal();
    }
    
    void ResetForNextAnimal()
    {
        CancelInvoke("TryJumpWhenReady");
        CancelInvoke("ExecuteJump");
        
        currentAnimal = null;
        animalMovement = null;
        hasJumpedForThisAnimal = false;
        lastAnimal = null;
    }
}
}
