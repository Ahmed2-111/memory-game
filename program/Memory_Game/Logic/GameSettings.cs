namespace Memory_Game.Logic
{
    public class GameSettings
    {
        public string Mode { get; set; }

        public int CardCount { get; set; }    
        public int PairCount => CardCount / 2;
        public GameSettings(string mode)
        {
            Mode = mode;

            CardCount = mode switch
            {
                "Einfach" => 12,  
                "Mittel" => 16,   
                "Schwer" => 20, 
                _ => 12
            };
        }
    }
}
