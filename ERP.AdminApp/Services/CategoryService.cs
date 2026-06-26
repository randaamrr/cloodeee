using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class CategoryService
{
    // ===== اتغيّر لـ false لما الـ API يجهز =====
    private const bool UseMockData = true;

    private static readonly List<Category> _mockCategories = new()
    {
        new Category { Id = 1, Name = "زيوت" },
        new Category { Id = 2, Name = "مشروبات" },
        new Category { Id = 3, Name = "منظفات" },
        new Category { Id = 4, Name = "أغذية" },
    };

    private static int _nextId = 5;

    public Task<List<Category>> GetAllCategoriesAsync()
    {
        if (UseMockData)
            return Task.FromResult(_mockCategories.ToList());

        // TODO: var response = await _httpClient.GetFromJsonAsync<List<Category>>("api/categories");
        return Task.FromResult(new List<Category>());
    }

    public Task<bool> AddCategoryAsync(CreateCategoryRequest request)
    {
        if (UseMockData)
        {
            _mockCategories.Add(new Category { Id = _nextId++, Name = request.Name });
            return Task.FromResult(true);
        }

        // TODO: var response = await _httpClient.PostAsJsonAsync("api/categories", request);
        return Task.FromResult(false);
    }

    public Task<bool> DeleteCategoryAsync(int id)
    {
        if (UseMockData)
        {
            var item = _mockCategories.FirstOrDefault(c => c.Id == id);
            if (item != null) _mockCategories.Remove(item);
            return Task.FromResult(true);
        }

        // TODO: var response = await _httpClient.DeleteAsync($"api/categories/{id}");
        return Task.FromResult(false);
    }
}
