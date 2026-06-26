using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public class SalesRepSummary
{
    public string RepName { get; set; } = string.Empty;
    public int InvoiceCount { get; set; }
    public decimal TotalSales { get; set; }
}

public partial class SalesRepsTrackingPage : ContentPage
{
    private readonly InvoiceService _invoiceService;

    public SalesRepsTrackingPage(InvoiceService invoiceService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        LoadingLabel.IsVisible = true;

        var invoices = await _invoiceService.GetAllAsync();

        var repSummaries = invoices
            .GroupBy(i => i.SalesRepName)
            .Select(g => new SalesRepSummary
            {
                RepName = g.Key,
                InvoiceCount = g.Count(),
                TotalSales = g.Sum(i => i.NetAmount)
            })
            .OrderByDescending(r => r.TotalSales)
            .ToList();

        RepsCollectionView.ItemsSource = repSummaries;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadDataAsync();
        RefreshView.IsRefreshing = false;
    }
}
