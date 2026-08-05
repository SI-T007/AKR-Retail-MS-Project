namespace AKR_Project.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty; // LowStock, OutOfStock, LowBalance, Backup
        public bool IsRead { get; set; }
    }
}
