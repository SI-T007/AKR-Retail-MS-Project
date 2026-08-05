using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class EasyLoadRepository
    {
        public List<EasyLoadNetwork> GetAllNetworks()
        {
            var list = new List<EasyLoadNetwork>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT NetworkId, NetworkName, Balance FROM EASYLOAD_NETWORKS ORDER BY NetworkName", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new EasyLoadNetwork { NetworkId=rdr.GetInt32(0), NetworkName=rdr.GetString(1), Balance=rdr.GetDecimal(2) });
            return list;
        }

        public bool UpdateBalance(int networkId, decimal amount, string type)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                string updateSql = type == "Add"
                    ? "UPDATE EASYLOAD_NETWORKS SET Balance = Balance + @amount WHERE NetworkId = @id"
                    : "UPDATE EASYLOAD_NETWORKS SET Balance = Balance - @amount WHERE NetworkId = @id";
                using var updCmd = new SqlCommand(updateSql, conn, tran);
                updCmd.Parameters.AddWithValue("@amount", amount);
                updCmd.Parameters.AddWithValue("@id",     networkId);
                updCmd.ExecuteNonQuery();

                string txSql = "INSERT INTO EASYLOAD_TRANSACTIONS (NetworkId, Amount, Date, Type) VALUES (@nid, @amt, GETDATE(), @type)";
                using var txCmd = new SqlCommand(txSql, conn, tran);
                txCmd.Parameters.AddWithValue("@nid",  networkId);
                txCmd.Parameters.AddWithValue("@amt",  amount);
                txCmd.Parameters.AddWithValue("@type", type);
                txCmd.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch { tran.Rollback(); throw; }
        }

        public List<EasyLoadTransaction> GetTransactions(int networkId = 0)
        {
            var list = new List<EasyLoadTransaction>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT t.TransactionId, t.NetworkId, n.NetworkName, t.Amount, t.Date, t.Type
                           FROM EASYLOAD_TRANSACTIONS t
                           JOIN EASYLOAD_NETWORKS n ON n.NetworkId = t.NetworkId";
            if (networkId > 0) sql += " WHERE t.NetworkId = @nid";
            sql += " ORDER BY t.Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (networkId > 0) cmd.Parameters.AddWithValue("@nid", networkId);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new EasyLoadTransaction { TransactionId=rdr.GetInt32(0), NetworkId=rdr.GetInt32(1), NetworkName=rdr.GetString(2), Amount=rdr.GetDecimal(3), Date=rdr.GetDateTime(4), Type=rdr.GetString(5) });
            return list;
        }
    }
}
