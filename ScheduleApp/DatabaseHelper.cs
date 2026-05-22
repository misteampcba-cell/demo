using System;
using System.Data.SQLite;
using System.IO;

namespace ScheduleApp
{
    public class DatabaseHelper
    {
        private string dbPath = "schedule.db";
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = $"Data Source={dbPath};Version=3;";
        }

        public void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Schedule (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DayOfWeek TEXT NOT NULL,
                        TimeSlot TEXT NOT NULL,
                        CourseName TEXT NOT NULL,
                        TeacherName TEXT NOT NULL
                    )";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
