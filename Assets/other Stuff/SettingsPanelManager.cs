using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelManager : MonoBehaviour
{
    public GameObject settingsPanel;
    public Button settingsButton;
    public Button backButton;
    public GameObject audioOnButton;
    public GameObject audioOffButton;
    
    private bool isAudioOn = true;
    
    void Start()
    {
        // Make sure panel is hidden at start
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // Setup settings button click listener
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(ShowSettingsPanel);
        }
        
        // Setup back button click listener
        if (backButton != null)
        {
            backButton.onClick.AddListener(HideSettingsPanel);
        }
        
        // Setup audio buttons
        if (audioOnButton != null)
        {
            Button onBtn = audioOnButton.GetComponent<Button>();
            if (onBtn != null)
            {
                onBtn.onClick.AddListener(ToggleAudio);
            }
        }
        
        if (audioOffButton != null)
        {
            Button offBtn = audioOffButton.GetComponent<Button>();
            if (offBtn != null)
            {
                offBtn.onClick.AddListener(ToggleAudio);
            }
        }
        
        // Load saved audio preference
        isAudioOn = PlayerPrefs.GetInt("AudioEnabled", 1) == 1;
        UpdateAudioState();
    }
    
    public void ShowSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            if (MainMenuAudioManager.Instance != null)
            {
                MainMenuAudioManager.Instance.PlayPanelOpen();
            }
        }
    }
    
    public void HideSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            if (MainMenuAudioManager.Instance != null)
            {
                MainMenuAudioManager.Instance.PlayPanelClose();
            }
        }
    }
    
    public void ToggleAudio()
    {
        isAudioOn = !isAudioOn;
        
        // Play toggle sound before changing volume
        if (MainMenuAudioManager.Instance != null)
        {
            MainMenuAudioManager.Instance.PlayToggle();
        }
        
        // Save preference
        PlayerPrefs.SetInt("AudioEnabled", isAudioOn ? 1 : 0);
        PlayerPrefs.Save();
        
        UpdateAudioState();
    }
    
    void UpdateAudioState()
    {
        // Set master volume
        AudioListener.volume = isAudioOn ? 1f : 0f;
        
        // Show/hide appropriate button
        if (audioOnButton != null)
        {
            audioOnButton.SetActive(isAudioOn);
        }
        
        if (audioOffButton != null)
        {
            audioOffButton.SetActive(!isAudioOn);
        }
        
        Debug.Log($"Audio is now: {(isAudioOn ? "ON" : "OFF")}");
    }
}
