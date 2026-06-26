namespace ERP.AdminApp.Models;

public class CreateInvoiceItemRequest
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
