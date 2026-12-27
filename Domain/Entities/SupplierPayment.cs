using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

// With an invoice it lowers what is left on that invoice; without one it lowers only the supplier's total
public class SupplierPayment : IEntity
{
    // SupplierPayment may have a Supplier
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    // SupplierPayment may have a PurchaseInvoice
    public int? PurchaseInvoiceId { get; set; }
    public PurchaseInvoice? PurchaseInvoice { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateOnly PaidAt { get; set; }
    public string? Details { get; set; }
}
