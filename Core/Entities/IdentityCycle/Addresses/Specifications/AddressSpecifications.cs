using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Entities.IdentityCycle.Specifications;

public class AddressSpecifications : Specification<Address>
{
    public AddressSpecifications(int id) : base(a => a.Id == id)
    {
        Includes.Add(a => a.AppUser);
    }
    public AddressSpecifications() : base()
    {
        Includes.Add(a => a.AppUser);
    }
    
    public AddressSpecifications(Expression<Func<Address,bool>> cirteria) : base(cirteria)
    {
        Includes.Add(a => a.AppUser);
    }
}