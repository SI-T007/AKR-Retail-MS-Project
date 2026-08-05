namespace AKR_Project.Models
{
    // ── Nadra E-Sahulat Service Type (dynamic) ───────────────────────────────
    public class ESahulatServiceType
    {
        public int    ServiceTypeId   { get; set; }
        public string ServiceTypeName { get; set; } = string.Empty;
    }

    // ── Wallet Deposit ───────────────────────────────────────────────────────
    public class ESahulatDeposit
    {
        public int      DepositId   { get; set; }
        public decimal  Amount      { get; set; }
        public string   Description { get; set; } = string.Empty;
        public DateTime Date        { get; set; }
    }

    // ── Customer Service Entry ───────────────────────────────────────────────
    public class ESahulatEntry
    {
        public int      EntryId         { get; set; }
        public string   CustomerName    { get; set; } = string.Empty;
        public string   ServiceType     { get; set; } = string.Empty;
        public decimal  Fee             { get; set; }   // fee charged to customer
        public decimal  GovtFee         { get; set; }   // govt fee (manual info only)
        public string   Notes           { get; set; } = string.Empty;
        public DateTime Date            { get; set; }
    }
}
