using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.DailySales;

public class GetDailySaleSpec : BaseSpecifications<DailySale>
{
    // null = no filter and no pagination (used by get by id)
    public GetDailySaleSpec(DateRangeParams? param) : base()
    {
        if (param != null)
        {
            AddCriteria(x => (param.From == null || x.SaleDate >= param.From) && (param.To == null || x.SaleDate <= param.To));
        }
        AddOrderBy(x => x.SaleDate, true);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

public class GetDailySaleByDateSpec : BaseSpecifications<DailySale>
{
    public GetDailySaleByDateSpec(DateOnly date) : base()
    {
        AddCriteria(x => x.SaleDate == date);
        AddOrderBy(x => x.Id);
    }
}
