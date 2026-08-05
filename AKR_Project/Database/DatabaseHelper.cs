using Microsoft.Data.SqlClient;

namespace AKR_Project.Database
{
    public static class DatabaseHelper
    {
        
        private static readonly string _connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=AKR_RetailDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConnectionString => _connectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
