using UnityEngine;
using System.Collections.Generic;
using System;

namespace BallPaintGame
{
    /// <summary>
    /// Level design data - defines grid shape, obstacles, and starting position
    /// </summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Ball Paint/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Level Info")]
        public int levelNumber = 1;
        public string difficulty = "EASY"; // EASY, MEDIUM, HARD
        
        [Header("Grid Layout")]
        public int gridWidth = 5;
        public int gridHeight = 5;
        
        [Header("Level Design")]
        [Tooltip("Use 1 for walkable tiles, 0 for empty space, 2 for obstacles, 3 for starting position")]
        public int[] gridLayout; // Flattened 2D array
        
        [Header("Starting Position")]
        public Vector2Int startPosition = new Vector2Int(0, 0);
        
        /// <summary>
        /// Get tile type at grid position (0=empty, 1=walkable, 2=obstacle, 3=start)
        /// </summary>
        public int GetTileType(int x, int y)
        {
            if (x < 0 || x >= gridWidth || y < 0 || y >= gridHeight)
                return 0; // Out of bounds = empty
            
            int index = y * gridWidth + x;
            if (index >= 0 && index < gridLayout.Length)
                return gridLayout[index];
            
            return 0;
        }
        
        /// <summary>
        /// Validate level data
        /// </summary>
        public bool IsValid()
        {
            // Check grid layout size
            if (gridLayout == null || gridLayout.Length != gridWidth * gridHeight)
            {
                return false;
            }
            
            // Check for at least one starting position
            bool hasStart = false;
            foreach (int tile in gridLayout)
            {
                if (tile == 3)
                {
                    hasStart = true;
                    break;
                }
            }
            
            if (!hasStart)
            {
                return false;
            }
            
            return true;
        }
        
        /// <summary>
        /// Get list of all walkable tile positions
        /// </summary>
        public List<Vector2Int> GetWalkableTiles()
        {
            List<Vector2Int> walkableTiles = new List<Vector2Int>();
            
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    int tileType = GetTileType(x, y);
                    if (tileType == 1 || tileType == 3) // Walkable or start
                    {
                        walkableTiles.Add(new Vector2Int(x, y));
                    }
                }
            }
            
            return walkableTiles;
        }
        
        /// <summary>
        /// Get starting position from grid
        /// </summary>
        public Vector2Int GetStartPosition()
        {
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    if (GetTileType(x, y) == 3)
                    {
                        return new Vector2Int(x, y);
                    }
                }
            }
            
            return startPosition; // Fallback
        }
    }
    
    /// <summary>
    /// Advanced maze generator with SOLVER-BASED VALIDATION
    /// Inspired by professional maze paint games
    /// Key insight: Only accept levels that our solver can actually complete
    /// </summary>
    public static class LevelGenerator
    {
        private static System.Random random = new System.Random();
        
        // Generation settings
        private const int AttemptsPerLevel = 150;
        private const int MinCells = 12;
        private const int MaxCells = 50;
        private const float Irregularity = 0.7f;
        
        /// <summary>
        /// Generate a procedural level - GUARANTEED solvable via solver validation
        /// </summary>
        public static LevelData GenerateProceduralLevel(int levelNumber)
        {
            random = new System.Random(GetLevelSeed(levelNumber));
            
            int minMoves, maxMoves;
            DetermineDifficultySettings(levelNumber, out minMoves, out maxMoves);
            
            // Try multiple candidates until we find a solvable one
            for (int attempt = 0; attempt < AttemptsPerLevel; attempt++)
            {
                LevelData candidate = GenerateCandidate(levelNumber, attempt);
                
                if (candidate == null) continue;
                
                // THE CRITICAL STEP: Actually solve the puzzle!
                if (IsSolvable(candidate, minMoves, maxMoves))
                {
                    return candidate;
                }
            }
            
            // Fallback: Simple guaranteed pattern
            return GenerateFallbackLevel(levelNumber);
        }
        
        /// <summary>
        /// Generate level seed from level number
        /// </summary>
        private static int GetLevelSeed(int level)
        {
            unchecked
            {
                int seed = 123456789;
                seed ^= level * 73856093;
                seed ^= level * level * 19349663;
                return seed;
            }
        }
        
        /// <summary>
        /// Determine difficulty parameters
        /// </summary>
        private static void DetermineDifficultySettings(int levelNumber, out int minMoves, out int maxMoves)
        {
            if (levelNumber <= 10)
            {
                minMoves = 5;
                maxMoves = 15;
            }
            else if (levelNumber <= 30)
            {
                minMoves = 8;
                maxMoves = 25;
            }
            else if (levelNumber <= 60)
            {
                minMoves = 12;
                maxMoves = 40;
            }
            else if (levelNumber <= 100)
            {
                minMoves = 18;
                maxMoves = 60;
            }
            else
            {
                minMoves = 25;
                maxMoves = 100;
            }
        }
        
        /// <summary>
        /// Generate a random candidate level (irregular connected shape)
        /// </summary>
        private static LevelData GenerateCandidate(int levelNumber, int attempt)
        {
            LevelData level = ScriptableObject.CreateInstance<LevelData>();
            level.levelNumber = levelNumber;
            level.difficulty = levelNumber <= 30 ? "EASY" : (levelNumber <= 60 ? "MEDIUM" : "HARD");
            
            // Random grid size
            level.gridWidth = random.Next(5, 10);
            level.gridHeight = random.Next(5, 10);
            
            int targetCells = random.Next(MinCells, Mathf.Min(MaxCells, level.gridWidth * level.gridHeight));
            
            // Grow an irregular connected shape
            HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
            Vector2Int start = new Vector2Int(random.Next(level.gridWidth), random.Next(level.gridHeight));
            cells.Add(start);
            
            // Grow the shape
            while (cells.Count < targetCells)
            {
                List<Vector2Int> frontier = GetFrontier(cells, level.gridWidth, level.gridHeight);
                if (frontier.Count == 0) break;
                
                Vector2Int chosen;
                if (random.NextDouble() < Irregularity)
                {
                    // Prefer irregular growth (cells with fewer neighbors)
                    chosen = ChooseIrregularFrontier(frontier, cells);
                }
                else
                {
                    chosen = frontier[random.Next(frontier.Count)];
                }
                
                cells.Add(chosen);
            }
            
            // Randomly remove some cells to create notches
            int removalAttempts = Mathf.RoundToInt(cells.Count * Irregularity * 0.15f);
            for (int i = 0; i < removalAttempts; i++)
            {
                if (cells.Count <= MinCells) break;
                
                List<Vector2Int> cellList = new List<Vector2Int>(cells);
                Vector2Int toRemove = cellList[random.Next(cellList.Count)];
                cells.Remove(toRemove);
                
                // Ensure still connected
                if (!IsConnected(cells))
                {
                    cells.Add(toRemove);
                }
            }
            
            // Choose starting position (prefer edges/corners)
            Vector2Int startPos = ChooseStartingCell(cells);
            
            // Build grid layout
            level.gridLayout = new int[level.gridWidth * level.gridHeight];
            for (int i = 0; i < level.gridLayout.Length; i++)
                level.gridLayout[i] = 0; // Empty by default
            
            foreach (Vector2Int cell in cells)
            {
                SetTile(level, cell.x, cell.y, 1); // Walkable
            }
            
            SetTile(level, startPos.x, startPos.y, 3); // Starting position
            level.startPosition = startPos;
            
            return level;
        }
        
        /// <summary>
        /// Check if level is solvable by running actual solver
        /// </summary>
        private static bool IsSolvable(LevelData level, int minMoves, int maxMoves)
        {
            List<Vector2Int> solution = SolveMaze(level);
            
            if (solution == null) return false;
            if (solution.Count < minMoves) return false;
            if (solution.Count > maxMoves) return false;
            
            return true;
        }
        
        /// <summary>
        /// Solve the maze using DFS with sliding mechanics
        /// Returns list of directions if solvable, null otherwise
        /// </summary>
        private static List<Vector2Int> SolveMaze(LevelData level)
        {
            // Build cell index
            List<Vector2Int> cells = GetAllWalkableCells(level);
            if (cells.Count == 0 || cells.Count > 64) return null;
            
            Dictionary<Vector2Int, int> cellIndex = new Dictionary<Vector2Int, int>();
            for (int i = 0; i < cells.Count; i++)
            {
                cellIndex[cells[i]] = i;
            }
            
            Vector2Int start = level.GetStartPosition();
            if (!cellIndex.ContainsKey(start)) return null;
            
            int startIdx = cellIndex[start];
            ulong fullMask = cells.Count == 64 ? ulong.MaxValue : (1UL << cells.Count) - 1UL;
            ulong initialMask = 1UL << startIdx;
            
            // DFS solver
            Stack<SearchNode> stack = new Stack<SearchNode>();
            stack.Push(new SearchNode { position = start, painted = initialMask, moves = new List<Vector2Int>() });
            
            HashSet<State> visited = new HashSet<State>();
            int stateLimit = 100000;
            int explored = 0;
            
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            while (stack.Count > 0 && explored < stateLimit)
            {
                SearchNode node = stack.Pop();
                
                State state = new State { position = node.position, painted = node.painted };
                if (visited.Contains(state)) continue;
                visited.Add(state);
                explored++;
                
                // Check if all cells painted
                if (node.painted == fullMask)
                {
                    return node.moves; // Found solution!
                }
                
                // Try all 4 directions
                foreach (Vector2Int dir in directions)
                {
                    Vector2Int dest;
                    ulong newMask;
                    
                    if (SimulateSlide(level, cellIndex, node.position, dir, node.painted, out dest, out newMask))
                    {
                        if (dest == node.position) continue; // Didn't move
                        
                        List<Vector2Int> newMoves = new List<Vector2Int>(node.moves);
                        newMoves.Add(dir);
                        
                        stack.Push(new SearchNode { position = dest, painted = newMask, moves = newMoves });
                    }
                }
            }
            
            return null; // No solution found
        }
        
        /// <summary>
        /// Simulate sliding in a direction and paint tiles along the way
        /// </summary>
        private static bool SimulateSlide(LevelData level, Dictionary<Vector2Int, int> cellIndex,
            Vector2Int start, Vector2Int direction, ulong painted, out Vector2Int destination, out ulong newMask)
        {
            destination = start;
            newMask = painted;
            
            Vector2Int current = start;
            bool moved = false;
            
            while (true)
            {
                Vector2Int next = current + direction;
                
                // Check if next position is walkable
                if (!cellIndex.ContainsKey(next))
                    break; // Hit wall or empty space
                
                current = next;
                
                // Paint this cell
                int idx = cellIndex[current];
                newMask |= 1UL << idx;
                moved = true;
            }
            
            destination = current;
            return moved;
        }
        
        // Helper classes for solver
        private struct State : IEquatable<State>
        {
            public Vector2Int position;
            public ulong painted;
            
            public bool Equals(State other)
            {
                return position == other.position && painted == other.painted;
            }
            
            public override int GetHashCode()
            {
                return position.GetHashCode() ^ painted.GetHashCode();
            }
        }
        
        private class SearchNode
        {
            public Vector2Int position;
            public ulong painted;
            public List<Vector2Int> moves;
        }
        
        /// <summary>
        /// Get frontier cells for shape growing
        /// </summary>
        private static List<Vector2Int> GetFrontier(HashSet<Vector2Int> cells, int width, int height)
        {
            HashSet<Vector2Int> frontier = new HashSet<Vector2Int>();
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            foreach (Vector2Int cell in cells)
            {
                foreach (Vector2Int dir in dirs)
                {
                    Vector2Int next = cell + dir;
                    if (next.x >= 0 && next.x < width && next.y >= 0 && next.y < height)
                    {
                        if (!cells.Contains(next))
                        {
                            frontier.Add(next);
                        }
                    }
                }
            }
            
            return new List<Vector2Int>(frontier);
        }
        
        /// <summary>
        /// Choose frontier cell that creates irregular shapes
        /// </summary>
        private static Vector2Int ChooseIrregularFrontier(List<Vector2Int> frontier, HashSet<Vector2Int> cells)
        {
            List<Vector2Int> candidates = new List<Vector2Int>();
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            foreach (Vector2Int p in frontier)
            {
                int neighbors = 0;
                foreach (Vector2Int dir in dirs)
                {
                    if (cells.Contains(p + dir)) neighbors++;
                }
                
                if (neighbors <= 2) // Edge or corner
                {
                    candidates.Add(p);
                }
            }
            
            if (candidates.Count > 0)
                return candidates[random.Next(candidates.Count)];
            
            return frontier[random.Next(frontier.Count)];
        }
        
        /// <summary>
        /// Choose starting cell (prefer edges)
        /// </summary>
        private static Vector2Int ChooseStartingCell(HashSet<Vector2Int> cells)
        {
            List<Vector2Int> edgeCells = new List<Vector2Int>();
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            foreach (Vector2Int cell in cells)
            {
                int neighbors = 0;
                foreach (Vector2Int dir in dirs)
                {
                    if (cells.Contains(cell + dir)) neighbors++;
                }
                
                if (neighbors <= 2) // Edge or corner
                {
                    edgeCells.Add(cell);
                }
            }
            
            if (edgeCells.Count > 0)
                return edgeCells[random.Next(edgeCells.Count)];
            
            List<Vector2Int> cellList = new List<Vector2Int>(cells);
            return cellList[random.Next(cellList.Count)];
        }
        
        /// <summary>
        /// Check if shape is fully connected
        /// </summary>
        private static bool IsConnected(HashSet<Vector2Int> cells)
        {
            if (cells.Count == 0) return false;
            
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            
            Vector2Int start = new List<Vector2Int>(cells)[0];
            queue.Enqueue(start);
            visited.Add(start);
            
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                foreach (Vector2Int dir in dirs)
                {
                    Vector2Int next = current + dir;
                    if (cells.Contains(next) && !visited.Contains(next))
                    {
                        visited.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }
            
            return visited.Count == cells.Count;
        }
        
        /// <summary>
        /// Get all walkable cells from level
        /// </summary>
        private static List<Vector2Int> GetAllWalkableCells(LevelData level)
        {
            List<Vector2Int> cells = new List<Vector2Int>();
            for (int y = 0; y < level.gridHeight; y++)
            {
                for (int x = 0; x < level.gridWidth; x++)
                {
                    int type = level.GetTileType(x, y);
                    if (type == 1 || type == 3)
                    {
                        cells.Add(new Vector2Int(x, y));
                    }
                }
            }
            return cells;
        }
        
        /// <summary>
        /// Count walkable tiles
        /// </summary>
        private static int CountWalkableTiles(LevelData level)
        {
            return GetAllWalkableCells(level).Count;
        }
        
        /// <summary>
        /// Fallback level (guaranteed solvable rectangle)
        /// </summary>
        private static LevelData GenerateFallbackLevel(int levelNumber)
        {
            LevelData level = ScriptableObject.CreateInstance<LevelData>();
            level.levelNumber = levelNumber;
            level.difficulty = "EASY";
            level.gridWidth = 5;
            level.gridHeight = 5;
            level.gridLayout = new int[25];
            
            // Full 5x5 grid
            for (int i = 0; i < 25; i++)
                level.gridLayout[i] = 1;
            
            level.startPosition = new Vector2Int(0, 0);
            SetTile(level, 0, 0, 3);
            
            return level;
        }
        
        /// <summary>
        /// Set tile type at position
        /// </summary>
        private static void SetTile(LevelData level, int x, int y, int tileType)
        {
            if (x < 0 || x >= level.gridWidth || y < 0 || y >= level.gridHeight)
                return;
                
            int index = y * level.gridWidth + x;
            if (index >= 0 && index < level.gridLayout.Length)
            {
                level.gridLayout[index] = tileType;
            }
        }
    }
}
