namespace Shared.Contracts.VariantDimension;

public class VariantDimensionOperationsContract
{
    public Guid ProductId { get; set; }
    public Guid VariantTypeId { get; set; }
    public string Value { get; set; }
}