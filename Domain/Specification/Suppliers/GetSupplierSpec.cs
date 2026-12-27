using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Suppliers;

public class GetSupplierSpec : BaseSpecifications<Supplier>
{
    // null = no filter and no pagination (used by get by id)
    public GetSupplierSpec(PaginationParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => search == "" || x.SearchName.Contains(search) || (x.Phone != null && x.Phone.Contains(text)));
        }
        AddOrderBy(x => x.Name);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
