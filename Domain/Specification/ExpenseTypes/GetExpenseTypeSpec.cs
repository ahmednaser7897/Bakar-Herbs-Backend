using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.ExpenseTypes;

public class GetExpenseTypeSpec : BaseSpecifications<ExpenseType>
{
    // null = no filter and no pagination (used by get by id)
    public GetExpenseTypeSpec(PaginationParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            AddCriteria(x => (text == "" || x.NameAr.Contains(text) || (x.NameEn != null && x.NameEn.Contains(text))));
        }
        AddOrderBy(x => x.Id);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
