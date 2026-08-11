using UnityEngine;
using TMPro;

public class SetScoreFonts
{
    public static void Execute()
    {
        // Find the current score text
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas not found");
            return;
        }
        
        Transform scoreDisplay = canvas.transform.Find("ScoreDisplay");
        if (scoreDisplay == null)
        {
            Debug.LogError("ScoreDisplay not found");
            return;
        }
        
        Transform currentScoreText = scoreDisplay.Find("CurrentScoreText");
        if (currentScoreText == null)
        {
            Debug.LogError("CurrentScoreText not found");
            return;
        }
        
        TextMeshProUGUI textComponent = currentScoreText.GetComponent<TextMeshProUGUI>();
        if (textComponent == null)
        {
            Debug.LogError("TextMeshProUGUI component not found");
            return;
        }
        
        // Load the LilitaOne font
        TMP_FontAsset font = UnityEngine.Resources.Load<TMP_FontAsset>("Fonts & Materials/LilitaOne SDF");
        if (font == null)
        {
            Debug.LogError("LilitaOne SDF font not found");
            return;
        }
        
        textComponent.font = font;
        Debug.Log("Successfully set CurrentScoreText font to LilitaOne SDF");
    }
}
