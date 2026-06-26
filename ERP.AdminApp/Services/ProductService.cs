using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    private readonly ApiClient _api;

    public ProductService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        try
        {
            return await _api.GetAsync<List<Product>>("api/products") ?? new List<Product>();
        }
        catch
        {
            return new List<Product>();
        }
    }

    public async Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        try
        {
            var dto = new
            {
                request.SKU,
                request.Name,
                request.CategoryId,
                request.SafeStockQty,
                request.BasePrice,
                request.PurchasePrice
            };
            var result = await _api.PostAsync<object, Product>("api/products", dto);
            return result != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateProductAsync(int id, UpdateProductRequest request, string categoryName)
    {
        try
        {
            var dto = new
            {
                request.SKU,
                request.Name,
                request.CategoryId,
                request.SafeStockQty,
                request.BasePrice,
                request.PurchasePrice
            };
            return await _api.PutAsync($"api/products/{id}", dto);
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            return await _api.DeleteAsync($"api/products/{id}");
        }
        catch
        {
            return false;
        }
    }
}
