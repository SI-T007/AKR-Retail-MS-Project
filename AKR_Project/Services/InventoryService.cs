using AKR_Project.Models;
using AKR_Project.Repositories;

namespace AKR_Project.Services
{
    public class InventoryService
    {
        private readonly ProductRepository  _productRepo  = new();
        private readonly CategoryRepository _categoryRepo = new();

        // ── Products ──────────────────────────────────────────────────────

        public List<Product> GetAllProducts(string search = "", int categoryId = 0)
            => _productRepo.GetAll(search, categoryId);

        public Product? GetProduct(int id) => _productRepo.GetById(id);

        public (bool Success, string Message) AddProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name))         return (false, "Product name is required.");
            if (p.CategoryId <= 0)                          return (false, "Please select a category.");
            if (p.PurchasePrice < 0)                        return (false, "Purchase price cannot be negative.");
            if (p.SalePrice < 0)                            return (false, "Sale price cannot be negative.");
            if (p.SalePrice < p.PurchasePrice)              return (false, "Sale price should be >= purchase price.");
            if (p.MinStockLevel < 0)                        return (false, "Min stock level cannot be negative.");

            _productRepo.Add(p);
            return (true, "Product added successfully.");
        }

        public (bool Success, string Message) UpdateProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name))  return (false, "Product name is required.");
            if (p.CategoryId <= 0)                   return (false, "Please select a category.");
            if (p.PurchasePrice < 0)                 return (false, "Purchase price cannot be negative.");
            if (p.SalePrice < 0)                     return (false, "Sale price cannot be negative.");

            bool ok = _productRepo.Update(p);
            return ok ? (true, "Product updated successfully.") : (false, "Update failed.");
        }

        public (bool Success, string Message) DeleteProduct(int id)
        {
            try
            {
                bool ok = _productRepo.Delete(id);
                return ok ? (true, "Product deleted.") : (false, "Delete failed.");
            }
            catch (InvalidOperationException ex)
            {
                return (false, ex.Message);
            }
        }

        public List<Product> GetLowStockProducts() => _productRepo.GetLowStockProducts();

        // ── Categories ────────────────────────────────────────────────────

        public List<Category> GetAllCategories() => _categoryRepo.GetAll();

        public (bool Success, string Message) AddCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Category name is required.");
            _categoryRepo.Add(name);
            return (true, "Category added.");
        }

        public (bool Success, string Message) UpdateCategory(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Category name is required.");
            _categoryRepo.Update(id, name);
            return (true, "Category updated.");
        }

        public (bool Success, string Message) DeleteCategory(int id)
        {
            try
            {
                _categoryRepo.Delete(id);
                return (true, "Category deleted.");
            }
            catch (InvalidOperationException ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
