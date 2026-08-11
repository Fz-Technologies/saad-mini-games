using UnityEngine;
using System.Collections;


namespace NumberConnectGame
{
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }
    
    private Vector3 originalPosition;
    private bool isShaking = false;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        originalPosition = transform.localPosition;
    }
    
    // Light shake for tile drop
    public void ShakeTileDrop()
    {
        StartShake(0.1f, 0.05f);
    }
    
    // Medium shake for tile merge
    public void ShakeTileMerge(int value)
    {
        // Intensity based on tile value
        float intensity = Mathf.Log(value, 2) / 11f; // 0-1 scale
        float duration = Mathf.Lerp(0.15f, 0.3f, intensity);
        float magnitude = Mathf.Lerp(0.08f, 0.15f, intensity);
        
        StartShake(duration, magnitude);
    }
    
    // Strong shake for achievement (2048)
    public void ShakeAchievement()
    {
        StartShake(0.5f, 0.2f);
    }
    
    // Tiny shake for dragging
    public void ShakeTileDrag()
    {
        if (!isShaking)
        {
            StartShake(0.05f, 0.02f);
        }
    }
    
    private void StartShake(float duration, float magnitude)
    {
        if (!isShaking)
        {
            StartCoroutine(ShakeCoroutine(duration, magnitude));
        }
    }
    
    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        isShaking = true;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = 1f - (elapsed / duration); // Decay over time
            
            float x = Random.Range(-1f, 1f) * magnitude * t;
            float y = Random.Range(-1f, 1f) * magnitude * t;
            
            transform.localPosition = originalPosition + new Vector3(x, y, 0f);
            
            yield return null;
        }
        
        transform.localPosition = originalPosition;
        isShaking = false;
    }
}
}
