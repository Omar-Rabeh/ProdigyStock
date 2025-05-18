namespace Shared.Contracts.OrderDetail;

public class OrderDetailOperationsContract
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }

    
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}