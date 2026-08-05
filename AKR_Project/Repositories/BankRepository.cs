using AKR_Project.Database;
using AKR_Project.Models;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Repositories
{
    public class BankRepository
    {
        // ── Bank Accounts ─────────────────────────────────────────────────────

        public List<BankAccount> GetAllBanks()
        {
            var list = new List<BankAccount>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT BankId, BankName, AccountTitle, AccountNo, OpeningBalance, Balance FROM BANK_ACCOUNTS ORDER BY BankName", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new BankAccount
                {
                    BankId         = rdr.GetInt32(0),
                    BankName       = rdr.GetString(1),
                    AccountTitle   = rdr.GetString(2),
                    AccountNo      = rdr.GetString(3),
                    OpeningBalance = rdr.GetDecimal(4),
                    Balance        = rdr.GetDecimal(5)
                });
            return list;
        }

        public int AddBank(BankAccount bank)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO BANK_ACCOUNTS (BankName, AccountTitle, AccountNo, OpeningBalance, Balance)
                           OUTPUT INSERTED.BankId
                           VALUES (@name, @title, @accNo, @opening, @opening)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",    bank.BankName.Trim());
            cmd.Parameters.AddWithValue("@title",   bank.AccountTitle.Trim());
            cmd.Parameters.AddWithValue("@accNo",   bank.AccountNo.Trim());
            cmd.Parameters.AddWithValue("@opening", bank.OpeningBalance);
            return (int)cmd.ExecuteScalar()!;
        }

        public bool UpdateBank(BankAccount bank)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE BANK_ACCOUNTS SET
                           BankName=@name, AccountTitle=@title, AccountNo=@accNo
                           WHERE BankId=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name",  bank.BankName.Trim());
            cmd.Parameters.AddWithValue("@title", bank.AccountTitle.Trim());
            cmd.Parameters.AddWithValue("@accNo", bank.AccountNo.Trim());
            cmd.Parameters.AddWithValue("@id",    bank.BankId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteBank(int bankId)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            // Guard: check if bank has transactions
            using var chk = new SqlCommand("SELECT COUNT(*) FROM BANK_TRANSACTIONS WHERE BankId=@id", conn);
            chk.Parameters.AddWithValue("@id", bankId);
            if ((int)chk.ExecuteScalar()! > 0)
                throw new InvalidOperationException("Cannot delete: bank has transaction records.");

            using var cmd = new SqlCommand("DELETE FROM BANK_ACCOUNTS WHERE BankId=@id", conn);
            cmd.Parameters.AddWithValue("@id", bankId);
            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Cash Transactions ─────────────────────────────────────────────────

        public bool CashIn(int bankId, decimal amount, string description)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using var upd = new SqlCommand(
                    "UPDATE BANK_ACCOUNTS SET Balance = Balance + @amt WHERE BankId = @id", conn, tran);
                upd.Parameters.AddWithValue("@amt", amount);
                upd.Parameters.AddWithValue("@id",  bankId);
                upd.ExecuteNonQuery();

                using var ins = new SqlCommand(
                    "INSERT INTO BANK_TRANSACTIONS (BankId, Type, Amount, Description, Date) VALUES (@id, 'CashIn', @amt, @desc, GETDATE())",
                    conn, tran);
                ins.Parameters.AddWithValue("@id",   bankId);
                ins.Parameters.AddWithValue("@amt",  amount);
                ins.Parameters.AddWithValue("@desc", description.Trim());
                ins.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch { tran.Rollback(); throw; }
        }

        public bool CashOut(int bankId, decimal amount, string description)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using var upd = new SqlCommand(
                    "UPDATE BANK_ACCOUNTS SET Balance = Balance - @amt WHERE BankId = @id", conn, tran);
                upd.Parameters.AddWithValue("@amt", amount);
                upd.Parameters.AddWithValue("@id",  bankId);
                upd.ExecuteNonQuery();

                using var ins = new SqlCommand(
                    "INSERT INTO BANK_TRANSACTIONS (BankId, Type, Amount, Description, Date) VALUES (@id, 'CashOut', @amt, @desc, GETDATE())",
                    conn, tran);
                ins.Parameters.AddWithValue("@id",   bankId);
                ins.Parameters.AddWithValue("@amt",  amount);
                ins.Parameters.AddWithValue("@desc", description.Trim());
                ins.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch { tran.Rollback(); throw; }
        }

        public List<BankTransaction> GetTransactions(int bankId = 0, DateTime? from = null, DateTime? to = null)
        {
            var list = new List<BankTransaction>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT t.TransactionId, t.BankId, b.BankName, t.Type, t.Amount, t.Description, t.Date
                           FROM BANK_TRANSACTIONS t
                           JOIN BANK_ACCOUNTS b ON b.BankId = t.BankId
                           WHERE 1=1";
            if (bankId > 0)     sql += " AND t.BankId = @bankId";
            if (from.HasValue)  sql += " AND t.Date >= @from";
            if (to.HasValue)    sql += " AND t.Date <= @to";
            sql += " ORDER BY t.Date DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (bankId > 0)    cmd.Parameters.AddWithValue("@bankId", bankId);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from",   from.Value.Date);
            if (to.HasValue)   cmd.Parameters.AddWithValue("@to",     to.Value.Date.AddDays(1));

            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new BankTransaction
                {
                    TransactionId = rdr.GetInt32(0),
                    BankId        = rdr.GetInt32(1),
                    BankName      = rdr.GetString(2),
                    Type          = rdr.GetString(3),
                    Amount        = rdr.GetDecimal(4),
                    Description   = rdr.GetString(5),
                    Date          = rdr.GetDateTime(6)
                });
            return list;
        }
    }
}
