using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Entities;

namespace Application.DTOs.Products;

public class CreateProductDto
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public int Id { get; set; }

    [Required(ErrorMessage = "The name is required")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "The name must be between 2 and 255 characters")]
    public string? NameEn { get; set; }

    [StringLength(1000, ErrorMessage = "The text is too long")]
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    public int? SupplierId { get; set; }
    public int BaseUnitId { get; set; }

    [StringLength(64, ErrorMessage = "The text is too long")]
    public string? Barcode { get; set; }

    // Used only until the first purchase invoice. After that the cost comes from the invoices
    [Range(0, 9999999999, ErrorMessage = "The amount can't be negative")]
    public decimal? LastPurchaseCost { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal RetailPrice { get; set; }

    [Range(0.01, 9999999999, ErrorMessage = "The amount must be greater than zero")]
    public decimal? WholesalePrice { get; set; }

    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal? WholesaleMinQty { get; set; }

    public bool IsActive { get; set; } = true;
    public List<string> ImageUrls { get; set; } = [];
    public List<CreateProductPackDto> Packs { get; set; } = [];

    // Packs and images are saved separately
    public Product ToEntit()
    {
        return new Product
        {
            Id = Id,
            NameAr = NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(NameEn) ? null : NameEn.Trim(),
            Description = Description,
            CategoryId = CategoryId,
            BrandId = BrandId,
            SupplierId = SupplierId,
            BaseUnitId = BaseUnitId,
            Barcode = string.IsNullOrWhiteSpace(Barcode) ? null : Barcode.Trim(),
            LastPurchaseCost = LastPurchaseCost,
            RetailPrice = RetailPrice,
            WholesalePrice = WholesalePrice,
            WholesaleMinQty = WholesalePrice == null ? null : WholesaleMinQty,
            IsActive = IsActive,
        };
    }
}

public class CreateProductPackDto
{
    // null = a new pack
    public int? Id { get; set; }
    public int UnitId { get; set; }

    [Range(0.001, 9999999999, ErrorMessage = "The quantity must be greater than zero")]
    public decimal QtyOfSmaller { get; set; }

    // Position in this list of the smaller pack it holds; null = it holds the base unit.
    // It must come before this one, so packs can't contain each other in a circle.
    public int? SmallerIndex { get; set; }
}
