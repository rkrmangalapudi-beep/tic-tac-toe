using System;

namespace TicTacToe
{

    public class AiPlayer
    {
        private readonly Player _aiMarker;

        public AiPlayer(Player marker)
        {
            if (marker == Player.None)
                throw new ArgumentException("AI must play as X or O.");
            _aiMarker = marker;
        }


        public (int Row, int Col) GetBestMove(TicTacToeGame game)
        {
            var grid = game.GetBoardSnapshot();
            int size = game.BoardSize;

            int bestScore = int.MinValue;
            int bestRow = -1, bestCol = -1;

            for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                if (grid[r, c] != ' ') continue;

                grid[r, c] = _aiMarker == Player.X ? 'X' : 'O';
                int score = Minimax(grid, size, 0, false, int.MinValue, int.MaxValue);
                grid[r, c] = ' ';

                if (score > bestScore)
                {
                    bestScore = score;
                    bestRow = r;
                    bestCol = c;
                }
            }

            return (bestRow, bestCol);
        }


        private int Minimax(char[,] grid, int size, int depth, bool isMaximising,
                            int alpha, int beta)
        {
            char winner = EvaluateGrid(grid, size);

            if (winner == (_aiMarker == Player.X ? 'X' : 'O'))
                return 10 - depth;
            if (winner == (_aiMarker == Player.X ? 'O' : 'X'))
                return depth - 10;
            if (winner == 'D')
                return 0;

            char currentChar = isMaximising
                ? (_aiMarker == Player.X ? 'X' : 'O')
                : (_aiMarker == Player.X ? 'O' : 'X');

            int best = isMaximising ? int.MinValue : int.MaxValue;

            for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                if (grid[r, c] != ' ') continue;

                grid[r, c] = currentChar;
                int score = Minimax(grid, size, depth + 1, !isMaximising, alpha, beta);
                grid[r, c] = ' ';

                if (isMaximising)
                {
                    best = Math.Max(best, score);
                    alpha = Math.Max(alpha, best);
                }
                else
                {
                    best = Math.Min(best, score);
                    beta = Math.Min(beta, best);
                }

                if (beta <= alpha)
                    return best; // prune
            }

            return best;
        }


        private static char EvaluateGrid(char[,] grid, int size)
        {
            // Check rows and columns
            for (int i = 0; i < size; i++)
            {
                bool rowWin = true, colWin = true;
                for (int j = 1; j < size; j++)
                {
                    if (grid[i, j] != grid[i, 0] || grid[i, 0] == ' ') rowWin = false;
                    if (grid[j, i] != grid[0, i] || grid[0, i] == ' ') colWin = false;
                }
                if (rowWin) return grid[i, 0];
                if (colWin) return grid[0, i];
            }

            // Diagonals
            bool diag = true, anti = true;
            for (int i = 1; i < size; i++)
            {
                if (grid[i, i] != grid[0, 0] || grid[0, 0] == ' ') diag = false;
                if (grid[i, size - 1 - i] != grid[0, size - 1] || grid[0, size - 1] == ' ') anti = false;
            }
            if (diag) return grid[0, 0];
            if (anti) return grid[0, size - 1];

            // Draw or in progress
            for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
                if (grid[r, c] == ' ')
                    return ' '; // still in progress

            return 'D'; // draw
        }
    }
}
