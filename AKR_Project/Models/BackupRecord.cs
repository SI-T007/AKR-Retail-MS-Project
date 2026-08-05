namespace AKR_Project.Models
{
    public class BackupRecord
    {
        public int BackupId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }
}
