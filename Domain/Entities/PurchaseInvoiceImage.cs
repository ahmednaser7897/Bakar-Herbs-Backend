using Domain.Abstraction;

namespace Domain.Entities;

public class PurchaseInvoiceImage : IEntity
{
    // PurchaseInvoiceImage must have a PurchaseInvoice
    public int PurchaseInvoiceId { get; set; }
    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    public required string Url { get; set; }
}
