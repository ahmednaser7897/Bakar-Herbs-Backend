using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.PurchaseReturns;

public class GetPurchaseReturnSpec : BaseSpecifications<PurchaseReturn>
{
    // null = no filter and no pagination (used by get by id)
    public GetPurchaseReturnSpec(PurchaseParams? param) : base()
    {
        if (param != null)
        {
            AddCriteria(x => (param.SupplierId == null || x.SupplierId == param.SupplierId)
                && (param.PurchaseInvoiceId == null || x.PurchaseInvoiceId == param.PurchaseInvoiceId)
                && (param.From == null || x.ReturnDate >= param.From) && (param.To == null || x.ReturnDate <= param.To));
        }
        AddOrderBy(x => x.ReturnDate, true);
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.Supplier!);
        AddInclude(x => x.PurchaseInvoice!);
        AddInclude("Items.Product");
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}

public class GetPurchaseReturnItemsSpec : BaseSpecifications<PurchaseReturnItem>
{
    public GetPurchaseReturnItemsSpec(int returnId) : base()
    {
        AddCriteria(x => x.PurchaseReturnId == returnId);
        AddOrderBy(x => x.Id);
    }
}
