namespace ERP.AdminApp.Models;

public class CreateInvoiceRequest
{
    public int CustomerId { get; set; }
    public int SalesRepId { get; set; }
    public decimal Discount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<CreateInvoiceItemRequest> Items { get; set; } = new();
}
