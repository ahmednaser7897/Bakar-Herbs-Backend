using Domain.Abstraction;

namespace Domain.Entities;

public class Product : IEntity
{
    public required string NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    // Product must have a Category
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    // Product may have a Brand
    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }
    // Product may have a Supplier
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    // Product must have a BaseUnit
    public int BaseUnitId { get; set; }
    public ProductUnit BaseUnit { get; set; } = null!;
    // A 5-digit code given by SQL Server when the product is added
    public string? Barcode { get; set; }
    public decimal? LastPurchaseCost { get; set; }
    public decimal RetailPrice { get; set; }
    // Per base unit. Used only when no pack has a wholesale price
    public decimal? WholesalePrice { get; set; }
    public decimal? WholesaleMinQty { get; set; }
    public bool IsActive { get; set; } = true;
    public bool PriceReviewNeeded { get; set; }
    public ICollection<ProductImage> Images { get; set; } = [];
    public ICollection<ProductPack> Packs { get; set; } = [];
    // Filled by SQL Server from the names, see ArabicSearch
    public string SearchName { get; private set; } = string.Empty;
}
