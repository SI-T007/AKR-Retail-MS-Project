namespace AKR_Project.Models
{
    // ── Print Shop Item (pages, cards, stickers, etc.) ──────────────────────
    public class PrintItem
    {
        public int     ItemId        { get; set; }
        public string  ItemName      { get; set; } = string.Empty;
        public string  Unit          { get; set; } = "Sheet";
        public int     StockQty      { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice     { get; set; }
        public int     MinStockLevel { get; set; } = 10;

        public bool IsLowStock   => StockQty > 0 && StockQty <= MinStockLevel;
        public bool IsOutOfStock => StockQty <= 0;
    }

    // ── Print Shop Service Type (dynamic, added by client) ──────────────────
    public class PrintServiceType
    {
        public int    ServiceTypeId   { get; set; }
        public string ServiceTypeName { get; set; } = string.Empty;
    }

    // ── Print Sale Header ────────────────────────────────────────────────────
    public class PrintSale
    {
        public int      SaleId      { get; set; }
        public DateTime Date        { get; set; }
        public decimal  TotalAmount { get; set; }
        public decimal  Discount    { get; set; }
        public decimal  NetTotal    { get; set; }
        public string   Notes       { get; set; } = string.Empty;
        public List<PrintSaleItem> Items { get; set; } = new();
    }

    // ── Print Sale Line Item ─────────────────────────────────────────────────
    public class PrintSaleItem
    {
        public int     SaleItemId  { get; set; }
        public int     SaleId      { get; set; }
        public int     ItemId      { get; set; }
        public string  ItemName    { get; set; } = string.Empty;
        public int     Quantity    { get; set; }
        public decimal Price       { get; set; }
        public decimal Total       => Quantity * Price;
    }

    // ── Print Purchase Header ────────────────────────────────────────────────
    public class PrintPurchase
    {
        public int      PurchaseId  { get; set; }
        public DateTime Date        { get; set; }
        public decimal  TotalAmount { get; set; }
        public List<PrintPurchaseItem> Items { get; set; } = new();
    }

    // ── Print Purchase Line Item ─────────────────────────────────────────────
    public class PrintPurchaseItem
    {
        public int     PurchaseItemId { get; set; }
        public int     PurchaseId     { get; set; }
        public int     ItemId         { get; set; }
        public string  ItemName       { get; set; } = string.Empty;
        public int     Quantity       { get; set; }
        public decimal Price          { get; set; }
        public decimal Total          => Quantity * Price;
    }
}
