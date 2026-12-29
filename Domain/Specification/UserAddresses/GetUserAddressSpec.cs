using Domain.Entities;

namespace Domain.Specification.UserAddresses;

// The addresses of one user, the default one first
public class GetUserAddressSpec : BaseSpecifications<UserAddress>
{
    public GetUserAddressSpec(string userId) : base()
    {
        AddCriteria(x => x.UserId == userId);
        AddOrderBy(x => x.IsDefault, true);
        AddOrderBy(x => x.Id, true);
    }
}
