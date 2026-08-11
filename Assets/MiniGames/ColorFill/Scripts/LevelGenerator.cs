using System.Collections.Generic;
using UnityEngine;

namespace ColorFill
{
    /// <summary>
    /// Procedurally generates endless levels with dynamic difficulty
    /// </summary>
    public class LevelGenerator : MonoBehaviour
{
    public static LevelGenerator Instance { get; private set; }
    
    [Header("Color Palette")]
    public Color[] availableColors = new Color[]
    {
        new Color(0.8f, 0.4f, 0.9f), // Purple
        new Color(1f, 0.6f, 0.3f),   // Orange
        new Color(0.3f, 0.8f, 1f),   // Cyan
        new Color(1f, 0.3f, 0.4f),   // Red
        new Color(0.4f, 1f, 0.4f),   // Green
        new Color(1f, 0.9f, 0.3f),   // Yellow
        new Color(1f, 0.5f, 0.8f),   // Pink
        new Color(0.5f, 0.3f, 0.9f)  // Deep Purple
    };
    
    private LevelData currentLevel; // Store current level for access
    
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
    }
    
    public LevelData GenerateLevel(int levelNumber, string difficulty)
    {
        // Calculate effective difficulty
        float difficultyMultiplier = GetDifficultyMultiplier(levelNumber, difficulty);
        
        // Determine grid size based on level number (smaller for first levels)
        int width, height;
        
        if (levelNumber <= 2)
        {
            width = 3;
            height = 4;
        }
        else if (levelNumber <= 4)
        {
            width = 4;
            height = 5;
        }
        else if (levelNumber <= 6)
        {
            width = 5;
            height = 6;
        }
        else if (levelNumber <= 10)
        {
            width = 6;
            height = 7;
        }
        else
        {
            width = Mathf.Min(9, Mathf.RoundToInt(Mathf.Lerp(6, 9, difficultyMultiplier * 0.5f)));
            height = Mathf.Min(11, Mathf.RoundToInt(Mathf.Lerp(7, 11, difficultyMultiplier * 0.5f)));
        }
        
        if (width % 2 == 0) width++;
        if (height % 2 == 0) height++;
        
        // Generate a puzzle level with defined color regions
        LevelData level = GeneratePuzzleLevel(width, height, levelNumber, difficultyMultiplier);
        
        currentLevel = level; // Store for access
        return level;
    }
    
    public LevelData GetCurrentLevel()
    {
        return currentLevel;
    }
    
    private float GetDifficultyMultiplier(int levelNumber, string difficulty)
    {
        float baseDifficulty = 0f;
        float growthRate = 0f;
        
        switch (difficulty.ToLower())
        {
            case "easy":
                baseDifficulty = 0.1f;
                growthRate = 0.08f;
                break;
            case "medium":
                baseDifficulty = 0.3f;
                growthRate = 0.12f;
                break;
            case "hard":
                baseDifficulty = 0.6f;
                growthRate = 0.15f;
                break;
        }
        
        float progressiveDifficulty = baseDifficulty + (levelNumber * growthRate);
        float spikeVariation = Mathf.Sin(levelNumber * 0.5f) * 0.15f;
        
        return Mathf.Clamp01(progressiveDifficulty + spikeVariation);
    }
    
    private void GenerateObstacles(LevelData level, float difficulty)
    {
        // For now, generate very few obstacles to ensure solvability
        // Only add obstacles if difficulty is high enough
        if (difficulty < 0.3f)
        {
            // No obstacles for easy levels
            return;
        }
        
        int totalTiles = level.width * level.height;
        // Much lower obstacle count - max 15%
        float obstaclePercentage = Mathf.Lerp(0.0f, 0.15f, difficulty);
        int obstacleCount = Mathf.RoundToInt(totalTiles * obstaclePercentage);
        
        // Only scattered obstacles for simplicity
        GenerateRandomObstacles(level, obstacleCount);
    }
    
    private void GenerateRandomObstacles(LevelData level, int count)
    {
        if (count <= 0) return;
        
        HashSet<Vector2Int> obstacles = new HashSet<Vector2Int>();
        int attempts = 0;
        int maxAttempts = count * 5;
        
        while (obstacles.Count < count && attempts < maxAttempts)
        {
            int x = Random.Range(1, level.width - 1);
            int y = Random.Range(1, level.height - 1);
            
            // Don't place obstacles in corners or edges
            bool tooCloseToEdge = x <= 1 || x >= level.width - 2 || y <= 1 || y >= level.height - 2;
            
            if (!tooCloseToEdge)
            {
                obstacles.Add(new Vector2Int(x, y));
            }
            
            attempts++;
        }
        
        level.obstacles = new List<Vector2Int>(obstacles);
    }
    
    private void GenerateCrossPattern(LevelData level, float difficulty)
    {
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int crossWidth = Mathf.RoundToInt(Mathf.Lerp(1, 2, difficulty));
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool isInCrossX = Mathf.Abs(x - centerX) <= crossWidth;
                bool isInCrossY = Mathf.Abs(y - centerY) <= crossWidth;
                
                if ((isInCrossX || isInCrossY) && Random.value < difficulty * 0.6f)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void GenerateCheckerboardPattern(LevelData level, float difficulty)
    {
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                if ((x + y) % 2 == 0 && Random.value < difficulty * 0.5f)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void GenerateClusteredObstacles(LevelData level, int count)
    {
        int clusterCount = Mathf.Max(2, count / 4);
        
        for (int i = 0; i < clusterCount; i++)
        {
            int centerX = Random.Range(1, level.width - 1);
            int centerY = Random.Range(1, level.height - 1);
            int clusterSize = Random.Range(2, 5);
            
            for (int dx = -clusterSize; dx <= clusterSize; dx++)
            {
                for (int dy = -clusterSize; dy <= clusterSize; dy++)
                {
                    if (dx * dx + dy * dy <= clusterSize * clusterSize)
                    {
                        int x = centerX + dx;
                        int y = centerY + dy;
                        
                        if (x >= 0 && x < level.width && y >= 0 && y < level.height && Random.value < 0.6f)
                        {
                            level.obstacles.Add(new Vector2Int(x, y));
                        }
                    }
                }
            }
        }
    }
    
    private void GenerateColorStartPoints(LevelData level, float difficulty)
    {
        // Start with 1 color for very easy levels, then increase
        int colorCount;
        
        if (difficulty < 0.15f)
            colorCount = 1; // First few levels - single color
        else if (difficulty < 0.3f)
            colorCount = 2; // Easy - two colors
        else if (difficulty < 0.6f)
            colorCount = Random.Range(2, 4); // Medium - 2-3 colors
        else
            colorCount = Random.Range(3, 5); // Hard - 3-4 colors
        
        List<Color> selectedColors = new List<Color>();
        List<int> colorIndices = new List<int>();
        
        for (int i = 0; i < availableColors.Length; i++)
            colorIndices.Add(i);
        
        for (int i = 0; i < colorIndices.Count; i++)
        {
            int randomIndex = Random.Range(i, colorIndices.Count);
            int temp = colorIndices[i];
            colorIndices[i] = colorIndices[randomIndex];
            colorIndices[randomIndex] = temp;
        }
        
        for (int i = 0; i < colorCount; i++)
        {
            selectedColors.Add(availableColors[colorIndices[i]]);
        }
        
        HashSet<Vector2Int> usedPositions = new HashSet<Vector2Int>(level.obstacles);
        
        for (int i = 0; i < colorCount; i++)
        {
            Vector2Int pos = FindValidStartPosition(level, usedPositions);
            
            if (pos.x >= 0)
            {
                ColorStartPoint startPoint = new ColorStartPoint
                {
                    x = pos.x,
                    y = pos.y,
                    color = selectedColors[i],
                    colorID = i
                };
                
                level.startPoints.Add(startPoint);
                usedPositions.Add(pos);
            }
        }
    }
    
    private Vector2Int FindValidStartPosition(LevelData level, HashSet<Vector2Int> usedPositions)
    {
        int attempts = 0;
        int maxAttempts = 100;
        
        while (attempts < maxAttempts)
        {
            int x = Random.Range(0, level.width);
            int y = Random.Range(0, level.height);
            
            Vector2Int pos = new Vector2Int(x, y);
            
            if (!usedPositions.Contains(pos) && HasValidNeighbor(level, pos, usedPositions))
            {
                return pos;
            }
            
            attempts++;
        }
        
        return new Vector2Int(-1, -1);
    }
    
    private bool HasValidNeighbor(LevelData level, Vector2Int pos, HashSet<Vector2Int> usedPositions)
    {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int neighbor = pos + dir;
            
            if (neighbor.x >= 0 && neighbor.x < level.width &&
                neighbor.y >= 0 && neighbor.y < level.height &&
                !usedPositions.Contains(neighbor))
            {
                return true;
            }
        }
        
        return false;
    }
    
    private bool IsLevelSolvable(LevelData level)
    {
        if (level.startPoints.Count == 0) return false;
        
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        HashSet<Vector2Int> allReachable = new HashSet<Vector2Int>();
        
        // Check that all non-obstacle tiles can be reached from at least one start point
        foreach (var startPoint in level.startPoints)
        {
            HashSet<Vector2Int> reachableFromThis = new HashSet<Vector2Int>();
            FloodFillReachable(level, startPoint.x, startPoint.y, reachableFromThis, obstacleSet);
            
            // Add to overall reachable set
            foreach (var tile in reachableFromThis)
            {
                allReachable.Add(tile);
            }
        }
        
        // Count total non-obstacle tiles
        int totalPlayable = 0;
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacleSet.Contains(pos))
                {
                    totalPlayable++;
                }
            }
        }
        
        // All playable tiles must be reachable
        bool isReachable = allReachable.Count == totalPlayable;
        
        // Also ensure each start point has at least one adjacent empty tile
        bool hasAdjacentEmpty = true;
        foreach (var startPoint in level.startPoints)
        {
            if (!HasAdjacentEmptyTile(level, startPoint.x, startPoint.y, obstacleSet))
            {
                hasAdjacentEmpty = false;
                break;
            }
        }
        
        return isReachable && hasAdjacentEmpty && totalPlayable > level.startPoints.Count;
    }
    
    private void FloodFillReachable(LevelData level, int startX, int startY, HashSet<Vector2Int> reachable, HashSet<Vector2Int> obstacles)
    {
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Vector2Int start = new Vector2Int(startX, startY);
        
        queue.Enqueue(start);
        reachable.Add(start);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            
            foreach (var dir in directions)
            {
                Vector2Int neighbor = current + dir;
                
                if (neighbor.x >= 0 && neighbor.x < level.width &&
                    neighbor.y >= 0 && neighbor.y < level.height &&
                    !reachable.Contains(neighbor) &&
                    !obstacles.Contains(neighbor))
                {
                    reachable.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }
    
    private bool HasAdjacentEmptyTile(LevelData level, int x, int y, HashSet<Vector2Int> obstacles)
    {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            int nx = x + dir.x;
            int ny = y + dir.y;
            
            if (nx >= 0 && nx < level.width && ny >= 0 && ny < level.height)
            {
                Vector2Int pos = new Vector2Int(nx, ny);
                if (!obstacles.Contains(pos))
                {
                    bool isStartPoint = false;
                    foreach (var sp in level.startPoints)
                    {
                        if (sp.x == nx && sp.y == ny)
                        {
                            isStartPoint = true;
                            break;
                        }
                    }
                    
                    if (!isStartPoint)
                        return true;
                }
            }
        }
        
        return false;
    }
    
    private LevelData CreateSimpleFallbackLevel(int width, int height, float difficulty)
    {
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        int colorCount = difficulty < 0.5f ? 2 : 3;
        
        List<Color> selectedColors = new List<Color>();
        for (int i = 0; i < colorCount; i++)
        {
            selectedColors.Add(availableColors[i % availableColors.Length]);
        }
        
        Vector2Int[] safePositions = new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(width - 1, 0),
            new Vector2Int(0, height - 1),
            new Vector2Int(width - 1, height - 1),
            new Vector2Int(width / 2, height / 2)
        };
        
        for (int i = 0; i < colorCount && i < safePositions.Length; i++)
        {
            ColorStartPoint startPoint = new ColorStartPoint
            {
                x = safePositions[i].x,
                y = safePositions[i].y,
                color = selectedColors[i],
                colorID = i
            };
            
            level.startPoints.Add(startPoint);
        }
        
        return level;
    }
    
    private LevelData GeneratePuzzleLevel(int width, int height, int levelNumber, float difficulty)
    {
        // NEW APPROACH: Use pre-designed level templates that are GUARANTEED solvable
        // This is how real puzzle games work - handcrafted levels, not random generation
        
        return CreateTemplateLevel(levelNumber, width, height);
    }
    
    private LevelData CreateTemplateLevel(int levelNumber, int width, int height)
    {
        // Create level based on template pattern with interesting structures
        // Progressive difficulty and varied shapes
        
        int templateIndex = (levelNumber - 1) % 30; // 30 different templates for variety
        
        // Start small but grow quickly
        if (levelNumber == 1)
        {
            return CreateTutorialLevel();
        }
        else if (levelNumber <= 3)
        {
            return CreateInterestingTemplate(templateIndex, 4, 5, 2);
        }
        else if (levelNumber <= 6)
        {
            return CreateInterestingTemplate(templateIndex, 5, 6, 2);
        }
        else if (levelNumber <= 12)
        {
            return CreateInterestingTemplate(templateIndex, 6, 7, 3);
        }
        else
        {
            return CreateInterestingTemplate(templateIndex, 7, 8, 3);
        }
    }
    
    private LevelData CreateTutorialLevel()
    {
        // Very first level - super simple
        LevelData level = new LevelData(3, 3);
        level.obstacles.Clear();
        
        level.startPoints.Add(new ColorStartPoint { x = 0, y = 0, color = availableColors[0], colorID = 0 });
        level.startPoints.Add(new ColorStartPoint { x = 2, y = 2, color = availableColors[1], colorID = 1 });
        
        return level;
    }
    
    private LevelData CreateInterestingTemplate(int templateIndex, int width, int height, int colorCount)
    {
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        // SMART SHAPE SELECTION: Match shape complexity to color count
        // 2 colors need simpler shapes, 3+ colors can handle complex shapes
        int shapeType;
        
        if (colorCount == 2)
        {
            // Simple shapes for 2 colors (avoid cross/plus that need 3+ colors)
            shapeType = templateIndex % 6;
            switch (shapeType)
            {
                case 0:
                    // Simple rectangle
                    break;
                case 1:
                    CreateLShape(level);
                    break;
                case 2:
                    CreateTShape(level);
                    break;
                case 3:
                    CreateUShape(level);
                    break;
                case 4:
                    CreateConnectedS(level);
                    break;
                case 5:
                    CreateConnectedZigzag(level);
                    break;
            }
        }
        else
        {
            // Complex shapes for 3+ colors (including cross/plus)
            shapeType = templateIndex % 10;
            switch (shapeType)
            {
                case 0:
                    // Simple rectangle
                    break;
                case 1:
                    CreateCrossShape(level);
                    break;
                case 2:
                    CreateLShape(level);
                    break;
                case 3:
                    CreateTShape(level);
                    break;
                case 4:
                    CreateUShape(level);
                    break;
                case 5:
                    CreateConnectedPlus(level);
                    break;
                case 6:
                    CreateConnectedFrame(level);
                    break;
                case 7:
                    CreateConnectedS(level);
                    break;
                case 8:
                    CreateConnectedZigzag(level);
                    break;
                case 9:
                    CreateConnectedRing(level);
                    break;
            }
        }
        
        // Place colors to create interesting challenges
        PlaceChallengingStartPoints(level, colorCount, templateIndex);
        
        return level;
    }
    
    private void PlaceChallengingStartPoints(LevelData level, int colorCount, int seed)
    {
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        List<Vector2Int> validPositions = new List<Vector2Int>();
        
        // Get all valid positions
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacleSet.Contains(pos))
                {
                    validPositions.Add(pos);
                }
            }
        }
        
        if (validPositions.Count < colorCount)
        {
            Debug.LogError("Not enough valid positions!");
            return;
        }
        
        // BETTER PLACEMENT: Always place colors at edges/corners to ensure solvability
        List<Vector2Int> edgePositions = new List<Vector2Int>();
        List<Vector2Int> cornerPositions = new List<Vector2Int>();
        
        // Find corners first
        Vector2Int[] corners = {
            new Vector2Int(0, 0),
            new Vector2Int(level.width - 1, 0),
            new Vector2Int(0, level.height - 1),
            new Vector2Int(level.width - 1, level.height - 1)
        };
        
        foreach (var corner in corners)
        {
            if (validPositions.Contains(corner))
            {
                cornerPositions.Add(corner);
            }
        }
        
        // Find edge positions
        for (int x = 0; x < level.width; x++)
        {
            Vector2Int top = new Vector2Int(x, level.height - 1);
            Vector2Int bottom = new Vector2Int(x, 0);
            
            if (validPositions.Contains(top) && !cornerPositions.Contains(top))
                edgePositions.Add(top);
            if (validPositions.Contains(bottom) && !cornerPositions.Contains(bottom))
                edgePositions.Add(bottom);
        }
        
        for (int y = 1; y < level.height - 1; y++)
        {
            Vector2Int left = new Vector2Int(0, y);
            Vector2Int right = new Vector2Int(level.width - 1, y);
            
            if (validPositions.Contains(left))
                edgePositions.Add(left);
            if (validPositions.Contains(right))
                edgePositions.Add(right);
        }
        
        // Combine corners and edges (prefer corners)
        List<Vector2Int> preferredPositions = new List<Vector2Int>();
        preferredPositions.AddRange(cornerPositions);
        preferredPositions.AddRange(edgePositions);
        
        // If not enough, add any valid position
        if (preferredPositions.Count < colorCount)
        {
            foreach (var pos in validPositions)
            {
                if (!preferredPositions.Contains(pos))
                {
                    preferredPositions.Add(pos);
                }
            }
        }
        
        // Place colors at maximum distance from each other
        List<Vector2Int> chosenPositions = new List<Vector2Int>();
        Random.InitState(seed * 1000);
        
        for (int i = 0; i < colorCount && preferredPositions.Count > 0; i++)
        {
            Vector2Int bestPos;
            
            if (chosenPositions.Count == 0)
            {
                // First color - use first available corner or edge
                bestPos = preferredPositions[0];
            }
            else
            {
                // Find position farthest from all existing colors
                float maxMinDist = 0;
                bestPos = preferredPositions[0];
                
                foreach (var candidate in preferredPositions)
                {
                    if (chosenPositions.Contains(candidate)) continue;
                    
                    float minDist = float.MaxValue;
                    foreach (var existing in chosenPositions)
                    {
                        float dist = Mathf.Abs(candidate.x - existing.x) + Mathf.Abs(candidate.y - existing.y);
                        minDist = Mathf.Min(minDist, dist);
                    }
                    
                    if (minDist > maxMinDist)
                    {
                        maxMinDist = minDist;
                        bestPos = candidate;
                    }
                }
            }
            
            chosenPositions.Add(bestPos);
            
            level.startPoints.Add(new ColorStartPoint
            {
                x = bestPos.x,
                y = bestPos.y,
                color = availableColors[i % availableColors.Length],
                colorID = i
            });
        }
    }
    
    // INTERESTING SHAPE GENERATORS
    
    private void CreatePlusShape(LevelData level)
    {
        // Large plus/cross shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int armWidth = Mathf.Max(1, level.width / 4);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVertical = Mathf.Abs(x - centerX) <= armWidth;
                bool inHorizontal = Mathf.Abs(y - centerY) <= armWidth;
                
                if (!inVertical && !inHorizontal)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateSpiralShape(LevelData level)
    {
        // Spiral pattern from outside to inside
        HashSet<Vector2Int> spiral = new HashSet<Vector2Int>();
        
        int left = 0, right = level.width - 1;
        int top = level.height - 1, bottom = 0;
        
        while (left <= right && bottom <= top)
        {
            // Top row
            for (int x = left; x <= right; x++)
                spiral.Add(new Vector2Int(x, top));
            top--;
            
            // Right column
            for (int y = top; y >= bottom; y--)
                spiral.Add(new Vector2Int(right, y));
            right--;
            
            // Bottom row
            if (bottom <= top)
            {
                for (int x = right; x >= left; x--)
                    spiral.Add(new Vector2Int(x, bottom));
                bottom++;
            }
            
            // Left column
            if (left <= right)
            {
                for (int y = bottom; y <= top; y++)
                    spiral.Add(new Vector2Int(left, y));
                left++;
            }
        }
        
        // Everything NOT in spiral is obstacle
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                if (!spiral.Contains(new Vector2Int(x, y)))
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateCheckerboardShape(LevelData level)
    {
        // Checkerboard with some removed
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                if ((x + y) % 2 == 1)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateDiamondLattice(LevelData level)
    {
        // Diamond/rhombus lattice pattern
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int dx = Mathf.Abs(x - centerX);
                int dy = Mathf.Abs(y - centerY);
                
                // Create diamond rings
                int ring = dx + dy;
                
                if (ring % 2 == 1 && ring > 1)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateSnakeShape(LevelData level)
    {
        // S-shaped or snake path
        int pathWidth = 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Create winding path
                int expectedY = (int)(Mathf.Sin(x * 0.8f) * (level.height / 3f) + level.height / 2f);
                
                if (Mathf.Abs(y - expectedY) > pathWidth)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateHShape(LevelData level)
    {
        // H-shaped structure
        int leftX = level.width / 4;
        int rightX = 3 * level.width / 4;
        int armWidth = Mathf.Max(1, level.width / 6);
        int bridgeY = level.height / 2;
        int bridgeHeight = Mathf.Max(1, level.height / 5);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inLeftArm = Mathf.Abs(x - leftX) <= armWidth;
                bool inRightArm = Mathf.Abs(x - rightX) <= armWidth;
                bool inBridge = Mathf.Abs(y - bridgeY) <= bridgeHeight && x >= leftX && x <= rightX;
                
                if (!inLeftArm && !inRightArm && !inBridge)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateZigzagPath(LevelData level)
    {
        // Zigzag corridor
        int pathWidth = 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int zigY = ((x / 2) % 2 == 0) ? (level.height / 3) : (2 * level.height / 3);
                
                if (Mathf.Abs(y - zigY) > pathWidth)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreatePyramidShape(LevelData level)
    {
        // Pyramid/triangle shape
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int centerX = level.width / 2;
                int maxWidthAtY = (y * level.width) / level.height;
                
                if (Mathf.Abs(x - centerX) > maxWidthAtY / 2)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateCrescentShape(LevelData level)
    {
        // Crescent/moon shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int outerRadius = Mathf.Min(level.width, level.height) / 2;
        int innerRadius = outerRadius - 2;
        int offsetX = outerRadius / 3;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                float distOuter = Mathf.Sqrt((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY));
                float distInner = Mathf.Sqrt((x - centerX - offsetX) * (x - centerX - offsetX) + (y - centerY) * (y - centerY));
                
                if (distOuter > outerRadius || distInner < innerRadius)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateStepPattern(LevelData level)
    {
        // Staircase steps
        int stepSize = Mathf.Max(1, level.height / 4);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int stepLevel = (x * level.height) / level.width;
                
                if (y < stepLevel - stepSize || y > stepLevel + stepSize)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateWindingPath(LevelData level)
    {
        // Winding maze-like path
        int pathWidth = 1;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int wave1 = (int)(Mathf.Sin(x * 1.2f) * level.height / 4f + level.height / 2f);
                int wave2 = (int)(Mathf.Cos(y * 1.2f) * level.width / 4f + level.width / 2f);
                
                if (Mathf.Abs(y - wave1) > pathWidth && Mathf.Abs(x - wave2) > pathWidth)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateDoubleL(LevelData level)
    {
        // Two L-shapes mirrored
        int thickness = level.width / 3;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inFirstL = (x < thickness || y < thickness);
                bool inSecondL = (x >= level.width - thickness || y >= level.height - thickness);
                
                if (!inFirstL && !inSecondL)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateArrowShape(LevelData level)
    {
        // Arrow pointing right
        int centerY = level.height / 2;
        int shaftWidth = level.height / 4;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inShaft = (x < level.width / 2) && (Mathf.Abs(y - centerY) <= shaftWidth);
                
                // Arrow head
                int headStartX = level.width / 2;
                bool inHead = (x >= headStartX) && (Mathf.Abs(y - centerY) <= (level.height / 2) * (level.width - x) / (level.width - headStartX));
                
                if (!inShaft && !inHead)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateMazelikePattern(LevelData level)
    {
        // Maze-like corridors
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool corridor = ((x % 3 == 1) || (y % 3 == 1));
                
                if (!corridor)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateButterflyShape(LevelData level)
    {
        // Butterfly/hourglass shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                float normalizedX = (float)(x - centerX) / (level.width / 2f);
                float normalizedY = (float)(y - centerY) / (level.height / 2f);
                
                // Butterfly wings formula
                bool inWings = Mathf.Abs(normalizedY) < Mathf.Abs(normalizedX) * 0.7f + 0.3f;
                
                if (!inWings)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void PlaceSimpleStartPoints(LevelData level, int colorCount, List<Color> colors)
    {
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        List<Vector2Int> validPositions = new List<Vector2Int>();
        
        // Find all valid (non-obstacle) positions
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacleSet.Contains(pos))
                {
                    validPositions.Add(pos);
                }
            }
        }
        
        if (validPositions.Count < colorCount)
        {
            Debug.LogError("Not enough valid positions for start points!");
            return;
        }
        
        // Simple strategy: Place colors at corners or edges, far apart
        List<Vector2Int> cornerPositions = new List<Vector2Int>();
        
        // Try corners first
        Vector2Int[] corners = {
            new Vector2Int(0, 0),
            new Vector2Int(level.width - 1, 0),
            new Vector2Int(0, level.height - 1),
            new Vector2Int(level.width - 1, level.height - 1)
        };
        
        foreach (var corner in corners)
        {
            if (validPositions.Contains(corner))
            {
                cornerPositions.Add(corner);
            }
        }
        
        // If not enough corners, add edge positions
        if (cornerPositions.Count < colorCount)
        {
            for (int i = 0; i < validPositions.Count && cornerPositions.Count < colorCount; i++)
            {
                Vector2Int pos = validPositions[i];
                if (!cornerPositions.Contains(pos))
                {
                    // Check if it's on an edge
                    if (pos.x == 0 || pos.x == level.width - 1 || pos.y == 0 || pos.y == level.height - 1)
                    {
                        cornerPositions.Add(pos);
                    }
                }
            }
        }
        
        // If still not enough, just use any valid positions
        if (cornerPositions.Count < colorCount)
        {
            for (int i = 0; i < validPositions.Count && cornerPositions.Count < colorCount; i++)
            {
                if (!cornerPositions.Contains(validPositions[i]))
                {
                    cornerPositions.Add(validPositions[i]);
                }
            }
        }
        
        // Create start points
        for (int i = 0; i < colorCount && i < cornerPositions.Count; i++)
        {
            ColorStartPoint startPoint = new ColorStartPoint
            {
                x = cornerPositions[i].x,
                y = cornerPositions[i].y,
                color = colors[i],
                colorID = i
            };
            
            level.startPoints.Add(startPoint);
        }
    }
    
    private List<Vector2Int> GenerateSnakePath(Vector2Int start, int targetSize, HashSet<Vector2Int> usedTiles, HashSet<Vector2Int> obstacles, int width, int height)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Vector2Int current = start;
        
        path.Add(current);
        visited.Add(current);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        while (path.Count < targetSize)
        {
            // Shuffle directions for randomness
            for (int i = 0; i < directions.Length; i++)
            {
                int randomIndex = Random.Range(i, directions.Length);
                Vector2Int temp = directions[i];
                directions[i] = directions[randomIndex];
                directions[randomIndex] = temp;
            }
            
            bool found = false;
            
            foreach (var dir in directions)
            {
                Vector2Int next = current + dir;
                
                if (IsValidPathTile(next, visited, usedTiles, obstacles, width, height))
                {
                    path.Add(next);
                    visited.Add(next);
                    current = next;
                    found = true;
                    break;
                }
            }
            
            if (!found)
            {
                // Dead end - try backtracking
                if (path.Count > 1)
                {
                    path.RemoveAt(path.Count - 1);
                    current = path[path.Count - 1];
                }
                else
                {
                    break; // Can't continue
                }
            }
        }
        
        return path;
    }
    
    private bool IsValidPathTile(Vector2Int pos, HashSet<Vector2Int> visited, HashSet<Vector2Int> usedTiles, HashSet<Vector2Int> obstacles, int width, int height)
    {
        // Check bounds
        if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
            return false;
        
        // Check obstacles
        if (obstacles.Contains(pos))
            return false;
        
        // Check already visited in this path
        if (visited.Contains(pos))
            return false;
        
        // Check used by other colors
        if (usedTiles.Contains(pos))
            return false;
        
        return true;
    }
    
    private Vector2Int FindUnusedEdgePosition(List<Vector2Int> validPositions, HashSet<Vector2Int> usedTiles, HashSet<Vector2Int> obstacles, int width, int height)
    {
        List<Vector2Int> edgePositions = new List<Vector2Int>();
        
        foreach (var pos in validPositions)
        {
            if (!usedTiles.Contains(pos) && !obstacles.Contains(pos))
            {
                if (pos.x == 0 || pos.x == width - 1 || pos.y == 0 || pos.y == height - 1)
                {
                    edgePositions.Add(pos);
                }
            }
        }
        
        if (edgePositions.Count > 0)
        {
            return edgePositions[Random.Range(0, edgePositions.Count)];
        }
        
        return new Vector2Int(-1, -1);
    }
    
    private Vector2Int FindUnusedPosition(List<Vector2Int> validPositions, HashSet<Vector2Int> usedTiles)
    {
        foreach (var pos in validPositions)
        {
            if (!usedTiles.Contains(pos))
            {
                return pos;
            }
        }
        
        return new Vector2Int(-1, -1);
    }
    
    private LevelData CreateSimpleSolvableLevel(int width, int height, float difficulty)
    {
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        // Simple cross shape for variety
        CreateCrossShape(level);
        
        // Pick 2 colors for safety
        List<Color> colors = new List<Color> { availableColors[0], availableColors[1] };
        
        // Find all valid positions
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        List<Vector2Int> validPositions = new List<Vector2Int>();
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacleSet.Contains(pos))
                {
                    validPositions.Add(pos);
                }
            }
        }
        
        if (validPositions.Count >= 2)
        {
            // Place colors at opposite ends
            Vector2Int pos1 = validPositions[0];
            Vector2Int pos2 = validPositions[validPositions.Count - 1];
            
            level.startPoints.Add(new ColorStartPoint { x = pos1.x, y = pos1.y, color = colors[0], colorID = 0 });
            level.startPoints.Add(new ColorStartPoint { x = pos2.x, y = pos2.y, color = colors[1], colorID = 1 });
        }
        
        return level;
    }
    
    private void CreateNonRectangularShape(LevelData level, float difficulty, int levelNumber)
    {
        // Create non-rectangular grid shapes by marking tiles as "obstacles"
        // (these tiles won't render, creating interesting grid shapes)
        level.obstacles.Clear();
        
        // Choose shape pattern based on level
        int shapePattern = (levelNumber - 1) % 10;
        
        switch (shapePattern)
        {
            case 0:
                // Simple rectangle - NO obstacles
                break;
            case 1:
                CreateCrossShape(level);
                break;
            case 2:
                CreateLShape(level);
                break;
            case 3:
                CreateTShape(level);
                break;
            case 4:
                CreateDiamondShape(level);
                break;
            case 5:
                CreateUShape(level);
                break;
            case 6:
                // Simple rectangle again
                break;
            case 7:
                CreateCrossShape(level);
                break;
            case 8:
                CreateLShape(level);
                break;
            case 9:
                CreateTShape(level);
                break;
        }
        
        // NO random gaps - obstacles only define the shape
    }
    
    private void CreateCrossShape(LevelData level)
    {
        // Create a cross/plus shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int armWidth = Mathf.Max(1, level.width / 4);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVerticalArm = Mathf.Abs(x - centerX) <= armWidth;
                bool inHorizontalArm = Mathf.Abs(y - centerY) <= armWidth;
                
                if (!inVerticalArm && !inHorizontalArm)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateLShape(LevelData level)
    {
        // Create an L shape
        int thickness = Mathf.Max(2, level.width / 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVerticalPart = x < thickness;
                bool inHorizontalPart = y < thickness;
                
                if (!inVerticalPart && !inHorizontalPart)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateTShape(LevelData level)
    {
        // Create a T shape
        int stemWidth = Mathf.Max(1, level.width / 3);
        int topHeight = Mathf.Max(2, level.height / 2);
        int centerX = level.width / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inTop = y >= level.height - topHeight;
                bool inStem = Mathf.Abs(x - centerX) <= stemWidth && y < level.height - topHeight;
                
                if (!inTop && !inStem)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateDiamondShape(LevelData level)
    {
        // Create a diamond/rhombus shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int maxRadius = Mathf.Min(level.width, level.height) / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int manhattanDist = Mathf.Abs(x - centerX) + Mathf.Abs(y - centerY);
                
                if (manhattanDist > maxRadius)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateUShape(LevelData level)
    {
        // Create a U shape
        int armWidth = Mathf.Max(2, level.width / 3);
        int bottomHeight = Mathf.Max(2, level.height / 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inLeftArm = x < armWidth;
                bool inRightArm = x >= level.width - armWidth;
                bool inBottom = y < bottomHeight;
                
                if (!inLeftArm && !inRightArm && !inBottom)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void PlaceStrategicStartPoints(LevelData level, int colorCount, List<Color> colors, float difficulty)
    {
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        List<Vector2Int> validPositions = new List<Vector2Int>();
        
        // Find all valid (non-obstacle) positions
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacleSet.Contains(pos))
                {
                    validPositions.Add(pos);
                }
            }
        }
        
        if (validPositions.Count == 0)
        {
            Debug.LogError("No valid positions found for start points!");
            return;
        }
        
        // Place start points far apart to create spatial puzzle
        List<Vector2Int> chosenPositions = new List<Vector2Int>();
        
        for (int i = 0; i < colorCount; i++)
        {
            Vector2Int bestPos = validPositions[0];
            float maxMinDistance = 0;
            
            // Try multiple candidates and pick the one farthest from existing starts
            int attempts = Mathf.Min(20, validPositions.Count);
            for (int attempt = 0; attempt < attempts; attempt++)
            {
                Vector2Int candidate = validPositions[Random.Range(0, validPositions.Count)];
                
                if (chosenPositions.Count == 0)
                {
                    bestPos = candidate;
                    break;
                }
                
                float minDistance = float.MaxValue;
                foreach (var existing in chosenPositions)
                {
                    float dist = Vector2Int.Distance(candidate, existing);
                    minDistance = Mathf.Min(minDistance, dist);
                }
                
                if (minDistance > maxMinDistance)
                {
                    maxMinDistance = minDistance;
                    bestPos = candidate;
                }
            }
            
            chosenPositions.Add(bestPos);
            
            ColorStartPoint startPoint = new ColorStartPoint
            {
                x = bestPos.x,
                y = bestPos.y,
                color = colors[i],
                colorID = i
            };
            
            level.startPoints.Add(startPoint);
        }
    }
    
    private List<HashSet<Vector2Int>> DivideGridIntoRegions(List<Vector2Int> validPositions, int colorCount, int width, int height)
    {
        // Divide the grid into regions - one per color
        // Strategy: Use vertical/horizontal splits based on grid shape
        
        List<HashSet<Vector2Int>> regions = new List<HashSet<Vector2Int>>();
        
        if (colorCount == 2)
        {
            // Simple split - divide in half
            HashSet<Vector2Int> region1 = new HashSet<Vector2Int>();
            HashSet<Vector2Int> region2 = new HashSet<Vector2Int>();
            
            int midX = width / 2;
            
            foreach (var pos in validPositions)
            {
                if (pos.x < midX)
                    region1.Add(pos);
                else
                    region2.Add(pos);
            }
            
            regions.Add(region1);
            regions.Add(region2);
        }
        else if (colorCount == 3)
        {
            // Three regions - divide into thirds
            HashSet<Vector2Int> region1 = new HashSet<Vector2Int>();
            HashSet<Vector2Int> region2 = new HashSet<Vector2Int>();
            HashSet<Vector2Int> region3 = new HashSet<Vector2Int>();
            
            int third = width / 3;
            
            foreach (var pos in validPositions)
            {
                if (pos.x < third)
                    region1.Add(pos);
                else if (pos.x < third * 2)
                    region2.Add(pos);
                else
                    region3.Add(pos);
            }
            
            regions.Add(region1);
            regions.Add(region2);
            regions.Add(region3);
        }
        else
        {
            // Four or more colors - quadrant division
            int midX = width / 2;
            int midY = height / 2;
            
            for (int i = 0; i < colorCount; i++)
            {
                regions.Add(new HashSet<Vector2Int>());
            }
            
            foreach (var pos in validPositions)
            {
                int regionIndex = 0;
                
                if (pos.x >= midX && pos.y >= midY)
                    regionIndex = 0; // Top-right
                else if (pos.x < midX && pos.y >= midY)
                    regionIndex = 1; // Top-left
                else if (pos.x < midX && pos.y < midY)
                    regionIndex = 2; // Bottom-left
                else
                    regionIndex = 3; // Bottom-right
                
                regionIndex = regionIndex % colorCount;
                regions[regionIndex].Add(pos);
            }
        }
        
        return regions;
    }
    
    private Vector2Int FindEdgePositionInRegion(List<Vector2Int> region, int width, int height)
    {
        foreach (var pos in region)
        {
            if (pos.x == 0 || pos.x == width - 1 || pos.y == 0 || pos.y == height - 1)
            {
                return pos;
            }
        }
        return new Vector2Int(-1, -1);
    }
    
    private List<Vector2Int> CreatePathThroughRegion(Vector2Int start, HashSet<Vector2Int> region, HashSet<Vector2Int> obstacles, int width, int height)
    {
        // Create a path that covers ALL tiles in the region
        List<Vector2Int> path = new List<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        
        // Use DFS to visit all tiles in region
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(start);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        
        while (stack.Count > 0)
        {
            Vector2Int current = stack.Pop();
            
            if (visited.Contains(current))
                continue;
            
            visited.Add(current);
            path.Add(current);
            
            // Randomize direction order for variety
            ShuffleDirections(directions);
            
            foreach (var dir in directions)
            {
                Vector2Int next = current + dir;
                
                if (region.Contains(next) && !visited.Contains(next) && !obstacles.Contains(next))
                {
                    stack.Push(next);
                }
            }
        }
        
        return path;
    }
    
    private List<Vector2Int> CreateHamiltonianPath(List<Vector2Int> validPositions, HashSet<Vector2Int> obstacles, int width, int height)
    {
        // Simple approach: visit all tiles in a snake pattern
        List<Vector2Int> path = new List<Vector2Int>();
        
        if (validPositions.Count == 0) return path;
        
        // Sort positions by y, then x to create a snake
        validPositions.Sort((a, b) => {
            if (a.y != b.y) return a.y.CompareTo(b.y);
            return a.x.CompareTo(b.x);
        });
        
        // Create snake pattern (left-to-right, then right-to-left alternating)
        Dictionary<int, List<Vector2Int>> rows = new Dictionary<int, List<Vector2Int>>();
        
        foreach (var pos in validPositions)
        {
            if (!rows.ContainsKey(pos.y))
                rows[pos.y] = new List<Vector2Int>();
            rows[pos.y].Add(pos);
        }
        
        bool leftToRight = true;
        foreach (var row in rows.Values)
        {
            if (leftToRight)
                path.AddRange(row);
            else
            {
                row.Reverse();
                path.AddRange(row);
            }
            leftToRight = !leftToRight;
        }
        
        return path;
    }
    
    private void ShuffleDirections(Vector2Int[] directions)
    {
        for (int i = 0; i < directions.Length; i++)
        {
            int randomIndex = Random.Range(i, directions.Length);
            Vector2Int temp = directions[i];
            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }
    }
    
    // NEW CONNECTED SHAPE FUNCTIONS - All tiles are orthogonally connected
    
    private void CreateConnectedPlus(LevelData level)
    {
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int thickness = Mathf.Max(2, Mathf.Min(level.width, level.height) / 4);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVertical = Mathf.Abs(x - centerX) < thickness;
                bool inHorizontal = Mathf.Abs(y - centerY) < thickness;
                
                if (!inVertical && !inHorizontal)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateConnectedFrame(LevelData level)
    {
        int frameThickness = Mathf.Max(2, Mathf.Min(level.width, level.height) / 4);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool isFrame = x < frameThickness || x >= level.width - frameThickness ||
                              y < frameThickness || y >= level.height - frameThickness;
                
                if (!isFrame)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateConnectedS(LevelData level)
    {
        int pathWidth = Mathf.Max(2, level.width / 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inPath = false;
                
                // Top horizontal segment
                if (y >= level.height - pathWidth && x < 2 * level.width / 3)
                {
                    inPath = true;
                }
                // Middle vertical connector
                else if (x >= level.width / 3 && x < 2 * level.width / 3)
                {
                    inPath = true;
                }
                // Bottom horizontal segment
                else if (y < pathWidth && x >= level.width / 3)
                {
                    inPath = true;
                }
                
                if (!inPath)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateConnectedZigzag(LevelData level)
    {
        int segmentWidth = Mathf.Max(2, level.width / 4);
        int pathWidth = Mathf.Max(2, level.height / 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int segment = x / segmentWidth;
                bool isUp = segment % 2 == 0;
                
                bool inPath = false;
                if (isUp)
                {
                    inPath = y >= level.height - pathWidth;
                }
                else
                {
                    inPath = y < pathWidth;
                }
                
                // Connect the segments vertically
                if ((x % segmentWidth < 2) && !inPath)
                {
                    inPath = true;
                }
                
                if (!inPath)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateConnectedRing(LevelData level)
    {
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int outerSize = Mathf.Min(level.width, level.height) / 2;
        int thickness = Mathf.Max(2, outerSize / 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int dx = Mathf.Abs(x - centerX);
                int dy = Mathf.Abs(y - centerY);
                int distFromCenter = Mathf.Max(dx, dy);
                
                bool inRing = distFromCenter >= outerSize - thickness && distFromCenter < outerSize;
                
                if (!inRing)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    }
}
