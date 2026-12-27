using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities;

// Ends by itself after EndsAt
public class Offer : IEntity
{
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
    public OfferType Type { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? Price { get; set; }
    public DateOnly StartsAt { get; set; }
    public DateOnly EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<OfferItem> Items { get; set; } = [];
}
