using Core.Entities.Products;
using Shared.Contracts.Product;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static Product ContractToDomain(ProductOperationsContract contract)
        => new Product()
        {
            ProductId = Guid.NewGuid(),
            
            Name = contract.Name,
            Description = contract.Description,
            PictureUrl = contract.PictureUrl,
            
            Length = contract.Length,
            Width  = contract.Width,
            Height = contract.Height,
            Weight = contract.Weight,
            
            UnitPrice = contract.UnitPrice,
            TaxCost = contract.TaxCost,
            
            ProfitPerUnit  = contract.ProfitPerUnit,
            ProductionCost = contract.ProductionCost,
            
            
           
            
        };
    
    public static ProductContract DomainToContract(Product contract)
        => new ProductContract()
        {
            ProductId = contract.ProductId,
            Name = contract.Name,
            Description = contract.Description,
            PictureUrl = contract.PictureUrl,
            
            Length = contract.Length,
            Width  = contract.Width,
            Height = contract.Height,
            Weight = contract.Weight,
            
            UnitPrice = contract.UnitPrice,
            TaxCost = contract.TaxCost,
            
            ProfitPerUnit  = contract.ProfitPerUnit,
            ProductionCost = contract.ProductionCost,
            
            MasterProductId = contract.MasterProduct is not null? contract.MasterProduct.MasterProductId : Guid.Empty

        };
    
    public static void UpdateProduct(Product product, ProductOperationsContract operations)
    {
        product.Name        = string.IsNullOrEmpty(operations.Name)        ? product.Name        : operations.Name;
        product.Description = string.IsNullOrEmpty(operations.Description) ? product.Description : operations.Description;
        product.PictureUrl  = string.IsNullOrEmpty(operations.PictureUrl)  ? product.PictureUrl  : operations.PictureUrl;
        
        
        
        product.Weight         = operations.Weight         == 0 ? product.Weight         : operations.Weight;
        product.Length         = operations.Length         == 0 ? product.Length         : operations.Length;
        product.Width          = operations.Width          == 0 ? product.Width          : operations.Width;
        product.Height         = operations.Height         == 0 ? product.Height         : operations.Height;
        
        product.TaxCost        = operations.TaxCost        == 0 ? product.TaxCost        : operations.TaxCost;
        product.ProfitPerUnit  = operations.ProfitPerUnit  == 0 ? product.ProfitPerUnit  : operations.ProfitPerUnit;
        product.ProductionCost = operations.ProductionCost == 0 ? product.ProductionCost : operations.ProductionCost;
        
        product.UnitPrice      = operations.UnitPrice      == 0 ? product.UnitPrice      : operations.UnitPrice;

        
        product.ModifiedOn = DateTimeOffset.Now;


      //  return product;

    }
}