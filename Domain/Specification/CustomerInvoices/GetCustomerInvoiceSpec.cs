using Domain.Entities;
using Domain.Specification.Params;

namespace Domain.Specification.CustomerInvoices;

public class GetCustomerInvoiceSpec : BaseSpecifications<CustomerInvoice>
{
    // null = no filter and no pagination (used by get by id)
    public GetCustomerInvoiceSpec(DateRangeParams? param) : base()
    {
        if (param != null)
        {
            var text = param.Search?.Trim() ?? "";
            AddCriteria(x => (text == "" || (x.CustomerName != null && x.CustomerName.Contains(text)) || x.InvoiceNumber.ToString() == text)
                && (param.From == null || x.InvoiceDate >= param.From) && (param.To == null || x.InvoiceDate <= param.To));
        }
        AddOrderBy(x => x.InvoiceNumber, true);
        AddInclude(x => x.Items);
        if (param != null) AddPagination(param.PageIndex, param.PageSize);
    }
}
