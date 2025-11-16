namespace Memory_Spiel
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
            PairCount = GetPairCountByDifficulty(difficulty);
        }

        private int GetPairCountByDifficulty(string difficulty)
        {
            return difficulty switch
            {
                "Einfach" => 4,
                "Mittel" => 6,
                "Schwer" => 8,
                _ => 4
            };
        }
    }
}
