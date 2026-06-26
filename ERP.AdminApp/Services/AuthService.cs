using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly ApiClient _api;

    public AuthService(ApiClient api)
    {
        _api = api;
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        try
        {
            var request = new { Username = username, Password = password };
            var result = await _api.PostAsync<object, AuthResponse>("api/auth/login", request);
            return result ?? new AuthResponse { Success = false, Message = "لا يوجد استجابة من السيرفر" };
        }
        catch (Exception ex)
        {
            return new AuthResponse { Success = false, Message = $"خطأ في الاتصال: {ex.Message}" };
        }
    }

    public Task<bool> LogoutAsync()
    {
        Preferences.Remove("AuthToken");
        Preferences.Remove("UserRole");
        return Task.FromResult(true);
    }
}
