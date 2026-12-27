using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.ProductUnits;

public class GetProductUnitSpec : BaseSpecifications<ProductUnit>
{
    // null = no filter and no pagination (used by get by id)
    public GetProductUnitSpec(PaginationParams? param) : base()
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
