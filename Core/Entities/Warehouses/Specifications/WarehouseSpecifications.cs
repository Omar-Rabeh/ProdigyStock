using Core.Specifications;

namespace Core.Entities.Warehouses.Specifications;

public class WarehouseSpecifications : Specification<Warehouse>
{

    /// <summary>
    /// For Get All Warehouses
    /// </summary>
    public WarehouseSpecifications():base()
    {
        
    }

    public WarehouseSpecifications(Guid warehouseId) : base(x => x.WarehouseId == warehouseId)
    {
        
    }

}