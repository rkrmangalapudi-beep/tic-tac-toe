using System;

namespace TicTacToe
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       TIC-TAC-TOE  (C# Engine)      ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Modes:  1 = Human vs Human");
            Console.WriteLine("        2 = Human (X) vs AI (O)");
            Console.Write("Choose mode: ");
            string? mode = Console.ReadLine();
            bool vsAi = mode?.Trim() == "2";

            Console.Write("Board size (default 3): ");
            string? sizeInput = Console.ReadLine();
            int size = int.TryParse(sizeInput, out int s) && s >= 3 ? s : 3;

            var game = new TicTacToeGame(size);
            var store = new GameStore();
            AiPlayer? ai = vsAi ? new AiPlayer(Player.O) : null;

            while (true)
            {
                PrintBoard(game);

                if (game.CheckWinner() != ' ')
                {
                    char w = game.CheckWinner();
                    Console.WriteLine(w == 'D' ? "It's a DRAW!" : $"Player {w} WINS!");
                    store.Save(game);

                    Console.Write("Play again? (y/n): ");
                    if (Console.ReadLine()?.Trim().ToLower() == "y")
                    {
                        game.Reset();
                        continue;
                    }
                    break;
                }

                // AI turn
                if (vsAi && game.CurrentPlayer == Player.O)
                {
                    var (r, c) = ai!.GetBestMove(game);
                    game.MakeMove(r, c);
                    Console.WriteLine($"AI plays ({r}, {c})");
                    continue;
                }

                // Human turn
                Console.Write($"Player {game.GetCurrentPlayerChar()}, enter row col (e.g. 1 2): ");
                string? input = Console.ReadLine();
                if (input == null) break;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2
                    || !int.TryParse(parts[0], out int row)
                    || !int.TryParse(parts[1], out int col))
                {
                    Console.WriteLine("Invalid input. Enter two numbers separated by a space.");
                    continue;
                }

                if (!game.MakeMove(row, col))
                    Console.WriteLine("Invalid move! Try again.");
            }

            Console.WriteLine($"\nGames played this session: {store.Records.Count}");
        }

        private static void PrintBoard(TicTacToeGame game)
        {
            var grid = game.GetBoardSnapshot();
            int n = game.BoardSize;
            Console.WriteLine();
            for (int r = 0; r < n; r++)
            {
                Console.Write("  ");
                for (int c = 0; c < n; c++)
                {
                    char cell = grid[r, c] == '\0' ? ' ' : grid[r, c];
                    Console.Write($" {cell} ");
                    if (c < n - 1) Console.Write("|");
                }
                Console.WriteLine();
                if (r < n - 1)
                {
                    Console.Write("  ");
                    Console.WriteLine(new string('-', n * 4 - 1));
                }
            }
            Console.WriteLine();
        }
    }
}
