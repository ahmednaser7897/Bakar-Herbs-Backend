using Application.Services;
using Domain.Entities;
using Domain.Enums;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Offers;

public class OfferDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public OfferType Type { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? Price { get; set; }
    public DateOnly StartsAt { get; set; }
    public DateOnly EndsAt { get; set; }
    public bool IsActive { get; set; }
    // Running, Scheduled, Ended or Stopped
    public string State { get; set; } = string.Empty;
    // Before and after the offer, for one base unit or for the whole bundle
    public decimal NormalPrice { get; set; }
    public decimal OfferPrice { get; set; }
    // null when the cost of a product isn't known
    public decimal? Cost { get; set; }
    public bool IsBelowCost { get; set; }
    public List<OfferItemDto> Items { get; set; } = [];

    public static OfferDto FromEntit(Offer model)
    {
        var today = ShopClock.Today;
        var normal = PricingCalculator.Money(model.Items.Sum(x => x.Product.RetailPrice * x.BaseQuantity));
        var price = PricingCalculator.OfferUnitPrice(model, normal);
        decimal? cost = model.Items.Any(x => x.Product.LastPurchaseCost == null) ? null
            : PricingCalculator.Money(model.Items.Sum(x => x.Product.LastPurchaseCost!.Value * x.BaseQuantity));
        return new OfferDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            NameAr = model.NameAr,
            NameEn = model.NameEn,
            Type = model.Type,
            DiscountPercent = model.DiscountPercent,
            Price = model.Price,
            StartsAt = model.StartsAt,
            EndsAt = model.EndsAt,
            IsActive = model.IsActive,
            State = model.EndsAt < today ? "Ended" : !model.IsActive ? "Stopped" : model.StartsAt > today ? "Scheduled" : "Running",
            NormalPrice = normal,
            OfferPrice = price,
            Cost = cost,
            IsBelowCost = price < cost,
            Items = [.. model.Items.OrderBy(x => x.Id).Select(x => new OfferItemDto
            {
                ProductId = x.ProductId,
                ProductName = GetLocalized(x.Product.NameEn, x.Product.NameAr),
                UnitName = GetLocalized(x.Product.BaseUnit?.NameEn, x.Product.BaseUnit?.NameAr),
                BaseQuantity = x.BaseQuantity,
                RetailPrice = x.Product.RetailPrice,
                LastPurchaseCost = x.Product.LastPurchaseCost,
            })],
        };
    }
}

public class OfferItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public decimal BaseQuantity { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal? LastPurchaseCost { get; set; }
}
