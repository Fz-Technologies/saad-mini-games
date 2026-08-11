using UnityEngine;
using System.Collections.Generic;

namespace TicTacToe
{
    public enum Difficulty
    {
        Easy = 0,
        Normal = 1,
        Hard = 2
    }

    public class TicTacToeAI
    {
        private Difficulty difficulty;
        private System.Random random;

        public TicTacToeAI(Difficulty diff)
        {
            difficulty = diff;
            random = new System.Random();
        }

        public int GetMove(int[] board)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return GetEasyMove(board);
                case Difficulty.Normal:
                    return GetNormalMove(board);
                case Difficulty.Hard:
                    return GetHardMove(board);
                default:
                    return GetEasyMove(board);
            }
        }

        // Easy: 70% random, 30% check for winning moves
        private int GetEasyMove(int[] board)
        {
            if (random.NextDouble() < 0.3f)
            {
                // Check for immediate win
                int winMove = FindWinningMove(board, 2); // 2 = AI
                if (winMove != -1) return winMove;
            }

            // Otherwise random
            return GetRandomMove(board);
        }

        // Normal: Block player + prefer center/corners
        private int GetNormalMove(int[] board)
        {
            // First, check if AI can win
            int winMove = FindWinningMove(board, 2);
            if (winMove != -1) return winMove;

            // Second, block player from winning
            int blockMove = FindWinningMove(board, 1); // 1 = Player
            if (blockMove != -1) return blockMove;

            // Third, prefer center
            if (board[4] == 0) return 4;

            // Fourth, prefer corners
            int[] corners = { 0, 2, 6, 8 };
            List<int> availableCorners = new List<int>();
            foreach (int corner in corners)
            {
                if (board[corner] == 0)
                    availableCorners.Add(corner);
            }
            if (availableCorners.Count > 0)
                return availableCorners[random.Next(availableCorners.Count)];

            // Otherwise random
            return GetRandomMove(board);
        }

        // Hard: Minimax algorithm (unbeatable)
        private int GetHardMove(int[] board)
        {
            int bestScore = int.MinValue;
            int bestMove = -1;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0)
                {
                    board[i] = 2; // AI
                    int score = Minimax(board, 0, false);
                    board[i] = 0;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = i;
                    }
                }
            }

            return bestMove != -1 ? bestMove : GetRandomMove(board);
        }

        private int Minimax(int[] board, int depth, bool isMaximizing)
        {
            int winner = CheckWinner(board);
            if (winner == 2) return 10 - depth; // AI wins
            if (winner == 1) return depth - 10; // Player wins
            if (IsBoardFull(board)) return 0; // Draw

            if (isMaximizing)
            {
                int bestScore = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == 0)
                    {
                        board[i] = 2;
                        int score = Minimax(board, depth + 1, false);
                        board[i] = 0;
                        bestScore = Mathf.Max(score, bestScore);
                    }
                }
                return bestScore;
            }
            else
            {
                int bestScore = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == 0)
                    {
                        board[i] = 1;
                        int score = Minimax(board, depth + 1, true);
                        board[i] = 0;
                        bestScore = Mathf.Min(score, bestScore);
                    }
                }
                return bestScore;
            }
        }

        private int FindWinningMove(int[] board, int player)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0)
                {
                    board[i] = player;
                    if (CheckWinner(board) == player)
                    {
                        board[i] = 0;
                        return i;
                    }
                    board[i] = 0;
                }
            }
            return -1;
        }

        private int GetRandomMove(int[] board)
        {
            List<int> availableMoves = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0)
                    availableMoves.Add(i);
            }

            if (availableMoves.Count > 0)
                return availableMoves[random.Next(availableMoves.Count)];

            return -1;
        }

        private int CheckWinner(int[] board)
        {
            // Win patterns
            int[,] winPatterns = new int[,]
            {
                {0, 1, 2}, {3, 4, 5}, {6, 7, 8}, // Rows
                {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, // Columns
                {0, 4, 8}, {2, 4, 6}             // Diagonals
            };

            for (int i = 0; i < 8; i++)
            {
                int a = board[winPatterns[i, 0]];
                int b = board[winPatterns[i, 1]];
                int c = board[winPatterns[i, 2]];

                if (a != 0 && a == b && b == c)
                    return a;
            }

            return 0; // No winner
        }

        private bool IsBoardFull(int[] board)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0) return false;
            }
            return true;
        }
    }
}
