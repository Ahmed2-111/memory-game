using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memory_game.Logic
{
    public class GameSettings
    {
        public string Difficulty { get; set; }
        public string Theme { get; set; }
        public int PairCount { get; set; }

        public GameSettings(string difficulty, string theme)
        {
            Difficulty = difficulty;
            Theme = theme;
            PairCount = DeterminePairCount(difficulty);
        }

        private int DeterminePairCount(string difficulty)
        {
            return difficulty switch
            {
                "Einfach" => 6,
                "Mittel" => 8,
                "Schwer" => 12,
                _ => 8
            };
        }

    }
}
