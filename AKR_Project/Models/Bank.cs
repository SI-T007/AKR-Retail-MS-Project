namespace AKR_Project.Models
{
    public class BankAccount
    {
        public int     BankId         { get; set; }
        public string  BankName       { get; set; } = string.Empty;
        public string  AccountTitle   { get; set; } = string.Empty;
        public string  AccountNo      { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public decimal Balance        { get; set; }
    }

    public class BankTransaction
    {
        public int      TransactionId { get; set; }
        public int      BankId        { get; set; }
        public string   BankName      { get; set; } = string.Empty;
        public string   Type          { get; set; } = "CashIn"; // CashIn | CashOut
        public decimal  Amount        { get; set; }
        public string   Description   { get; set; } = string.Empty;
        public DateTime Date          { get; set; }
    }
}
