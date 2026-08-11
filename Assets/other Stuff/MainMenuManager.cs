using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("References")]
    public MiniGameData[] games;
    public GameObject gameCardPrefab;
    public Transform contentParent;

    void Start()
    {
        // Disabled - icons are now manually placed in the scene
        // GenerateGameCards();
    }

    void GenerateGameCards()
    {
        Debug.Log("GenerateGameCards called. Games count: " + games.Length);
        foreach (MiniGameData game in games)
        {
            GameObject card = Instantiate(gameCardPrefab, contentParent);
            Debug.Log("Created card for: " + game.gameName + " with scene: " + game.sceneName);
            
            // Set game name
            Text titleText = card.transform.Find("Title").GetComponent<Text>();
            if (titleText != null)
            {
                titleText.text = game.gameName;
            }
            
            // Set thumbnail
            Image thumbnailImage = card.transform.Find("Thumbnail").GetComponent<Image>();
            if (thumbnailImage != null && game.thumbnail != null)
            {
                thumbnailImage.sprite = game.thumbnail;
            }
            
            // Add GameCardButton component
            GameCardButton cardButton = card.AddComponent<GameCardButton>();
            cardButton.sceneName = game.sceneName;
            Debug.Log("GameCardButton added for: " + game.gameName);
        }
    }

    void LoadGame(string sceneName)
    {
        Debug.Log("Button clicked! Attempting to load scene: " + sceneName);
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("Scene name is empty!");
        }
    }
}
