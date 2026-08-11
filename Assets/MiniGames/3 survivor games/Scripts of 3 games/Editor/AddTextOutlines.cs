using UnityEngine;
using TMPro;

public class AddTextOutlines
{
    public static void Execute()
    {
        // Find all text elements and add outlines
        string[] textPaths = new string[]
        {
            "Canvas/SurvivalTimer/Text",
            "Canvas/BestScorePanel/HighScoreText",
            "Canvas/ScoreDisplay/CurrentScoreText"
        };
        
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas not found");
            return;
        }
        
        foreach (string path in textPaths)
        {
            string relativePath = path.Replace("Canvas/", "");
            Transform textTransform = canvas.transform.Find(relativePath);
            
            if (textTransform == null)
            {
                Debug.LogWarning($"Text not found at path: {path}");
                continue;
            }
            
            TextMeshProUGUI textComponent = textTransform.GetComponent<TextMeshProUGUI>();
            if (textComponent == null)
            {
                Debug.LogWarning($"TextMeshProUGUI component not found on: {path}");
                continue;
            }
            
            // Enable outline with thicker stroke (matching damage numbers)
            textComponent.outlineWidth = 0.4f;
            textComponent.outlineColor = Color.black;
            
            // Enable outline using material properties (like DamageNumber does)
            Material mat = textComponent.fontMaterial;
            if (mat != null)
            {
                mat.EnableKeyword("OUTLINE_ON");
                mat.SetColor("_OutlineColor", Color.black);
                mat.SetFloat("_OutlineWidth", 0.4f);
            }
            
            // Force mesh update to apply changes
            textComponent.ForceMeshUpdate();
            
            Debug.Log($"Added outline to: {path}");
        }
        
        Debug.Log("Successfully added outlines to all text elements");
    }
}
