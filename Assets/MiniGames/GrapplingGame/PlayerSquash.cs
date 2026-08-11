namespace MiniGame_GrapplingHook
{
    using UnityEngine;

    public class PlayerSquash : MonoBehaviour
{
    public float maxSquashStretch = 0.3f;
    public float squashSpeed = 10f;
    public float speedThreshold = 10f;
    
    private Rigidbody2D rb;
    private Vector3 originalScale;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
    }
    
    void Update()
    {
        if (rb == null) return;
        
        float speed = rb.linearVelocity.magnitude;
        
        // Calculate squash amount based on speed
        float squashAmount = Mathf.Clamp01(speed / speedThreshold) * maxSquashStretch;
        
        // Squash vertically (compress height), stretch horizontally (widen)
        float scaleX = originalScale.x * (1f + squashAmount);
        float scaleY = originalScale.y * (1f - squashAmount);
        
        // Smoothly interpolate to target scale
        Vector3 targetScale = new Vector3(scaleX, scaleY, originalScale.z);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * squashSpeed);
    }
}

}
