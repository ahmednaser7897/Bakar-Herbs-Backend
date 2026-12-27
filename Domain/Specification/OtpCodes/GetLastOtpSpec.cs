using Domain.Entities;

namespace Domain.Specification.OtpCodes;

// The newest unused code of a user. Asking for a new code makes the old one useless.
public class GetLastOtpSpec : BaseSpecifications<OtpCode>
{
    public GetLastOtpSpec(string userId) : base()
    {
        AddCriteria(x => x.UserId == userId && x.UsedAt == null);
        AddOrderBy(x => x.Id, true);
        AddPagination(1, 1);
    }
}
