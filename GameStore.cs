using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TicTacToe
{

    public class GameStore
    {
        private readonly List<GameRecord> _records = new();

        public IReadOnlyList<GameRecord> Records => _records.AsReadOnly();


        public void Save(TicTacToeGame game)
        {
            var record = new GameRecord
            {
                Timestamp = DateTime.UtcNow,
                BoardSize = game.BoardSize,
                Result = game.CheckWinner(),
                Moves = game.MoveHistory.Select(m => new MoveRecord
                {
                    Row = m.Row,
                    Col = m.Col,
                    Player = m.Player == Player.X ? 'X' : 'O'
                }).ToList()
            };
            _records.Add(record);
        }


        public void SaveToFile(string path)
        {
            var json = JsonSerializer.Serialize(_records, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(path, json);
        }


        public void LoadFromFile(string path)
        {
            if (!File.Exists(path)) return;
            var json = File.ReadAllText(path);
            var loaded = JsonSerializer.Deserialize<List<GameRecord>>(json);
            if (loaded != null)
                _records.AddRange(loaded);
        }
    }

    public class GameRecord
    {
        public DateTime Timestamp { get; set; }
        public int BoardSize { get; set; }
        public char Result { get; set; }
        public List<MoveRecord> Moves { get; set; } = new();
    }

    public class MoveRecord
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public char Player { get; set; }
    }
}
