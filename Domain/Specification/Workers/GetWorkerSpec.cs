using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Workers;

public class GetWorkerSpec : BaseSpecifications<Worker>
{
    // null = no filter and no pagination (used by get by id)
    public GetWorkerSpec(ActiveParams? param) : base()
    {
        if (param != null)
        {
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => (search == "" || x.SearchName.Contains(search))
                && (param.IsActive == null || x.IsActive == param.IsActive));
        }
        AddOrderBy(x => x.Name);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
