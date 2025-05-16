using System.Runtime.Serialization;

namespace Shared.Contracts.Order;

public enum OrderStatus
{
    [EnumMember(Value = "Pending")]
    Pending,

    [EnumMember(Value = "Processing")]
    Processing,

    [EnumMember(Value = "Shipped")]
    Shipped,
    
    [EnumMember(Value = "Delivered")]
    Delivered,

    [EnumMember(Value = "Canceled")]
    Canceled,

    [EnumMember(Value = "OnHold")]
    OnHold,
    
    [EnumMember(Value = "Returned")]
    Returned,
    
    [EnumMember(Value = "Refunded")]
    Refunded,
    
}