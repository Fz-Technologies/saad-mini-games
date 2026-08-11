using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Main game controller for Ludo
/// Manages turn order, game rules, win conditions, and player/AI logic
/// </summary>
public class LudoGameManager : MonoBehaviour
{
    public static LudoGameManager Instance { get; private set; }

    [Header("Game Configuration")]
    [SerializeField] private int numberOfPlayers = 4;
    [SerializeField] private bool autoStartOnPlay = true; // Auto-start game when scene starts
    [SerializeField] private PlayerType[] playerTypes = new PlayerType[4] { 
        PlayerType.Human,  // Yellow = Human
        PlayerType.AI,     // Green = AI
        PlayerType.AI,     // Red = AI  
        PlayerType.AI      // Blue = AI
    };

    [Header("Player Pieces")]
    [SerializeField] private LudoPlayerPiece[] yellowPieces = new LudoPlayerPiece[4];
    [SerializeField] private LudoPlayerPiece[] greenPieces = new LudoPlayerPiece[4];
    [SerializeField] private LudoPlayerPiece[] redPieces = new LudoPlayerPiece[4];
    [SerializeField] private LudoPlayerPiece[] bluePieces = new LudoPlayerPiece[4];

    [Header("Dice Controllers")]
    [SerializeField] private LudoDiceController yellowDice;
    [SerializeField] private LudoDiceController greenDice;
    [SerializeField] private LudoDiceController redDice;
    [SerializeField] private LudoDiceController blueDice;

    [Header("UI Elements")]
    [SerializeField] private Text turnText;
    [SerializeField] private Text messageText;
    [SerializeField] private GameObject gameSetupPanel;
    [SerializeField] private Button startGameButton;

    [Header("Game Complete Panel")]
    [SerializeField] private GameObject gameCompletePanel;
    [SerializeField] private GameObject yellowWinPanel;
    [SerializeField] private GameObject greenWinPanel;
    [SerializeField] private GameObject redWinPanel;
    [SerializeField] private GameObject blueWinPanel;

    [Header("Game Rules")]
    [SerializeField] private bool allowStacking = true; // Multiple pieces on same spot
    [SerializeField] private int maxConsecutiveSixes = 3;

    // Game state
    private GameState currentState = GameState.Setup;
    private PlayerColor currentPlayer = PlayerColor.Yellow;
    private int currentDiceValue = 0;
    private int consecutiveSixes = 0;
    private List<PlayerColor> activePlayers = new List<PlayerColor>();
    private Dictionary<PlayerColor, int> finishedPiecesCount = new Dictionary<PlayerColor, int>();
    private LudoPlayerPiece selectedPiece = null;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Initialize finished pieces count
        finishedPiecesCount[PlayerColor.Yellow] = 0;
        finishedPiecesCount[PlayerColor.Green] = 0;
        finishedPiecesCount[PlayerColor.Red] = 0;
        finishedPiecesCount[PlayerColor.Blue] = 0;
    }

    private void Start()
    {
        // Hide all dice numbers at start
        HideAllDiceNumbers();
        
        // Hide game complete panel at start
        if (gameCompletePanel != null)
        {
            gameCompletePanel.SetActive(false);
        }
        
        // Auto-start if enabled (no UI)
        if (autoStartOnPlay)
        {
            // Hide setup panel if exists
            if (gameSetupPanel != null)
            {
                gameSetupPanel.SetActive(false);
            }
            
            StartGame();
        }
        else
        {
            // Show setup panel
            if (gameSetupPanel != null)
            {
                gameSetupPanel.SetActive(true);
            }

            if (startGameButton != null)
            {
                startGameButton.onClick.AddListener(StartGame);
            }
        }
    }

    /// <summary>
    /// Start the game with configured players
    /// </summary>
    public void StartGame()
    {
        // Hide setup panel
        if (gameSetupPanel != null)
        {
            gameSetupPanel.SetActive(false);
        }

        // Initialize active players based on number of players
        activePlayers.Clear();
        for (int i = 0; i < numberOfPlayers; i++)
        {
            activePlayers.Add((PlayerColor)i);
        }

        // Initialize all pieces
        InitializePieces();

        // Start with Yellow (first player)
        currentPlayer = PlayerColor.Yellow;
        currentState = GameState.WaitingForRoll;
        
        UpdateTurnDisplay();
        EnableCurrentPlayerDice();
        
        ShowMessage($"{currentPlayer}'s turn! Roll the dice!");

        // If first player is AI, auto-roll (but Yellow is human, so won't trigger)
        if (IsAIPlayer(currentPlayer))
        {
            StartCoroutine(AIRollDice());
        }
    }

    private void InitializePieces()
    {
        // Get home base positions from PathManager
        InitializePlayerPieces(yellowPieces, PlayerColor.Yellow);
        InitializePlayerPieces(greenPieces, PlayerColor.Green);
        InitializePlayerPieces(redPieces, PlayerColor.Red);
        InitializePlayerPieces(bluePieces, PlayerColor.Blue);
    }

    private void InitializePlayerPieces(LudoPlayerPiece[] pieces, PlayerColor color)
    {
        Vector2[] homePositions = LudoPathManager.Instance.GetHomeBasePositions(color);
        
        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] != null)
            {
                pieces[i].Initialize(color, i, homePositions[i]);
            }
        }
    }

    /// <summary>
    /// Called when a dice is rolled
    /// </summary>
    public void OnDiceRolled(PlayerColor playerColor, int value)
    {
        if (currentState != GameState.WaitingForRoll || playerColor != currentPlayer)
        {
            return;
        }

        currentDiceValue = value;
        currentState = GameState.WaitingForMove;

        ShowMessage($"{playerColor} rolled a {value}!");

        // Check for consecutive sixes
        if (value == 6)
        {
            consecutiveSixes++;
            
            if (consecutiveSixes >= maxConsecutiveSixes)
            {
                ShowMessage($"{playerColor} rolled {maxConsecutiveSixes} sixes in a row! Turn skipped!");
                consecutiveSixes = 0;
                
                // Hide current player's dice number before next turn
                LudoDiceController currentDice = GetPlayerDice(currentPlayer);
                if (currentDice != null) currentDice.HideDiceNumber();
                
                StartCoroutine(DelayedNextTurn());
                return;
            }
            
            ShowMessage($"{playerColor} rolled a 6! Roll again!");
        }
        else
        {
            consecutiveSixes = 0;
        }

        // Get movable pieces
        List<LudoPlayerPiece> movablePieces = GetMovablePieces(currentPlayer, currentDiceValue);

        if (movablePieces.Count == 0)
        {
            ShowMessage($"No valid moves! Passing turn...");
            consecutiveSixes = 0;
            
            // Hide current player's dice number before next turn
            LudoDiceController currentDice = GetPlayerDice(currentPlayer);
            if (currentDice != null) currentDice.HideDiceNumber();
            
            StartCoroutine(DelayedNextTurn());
        }
        else if (movablePieces.Count == 1)
        {
            // Auto-select single movable piece
            ShowMessage($"Moving piece automatically...");
            MovePiece(movablePieces[0], currentDiceValue);
        }
        else
        {
            // Highlight movable pieces
            HighlightMovablePieces(movablePieces);
            
            // If AI, choose piece automatically
            if (IsAIPlayer(currentPlayer))
            {
                StartCoroutine(AISelectPiece(movablePieces));
            }
            else
            {
                ShowMessage($"Select a piece to move! ({movablePieces.Count} options)");
            }
        }
    }

    /// <summary>
    /// Called when a piece is selected by player
    /// </summary>
    public void OnPieceSelected(LudoPlayerPiece piece)
    {
        if (currentState != GameState.WaitingForMove) return;
        if (piece.color != currentPlayer) return;
        if (!piece.CanMove(currentDiceValue)) return;

        // Clear highlights
        ClearAllHighlights();

        // Move the piece
        MovePiece(piece, currentDiceValue);
    }

    private void MovePiece(LudoPlayerPiece piece, int steps)
    {
        currentState = GameState.Moving;
        selectedPiece = piece;
        piece.Move(steps);
    }

    /// <summary>
    /// Called when a piece completes its movement
    /// </summary>
    public void OnPieceMoveComplete(LudoPlayerPiece piece)
    {
        selectedPiece = null;

        // Check if player gets another turn (rolled 6)
        if (currentDiceValue == 6)
        {
            currentState = GameState.WaitingForRoll;
            ShowMessage($"{currentPlayer} rolled a 6! Roll again!");
            EnableCurrentPlayerDice(); // Keep current player's dice active
            
            // AI auto-roll
            if (IsAIPlayer(currentPlayer))
            {
                StartCoroutine(AIRollDice());
            }
        }
        else
        {
            // Hide current player's dice number before next turn
            LudoDiceController currentDice = GetPlayerDice(currentPlayer);
            if (currentDice != null) currentDice.HideDiceNumber();
            
            // Next player's turn
            StartCoroutine(DelayedNextTurn());
        }
    }

    /// <summary>
    /// Check if any piece captured another piece at current position
    /// </summary>
    public void CheckForCapture(LudoPlayerPiece movingPiece)
    {
        // Safe zones can't capture
        if (movingPiece.IsOnSafeZone()) return;

        Vector2 position = movingPiece.GetCurrentBoardPosition();
        
        // Check all other players' pieces
        foreach (PlayerColor color in activePlayers)
        {
            if (color == movingPiece.color) continue;

            LudoPlayerPiece[] opponentPieces = GetPlayerPieces(color);
            
            foreach (LudoPlayerPiece opponent in opponentPieces)
            {
                if (opponent.isInHomeBase || opponent.isFinished) continue;
                if (opponent.IsOnSafeZone()) continue;
                
                // Check if at same position
                Vector2 opponentPos = opponent.GetCurrentBoardPosition();
                if (Vector2.Distance(position, opponentPos) < 0.1f)
                {
                    // Capture!
                    LudoAudioManager.Instance?.PlayPieceCapture();
                    
                    // Play explosion effect at capture position
                    Vector3 worldPos = opponent.GetComponent<RectTransform>().position;
                    LudoVFXManager.Instance?.PlayCaptureExplosion(worldPos);
                    LudoVFXManager.Instance?.ShakeScreen(1f);
                    
                    opponent.ReturnToHomeBase();
                    ShowMessage($"{movingPiece.color} captured {opponent.color}'s piece!");
                }
            }
        }
    }

    /// <summary>
    /// Called when a piece reaches the finish
    /// </summary>
    public void OnPieceFinished(LudoPlayerPiece piece)
    {
        finishedPiecesCount[piece.color]++;
        ShowMessage($"{piece.color} piece finished! ({finishedPiecesCount[piece.color]}/4)");

        // Check win condition
        if (finishedPiecesCount[piece.color] >= 4)
        {
            OnPlayerWin(piece.color);
        }
    }

    private void OnPlayerWin(PlayerColor winner)
    {
        currentState = GameState.GameOver;
        ShowMessage($"🎉 {winner} WINS! 🎉");
        
        // Play win sound
        LudoAudioManager.Instance?.PlayGameWin();
        
        // Disable all dice
        DisableAllDice();
        
        // Show game complete panel with appropriate winner panel
        ShowGameCompletePanel(winner);
    }

    /// <summary>
    /// Show game complete panel and activate only the winning color's panel
    /// </summary>
    private void ShowGameCompletePanel(PlayerColor winner)
    {
        if (gameCompletePanel == null) return;

        // Deactivate all winner panels first
        if (yellowWinPanel != null) yellowWinPanel.SetActive(false);
        if (greenWinPanel != null) greenWinPanel.SetActive(false);
        if (redWinPanel != null) redWinPanel.SetActive(false);
        if (blueWinPanel != null) blueWinPanel.SetActive(false);

        // Activate only the winning color's panel
        switch (winner)
        {
            case PlayerColor.Yellow:
                if (yellowWinPanel != null) yellowWinPanel.SetActive(true);
                break;
            case PlayerColor.Green:
                if (greenWinPanel != null) greenWinPanel.SetActive(true);
                break;
            case PlayerColor.Red:
                if (redWinPanel != null) redWinPanel.SetActive(true);
                break;
            case PlayerColor.Blue:
                if (blueWinPanel != null) blueWinPanel.SetActive(true);
                break;
        }

        // Show the main game complete panel
        gameCompletePanel.SetActive(true);
    }

    private void NextTurn()
    {
        consecutiveSixes = 0;
        
        // Move to next active player
        int currentIndex = activePlayers.IndexOf(currentPlayer);
        currentIndex = (currentIndex + 1) % activePlayers.Count;
        currentPlayer = activePlayers[currentIndex];

        currentState = GameState.WaitingForRoll;
        currentDiceValue = 0;

        // Play turn start sound
        LudoAudioManager.Instance?.PlayTurnStart();

        UpdateTurnDisplay();
        EnableCurrentPlayerDice();
        
        if (IsAIPlayer(currentPlayer))
        {
            ShowMessage($"{currentPlayer}'s turn! (AI is rolling...)");
            StartCoroutine(AIRollDice());
        }
        else
        {
            ShowMessage($"{currentPlayer}'s turn! Click your dice to roll!");
        }
    }

    private IEnumerator DelayedNextTurn()
    {
        yield return new WaitForSeconds(2f);
        NextTurn();
    }

    // === Helper Methods ===

    private List<LudoPlayerPiece> GetMovablePieces(PlayerColor color, int diceValue)
    {
        List<LudoPlayerPiece> movable = new List<LudoPlayerPiece>();
        LudoPlayerPiece[] pieces = GetPlayerPieces(color);

        foreach (LudoPlayerPiece piece in pieces)
        {
            if (piece != null && piece.CanMove(diceValue))
            {
                movable.Add(piece);
            }
        }

        return movable;
    }

    private LudoPlayerPiece[] GetPlayerPieces(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return yellowPieces;
            case PlayerColor.Green: return greenPieces;
            case PlayerColor.Red: return redPieces;
            case PlayerColor.Blue: return bluePieces;
            default: return yellowPieces;
        }
    }

    private LudoDiceController GetPlayerDice(PlayerColor color)
    {
        LudoDiceController dice = null;
        switch (color)
        {
            case PlayerColor.Yellow: dice = yellowDice; break;
            case PlayerColor.Green: dice = greenDice; break;
            case PlayerColor.Red: dice = redDice; break;
            case PlayerColor.Blue: dice = blueDice; break;
            default: dice = yellowDice; break;
        }
        
        return dice;
    }

    private void HighlightMovablePieces(List<LudoPlayerPiece> pieces)
    {
        foreach (LudoPlayerPiece piece in pieces)
        {
            piece.Highlight(true);
            piece.SetInteractable(true);
        }
    }

    private void ClearAllHighlights()
    {
        foreach (PlayerColor color in activePlayers)
        {
            LudoPlayerPiece[] pieces = GetPlayerPieces(color);
            foreach (LudoPlayerPiece piece in pieces)
            {
                if (piece != null)
                {
                    piece.Highlight(false);
                    piece.SetInteractable(false);
                }
            }
        }
    }

    private void EnableCurrentPlayerDice()
    {
        DisableAllDice();
        
        LudoDiceController dice = GetPlayerDice(currentPlayer);
        
        if (dice != null)
        {
            Debug.Log($"[Ludo] Enabling {currentPlayer} dice");
            dice.SetInteractable(true);
            dice.Highlight(true);
            dice.ShowDiceNumber(); // Make current player's dice number visible
        }
        else
        {
            Debug.LogError($"[Ludo] Could not find dice for {currentPlayer}!");
        }
    }

    private void DisableAllDice()
    {
        if (yellowDice != null) { yellowDice.SetInteractable(false); yellowDice.Highlight(false); }
        if (greenDice != null) { greenDice.SetInteractable(false); greenDice.Highlight(false); }
        if (redDice != null) { redDice.SetInteractable(false); redDice.Highlight(false); }
        if (blueDice != null) { blueDice.SetInteractable(false); blueDice.Highlight(false); }
    }
    
    private void HideAllDiceNumbers()
    {
        if (yellowDice != null) yellowDice.HideDiceNumber();
        if (greenDice != null) greenDice.HideDiceNumber();
        if (redDice != null) redDice.HideDiceNumber();
        if (blueDice != null) blueDice.HideDiceNumber();
    }

    private bool IsAIPlayer(PlayerColor color)
    {
        int index = (int)color;
        if (index >= 0 && index < playerTypes.Length)
        {
            return playerTypes[index] == PlayerType.AI;
        }
        return false;
    }

    // === AI Logic ===

    private IEnumerator AIRollDice()
    {
        yield return new WaitForSeconds(1f);
        
        LudoDiceController dice = GetPlayerDice(currentPlayer);
        if (dice != null)
        {
            dice.RollDice();
        }
    }

    private IEnumerator AISelectPiece(List<LudoPlayerPiece> movablePieces)
    {
        yield return new WaitForSeconds(1f);

        // Simple AI: prioritize capturing, then moving furthest piece
        LudoPlayerPiece bestPiece = AIChooseBestPiece(movablePieces);
        
        if (bestPiece != null)
        {
            MovePiece(bestPiece, currentDiceValue);
        }
    }

    private LudoPlayerPiece AIChooseBestPiece(List<LudoPlayerPiece> pieces)
    {
        // Priority 1: Pieces that can finish
        foreach (LudoPlayerPiece piece in pieces)
        {
            if (piece.isOnHomePath)
            {
                return piece;
            }
        }

        // Priority 2: Pieces in home base (if rolled 6)
        if (currentDiceValue == 6)
        {
            foreach (LudoPlayerPiece piece in pieces)
            {
                if (piece.isInHomeBase)
                {
                    return piece;
                }
            }
        }

        // Priority 3: Furthest piece
        LudoPlayerPiece furthest = pieces[0];
        foreach (LudoPlayerPiece piece in pieces)
        {
            if (piece.stepsFromStart > furthest.stepsFromStart)
            {
                furthest = piece;
            }
        }

        return furthest;
    }

    // === UI Updates ===

    private void UpdateTurnDisplay()
    {
        if (turnText != null)
        {
            turnText.text = $"{currentPlayer}'s Turn";
            turnText.color = GetColorForPlayer(currentPlayer);
        }
        
        // Always log to console for debugging
        Debug.Log($"[Ludo] {currentPlayer}'s Turn");
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
        
        // Always log to console for debugging
        Debug.Log($"[Ludo] {message}");
    }

    private Color GetColorForPlayer(PlayerColor color)
    {
        switch (color)
        {
            case PlayerColor.Yellow: return Color.yellow;
            case PlayerColor.Green: return Color.green;
            case PlayerColor.Red: return Color.red;
            case PlayerColor.Blue: return Color.blue;
            default: return Color.white;
        }
    }

    // === Public Configuration Methods ===

    public void SetNumberOfPlayers(int count)
    {
        numberOfPlayers = Mathf.Clamp(count, 2, 4);
    }

    public void SetPlayerType(int playerIndex, PlayerType type)
    {
        if (playerIndex >= 0 && playerIndex < playerTypes.Length)
        {
            playerTypes[playerIndex] = type;
        }
    }
}

public enum GameState
{
    Setup,
    WaitingForRoll,
    WaitingForMove,
    Moving,
    GameOver
}

public enum PlayerType
{
    Human,
    AI
}
