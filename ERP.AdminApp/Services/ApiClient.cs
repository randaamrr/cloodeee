using System.Net.Http.Json;

namespace ERP.AdminApp.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body)
    {
        var response = await _http.PostAsJsonAsync(url, body);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResponse>();
    }

    public async Task<bool> PostAsync<TRequest>(string url, TRequest body)
    {
        var response = await _http.PostAsJsonAsync(url, body);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PutAsync<TRequest>(string url, TRequest body)
    {
        var response = await _http.PutAsJsonAsync(url, body);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> PatchAsync<TRequest>(string url, TRequest body)
    {
        var response = await _http.PatchAsJsonAsync(url, body);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string url)
    {
        var response = await _http.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }
}
