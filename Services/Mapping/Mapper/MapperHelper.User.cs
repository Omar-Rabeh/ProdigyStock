using Core.Entities.IdentityCycle;
using Shared.Contracts.Identity;

namespace Services.Mapping;

public partial class MapperHelper
{
    public static AppUser ContractToDomain(RegisterOperationsContract parm)
        => new AppUser
        {
            
            CompanyId = parm.Company,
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

    public static void Update(AppUser user, RegisterOperationsContract parm)
    {
        user.FName =  string.IsNullOrEmpty(parm.FName )? user.FName : parm.FName;
        user.LName = string.IsNullOrEmpty(parm.LName)? user.LName: parm.LName;
        user.Email = string.IsNullOrEmpty(parm.Email)? user.Email : parm.Email;
        user.PhoneNumber = string.IsNullOrEmpty(parm.PhoneNumber) ? user.PhoneNumber: parm.PhoneNumber;
        user.UserName = user.Email.Split("@")[0];
        user.Name = user.FName + " " + user.LName;

    }

}