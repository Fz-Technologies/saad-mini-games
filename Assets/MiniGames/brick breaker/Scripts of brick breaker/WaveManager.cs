namespace MiniGame_BrickBreaker
{
    using UnityEngine;
    using System.Collections.Generic;

    public class WaveManager : MonoBehaviour
    {
        [Header("Brick Settings")]
        public GameObject brickPrefab;
        
        [Header("Manager References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private JuiceEffects juiceEffects;
    
    [Header("Grid Settings")]
    public int columns = 9;
    public int rows = 5;
    public float gridStartY = 6.5f;
    public float gridCenterX = 0f;
    
    // Brick sprite dimensions (147x104 pixels at 100 PPU = 1.47x1.04 units)
    private float brickWidth = 1.47f;
    private float brickHeight = 1.04f;
    private float brickPaddingX = 0.05f;
    private float brickPaddingY = 0.05f;
    
    // Play area boundaries (based on wall positions, with safety margin)
    private float playAreaMinX = -5.2f;
    private float playAreaMaxX = 5.2f;
    private float playAreaWidth = 10.4f;
    
    private GameObject brickContainer;
    public int totalBricksInWave = 0;
    
    public void SpawnWave(int waveNumber)
    {
        // Clear previous wave
        if (brickContainer != null)
        {
            Destroy(brickContainer);
        }
        
        brickContainer = new GameObject("BrickContainer");
        totalBricksInWave = 0;
        
        // Increase grid size progressively for higher waves (but keep within bounds)
        // With brick width 1.47 + padding 0.05 = 1.52 per brick, max ~6-7 columns fit
        if (waveNumber >= 10)
        {
            columns = 7;
            rows = 7;
        }
        else if (waveNumber >= 7)
        {
            columns = 7;
            rows = 6;
        }
        else if (waveNumber >= 5)
        {
            columns = 6;
            rows = 6;
        }
        else if (waveNumber >= 3)
        {
            columns = 6;
            rows = 5;
        }
        else
        {
            columns = 6;
            rows = 5;
        }
        
        // First 4 waves use fixed patterns, then random complex patterns
        if (waveNumber <= 4)
        {
            switch (waveNumber)
            {
                case 1:
                    GenerateSkullPattern(waveNumber);
                    break;
                case 2:
                    GenerateHeartPattern(waveNumber);
                    break;
                case 3:
                    GenerateSmileyPattern(waveNumber);
                    break;
                case 4:
                    GenerateStarPattern(waveNumber);
                    break;
            }
        }
        else
        {
            // Wave 5+: Generate random complex patterns
            GenerateRandomComplexPattern(waveNumber);
        }
    }
    
    // Pattern 1: Skull Shape (6 columns)
    void GenerateSkullPattern(int waveNumber)
    {
        // Skull pattern using a 2D array (1 = brick, 0 = empty)
        int[,] pattern = new int[,]
        {
            {0,1,1,1,1,0},
            {1,1,1,1,1,1},
            {1,0,1,1,0,1},
            {1,1,1,1,1,1},
            {1,0,1,1,0,1},
            {0,1,0,0,1,0}
        };
        
        for (int row = 0; row < pattern.GetLength(0); row++)
        {
            for (int col = 0; col < pattern.GetLength(1); col++)
            {
                if (pattern[row, col] == 1)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    // Pattern 2: Heart Shape (6 columns)
    void GenerateHeartPattern(int waveNumber)
    {
        int[,] pattern = new int[,]
        {
            {1,1,0,0,1,1},
            {1,1,1,1,1,1},
            {1,1,1,1,1,1},
            {0,1,1,1,1,0},
            {0,0,1,1,0,0},
            {0,0,0,0,0,0}
        };
        
        for (int row = 0; row < pattern.GetLength(0); row++)
        {
            for (int col = 0; col < pattern.GetLength(1); col++)
            {
                if (pattern[row, col] == 1)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    // Pattern 3: Smiley Face (6 columns)
    void GenerateSmileyPattern(int waveNumber)
    {
        int[,] pattern = new int[,]
        {
            {0,1,1,1,1,0},
            {1,1,1,1,1,1},
            {1,0,1,1,0,1},
            {1,1,1,1,1,1},
            {1,0,0,0,0,1},
            {0,1,1,1,1,0}
        };
        
        for (int row = 0; row < pattern.GetLength(0); row++)
        {
            for (int col = 0; col < pattern.GetLength(1); col++)
            {
                if (pattern[row, col] == 1)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    // Pattern 4: Star Shape (6 columns)
    void GenerateStarPattern(int waveNumber)
    {
        int[,] pattern = new int[,]
        {
            {0,0,1,1,0,0},
            {0,1,1,1,1,0},
            {1,1,1,1,1,1},
            {0,1,1,1,1,0},
            {0,1,0,0,1,0},
            {1,0,0,0,0,1}
        };
        
        for (int row = 0; row < pattern.GetLength(0); row++)
        {
            for (int col = 0; col < pattern.GetLength(1); col++)
            {
                if (pattern[row, col] == 1)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    BrickType DetermineBrickType(int waveNumber, int row, int col)
    {
        // Determine if this brick should be a DuplicateBall brick based on wave
        float duplicateChance = 0f;
        if (waveNumber == 1) duplicateChance = 0.5f;      // 50%
        else if (waveNumber == 2) duplicateChance = 0.4f; // 40%
        else if (waveNumber >= 3 && waveNumber <= 5) duplicateChance = 0.3f; // 30%
        else if (waveNumber >= 6 && waveNumber <= 8) duplicateChance = 0.2f; // 20%
        else if (waveNumber >= 9) duplicateChance = 0.15f; // 15% for very high waves
        
        // Random check for duplicate ball brick
        if (Random.value < duplicateChance)
        {
            return BrickType.DuplicateBall;
        }
        
        // Wave 1-2: Only Normal bricks (and DuplicateBall)
        if (waveNumber <= 2)
        {
            return BrickType.Normal;
        }
        
        // Wave 3-4: Normal + Medium
        if (waveNumber <= 4)
        {
            return (row % 2 == 0) ? BrickType.Normal : BrickType.Medium;
        }
        
        // Wave 5-6: Normal + Medium + Hard
        if (waveNumber <= 6)
        {
            if (row == 0) return BrickType.Hard;
            if (row % 2 == 0) return BrickType.Normal;
            return BrickType.Medium;
        }
        
        // Wave 7-9: Add Unbreakable bricks strategically
        if (waveNumber <= 9)
        {
            float rand = Random.value;
            if (rand < 0.05f) return BrickType.Unbreakable;
            if (rand < 0.15f) return BrickType.Hard;
            if (rand < 0.35f) return BrickType.Medium;
            return BrickType.Normal;
        }
        
        // Wave 10+: All types with increasing difficulty
        float difficultyMultiplier = Mathf.Min((waveNumber - 9) * 0.05f, 0.3f);
        float rand2 = Random.value;
        
        if (rand2 < 0.03f + difficultyMultiplier) return BrickType.Unbreakable;
        if (rand2 < 0.08f + difficultyMultiplier) return BrickType.Explosive;
        if (rand2 < 0.25f + difficultyMultiplier) return BrickType.Hard;
        if (rand2 < 0.50f) return BrickType.Medium;
        return BrickType.Normal;
    }
    
    void SpawnBrick(int row, int col, BrickType type)
    {
        // Calculate total width needed for all bricks with padding
        float totalWidth = (columns * brickWidth) + ((columns - 1) * brickPaddingX);
        
        // Calculate starting X position (centered)
        float startX = gridCenterX - (totalWidth / 2f) + (brickWidth / 2f);
        
        // Calculate X position for this brick
        float x = startX + (col * (brickWidth + brickPaddingX));
        
        // Calculate Y position for this brick
        float y = gridStartY - (row * (brickHeight + brickPaddingY));
        
        Vector3 position = new Vector3(x, y, 0f);
        
        // Instantiate brick
        GameObject brick = Instantiate(brickPrefab, position, Quaternion.identity, brickContainer.transform);
        brick.name = $"Brick_{type}_{row}_{col}";
        
        // Keep original sprite size - don't scale
        brick.transform.localScale = Vector3.one;
        
        // Initialize brick
        BrickController brickController = brick.GetComponent<BrickController>();
        if (brickController != null)
        {
            brickController.Initialize(type);
            brickController.SetReferences(gameManager, this, juiceEffects);
        }
        
        // Count breakable bricks only (not Unbreakable)
        if (type != BrickType.Unbreakable)
        {
            totalBricksInWave++;
        }
    }
    
        public void OnBreakableBrickDestroyed()
        {
            totalBricksInWave--;
            
            Debug.Log($"Brick destroyed! Remaining bricks: {totalBricksInWave}");
            
            if (totalBricksInWave <= 0)
            {
                Debug.Log("All bricks destroyed! Wave complete!");
                if (gameManager != null)
                {
                    gameManager.OnWaveComplete();
                }
                
                if (juiceEffects != null)
                {
                    juiceEffects.OnWaveComplete();
                }
            }
        }
    
    // Generate random complex patterns for wave 5+
    void GenerateRandomComplexPattern(int waveNumber)
    {
        int patternType = Random.Range(0, 8);
        
        switch (patternType)
        {
            case 0:
                GenerateRandomSpiral(waveNumber);
                break;
            case 1:
                GenerateRandomWaves(waveNumber);
                break;
            case 2:
                GenerateRandomPyramid(waveNumber);
                break;
            case 3:
                GenerateRandomMaze(waveNumber);
                break;
            case 4:
                GenerateRandomCross(waveNumber);
                break;
            case 5:
                GenerateRandomDensePacked(waveNumber);
                break;
            case 6:
                GenerateRandomLayered(waveNumber);
                break;
            case 7:
                GenerateRandomChaotic(waveNumber);
                break;
        }
    }
    
    void GenerateRandomSpiral(int waveNumber)
    {
        int centerRow = rows / 2;
        int centerCol = columns / 2;
        
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float angle = Mathf.Atan2(row - centerRow, col - centerCol);
                float distance = Mathf.Sqrt(Mathf.Pow(row - centerRow, 2) + Mathf.Pow(col - centerCol, 2));
                
                if ((angle + distance * 0.5f) % 1.5f < 0.8f && distance < rows / 2f + 2f)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomWaves(int waveNumber)
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float wave = Mathf.Sin(col * 0.5f + row * 0.3f);
                if (wave > -0.3f)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomPyramid(int waveNumber)
    {
        bool inverted = Random.value > 0.5f;
        
        for (int row = 0; row < rows; row++)
        {
            int actualRow = inverted ? (rows - 1 - row) : row;
            int bricksInRow = columns - actualRow * 2;
            int startCol = actualRow;
            
            if (bricksInRow > 0)
            {
                for (int i = 0; i < bricksInRow; i++)
                {
                    int col = startCol + i;
                    if (col >= 0 && col < columns)
                    {
                        BrickType type = DetermineBrickType(waveNumber, row, col);
                        SpawnBrick(row, col, type);
                    }
                }
            }
        }
    }
    
    void GenerateRandomMaze(int waveNumber)
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                bool isPath = (row % 3 == 0 || col % 3 == 0) && Random.value > 0.3f;
                if (!isPath)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomCross(int waveNumber)
    {
        int centerRow = rows / 2;
        int centerCol = columns / 2;
        int thickness = Random.Range(2, 4);
        
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                bool inVertical = Mathf.Abs(col - centerCol) < thickness;
                bool inHorizontal = Mathf.Abs(row - centerRow) < thickness;
                bool inDiagonal1 = Mathf.Abs((row - centerRow) - (col - centerCol)) < thickness;
                bool inDiagonal2 = Mathf.Abs((row - centerRow) + (col - centerCol)) < thickness;
                
                if (inVertical || inHorizontal || inDiagonal1 || inDiagonal2)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomDensePacked(int waveNumber)
    {
        float density = 0.7f + (waveNumber - 5) * 0.03f;
        density = Mathf.Min(density, 0.95f);
        
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                if (Random.value < density)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomLayered(int waveNumber)
    {
        for (int row = 0; row < rows; row++)
        {
            float rowDensity = 1f - (row / (float)rows) * 0.5f;
            
            for (int col = 0; col < columns; col++)
            {
                if (Random.value < rowDensity)
                {
                    BrickType type = DetermineBrickType(waveNumber, row, col);
                    SpawnBrick(row, col, type);
                }
            }
        }
    }
    
    void GenerateRandomChaotic(int waveNumber)
    {
        int clusters = Random.Range(3, 6);
        
        for (int i = 0; i < clusters; i++)
        {
            int clusterRow = Random.Range(0, rows);
            int clusterCol = Random.Range(0, columns);
            int clusterSize = Random.Range(3, 6);
            
            for (int row = clusterRow - clusterSize; row <= clusterRow + clusterSize; row++)
            {
                for (int col = clusterCol - clusterSize; col <= clusterCol + clusterSize; col++)
                {
                    if (row >= 0 && row < rows && col >= 0 && col < columns)
                    {
                        float distance = Mathf.Sqrt(Mathf.Pow(row - clusterRow, 2) + Mathf.Pow(col - clusterCol, 2));
                        if (distance < clusterSize && Random.value > 0.3f)
                        {
                            BrickType type = DetermineBrickType(waveNumber, row, col);
                            SpawnBrick(row, col, type);
                        }
                    }
                }
                }
            }
        }
    }
}
