using UnityEngine;
using TMPro;

public class SetHighScoreFont
{
    public static void Execute()
    {
        // Find the high score text
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas not found");
            return;
        }
        
        Transform scorePanel = canvas.transform.Find("ScorePanel");
        if (scorePanel == null)
        {
            Debug.LogError("ScorePanel not found");
            return;
        }
        
        Transform highScoreText = scorePanel.Find("HighScoreText");
        if (highScoreText == null)
        {
            Debug.LogError("HighScoreText not found");
            return;
        }
        
        TextMeshProUGUI textComponent = highScoreText.GetComponent<TextMeshProUGUI>();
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
        Debug.Log("Successfully set HighScoreText font to LilitaOne SDF");
    }
}
