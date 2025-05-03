namespace Shared.Contracts.VariantDimension;

public class VariantDimensionContract
{
    public Guid ProductId { get; set; }
    public Guid VariantTypeId { get; set; }
    public string Value { get; set; }

}