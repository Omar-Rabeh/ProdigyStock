namespace Shared.Contracts.Warehouse;

public class WarehouseContract
{
    public Guid WarehouseId { get; set; } = Guid.Empty;
    public Guid ManagerId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public decimal Capacity { get; set; } = decimal.Zero;
    
    
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}