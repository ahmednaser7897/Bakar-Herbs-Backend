using Domain.Abstraction;

namespace Domain.Entities;

public class PurchaseInvoice : IEntity
{
    // PurchaseInvoice may have a Supplier
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public bool IsOpeningBalance { get; set; }
    public string? Notes { get; set; }
    public ICollection<PurchaseInvoiceItem> Items { get; set; } = [];
    public ICollection<PurchaseInvoiceImage> Images { get; set; } = [];
}
