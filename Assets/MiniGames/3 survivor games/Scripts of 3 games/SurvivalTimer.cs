using UnityEngine;
using TMPro;

public class SurvivalTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    
    private float elapsedTime = 0f;
    
    private void Update()
    {
        // Increment time
        elapsedTime += Time.deltaTime;
        
        // Format as MM:SS
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        
        // Update text
        if (timerText != null)
        {
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
    
    public float GetElapsedTime()
    {
        return elapsedTime;
    }
    
    public void ResetTimer()
    {
        elapsedTime = 0f;
    }
}
