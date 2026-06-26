namespace ERP.AdminApp.Models;

public class CreateInventoryTransactionRequest
{
    public int ProductId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Notes { get; set; } = string.Empty;
}
