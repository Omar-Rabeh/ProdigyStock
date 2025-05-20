namespace Shared.Contracts.Transaction;

public class TransactionOperationsContract
{
    public Guid OrderDetailId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; }
    
    public DateTimeOffset TransactionDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}