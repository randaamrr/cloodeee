using ERP.AdminApp.Data;
using ERP.AdminApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly LocalDbContext _context;

    public AuthService(LocalDbContext context)
    {
        _context = context;
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "اسم المستخدم أو كلمة المرور غير صحيحة"
                };
            }

            return new AuthResponse
            {
                Success = true,
                Token = user.Id.ToString(),
                Message = "تم تسجيل الدخول بنجاح",
                Role = user.Role
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse
            {
                Success = false,
                Message = $"خطأ: {ex.Message}"
            };
        }
    }

    public Task<bool> LogoutAsync()
    {
        Preferences.Remove("AuthToken");
        Preferences.Remove("UserRole");
        return Task.FromResult(true);
    }
}
