namespace Shared.Contracts.Product;

public class ProductContract
{
    public Guid ProductId     { get; set; }
    public Guid MasterProductId { get; set; }
    
    public string Name        { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PictureUrl  { get; set; } = string.Empty;
    
    public float Length { get; set; }
    public float Width  { get; set; }
    public float Height { get; set; }
    public float Weight { get; set; }

    public decimal UnitPrice      { get; set; }
    public decimal TaxCost        { get; set; }
    public decimal ProfitPerUnit  { get; set; }
    public decimal ProductionCost { get; set; }
}