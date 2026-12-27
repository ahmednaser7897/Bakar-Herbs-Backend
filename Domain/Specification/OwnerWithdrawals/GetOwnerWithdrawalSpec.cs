using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.OwnerWithdrawals;

public class GetOwnerWithdrawalSpec : BaseSpecifications<OwnerWithdrawal>
{
    // null = no filter and no pagination (used by get by id)
    public GetOwnerWithdrawalSpec(DateRangeParams? param) : base()
    {
        if (param != null)
        {
            AddCriteria(x => (param.From == null || x.WithdrawalDate >= param.From) && (param.To == null || x.WithdrawalDate <= param.To));
        }
        AddOrderBy(x => x.WithdrawalDate, true);
        AddOrderBy(x => x.Id, true);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
