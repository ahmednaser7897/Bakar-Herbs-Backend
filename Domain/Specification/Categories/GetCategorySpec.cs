using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Categories;

public class GetCategorySpec : BaseSpecifications<Category>
{
    // null = no filter and no pagination (used by get by id)
    public GetCategorySpec(PaginationParams? param) : base()
    {
        if (param != null)
        {
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => (search == "" || x.SearchName.Contains(search)));
        }
        AddOrderBy(x => x.NameAr);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
