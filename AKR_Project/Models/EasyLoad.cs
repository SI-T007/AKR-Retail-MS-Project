namespace AKR_Project.Models
{
    public class EasyLoadNetwork
    {
        public int NetworkId { get; set; }
        public string NetworkName { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class EasyLoadTransaction
    {
        public int TransactionId { get; set; }
        public int NetworkId { get; set; }
        public string NetworkName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } = "Sale"; // Sale or Add
    }
}
