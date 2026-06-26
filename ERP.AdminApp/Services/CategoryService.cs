using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class CategoryService
{
    private readonly ApiClient _api;

    public CategoryService(ApiClient api)
    {
        _api = api;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        try
        {
            return await _api.GetAsync<List<Category>>("api/categories") ?? new List<Category>();
        }
        catch
        {
            return new List<Category>();
        }
    }

    public async Task<bool> AddCategoryAsync(CreateCategoryRequest request)
    {
        try
        {
            var dto = new { Name = request.Name };
            var result = await _api.PostAsync<object, Category>("api/categories", dto);
            return result != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        try
        {
            return await _api.DeleteAsync($"api/categories/{id}");
        }
        catch
        {
            return false;
        }
    }
}
