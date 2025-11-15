namespace MemoryGame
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

        public override string ToString()
        {
            return $"Modus: {Difficulty}, Thema: {Theme}, Paare: {PairCount}";
        }
    }
}
