using Application.DTOs.Products;
using Application.DTOs.PurchaseInvoices;
using Domain.Entities;

namespace Application.InterfacesServices;

public interface IProductService
{
    // Saves the images and packs of a product that already has an Id
    Task SaveImages(int productId, List<string> urls);
    Task SavePacks(int productId, List<CreateProductPackDto> packs);
    // The lowest offer running today for each product. Bundles are not a price for one product
    Task<Dictionary<int, ProductOfferDto>> GetBestOffers(IEnumerable<Product> products);
    // The last purchase of each product. Read it before changing an invoice, then give it to RefreshCosts
    Task<Dictionary<int, LastCost?>> GetLastCosts(IEnumerable<int> productIds);
    // Sets the cost of the products whose last purchase changed, and returns the ones that became more expensive.
    // The others keep their cost, because it may have been corrected by hand
    Task<List<CostAlertDto>> RefreshCosts(Dictionary<int, LastCost?> before);
    // Saves the selling prices written in the lines. A product whose new prices cover its cost leaves the alerts
    Task SavePrices(IEnumerable<CreatePurchaseLineDto> lines, List<CostAlertDto> alerts);
    // The unit a line is written in: the base unit, or one of the product's packs
    Task<LineUnit> GetLineUnit(int productId, int? packId);
}

public record LastCost(int InvoiceId, decimal Cost);

public record LineUnit(Product Product, string Name, decimal BaseQuantity);
