using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

// Names and prices are copied, so changing the product later doesn't change an old invoice
public class CustomerInvoiceItem : IEntity
{
    // CustomerInvoiceItem must have a CustomerInvoice
    public int CustomerInvoiceId { get; set; }
    public CustomerInvoice CustomerInvoice { get; set; } = null!;
    // CustomerInvoiceItem may have a Product
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    // CustomerInvoiceItem may have a Offer
    public int? OfferId { get; set; }
    public Offer? Offer { get; set; }
    public required string ItemName { get; set; }
    public required string UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public PriceType PriceType { get; set; }
    public decimal LineTotal { get; set; }
}
