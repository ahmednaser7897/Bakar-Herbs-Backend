using Domain.Abstraction;

namespace Domain.Entities;

public class OfferItem : IEntity
{
    // OfferItem must have a Offer
    public int OfferId { get; set; }
    public Offer Offer { get; set; } = null!;
    // OfferItem must have a Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public decimal BaseQuantity { get; set; }
}
