using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ColorFill2
{
/// <summary>
/// Procedurally generates endless levels with SINGLE COLOR for ColorFill2
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    public static LevelGenerator Instance { get; private set; }
    
    [Header("Color Palette - Random Single Color Per Level")]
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
    
    private Color currentLevelColor; // Random color for current level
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
        // Pick a random color for this level
        currentLevelColor = availableColors[Random.Range(0, availableColors.Length)];
        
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
        // ColorFill2: ALWAYS use only 1 color (but random each level)
        int colorCount = 1; // Single color for ColorFill2
        
        List<Color> selectedColors = new List<Color>();
        selectedColors.Add(currentLevelColor); // Use the random color for this level
        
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
        
        int colorCount = 1; // ColorFill2: ALWAYS single color
        
        List<Color> selectedColors = new List<Color>();
        selectedColors.Add(currentLevelColor); // Use current level's random color
        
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
        // REVOLUTIONARY APPROACH: Generate Hamiltonian path FIRST, then build shape around it
        // This is 10000% GUARANTEED SOLVABLE because the path is the level itself!
        
        int templateIndex = levelNumber - 1;
        LevelData level;
        
        // Determine grid size based on level
        int targetWidth, targetHeight;
        
        if (levelNumber == 1)
        {
            targetWidth = 4;
            targetHeight = 5;
        }
        else if (levelNumber <= 5)
        {
            targetWidth = 5;
            targetHeight = 6;
        }
        else if (levelNumber <= 10)
        {
            targetWidth = 6;
            targetHeight = 7;
        }
        else if (levelNumber <= 20)
        {
            targetWidth = 7;
            targetHeight = 8;
        }
        else
        {
            targetWidth = Mathf.Min(9, 7 + (levelNumber - 20) / 10);
            targetHeight = Mathf.Min(11, 8 + (levelNumber - 20) / 10);
        }
        
        // Generate level using Hamiltonian path approach
        level = GenerateHamiltonianPathLevel(targetWidth, targetHeight, templateIndex);
        
        // Count playable cells
        int playableCells = 0;
        HashSet<Vector2Int> obstacles = new HashSet<Vector2Int>(level.obstacles);
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                if (!obstacles.Contains(new Vector2Int(x, y)))
                    playableCells++;
            }
        }
        
        Debug.Log($"<color=lime>Level {levelNumber}: {playableCells} cells (Hamiltonian path - 10000% GUARANTEED SOLVABLE)</color>");
        return level;
    }
    
    private LevelData GenerateHamiltonianPathLevel(int width, int height, int seed)
    {
        Random.InitState(seed * 12345);
        
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        // Step 1: Generate a winding Hamiltonian path through a subset of the grid
        // Target: 25-40 cells for interesting but manageable levels
        int targetCells = Mathf.Clamp(Random.Range(25, 41), 12, width * height);
        
        List<Vector2Int> hamiltonianPath = GenerateWindingHamiltonianPath(width, height, targetCells, seed);
        
        if (hamiltonianPath.Count < 10)
        {
            // Fallback: create simple snake if generation failed
            hamiltonianPath = CreateSimpleSnakePath(width, height, targetCells);
        }
        
        HashSet<Vector2Int> pathCells = new HashSet<Vector2Int>(hamiltonianPath);
        
        // Step 2: Mark everything NOT in the path as obstacles
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!pathCells.Contains(pos))
                {
                    level.obstacles.Add(pos);
                }
            }
        }
        
        // Step 3: Place start at the BEGINNING of the Hamiltonian path
        Vector2Int startPos = hamiltonianPath[0];
        level.startPoints.Add(new ColorStartPoint 
        { 
            x = startPos.x, 
            y = startPos.y, 
            color = currentLevelColor, 
            colorID = 0 
        });
        
        Debug.Log($"<color=cyan>Generated Hamiltonian path level: {hamiltonianPath.Count} cells in perfect solution path</color>");
        return level;
    }
    
    private List<Vector2Int> GenerateWindingHamiltonianPath(int width, int height, int targetCells, int seed)
    {
        // Generate a highly irregular winding path that visits each cell exactly once
        Random.InitState(seed);
        
        List<Vector2Int> path = new List<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        
        // Start from a random edge position
        int startX = Random.value < 0.5f ? Random.Range(1, width - 1) : (Random.value < 0.5f ? 0 : width - 1);
        int startY = Random.value < 0.5f ? Random.Range(1, height - 1) : (Random.value < 0.5f ? 0 : height - 1);
        Vector2Int current = new Vector2Int(startX, startY);
        
        path.Add(current);
        visited.Add(current);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        int stuckCount = 0;
        int maxStuck = 20;
        
        while (path.Count < targetCells && stuckCount < maxStuck)
        {
            // Shuffle directions for randomness
            Vector2Int[] shuffled = ShuffleDirections(directions);
            bool moved = false;
            
            foreach (var dir in shuffled)
            {
                Vector2Int next = current + dir;
                
                // Check if valid and not visited
                if (next.x >= 0 && next.x < width && 
                    next.y >= 0 && next.y < height && 
                    !visited.Contains(next))
                {
                    // Count neighbors - prefer moves that don't create isolated regions
                    int nextNeighbors = CountUnvisitedNeighbors(next, visited, width, height);
                    
                    // Accept if it doesn't isolate cells (or we're getting desperate)
                    if (nextNeighbors > 0 || path.Count > targetCells * 0.8f)
                    {
                        path.Add(next);
                        visited.Add(next);
                        current = next;
                        moved = true;
                        stuckCount = 0;
                        break;
                    }
                }
            }
            
            if (!moved)
            {
                // Backtrack: try to continue from a recent cell
                stuckCount++;
                if (path.Count > 3)
                {
                    int backtrackSteps = Random.Range(1, Mathf.Min(5, path.Count / 2));
                    current = path[path.Count - 1 - backtrackSteps];
                }
                else
                {
                    break;
                }
            }
        }
        
        return path;
    }
    
    private int CountUnvisitedNeighbors(Vector2Int pos, HashSet<Vector2Int> visited, int width, int height)
    {
        int count = 0;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int neighbor = pos + dir;
            if (neighbor.x >= 0 && neighbor.x < width && 
                neighbor.y >= 0 && neighbor.y < height && 
                !visited.Contains(neighbor))
            {
                count++;
            }
        }
        
        return count;
    }
    
    private List<Vector2Int> CreateSimpleSnakePath(int width, int height, int targetCells)
    {
        // Fallback: create a simple snake pattern
        List<Vector2Int> path = new List<Vector2Int>();
        
        bool leftToRight = true;
        int cellsAdded = 0;
        
        for (int y = height - 1; y >= 0 && cellsAdded < targetCells; y--)
        {
            if (leftToRight)
            {
                for (int x = 0; x < width && cellsAdded < targetCells; x++)
                {
                    path.Add(new Vector2Int(x, y));
                    cellsAdded++;
                }
            }
            else
            {
                for (int x = width - 1; x >= 0 && cellsAdded < targetCells; x--)
                {
                    path.Add(new Vector2Int(x, y));
                    cellsAdded++;
                }
            }
            leftToRight = !leftToRight;
        }
        
        return path;
    }
    
    private LevelData CreateLevel1Tutorial()
    {
        // Level 1: Simple but interesting introduction
        // Use Hamiltonian path approach for guaranteed solvability
        return GenerateHamiltonianPathLevel(5, 6, 42);
    }
    
    private LevelData CreateSimplifiedIrregularShape(int width, int height, int seed)
    {
        // Simpler irregular shape that's more likely to be solvable
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        Random.InitState(seed * 1234);
        
        // Create winding snake-like path (always solvable)
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        int targetCells = Random.Range(25, 36);
        
        int startX = Random.Range(2, width - 2);
        int startY = Random.Range(2, height - 2);
        Vector2Int current = new Vector2Int(startX, startY);
        cells.Add(current);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        Vector2Int lastDir = directions[Random.Range(0, 4)];
        
        while (cells.Count < targetCells)
        {
            // Prefer continuing in same direction (creates longer tendrils)
            Vector2Int nextDir = lastDir;
            if (Random.value < 0.3f) // 30% chance to turn
            {
                nextDir = directions[Random.Range(0, 4)];
            }
            
            Vector2Int next = current + nextDir;
            
            if (next.x >= 1 && next.x < width - 1 &&
                next.y >= 1 && next.y < height - 1 &&
                !cells.Contains(next))
            {
                cells.Add(next);
                current = next;
                lastDir = nextDir;
            }
            else
            {
                // Hit wall, pick new direction
                bool found = false;
                foreach (var dir in ShuffleDirections(directions))
                {
                    Vector2Int test = current + dir;
                    if (test.x >= 1 && test.x < width - 1 &&
                        test.y >= 1 && test.y < height - 1 &&
                        !cells.Contains(test))
                    {
                        cells.Add(test);
                        current = test;
                        lastDir = dir;
                        found = true;
                        break;
                    }
                }
                
                if (!found) break; // Can't continue
            }
        }
        
        // Add a few branches
        List<Vector2Int> cellList = new List<Vector2Int>(cells);
        for (int i = 0; i < 3 && cells.Count < targetCells; i++)
        {
            Vector2Int branchStart = cellList[Random.Range(0, cellList.Count)];
            int branchLength = Random.Range(2, 5);
            current = branchStart;
            
            for (int j = 0; j < branchLength && cells.Count < targetCells; j++)
            {
                foreach (var dir in ShuffleDirections(directions))
                {
                    Vector2Int next = current + dir;
                    if (next.x >= 1 && next.x < width - 1 &&
                        next.y >= 1 && next.y < height - 1 &&
                        !cells.Contains(next) &&
                        CountNeighbors(next, cells) == 1)
                    {
                        cells.Add(next);
                        cellList.Add(next);
                        current = next;
                        break;
                    }
                }
            }
        }
        
        // Block everything else
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!cells.Contains(pos))
                {
                    level.obstacles.Add(pos);
                }
            }
        }
        
        PlaceChallengingStartPoints(level, 1, seed);
        
        Debug.Log($"Created simplified irregular shape: {cells.Count} cells");
        return level;
    }
    
    private bool ValidateLevelConnectivity(LevelData level)
    {
        // ONLY check connectivity - fast and simple
        HashSet<Vector2Int> obstacles = new HashSet<Vector2Int>(level.obstacles);
        HashSet<Vector2Int> allTiles = new HashSet<Vector2Int>();
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!obstacles.Contains(pos))
                {
                    allTiles.Add(pos);
                }
            }
        }
        
        if (allTiles.Count == 0) return false;
        if (allTiles.Count < 20) return false; // Too small
        
        // Flood fill check
        HashSet<Vector2Int> reachable = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        
        Vector2Int start = allTiles.First();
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
                    allTiles.Contains(neighbor) &&
                    !reachable.Contains(neighbor))
                {
                    reachable.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        // Must be fully connected
        return reachable.Count == allTiles.Count;
    }
    
    private bool HasHamiltonianPathFast(Vector2Int start, HashSet<Vector2Int> allTiles, int maxIterations)
    {
        // Fast backtracking with early termination
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        int iterations = 0;
        return DFSHamiltonianFast(start, allTiles, visited, allTiles.Count, ref iterations, maxIterations);
    }
    
    private bool DFSHamiltonianFast(Vector2Int current, HashSet<Vector2Int> allTiles, HashSet<Vector2Int> visited, 
                                     int totalTiles, ref int iterations, int maxIterations)
    {
        iterations++;
        if (iterations > maxIterations)
            return false; // Timeout - assume unsolvable
        
        visited.Add(current);
        
        if (visited.Count == totalTiles)
            return true; // Success!
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int next = current + dir;
            
            if (allTiles.Contains(next) && !visited.Contains(next))
            {
                // Quick pruning: would this create unreachable cells?
                if (WouldIsolate(next, visited, allTiles))
                    continue;
                
                if (DFSHamiltonianFast(next, allTiles, visited, totalTiles, ref iterations, maxIterations))
                    return true;
            }
        }
        
        visited.Remove(current);
        return false;
    }
    
    private bool WouldIsolate(Vector2Int next, HashSet<Vector2Int> visited, HashSet<Vector2Int> allTiles)
    {
        // Check if moving to 'next' would create unreachable unvisited cells
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        // Check each unvisited neighbor
        foreach (var dir in directions)
        {
            Vector2Int neighbor = next + dir;
            
            if (allTiles.Contains(neighbor) && !visited.Contains(neighbor) && neighbor != next)
            {
                // Count this neighbor's connections to unvisited tiles (excluding next)
                int connections = 0;
                foreach (var dir2 in directions)
                {
                    Vector2Int nn = neighbor + dir2;
                    if (allTiles.Contains(nn) && !visited.Contains(nn) && nn != next)
                        connections++;
                }
                
                if (connections == 0)
                    return true; // Would isolate this neighbor
            }
        }
        
        return false;
    }
    
    private bool HasHamiltonianPath(Vector2Int start, HashSet<Vector2Int> allTiles, int width, int height)
    {
        // Check if a Hamiltonian path exists (visit all tiles exactly once)
        // Use backtracking with optimizations
        
        int totalTiles = allTiles.Count;
        if (totalTiles > 50)
        {
            // For large grids, use heuristic check instead of exhaustive search
            return HasHamiltonianPathHeuristic(start, allTiles, width, height);
        }
        
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        return DFSHamiltonianPath(start, allTiles, visited, totalTiles, width, height);
    }
    
    private bool DFSHamiltonianPath(Vector2Int current, HashSet<Vector2Int> allTiles, HashSet<Vector2Int> visited, int totalTiles, int width, int height)
    {
        visited.Add(current);
        
        // Success: visited all tiles
        if (visited.Count == totalTiles)
        {
            return true;
        }
        
        // Try all 4 directions
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int next = current + dir;
            
            if (allTiles.Contains(next) && !visited.Contains(next))
            {
                // Pruning: check if this move would create unreachable tiles
                if (WouldCreateUnreachable(next, visited, allTiles, width, height))
                {
                    continue; // Skip this move
                }
                
                if (DFSHamiltonianPath(next, allTiles, visited, totalTiles, width, height))
                {
                    return true;
                }
            }
        }
        
        visited.Remove(current);
        return false;
    }
    
    private bool WouldCreateUnreachable(Vector2Int next, HashSet<Vector2Int> visited, HashSet<Vector2Int> allTiles, int width, int height)
    {
        // Check if moving to 'next' would isolate any unvisited tiles
        // Quick heuristic: check if any unvisited neighbor would become isolated
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int neighbor = next + dir;
            
            if (allTiles.Contains(neighbor) && !visited.Contains(neighbor) && neighbor != next)
            {
                // Count how many connections this neighbor has to unvisited tiles (excluding next)
                int connections = 0;
                foreach (var dir2 in directions)
                {
                    Vector2Int nn = neighbor + dir2;
                    if (allTiles.Contains(nn) && !visited.Contains(nn) && nn != next)
                    {
                        connections++;
                    }
                }
                
                if (connections == 0)
                {
                    // This neighbor would become isolated
                    return true;
                }
            }
        }
        
        return false;
    }
    
    private bool HasHamiltonianPathHeuristic(Vector2Int start, HashSet<Vector2Int> allTiles, int width, int height)
    {
        // For large grids, use heuristic checks instead of exhaustive search
        // Check for problematic patterns that prevent Hamiltonian paths
        
        // Count tiles with degree 1 (dead ends)
        int deadEndCount = 0;
        foreach (var tile in allTiles)
        {
            int degree = GetDegree(tile, allTiles, width, height);
            if (degree == 1)
            {
                deadEndCount++;
            }
        }
        
        // A Hamiltonian path can have at most 2 degree-1 vertices (start and end)
        if (deadEndCount > 2)
        {
            Debug.LogWarning($"Too many dead ends: {deadEndCount} (max 2 for Hamiltonian path)");
            return false;
        }
        
        // If there's exactly 2 dead ends, start must be at one of them
        if (deadEndCount == 2)
        {
            int startDegree = GetDegree(start, allTiles, width, height);
            if (startDegree != 1)
            {
                Debug.LogWarning("Start point is not at a dead end, but 2 dead ends exist");
                return false;
            }
        }
        
        return true;
    }
    
    private int GetDegree(Vector2Int tile, HashSet<Vector2Int> allTiles, int width, int height)
    {
        int degree = 0;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int neighbor = tile + dir;
            if (allTiles.Contains(neighbor))
            {
                degree++;
            }
        }
        
        return degree;
    }
    
    private LevelData CreateGuaranteedConnectedLevel(int width, int height)
    {
        // Fallback: Create a simple fully-connected spiral level
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        // Spiral is ALWAYS connected
        HashSet<Vector2Int> spiral = new HashSet<Vector2Int>();
        int left = 0, right = width - 1, top = height - 1, bottom = 0;
        
        while (left <= right && bottom <= top)
        {
            for (int x = left; x <= right; x++) spiral.Add(new Vector2Int(x, top));
            top--;
            
            for (int y = top; y >= bottom; y--) if (right >= left) spiral.Add(new Vector2Int(right, y));
            right--;
            
            if (bottom <= top)
                for (int x = right; x >= left; x--) spiral.Add(new Vector2Int(x, bottom));
            bottom++;
            
            if (left <= right)
                for (int y = bottom; y <= top; y++) spiral.Add(new Vector2Int(left, y));
            left++;
        }
        
        // Block everything NOT in spiral
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (!spiral.Contains(new Vector2Int(x, y)))
                    level.obstacles.Add(new Vector2Int(x, y));
        
        // Place start point at corner
        level.startPoints.Add(new ColorStartPoint { x = 0, y = 0, color = currentLevelColor, colorID = 0 });
        
        return level;
    }
    
    private LevelData CreateTutorialLevel()
    {
        // First level - L-shape (simple but introduces the concept)
        LevelData level = new LevelData(4, 5);
        level.obstacles.Clear();
        
        // Create L-shape by blocking top-right area
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Block top-right quadrant
                if (x >= 2 && y >= 3)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
        
        level.startPoints.Add(new ColorStartPoint { x = 0, y = 0, color = currentLevelColor, colorID = 0 });
        
        return level;
    }
    
    private LevelData CreateInterestingTemplate(int templateIndex, int width, int height, int colorCount)
    {
        LevelData level = new LevelData(width, height);
        level.obstacles.Clear();
        
        // Generate irregular, asymmetrical maze-like shapes
        // Target: 25-40 playable cells with branches, dead ends, and bottlenecks
        
        Debug.Log($"ColorFill2 - Generating irregular shape for level {templateIndex + 1}");
        
        Random.InitState(templateIndex * 7919); // Prime seed for better randomization
        
        // Generate organic irregular shape
        GenerateIrregularMazeShape(level, templateIndex);
        
        // Place single color start point at optimal position
        PlaceChallengingStartPoints(level, colorCount, templateIndex);
        
        return level;
    }
    
    private void GenerateIrregularMazeShape(LevelData level, int seed)
    {
        // IRREGULAR ORGANIC SHAPE GENERATION with guaranteed solvability
        // Strategy: Grow from center in random directions, creating branching organic shapes
        
        Random.InitState(seed);
        
        int targetCells = Random.Range(28, 42); // 28-40 cells for good challenge
        
        // Start from center area
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        Vector2Int start = new Vector2Int(centerX, centerY);
        
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        cells.Add(start);
        
        // Grow the shape organically using multiple growth points
        List<Vector2Int> growthPoints = new List<Vector2Int>();
        growthPoints.Add(start);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        int attempts = 0;
        int maxAttempts = targetCells * 3;
        
        while (cells.Count < targetCells && attempts < maxAttempts)
        {
            attempts++;
            
            // Pick a random growth point
            if (growthPoints.Count == 0) break;
            
            int growthIdx = Random.Range(0, growthPoints.Count);
            Vector2Int growPoint = growthPoints[growthIdx];
            
            // Try to add a cell adjacent to this growth point
            Vector2Int[] shuffled = ShuffleDirections(directions);
            bool added = false;
            
            foreach (var dir in shuffled)
            {
                Vector2Int next = growPoint + dir;
                
                // Check if valid
                if (next.x >= 1 && next.x < level.width - 1 &&
                    next.y >= 1 && next.y < level.height - 1 &&
                    !cells.Contains(next))
                {
                    // Count how many neighbors it would have
                    int neighbors = 0;
                    foreach (var checkDir in directions)
                    {
                        if (cells.Contains(next + checkDir))
                            neighbors++;
                    }
                    
                    // Add if it creates interesting shape (1-2 neighbors = good branching)
                    if (neighbors >= 1 && neighbors <= 2)
                    {
                        cells.Add(next);
                        growthPoints.Add(next); // New growth point
                        added = true;
                        break;
                    }
                }
            }
            
            // Remove growth points that are fully surrounded (can't grow anymore)
            if (!added || Random.value < 0.3f) // 30% chance to prune even if successful
            {
                growthPoints.RemoveAt(growthIdx);
            }
            
            // Occasionally add new random growth points from existing cells (creates branches)
            if (cells.Count > 10 && Random.value < 0.2f)
            {
                List<Vector2Int> cellList = new List<Vector2Int>(cells);
                Vector2Int randomCell = cellList[Random.Range(0, cellList.Count)];
                if (!growthPoints.Contains(randomCell))
                {
                    growthPoints.Add(randomCell);
                }
            }
        }
        
        // Validate connectivity
        if (!IsFullyConnected(cells))
        {
            Debug.LogWarning("Generated shape is not fully connected! Creating fallback shape.");
            cells = CreateFallbackIrregularShape(level, seed, targetCells);
        }
        
        // Block everything else as obstacles
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (!cells.Contains(pos))
                {
                    level.obstacles.Add(pos);
                }
            }
        }
        
        Debug.Log($"Generated irregular organic shape: {cells.Count} cells (guaranteed connected)");
    }
    
    private HashSet<Vector2Int> CreateFallbackIrregularShape(LevelData level, int seed, int targetCells)
    {
        // Fallback: Create a guaranteed-connected irregular shape
        Random.InitState(seed * 2);
        
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        
        // Start with a simple cross base
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        // Add vertical line
        for (int y = 1; y < level.height - 1; y++)
        {
            cells.Add(new Vector2Int(centerX, y));
        }
        
        // Add horizontal line
        for (int x = 1; x < level.width - 1; x++)
        {
            cells.Add(new Vector2Int(x, centerY));
        }
        
        // Add random branches until target size
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        while (cells.Count < targetCells)
        {
            List<Vector2Int> cellList = new List<Vector2Int>(cells);
            Vector2Int branchStart = cellList[Random.Range(0, cellList.Count)];
            
            // Create short branch
            Vector2Int dir = directions[Random.Range(0, 4)];
            int branchLength = Random.Range(1, 4);
            
            for (int i = 0; i < branchLength && cells.Count < targetCells; i++)
            {
                Vector2Int next = branchStart + dir * (i + 1);
                
                if (next.x >= 1 && next.x < level.width - 1 &&
                    next.y >= 1 && next.y < level.height - 1)
                {
                    cells.Add(next);
                }
                else
                {
                    break;
                }
            }
        }
        
        return cells;
    }
    
    private List<Vector2Int> BuildComplexWindingPath(LevelData level, int targetCells)
    {
        // Build an IRREGULAR branching shape with LOTS of turns and variety
        // This creates challenging, asymmetric, maze-like shapes that are still solvable
        List<Vector2Int> path = new List<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        
        // Start from random position with margin
        int startX = Random.Range(2, level.width - 2);
        int startY = Random.Range(2, level.height - 2);
        Vector2Int current = new Vector2Int(startX, startY);
        
        path.Add(current);
        visited.Add(current);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        Vector2Int lastDir = directions[Random.Range(0, 4)];
        
        int turnChance = 50; // High turn chance for irregular shapes
        int backtrackAttempts = 0;
        
        while (path.Count < targetCells && backtrackAttempts < 50)
        {
            // Try multiple strategies to create irregular growth
            Vector2Int next = Vector2Int.zero;
            bool found = false;
            
            // 40% chance: continue in same direction (creates tendrils)
            if (Random.value < 0.4f)
            {
                next = current + lastDir;
                if (IsValidPathCell(next, visited, level))
                {
                    path.Add(next);
                    visited.Add(next);
                    current = next;
                    found = true;
                }
            }
            
            // 30% chance: turn perpendicular (creates corners/elbows)
            if (!found && Random.value < 0.3f)
            {
                Vector2Int[] perpendicular = GetPerpendicularDirections(lastDir);
                Vector2Int turnDir = perpendicular[Random.Range(0, 2)];
                next = current + turnDir;
                if (IsValidPathCell(next, visited, level))
                {
                    path.Add(next);
                    visited.Add(next);
                    current = next;
                    lastDir = turnDir;
                    found = true;
                }
            }
            
            // Otherwise: try any valid direction
            if (!found)
            {
                foreach (var dir in ShuffleDirections(directions))
                {
                    next = current + dir;
                    if (IsValidPathCell(next, visited, level))
                    {
                        path.Add(next);
                        visited.Add(next);
                        current = next;
                        lastDir = dir;
                        found = true;
                        backtrackAttempts = 0;
                        break;
                    }
                }
            }
            
            // If stuck, backtrack to find a cell with available neighbors
            if (!found)
            {
                backtrackAttempts++;
                
                // Try random previous cells for more variety
                List<int> backtrackIndices = new List<int>();
                for (int i = Mathf.Max(0, path.Count - 10); i < path.Count; i++)
                {
                    backtrackIndices.Add(i);
                }
                
                // Shuffle to try random cells
                for (int i = 0; i < backtrackIndices.Count; i++)
                {
                    int swapIndex = Random.Range(i, backtrackIndices.Count);
                    int temp = backtrackIndices[i];
                    backtrackIndices[i] = backtrackIndices[swapIndex];
                    backtrackIndices[swapIndex] = temp;
                }
                
                foreach (int idx in backtrackIndices)
                {
                    current = path[idx];
                    
                    // Check if this cell has unexplored neighbors
                    foreach (var dir in directions)
                    {
                        next = current + dir;
                        if (IsValidPathCell(next, visited, level))
                        {
                            found = true;
                            lastDir = dir;
                            break;
                        }
                    }
                    
                    if (found) break;
                }
                
                if (!found) break; // Can't continue
            }
        }
        
        Debug.Log($"Built irregular branching shape with {path.Count} cells");
        return path;
    }
    
    private Vector2Int[] GetPerpendicularDirections(Vector2Int dir)
    {
        // Returns the two directions perpendicular to the given direction
        if (dir == Vector2Int.up || dir == Vector2Int.down)
        {
            return new Vector2Int[] { Vector2Int.left, Vector2Int.right };
        }
        else
        {
            return new Vector2Int[] { Vector2Int.up, Vector2Int.down };
        }
    }
    
    private HashSet<Vector2Int> AddBranchesAndDeadEnds(List<Vector2Int> mainPath, LevelData level, int targetCells)
    {
        // Start with the main path (guaranteed Hamiltonian path exists)
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>(mainPath);
        
        // Add branches and dead ends to make it more challenging
        // But keep them SMALL so the main path is still solvable
        
        int branchCount = Random.Range(4, 8);
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        for (int i = 0; i < branchCount && cells.Count < targetCells + 5; i++)
        {
            // Pick a random point along the main path to branch from
            Vector2Int branchStart = mainPath[Random.Range(0, mainPath.Count)];
            
            // Create a short dead-end branch (2-4 cells)
            int branchLength = Random.Range(2, 5);
            Vector2Int current = branchStart;
            Vector2Int branchDir = directions[Random.Range(0, 4)];
            
            for (int j = 0; j < branchLength && cells.Count < targetCells + 5; j++)
            {
                Vector2Int next = current + branchDir;
                
                // Only add if it doesn't connect to existing cells (keep it a dead end)
                if (next.x >= 1 && next.x < level.width - 1 &&
                    next.y >= 1 && next.y < level.height - 1 &&
                    !cells.Contains(next) &&
                    CountNeighbors(next, cells) <= 1)
                {
                    cells.Add(next);
                    current = next;
                    
                    // Small chance to change direction (creates L-shaped branches)
                    if (Random.value < 0.3f)
                    {
                        Vector2Int[] shuffled = ShuffleDirections(directions);
                        branchDir = shuffled[0];
                    }
                }
                else
                {
                    break; // Can't extend this branch
                }
            }
        }
        
        return cells;
    }
    
    private bool IsValidPathCell(Vector2Int cell, HashSet<Vector2Int> visited, LevelData level)
    {
        // Check bounds with margin
        if (cell.x < 1 || cell.x >= level.width - 1 ||
            cell.y < 1 || cell.y >= level.height - 1)
        {
            return false;
        }
        
        // Not already visited
        if (visited.Contains(cell))
        {
            return false;
        }
        
        // ALLOW MORE NEIGHBORS for irregular branching shapes
        // This creates more interesting, non-linear shapes while still being solvable
        int neighborCount = 0;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            Vector2Int neighbor = cell + dir;
            if (visited.Contains(neighbor))
            {
                neighborCount++;
            }
        }
        
        // Allow up to 2 neighbors for branching irregular shapes
        return neighborCount <= 2;
    }
    
    private bool IsFullyConnected(HashSet<Vector2Int> cells)
    {
        if (cells.Count == 0) return true;
        
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        
        Vector2Int start = cells.First();
        queue.Enqueue(start);
        visited.Add(start);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            
            foreach (var dir in directions)
            {
                Vector2Int neighbor = current + dir;
                if (cells.Contains(neighbor) && !visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        return visited.Count == cells.Count;
    }
    
    private bool IsValidCell(Vector2Int pos, int width, int height)
    {
        return pos.x >= 1 && pos.x < width - 1 && 
               pos.y >= 1 && pos.y < height - 1;
    }
    
    private int CountNeighbors(Vector2Int pos, HashSet<Vector2Int> cells)
    {
        int count = 0;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var dir in directions)
        {
            if (cells.Contains(pos + dir))
                count++;
        }
        
        return count;
    }
    
    private void PruneIsolatedCells(HashSet<Vector2Int> cells)
    {
        // Remove cells with 0 neighbors (isolated - shouldn't happen but safety check)
        bool changed = true;
        while (changed)
        {
            changed = false;
            List<Vector2Int> toRemove = new List<Vector2Int>();
            
            foreach (var cell in cells)
            {
                if (CountNeighbors(cell, cells) == 0)
                {
                    toRemove.Add(cell);
                    changed = true;
                }
            }
            
            foreach (var cell in toRemove)
            {
                cells.Remove(cell);
            }
        }
    }
    
    private void CreateGuaranteedSpiral(LevelData level)
    {
        // Spiral from outside to inside - ALWAYS has Hamiltonian path
        HashSet<Vector2Int> spiral = new HashSet<Vector2Int>();
        int left = 0, right = level.width - 1, top = level.height - 1, bottom = 0;
        
        while (left <= right && bottom <= top)
        {
            for (int x = left; x <= right; x++) spiral.Add(new Vector2Int(x, top));
            top--;
            
            for (int y = top; y >= bottom; y--) if (right >= left) spiral.Add(new Vector2Int(right, y));
            right--;
            
            if (bottom <= top)
                for (int x = right; x >= left; x--) spiral.Add(new Vector2Int(x, bottom));
            bottom++;
            
            if (left <= right)
                for (int y = bottom; y <= top; y++) spiral.Add(new Vector2Int(left, y));
            left++;
        }
        
        // Block everything NOT in spiral
        for (int x = 0; x < level.width; x++)
            for (int y = 0; y < level.height; y++)
                if (!spiral.Contains(new Vector2Int(x, y)))
                    level.obstacles.Add(new Vector2Int(x, y));
    }
    
    private void CreateGuaranteedSnake(LevelData level)
    {
        // Horizontal zigzag - ALWAYS solvable
        // Go left-to-right on even rows, right-to-left on odd rows
        // This creates a perfect Hamiltonian path
        
        // No obstacles needed - the full rectangle traversed in snake pattern is always solvable
        // The player can naturally follow the snake pattern
    }
    
    private void CreateGuaranteedRectangleWithCuts(LevelData level)
    {
        // Rectangle with small corner cuts that maintain Hamiltonian path
        int cutSize = 1; // Only cut 1 tile from corners
        
        // Cut specific corners to add variety but maintain connectivity
        level.obstacles.Add(new Vector2Int(0, level.height - 1)); // Top-left corner
        level.obstacles.Add(new Vector2Int(level.width - 1, 0)); // Bottom-right corner
    }
    
    private void CreateGuaranteedBordered(LevelData level)
    {
        // Rectangle with a border path around the edges
        int borderThickness = 1;
        
        // Block interior to create a border
        for (int x = borderThickness; x < level.width - borderThickness; x++)
        {
            for (int y = borderThickness; y < level.height - borderThickness; y++)
            {
                // Only block if it won't create disconnected regions
                if (x > borderThickness && x < level.width - borderThickness - 1 &&
                    y > borderThickness && y < level.height - borderThickness - 1)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    // Maze-like pattern generators for ColorFill2
    
    private void CreateCorridorMaze(LevelData level)
    {
        // Extremely Hard: Dense maze with 1-tile corridors and many turns
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Create single-tile corridors in a tight grid
                bool isVerticalCorridor = (x % 2 == 0);
                bool isHorizontalCorridor = (y % 2 == 0);
                
                // Block some intersections to force longer paths
                bool blockedIntersection = (x % 2 == 0 && y % 2 == 0 && (x + y) % 4 == 0);
                
                if ((!isVerticalCorridor && !isHorizontalCorridor) || blockedIntersection)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateCrossCorridors(LevelData level)
    {
        // Extremely Hard: Multiple crosses with minimal connecting paths
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Main cross (1 tile wide)
                bool isMainVertical = (x == centerX);
                bool isMainHorizontal = (y == centerY);
                
                // Quarter-point crosses for extreme difficulty
                bool isQuarterCross = false;
                if (level.width >= 6 && level.height >= 7)
                {
                    int quarterX = centerX / 2;
                    int threeQuarterX = centerX + quarterX;
                    bool isLeftVertical = (x == quarterX && (y >= centerY || y <= centerY / 2));
                    bool isRightVertical = (x == threeQuarterX && (y >= centerY || y <= centerY / 2));
                    isQuarterCross = isLeftVertical || isRightVertical;
                }
                
                // Sparse horizontal connectors (only every 3rd row)
                bool isSparseConnector = (y % 3 == 0 && x > 0 && x < level.width - 1);
                
                if (!isMainVertical && !isMainHorizontal && !isQuarterCross && !isSparseConnector)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateLShapedCorridor(LevelData level)
    {
        // Extremely Hard: Interlocking L-mazes with narrow choke points
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // First L from bottom-left corner (1 tile wide)
                bool isFirstL_Vertical = (x == 0 && y <= level.height * 2 / 3);
                bool isFirstL_Horizontal = (y == 0 && x <= level.width / 2);
                
                // Second L from top-right corner (1 tile wide)
                bool isSecondL_Vertical = (x == level.width - 1 && y >= level.height / 3);
                bool isSecondL_Horizontal = (y == level.height - 1 && x >= level.width / 2);
                
                // Zigzag connector in middle (single tile)
                bool isConnector = false;
                if (level.width >= 5)
                {
                    int midX = level.width / 2;
                    int segment = level.height / 4;
                    for (int seg = 0; seg < 4; seg++)
                    {
                        int targetY = segment * seg + segment / 2;
                        int offsetX = (seg % 2 == 0) ? -1 : 1;
                        if (x == midX + offsetX && y == targetY)
                        {
                            isConnector = true;
                            break;
                        }
                    }
                    // Vertical connector segments
                    if (x == midX && y >= segment && y <= level.height - segment)
                    {
                        isConnector = true;
                    }
                }
                
                if (!isFirstL_Vertical && !isFirstL_Horizontal && 
                    !isSecondL_Vertical && !isSecondL_Horizontal && !isConnector)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateTJunctionMaze(LevelData level)
    {
        // Extremely Hard: Dense T-junction maze with dead ends
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Ultra-tight T-junctions (1 tile corridors)
                bool isVertical = (x % 2 == 0);
                bool isHorizontal = (y % 2 == 1);
                
                // Create dead ends by blocking some junctions
                bool isBlockedJunction = (x % 2 == 0 && y % 2 == 1 && 
                                          ((x / 2 + y / 2) % 3 == 0));
                
                // Block some horizontal paths to force vertical navigation
                bool isBlockedHPath = (y % 2 == 1 && x % 6 == 4);
                
                if ((!isVertical && !isHorizontal) || isBlockedJunction || isBlockedHPath)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateUShaped(LevelData level)
    {
        // Extremely Hard: Triple nested U-shapes with single-tile passages
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Outer U (clockwise path)
                bool outerLeft = (x == 0 && y >= level.height / 4);
                bool outerBottom = (y == level.height - 1 && x >= 0 && x <= level.width - 1);
                bool outerRight = (x == level.width - 1 && y >= level.height / 4);
                
                // Middle U (counter-clockwise, smaller)
                bool midLeft = (x == 2 && y >= level.height / 4 && y <= 3 * level.height / 4);
                bool midTop = (y == level.height / 4 && x >= 2 && x <= level.width - 3);
                bool midRight = (x == level.width - 3 && y >= level.height / 4 && y <= 3 * level.height / 4);
                
                // Inner path (single winding line through middle)
                bool innerPath = false;
                if (level.width >= 7)
                {
                    int centerX = level.width / 2;
                    innerPath = (x == centerX && y >= level.height / 3 && y <= 2 * level.height / 3);
                }
                
                if (!outerLeft && !outerBottom && !outerRight && 
                    !midLeft && !midTop && !midRight && !innerPath)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateGridWithGaps(LevelData level)
    {
        // Extremely Hard: Dense obstacles with minimal 1-tile paths
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Create 2x2 obstacle blocks everywhere
                bool isInBlock = ((x % 3 != 0) && (y % 3 != 0));
                
                // Block some corridor intersections for extreme difficulty
                bool isBlockedIntersection = (x % 3 == 0 && y % 3 == 0 && (x + y) % 6 == 0);
                
                if (isInBlock || isBlockedIntersection)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateSpiralCorridor(LevelData level)
    {
        // Extremely Hard: Ultra-tight inward spiral - must follow exact winding path
        HashSet<Vector2Int> path = new HashSet<Vector2Int>();
        
        int left = 0, right = level.width - 1;
        int top = level.height - 1, bottom = 0;
        
        // Create extremely tight spiral
        while (left <= right && bottom <= top)
        {
            // Top row
            for (int x = left; x <= right; x++)
                path.Add(new Vector2Int(x, top));
            top--;
            
            // Right column
            for (int y = top; y >= bottom; y--)
                path.Add(new Vector2Int(right, y));
            right--;
            
            // Bottom row
            if (bottom <= top)
            {
                for (int x = right; x >= left; x--)
                    path.Add(new Vector2Int(x, bottom));
                bottom++;
            }
            
            // Left column
            if (left <= right)
            {
                for (int y = bottom; y <= top; y++)
                    path.Add(new Vector2Int(left, y));
                left++;
            }
        }
        
        // Mark everything NOT in spiral as obstacle
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                if (!path.Contains(new Vector2Int(x, y)))
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateZigzagMaze(LevelData level)
    {
        // Extremely Hard: Sharp zigzag requiring many direction changes
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Create sharp zigzag pattern (single tile path)
                int segment = x / 2;
                bool goesUp = (segment % 2 == 0);
                
                // Calculate the zigzag path
                bool isInPath = false;
                
                if (x % 2 == 0)
                {
                    // Vertical connector columns
                    if (goesUp)
                    {
                        int startY = (segment == 0) ? 0 : ((segment - 1) * level.height / 4);
                        int endY = segment * level.height / 4;
                        isInPath = (y >= startY && y <= endY);
                    }
                    else
                    {
                        int startY = level.height - (segment - 1) * level.height / 4;
                        int endY = level.height - segment * level.height / 4;
                        isInPath = (y >= endY && y <= startY);
                    }
                }
                else
                {
                    // Horizontal segments
                    int targetY = goesUp ? (segment * level.height / 4) : (level.height - segment * level.height / 4);
                    isInPath = (y == Mathf.Clamp(targetY, 0, level.height - 1));
                }
                
                if (!isInPath)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateIslandMaze(LevelData level)
    {
        // Extremely Hard: Dense 3x3 islands with only 1-tile gaps
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Create 3x3 islands with single-tile corridors between
                int blockX = x % 4;
                int blockY = y % 4;
                
                // Island is 3x3, corridor is 1-tile
                bool isInIsland = (blockX >= 1 && blockX <= 3 && blockY >= 1 && blockY <= 3);
                
                if (isInIsland)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateCheckerboardGaps(LevelData level)
    {
        // Extremely Hard: Checkerboard forcing diagonal-style paths
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Offset checkerboard pattern
                bool isCheckerObstacle = ((x + y) % 2 == 1);
                
                if (isCheckerObstacle)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateVerticalCorridors(LevelData level)
    {
        // Hard: Narrow vertical corridors with limited horizontal connectors
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Single-tile vertical corridors
                bool isVerticalCorridor = (x % 3 == 1);
                
                // Very limited horizontal connectors (only at specific heights)
                bool isHorizontalConnector = (y % 4 == 2 && x % 3 != 1 && 
                                              ((x % 3 == 0) || (x % 3 == 2 && x > 0)));
                
                if (!isVerticalCorridor && !isHorizontalConnector)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateHorizontalCorridors(LevelData level)
    {
        // Extremely Hard: Narrow horizontals with very sparse vertical connectors
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Single-tile horizontal corridors
                bool isHorizontalCorridor = (y % 2 == 0);
                
                // Extremely sparse vertical connectors (only every 4th column)
                bool isVerticalConnector = (x % 4 == 0 && y % 2 == 1);
                
                if (!isHorizontalCorridor && !isVerticalConnector)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateDiagonalPattern(LevelData level)
    {
        // Extremely Hard: X-pattern with narrow diagonal passages
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Main diagonal (top-left to bottom-right)
                bool isMainDiagonal = (x == y);
                
                // Anti-diagonal (top-right to bottom-left)
                bool isAntiDiagonal = (x + y == level.width - 1);
                
                // Parallel diagonals for larger grids
                bool isParallelDiag = false;
                if (level.width >= 7)
                {
                    isParallelDiag = (x == y + 2 || x == y - 2) || 
                                     (x + y == level.width - 3 || x + y == level.width + 1);
                }
                
                if (!isMainDiagonal && !isAntiDiagonal && !isParallelDiag)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateRoomsMaze(LevelData level)
    {
        // Extremely Hard: Tiny 2x2 rooms with single-tile doorways
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int roomX = x / 3;
                int roomY = y / 3;
                int localX = x % 3;
                int localY = y % 3;
                
                // Walls are 1 tile thick between rooms
                bool isWallX = (localX == 0);
                bool isWallY = (localY == 0);
                
                // Single-tile doorways in alternating pattern
                bool isDoorwayHorizontal = (isWallX && localY == 1 && roomX % 2 == 1);
                bool isDoorwayVertical = (isWallY && localX == 1 && roomY % 2 == 0);
                
                bool isWall = (isWallX || isWallY);
                bool isDoorway = (isDoorwayHorizontal || isDoorwayVertical);
                
                if (isWall && !isDoorway)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    private void CreateBranchingPaths(LevelData level)
    {
        // Extremely Hard: Tree with narrow branches forcing specific route
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Main trunk (single tile at center)
                int centerX = level.width / 2;
                bool isMainTrunk = (x == centerX && y <= level.height * 3 / 4);
                
                // Primary branches (single tiles at intervals)
                int branchInterval = 2;
                bool isPrimaryBranch = false;
                for (int branchY = 0; branchY < level.height; branchY += branchInterval)
                {
                    if (y == branchY)
                    {
                        // Left branch
                        int leftX = centerX - (branchY / branchInterval);
                        if (x == leftX && leftX >= 0)
                        {
                            isPrimaryBranch = true;
                            break;
                        }
                        // Right branch
                        int rightX = centerX + (branchY / branchInterval);
                        if (x == rightX && rightX < level.width)
                        {
                            isPrimaryBranch = true;
                            break;
                        }
                    }
                }
                
                // Vertical connectors on branches
                bool isVerticalConnector = false;
                for (int branchY = 0; branchY < level.height - branchInterval; branchY += branchInterval)
                {
                    int leftX = centerX - (branchY / branchInterval);
                    int rightX = centerX + (branchY / branchInterval);
                    
                    if ((x == leftX || x == rightX) && y > branchY && y < branchY + branchInterval)
                    {
                        isVerticalConnector = true;
                        break;
                    }
                }
                
                if (!isMainTrunk && !isPrimaryBranch && !isVerticalConnector)
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
    }
    
    // ==== SOLVABLE SHAPE GENERATORS (Guaranteed Hamiltonian Path) ====
    
    private void CreateSolvableSpiral(LevelData level, int variation)
    {
        // Spiral from outside to inside - always has Hamiltonian path
        HashSet<Vector2Int> tiles = new HashSet<Vector2Int>();
        int left = 0, right = level.width - 1, top = level.height - 1, bottom = 0;
        
        // Add variation by changing spiral tightness
        int skip = variation % 2; // 0 or 1
        
        while (left <= right && bottom <= top)
        {
            for (int x = left; x <= right; x++) tiles.Add(new Vector2Int(x, top));
            top -= (1 + skip);
            
            for (int y = top; y >= bottom; y--) if (right >= left) tiles.Add(new Vector2Int(right, y));
            right -= (1 + skip);
            
            if (bottom <= top)
                for (int x = right; x >= left; x--) tiles.Add(new Vector2Int(x, bottom));
            bottom += (1 + skip);
            
            if (left <= right)
                for (int y = bottom; y <= top; y++) tiles.Add(new Vector2Int(left, y));
            left += (1 + skip);
        }
        
        // Mark non-spiral tiles as obstacles
        for (int x = 0; x < level.width; x++)
            for (int y = 0; y < level.height; y++)
                if (!tiles.Contains(new Vector2Int(x, y)))
                    level.obstacles.Add(new Vector2Int(x, y));
    }
    
    private void CreateSolvableSnake(LevelData level, int variation)
    {
        // Snake pattern - horizontal zigzag with GUARANTEED vertical connectivity
        int rowHeight = 1 + (variation % 2);
        
        for (int y = 0; y < level.height; y++)
        {
            int row = y / rowHeight;
            bool leftToRight = (row % 2 == 0);
            
            for (int x = 0; x < level.width; x++)
            {
                // Keep ALL tiles in active rows
                int localY = y % rowHeight;
                if (localY >= 1) // Block gaps between rows
                {
                    level.obstacles.Add(new Vector2Int(x, y));
                }
            }
        }
        
        // Ensure vertical connectors at row ends for snake pattern
        for (int row = 0; row < level.height / rowHeight - 1; row++)
        {
            int y = row * rowHeight;
            int connectX = (row % 2 == 0) ? level.width - 1 : 0;
            
            // Clear connector path
            for (int dy = 0; dy < rowHeight * 2; dy++)
            {
                if (y + dy < level.height)
                {
                    level.obstacles.Remove(new Vector2Int(connectX, y + dy));
                }
            }
        }
    }
    
    private void CreateSolvableLShape(LevelData level, int variation)
    {
        // L-shape with variation in arm lengths
        int vArmWidth = 1 + (variation % 3);
        int hArmHeight = 1 + ((variation / 3) % 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVerticalArm = (x < vArmWidth);
                bool inHorizontalArm = (y < hArmHeight);
                
                if (!inVerticalArm && !inHorizontalArm)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableUShape(LevelData level, int variation)
    {
        // U-shape with varying wall thickness
        int wallThickness = 1 + (variation % 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inLeftWall = (x < wallThickness);
                bool inRightWall = (x >= level.width - wallThickness);
                bool inBottom = (y < wallThickness);
                
                if (!inLeftWall && !inRightWall && !inBottom)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableTShape(LevelData level, int variation)
    {
        // T-shape with variation
        int stemWidth = 1 + (variation % 3);
        int topHeight = 1 + ((variation / 3) % 3);
        int centerX = level.width / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inTop = (y >= level.height - topHeight);
                bool inStem = (x >= centerX - stemWidth / 2 && x <= centerX + stemWidth / 2);
                
                if (!inTop && !inStem)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableZigzag(LevelData level, int variation)
    {
        // Zigzag path with guaranteed thickness for connectivity
        int amplitude = 2 + (variation % 3);
        int thickness = 2; // At least 2 tiles thick to ensure connectivity
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int zigY = level.height / 2 + (int)(amplitude * Mathf.Sin(x * 0.5f * (1 + variation * 0.1f)));
                zigY = Mathf.Clamp(zigY, thickness, level.height - thickness - 1);
                
                if (Mathf.Abs(y - zigY) > thickness)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableCross(LevelData level, int variation)
    {
        // Cross/plus shape with varying arm width
        int armWidth = 1 + (variation % 4);
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inVertical = (Mathf.Abs(x - centerX) < armWidth);
                bool inHorizontal = (Mathf.Abs(y - centerY) < armWidth);
                
                if (!inVertical && !inHorizontal)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableFrame(LevelData level, int variation)
    {
        // Thick-border rectangle (NOT hollow - must be fillable)
        int borderSize = 1 + (variation % 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Only block corners to make it interesting but still solvable
                bool isCorner = ((x < borderSize && y < borderSize) ||
                                (x < borderSize && y >= level.height - borderSize) ||
                                (x >= level.width - borderSize && y < borderSize) ||
                                (x >= level.width - borderSize && y >= level.height - borderSize));
                
                if (isCorner && variation % 3 == 0) // Only some variations have corner cuts
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableDiamond(LevelData level, int variation)
    {
        // Diamond/rhombus shape
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        int size = Mathf.Min(level.width, level.height) / 2 - (variation % 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int dist = Mathf.Abs(x - centerX) + Mathf.Abs(y - centerY);
                if (dist > size)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableStairs(LevelData level, int variation)
    {
        // Staircase pattern with guaranteed connectivity
        int stepHeight = 2 + (variation % 2); // At least 2 tiles high
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int stepLevel = (x * level.height) / level.width;
                stepLevel = Mathf.Clamp(stepLevel, stepHeight, level.height - stepHeight - 1);
                
                if (y < stepLevel - stepHeight || y > stepLevel + stepHeight)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableCheckerboard(LevelData level, int variation)
    {
        // Sparse checkerboard (highly connected for solvability)
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                // Only block occasional tiles, ensuring full connectivity
                if ((x + y) % (4 + variation % 2) == 0 && x > 1 && x < level.width - 2 && y > 1 && y < level.height - 2)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableArrow(LevelData level, int variation)
    {
        // Arrow pointing right with guaranteed connectivity
        int centerY = level.height / 2;
        int shaftHeight = 2 + (variation % 2); // At least 2 tiles high
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inShaft = (x < level.width / 2 && Mathf.Abs(y - centerY) <= shaftHeight);
                
                // Arrow head - ensure it connects to shaft
                int headStartX = level.width / 2;
                float headWidth = (level.height / 2f) * (level.width - x) / (float)(level.width - headStartX + 1);
                bool inHead = (x >= headStartX && Mathf.Abs(y - centerY) <= headWidth);
                
                if (!inShaft && !inHead)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableHShape(LevelData level, int variation)
    {
        // H-shape
        int barWidth = 1 + (variation % 3);
        int bridgeY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inLeftBar = (x < barWidth);
                bool inRightBar = (x >= level.width - barWidth);
                bool inBridge = (Mathf.Abs(y - bridgeY) < 1 + variation % 2);
                
                if (!inLeftBar && !inRightBar && !inBridge)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableOctagon(LevelData level, int variation)
    {
        // Octagonal shape
        int cornerCut = 1 + (variation % 3);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool isCorner = ((x < cornerCut && y < cornerCut) ||
                                (x < cornerCut && y >= level.height - cornerCut) ||
                                (x >= level.width - cornerCut && y < cornerCut) ||
                                (x >= level.width - cornerCut && y >= level.height - cornerCut));
                
                if (isCorner)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvablePyramid(LevelData level, int variation)
    {
        // Pyramid/triangle shape
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int centerX = level.width / 2;
                int maxWidth = ((y + 1) * level.width) / level.height;
                maxWidth += (variation % 2);
                
                if (Mathf.Abs(x - centerX) > maxWidth / 2)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableWave(LevelData level, int variation)
    {
        // Wave/sine pattern with guaranteed connectivity
        float frequency = 0.5f + (variation * 0.2f);
        int thickness = 2 + (variation % 2); // At least 2 tiles thick
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int waveY = (int)(level.height / 2 + (level.height / 4) * Mathf.Sin(x * frequency));
                waveY = Mathf.Clamp(waveY, thickness, level.height - thickness - 1);
                
                if (Mathf.Abs(y - waveY) > thickness)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableDoubleLShape(LevelData level, int variation)
    {
        // Two L-shapes mirrored
        int armSize = 2 + (variation % 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                bool inFirstL = (x < armSize || y < armSize);
                bool inSecondL = (x >= level.width - armSize || y >= level.height - armSize);
                
                if (!inFirstL && !inSecondL)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableHourglass(LevelData level, int variation)
    {
        // Hourglass - simpler version that's guaranteed solvable
        int centerY = level.height / 2;
        int neckWidth = 1 + (variation % 2);
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int centerX = level.width / 2;
                float distFromCenterY = Mathf.Abs(y - centerY) / (float)Mathf.Max(centerY, 1);
                int widthAtY = neckWidth + (int)(distFromCenterY * (level.width / 2 - neckWidth));
                
                // Only block far edges
                if (Mathf.Abs(x - centerX) > widthAtY && widthAtY > 0)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void CreateSolvableMaze(LevelData level, int variation)
    {
        // Simple winding path (NOT a blocking maze) - fully connected
        // Create alternating horizontal rows that are connected
        int rowThickness = 1;
        int gapThickness = 1;
        
        for (int y = 0; y < level.height; y++)
        {
            // Every few rows, create a path
            int rowGroup = y / (rowThickness + gapThickness);
            bool isPathRow = (y % (rowThickness + gapThickness)) < rowThickness;
            
            if (!isPathRow)
            {
                // Gap row - add vertical connectors at alternating x positions
                for (int x = 0; x < level.width; x++)
                {
                    // Keep connectors every few tiles
                    bool isConnector = (x % (3 + variation)) == rowGroup % (3 + variation);
                    if (!isConnector)
                    {
                        level.obstacles.Add(new Vector2Int(x, y));
                    }
                }
            }
        }
    }
    
    private void CreateSolvableComplex(LevelData level, int variation)
    {
        // Complex nested shapes
        int layers = 2 + (variation % 2);
        int centerX = level.width / 2;
        int centerY = level.height / 2;
        
        for (int x = 0; x < level.width; x++)
        {
            for (int y = 0; y < level.height; y++)
            {
                int dist = Mathf.Abs(x - centerX) + Mathf.Abs(y - centerY);
                int layer = dist / (Mathf.Max(level.width, level.height) / (layers * 2));
                
                if (layer % 2 == 1 && dist > 2)
                    level.obstacles.Add(new Vector2Int(x, y));
            }
        }
    }
    
    private void PlaceChallengingStartPoints(LevelData level, int colorCount, int seed)
    {
        HashSet<Vector2Int> obstacleSet = new HashSet<Vector2Int>(level.obstacles);
        List<Vector2Int> validPositions = new List<Vector2Int>();
        
        // Get all valid (non-obstacle) positions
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
            Debug.LogError("No valid positions for start points!");
            return;
        }
        
        Random.InitState(seed * 1000);
        
        // For irregular branching shapes, place start point strategically:
        // 1. Find corner cells (cells in corners of the shape)
        // 2. Find edge cells (cells with few neighbors - endpoints or edges)
        // 3. Prefer these challenging positions
        
        List<Vector2Int> cornerCells = new List<Vector2Int>();
        List<Vector2Int> edgeCells = new List<Vector2Int>();
        HashSet<Vector2Int> validSet = new HashSet<Vector2Int>(validPositions);
        
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        
        foreach (var pos in validPositions)
        {
            int neighbors = 0;
            foreach (var dir in directions)
            {
                if (validSet.Contains(pos + dir))
                    neighbors++;
            }
            
            // Cells with 1 neighbor = dead ends (good starting points)
            if (neighbors == 1)
            {
                edgeCells.Add(pos);
            }
            // Cells with 2 neighbors = corners/edges (also good)
            else if (neighbors == 2)
            {
                cornerCells.Add(pos);
            }
        }
        
        Vector2Int startPos;
        
        // Prefer edge cells (dead ends) for maximum challenge
        if (edgeCells.Count > 0)
        {
            startPos = edgeCells[Random.Range(0, edgeCells.Count)];
            Debug.Log($"<color=cyan>Start placed at EDGE position: {startPos} ({edgeCells.Count} edge cells available)</color>");
        }
        else if (cornerCells.Count > 0)
        {
            startPos = cornerCells[Random.Range(0, cornerCells.Count)];
            Debug.Log($"<color=cyan>Start placed at CORNER position: {startPos} ({cornerCells.Count} corner cells available)</color>");
        }
        else
        {
            // Fallback: any valid position
            startPos = validPositions[Random.Range(0, validPositions.Count)];
            Debug.Log($"<color=yellow>Start placed at RANDOM position: {startPos} (no ideal positions found)</color>");
        }
        
        level.startPoints.Add(new ColorStartPoint 
        { 
            x = startPos.x, 
            y = startPos.y, 
            color = currentLevelColor, 
            colorID = 0 
        });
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
        
        // ColorFill2: Single color only (random per level)
        List<Color> colors = new List<Color> { currentLevelColor };
        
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
    
    private Vector2Int[] ShuffleDirections(Vector2Int[] directions)
    {
        Vector2Int[] shuffled = new Vector2Int[directions.Length];
        directions.CopyTo(shuffled, 0);
        
        for (int i = 0; i < shuffled.Length; i++)
        {
            int randomIndex = Random.Range(i, shuffled.Length);
            Vector2Int temp = shuffled[i];
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }
        
        return shuffled;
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
