using System.Collections.Generic;

namespace Puzzle15
{
    public class User
    {
        public string Name { get; set; }
        public string Password { get; set; }

        public int BestTime { get; set; }
        public int BestMoves { get; set; }

        public Dictionary<string, int> WinsPerSize { get; set; }
        public Dictionary<string, int> BestTimePerSize { get; set; }
        public Dictionary<string, int> BestMovesPerSize { get; set; }
        public Dictionary<string, int> StartedPerSize { get; set; }

        public bool HasSavedGame { get; set; }
        public int SavedSize { get; set; }
        public int SavedMoves { get; set; }
        public int SavedTime { get; set; }
        public List<int> SavedBoard { get; set; }

        public User()
        {
            WinsPerSize = new Dictionary<string, int>();
            BestTimePerSize = new Dictionary<string, int>();
            BestMovesPerSize = new Dictionary<string, int>();
            StartedPerSize = new Dictionary<string, int>();
            SavedBoard = new List<int>();
        }

        public User(string name, string password)
        {
            Name = name;
            Password = password;
            WinsPerSize = new Dictionary<string, int>();
            BestTimePerSize = new Dictionary<string, int>();
            BestMovesPerSize = new Dictionary<string, int>();
            StartedPerSize = new Dictionary<string, int>();
            SavedBoard = new List<int>();
        }
    }
}