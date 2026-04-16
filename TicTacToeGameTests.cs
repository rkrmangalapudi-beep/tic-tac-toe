using System;
using Xunit;

namespace TicTacToe.Tests
{
    public class TicTacToeGameTests
    {

        [Fact]
        public void NewGame_XStartsFirst()
        {
            var game = new TicTacToeGame();
            Assert.Equal('X', game.GetCurrentPlayerChar());
        }

        [Fact]
        public void MovesAlternateBetweenPlayers()
        {
            var game = new TicTacToeGame();

            Assert.Equal('X', game.GetCurrentPlayerChar());
            game.MakeMove(0, 0);
            Assert.Equal('O', game.GetCurrentPlayerChar());
            game.MakeMove(1, 1);
            Assert.Equal('X', game.GetCurrentPlayerChar());
        }

        [Fact]
        public void ValidMove_ReturnsTrue()
        {
            var game = new TicTacToeGame();
            Assert.True(game.MakeMove(0, 0));
        }

        [Fact]
        public void IllegalMove_OccupiedCell_ReturnsFalse()
        {
            var game = new TicTacToeGame();
            game.MakeMove(0, 0);
            Assert.False(game.MakeMove(0, 0));
        }


        [Fact]
        public void XWins_RowWin()
        {
            var game = new TicTacToeGame();
            // X: (0,0), (0,1), (0,2)  —  O: (1,0), (1,1)
            game.MakeMove(0, 0); // X
            game.MakeMove(1, 0); // O
            game.MakeMove(0, 1); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(0, 2); // X wins row 0

            Assert.Equal('X', game.CheckWinner());
        }

        [Fact]
        public void OWins_ColumnWin()
        {
            var game = new TicTacToeGame();
            // O fills column 1: (0,1), (1,1), (2,1)
            game.MakeMove(0, 0); // X
            game.MakeMove(0, 1); // O
            game.MakeMove(2, 0); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(2, 2); // X
            game.MakeMove(2, 1); // O wins col 1

            Assert.Equal('O', game.CheckWinner());
        }

        [Fact]
        public void XWins_DiagonalWin()
        {
            var game = new TicTacToeGame();
            // X: (0,0), (1,1), (2,2)  —  O: (0,1), (0,2)
            game.MakeMove(0, 0); // X
            game.MakeMove(0, 1); // O
            game.MakeMove(1, 1); // X
            game.MakeMove(0, 2); // O
            game.MakeMove(2, 2); // X wins main diagonal

            Assert.Equal('X', game.CheckWinner());
        }

        [Fact]
        public void OWins_AntiDiagonalWin()
        {
            var game = new TicTacToeGame();
            // O: (0,2), (1,1), (2,0)
            game.MakeMove(0, 0); // X
            game.MakeMove(0, 2); // O
            game.MakeMove(2, 2); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(2, 1); // X
            game.MakeMove(2, 0); // O wins anti-diagonal

            Assert.Equal('O', game.CheckWinner());
        }


        [Fact]
        public void Draw_AllCellsFilled_NoWinner()
        {
            var game = new TicTacToeGame();
            // X O X
            // X X O
            // O X O
            game.MakeMove(0, 0); // X
            game.MakeMove(0, 1); // O
            game.MakeMove(0, 2); // X
            game.MakeMove(1, 2); // O
            game.MakeMove(1, 0); // X
            game.MakeMove(2, 0); // O
            game.MakeMove(1, 1); // X
            game.MakeMove(2, 2); // O
            game.MakeMove(2, 1); // X  → board full, no winner

            Assert.Equal('D', game.CheckWinner());
        }


        [Fact]
        public void Move_OutsideBoard_ReturnsFalse()
        {
            var game = new TicTacToeGame();
            Assert.False(game.MakeMove(-1, 0));
            Assert.False(game.MakeMove(0, 3));
            Assert.False(game.MakeMove(3, 3));
        }

        [Fact]
        public void Move_OnNonEmptyCell_ReturnsFalse()
        {
            var game = new TicTacToeGame();
            game.MakeMove(1, 1);
            Assert.False(game.MakeMove(1, 1));
        }

        [Fact]
        public void Move_AfterGameEnded_ReturnsFalse()
        {
            var game = new TicTacToeGame();
            // X wins quickly via row 0
            game.MakeMove(0, 0); // X
            game.MakeMove(1, 0); // O
            game.MakeMove(0, 1); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(0, 2); // X wins

            // Attempt further move
            Assert.False(game.MakeMove(2, 2));
            Assert.Equal('X', game.CheckWinner());
        }

        [Fact]
        public void CurrentPlayer_DoesNotChange_OnInvalidMove()
        {
            var game = new TicTacToeGame();
            game.MakeMove(0, 0); // X plays
            Assert.Equal('O', game.GetCurrentPlayerChar());

            game.MakeMove(0, 0); // invalid — cell taken
            Assert.Equal('O', game.GetCurrentPlayerChar()); // still O's turn
        }


        [Fact]
        public void Reset_ClearsBoard_And_RestoresInitialState()
        {
            var game = new TicTacToeGame();
            game.MakeMove(0, 0);
            game.MakeMove(1, 1);

            game.Reset();

            Assert.Equal(' ', game.CheckWinner());
            Assert.Equal('X', game.GetCurrentPlayerChar());
            Assert.True(game.MakeMove(0, 0)); // cell is free again
        }

        [Fact]
        public void Reset_AfterWin_AllowsNewGame()
        {
            var game = new TicTacToeGame();
            // X wins
            game.MakeMove(0, 0);
            game.MakeMove(1, 0);
            game.MakeMove(0, 1);
            game.MakeMove(1, 1);
            game.MakeMove(0, 2);
            Assert.Equal('X', game.CheckWinner());

            game.Reset();
            Assert.Equal(' ', game.CheckWinner());
            Assert.True(game.MakeMove(2, 2));
        }

        [Fact]
        public void NxN_4x4_WinDetection()
        {
            var game = new TicTacToeGame(4);
            // X fills row 0: (0,0), (0,1), (0,2), (0,3)
            game.MakeMove(0, 0); // X
            game.MakeMove(1, 0); // O
            game.MakeMove(0, 1); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(0, 2); // X
            game.MakeMove(1, 2); // O
            game.MakeMove(0, 3); // X wins

            Assert.Equal('X', game.CheckWinner());
        }

        [Fact]
        public void NxN_5x5_DiagonalWin()
        {
            var game = new TicTacToeGame(5);
            // X fills main diagonal
            for (int i = 0; i < 5; i++)
            {
                game.MakeMove(i, i); // X or O alternates
                if (game.CheckWinner() != ' ') break;
                if (i < 4)
                    game.MakeMove(i, (i + 1) % 5 == i ? (i + 2) % 5 : (i + 1) % 5 != i ? 4 : 0);
                // Simpler: just fill O elsewhere
            }
            // Let's do it cleanly
            var g2 = new TicTacToeGame(5);
            g2.MakeMove(0, 0); // X
            g2.MakeMove(0, 1); // O
            g2.MakeMove(1, 1); // X
            g2.MakeMove(0, 2); // O
            g2.MakeMove(2, 2); // X
            g2.MakeMove(0, 3); // O
            g2.MakeMove(3, 3); // X
            g2.MakeMove(0, 4); // O
            g2.MakeMove(4, 4); // X wins diagonal

            Assert.Equal('X', g2.CheckWinner());
        }


        [Fact]
        public void AiPlayer_NeverLoses_AsO()
        {
            // Play a game where X goes center, AI (O) should at least draw.
            var game = new TicTacToeGame();
            var ai = new AiPlayer(Player.O);

            game.MakeMove(1, 1); // X center

            while (game.CheckWinner() == ' ')
            {
                var (r, c) = ai.GetBestMove(game);
                game.MakeMove(r, c); // O (AI)

                if (game.CheckWinner() != ' ') break;

                // X plays first available cell (naive)
                bool moved = false;
                for (int rr = 0; rr < 3 && !moved; rr++)
                for (int cc = 0; cc < 3 && !moved; cc++)
                    if (game.MakeMove(rr, cc))
                        moved = true;
            }

            char result = game.CheckWinner();
            Assert.True(result == 'O' || result == 'D',
                $"AI (O) should never lose, but result was '{result}'.");
        }

        [Fact]
        public void AiPlayer_PicksWinningMove()
        {
            // Set up a board where O can win immediately at (2,2)
            var game = new TicTacToeGame();
            game.MakeMove(0, 0); // X
            game.MakeMove(1, 1); // O
            game.MakeMove(0, 1); // X
            game.MakeMove(2, 0); // O
            game.MakeMove(2, 1); // X

            var ai = new AiPlayer(Player.O);
            var (r, c) = ai.GetBestMove(game);

            Assert.Equal(0, r);
            Assert.Equal(2, c);
        }

        [Fact]
        public void Board_SmallSize_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Board(2));
        }

        [Fact]
        public void Board_PlaceMarker_OnOccupied_Throws()
        {
            var board = new Board();
            board.PlaceMarker(0, 0, Player.X);
            Assert.Throws<InvalidOperationException>(() => board.PlaceMarker(0, 0, Player.O));
        }

        [Fact]
        public void Board_OutOfRange_Throws()
        {
            var board = new Board();
            Assert.Throws<ArgumentOutOfRangeException>(() => board.GetCell(5, 5));
        }

        [Fact]
        public void GameStore_SavesAndRetrieves()
        {
            var game = new TicTacToeGame();
            game.MakeMove(0, 0);
            game.MakeMove(1, 0);
            game.MakeMove(0, 1);
            game.MakeMove(1, 1);
            game.MakeMove(0, 2); // X wins

            var store = new GameStore();
            store.Save(game);

            Assert.Single(store.Records);
            Assert.Equal('X', store.Records[0].Result);
            Assert.Equal(5, store.Records[0].Moves.Count);
        }
    }
}
