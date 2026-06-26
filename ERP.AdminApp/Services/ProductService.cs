using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    // ===== اتغيّر لـ false لما الـ API يجهز =====
    private const bool UseMockData = true;

    // Mock Data — static عشان التعديلات تتحفظ في الجلسة
    private static readonly List<Product> _mockProducts = new()
    {
        new Product { Id = 1, SKU = "SKU-001", Name = "زيت عباد الشمس", CategoryId = 1, CategoryName = "زيوت",    CurrentQty = 120, SafeStockQty = 20,  BasePrice = 85.00m,  PurchasePrice = 70.00m, IsActive = true },
        new Product { Id = 2, SKU = "SKU-002", Name = "عصير برتقال",     CategoryId = 2, CategoryName = "مشروبات", CurrentQty = 80,  SafeStockQty = 15,  BasePrice = 25.00m,  PurchasePrice = 18.00m, IsActive = true },
        new Product { Id = 3, SKU = "SKU-003", Name = "صابون غسيل",      CategoryId = 3, CategoryName = "منظفات", CurrentQty = 10,  SafeStockQty = 25,  BasePrice = 45.00m,  PurchasePrice = 30.00m, IsActive = true },
        new Product { Id = 4, SKU = "SKU-004", Name = "أرز بسمتي",       CategoryId = 4, CategoryName = "أغذية",  CurrentQty = 200, SafeStockQty = 50,  BasePrice = 60.00m,  PurchasePrice = 48.00m, IsActive = true },
        new Product { Id = 5, SKU = "SKU-005", Name = "زيت ذرة",         CategoryId = 1, CategoryName = "زيوت",   CurrentQty = 5,   SafeStockQty = 20,  BasePrice = 75.00m,  PurchasePrice = 60.00m, IsActive = true },
    };

    private static int _nextId = 6;

    // ─── GET ALL ─────────────────────────────────────────────────────────────
    public Task<List<Product>> GetAllProductsAsync()
    {
        if (UseMockData)
            return Task.FromResult(_mockProducts.ToList());

        // TODO: var response = await _httpClient.GetFromJsonAsync<List<Product>>("api/products");
        return Task.FromResult(new List<Product>());
    }

    // ─── ADD ─────────────────────────────────────────────────────────────────
    public Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        if (UseMockData)
        {
            _mockProducts.Add(new Product
            {
                Id            = _nextId++,
                SKU           = request.SKU,
                Name          = request.Name,
                CategoryId    = request.CategoryId,
                CategoryName  = categoryName,
                CurrentQty    = 0,
                SafeStockQty  = request.SafeStockQty,
                BasePrice     = request.BasePrice,
                PurchasePrice = request.PurchasePrice,
                IsActive      = true
            });
            return Task.FromResult(true);
        }

        // TODO: var response = await _httpClient.PostAsJsonAsync("api/products", request);
        return Task.FromResult(false);
    }

    // ─── UPDATE ──────────────────────────────────────────────────────────────
    public Task<bool> UpdateProductAsync(int id, UpdateProductRequest request, string categoryName)
    {
        if (UseMockData)
        {
            var product = _mockProducts.FirstOrDefault(p => p.Id == id);
            if (product == null) return Task.FromResult(false);

            product.SKU           = request.SKU;
            product.Name          = request.Name;
            product.CategoryId    = request.CategoryId;
            product.CategoryName  = categoryName;
            product.SafeStockQty  = request.SafeStockQty;
            product.BasePrice     = request.BasePrice;
            product.PurchasePrice = request.PurchasePrice;
            product.IsActive      = request.IsActive;

            return Task.FromResult(true);
        }

        // TODO: var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", request);
        return Task.FromResult(false);
    }

    // ─── DELETE ──────────────────────────────────────────────────────────────
    public Task<bool> DeleteProductAsync(int id)
    {
        if (UseMockData)
        {
            var product = _mockProducts.FirstOrDefault(p => p.Id == id);
            if (product == null) return Task.FromResult(false);
            _mockProducts.Remove(product);
            return Task.FromResult(true);
        }

        // TODO: var response = await _httpClient.DeleteAsync($"api/products/{id}");
        return Task.FromResult(false);
    }
}
