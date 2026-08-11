using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Generates valid Sudoku puzzles with different difficulty levels
    /// Completely isolated for mini game
    /// </summary>
    public class SudokuPuzzleGenerator
    {
        private System.Random random;
        
        public enum Difficulty
        {
            Easy,      // 36-40 clues (41-45 removed)
            Medium,    // 30-35 clues (46-51 removed)
            Hard       // 22-29 clues (52-59 removed)
        }

        public SudokuPuzzleGenerator(int seed = -1)
        {
            random = seed == -1 ? new System.Random() : new System.Random(seed);
        }

        /// <summary>
        /// Generate a new puzzle with the specified difficulty
        /// Returns puzzle (with empty cells as 0) and solution
        /// </summary>
        public (int[,] puzzle, int[,] solution) GeneratePuzzle(Difficulty difficulty)
        {
            // Generate a complete valid solution
            int[,] solution = GenerateCompleteSolution();
            
            // Create a copy for the puzzle
            int[,] puzzle = (int[,])solution.Clone();
            
            // Remove numbers based on difficulty
            int numbersToRemove = GetNumbersToRemove(difficulty);
            RemoveNumbers(puzzle, numbersToRemove);
            
            return (puzzle, solution);
        }

        /// <summary>
        /// Generate a complete valid Sudoku solution
        /// </summary>
        private int[,] GenerateCompleteSolution()
        {
            int[,] board = new int[9, 9];
            
            // Fill diagonal 3x3 boxes first (they don't affect each other)
            FillDiagonalBoxes(board);
            
            // Fill remaining cells using backtracking
            FillRemaining(board, 0, 3);
            
            return board;
        }

        /// <summary>
        /// Fill the three diagonal 3x3 boxes
        /// </summary>
        private void FillDiagonalBoxes(int[,] board)
        {
            for (int box = 0; box < 9; box += 3)
            {
                FillBox(board, box, box);
            }
        }

        /// <summary>
        /// Fill a 3x3 box with random numbers
        /// </summary>
        private void FillBox(int[,] board, int row, int col)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            
            // Shuffle numbers
            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }
            
            int numIndex = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[row + i, col + j] = numbers[numIndex++];
                }
            }
        }

        /// <summary>
        /// Fill remaining cells using backtracking
        /// </summary>
        private bool FillRemaining(int[,] board, int row, int col)
        {
            // Move to next row if we've reached the end of current row
            if (col >= 9)
            {
                row++;
                col = 0;
            }
            
            // If we've filled all rows, we're done
            if (row >= 9)
                return true;
            
            // Skip cells that are already filled (diagonal boxes)
            if (board[row, col] != 0)
                return FillRemaining(board, row, col + 1);
            
            // Try numbers 1-9 in random order
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            
            // Shuffle numbers for randomness
            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }
            
            foreach (int num in numbers)
            {
                if (IsSafe(board, row, col, num))
                {
                    board[row, col] = num;
                    
                    if (FillRemaining(board, row, col + 1))
                        return true;
                    
                    board[row, col] = 0; // Backtrack
                }
            }
            
            return false;
        }

        /// <summary>
        /// Check if it's safe to place a number at position
        /// </summary>
        private bool IsSafe(int[,] board, int row, int col, int num)
        {
            // Check row
            for (int c = 0; c < 9; c++)
            {
                if (board[row, c] == num)
                    return false;
            }
            
            // Check column
            for (int r = 0; r < 9; r++)
            {
                if (board[r, col] == num)
                    return false;
            }
            
            // Check 3x3 box
            int boxStartRow = row - row % 3;
            int boxStartCol = col - col % 3;
            
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (board[boxStartRow + r, boxStartCol + c] == num)
                        return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// Remove numbers from the complete solution based on difficulty
        /// </summary>
        private void RemoveNumbers(int[,] puzzle, int count)
        {
            List<(int row, int col)> positions = new List<(int, int)>();
            
            // Create list of all positions
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    positions.Add((r, c));
                }
            }
            
            // Shuffle positions
            for (int i = positions.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = positions[i];
                positions[i] = positions[j];
                positions[j] = temp;
            }
            
            // Remove numbers from shuffled positions
            for (int i = 0; i < count && i < positions.Count; i++)
            {
                puzzle[positions[i].row, positions[i].col] = 0;
            }
        }

        /// <summary>
        /// Get number of cells to remove based on difficulty
        /// </summary>
        private int GetNumbersToRemove(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return random.Next(41, 46); // 36-40 clues remain
                case Difficulty.Medium:
                    return random.Next(46, 52); // 30-35 clues remain
                case Difficulty.Hard:
                    return random.Next(52, 60); // 22-29 clues remain
                default:
                    return 45;
            }
        }

        /// <summary>
        /// Debug: Print board to console
        /// </summary>
        public static void PrintBoard(int[,] board)
        {
            string output = "\n";
            for (int r = 0; r < 9; r++)
            {
                if (r % 3 == 0 && r != 0)
                    output += "------+-------+------\n";
                
                for (int c = 0; c < 9; c++)
                {
                    if (c % 3 == 0 && c != 0)
                        output += "| ";
                    
                    output += (board[r, c] == 0 ? "." : board[r, c].ToString()) + " ";
                }
                output += "\n";
            }
            Debug.Log(output);
        }
    }
}
