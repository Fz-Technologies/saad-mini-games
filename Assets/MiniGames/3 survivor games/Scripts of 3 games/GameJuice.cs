using UnityEngine;
using System.Collections;

public class GameJuice : MonoBehaviour
{
    [Header("Spawn Animation")]
    [SerializeField] private bool animateOnSpawn = true;
    [SerializeField] private float spawnDuration = 0.3f;
    [SerializeField] private AnimationCurve spawnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Pulse Effect")]
    [SerializeField] private bool pulseOnHit = false;
    [SerializeField] private float pulseMagnitude = 1.2f;
    [SerializeField] private float pulseDuration = 0.1f;
    
    [Header("Squash and Stretch")]
    [SerializeField] private bool squashOnLand = false;
    
    private Vector3 originalScale;
    private bool isPulsing = false;
    
    private void Start()
    {
        originalScale = transform.localScale;
        
        if (animateOnSpawn)
        {
            StartCoroutine(SpawnAnimation());
        }
    }
    
    private IEnumerator SpawnAnimation()
    {
        transform.localScale = Vector3.zero;
        float elapsed = 0f;
        
        while (elapsed < spawnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / spawnDuration;
            float curveValue = spawnCurve.Evaluate(t);
            
            transform.localScale = originalScale * curveValue;
            
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    public void TriggerPulse()
    {
        if (!isPulsing && pulseOnHit)
        {
            StartCoroutine(PulseEffect());
        }
    }
    
    private IEnumerator PulseEffect()
    {
        isPulsing = true;
        float elapsed = 0f;
        
        while (elapsed < pulseDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pulseDuration;
            
            float scale = Mathf.Lerp(pulseMagnitude, 1f, t);
            transform.localScale = originalScale * scale;
            
            yield return null;
        }
        
        transform.localScale = originalScale;
        isPulsing = false;
    }
    
    public void Squash(float amount = 0.8f, float duration = 0.1f)
    {
        StartCoroutine(SquashEffect(amount, duration));
    }
    
    private IEnumerator SquashEffect(float amount, float duration)
    {
        Vector3 squashScale = new Vector3(originalScale.x * (2f - amount), originalScale.y * amount, originalScale.z);
        float elapsed = 0f;
        
        // Squash down
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (duration / 2f);
            
            transform.localScale = Vector3.Lerp(originalScale, squashScale, t);
            yield return null;
        }
        
        elapsed = 0f;
        
        // Stretch back
        while (elapsed < duration / 2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (duration / 2f);
            
            transform.localScale = Vector3.Lerp(squashScale, originalScale, t);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
}
