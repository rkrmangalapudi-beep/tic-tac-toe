using System;

namespace TicTacToe
{

    public class Board
    {
        private readonly Player[,] _grid;
        private readonly int[] _rowCounts;
        private readonly int[] _colCounts;
        private int _diagCount;
        private int _antiDiagCount;

        public int Size { get; }
        public int FreeCells { get; private set; }

        public Board(int size = 3)
        {
            if (size < 3)
                throw new ArgumentException("Board size must be at least 3.", nameof(size));

            Size = size;
            _grid = new Player[size, size];
            _rowCounts = new int[size];
            _colCounts = new int[size];
            _diagCount = 0;
            _antiDiagCount = 0;
            FreeCells = size * size;
        }


        public Player GetCell(int row, int col)
        {
            ValidateCoordinates(row, col);
            return _grid[row, col];
        }

 
        public bool IsCellEmpty(int row, int col)
        {
            ValidateCoordinates(row, col);
            return _grid[row, col] == Player.None;
        }


        public bool PlaceMarker(int row, int col, Player player)
        {
            ValidateCoordinates(row, col);

            if (_grid[row, col] != Player.None)
                throw new InvalidOperationException($"Cell ({row},{col}) is already occupied.");

            _grid[row, col] = player;
            FreeCells--;

            int value = (int)player; // +1 for X, -1 for O

            _rowCounts[row] += value;
            _colCounts[col] += value;

            if (row == col)
                _diagCount += value;

            if (row + col == Size - 1)
                _antiDiagCount += value;

            // Check if this move produced a win
            return Math.Abs(_rowCounts[row]) == Size
                || Math.Abs(_colCounts[col]) == Size
                || Math.Abs(_diagCount) == Size
                || Math.Abs(_antiDiagCount) == Size;
        }


        public void Clear()
        {
            Array.Clear(_grid, 0, _grid.Length);
            Array.Clear(_rowCounts, 0, _rowCounts.Length);
            Array.Clear(_colCounts, 0, _colCounts.Length);
            _diagCount = 0;
            _antiDiagCount = 0;
            FreeCells = Size * Size;
        }


        public char[,] ToCharGrid()
        {
            var result = new char[Size, Size];
            for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++)
                result[r, c] = _grid[r, c] switch
                {
                    Player.X => 'X',
                    Player.O => 'O',
                    _        => ' '
                };
            return result;
        }

        private void ValidateCoordinates(int row, int col)
        {
            if (row < 0 || row >= Size || col < 0 || col >= Size)
                throw new ArgumentOutOfRangeException(
                    $"Coordinates ({row},{col}) are outside the {Size}x{Size} board.");
        }
    }
}
