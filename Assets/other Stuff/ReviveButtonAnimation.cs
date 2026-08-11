using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Adds press/release animations to Revive button
/// </summary>
public class ReviveButtonAnimation : MonoBehaviour
{
    private Button button;
    private RectTransform rectTransform;
    
    void Start()
    {
        button = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();
        
        if (button != null)
        {
            AddButtonHoverEffect();
        }
    }
    
    void AddButtonHoverEffect()
    {
        EventTrigger trigger = gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = gameObject.AddComponent<EventTrigger>();
        }
        
        // Clear existing triggers to avoid duplicates
        trigger.triggers.Clear();
        
        // Pointer Down (touch press)
        EventTrigger.Entry pointerDown = new EventTrigger.Entry();
        pointerDown.eventID = EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { OnButtonPress(); });
        trigger.triggers.Add(pointerDown);
        
        // Pointer Up (touch release)
        EventTrigger.Entry pointerUp = new EventTrigger.Entry();
        pointerUp.eventID = EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { OnButtonRelease(); });
        trigger.triggers.Add(pointerUp);
    }
    
    void OnButtonPress()
    {
        StopAllCoroutines();
        StartCoroutine(ButtonPressEffect());
    }
    
    void OnButtonRelease()
    {
        StopAllCoroutines();
        StartCoroutine(ButtonReleaseEffect());
    }
    
    IEnumerator ButtonPressEffect()
    {
        Vector3 originalScale = Vector3.one;
        
        // Quick squeeze
        float elapsed = 0f;
        float duration = 0.1f;
        
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Use unscaled time in case game is paused
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 0.85f, t);
            yield return null;
        }
        
        transform.localScale = originalScale * 0.85f;
    }
    
    IEnumerator ButtonReleaseEffect()
    {
        Vector3 originalScale = Vector3.one;
        
        // Bounce back with overshoot
        float elapsed = 0f;
        float duration1 = 0.25f;
        
        while (elapsed < duration1)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration1;
            float scale = Mathf.Lerp(0.85f, 1.1f, t);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        
        // Settle back
        elapsed = 0f;
        float duration2 = 0.15f;
        
        while (elapsed < duration2)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration2;
            transform.localScale = Vector3.Lerp(originalScale * 1.1f, originalScale, t);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
}
