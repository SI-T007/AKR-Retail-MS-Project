using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class PurchaseRepository
    {
        public int AddPurchase(Purchase purchase)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // Insert purchase header
                string sql = @"INSERT INTO PURCHASES (Date, TotalAmount)
                               OUTPUT INSERTED.PurchaseId
                               VALUES (@date, @total)";
                using var cmd = new SqlCommand(sql, conn, tran);
                cmd.Parameters.AddWithValue("@date",  purchase.Date);
                cmd.Parameters.AddWithValue("@total", purchase.TotalAmount);
                int purchaseId = (int)cmd.ExecuteScalar()!;

                // Insert items and update stock
                foreach (var item in purchase.Items)
                {
                    string itemSql = @"INSERT INTO PURCHASE_ITEMS (PurchaseId, ProductId, Quantity, Price)
                                       VALUES (@pid, @prodId, @qty, @price)";
                    using var itemCmd = new SqlCommand(itemSql, conn, tran);
                    itemCmd.Parameters.AddWithValue("@pid",    purchaseId);
                    itemCmd.Parameters.AddWithValue("@prodId", item.ProductId);
                    itemCmd.Parameters.AddWithValue("@qty",    item.Quantity);
                    itemCmd.Parameters.AddWithValue("@price",  item.Price);
                    itemCmd.ExecuteNonQuery();

                    // Increase stock
                    string stockSql = "UPDATE PRODUCTS SET StockQuantity = StockQuantity + @qty WHERE ProductId = @id";
                    using var stockCmd = new SqlCommand(stockSql, conn, tran);
                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@id",  item.ProductId);
                    stockCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return purchaseId;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public List<Purchase> GetAll(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<Purchase>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = "SELECT PurchaseId, Date, TotalAmount FROM PURCHASES WHERE 1=1";
            if (from.HasValue) sql += " AND Date >= @from";
            if (to.HasValue)   sql += " AND Date <= @to";
            sql += " ORDER BY Date DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new Purchase { PurchaseId = rdr.GetInt32(0), Date = rdr.GetDateTime(1), TotalAmount = rdr.GetDecimal(2) });
            return list;
        }

        public List<PurchaseItem> GetItemsByPurchaseId(int purchaseId)
        {
            var list = new List<PurchaseItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT pi.PurchaseItemId, pi.PurchaseId, pi.ProductId,
                                  p.Name, pi.Quantity, pi.Price
                           FROM PURCHASE_ITEMS pi
                           JOIN PRODUCTS p ON p.ProductId = pi.ProductId
                           WHERE pi.PurchaseId = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", purchaseId);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new PurchaseItem
                {
                    PurchaseItemId = rdr.GetInt32(0),
                    PurchaseId     = rdr.GetInt32(1),
                    ProductId      = rdr.GetInt32(2),
                    ProductName    = rdr.GetString(3),
                    Quantity       = rdr.GetInt32(4),
                    Price          = rdr.GetDecimal(5)
                });
            return list;
        }
    }
}
