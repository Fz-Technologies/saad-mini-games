using UnityEngine;

namespace BullJump
{
public class CameraShake : MonoBehaviour
{
    public float shakeDuration = 2f;
    public float shakeMagnitude = 0.5f;
    
    private Vector3 originalPosition;
    private float shakeTimer = 0f;
    
    void Start()
    {
        originalPosition = transform.localPosition;
    }
    
    void Update()
    {
        if (shakeTimer > 0)
        {
            transform.localPosition = originalPosition + Random.insideUnitSphere * shakeMagnitude;
            shakeTimer -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPosition;
        }
    }
    
    public void StartShake()
    {
        shakeTimer = shakeDuration;
        
        // Play camera shake sound (ground rumble)
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCameraShake();
        }
    }
}
}
