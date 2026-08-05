using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class UserRepository
    {
        public User? GetUserByUsername(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT UserId, Username, PasswordHash, Role FROM USERS WHERE Username = @username";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3)
                };
            }
            return null;
        }

        public bool UpdatePassword(int userId, string newHash)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE USERS SET PasswordHash = @hash WHERE UserId = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hash", newHash);
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
