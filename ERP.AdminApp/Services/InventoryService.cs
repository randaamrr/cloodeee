using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class InventoryService
{
    private readonly ApiClient _api;

    public InventoryService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<InventoryTransaction>> GetTransactionsAsync(int? productId = null)
    {
        try
        {
            var url = productId.HasValue
                ? $"api/inventory/transactions?productId={productId.Value}"
                : "api/inventory/transactions";
            return await _api.GetAsync<List<InventoryTransaction>>(url) ?? new List<InventoryTransaction>();
        }
        catch
        {
            return new List<InventoryTransaction>();
        }
    }

    public async Task<bool> AddTransactionAsync(CreateInventoryTransactionRequest request)
    {
        try
        {
            var result = await _api.PostAsync<CreateInventoryTransactionRequest, InventoryTransaction>(
                "api/inventory/transactions", request);
            return result != null;
        }
        catch
        {
            return false;
        }
    }
}
