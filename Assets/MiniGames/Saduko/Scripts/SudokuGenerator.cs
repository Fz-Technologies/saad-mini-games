using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Generates valid Sudoku puzzles with different difficulty levels
/// </summary>
public class SudokuGenerator
{
    private int[,] solution = new int[9, 9];
    private int[,] puzzle = new int[9, 9];

    public enum Difficulty
    {
        Easy = 40,      // Remove 40 numbers
        Medium = 50,    // Remove 50 numbers
        Hard = 60       // Remove 60 numbers
    }

    /// <summary>
    /// Generate a new Sudoku puzzle
    /// </summary>
    public void GeneratePuzzle(Difficulty difficulty)
    {
        // Generate a complete valid solution
        GenerateSolution();

        // Copy solution to puzzle
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                puzzle[i, j] = solution[i, j];
            }
        }

        // Remove numbers based on difficulty
        RemoveNumbers((int)difficulty);
    }

    /// <summary>
    /// Generate a complete valid Sudoku solution
    /// </summary>
    private void GenerateSolution()
    {
        // Clear the grid
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                solution[i, j] = 0;
            }
        }

        // Fill the grid using backtracking
        FillGrid(0, 0);
    }

    /// <summary>
    /// Fill the grid recursively using backtracking
    /// </summary>
    private bool FillGrid(int row, int col)
    {
        // Move to next row if we've filled this row
        if (col == 9)
        {
            row++;
            col = 0;
        }

        // If we've filled all rows, we're done
        if (row == 9)
        {
            return true;
        }

        // Try numbers 1-9 in random order
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Shuffle(numbers);

        foreach (int num in numbers)
        {
            if (IsValidPlacement(solution, row, col, num))
            {
                solution[row, col] = num;

                if (FillGrid(row, col + 1))
                {
                    return true;
                }

                solution[row, col] = 0;
            }
        }

        return false;
    }

    /// <summary>
    /// Remove numbers from the puzzle to create the challenge
    /// </summary>
    private void RemoveNumbers(int count)
    {
        int removed = 0;
        List<int> positions = new List<int>();

        // Create list of all positions
        for (int i = 0; i < 81; i++)
        {
            positions.Add(i);
        }

        Shuffle(positions);

        foreach (int pos in positions)
        {
            if (removed >= count) break;

            int row = pos / 9;
            int col = pos % 9;

            if (puzzle[row, col] != 0)
            {
                puzzle[row, col] = 0;
                removed++;
            }
        }
    }

    /// <summary>
    /// Check if placing a number is valid
    /// </summary>
    public static bool IsValidPlacement(int[,] grid, int row, int col, int num)
    {
        // Check row
        for (int c = 0; c < 9; c++)
        {
            if (grid[row, c] == num)
            {
                return false;
            }
        }

        // Check column
        for (int r = 0; r < 9; r++)
        {
            if (grid[r, col] == num)
            {
                return false;
            }
        }

        // Check 3x3 box
        int boxRow = (row / 3) * 3;
        int boxCol = (col / 3) * 3;

        for (int r = boxRow; r < boxRow + 3; r++)
        {
            for (int c = boxCol; c < boxCol + 3; c++)
            {
                if (grid[r, c] == num)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Shuffle a list
    /// </summary>
    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    /// <summary>
    /// Get the puzzle grid
    /// </summary>
    public int[,] GetPuzzle()
    {
        return puzzle;
    }

    /// <summary>
    /// Get the solution grid
    /// </summary>
    public int[,] GetSolution()
    {
        return solution;
    }
}
