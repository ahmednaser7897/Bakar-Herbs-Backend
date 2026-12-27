using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

public class Shortage : IEntity
{
    public ShortageType Type { get; set; }
    // Shortage may have a Product
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    public string? ItemName { get; set; }
    public decimal? Quantity { get; set; }
    // Shortage may have a Unit
    public int? UnitId { get; set; }
    public ProductUnit? Unit { get; set; }
    // Shortage may have a Supplier
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public string? Notes { get; set; }
    // Shortage may have a ResolvedByInvoice
    public int? ResolvedByInvoiceId { get; set; }
    public PurchaseInvoice? ResolvedByInvoice { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
}
