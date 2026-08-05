using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM CATEGORIES ORDER BY CategoryName", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Category { CategoryId = rdr.GetInt32(0), CategoryName = rdr.GetString(1) });
            return list;
        }

        public bool Add(string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO CATEGORIES (CategoryName) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Update(int id, string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE CATEGORIES SET CategoryName=@name WHERE CategoryId=@id", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            // Check if any products use this category
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var check = new SqlCommand("SELECT COUNT(*) FROM PRODUCTS WHERE CategoryId=@id", conn);
            check.Parameters.AddWithValue("@id", id);
            if ((int)check.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: products are using this category.");

            using var cmd = new SqlCommand("DELETE FROM CATEGORIES WHERE CategoryId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
