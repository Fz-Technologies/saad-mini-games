using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(PlayButtonSound);
        }
    }
    
    void PlayButtonSound()
    {
        if (MainMenuAudioManager.Instance != null)
        {
            MainMenuAudioManager.Instance.PlayButtonClick();
        }
    }
}
