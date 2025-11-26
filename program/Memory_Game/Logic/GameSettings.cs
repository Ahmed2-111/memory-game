namespace Memory_Game.Logic
{
    public class GameSettings
    {
        public string Mode { get; set; }          
                
        public int PairCount { get; set; }        

        public GameSettings(string mode)
        {
            Mode = mode;
            

            
            PairCount = mode switch
            {
                "Einfach" => 12,
                "Mittel" => 24,
                "Schwer" => 36,
                _ => 12
            };
        }
    }
}
