using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class SaleRepository
    {
        public int AddSale(Sale sale)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // Insert sale header
                string sql = @"INSERT INTO SALES (InvoiceNumber, Date, TotalAmount, Discount, NetTotal)
                               OUTPUT INSERTED.SaleId
                               VALUES (@inv, @date, @total, @disc, @net)";
                using var cmd = new SqlCommand(sql, conn, tran);
                cmd.Parameters.AddWithValue("@inv",   sale.InvoiceNumber);
                cmd.Parameters.AddWithValue("@date",  sale.Date);
                cmd.Parameters.AddWithValue("@total", sale.TotalAmount);
                cmd.Parameters.AddWithValue("@disc",  sale.Discount);
                cmd.Parameters.AddWithValue("@net",   sale.NetTotal);
                int saleId = (int)cmd.ExecuteScalar()!;

                foreach (var item in sale.Items)
                {
                    // Insert sale item
                    string itemSql = @"INSERT INTO SALE_ITEMS (SaleId, ProductId, Quantity, Price)
                                       VALUES (@sid, @prodId, @qty, @price)";
                    using var itemCmd = new SqlCommand(itemSql, conn, tran);
                    itemCmd.Parameters.AddWithValue("@sid",    saleId);
                    itemCmd.Parameters.AddWithValue("@prodId", item.ProductId);
                    itemCmd.Parameters.AddWithValue("@qty",    item.Quantity);
                    itemCmd.Parameters.AddWithValue("@price",  item.Price);
                    itemCmd.ExecuteNonQuery();

                    // Decrease stock
                    string stockSql = "UPDATE PRODUCTS SET StockQuantity = StockQuantity - @qty WHERE ProductId = @id";
                    using var stockCmd = new SqlCommand(stockSql, conn, tran);
                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@id",  item.ProductId);
                    stockCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return saleId;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public string GenerateInvoiceNumber()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT COUNT(*) FROM SALES";
            using var cmd = new SqlCommand(sql, conn);
            int count = (int)cmd.ExecuteScalar()!;
            return $"INV-{DateTime.Now:yyyyMMdd}-{(count + 1):D4}";
        }

        public List<Sale> GetAll(DateTime? from = null, DateTime? to = null, string search = "")
        {
            var list = new List<Sale>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT SaleId, InvoiceNumber, Date, TotalAmount, Discount, NetTotal FROM SALES WHERE 1=1";
            if (from.HasValue)             sql += " AND Date >= @from";
            if (to.HasValue)               sql += " AND Date <= @to";
            if (!string.IsNullOrEmpty(search)) sql += " AND InvoiceNumber LIKE @search";
            sql += " ORDER BY Date DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue)             cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)               cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));
            if (!string.IsNullOrEmpty(search)) cmd.Parameters.AddWithValue("@search", $"%{search}%");

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Sale
                {
                    SaleId        = rdr.GetInt32(0),
                    InvoiceNumber = rdr.GetString(1),
                    Date          = rdr.GetDateTime(2),
                    TotalAmount   = rdr.GetDecimal(3),
                    Discount      = rdr.GetDecimal(4),
                    NetTotal      = rdr.GetDecimal(5)
                });
            return list;
        }

        public Sale? GetById(int saleId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT SaleId, InvoiceNumber, Date, TotalAmount, Discount, NetTotal FROM SALES WHERE SaleId=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", saleId);
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;
            return new Sale
            {
                SaleId        = rdr.GetInt32(0),
                InvoiceNumber = rdr.GetString(1),
                Date          = rdr.GetDateTime(2),
                TotalAmount   = rdr.GetDecimal(3),
                Discount      = rdr.GetDecimal(4),
                NetTotal      = rdr.GetDecimal(5)
            };
        }

        public List<SaleItem> GetItemsBySaleId(int saleId)
        {
            var list = new List<SaleItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT si.SaleItemId, si.SaleId, si.ProductId, p.Name, si.Quantity, si.Price
                           FROM SALE_ITEMS si
                           JOIN PRODUCTS p ON p.ProductId = si.ProductId
                           WHERE si.SaleId = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", saleId);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new SaleItem
                {
                    SaleItemId  = rdr.GetInt32(0),
                    SaleId      = rdr.GetInt32(1),
                    ProductId   = rdr.GetInt32(2),
                    ProductName = rdr.GetString(3),
                    Quantity    = rdr.GetInt32(4),
                    Price       = rdr.GetDecimal(5)
                });
            return list;
        }
    }
}
