using Core.Entities.Warehouses;
using Shared.Contracts.Warehouse;

namespace Services.Mapping;

public partial  class MapperHelper
{
    public static Warehouse ContractToDomain( WarehouseOperationsContract parm)
        => new Warehouse()
        {
            WarehouseId = Guid.NewGuid(),
            ManagerId = parm.ManagerId,
            Name      = parm.Name,
            Capacity  = parm.Capacity,
            Location = new Location
            {
                Street = parm.Street,
                City = parm.City,
                Country = parm.Country,
            }
            
            
        };

    public static void UpdateWarehouse(Warehouse warehouse, WarehouseOperationsContract parm)
    {
        warehouse.ManagerId = parm.ManagerId;
        warehouse.Name = parm.Name;
        warehouse.Capacity = parm.Capacity;
        warehouse.Location = new Location
        {
            Street = parm.Street,
            City = parm.City,
            Country = parm.Country,
        };

    }
    
    public static WarehouseContract DomainToContract( Warehouse parm)
        => new WarehouseContract()
        {
            WarehouseId = parm.WarehouseId,
            ManagerId   = parm.ManagerId,
            Name        = parm.Name,
            Capacity    = parm.Capacity,
            City        = parm.Location.City,
            Country     = parm.Location.Country,
            Street      = parm.Location.Street
        };
}