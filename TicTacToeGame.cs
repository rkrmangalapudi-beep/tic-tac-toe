using System;
using System.Collections.Generic;

namespace TicTacToe
{
    public class TicTacToeGame
    {
        private readonly Board _board;
        private readonly List<Move> _moveHistory = new();

        public int BoardSize => _board.Size;
        public Player CurrentPlayer { get; private set; }
        public GameState State { get; private set; }

        public TicTacToeGame() : this(3) { }

        public TicTacToeGame(int n)
        {
            _board = new Board(n);
            CurrentPlayer = Player.X;
            State = GameState.InProgress;
        }

        public bool MakeMove(int row, int col)
        {
            if (State != GameState.InProgress)
                return false;

            if (row < 0 || row >= _board.Size || col < 0 || col >= _board.Size)
                return false;

            if (!_board.IsCellEmpty(row, col))
                return false;

            bool isWin = _board.PlaceMarker(row, col, CurrentPlayer);
            _moveHistory.Add(new Move(row, col, CurrentPlayer));

            if (isWin)
            {
                State = CurrentPlayer == Player.X ? GameState.XWins : GameState.OWins;
            }
            else if (_board.FreeCells == 0)
            {
                State = GameState.Draw;
            }
            else
            {
                CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;
            }

            return true;
        }


        public char GetCurrentPlayerChar()
        {
            return CurrentPlayer == Player.X ? 'X' : 'O';
        }

        public char CheckWinner()
        {
            return State switch
            {
                GameState.XWins     => 'X',
                GameState.OWins     => 'O',
                GameState.Draw      => 'D',
                _                   => ' '
            };
        }


        public void Reset()
        {
            _board.Clear();
            _moveHistory.Clear();
            CurrentPlayer = Player.X;
            State = GameState.InProgress;
        }


        public char[,] GetBoardSnapshot() => _board.ToCharGrid();

 
        public IReadOnlyList<Move> MoveHistory => _moveHistory.AsReadOnly();
    }
}
