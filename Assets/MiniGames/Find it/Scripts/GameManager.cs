using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace FindItGame
{
    public class GameManager : MonoBehaviour
{
    [Header("Plates")]
    public Transform topPlate;
    public Transform bottomPlate;
    
    [Header("Sprites")]
    public Sprite[] objectSprites;
    public Sprite redCrossSprite;
    public Sprite pointingHandSprite;
    
    [Header("UI")]
    public Text player1ScoreText;
    public Text player2ScoreText;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public GameObject mainMenuButton; // Reference to hide during panels
    
    [Header("Settings")]
    public int objectsPerPlate = 7;
    public int winningScore = 10;
    public bool useNativeSpriteSize = true;
    public float minObjectScale = 0.25f;
    public float maxObjectScale = 0.55f;
    public float minRadius = 2.5f;
    public float maxRadius = 3.5f;
    public float correctScaleMultiplier = 1.8f;
    public float wrongAnswerDelay = 0.8f;
    public float correctAnswerDelay = 1.5f;
    
    [Header("Sorting Layers")]
    public int backgroundSortingOrder = -10;
    public int plateSortingOrder = 250;
    public int objectSortingOrder = 260;
    public int playerSortingOrder = 5;
    public int effectSortingOrder = 270;
    public int uiSortingOrder = 300;
    
    [Header("Runtime Info (Read Only)")]
    public List<GameObject> topPlateObjects = new List<GameObject>();
    public List<GameObject> bottomPlateObjects = new List<GameObject>();
    public int matchingObjectIndex;
    public int player1Score = 0;
    public int player2Score = 0;
    public bool roundActive = true;
    
    [HideInInspector]
    public bool playingWithAI = false;
    private AIPlayer aiPlayer;
    
    [Header("Game Juice")]
    public GameJuice gameJuice;
    public bool enableGameJuice = true;
    public bool enableSpawnAnimations = true;
    public float spawnAnimationDelay = 0.05f;
    
    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        // Make sure main menu button is visible at start
        if (mainMenuButton != null)
            mainMenuButton.SetActive(true);
        
        // Load difficulty from PlayerPrefs (0=Easy, 1=Medium, 2=Hard)
        int difficulty = PlayerPrefs.GetInt("SelectedDifficulty", 1); // Default to Medium
        
        // Always enable AI
        playingWithAI = true;
        aiPlayer = FindObjectOfType<AIPlayer>();
        if (aiPlayer != null)
        {
            aiPlayer.enabled = true;
            aiPlayer.isActive = true;
            
            // Set AI difficulty based on player selection
            switch (difficulty)
            {
                case 0:
                    aiPlayer.SetDifficulty(AIPlayer.Difficulty.Easy);
                    break;
                case 1:
                    aiPlayer.SetDifficulty(AIPlayer.Difficulty.Normal);
                    break;
                case 2:
                    aiPlayer.SetDifficulty(AIPlayer.Difficulty.Hard);
                    break;
            }
        }
        
        // Find or create game juice
        if (gameJuice == null)
        {
            gameJuice = FindObjectOfType<GameJuice>();
            if (gameJuice == null && enableGameJuice)
            {
                GameObject juiceObj = new GameObject("GameJuice");
                gameJuice = juiceObj.AddComponent<GameJuice>();
                
                // Create particle manager
                GameObject particleObj = new GameObject("ParticleManager");
                ParticleManager particleManager = particleObj.AddComponent<ParticleManager>();
                
                // Force particle creation immediately (before Start is called)
                particleManager.CreateAllParticles();
                
                // Link particles to juice
                gameJuice.correctAnswerParticles = particleManager.correctParticles;
                gameJuice.wrongAnswerParticles = particleManager.wrongParticles;
            }
        }
        
        SpawnNewRound();
    }
    
    void SpawnNewRound()
    {
        ClearPlates();
        roundActive = true;
        
        // Select random sprites for this round
        List<int> availableIndices = Enumerable.Range(0, objectSprites.Length).ToList();
        List<int> topIndices = new List<int>();
        List<int> bottomIndices = new List<int>();
        
        // Pick objects for top plate
        for (int i = 0; i < objectsPerPlate && availableIndices.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableIndices.Count);
            topIndices.Add(availableIndices[randomIndex]);
            availableIndices.RemoveAt(randomIndex);
        }
        
        // Pick objects for bottom plate (excluding top plate objects)
        for (int i = 0; i < objectsPerPlate - 1 && availableIndices.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableIndices.Count);
            bottomIndices.Add(availableIndices[randomIndex]);
            availableIndices.RemoveAt(randomIndex);
        }
        
        // Add one matching object
        matchingObjectIndex = topIndices[Random.Range(0, topIndices.Count)];
        bottomIndices.Add(matchingObjectIndex);
        
        // Spawn objects on plates
        SpawnObjectsOnPlate(topPlate, topIndices, topPlateObjects, "TopObject");
        SpawnObjectsOnPlate(bottomPlate, bottomIndices, bottomPlateObjects, "BottomObject");
        
        UpdateScoreUI();
        
        // Trigger AI to start thinking if playing with bot
        if (playingWithAI && aiPlayer != null)
        {
            aiPlayer.StartThinking();
        }
    }
    
    void SpawnObjectsOnPlate(Transform plate, List<int> spriteIndices, List<GameObject> objectList, string namePrefix)
    {
        for (int i = 0; i < spriteIndices.Count; i++)
        {
            // Random radius for more spacing variation
            float radius = Random.Range(minRadius, maxRadius);
            float angle = (360f / spriteIndices.Count) * i * Mathf.Deg2Rad;
            
            // Add random offset for more natural spacing
            float angleOffset = Random.Range(-15f, 15f) * Mathf.Deg2Rad;
            angle += angleOffset;
            
            Vector3 position = plate.position + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
            
            GameObject obj = new GameObject(namePrefix + "_" + spriteIndices[i]);
            obj.transform.position = position;
            obj.transform.parent = plate;
            
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = objectSprites[spriteIndices[i]];
            sr.sortingOrder = objectSortingOrder;
            
            // Determine target scale
            Vector3 targetScale;
            if (useNativeSpriteSize)
            {
                targetScale = Vector3.one;
            }
            else
            {
                float randomScale = Random.Range(minObjectScale, maxObjectScale);
                targetScale = Vector3.one * randomScale;
            }
            
            // Apply spawn animation or set scale directly
            if (enableSpawnAnimations && gameJuice != null)
            {
                float delay = i * spawnAnimationDelay;
                StartCoroutine(gameJuice.AnimateObjectSpawn(obj, targetScale, delay));
            }
            else
            {
                obj.transform.localScale = targetScale;
            }
            
            CircleCollider2D collider = obj.AddComponent<CircleCollider2D>();
            collider.radius = 1.2f;
            
            ObjectIdentifier identifier = obj.AddComponent<ObjectIdentifier>();
            identifier.spriteIndex = spriteIndices[i];
            identifier.isMatchingObject = (spriteIndices[i] == matchingObjectIndex);
            
            objectList.Add(obj);
        }
    }
    
    void ClearPlates()
    {
        foreach (GameObject obj in topPlateObjects)
            Destroy(obj);
        foreach (GameObject obj in bottomPlateObjects)
            Destroy(obj);
        
        topPlateObjects.Clear();
        bottomPlateObjects.Clear();
    }
    
    public void OnObjectTouched(bool isPlayer1, int spriteIndex, GameObject clickedObject)
    {
        if (!roundActive) return;
        
        if (spriteIndex == matchingObjectIndex)
        {
            // CORRECT ANSWER
            roundActive = false;
            
            if (isPlayer1)
            {
                player1Score++;
                Debug.Log("Player 1 (Red) scored!");
            }
            else
            {
                player2Score++;
                Debug.Log("Player 2 (Blue) scored!");
            }
            
            // Play correct answer juice
            if (enableGameJuice && gameJuice != null)
            {
                gameJuice.PlayCorrectAnswerEffect(clickedObject.transform.position);
            }
            
            // Make both matching objects bigger
            StartCoroutine(ShowCorrectAnswer());
            
            UpdateScoreUI();
            
            if (player1Score >= winningScore || player2Score >= winningScore)
            {
                Invoke("EndGame", correctAnswerDelay);
            }
            else
            {
                Invoke("SpawnNewRound", correctAnswerDelay);
            }
        }
        else
        {
            // WRONG ANSWER - Show red cross and give point to opponent
            roundActive = false;
            
            if (isPlayer1)
            {
                player2Score++;
                Debug.Log("Player 1 (Red) got it wrong! Player 2 (Blue) scores!");
            }
            else
            {
                player1Score++;
                Debug.Log("Player 2 (Blue) got it wrong! Player 1 (Red) scores!");
            }
            
            // Play wrong answer juice
            if (enableGameJuice && gameJuice != null)
            {
                gameJuice.PlayWrongAnswerEffect(clickedObject.transform.position);
            }
            
            // Show red cross on wrong object
            StartCoroutine(ShowWrongAnswer(clickedObject));
            
            UpdateScoreUI();
            
            if (player1Score >= winningScore || player2Score >= winningScore)
            {
                Invoke("EndGame", wrongAnswerDelay);
            }
            else
            {
                Invoke("SpawnNewRound", wrongAnswerDelay);
            }
        }
    }
    
    IEnumerator ShowCorrectAnswer()
    {
        // Find and scale up both matching objects
        foreach (GameObject obj in topPlateObjects)
        {
            ObjectIdentifier id = obj.GetComponent<ObjectIdentifier>();
            if (id != null && id.isMatchingObject)
            {
                Vector3 originalScale = obj.transform.localScale;
                obj.transform.localScale = originalScale * correctScaleMultiplier;
            }
        }
        
        foreach (GameObject obj in bottomPlateObjects)
        {
            ObjectIdentifier id = obj.GetComponent<ObjectIdentifier>();
            if (id != null && id.isMatchingObject)
            {
                Vector3 originalScale = obj.transform.localScale;
                obj.transform.localScale = originalScale * correctScaleMultiplier;
            }
        }
        
        yield return null;
    }
    
    IEnumerator ShowWrongAnswer(GameObject wrongObject)
    {
        if (wrongObject == null) yield break;
        
        // Create red cross
        GameObject cross = new GameObject("RedCross");
        cross.transform.position = wrongObject.transform.position;
        cross.transform.localScale = wrongObject.transform.localScale * 1.5f;
        
        SpriteRenderer sr = cross.AddComponent<SpriteRenderer>();
        sr.sprite = redCrossSprite;
        sr.sortingOrder = effectSortingOrder;
        
        // Wait then destroy
        yield return new WaitForSeconds(wrongAnswerDelay);
        Destroy(cross);
    }
    
    void UpdateScoreUI()
    {
        if (player1ScoreText != null)
        {
            player1ScoreText.text = player1Score.ToString();
        }
        if (player2ScoreText != null)
        {
            player2ScoreText.text = player2Score.ToString();
        }
    }
    
    void EndGame()
    {
        // Play win effect
        if (enableGameJuice && gameJuice != null)
        {
            gameJuice.PlayWinEffect(Vector3.zero);
        }
        
        // Hide plates when panel appears
        if (topPlate != null)
            topPlate.gameObject.SetActive(false);
        if (bottomPlate != null)
            bottomPlate.gameObject.SetActive(false);
        
        // Hide main menu button when panel appears
        if (mainMenuButton != null)
            mainMenuButton.SetActive(false);
        
        // Player wins if AI (player2) loses, player loses if AI wins
        if (player1Score >= winningScore)
        {
            // Player won (AI lost)
            if (winPanel != null)
                winPanel.SetActive(true);
        }
        else
        {
            // AI won (Player lost)
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }
    }
    
    public void RestartGame()
    {
        player1Score = 0;
        player2Score = 0;
        
        if (winPanel != null)
            winPanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        
        // Show main menu button again when game restarts
        if (mainMenuButton != null)
            mainMenuButton.SetActive(true);
        
        // Show plates again when game restarts
        if (topPlate != null)
            topPlate.gameObject.SetActive(true);
        if (bottomPlate != null)
            bottomPlate.gameObject.SetActive(true);
        
        SpawnNewRound();
    }
    }
}
