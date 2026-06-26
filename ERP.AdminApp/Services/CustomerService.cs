using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class CustomerService
{
    private readonly ApiClient _api;

    public CustomerService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        try
        {
            return await _api.GetAsync<List<Customer>>("api/customers") ?? new List<Customer>();
        }
        catch
        {
            return new List<Customer>();
        }
    }

    public async Task<bool> CreateAsync(CreateCustomerRequest request)
    {
        try
        {
            var result = await _api.PostAsync<object, Customer>("api/customers", request);
            return result != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateAsync(int id, CreateCustomerRequest request)
    {
        try
        {
            return await _api.PutAsync($"api/customers/{id}", request);
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            return await _api.DeleteAsync($"api/customers/{id}");
        }
        catch
        {
            return false;
        }
    }
}
