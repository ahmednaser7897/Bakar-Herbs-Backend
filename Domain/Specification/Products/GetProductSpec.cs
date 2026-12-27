using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.Products;

public class GetProductSpec : BaseSpecifications<Product>
{
    // null = no filter and no pagination (used by get by id)
    public GetProductSpec(ProductParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => (search == "" || x.SearchName.Contains(search) || x.Barcode == text)
                && (param.CategoryId == null || x.CategoryId == param.CategoryId)
                && (param.BrandId == null || x.BrandId == param.BrandId)
                && (param.SupplierId == null || x.SupplierId == param.SupplierId)
                && (param.IsActive == null || x.IsActive == param.IsActive)
                && (param.PriceReviewNeeded == null || x.PriceReviewNeeded == param.PriceReviewNeeded));
        }
        AddOrderBy(x => x.NameAr);
        AddOrderBy(x => x.Id);
        AddInclude(x => x.Category);
        AddInclude(x => x.Brand!);
        AddInclude(x => x.Supplier!);
        AddInclude(x => x.BaseUnit);
        AddInclude(x => x.Images);
        AddInclude("Packs.Unit");
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

public class GetProductPacksSpec : BaseSpecifications<ProductPack>
{
    public GetProductPacksSpec(int productId) : base()
    {
        AddCriteria(x => x.ProductId == productId);
        AddOrderBy(x => x.Id);
        AddInclude(x => x.Unit);
    }
}

public class GetProductImagesSpec : BaseSpecifications<ProductImage>
{
    public GetProductImagesSpec(int productId) : base()
    {
        AddCriteria(x => x.ProductId == productId);
        AddOrderBy(x => x.SortOrder);
    }
}
