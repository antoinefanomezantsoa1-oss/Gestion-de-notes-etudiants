using System;
//using MySql.Data.MySqlClient; // If using older driver, or:
using MySqlConnector;     // If using the MySqlConnector package

namespace MyWpfApp
{
    public static class DbConnect
    {
        
        private static string connectionString = "Server=localhost;Database=gestion_notes;User ID=root;Password=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static void TestConnection()
        {
            using (var connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    Console.WriteLine(" Database connection successful! Your portable server is alive.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Connection failed: {ex.Message}");
                    Console.WriteLine(" Tip: Make sure your mysql server in xampp is running in the background!");
                }
            }
        }
    }
}