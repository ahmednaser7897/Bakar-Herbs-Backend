using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.SupplierPayments;

public class GetSupplierPaymentSpec : BaseSpecifications<SupplierPayment>
{
    // null = no filter and no pagination (used by get by id)
    public GetSupplierPaymentSpec(PurchaseParams? param) : base()
    {
        if (param != null)
        {
            AddCriteria(x => (param.SupplierId == null || x.SupplierId == param.SupplierId)
                && (param.PurchaseInvoiceId == null || x.PurchaseInvoiceId == param.PurchaseInvoiceId)
                && (param.From == null || x.PaidAt >= param.From) && (param.To == null || x.PaidAt <= param.To));
        }
        AddOrderBy(x => x.PaidAt, true);
        AddOrderBy(x => x.Id, true);
        AddInclude(x => x.Supplier!);
        AddInclude(x => x.PurchaseInvoice!);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
