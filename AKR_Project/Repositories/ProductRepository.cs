using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class ProductRepository
    {
        public List<Product> GetAll(string searchTerm = "", int categoryId = 0)
        {
            var list = new List<Product>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT p.ProductId, p.Name, p.CategoryId, c.CategoryName,
                                  p.StockQuantity, p.UnitType, p.PurchasePrice,
                                  p.SalePrice, p.MinStockLevel
                           FROM PRODUCTS p
                           JOIN CATEGORIES c ON c.CategoryId = p.CategoryId
                           WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(searchTerm))
                sql += " AND (p.Name LIKE @search OR c.CategoryName LIKE @search)";
            if (categoryId > 0)
                sql += " AND p.CategoryId = @catId";

            sql += " ORDER BY p.Name";

            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(searchTerm))
                cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");
            if (categoryId > 0)
                cmd.Parameters.AddWithValue("@catId", categoryId);

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Product
                {
                    ProductId     = rdr.GetInt32(0),
                    Name          = rdr.GetString(1),
                    CategoryId    = rdr.GetInt32(2),
                    CategoryName  = rdr.GetString(3),
                    StockQuantity = rdr.GetInt32(4),
                    UnitType      = rdr.GetString(5),
                    PurchasePrice = rdr.GetDecimal(6),
                    SalePrice     = rdr.GetDecimal(7),
                    MinStockLevel = rdr.GetInt32(8)
                });
            }
            return list;
        }

        public Product? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT p.ProductId, p.Name, p.CategoryId, c.CategoryName,
                                  p.StockQuantity, p.UnitType, p.PurchasePrice,
                                  p.SalePrice, p.MinStockLevel
                           FROM PRODUCTS p
                           JOIN CATEGORIES c ON c.CategoryId = p.CategoryId
                           WHERE p.ProductId = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return new Product
                {
                    ProductId     = rdr.GetInt32(0),
                    Name          = rdr.GetString(1),
                    CategoryId    = rdr.GetInt32(2),
                    CategoryName  = rdr.GetString(3),
                    StockQuantity = rdr.GetInt32(4),
                    UnitType      = rdr.GetString(5),
                    PurchasePrice = rdr.GetDecimal(6),
                    SalePrice     = rdr.GetDecimal(7),
                    MinStockLevel = rdr.GetInt32(8)
                };
            }
            return null;
        }

        public int Add(Product p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO PRODUCTS
                           (Name,CategoryId,StockQuantity,UnitType,PurchasePrice,SalePrice,MinStockLevel)
                           OUTPUT INSERTED.ProductId
                           VALUES (@name,@catId,@stock,@unit,@pp,@sp,@minStock)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",     p.Name.Trim());
            cmd.Parameters.AddWithValue("@catId",    p.CategoryId);
            cmd.Parameters.AddWithValue("@stock",    p.StockQuantity);
            cmd.Parameters.AddWithValue("@unit",     p.UnitType);
            cmd.Parameters.AddWithValue("@pp",       p.PurchasePrice);
            cmd.Parameters.AddWithValue("@sp",       p.SalePrice);
            cmd.Parameters.AddWithValue("@minStock", p.MinStockLevel);
            return (int)cmd.ExecuteScalar()!;
        }

        public bool Update(Product p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE PRODUCTS SET
                           Name=@name, CategoryId=@catId, StockQuantity=@stock,
                           UnitType=@unit, PurchasePrice=@pp, SalePrice=@sp,
                           MinStockLevel=@minStock
                           WHERE ProductId=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",     p.Name.Trim());
            cmd.Parameters.AddWithValue("@catId",    p.CategoryId);
            cmd.Parameters.AddWithValue("@stock",    p.StockQuantity);
            cmd.Parameters.AddWithValue("@unit",     p.UnitType);
            cmd.Parameters.AddWithValue("@pp",       p.PurchasePrice);
            cmd.Parameters.AddWithValue("@sp",       p.SalePrice);
            cmd.Parameters.AddWithValue("@minStock", p.MinStockLevel);
            cmd.Parameters.AddWithValue("@id",       p.ProductId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            // Check for sale/purchase references
            using var chk1 = new SqlCommand("SELECT COUNT(*) FROM SALE_ITEMS WHERE ProductId=@id", conn);
            chk1.Parameters.AddWithValue("@id", id);
            if ((int)chk1.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: product has sales records.");

            using var chk2 = new SqlCommand("SELECT COUNT(*) FROM PURCHASE_ITEMS WHERE ProductId=@id", conn);
            chk2.Parameters.AddWithValue("@id", id);
            if ((int)chk2.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: product has purchase records.");

            using var cmd = new SqlCommand("DELETE FROM PRODUCTS WHERE ProductId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Product> GetLowStockProducts()
        {
            return GetAll().Where(p => p.IsLowStock || p.IsOutOfStock).ToList();
        }

        public List<Product> GetForPOS(string search = "")
        {
            return GetAll(search).Where(p => p.StockQuantity > 0).ToList();
        }
    }
}
