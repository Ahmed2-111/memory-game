using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;


namespace Memory_Game.Data
{
    public class LocalDatabaseService
    {
        private readonly string _cs =
            ConfigurationManager.ConnectionStrings["MemoryDB"].ConnectionString;

        
        // SAVE HIGHSCORE
        
        public void SaveHighscore(Highscore score)
        {
            if (score == null)
                throw new ArgumentNullException(nameof(score));


            // Neue SQL-Verbindung mit der ConnectionString erstellen
            using var conn = new SqlConnection(_cs);

            // Verbindung zur Datenbank öffnen
            conn.Open();

            // SQL-Befehl zum Einfügen eines neuen Highscores
            string sql = @"
                INSERT INTO dbo.Highscores
                (PlayerName, TimeSeconds, Moves, GameMode, PlayedAt)
                VALUES (@name, @time, @moves, @mode, @date)";

            // SQL-Command erstellen
            using var cmd = new SqlCommand(sql, conn);

            // Übergabe der Werte an die SQL-Parameter
            cmd.Parameters.AddWithValue("@name", score.PlayerName);
            cmd.Parameters.AddWithValue("@time", score.TimeSeconds);
            cmd.Parameters.AddWithValue("@moves", score.Moves);
            cmd.Parameters.AddWithValue("@mode", score.GameMode);
            cmd.Parameters.AddWithValue("@date", score.PlayedAt);

            cmd.ExecuteNonQuery();
        }


        // LOAD HIGHSCORES UND SPEICHERN
        

        public List<Highscore> LoadHighscores()
        {
            var list = new List<Highscore>();

            using var conn = new SqlConnection(_cs);
            conn.Open();


           
            string sql = @"
                SELECT Id, PlayerName, TimeSeconds, Moves, GameMode, PlayedAt
                FROM Highscores
                ORDER BY TimeSeconds ASC";

            using var cmd = new SqlCommand(sql, conn);

            // Reader zum Lesen der Datensätze ausführen
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Highscore
                {

                    // Spalten werden über ihren Index gelesen
                    Id = reader.GetInt32(0),
                    PlayerName = reader.GetString(1),
                    TimeSeconds = reader.GetInt32(2),
                    Moves = reader.GetInt32(3),
                    GameMode = reader.GetString(4),
                    PlayedAt = reader.GetDateTime(5)
                });
            }

            return list;
        }
    }
}
