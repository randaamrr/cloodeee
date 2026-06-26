using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class InventoryPage : ContentPage
{
    private readonly InventoryService _inventoryService;
    private readonly ProductService _productService;

    public InventoryPage(InventoryService inventoryService, ProductService productService)
    {
        InitializeComponent();
        _inventoryService = inventoryService;
        _productService = productService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTransactionsAsync();
    }

    private async Task LoadTransactionsAsync()
    {
        LoadingLabel.IsVisible = true;
        var transactions = await _inventoryService.GetTransactionsAsync();
        TransactionsCollectionView.ItemsSource = null;
        TransactionsCollectionView.ItemsSource = transactions;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadTransactionsAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnAddTransactionClicked(object sender, EventArgs e)
    {
        var products = await _productService.GetAllProductsAsync();
        if (products.Count == 0)
        {
            await DisplayAlert("تنبيه", "لا توجد منتجات. أضف منتجات أولاً", "حسناً");
            return;
        }

        var productNames = products.Select(p => p.Name).ToArray();
        string selectedName = await DisplayActionSheet("اختر المنتج", "إلغاء", null, productNames);
        if (string.IsNullOrEmpty(selectedName) || selectedName == "إلغاء") return;

        var product = products.First(p => p.Name == selectedName);

        string type = await DisplayActionSheet("نوع الحركة", "إلغاء", null,
            "StockIn", "StockOut", "Adjustment", "Return");
        if (string.IsNullOrEmpty(type) || type == "إلغاء") return;

        string qtyStr = await DisplayPromptAsync("الكمية", "أدخل الكمية:", keyboard: Keyboard.Numeric, placeholder: "0");
        if (!decimal.TryParse(qtyStr, out decimal qty) || qty <= 0) return;

        string notes = await DisplayPromptAsync("ملاحظات", "ملاحظات (اختياري):", placeholder: "");

        var request = new CreateInventoryTransactionRequest
        {
            ProductId = product.Id,
            TransactionType = type,
            Quantity = qty,
            Notes = notes?.Trim() ?? string.Empty
        };

        bool success = await _inventoryService.AddTransactionAsync(request);

        if (success)
        {
            await DisplayAlert("تم", "تم إضافة الحركة بنجاح", "حسناً");
            await LoadTransactionsAsync();
        }
        else
        {
            await DisplayAlert("خطأ", "لم يتم إضافة الحركة", "حسناً");
        }
    }
}
