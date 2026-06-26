using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class InvoicesPage : ContentPage
{
    private readonly InvoiceService _invoiceService;

    public InvoicesPage(InvoiceService invoiceService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadInvoicesAsync();
    }

    private async Task LoadInvoicesAsync()
    {
        LoadingLabel.IsVisible = true;
        var invoices = await _invoiceService.GetAllAsync();
        InvoicesCollectionView.ItemsSource = null;
        InvoicesCollectionView.ItemsSource = invoices;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadInvoicesAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreateInvoicePage));
    }

    private async void OnChangeStatusClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not Invoice invoice) return;

        string action = await DisplayActionSheet(
            $"تغيير حالة {invoice.InvoiceNumber}",
            "إلغاء", null,
            "Draft", "Confirmed", "Delivered", "Cancelled");

        if (string.IsNullOrEmpty(action) || action == "إلغاء") return;

        bool success = await _invoiceService.UpdateStatusAsync(invoice.Id, action);

        if (success)
            await LoadInvoicesAsync();
        else
            await DisplayAlert("خطأ", "لم يتم تغيير الحالة", "حسناً");
    }
}
