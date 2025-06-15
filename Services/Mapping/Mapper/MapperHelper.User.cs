using Core.Entities.IdentityCycle;
using Shared.Contracts.Identity;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static AppUser ContractToDomain(RegisterOperationsContract parm)
        => new AppUser
        {
            FName = parm.FName,
            LName = parm.LName,
            Name  = parm.FName + " " + parm.LName,
            Email = parm.Email,
            PhoneNumber = parm.PhoneNumber,
            UserName = parm.Email.Split("@")[0]


        };
    
    public static UserContract DomainToContract(AppUser parm)
        => new UserContract
        {
            UserId = parm.Id,
            Name  = parm.Name,
            Email = parm.Email,
            PhoneNumber = parm.PhoneNumber,
            UserName = parm.UserName

        };

}