using UnityEngine;
using UnityEngine.UI;

namespace FindItGame
{
    public class MenuUI : MonoBehaviour
{
    private GameObject menuPanel;
    private GameObject difficultyPanel;
    private Slider difficultySlider;
    private Text difficultyText;
    private MainMenuManager menuManager;
    
    void Start()
    {
        menuManager = GetComponent<MainMenuManager>();
        CreateMenuUI();
    }
    
    void CreateMenuUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;
        
        // Create Menu Panel
        menuPanel = new GameObject("MenuPanel_Dynamic");
        menuPanel.transform.SetParent(canvas.transform, false);
        
        Image menuBg = menuPanel.AddComponent<Image>();
        menuBg.color = new Color(0.05f, 0.05f, 0.15f, 0.98f);
        
        RectTransform menuRect = menuPanel.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.sizeDelta = new Vector2(600, 500);
        menuRect.anchoredPosition = Vector2.zero;
        
        // Title
        CreateText(menuPanel, "MATCH GAME", new Vector2(0, 150), 56, Color.cyan);
        
        // Play with Friend Button
        GameObject friendBtn = CreateButton(menuPanel, "Play with Friend", new Vector2(0, 20), () => {
            menuManager.SendMessage("OnPlayWithFriend");
        });
        
        // Play with Bot Button
        GameObject botBtn = CreateButton(menuPanel, "Play with Bot", new Vector2(0, -60), () => {
            menuPanel.SetActive(false);
            difficultyPanel.SetActive(true);
        });
        
        // Create Difficulty Panel
        difficultyPanel = new GameObject("DifficultyPanel_Dynamic");
        difficultyPanel.transform.SetParent(canvas.transform, false);
        
        Image diffBg = difficultyPanel.AddComponent<Image>();
        diffBg.color = new Color(0.05f, 0.05f, 0.15f, 0.98f);
        
        RectTransform diffRect = difficultyPanel.GetComponent<RectTransform>();
        diffRect.anchorMin = new Vector2(0.5f, 0.5f);
        diffRect.anchorMax = new Vector2(0.5f, 0.5f);
        diffRect.sizeDelta = new Vector2(600, 450);
        diffRect.anchoredPosition = Vector2.zero;
        
        // Difficulty Title
        CreateText(difficultyPanel, "SELECT DIFFICULTY", new Vector2(0, 130), 42, Color.cyan);
        
        // Difficulty Text
        GameObject diffTextObj = CreateText(difficultyPanel, "Normal", new Vector2(0, 40), 38, Color.yellow);
        difficultyText = diffTextObj.GetComponent<Text>();
        
        // Slider
        difficultySlider = CreateSlider(difficultyPanel, new Vector2(0, -20));
        
        // Start Button
        CreateButton(difficultyPanel, "Start Game", new Vector2(0, -100), () => {
            menuManager.SendMessage("OnStartGame");
        });
        
        difficultyPanel.SetActive(false);
        
        // Setup menu manager references
        if (menuManager != null)
        {
            menuManager.menuPanel = menuPanel;
            menuManager.difficultyPanel = difficultyPanel;
            menuManager.difficultySlider = difficultySlider;
            menuManager.difficultyText = difficultyText;
        }
    }
    
    GameObject CreateText(GameObject parent, string text, Vector2 pos, int fontSize, Color color)
    {
        GameObject textObj = new GameObject("Text_" + text);
        textObj.transform.SetParent(parent.transform, false);
        
        Text txt = textObj.AddComponent<Text>();
        txt.text = text;
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontStyle = FontStyle.Bold;
        txt.resizeTextForBestFit = false;
        txt.supportRichText = true;
        
        // Add outline for better visibility
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, -2);
        
        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(450, 80);
        rect.anchoredPosition = pos;
        
        return textObj;
    }
    
    GameObject CreateButton(GameObject parent, string text, Vector2 pos, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = new GameObject("Button_" + text);
        btnObj.transform.SetParent(parent.transform, false);
        
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 1f, 1f);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(action);
        
        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.sizeDelta = new Vector2(300, 60);
        btnRect.anchoredPosition = pos;
        
        // Button Text
        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        
        Text txt = txtObj.AddComponent<Text>();
        txt.text = text;
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = 28;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontStyle = FontStyle.Bold;
        
        // Add outline to button text
        Outline outline = txtObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.5f);
        outline.effectDistance = new Vector2(1, -1);
        
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;
        
        return btnObj;
    }
    
    Slider CreateSlider(GameObject parent, Vector2 pos)
    {
        GameObject sliderObj = new GameObject("DifficultySlider");
        sliderObj.transform.SetParent(parent.transform, false);
        
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(350, 30);
        sliderRect.anchoredPosition = pos;
        
        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 2;
        slider.wholeNumbers = true;
        slider.value = 1;
        
        slider.onValueChanged.AddListener((value) => {
            if (difficultyText != null)
            {
                string[] difficulties = { "Easy", "Normal", "Hard" };
                difficultyText.text = difficulties[(int)value];
            }
        });
        
        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillRect = fillArea.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = new Vector2(-20, 0);
        
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.8f, 0.2f, 1f);
        RectTransform fillImgRect = fill.GetComponent<RectTransform>();
        fillImgRect.anchorMin = Vector2.zero;
        fillImgRect.anchorMax = Vector2.one;
        fillImgRect.sizeDelta = Vector2.zero;
        
        slider.fillRect = fillImgRect;
        
        // Handle Slide Area
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.sizeDelta = new Vector2(-20, 0);
        
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(20, 30);
        
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImg;
        
        return slider;
    }
    }
}
