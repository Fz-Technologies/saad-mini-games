namespace MiniGame_WordConnect
{
    using System.Collections.Generic;
    using UnityEngine;

    public class LevelGenerator : MonoBehaviour
    {
        private enum Direction
        {
            Right,
            Down,
            DiagonalDownRight,
            DiagonalDownLeft,
            Left,
            Up,
            DiagonalUpRight,
            DiagonalUpLeft
        }

        private static readonly int[] dirRow = { 0, 1, 1, 1, 0, -1, -1, -1 };
        private static readonly int[] dirCol = { 1, 0, 1, -1, -1, 0, 1, -1 };

        public LevelData GenerateLevel(int levelNumber, List<string> usedWordsThisLevel)
        {
            // Determine grid size and word count based on level
            int gridSize, wordCount, minLength, maxLength;
            GetLevelParameters(levelNumber, out gridSize, out wordCount, out minLength, out maxLength);

            LevelData levelData = new LevelData(levelNumber, gridSize, gridSize);

            // Get random words that haven't been used
            List<string> selectedWords = WordBank.GetRandomWords(wordCount * 3, usedWordsThisLevel);
            
            // Filter words by length requirements
            selectedWords = FilterWordsByLength(selectedWords, minLength, maxLength, wordCount * 2);

            // Try to place each word in the grid
            int placedCount = 0;
            foreach (string word in selectedWords)
            {
                if (placedCount >= wordCount) break;
                
                bool placed = TryPlaceWord(levelData, word);
                if (placed)
                {
                    levelData.targetWords.Add(word);
                    usedWordsThisLevel.Add(word);
                    placedCount++;
                }
            }

            // If we couldn't place enough words, try with shorter words
            if (levelData.targetWords.Count < wordCount)
            {
                List<string> shorterWords = WordBank.GetRandomWords(wordCount * 2, usedWordsThisLevel);
                foreach (string word in shorterWords)
                {
                    if (levelData.targetWords.Count >= wordCount) break;
                    if (word.Length <= 5 && !levelData.targetWords.Contains(word))
                    {
                        bool placed = TryPlaceWord(levelData, word);
                        if (placed)
                        {
                            levelData.targetWords.Add(word);
                            usedWordsThisLevel.Add(word);
                        }
                    }
                }
            }

            // Fill empty cells with random letters
            FillEmptyCells(levelData);

            return levelData;
        }

        private void GetLevelParameters(int level, out int gridSize, out int wordCount, out int minLength, out int maxLength)
        {
            if (level <= 3)
            {
                gridSize = 5;
                wordCount = 3;
                minLength = 3;
                maxLength = 4;
            }
            else if (level <= 6)
            {
                gridSize = 6;
                wordCount = 4;
                minLength = 3;
                maxLength = 5;
            }
            else if (level <= 10)
            {
                gridSize = 7;
                wordCount = 5;
                minLength = 4;
                maxLength = 6;
            }
            else if (level <= 15)
            {
                gridSize = 8;
                wordCount = 6;
                minLength = 4;
                maxLength = 7;
            }
            else
            {
                gridSize = 8;
                wordCount = Mathf.Min(6 + (level - 15) / 5, 8);
                minLength = 4;
                maxLength = 8;
            }
        }

        private List<string> FilterWordsByLength(List<string> words, int minLength, int maxLength, int targetCount)
        {
            List<string> filtered = new List<string>();
            foreach (string word in words)
            {
                if (word.Length >= minLength && word.Length <= maxLength)
                {
                    filtered.Add(word);
                }
            }

            // If we don't have enough words, add some that are close to the range
            if (filtered.Count < targetCount)
            {
                foreach (string word in words)
                {
                    if (!filtered.Contains(word) && filtered.Count < targetCount)
                    {
                        filtered.Add(word);
                    }
                }
            }

            return filtered;
        }

        private bool TryPlaceWord(LevelData levelData, string word)
        {
            int maxAttempts = 200;
            System.Random random = new System.Random();

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                int startRow = random.Next(levelData.gridRows);
                int startCol = random.Next(levelData.gridCols);
                int dirIndex = random.Next(8);

                if (CanPlaceWord(levelData, word, startRow, startCol, dirIndex))
                {
                    PlaceWord(levelData, word, startRow, startCol, dirIndex);
                    return true;
                }
            }

            return false;
        }

        private bool CanPlaceWord(LevelData levelData, string word, int startRow, int startCol, int dirIndex)
        {
            int row = startRow;
            int col = startCol;

            for (int i = 0; i < word.Length; i++)
            {
                // Check if position is within bounds
                if (row < 0 || row >= levelData.gridRows || col < 0 || col >= levelData.gridCols)
                {
                    return false;
                }

                // Check if cell is empty or has the same letter (intersection)
                char currentCell = levelData.grid[row, col];
                if (currentCell != ' ' && currentCell != word[i])
                {
                    return false;
                }

                row += dirRow[dirIndex];
                col += dirCol[dirIndex];
            }

            return true;
        }

        private void PlaceWord(LevelData levelData, string word, int startRow, int startCol, int dirIndex)
        {
            int row = startRow;
            int col = startCol;

            for (int i = 0; i < word.Length; i++)
            {
                levelData.grid[row, col] = word[i];
                row += dirRow[dirIndex];
                col += dirCol[dirIndex];
            }
        }

        private void FillEmptyCells(LevelData levelData)
        {
            System.Random random = new System.Random();
            string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int r = 0; r < levelData.gridRows; r++)
            {
                for (int c = 0; c < levelData.gridCols; c++)
                {
                    if (levelData.grid[r, c] == ' ')
                    {
                        levelData.grid[r, c] = alphabet[random.Next(alphabet.Length)];
                    }
                }
            }
        }
    }
}
