using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class CreateInvoicePage : ContentPage
{
    private readonly InvoiceService _invoiceService;
    private readonly CustomerService _customerService;
    private readonly ProductService _productService;
    private readonly List<InvoiceItem> _items = new();

    public CreateInvoicePage(InvoiceService invoiceService, CustomerService customerService, ProductService productService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
        _customerService = customerService;
        _productService = productService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var customers = await _customerService.GetAllAsync();
        CustomerPicker.ItemsSource = customers;

        var products = await _productService.GetAllProductsAsync();
        ProductPicker.ItemsSource = products;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        if (ProductPicker.SelectedItem is not Product product)
        {
            await DisplayAlert("تنبيه", "اختر منتج أولاً", "حسناً");
            return;
        }

        string qtyStr = await DisplayPromptAsync("الكمية", $"أدخل كمية {product.Name}:", keyboard: Keyboard.Numeric, placeholder: "1");
        if (!decimal.TryParse(qtyStr, out decimal qty) || qty <= 0) return;

        _items.Add(new InvoiceItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = qty,
            UnitPrice = product.BasePrice,
            TotalPrice = qty * product.BasePrice
        });

        RefreshItems();
    }

    private void RefreshItems()
    {
        ItemsCollectionView.ItemsSource = null;
        ItemsCollectionView.ItemsSource = _items.ToList();
        var total = _items.Sum(i => i.TotalPrice);
        TotalLabel.Text = $"الإجمالي: {total:N2} ج.م";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (CustomerPicker.SelectedItem is not Customer customer)
        {
            ErrorLabel.Text = "اختر عميل";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (_items.Count == 0)
        {
            ErrorLabel.Text = "أضف صنف واحد على الأقل";
            ErrorLabel.IsVisible = true;
            return;
        }

        decimal.TryParse(DiscountEntry.Text, out decimal discount);

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var request = new CreateInvoiceRequest
        {
            CustomerId = customer.Id,
            SalesRepId = 1,
            Discount = discount,
            Notes = NotesEntry.Text?.Trim() ?? string.Empty,
            Items = _items.Select(i => new CreateInvoiceItemRequest
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        var result = await _invoiceService.CreateAsync(request);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (result != null)
        {
            await DisplayAlert("تم", $"تم إنشاء الفاتورة {result.InvoiceNumber}", "حسناً");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorLabel.Text = "حدث خطأ أثناء إنشاء الفاتورة";
            ErrorLabel.IsVisible = true;
        }
    }
}
