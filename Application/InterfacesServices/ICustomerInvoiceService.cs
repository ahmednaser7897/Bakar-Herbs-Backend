using Application.DTOs.CustomerInvoices;
using Domain.Entities;

namespace Application.InterfacesServices;

public interface ICustomerInvoiceService
{
    // Prices every line. Used by the preview and by saving, so both always give the same numbers
    Task<PricedInvoice> Price(CreateCustomerInvoiceDto dto);
}

// Costs has the cost of each line in the same order; null = unknown
public record PricedInvoice(CustomerInvoice Invoice, List<decimal?> Costs);
