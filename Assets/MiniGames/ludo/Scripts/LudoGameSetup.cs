using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles the game setup UI before starting the game
/// Allows players to configure number of players and Human/AI selection
/// </summary>
public class LudoGameSetup : MonoBehaviour
{
    [Header("Number of Players Selection")]
    [SerializeField] private Toggle twoPlayersToggle;
    [SerializeField] private Toggle threePlayersToggle;
    [SerializeField] private Toggle fourPlayersToggle;

    [Header("Player Type Selection")]
    [SerializeField] private GameObject[] playerTypeSelectors = new GameObject[4];
    [SerializeField] private Toggle[] humanToggles = new Toggle[4];
    [SerializeField] private Toggle[] aiToggles = new Toggle[4];

    [Header("Color Labels")]
    [SerializeField] private Image[] playerColorIndicators = new Image[4];
    [SerializeField] private Color yellowColor = Color.yellow;
    [SerializeField] private Color greenColor = Color.green;
    [SerializeField] private Color redColor = Color.red;
    [SerializeField] private Color blueColor = Color.blue;

    [Header("Start Button")]
    [SerializeField] private Button startButton;

    private int selectedPlayerCount = 4;
    private PlayerType[] playerTypes = new PlayerType[4];

    private void Start()
    {
        // Set default player types (all human)
        for (int i = 0; i < 4; i++)
        {
            playerTypes[i] = PlayerType.Human;
        }

        // Setup toggle listeners
        if (twoPlayersToggle != null)
        {
            twoPlayersToggle.onValueChanged.AddListener((value) => { if (value) OnPlayerCountChanged(2); });
        }

        if (threePlayersToggle != null)
        {
            threePlayersToggle.onValueChanged.AddListener((value) => { if (value) OnPlayerCountChanged(3); });
        }

        if (fourPlayersToggle != null)
        {
            fourPlayersToggle.onValueChanged.AddListener((value) => { if (value) OnPlayerCountChanged(4); });
            fourPlayersToggle.isOn = true; // Default to 4 players
        }

        // Setup player type toggles
        for (int i = 0; i < 4; i++)
        {
            int index = i; // Capture for lambda
            
            if (humanToggles[i] != null)
            {
                humanToggles[i].onValueChanged.AddListener((value) => { if (value) OnPlayerTypeChanged(index, PlayerType.Human); });
                humanToggles[i].isOn = true; // Default to human
            }

            if (aiToggles[i] != null)
            {
                aiToggles[i].onValueChanged.AddListener((value) => { if (value) OnPlayerTypeChanged(index, PlayerType.AI); });
            }
        }

        // Setup color indicators
        if (playerColorIndicators.Length >= 4)
        {
            if (playerColorIndicators[0] != null) playerColorIndicators[0].color = yellowColor;
            if (playerColorIndicators[1] != null) playerColorIndicators[1].color = greenColor;
            if (playerColorIndicators[2] != null) playerColorIndicators[2].color = redColor;
            if (playerColorIndicators[3] != null) playerColorIndicators[3].color = blueColor;
        }

        // Setup start button
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartGame);
        }

        // Initial update
        UpdatePlayerSelectors();
    }

    private void OnPlayerCountChanged(int count)
    {
        selectedPlayerCount = count;
        UpdatePlayerSelectors();
    }

    private void OnPlayerTypeChanged(int playerIndex, PlayerType type)
    {
        playerTypes[playerIndex] = type;
    }

    private void UpdatePlayerSelectors()
    {
        // Show/hide player type selectors based on player count
        for (int i = 0; i < playerTypeSelectors.Length; i++)
        {
            if (playerTypeSelectors[i] != null)
            {
                playerTypeSelectors[i].SetActive(i < selectedPlayerCount);
            }
        }
    }

    private void OnStartGame()
    {
        // Configure game manager
        LudoGameManager gameManager = FindObjectOfType<LudoGameManager>();
        if (gameManager != null)
        {
            gameManager.SetNumberOfPlayers(selectedPlayerCount);
            
            for (int i = 0; i < selectedPlayerCount; i++)
            {
                gameManager.SetPlayerType(i, playerTypes[i]);
            }

            gameManager.StartGame();
        }
        else
        {
            return;
        }
    }
}
