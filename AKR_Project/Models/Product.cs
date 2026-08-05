namespace AKR_Project.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public string UnitType { get; set; } = "Piece";
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int MinStockLevel { get; set; }

        public bool IsLowStock => StockQuantity > 0 && StockQuantity <= MinStockLevel;
        public bool IsOutOfStock => StockQuantity <= 0;
    }
}
