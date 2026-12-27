using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

public class PurchaseReturn : IEntity
{
    // PurchaseReturn may have a Supplier
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    // PurchaseReturn may have a PurchaseInvoice
    public int? PurchaseInvoiceId { get; set; }
    public PurchaseInvoice? PurchaseInvoice { get; set; }
    public DateOnly ReturnDate { get; set; }
    public decimal Total { get; set; }
    public decimal RefundAmount { get; set; }
    public PaymentMethod? RefundMethod { get; set; }
    public string? Notes { get; set; }
    public ICollection<PurchaseReturnItem> Items { get; set; } = [];
}
