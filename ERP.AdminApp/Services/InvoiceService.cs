using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class InvoiceService
{
    private readonly ApiClient _api;

    public InvoiceService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        try
        {
            return await _api.GetAsync<List<Invoice>>("api/invoices") ?? new List<Invoice>();
        }
        catch
        {
            return new List<Invoice>();
        }
    }

    public async Task<Invoice?> CreateAsync(CreateInvoiceRequest request)
    {
        try
        {
            return await _api.PostAsync<CreateInvoiceRequest, Invoice>("api/invoices", request);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        try
        {
            return await _api.PatchAsync($"api/invoices/{id}/status", new { Status = status });
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Invoice>> GetByCustomerAsync(int customerId)
    {
        try
        {
            return await _api.GetAsync<List<Invoice>>($"api/invoices/by-customer/{customerId}") ?? new List<Invoice>();
        }
        catch
        {
            return new List<Invoice>();
        }
    }
}
