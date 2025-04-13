using Core.Specifications;

namespace Core.Entities.Companies.Specifications;

public class SingleCompanySpecification(Guid id) : Specification<Company>(x => x.CompanyId == id);