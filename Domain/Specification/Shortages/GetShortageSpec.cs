using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Shortages;

public class GetShortageSpec : BaseSpecifications<Shortage>
{
    // null = no filter and no pagination (used by get by id)
    public GetShortageSpec(ShortageParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => (search == "" || (x.ItemName != null && x.ItemName.Contains(text)) || (x.Product != null && x.Product.SearchName.Contains(search)))
                && (param.Type == null || x.Type == param.Type)
                && ((x.ResolvedAt != null) == param.Resolved));
        }
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.Product!);
        AddInclude(x => x.Unit!);
        AddInclude(x => x.Supplier!);
        AddInclude("Product.BaseUnit");
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

public class GetOpenShortagesByProductsSpec : BaseSpecifications<Shortage>
{
    public GetOpenShortagesByProductsSpec(List<int> productIds) : base()
    {
        AddCriteria(x => x.ResolvedAt == null && x.ProductId != null && productIds.Contains(x.ProductId.Value));
        AddOrderBy(x => x.Id);
    }
}

public class GetShortagesByInvoiceSpec : BaseSpecifications<Shortage>
{
    public GetShortagesByInvoiceSpec(int invoiceId) : base()
    {
        AddCriteria(x => x.ResolvedByInvoiceId == invoiceId);
        AddOrderBy(x => x.Id);
    }
}
