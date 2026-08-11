using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DifficultyPanelManager : MonoBehaviour
{
    public static DifficultyPanelManager Instance { get; private set; }
    
    public GameObject difficultyPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button closeButton;
    
    private string selectedGameScene;
    private DifficultyPanelAnimations animations;
    
    void Awake()
    {
        Instance = this;
        animations = GetComponent<DifficultyPanelAnimations>();
    }
    
    void Start()
    {
        Debug.Log("DifficultyPanelManager Start");
        
        if (difficultyPanel != null)
        {
            difficultyPanel.SetActive(false);
        }
        
        if (easyButton != null)
        {
            Debug.Log("Easy button found, adding listener");
            easyButton.onClick.AddListener(() => LoadGameWithDifficulty("Easy"));
        }
        else
        {
            Debug.LogWarning("Easy button is NULL!");
        }
        
        if (mediumButton != null)
        {
            Debug.Log("Medium button found, adding listener");
            mediumButton.onClick.AddListener(() => LoadGameWithDifficulty("Medium"));
        }
        else
        {
            Debug.LogWarning("Medium button is NULL!");
        }
        
        if (hardButton != null)
        {
            Debug.Log("Hard button found, adding listener");
            hardButton.onClick.AddListener(() => LoadGameWithDifficulty("Hard"));
        }
        else
        {
            Debug.LogWarning("Hard button is NULL!");
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideDifficultyPanel);
        }
    }
    
    public void ShowDifficultyPanel(string sceneName)
    {
        selectedGameScene = sceneName;
        if (difficultyPanel != null)
        {
            if (animations != null)
            {
                animations.ShowPanelAnimated();
            }
            else
            {
                difficultyPanel.SetActive(true);
            }
        }
    }
    
    public void HideDifficultyPanel()
    {
        if (difficultyPanel != null)
        {
            if (animations != null)
            {
                animations.HidePanelAnimated();
            }
            else
            {
                difficultyPanel.SetActive(false);
            }
        }
    }
    
    void LoadGameWithDifficulty(string difficulty)
    {
        Debug.Log($"[DifficultyPanel] LoadGameWithDifficulty called with: {difficulty}");
        Debug.Log($"[DifficultyPanel] Selected game scene: {selectedGameScene}");
        
        // Store difficulty in PlayerPrefs
        PlayerPrefs.SetString("GameDifficulty", difficulty);
        PlayerPrefs.Save();
        
        // Hide difficulty panel
        HideDifficultyPanel();
        
        // Load the game scene with loading screen
        if (!string.IsNullOrEmpty(selectedGameScene))
        {
            if (LoadingManager.Instance != null)
            {
                Debug.Log($"[DifficultyPanel] LoadingManager found, loading scene: {selectedGameScene}");
                LoadingManager.Instance.LoadSceneWithLoading(selectedGameScene);
            }
            else
            {
                Debug.LogWarning("[DifficultyPanel] LoadingManager.Instance is NULL, loading directly");
                SceneManager.LoadScene(selectedGameScene);
            }
        }
        else
        {
            Debug.LogError("[DifficultyPanel] selectedGameScene is null or empty!");
        }
    }
}
