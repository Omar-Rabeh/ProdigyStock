using System.Runtime.Serialization;

namespace Core.Entities.Transactions;

public enum TransactionType 
{
    [EnumMember(Value = "Purchase")]
    Purchase,

    [EnumMember(Value = "Return")]
    Return,

    [EnumMember(Value = "Sales")]
    Sales,
    
    [EnumMember(Value = "Transfer")]
    Transfer
}