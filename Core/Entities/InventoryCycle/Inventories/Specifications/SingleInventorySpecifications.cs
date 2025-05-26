using Core.Specifications;

namespace Core.Entities.Inventories.Specifications;

public class SingleInventorySpecifications : Specification<Inventory>
{
    public SingleInventorySpecifications(Guid InventoryId ) : base(x => x.InventoryId == InventoryId)
    {
        Includes.Add(x => x.Product);
        Includes.Add(x => x.Warehouse);
    }
}