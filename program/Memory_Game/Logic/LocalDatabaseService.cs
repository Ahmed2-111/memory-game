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


            // Create a new SQL connection using the connection string
            using var conn = new SqlConnection(_cs);

            // Open the database connection
            conn.Open();

            // SQL command to insert a new highscore
            string sql = @"
                INSERT INTO dbo.Highscores
                (PlayerName, TimeSeconds, Moves, GameMode, PlayedAt)
                VALUES (@name, @time, @moves, @mode, @date)";

            // Create SQL command 
            using var cmd = new SqlCommand(sql, conn);

            // Pass values to SQL parameters
            cmd.Parameters.AddWithValue("@name", score.PlayerName);
            cmd.Parameters.AddWithValue("@time", score.TimeSeconds);
            cmd.Parameters.AddWithValue("@moves", score.Moves);
            cmd.Parameters.AddWithValue("@mode", score.GameMode);
            cmd.Parameters.AddWithValue("@date", score.PlayedAt);

            cmd.ExecuteNonQuery();
        }


        // LOAD HIGHSCORES AND STORE THEM IN A LIST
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

            // Execute reader to read records from the database
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Highscore
                {

                    // Columns are read by their index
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
