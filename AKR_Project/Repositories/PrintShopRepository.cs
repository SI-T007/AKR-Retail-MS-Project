using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class PrintShopRepository
    {
        // ── Service Types (Dynamic) ───────────────────────────────────────────

        public List<PrintServiceType> GetServiceTypes()
        {
            var list = new List<PrintServiceType>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT ServiceTypeId, ServiceTypeName FROM PRINT_SERVICE_TYPES ORDER BY ServiceTypeName", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new PrintServiceType { ServiceTypeId = rdr.GetInt32(0), ServiceTypeName = rdr.GetString(1) });
            return list;
        }

        public bool AddServiceType(string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO PRINT_SERVICE_TYPES (ServiceTypeName) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateServiceType(int id, string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE PRINT_SERVICE_TYPES SET ServiceTypeName=@name WHERE ServiceTypeId=@id", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            cmd.Parameters.AddWithValue("@id",   id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteServiceType(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM PRINT_SERVICE_TYPES WHERE ServiceTypeId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Items ─────────────────────────────────────────────────────────────

        public List<PrintItem> GetAllItems(string search = "")
        {
            var list = new List<PrintItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT ItemId, ItemName, Unit, StockQty, PurchasePrice, SalePrice, MinStockLevel FROM PRINT_ITEMS WHERE 1=1";
            if (!string.IsNullOrWhiteSpace(search)) sql += " AND ItemName LIKE @search";
            sql += " ORDER BY ItemName";
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new PrintItem
                {
                    ItemId        = rdr.GetInt32(0),
                    ItemName      = rdr.GetString(1),
                    Unit          = rdr.GetString(2),
                    StockQty      = rdr.GetInt32(3),
                    PurchasePrice = rdr.GetDecimal(4),
                    SalePrice     = rdr.GetDecimal(5),
                    MinStockLevel = rdr.GetInt32(6)
                });
            return list;
        }

        public int AddItem(PrintItem item)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO PRINT_ITEMS (ItemName, Unit, StockQty, PurchasePrice, SalePrice, MinStockLevel)
                           OUTPUT INSERTED.ItemId
                           VALUES (@name, @unit, @stock, @pp, @sp, @min)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",  item.ItemName.Trim());
            cmd.Parameters.AddWithValue("@unit",  item.Unit);
            cmd.Parameters.AddWithValue("@stock", item.StockQty);
            cmd.Parameters.AddWithValue("@pp",    item.PurchasePrice);
            cmd.Parameters.AddWithValue("@sp",    item.SalePrice);
            cmd.Parameters.AddWithValue("@min",   item.MinStockLevel);
            return (int)cmd.ExecuteScalar()!;
        }

        public bool UpdateItem(PrintItem item)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE PRINT_ITEMS SET ItemName=@name, Unit=@unit, StockQty=@stock,
                           PurchasePrice=@pp, SalePrice=@sp, MinStockLevel=@min WHERE ItemId=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",  item.ItemName.Trim());
            cmd.Parameters.AddWithValue("@unit",  item.Unit);
            cmd.Parameters.AddWithValue("@stock", item.StockQty);
            cmd.Parameters.AddWithValue("@pp",    item.PurchasePrice);
            cmd.Parameters.AddWithValue("@sp",    item.SalePrice);
            cmd.Parameters.AddWithValue("@min",   item.MinStockLevel);
            cmd.Parameters.AddWithValue("@id",    item.ItemId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteItem(int itemId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var chk1 = new SqlCommand("SELECT COUNT(*) FROM PRINT_SALE_ITEMS WHERE ItemId=@id", conn);
            chk1.Parameters.AddWithValue("@id", itemId);
            if ((int)chk1.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: item has sale records.");

            using var chk2 = new SqlCommand("SELECT COUNT(*) FROM PRINT_PURCHASE_ITEMS WHERE ItemId=@id", conn);
            chk2.Parameters.AddWithValue("@id", itemId);
            if ((int)chk2.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: item has purchase records.");

            using var cmd = new SqlCommand("DELETE FROM PRINT_ITEMS WHERE ItemId=@id", conn);
            cmd.Parameters.AddWithValue("@id", itemId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Sales ─────────────────────────────────────────────────────────────

        public int AddSale(PrintSale sale)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                string saleSql = @"INSERT INTO PRINT_SALES (Date, TotalAmount, Discount, NetTotal, Notes)
                                   OUTPUT INSERTED.SaleId
                                   VALUES (@date, @total, @disc, @net, @notes)";
                using var saleCmd = new SqlCommand(saleSql, conn, tran);
                saleCmd.Parameters.AddWithValue("@date",  sale.Date);
                saleCmd.Parameters.AddWithValue("@total", sale.TotalAmount);
                saleCmd.Parameters.AddWithValue("@disc",  sale.Discount);
                saleCmd.Parameters.AddWithValue("@net",   sale.NetTotal);
                saleCmd.Parameters.AddWithValue("@notes", sale.Notes);
                int saleId = (int)saleCmd.ExecuteScalar()!;

                foreach (var item in sale.Items)
                {
                    using var itemCmd = new SqlCommand(
                        "INSERT INTO PRINT_SALE_ITEMS (SaleId, ItemId, Quantity, Price) VALUES (@sid, @iid, @qty, @price)",
                        conn, tran);
                    itemCmd.Parameters.AddWithValue("@sid",   saleId);
                    itemCmd.Parameters.AddWithValue("@iid",   item.ItemId);
                    itemCmd.Parameters.AddWithValue("@qty",   item.Quantity);
                    itemCmd.Parameters.AddWithValue("@price", item.Price);
                    itemCmd.ExecuteNonQuery();

                    // Decrement stock
                    using var stockCmd = new SqlCommand(
                        "UPDATE PRINT_ITEMS SET StockQty = StockQty - @qty WHERE ItemId = @id", conn, tran);
                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@id",  item.ItemId);
                    stockCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return saleId;
            }
            catch { tran.Rollback(); throw; }
        }

        public List<PrintSale> GetSales(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<PrintSale>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT SaleId, Date, TotalAmount, Discount, NetTotal, Notes FROM PRINT_SALES WHERE 1=1";
            if (from.HasValue) sql += " AND Date >= @from";
            if (to.HasValue)   sql += " AND Date <= @to";
            sql += " ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new PrintSale
                {
                    SaleId      = rdr.GetInt32(0),
                    Date        = rdr.GetDateTime(1),
                    TotalAmount = rdr.GetDecimal(2),
                    Discount    = rdr.GetDecimal(3),
                    NetTotal    = rdr.GetDecimal(4),
                    Notes       = rdr.GetString(5)
                });
            return list;
        }

        // ── Purchases ─────────────────────────────────────────────────────────

        public int AddPurchase(PrintPurchase purchase)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using var purCmd = new SqlCommand(
                    "INSERT INTO PRINT_PURCHASES (Date, TotalAmount) OUTPUT INSERTED.PurchaseId VALUES (@date, @total)",
                    conn, tran);
                purCmd.Parameters.AddWithValue("@date",  purchase.Date);
                purCmd.Parameters.AddWithValue("@total", purchase.TotalAmount);
                int purId = (int)purCmd.ExecuteScalar()!;

                foreach (var item in purchase.Items)
                {
                    using var itemCmd = new SqlCommand(
                        "INSERT INTO PRINT_PURCHASE_ITEMS (PurchaseId, ItemId, Quantity, Price) VALUES (@pid, @iid, @qty, @price)",
                        conn, tran);
                    itemCmd.Parameters.AddWithValue("@pid",   purId);
                    itemCmd.Parameters.AddWithValue("@iid",   item.ItemId);
                    itemCmd.Parameters.AddWithValue("@qty",   item.Quantity);
                    itemCmd.Parameters.AddWithValue("@price", item.Price);
                    itemCmd.ExecuteNonQuery();

                    // Increment stock
                    using var stockCmd = new SqlCommand(
                        "UPDATE PRINT_ITEMS SET StockQty = StockQty + @qty WHERE ItemId = @id", conn, tran);
                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@id",  item.ItemId);
                    stockCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return purId;
            }
            catch { tran.Rollback(); throw; }
        }

        public List<PrintPurchase> GetPurchases(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<PrintPurchase>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT PurchaseId, Date, TotalAmount FROM PRINT_PURCHASES WHERE 1=1";
            if (from.HasValue) sql += " AND Date >= @from";
            if (to.HasValue)   sql += " AND Date <= @to";
            sql += " ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new PrintPurchase { PurchaseId = rdr.GetInt32(0), Date = rdr.GetDateTime(1), TotalAmount = rdr.GetDecimal(2) });
            return list;
        }
    }
}
