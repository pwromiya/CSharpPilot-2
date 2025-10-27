using System;
using System.Collections.Generic;

namespace CA2_Words
{
    internal class GameData
    {
        public string Player1 { get; set; }
        public string Player2 { get; set; }
        public Dictionary<string, int> PlayerScores { get; set; } = new Dictionary<string, int>();
    }
}
