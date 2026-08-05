using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class PurchaseService
    {
        private readonly PurchaseRepository _repo = new();
        private readonly ProductRepository  _prodRepo = new();

        public List<Product> GetAllProducts() => _prodRepo.GetAll();

        public (bool Success, string Message, int PurchaseId) AddPurchase(List<PurchaseItem> items)
        {
            if (items == null || items.Count == 0)
                return (false, "No items in purchase.", 0);

            foreach (var item in items)
            {
                if (item.Quantity <= 0)  return (false, $"Quantity for '{item.ProductName}' must be > 0.", 0);
                if (item.Price < 0)      return (false, $"Price for '{item.ProductName}' cannot be negative.", 0);
            }

            var purchase = new Purchase
            {
                Date        = DateTime.Now,
                TotalAmount = items.Sum(i => i.Total),
                Items       = items
            };

            int id = _repo.AddPurchase(purchase);
            return (true, $"Purchase #{id} recorded. Stock updated.", id);
        }

        public List<Purchase> GetPurchaseHistory(DateTime? from = null, DateTime? to = null)
            => _repo.GetAll(from, to);

        public List<PurchaseItem> GetPurchaseItems(int purchaseId)
            => _repo.GetItemsByPurchaseId(purchaseId);
    }
}
