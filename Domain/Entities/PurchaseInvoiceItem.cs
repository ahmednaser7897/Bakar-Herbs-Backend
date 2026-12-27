using Domain.Abstraction;

namespace Domain.Entities;

public class PurchaseInvoiceItem : IEntity
{
    // PurchaseInvoiceItem must have a PurchaseInvoice
    public int PurchaseInvoiceId { get; set; }
    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    // PurchaseInvoiceItem must have a Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    // PurchaseInvoiceItem may have a ProductPack
    public int? ProductPackId { get; set; }
    public ProductPack? ProductPack { get; set; }
    public required string UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal BaseUnitCost { get; set; }
    public decimal LineTotal { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public bool ExpiryHandled { get; set; }
}
