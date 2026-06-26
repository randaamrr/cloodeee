using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class CustomersPage : ContentPage
{
    private readonly CustomerService _customerService;

    public CustomersPage(CustomerService customerService)
    {
        InitializeComponent();
        _customerService = customerService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        LoadingLabel.IsVisible = true;
        var customers = await _customerService.GetAllAsync();
        CustomersCollectionView.ItemsSource = null;
        CustomersCollectionView.ItemsSource = customers;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadCustomersAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        string code = await DisplayPromptAsync("عميل جديد", "كود العميل:", placeholder: "C004");
        if (string.IsNullOrWhiteSpace(code)) return;

        string name = await DisplayPromptAsync("عميل جديد", "اسم العميل:", placeholder: "اسم المحل");
        if (string.IsNullOrWhiteSpace(name)) return;

        string phone = await DisplayPromptAsync("عميل جديد", "رقم الهاتف:", placeholder: "01xxxxxxxxx");
        if (string.IsNullOrWhiteSpace(phone)) return;

        string address = await DisplayPromptAsync("عميل جديد", "العنوان:", placeholder: "العنوان");
        if (string.IsNullOrWhiteSpace(address)) return;

        string creditStr = await DisplayPromptAsync("عميل جديد", "حد الائتمان:", placeholder: "50000", keyboard: Keyboard.Numeric);
        if (!decimal.TryParse(creditStr, out decimal creditLimit)) return;

        var request = new CreateCustomerRequest(code.Trim(), name.Trim(), phone.Trim(), address.Trim(), creditLimit);
        bool success = await _customerService.CreateAsync(request);

        if (success)
            await LoadCustomersAsync();
        else
            await DisplayAlert("خطأ", "لم يتم الإضافة، حاول مرة أخرى", "حسناً");
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not Customer customer) return;

        string name = await DisplayPromptAsync("تعديل عميل", "اسم العميل:", initialValue: customer.Name);
        if (string.IsNullOrWhiteSpace(name)) return;

        string phone = await DisplayPromptAsync("تعديل عميل", "رقم الهاتف:", initialValue: customer.Phone);
        if (string.IsNullOrWhiteSpace(phone)) return;

        string address = await DisplayPromptAsync("تعديل عميل", "العنوان:", initialValue: customer.Address);
        if (string.IsNullOrWhiteSpace(address)) return;

        string creditStr = await DisplayPromptAsync("تعديل عميل", "حد الائتمان:", initialValue: customer.CreditLimit.ToString(), keyboard: Keyboard.Numeric);
        if (!decimal.TryParse(creditStr, out decimal creditLimit)) return;

        var request = new CreateCustomerRequest(customer.Code, name.Trim(), phone.Trim(), address.Trim(), creditLimit);
        bool success = await _customerService.UpdateAsync(customer.Id, request);

        if (success)
            await LoadCustomersAsync();
        else
            await DisplayAlert("خطأ", "لم يتم التعديل، حاول مرة أخرى", "حسناً");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not Customer customer) return;

        bool confirm = await DisplayAlert("تأكيد الحذف", $"هل تريد حذف العميل '{customer.Name}'؟", "حذف", "إلغاء");
        if (!confirm) return;

        bool success = await _customerService.DeleteAsync(customer.Id);

        if (success)
            await LoadCustomersAsync();
        else
            await DisplayAlert("خطأ", "لم يتم الحذف، حاول مرة أخرى", "حسناً");
    }
}
