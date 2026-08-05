using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class SaleService
    {
        private readonly SaleRepository    _saleRepo = new();
        private readonly ProductRepository _prodRepo = new();

        public List<Product> GetAvailableProducts(string search = "")
            => _prodRepo.GetForPOS(search);

        public string GetNextInvoiceNumber()
            => _saleRepo.GenerateInvoiceNumber();

        public (bool Success, string Message, int SaleId) AddSale(List<SaleItem> items, decimal discount)
        {
            if (items == null || items.Count == 0)
                return (false, "No items in cart.", 0);

            // Validate stock for each item
            foreach (var item in items)
            {
                var product = _prodRepo.GetById(item.ProductId);
                if (product == null)
                    return (false, $"Product not found: {item.ProductName}", 0);
                if (item.Quantity > product.StockQuantity)
                    return (false, $"Insufficient stock for '{item.ProductName}'.\nAvailable: {product.StockQuantity}", 0);
                if (item.Quantity <= 0)
                    return (false, $"Quantity must be > 0 for '{item.ProductName}'.", 0);
            }

            decimal total   = items.Sum(i => i.Total);
            decimal netTotal = total - discount;
            if (netTotal < 0) return (false, "Discount cannot exceed total amount.", 0);

            var sale = new Sale
            {
                InvoiceNumber = GetNextInvoiceNumber(),
                Date          = DateTime.Now,
                TotalAmount   = total,
                Discount      = discount,
                NetTotal      = netTotal,
                Items         = items
            };

            int id = _saleRepo.AddSale(sale);
            sale.SaleId = id;
            return (true, sale.InvoiceNumber, id);
        }

        public List<Sale> GetSalesHistory(DateTime? from = null, DateTime? to = null, string search = "")
            => _saleRepo.GetAll(from, to, search);

        public Sale? GetSaleById(int id) => _saleRepo.GetById(id);

        public List<SaleItem> GetSaleItems(int saleId)
            => _saleRepo.GetItemsBySaleId(saleId);
    }
}
