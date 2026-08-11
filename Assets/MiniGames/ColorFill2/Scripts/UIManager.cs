using UnityEngine;
using UnityEngine.UI;

namespace ColorFill2
{
    /// <summary>
    /// Handles UI button interactions
    /// </summary>
    public class UIManager : MonoBehaviour
{
    public void OnBackButton()
    {
        GameManager.Instance?.BackToMenu();
    }
    
    public void OnRestartButton()
    {
        GameManager.Instance?.RestartLevel();
    }
    
    public void OnHintButton()
    {
        GameManager.Instance?.UseHint();
    }
    
    public void OnDifficultyButton(string difficulty)
    {
        GameManager.Instance?.ChangeDifficulty(difficulty);
    }
    }
}
