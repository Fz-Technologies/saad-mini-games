using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class SetupTankScene : MonoBehaviour
{
    [MenuItem("Tools/Setup Tank Survivor Scene")]
    public static void SetupTankUI()
    {
        // Load Tank UI sprites
        Sprite tankBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/BG TANK 2.png");
        Sprite joystickBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/JOYSTICK BG.png");
        Sprite joystickHandle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/JOYSTICK.png");
        Sprite healthBarBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/BAR BACK.png");
        Sprite healthBarFill = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/LIFE BAR GREEN.png");
        Sprite scatterButton = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/SCATTER SHOT.png");
        Sprite timerBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/TIMER BG.png");
        Sprite scoreBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/TANK Survivor.io ui/SCORE.png");
        
        if (tankBg == null)
        {
            Debug.LogError("Failed to load Tank UI sprites! Make sure they exist in 'Assets/TANK Survivor.io ui/'");
            return;
        }
        
        // 1. Update Background
        GameObject background = GameObject.Find("Background");
        if (background != null)
        {
            SpriteRenderer bgRenderer = background.GetComponent<SpriteRenderer>();
            if (bgRenderer != null)
            {
                bgRenderer.sprite = tankBg;
                Debug.Log("✓ Updated background to Tank theme");
            }
        }
        
        // 2. Update Joystick
        GameObject joystickBgObj = GameObject.Find("Canvas/JoystickCanvas/JoystickBackground");
        if (joystickBgObj != null)
        {
            Image bgImage = joystickBgObj.GetComponent<Image>();
            if (bgImage != null && joystickBg != null)
            {
                bgImage.sprite = joystickBg;
                Debug.Log("✓ Updated joystick background");
            }
        }
        
        GameObject joystickHandleObj = GameObject.Find("Canvas/JoystickCanvas/JoystickBackground/JoystickHandle");
        if (joystickHandleObj != null)
        {
            Image handleImage = joystickHandleObj.GetComponent<Image>();
            if (handleImage != null && joystickHandle != null)
            {
                handleImage.sprite = joystickHandle;
                Debug.Log("✓ Updated joystick handle");
            }
        }
        
        // 3. Update Health Bar
        GameObject healthBarBgObj = GameObject.Find("Canvas/PlayerHealthBar/Background");
        if (healthBarBgObj != null)
        {
            Image bgImage = healthBarBgObj.GetComponent<Image>();
            if (bgImage != null && healthBarBg != null)
            {
                bgImage.sprite = healthBarBg;
                Debug.Log("✓ Updated health bar background");
            }
        }
        
        GameObject healthBarFillObj = GameObject.Find("Canvas/PlayerHealthBar/Fill");
        if (healthBarFillObj != null)
        {
            Image fillImage = healthBarFillObj.GetComponent<Image>();
            if (fillImage != null && healthBarFill != null)
            {
                fillImage.sprite = healthBarFill;
                Debug.Log("✓ Updated health bar fill");
            }
        }
        
        // 4. Update Scatter Shot Button
        GameObject scatterButtonObj = GameObject.Find("Canvas/ScatterShotButton");
        if (scatterButtonObj != null)
        {
            Image buttonImage = scatterButtonObj.GetComponent<Image>();
            if (buttonImage != null && scatterButton != null)
            {
                buttonImage.sprite = scatterButton;
                Debug.Log("✓ Updated scatter shot button");
            }
        }
        
        // 5. Update Timer Background
        GameObject timerObj = GameObject.Find("Canvas/SurvivalTimer");
        if (timerObj != null)
        {
            Image timerImage = timerObj.GetComponent<Image>();
            if (timerImage != null && timerBg != null)
            {
                timerImage.sprite = timerBg;
                Debug.Log("✓ Updated timer background");
            }
        }
        
        // 6. Update Score Display Background
        GameObject scoreDisplayObj = GameObject.Find("Canvas/ScoreDisplay");
        if (scoreDisplayObj != null)
        {
            Image scoreImage = scoreDisplayObj.GetComponent<Image>();
            if (scoreImage != null && scoreBg != null)
            {
                scoreImage.sprite = scoreBg;
                Debug.Log("✓ Updated score display background");
            }
        }
        
        GameObject bestScoreObj = GameObject.Find("Canvas/BestScorePanel");
        if (bestScoreObj != null)
        {
            Image bestScoreImage = bestScoreObj.GetComponent<Image>();
            if (bestScoreImage != null && scoreBg != null)
            {
                bestScoreImage.sprite = scoreBg;
                Debug.Log("✓ Updated best score panel background");
            }
        }
        
        Debug.Log("========================================");
        Debug.Log("✅ TANK SCENE UI SETUP COMPLETE!");
        Debug.Log("========================================");
    }
}
