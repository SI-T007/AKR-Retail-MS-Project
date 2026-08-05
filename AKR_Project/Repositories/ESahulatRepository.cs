using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class ESahulatRepository
    {
        // ── Service Types (Dynamic) ───────────────────────────────────────────

        public List<ESahulatServiceType> GetServiceTypes()
        {
            var list = new List<ESahulatServiceType>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT ServiceTypeId, ServiceTypeName FROM ESAHULAT_SERVICE_TYPES ORDER BY ServiceTypeName", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new ESahulatServiceType { ServiceTypeId = rdr.GetInt32(0), ServiceTypeName = rdr.GetString(1) });
            return list;
        }

        public bool AddServiceType(string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO ESAHULAT_SERVICE_TYPES (ServiceTypeName) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateServiceType(int id, string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE ESAHULAT_SERVICE_TYPES SET ServiceTypeName=@name WHERE ServiceTypeId=@id", conn);
            cmd.Parameters.AddWithValue("@name", name.Trim());
            cmd.Parameters.AddWithValue("@id",   id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteServiceType(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM ESAHULAT_SERVICE_TYPES WHERE ServiceTypeId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Deposits ──────────────────────────────────────────────────────────

        public bool AddDeposit(decimal amount, string description)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO ESAHULAT_DEPOSITS (Amount, Description, Date) VALUES (@amt, @desc, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@amt",  amount);
            cmd.Parameters.AddWithValue("@desc", description.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public decimal GetTotalDeposits()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM ESAHULAT_DEPOSITS", conn);
            return Convert.ToDecimal(cmd.ExecuteScalar() ?? 0);
        }

        public List<ESahulatDeposit> GetDeposits(DateTime? from = null, DateTime? to = null)
        {
            var list = new List<ESahulatDeposit>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT DepositId, Amount, Description, Date FROM ESAHULAT_DEPOSITS WHERE 1=1";
            if (from.HasValue) sql += " AND Date >= @from";
            if (to.HasValue)   sql += " AND Date <= @to";
            sql += " ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new ESahulatDeposit
                {
                    DepositId   = rdr.GetInt32(0),
                    Amount      = rdr.GetDecimal(1),
                    Description = rdr.GetString(2),
                    Date        = rdr.GetDateTime(3)
                });
            return list;
        }

        // ── Customer Entries ──────────────────────────────────────────────────

        public bool AddEntry(ESahulatEntry entry)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO ESAHULAT_ENTRIES
                           (CustomerName, ServiceType, Fee, GovtFee, Notes, Date)
                           VALUES (@name, @svc, @fee, @govt, @notes, GETDATE())";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",  entry.CustomerName.Trim());
            cmd.Parameters.AddWithValue("@svc",   entry.ServiceType);
            cmd.Parameters.AddWithValue("@fee",   entry.Fee);
            cmd.Parameters.AddWithValue("@govt",  entry.GovtFee);
            cmd.Parameters.AddWithValue("@notes", entry.Notes.Trim());
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<ESahulatEntry> GetEntries(DateTime? from = null, DateTime? to = null, string search = "")
        {
            var list = new List<ESahulatEntry>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT EntryId, CustomerName, ServiceType, Fee, GovtFee, Notes, Date FROM ESAHULAT_ENTRIES WHERE 1=1";
            if (from.HasValue)                      sql += " AND Date >= @from";
            if (to.HasValue)                        sql += " AND Date <= @to";
            if (!string.IsNullOrWhiteSpace(search)) sql += " AND (CustomerName LIKE @search OR ServiceType LIKE @search)";
            sql += " ORDER BY Date DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue)                      cmd.Parameters.AddWithValue("@from",   from.Value.Date);
            if (to.HasValue)                        cmd.Parameters.AddWithValue("@to",     to.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new ESahulatEntry
                {
                    EntryId      = rdr.GetInt32(0),
                    CustomerName = rdr.GetString(1),
                    ServiceType  = rdr.GetString(2),
                    Fee          = rdr.GetDecimal(3),
                    GovtFee      = rdr.GetDecimal(4),
                    Notes        = rdr.GetString(5),
                    Date         = rdr.GetDateTime(6)
                });
            return list;
        }

        public decimal GetTotalIncome(DateTime? from = null, DateTime? to = null)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT ISNULL(SUM(Fee), 0) FROM ESAHULAT_ENTRIES WHERE 1=1";
            if (from.HasValue) sql += " AND Date >= @from";
            if (to.HasValue)   sql += " AND Date <= @to";
            using var cmd = new SqlCommand(sql, conn);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",   to.Value.Date.AddDays(1));
            return Convert.ToDecimal(cmd.ExecuteScalar() ?? 0);
        }
    }
}
