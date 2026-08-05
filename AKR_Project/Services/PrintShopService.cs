using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class PrintShopService
    {
        private readonly PrintShopRepository _repo = new();

        // ── Service Types ─────────────────────────────────────────────────────
        public List<PrintServiceType> GetServiceTypes() => _repo.GetServiceTypes();

        public (bool Success, string Message) AddServiceType(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Service type name is required.");
            _repo.AddServiceType(name);
            return (true, $"Service type '{name}' added.");
        }

        public (bool Success, string Message) UpdateServiceType(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
            _repo.UpdateServiceType(id, name);
            return (true, "Updated.");
        }

        public (bool Success, string Message) DeleteServiceType(int id)
        {
            _repo.DeleteServiceType(id);
            return (true, "Deleted.");
        }

        // ── Items ─────────────────────────────────────────────────────────────
        public List<PrintItem> GetAllItems(string search = "") => _repo.GetAllItems(search);

        public (bool Success, string Message) AddItem(PrintItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ItemName)) return (false, "Item name is required.");
            if (item.SalePrice <= 0)                      return (false, "Sale price must be greater than zero.");
            _repo.AddItem(item);
            return (true, $"'{item.ItemName}' added to inventory.");
        }

        public (bool Success, string Message) UpdateItem(PrintItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ItemName)) return (false, "Item name is required.");
            if (item.SalePrice <= 0)                      return (false, "Sale price must be greater than zero.");
            _repo.UpdateItem(item);
            return (true, "Item updated.");
        }

        public (bool Success, string Message) DeleteItem(int itemId)
        {
            try
            {
                _repo.DeleteItem(itemId);
                return (true, "Item deleted.");
            }
            catch (InvalidOperationException ex) { return (false, ex.Message); }
        }

        // ── Sales ─────────────────────────────────────────────────────────────
        public (bool Success, string Message, int SaleId) AddSale(PrintSale sale)
        {
            if (sale.Items.Count == 0) return (false, "Cart is empty.", 0);

            // Stock guard
            var items = _repo.GetAllItems();
            foreach (var si in sale.Items)
            {
                var inv = items.FirstOrDefault(i => i.ItemId == si.ItemId);
                if (inv == null || inv.StockQty < si.Quantity)
                    return (false, $"Insufficient stock for '{si.ItemName}'. Available: {inv?.StockQty ?? 0}", 0);
            }

            sale.TotalAmount = sale.Items.Sum(i => i.Total);
            sale.NetTotal    = sale.TotalAmount - sale.Discount;
            int id = _repo.AddSale(sale);
            return (true, "Sale saved successfully.", id);
        }

        public List<PrintSale> GetSales(DateTime? from = null, DateTime? to = null) => _repo.GetSales(from, to);

        // ── Purchases ─────────────────────────────────────────────────────────
        public (bool Success, string Message) AddPurchase(PrintPurchase purchase)
        {
            if (purchase.Items.Count == 0) return (false, "Purchase cart is empty.");
            purchase.TotalAmount = purchase.Items.Sum(i => i.Total);
            _repo.AddPurchase(purchase);
            return (true, "Purchase saved. Stock updated.");
        }

        public List<PrintPurchase> GetPurchases(DateTime? from = null, DateTime? to = null) => _repo.GetPurchases(from, to);
    }
}
