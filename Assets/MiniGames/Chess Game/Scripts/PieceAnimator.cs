namespace MiniGame_Chess
{
    using UnityEngine;
    using System.Collections;

    /// <summary>
    /// Handles smooth animations for chess pieces
    /// </summary>
    public class PieceAnimator : MonoBehaviour
    {
    private bool isAnimating = false;

    /// <summary>
    /// Smoothly move piece to target position with bounce
    /// </summary>
    public IEnumerator AnimateMoveTo(Vector3 targetPosition, float duration = 0.3f)
    {
        if (isAnimating) yield break;
        
        isAnimating = true;
        Vector3 startPosition = transform.position;
        float elapsed = 0f;
        
        // Add slight upward arc
        float arcHeight = 0.3f;
        
        // Create white trail effect
        GameObject trailObj = new GameObject("Trail");
        trailObj.transform.SetParent(transform);
        trailObj.transform.localPosition = Vector3.zero;
        
        TrailRenderer trail = trailObj.AddComponent<TrailRenderer>();
        trail.time = 0.5f;
        trail.startWidth = 0.3f;
        trail.endWidth = 0.05f;
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.startColor = new Color(1f, 1f, 1f, 0.8f); // White
        trail.endColor = new Color(1f, 1f, 1f, 0f); // Transparent
        trail.sortingOrder = 8; // Below pieces (pieces are at 10)
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Ease out cubic for smooth deceleration
            float smoothT = 1f - Mathf.Pow(1f - t, 3f);
            
            // Calculate position with arc
            Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, smoothT);
            currentPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            
            transform.position = currentPos;
            
            // Add slight rotation during movement
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * Mathf.PI) * 5f);
            
            yield return null;
        }
        
        transform.position = targetPosition;
        transform.rotation = Quaternion.identity;
        
        // Destroy trail after a delay
        Destroy(trailObj, 1f);
        
        // Small bounce on landing
        StartCoroutine(BounceEffect(0.1f));
        
        isAnimating = false;
    }

    /// <summary>
    /// Small bounce effect on landing
    /// </summary>
    private IEnumerator BounceEffect(float duration)
    {
        Vector3 originalScale = transform.localScale;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Bounce curve
            float bounce = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2f)) * (1f - t);
            float scale = 1f + bounce * 0.15f;
            
            transform.localScale = originalScale * scale;
            
            yield return null;
        }
        
        transform.localScale = originalScale;
    }

    /// <summary>
    /// Pulse effect for selection
    /// </summary>
    public IEnumerator PulseEffect(float duration = 0.3f)
    {
        Vector3 originalScale = transform.localScale;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
            transform.localScale = originalScale * scale;
            
            yield return null;
        }
        
        transform.localScale = originalScale;
    }

    /// <summary>
    /// Shake effect for invalid move or capture
    /// </summary>
    public IEnumerator ShakeEffect(float duration = 0.2f, float magnitude = 0.05f)
    {
        Vector3 originalPosition = transform.position;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            transform.position = originalPosition + new Vector3(x, y, 0);
            
            yield return null;
        }
        
        transform.position = originalPosition;
    }

    /// <summary>
    /// Capture animation - piece flies off screen
    /// </summary>
    public IEnumerator CaptureAnimation(Vector3 captureDirection, float duration = 0.5f)
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + captureDirection * 3f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Accelerate outward
            float smoothT = t * t;
            
            transform.position = Vector3.Lerp(startPosition, targetPosition, smoothT);
            
            // Spin while flying
            transform.Rotate(0, 0, Time.deltaTime * 720f);
            
            // Fade out
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color color = sr.color;
                color.a = 1f - t;
                sr.color = color;
            }
            
            yield return null;
        }
    }
}
}
