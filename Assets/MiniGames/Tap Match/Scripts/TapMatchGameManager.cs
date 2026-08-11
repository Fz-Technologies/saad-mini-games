using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TapMatch
{
    public class TapMatchGameManager : MonoBehaviour
    {
        public static TapMatchGameManager Instance;
        
        [Header("Fruit Sprites")]
        public Sprite[] fruitSprites;
        public string[] fruitNames = new string[]
        {
            "Apples", "Avacados", "Bananas", "BlueBerries", "Coconuts",
            "Dragon Fruits", "Grappes", "Green Apples", "Kiwis", "Lemons",
            "Limes", "Mangoes", "Oranges", "Piece of Watermelon", "Pineapples",
            "pomegranates", "Strawberries", "Watermelons"
        };
        
        [Header("Game Settings")]
        public float gameTime = 600f;
        public int scorePerMatch = 10;
        public int currentLevel = 1;
        
        [Header("Board Settings")]
        public Transform boardContainer;
        public GameObject tilePrefab;
        public float tileSpacing = 150f;
        public Vector2 boardCenter = new Vector2(0, 200f);
        
        [Header("Level Configurations")]
        public int[] fruitsPerLevel = new int[] { 3, 4, 4, 5, 5, 6, 6, 7 };
        public int[] tilesPerLevel = new int[] { 9, 12, 15, 18, 21, 24, 27, 30 };
        
        [Header("UI Panels")]
        public GameObject levelCompletePanel;
        public GameObject gameOverPanel;
        
        [Header("UI References")]
        public Text scoreText;
        public Text timerText;
        public Button undoButton;
        public Button hintButton;
        public Button shuffleButton;
        
        [Header("Managers")]
        public TapMatchTrayManager trayManager;
        
        private int currentScore = 0;
        private float timeRemaining;
        private bool gameOver = false;
        private List<TapMatchTile> allTiles = new List<TapMatchTile>();
        
        void Awake()
        {
            Instance = this;
        }
        
        void Start()
        {
            if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            
            timeRemaining = gameTime;
            GenerateBoard();
            UpdateUI();
        }
        
        void Update()
        {
            if (gameOver) return;
            
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                OnTimeUp();
            }
            
            UpdateUI();
        }
        
        void GenerateBoard()
        {
            foreach (var tile in allTiles)
            {
                if (tile != null)
                    Destroy(tile.gameObject);
            }
            allTiles.Clear();
            
            int levelIndex = Mathf.Clamp(currentLevel - 1, 0, fruitsPerLevel.Length - 1);
            int numFruits = fruitsPerLevel[levelIndex];
            int numTiles = tilesPerLevel[levelIndex];
            numTiles = (numTiles / 3) * 3;
            
            List<Vector3> positions = GenerateTilePositions(numTiles);
            
            Dictionary<int, List<int>> layerToIndices = new Dictionary<int, List<int>>();
            for (int i = 0; i < positions.Count; i++)
            {
                int layer = tilePositionData[i].layer;
                if (!layerToIndices.ContainsKey(layer))
                {
                    layerToIndices[layer] = new List<int>();
                }
                layerToIndices[layer].Add(i);
            }
            
            List<int> fruitIndices = new List<int>();
            int numSets = numTiles / 3;
            
            List<int> availableFruits = new List<int>();
            for (int i = 0; i < numFruits; i++)
            {
                availableFruits.Add(i % fruitSprites.Length);
            }
            
            ShuffleList(availableFruits);
            
            List<int> setAssignments = new List<int>();
            for (int set = 0; set < numSets; set++)
            {
                setAssignments.Add(availableFruits[set % availableFruits.Count]);
            }
            
            var sortedLayers = layerToIndices.Keys.OrderByDescending(k => k).ToList();
            
            int setIndex = 0;
            foreach (var layer in sortedLayers)
            {
                var indices = layerToIndices[layer];
                int setsThisLayer = indices.Count / 3;
                
                for (int s = 0; s < setsThisLayer && setIndex < numSets; s++)
                {
                    int fruitType = setAssignments[setIndex];
                    for (int t = 0; t < 3; t++)
                    {
                        int indexInLayer = s * 3 + t;
                        if (indexInLayer < indices.Count)
                        {
                            fruitIndices.Add(fruitType);
                        }
                    }
                    setIndex++;
                }
                
                int remainingTiles = indices.Count % 3;
                for (int r = 0; r < remainingTiles && setIndex < numSets; r++)
                {
                    fruitIndices.Add(setAssignments[setIndex % numSets]);
                }
            }
            
            while (fruitIndices.Count < numTiles)
            {
                fruitIndices.Add(setAssignments[0]);
            }
            
            ShuffleList(fruitIndices);
            
            for (int i = 0; i < positions.Count; i++)
            {
                int fruitIndex = fruitIndices[i];
                CreateTile(fruitSprites[fruitIndex], fruitNames[fruitIndex], positions[i], i);
            }
            
            allTiles.Sort((a, b) => a.layer.CompareTo(b.layer));
            for (int i = 0; i < allTiles.Count; i++)
            {
                allTiles[i].transform.SetSiblingIndex(i);
            }
            
            UpdateTileAccessibility();
        }
        
        List<Vector3> GenerateTilePositions(int count)
        {
            List<Vector3> positions = new List<Vector3>();
            List<(int layer, int row, int col)> positionData = new List<(int, int, int)>();
            
            int numLayers = Mathf.Clamp(Mathf.CeilToInt(count / 8f), 3, 5);
            int tilesPlaced = 0;
            
            for (int layer = numLayers - 1; layer >= 0; layer--)
            {
                int gridSize;
                if (numLayers == 3)
                    gridSize = 3 + (numLayers - 1 - layer);
                else if (numLayers == 4)
                    gridSize = 2 + (numLayers - 1 - layer);
                else
                    gridSize = 2 + (numLayers - 1 - layer);
                
                int tilesRemaining = count - tilesPlaced;
                int tilesForThisLayer;
                
                if (layer == 0)
                {
                    tilesForThisLayer = tilesRemaining;
                }
                else
                {
                    float layerRatio = 0.15f + (0.1f * (numLayers - layer));
                    tilesForThisLayer = Mathf.Min(
                        Mathf.CeilToInt(tilesRemaining * layerRatio),
                        gridSize * gridSize
                    );
                    tilesForThisLayer = Mathf.Max(3, tilesForThisLayer);
                    tilesForThisLayer = (tilesForThisLayer / 3) * 3;
                }
                
                List<(int r, int c)> gridPositions = new List<(int, int)>();
                int center = gridSize / 2;
                
                for (int r = 0; r < gridSize; r++)
                {
                    for (int c = 0; c < gridSize; c++)
                    {
                        int distFromCenter = Mathf.Abs(r - center) + Mathf.Abs(c - center);
                        if (distFromCenter <= gridSize / 2 + 1)
                        {
                            gridPositions.Add((r, c));
                        }
                    }
                }
                
                ShuffleList(gridPositions);
                
                float layerXOffset = layer * 40f;
                float layerYOffset = layer * 40f;
                float gridOffset = (gridSize - 1) * tileSpacing / 2f;
                
                for (int i = 0; i < tilesForThisLayer && tilesPlaced < count && i < gridPositions.Count; i++)
                {
                    var (row, col) = gridPositions[i];
                    Vector3 pos = new Vector3(
                        boardCenter.x + (col * tileSpacing - gridOffset + layerXOffset),
                        boardCenter.y + (-row * tileSpacing + gridOffset - layerYOffset),
                        0
                    );
                    positions.Add(pos);
                    positionData.Add((layer, row, col));
                    tilesPlaced++;
                }
            }
            
            tilePositionData = positionData;
            return positions;
        }
        
        private List<(int layer, int row, int col)> tilePositionData = new List<(int, int, int)>();
        
        void CreateTile(Sprite sprite, string name, Vector3 position, int index)
        {
            GameObject tileObj = Instantiate(tilePrefab, boardContainer);
            tileObj.transform.localPosition = position;
            tileObj.name = $"Tile_{name}_{index}";
            
            int layer = index < tilePositionData.Count ? tilePositionData[index].layer : 0;
            int row = index < tilePositionData.Count ? tilePositionData[index].row : 0;
            int col = index < tilePositionData.Count ? tilePositionData[index].col : 0;
            
            TapMatchTile tile = tileObj.GetComponent<TapMatchTile>();
            if (tile != null)
            {
                tile.Initialize(sprite, name, layer, row, col);
                allTiles.Add(tile);
            }
        }
        
        void ShuffleList<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                T temp = list[i];
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }
        
        public void OnTileClicked(TapMatchTile tile)
        {
            if (gameOver) return;
            
            bool added = trayManager.AddTileToTray(tile);
            
            if (added)
            {
                allTiles.Remove(tile);
                UpdateTileAccessibility();
                
                if (allTiles.Count == 0)
                {
                    OnLevelComplete();
                }
            }
        }
        
        void UpdateTileAccessibility()
        {
            foreach (var tile in allTiles)
            {
                tile.isAccessible = CheckIfTileAccessible(tile);
                tile.UpdateVisuals();
            }
        }
        
        bool CheckIfTileAccessible(TapMatchTile tile)
        {
            foreach (var other in allTiles)
            {
                if (other == tile) continue;
                
                if (other.layer > tile.layer)
                {
                    int tileIndex = allTiles.IndexOf(tile);
                    int otherIndex = allTiles.IndexOf(other);
                    
                    if (tileIndex >= 0 && tileIndex < tilePositionData.Count &&
                        otherIndex >= 0 && otherIndex < tilePositionData.Count)
                    {
                        var tileData = tilePositionData[tileIndex];
                        var otherData = tilePositionData[otherIndex];
                        
                        int rowDiff = Mathf.Abs(tileData.row - otherData.row);
                        int colDiff = Mathf.Abs(tileData.col - otherData.col);
                        
                        if (rowDiff == 0 && colDiff == 0)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        
        public void AddScore(int amount)
        {
            currentScore += amount * scorePerMatch;
            UpdateUI();
        }
        
        void UpdateUI()
        {
            if (scoreText != null)
            {
                scoreText.text = currentScore.ToString();
            }
            
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(timeRemaining / 60);
                int seconds = Mathf.FloorToInt(timeRemaining % 60);
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
        
        public void OnTrayFull()
        {
            if (gameOver) return;
            gameOver = true;
            StartCoroutine(ShowGameOverPanelCoroutine());
        }
        
        void OnTimeUp()
        {
            if (gameOver) return;
            gameOver = true;
            StartCoroutine(ShowGameOverPanelCoroutine());
        }
        
        IEnumerator ShowGameOverPanelCoroutine()
        {
            yield return new WaitForSeconds(1f);
            
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayGameOver();
            }
            
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }
        
        void OnLevelComplete()
        {
            if (gameOver) return;
            gameOver = true;
            StartCoroutine(ShowLevelCompletePanelCoroutine());
        }
        
        IEnumerator ShowLevelCompletePanelCoroutine()
        {
            yield return new WaitForSeconds(1f);
            
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayLevelComplete();
            }
            
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
            }
        }
        
        public void OnNextLevelClicked()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(
                    () => { LoadNextLevel(); },
                    () => { LoadNextLevel(); }
                );
            }
            else
            {
                LoadNextLevel();
            }
        }
        
        void LoadNextLevel()
        {
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(false);
            }
            
            currentLevel++;
            gameOver = false;
            timeRemaining = gameTime;
            
            trayManager.ClearTray();
            GenerateBoard();
        }
        
        public void OnRetryClicked()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(
                    () => { RestartLevel(); },
                    () => { RestartLevel(); }
                );
            }
            else
            {
                RestartLevel();
            }
        }
        
        void RestartLevel()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
            
            gameOver = false;
            timeRemaining = gameTime;
            currentScore = 0;
            
            trayManager.ClearTray();
            GenerateBoard();
            UpdateUI();
        }
        
        public void OnUndoClicked()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(() => { PerformUndo(); }, () => { });
            }
            else
            {
                PerformUndo();
            }
        }
        
        void PerformUndo()
        {
            if (trayManager.GetTileCount() == 0) return;
            
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayUndoPowerup();
            }
            
            TapMatchTile lastTile = trayManager.RemoveLastTile();
            if (lastTile != null)
            {
                lastTile.RestoreOriginalPosition();
                allTiles.Add(lastTile);
                UpdateTileAccessibility();
            }
        }
        
        public void OnHintClicked()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(() => { PerformHint(); }, () => { });
            }
            else
            {
                PerformHint();
            }
        }
        
        void PerformHint()
        {
            if (TapMatchAudioManager.Instance != null)
            {
                TapMatchAudioManager.Instance.PlayHintPowerup();
            }
            
            var accessibleTiles = allTiles.FindAll(t => t.isAccessible);
            var groups = accessibleTiles.GroupBy(t => t.fruitName);
            
            foreach (var group in groups)
            {
                if (group.Count() >= 3)
                {
                    var tilesToMove = group.Take(3).ToList();
                    int maxLayer = allTiles.Max(t => t.layer);
                    
                    for (int i = 0; i < tilesToMove.Count; i++)
                    {
                        var tile = tilesToMove[i];
                        tile.layer = maxLayer + 1;
                        
                        Vector3 newPos = new Vector3((i - 1) * 150f, 0, 0);
                        RectTransform rectTransform = tile.GetComponent<RectTransform>();
                        if (rectTransform != null)
                        {
                            rectTransform.anchoredPosition = new Vector2(newPos.x, newPos.y);
                        }
                        
                        tile.transform.SetAsLastSibling();
                        tile.isAccessible = true;
                        StartCoroutine(HighlightTileCoroutine(tile));
                    }
                    
                    UpdateTileAccessibility();
                    return;
                }
            }
        }
        
        IEnumerator HighlightTileCoroutine(TapMatchTile tile)
        {
            for (int i = 0; i < 3; i++)
            {
                if (tile.tileImage != null) tile.tileImage.color = Color.yellow;
                yield return new WaitForSeconds(0.3f);
                if (tile.tileImage != null) tile.tileImage.color = Color.white;
                yield return new WaitForSeconds(0.3f);
            }
        }
        
        public void OnShuffleClicked()
        {
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(() => { PerformShuffle(); }, () => { });
            }
            else
            {
                PerformShuffle();
            }
        }
        
        void PerformShuffle()
        {
            var accessibleTiles = allTiles.FindAll(t => t.isAccessible);
            if (accessibleTiles.Count < 2) return;
            
            List<(Sprite sprite, string name)> fruitData = new List<(Sprite, string)>();
            foreach (var tile in accessibleTiles)
            {
                fruitData.Add((tile.fruitSprite, tile.fruitName));
            }
            
            for (int i = fruitData.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                var temp = fruitData[i];
                fruitData[i] = fruitData[randomIndex];
                fruitData[randomIndex] = temp;
            }
            
            for (int i = 0; i < accessibleTiles.Count; i++)
            {
                accessibleTiles[i].fruitSprite = fruitData[i].sprite;
                accessibleTiles[i].fruitName = fruitData[i].name;
                if (accessibleTiles[i].tileImage != null)
                {
                    accessibleTiles[i].tileImage.sprite = fruitData[i].sprite;
                }
            }
        }
    }
}
