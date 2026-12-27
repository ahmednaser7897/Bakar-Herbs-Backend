using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Expenses;

public class GetExpenseSpec : BaseSpecifications<Expense>
{
    // null = no filter and no pagination (used by get by id)
    public GetExpenseSpec(ExpenseParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            AddCriteria(x => (text == "" || (x.Notes != null && x.Notes.Contains(text)))
                && (param.ExpenseTypeId == null || x.ExpenseTypeId == param.ExpenseTypeId)
                && (param.WorkerId == null || x.WorkerId == param.WorkerId)
                && (param.From == null || x.ExpenseDate >= param.From) && (param.To == null || x.ExpenseDate <= param.To));
        }
        AddOrderBy(x => x.ExpenseDate, true);
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.ExpenseType);
        AddInclude(x => x.Worker!);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
