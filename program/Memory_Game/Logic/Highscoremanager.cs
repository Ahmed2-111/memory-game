using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Memory_Game.Logic
{
    public class HighscoreEntry
    {
        public string Player { get; set; }
        public int TimeSeconds { get; set; }
        public int Moves { get; set; }
        public string Mode { get; set; }
    }

    public static class HighscoreManager
    {
        private static readonly string filePath =
       Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "MemoryGame", "highscores.json");


        static HighscoreManager()
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }




        public static void SaveHighscore(HighscoreEntry entry)
        {
            List<HighscoreEntry> list = LoadHighscores();
            list.Add(entry);

            string json = JsonSerializer.Serialize(
                list,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(filePath, json);
        }

        public static List<HighscoreEntry> LoadHighscores()
        {
            if (!File.Exists(filePath))
                return new List<HighscoreEntry>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<HighscoreEntry>>(json);
        }
    }
}

