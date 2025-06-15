using System.Runtime.Serialization;

namespace Core.Entities.IdentityCycle;

public enum UserType
{
    [EnumMember(Value = "Employee")]
    Employee,

    [EnumMember(Value = "Customer")]
    Customer,
    
    [EnumMember(Value = "Supplier")]
    Supplier,
    
    [EnumMember(Value = "Manager")]
    Manager,
    
}