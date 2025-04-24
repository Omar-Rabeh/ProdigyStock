namespace Shared.Contracts.MasterProduct;

public class MasterProductOperationsContract
{
    public Guid MasterProductId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;

}