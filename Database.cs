using System;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;
class Database
{
    const string ConnectionString =
    "Server=localhost;Port=3306;Database=game_db;User ID=game_app;Password=game123;";
    public static bool TestConnection()
    {
        try
        {
            using var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return true;
        }
        catch (MySqlException ex)
        {
            Console.WriteLine("MySQL error: " + ex.Message);
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Other error: " + ex.Message);
            return false;
        }
    }
    static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes); // 64 hex characters
    }

    public static bool Register(string username, string password)
    {
        try
        {
            using var conn = new MySqlConnection(ConnectionString);
            conn.Open();

            string query = @"
            INSERT INTO users (username, password_hash)
            VALUES (@username, @password);";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", Hash(password));

            cmd.ExecuteNonQuery();

            return true;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return false;
        }
    }
    public static bool Login(string username, string password)
    {
        try
        {
            using var conn = new MySqlConnection(ConnectionString);
            conn.Open();

            string query = @"
            SELECT COUNT(*)
            FROM users
            WHERE username = @username
            AND password_hash = @password;";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", Hash(password));

            int result = Convert.ToInt32(cmd.ExecuteScalar());

            return result > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Login error: " + ex.Message);
            return false;
        }
    }
}