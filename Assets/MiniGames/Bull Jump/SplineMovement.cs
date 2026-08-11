using UnityEngine;
using UnityEngine.Splines;

namespace BullJump
{
public class SplineMovement : MonoBehaviour
{
    public SplineContainer splineContainer;
    public float speed = 2f;
    public bool moveLeftToRight = true;
    
    private float currentProgress = 0f;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        if (splineContainer == null)
        {
            Debug.LogError("SplineContainer not assigned!");
            return;
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        ResetPosition();
    }
    
    public void ResetPosition()
    {
        // Start at beginning or end based on direction
        currentProgress = moveLeftToRight ? 0f : 1f;
        
        // Flip sprite based on direction
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !moveLeftToRight;
        }
    }
    
    public float GetProgress()
    {
        return currentProgress;
    }
    
    void Update()
    {
        if (splineContainer == null) return;
        
        // Update progress along spline
        float direction = moveLeftToRight ? 1f : -1f;
        currentProgress += direction * speed * Time.deltaTime / splineContainer.Spline.GetLength();
        
        // Loop back when reaching the end
        if (currentProgress > 1f)
        {
            currentProgress = 0f;
        }
        else if (currentProgress < 0f)
        {
            currentProgress = 1f;
        }
        
        // Get position on spline and move object
        Vector3 position = splineContainer.EvaluatePosition(currentProgress);
        transform.position = position;
    }
}
}
