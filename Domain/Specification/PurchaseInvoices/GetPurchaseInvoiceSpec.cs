using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.PurchaseInvoices;

public class GetPurchaseInvoiceSpec : BaseSpecifications<PurchaseInvoice>
{
    // null = no filter and no pagination (used by get by id)
    public GetPurchaseInvoiceSpec(PurchaseParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            var search = ArabicSearch.Normalize(param.Search);
            AddCriteria(x => (search == "" || (x.Notes != null && x.Notes.Contains(text)) || (x.Supplier != null && x.Supplier.SearchName.Contains(search))
                    || x.Items.Any(i => i.Product.SearchName.Contains(search)))
                && (param.SupplierId == null || x.SupplierId == param.SupplierId)
                && (param.From == null || x.InvoiceDate >= param.From) && (param.To == null || x.InvoiceDate <= param.To));
        }
        AddOrderBy(x => x.InvoiceDate, true);
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.Supplier!);
        AddInclude(x => x.Images);
        AddInclude("Items.Product");
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

public class GetPurchaseInvoiceItemsSpec : BaseSpecifications<PurchaseInvoiceItem>
{
    public GetPurchaseInvoiceItemsSpec(int invoiceId) : base()
    {
        AddCriteria(x => x.PurchaseInvoiceId == invoiceId);
        AddOrderBy(x => x.Id);
    }
}

public class GetPurchaseInvoiceImagesSpec : BaseSpecifications<PurchaseInvoiceImage>
{
    public GetPurchaseInvoiceImagesSpec(int invoiceId) : base()
    {
        AddCriteria(x => x.PurchaseInvoiceId == invoiceId);
        AddOrderBy(x => x.Id);
    }
}

// The last purchase of a product: the newest date, then the highest cost on that date
public class GetLastPurchaseItemSpec : BaseSpecifications<PurchaseInvoiceItem>
{
    public GetLastPurchaseItemSpec(int productId, int count = 1) : base()
    {
        AddCriteria(x => x.ProductId == productId);
        AddInclude(x => x.PurchaseInvoice);
        AddInclude("PurchaseInvoice.Supplier");
        AddOrderBy(x => x.PurchaseInvoice.InvoiceDate, true);
        AddOrderBy(x => x.BaseUnitCost, true);
        AddPagination(1, count);
    }
}
