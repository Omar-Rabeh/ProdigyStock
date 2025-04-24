namespace Shared.Contracts.MasterProduct;

public class MasterProductContract
{
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
}