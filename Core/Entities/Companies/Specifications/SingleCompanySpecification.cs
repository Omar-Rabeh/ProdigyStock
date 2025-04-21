using Core.Specifications;

namespace Core.Entities.Companies.Specifications;

public class SingleCompanySpecification(string id) : Specification<Company>(x => x.CompanyId == id);