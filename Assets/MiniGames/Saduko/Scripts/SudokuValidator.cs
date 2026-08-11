using UnityEngine;
using System.Collections.Generic;

namespace MiniGames.Saduko
{
    /// <summary>
    /// Validates Sudoku board state and detects conflicts
    /// Completely isolated for mini game
    /// </summary>
    public class SudokuValidator
    {
        /// <summary>
        /// Check if the current board state is valid (no conflicts)
        /// </summary>
        public static bool IsValidState(int[,] board)
        {
            // Check all rows
            for (int row = 0; row < 9; row++)
            {
                if (!IsValidRow(board, row))
                    return false;
            }
            
            // Check all columns
            for (int col = 0; col < 9; col++)
            {
                if (!IsValidColumn(board, col))
                    return false;
            }
            
            // Check all 3x3 boxes
            for (int boxRow = 0; boxRow < 3; boxRow++)
            {
                for (int boxCol = 0; boxCol < 3; boxCol++)
                {
                    if (!IsValidBox(board, boxRow * 3, boxCol * 3))
                        return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// Check if the board is completely solved
        /// </summary>
        public static bool IsSolved(int[,] board)
        {
            // First check if all cells are filled
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] == 0)
                        return false;
                }
            }
            
            // Then check if it's valid
            return IsValidState(board);
        }

        /// <summary>
        /// Check if a row is valid (no duplicate non-zero numbers)
        /// </summary>
        private static bool IsValidRow(int[,] board, int row)
        {
            HashSet<int> seen = new HashSet<int>();
            
            for (int col = 0; col < 9; col++)
            {
                int value = board[row, col];
                if (value != 0)
                {
                    if (seen.Contains(value))
                        return false;
                    seen.Add(value);
                }
            }
            
            return true;
        }

        /// <summary>
        /// Check if a column is valid (no duplicate non-zero numbers)
        /// </summary>
        private static bool IsValidColumn(int[,] board, int col)
        {
            HashSet<int> seen = new HashSet<int>();
            
            for (int row = 0; row < 9; row++)
            {
                int value = board[row, col];
                if (value != 0)
                {
                    if (seen.Contains(value))
                        return false;
                    seen.Add(value);
                }
            }
            
            return true;
        }

        /// <summary>
        /// Check if a 3x3 box is valid (no duplicate non-zero numbers)
        /// </summary>
        private static bool IsValidBox(int[,] board, int startRow, int startCol)
        {
            HashSet<int> seen = new HashSet<int>();
            
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int value = board[startRow + r, startCol + c];
                    if (value != 0)
                    {
                        if (seen.Contains(value))
                            return false;
                        seen.Add(value);
                    }
                }
            }
            
            return true;
        }

        /// <summary>
        /// Get cells that conflict with a specific cell
        /// Returns list of (row, col) pairs
        /// </summary>
        public static List<(int row, int col)> GetConflictingCells(int[,] board, int row, int col)
        {
            List<(int, int)> conflicts = new List<(int, int)>();
            int value = board[row, col];
            
            if (value == 0)
                return conflicts;
            
            // Check row for duplicates
            for (int c = 0; c < 9; c++)
            {
                if (c != col && board[row, c] == value)
                {
                    conflicts.Add((row, c));
                }
            }
            
            // Check column for duplicates
            for (int r = 0; r < 9; r++)
            {
                if (r != row && board[r, col] == value)
                {
                    conflicts.Add((r, col));
                }
            }
            
            // Check 3x3 box for duplicates
            int boxStartRow = (row / 3) * 3;
            int boxStartCol = (col / 3) * 3;
            
            for (int r = boxStartRow; r < boxStartRow + 3; r++)
            {
                for (int c = boxStartCol; c < boxStartCol + 3; c++)
                {
                    if ((r != row || c != col) && board[r, c] == value)
                    {
                        if (!conflicts.Contains((r, c)))
                            conflicts.Add((r, c));
                    }
                }
            }
            
            return conflicts;
        }

        /// <summary>
        /// Check if a specific cell has any conflicts
        /// </summary>
        public static bool HasConflict(int[,] board, int row, int col)
        {
            return GetConflictingCells(board, row, col).Count > 0;
        }

        /// <summary>
        /// Check if placing a number at position would be valid
        /// </summary>
        public static bool IsValidPlacement(int[,] board, int row, int col, int number)
        {
            if (number < 1 || number > 9)
                return false;
            
            // Check row
            for (int c = 0; c < 9; c++)
            {
                if (c != col && board[row, c] == number)
                    return false;
            }
            
            // Check column
            for (int r = 0; r < 9; r++)
            {
                if (r != row && board[r, col] == number)
                    return false;
            }
            
            // Check 3x3 box
            int boxStartRow = (row / 3) * 3;
            int boxStartCol = (col / 3) * 3;
            
            for (int r = boxStartRow; r < boxStartRow + 3; r++)
            {
                for (int c = boxStartCol; c < boxStartCol + 3; c++)
                {
                    if ((r != row || c != col) && board[r, c] == number)
                        return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// Get all cells related to this cell (same row, column, or box)
        /// Used for highlighting
        /// </summary>
        public static List<(int row, int col)> GetRelatedCells(int row, int col)
        {
            List<(int, int)> related = new List<(int, int)>();
            
            // Add row cells
            for (int c = 0; c < 9; c++)
            {
                if (c != col)
                    related.Add((row, c));
            }
            
            // Add column cells
            for (int r = 0; r < 9; r++)
            {
                if (r != row)
                    related.Add((r, col));
            }
            
            // Add 3x3 box cells
            int boxStartRow = (row / 3) * 3;
            int boxStartCol = (col / 3) * 3;
            
            for (int r = boxStartRow; r < boxStartRow + 3; r++)
            {
                for (int c = boxStartCol; c < boxStartCol + 3; c++)
                {
                    if ((r != row || c != col) && !related.Contains((r, c)))
                        related.Add((r, c));
                }
            }
            
            return related;
        }
    }
}
