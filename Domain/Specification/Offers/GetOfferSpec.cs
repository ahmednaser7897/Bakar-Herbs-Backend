using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Offers;

public class GetOfferSpec : BaseSpecifications<Offer>
{
    // null = no filter and no pagination (used by get by id)
    public GetOfferSpec(OfferParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            AddCriteria(x => (text == "" || x.NameAr.Contains(text) || (x.NameEn != null && x.NameEn.Contains(text)))
                && (param.OnlyRunning != true || (x.IsActive && x.StartsAt <= param.Today && x.EndsAt >= param.Today)));
        }
        AddOrderBy(x => x.EndsAt, true);
        AddOrderBy(x => x.Id, true);
        AddInclude("Items.Product.BaseUnit");
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

// Offers that are running on this day and hold one of these products
public class GetRunningOffersSpec : BaseSpecifications<Offer>
{
    public GetRunningOffersSpec(DateOnly today, List<int> productIds) : base()
    {
        AddCriteria(x => x.IsActive && x.StartsAt <= today && x.EndsAt >= today && x.Items.Any(i => productIds.Contains(i.ProductId)));
        AddOrderBy(x => x.Id);
        AddInclude("Items.Product.BaseUnit");
    }
}

public class GetOfferItemsSpec : BaseSpecifications<OfferItem>
{
    public GetOfferItemsSpec(int offerId) : base()
    {
        AddCriteria(x => x.OfferId == offerId);
        AddOrderBy(x => x.Id);
    }
}
