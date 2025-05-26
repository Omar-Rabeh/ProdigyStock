using Core.Interfaces.Specifications;
using Core.Specifications;

namespace Core.Entities.Inventories.Specifications;

public class InventorySpecifications : Specification<Inventory>
{
    public InventorySpecifications()
    {
        Includes.Add(x => x.Product);
        Includes.Add(x => x.Warehouse);
    }
}