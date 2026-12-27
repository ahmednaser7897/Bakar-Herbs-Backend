using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Offers;

public class CreateOfferDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? NameEn { get; set; }

    public OfferType Type { get; set; }

    // For Type = Percent
    [Range(0.01, 100, ErrorMessage = "The percent must be between 1 and 100")]
    public decimal? DiscountPercent { get; set; }

    // Type = Price: the price of one base unit. Type = Bundle: the price of all the products together
    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "The date is required")]
    public DateOnly? StartsAt { get; set; }

    // The last day of the offer
    [Required(ErrorMessage = "The date is required")]
    public DateOnly? EndsAt { get; set; }

    public bool IsActive { get; set; } = true;
    public List<CreateOfferItemDto> Items { get; set; } = [];

    public Offer ToEntit()
    {
        return new Offer
        {
            Id = Id,
            NameAr = NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(NameEn) ? null : NameEn.Trim(),
            Type = Type,
            DiscountPercent = Type == OfferType.Percent ? DiscountPercent : null,
            Price = Type == OfferType.Percent ? null : Price,
            StartsAt = StartsAt!.Value,
            EndsAt = EndsAt!.Value,
            IsActive = IsActive,
            Items = [.. Items.Select(x => new OfferItem { ProductId = x.ProductId, BaseQuantity = Type == OfferType.Bundle ? x.BaseQuantity : 1 })],
        };
    }
}

public class CreateOfferItemDto
{
    public int ProductId { get; set; }

    // In a bundle: how much of the product, in its base unit
    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal BaseQuantity { get; set; } = 1;
}
