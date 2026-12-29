using Application.Services;
using Domain.Entities;
using Domain.Enums;
using static Application.Resources.LocalizableHelber;

namespace Application.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int? BrandId { get; set; }
    public string? BrandName { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int BaseUnitId { get; set; }
    public string BaseUnitName { get; set; } = string.Empty;
    public UnitType BaseUnitType { get; set; }
    public string? Barcode { get; set; }
    public decimal? LastPurchaseCost { get; set; }
    public decimal RetailPrice { get; set; }
    // The first wholesale price: per base unit, and the smallest quantity that gets it
    public decimal? WholesalePrice { get; set; }
    public decimal? WholesaleMinQty { get; set; }
    // Profit in one base unit; null when the cost isn't known yet
    public decimal? RetailProfit { get; set; }
    public decimal? WholesaleProfit { get; set; }
    public bool IsActive { get; set; }
    // The cost went up and the prices weren't checked since then
    public bool PriceReviewNeeded { get; set; }
    public List<string> ImageUrls { get; set; } = [];
    public List<ProductPackDto> Packs { get; set; } = [];
    public ProductOfferDto? Offer { get; set; }
    // Only in the details
    public LastPurchaseDto? LastPurchase { get; set; }

    public static ProductDto FromEntit(Product model, ProductOfferDto? offer = null, LastPurchaseDto? lastPurchase = null)
    {
        var wholesale = PricingCalculator.WholesaleTiers(model).FirstOrDefault();
        return new ProductDto
        {
            Id = model.Id,
            Name = GetLocalized(model.NameEn, model.NameAr),
            NameAr = model.NameAr,
            NameEn = model.NameEn,
            Description = model.Description,
            CategoryId = model.CategoryId,
            CategoryName = GetLocalized(model.Category?.NameEn, model.Category?.NameAr),
            BrandId = model.BrandId,
            BrandName = model.Brand == null ? null : GetLocalized(model.Brand.NameEn, model.Brand.NameAr),
            SupplierId = model.SupplierId,
            SupplierName = model.Supplier?.Name,
            BaseUnitId = model.BaseUnitId,
            BaseUnitName = GetLocalized(model.BaseUnit?.NameEn, model.BaseUnit?.NameAr),
            BaseUnitType = model.BaseUnit?.Type ?? UnitType.Piece,
            Barcode = model.Barcode,
            LastPurchaseCost = model.LastPurchaseCost,
            RetailPrice = model.RetailPrice,
            WholesalePrice = wholesale == null ? null : PricingCalculator.Cost(wholesale.Price),
            WholesaleMinQty = wholesale?.MinQty,
            RetailProfit = model.RetailPrice - model.LastPurchaseCost,
            WholesaleProfit = wholesale != null && model.LastPurchaseCost is decimal cost ? PricingCalculator.Cost(wholesale.Price - cost) : null,
            IsActive = model.IsActive,
            PriceReviewNeeded = model.PriceReviewNeeded,
            ImageUrls = [.. model.Images.OrderBy(x => x.SortOrder).Select(x => x.Url)],
            Packs = [.. model.Packs.OrderBy(x => x.Id).Select(x => ProductPackDto.FromEntit(x, model))],
            Offer = offer,
            LastPurchase = lastPurchase,
        };
    }
}

public class ProductPackDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int? SmallerPackId { get; set; }
    public int? SmallerIndex { get; set; }
    public decimal QtyOfSmaller { get; set; }
    // The same pack counted in base units
    public decimal BaseQuantity { get; set; }
    public decimal? Cost { get; set; }
    public decimal RetailPrice { get; set; }
    // What the pack sells for in wholesale; null when it is too small for wholesale
    public decimal? WholesalePrice { get; set; }
    public decimal? WholesaleProfit { get; set; }
    // True when the price was typed for this pack, not calculated from another one
    public bool HasOwnWholesalePrice { get; set; }

    public static ProductPackDto FromEntit(ProductPack model, Product product)
    {
        var packs = product.Packs.OrderBy(x => x.Id).ToList();
        var baseQuantity = PricingCalculator.PackBaseQuantity(model, packs);
        var smallerIndex = packs.FindIndex(x => x.Id == model.SmallerPackId);
        var wholesale = PricingCalculator.WholesaleUnitPrice(PricingCalculator.WholesaleTiers(product), baseQuantity) * baseQuantity;
        return new ProductPackDto
        {
            Id = model.Id,
            UnitId = model.UnitId,
            UnitName = GetLocalized(model.Unit?.NameEn, model.Unit?.NameAr),
            SmallerPackId = model.SmallerPackId,
            SmallerIndex = smallerIndex < 0 ? null : smallerIndex,
            QtyOfSmaller = model.QtyOfSmaller,
            BaseQuantity = baseQuantity,
            Cost = product.LastPurchaseCost is decimal cost ? PricingCalculator.Money(cost * baseQuantity) : null,
            RetailPrice = PricingCalculator.Money(product.RetailPrice * baseQuantity),
            WholesalePrice = wholesale is decimal price ? PricingCalculator.Money(price) : null,
            WholesaleProfit = wholesale - product.LastPurchaseCost * baseQuantity is decimal profit ? PricingCalculator.Money(profit) : null,
            HasOwnWholesalePrice = model.WholesalePrice != null,
        };
    }
}

// The best offer running today on this product
public class ProductOfferDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public DateOnly EndsAt { get; set; }
}

// Where the last cost came from. A discount on that invoice is shown but never changes the cost
public class LastPurchaseDto
{
    public int PurchaseInvoiceId { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public string? SupplierName { get; set; }
    public decimal UnitCost { get; set; }
    public decimal Quantity { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal InvoiceDiscount { get; set; }

    public static LastPurchaseDto FromEntit(PurchaseInvoiceItem model)
    {
        return new LastPurchaseDto
        {
            PurchaseInvoiceId = model.PurchaseInvoiceId,
            InvoiceDate = model.PurchaseInvoice.InvoiceDate,
            SupplierName = model.PurchaseInvoice.Supplier?.Name,
            UnitCost = model.BaseUnitCost,
            Quantity = model.Quantity,
            UnitName = model.UnitName,
            UnitPrice = model.UnitPrice,
            InvoiceDiscount = model.PurchaseInvoice.DiscountAmount,
        };
    }
}
