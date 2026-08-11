using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Circular countdown timer with animated stroke that fills/empties counterclockwise
/// </summary>
public class CircularCountdownTimer : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image circleImage; // The circular stroke image
    [SerializeField] private Text countdownText; // The number display
    
    [Header("Settings")]
    [SerializeField] private float countdownDuration = 5f; // Start from 5
    [SerializeField] private Color circleColor = Color.white;
    [SerializeField] private Color textColor = Color.white;
    
    private int currentNumber;
    private bool isCountingDown = false;
    
    /// <summary>
    /// Start the countdown timer
    /// </summary>
    /// <param name="onComplete">Callback when countdown reaches 0</param>
    public void StartCountdown(System.Action onComplete)
    {
        // Always stop any existing countdown before starting a new one
        if (isCountingDown)
        {
            StopAllCoroutines();
            isCountingDown = false;
        }
        
        gameObject.SetActive(true);
        StartCoroutine(CountdownRoutine(onComplete));
    }
    
    private IEnumerator CountdownRoutine(System.Action onComplete)
    {
        isCountingDown = true;
        currentNumber = Mathf.FloorToInt(countdownDuration);
        
        // Setup colors
        if (circleImage != null)
        {
            circleImage.color = circleColor;
            circleImage.type = Image.Type.Filled;
            circleImage.fillMethod = Image.FillMethod.Radial360;
            circleImage.fillOrigin = (int)Image.Origin360.Top; // Start from top
            circleImage.fillClockwise = false; // Go counterclockwise
        }
        
        if (countdownText != null)
        {
            countdownText.color = textColor;
        }
        
        // Countdown from 5 to 0
        for (int i = currentNumber; i >= 0; i--)
        {
            currentNumber = i;
            
            // Update text
            if (countdownText != null)
            {
                countdownText.text = currentNumber.ToString();
            }
            
            // Animate the circle from full to empty over 1 second
            float elapsed = 0f;
            float duration = 1f;
            
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime; // Use unscaled time in case game is paused
                float t = elapsed / duration;
                
                // Animate fill amount from 1 (full) to 0 (empty)
                if (circleImage != null)
                {
                    circleImage.fillAmount = Mathf.Lerp(1f, 0f, t);
                }
                
                yield return null;
            }
            
            // Ensure fill amount is exactly 0 at the end
            if (circleImage != null)
            {
                circleImage.fillAmount = 0f;
            }
            
            // Small delay between numbers (optional, for visual clarity)
            // yield return new WaitForSecondsRealtime(0.1f);
        }
        
        isCountingDown = false;
        
        // Call the completion callback
        onComplete?.Invoke();
    }
    
    /// <summary>
    /// Stop the countdown immediately
    /// </summary>
    public void StopCountdown()
    {
        StopAllCoroutines();
        isCountingDown = false;
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Setup the countdown timer with custom settings
    /// </summary>
    public void Setup(Image circle, Text text, float duration = 5f)
    {
        circleImage = circle;
        countdownText = text;
        countdownDuration = duration;
    }
}
