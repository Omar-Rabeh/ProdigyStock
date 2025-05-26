using Core.Entities.Companies;
using Core.Entities.OrderDetails;
using Core.Entities.Products;
using Core.Entities.Warehouses;
using Core.Interfaces.Factories;

namespace Core.Entities.Transactions;

public class Transaction : BaseEntity,ITenantEntity
{
    public Guid TransactionId { get; set; }
    public Guid EmployeeId { get; set; }
    public decimal Quantity { get; set; }
    public TransactionType TransactionType { get; set; }
    
    public DateTimeOffset TransactionDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    // relations
    public string CompanyId { get; set; }
    public Company Company { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; }
    
    public int OrderDetailId { get; set; }
    public OrderDetail OrderDetail { get; set; }

}