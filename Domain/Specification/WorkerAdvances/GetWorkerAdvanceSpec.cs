using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.WorkerAdvances;

public class GetWorkerAdvanceSpec : BaseSpecifications<WorkerAdvance>
{
    // null = no filter and no pagination (used by get by id)
    public GetWorkerAdvanceSpec(ExpenseParams? param) : base()
    {
        if (param != null)
        {
            AddCriteria(x => (param.WorkerId == null || x.WorkerId == param.WorkerId)
                && (param.From == null || x.AdvanceDate >= param.From) && (param.To == null || x.AdvanceDate <= param.To));
        }
        AddOrderBy(x => x.AdvanceDate, true);
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.Worker);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
