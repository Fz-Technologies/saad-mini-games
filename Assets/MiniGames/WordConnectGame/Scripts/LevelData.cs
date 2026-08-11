namespace MiniGame_WordConnect
{
    using System.Collections.Generic;

    public class LevelData
    {
        public int levelNumber;
        public List<string> targetWords;
        public int gridRows;
        public int gridCols;
        public char[,] grid;

        public LevelData(int level, int rows, int cols)
        {
            levelNumber = level;
            gridRows = rows;
            gridCols = cols;
            grid = new char[rows, cols];
            targetWords = new List<string>();

            // Initialize grid with empty spaces
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    grid[r, c] = ' ';
                }
            }
        }
    }
}
